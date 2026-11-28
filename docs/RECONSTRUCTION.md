# 源码重建与等价性验证

本文记录 `src/` 下 7 个 C# 脚本的来源、重建方法，以及把重建结果与原始编译产物
逐指令比对的过程与结论。目标是让任何人拿到发布版程序集后都能独立复核。

---

## 1. 为什么是「重建」而不是「反编译导出」

原始 Unity 工程源码在本次工作中不可得，工作区里只有 Windows 独立构建的发布产物：

```
success02/
├── success02.exe
├── success02_Data/
│   ├── Managed/Assembly-CSharp.dll   ← 全部 C# 脚本编译后的产物
│   ├── sharedassets0.assets(.resS)   ← 场景资源（模型 / 贴图 / 动画）
│   ├── level0                        ← 场景数据
│   └── ...
├── MonoBleedingEdge/
└── UnityPlayer.dll
```

`Assembly-CSharp.dll` 中混合编入了多个来源的代码：

| 来源 | 类型数 | 是否属于「漫游系统」 |
|---|---|---|
| `UnityEngine.PostProcessing`（v1） | 115 | 否 — 第三方插件 |
| `AQUAS.*`（水下效果，商业资产） | 13 | 否 — 第三方付费插件 |
| `UnityStandardAssets.Utility` | 1 | 否 — 第三方 |
| `Ocean` / `Buoyancy` / `Boyant` / `Fourier*` / `ComplexF` 等 | ~11 | 否 — 海洋与浮力模拟 |
| **项目自有漫游脚本** | **7** | **是** |

最终公开的就是最后一行。判定归属时逐类型核对了基类、字段类型与方法签名，
并确认这 7 个类型对第三方类型**零交叉引用**——它们不引用 AQUAS / Ocean / 船舶相关符号，
因此可以干净地独立发布。

---

## 2. 重建方法

### 2.1 提取程序集结构

用 **Mono.Cecil**（`Mono.Cecil` 0.11.5，net40 版本，可直接在 Windows PowerShell 5.1
的 .NET Framework 宿主中加载）读取 `Assembly-CSharp.dll`，导出每个类型的：

- 基类与接口
- 字段（名称、类型、常量值）
- 属性
- 方法（返回类型、参数）及其**完整 IL 指令序列**

IL 导出时把每条指令的 `OpCode` 与操作数解析成可读形式，例如：

```
IL_02AF: ldarg.0
IL_02B0: call UnityEngine.Component::get_transform
IL_02B5: ldc.r4 0
IL_02BA: call UnityEngine.Time::get_deltaTime
IL_02BF: ldarg.0
IL_02C0: ldfld QuanJingCamera::sleeps
IL_02C5: neg
IL_02C6: mul
IL_02C7: ldc.r4 0
IL_02CC: callvirt UnityEngine.Transform::Translate
```

### 2.2 核对 Unity API 语义

IL 里的字面量不能靠猜。例如 `ldc.i4 273` 到底是哪个键、
`ldc.i4.0` 到底是 `Space.World` 还是别的枚举，都必须回到引擎程序集里查证。
所有涉及到的 API 语义都通过反射对照 Unity 2020.1 的引擎程序集确认：

| 需确认项 | 结论 |
|---|---|
| `KeyCode` 273 / 274 | `UpArrow` / `DownArrow`（**不是**左右箭头） |
| `KeyCode` 98 / 101 / 106 / 107 / 108 / 113 / 27 / 308 | `B` / `E` / `J` / `K` / `L` / `Q` / `Escape` / `LeftAlt` |
| `UnityEngine.Space` | `World = 0`，`Self = 1` |
| `UnityEngine.ForceMode` | `Acceleration = 5` |
| `UnityEngine.CursorLockMode` | `None = 0`，`Locked = 1` |
| `Transform.Translate` 重载 | 存在 `(float, float, float, Space)` 与 `(float, float, float)` 等 6 个 |
| `CinemachineVirtualCamera` 命名空间 | `Cinemachine` |

> 这里曾出现过一个实质性误判：`ldc.i4 273` 一开始被当作左箭头，
> 实际是上箭头；另有一处把 `Translate` 的 **x 参数** `0f` 误读成了**乘数**，
> 导致误以为「E/Q 升降速度被写成 0 所以无效」。两者都是靠逐条核对 IL 栈变化纠正的。

### 2.3 逐方法重建

对每个方法，按 IL 的求值顺序还原成 C#，包括：

- 运算的**结合顺序**（例如 `Time.deltaTime * -sleeps` 与 `Time.deltaTime * sleeps * -1f` 会生成不同 IL）；
- 临时变量的**求值时机**（例如原实现先把 `transform.right` 存进局部变量再使用，
  这会影响 `get_transform` / `get_right` 的调用先后顺序）；
- 条件判断的**结构**（原实现是「满足则执行」，而非「不满足则 return」）；
- `Translate` 的**具体重载**（E 分支用四参数带 `Space.World`，Q 分支用三参数）。

### 2.4 重新编译

使用与 Unity 2020.1 相同的编译器 **Roslyn 3.4.0**（`Microsoft.Net.Compilers.Toolset` 3.4.0，
NuGet 分发），参照程序集取自原始构建的 `Managed/` 目录：

```
UnityEngine.dll, UnityEngine.CoreModule.dll, UnityEngine.AnimationModule.dll,
UnityEngine.InputLegacyModule.dll, UnityEngine.PhysicsModule.dll,
UnityEngine.IMGUIModule.dll, Cinemachine.dll, netstandard.dll
```

编译参数：

```
csc /nologo /noconfig /target:library /optimize+ /debug- /out:bin/RoamingSystem.dll src/*.cs
```

> 编译器版本会显著影响比对结果：用 .NET Framework 自带的旧版 `csc`（C# 5）编译时，
> 布尔判断会被展开成 `ldc.i4.0 + ceq + stloc/ldloc` 的冗长形式，
> 与 Unity 的 Roslyn 产物差异很大；用 Roslyn 3.8 则会把浮点 `1f` 编成 `ldc.r4 1`
> 而非 Unity 使用的 `ldc.i4.1`。**只有编译器版本对齐，才能得到逐指令一致的结果。**

---

## 3. 验证方法

做了两层比对，两层都独立通过。

### 3.1 第一层：IL 指令序列逐条比对

取两个程序集中同名类型、同名同参方法，把指令序列归一化后逐条比较：

- 忽略 `nop`；
- 分支指令只比较**分支类型**（`brtrue` / `brfalse` / `bgt.un` …），不比较跳转目标偏移；
- `ldloc` / `stloc` 忽略局部变量索引。

结果：**22 / 22 方法完全一致**。

### 3.2 第二层：语义签名比对

构造一个「语义签名」序列，只保留有实际含义的元素：

- 所有 `call` / `callvirt` / `newobj`（限定到 `类型::方法`）
- 所有字段读写（限定到 `类型::字段`）
- 所有字面量（字符串、整数、浮点）

再归一化编译器差异：布尔测试的 `ldc.i4.0 + ceq` 形式与直接分支形式视为等价。

结果：**22 / 22 方法签名一致**。

两层比对互相印证：即使第一层在某处因编译器产生差异，第二层仍能确认
「API 调用序列 + 字段访问 + 字面常量」完全相同。

---

## 4. 结论

重建后的 `src/` 源码与原始 Unity 构建中的 `Assembly-CSharp.dll` 相对应的 7 个类型
**行为等价**，且在编译器版本对齐的前提下达到**逐指令一致**。

产物对照：

| | 原始 | 重建 |
|---|---|---|
| 文件 | `success02_Data/Managed/Assembly-CSharp.dll` | `bin/RoamingSystem.dll` |
| 大小 | 155648 字节（含三方插件与船舶脚本） | 7680 字节（仅 7 个漫游系统类型） |
| SHA-256 | `86e480caf4f2b1776c9ae35a0d2dbacad8212cafa30784134323d10f14cc97ee` | `2b7f274caec88ede9e974be631d1dc2025bbeee50d0a22d7e9b62f345d1d2823` |
| 类型数 | 157 | 7 |

> **注意**：重建产物与原始产物的 SHA-256 不同是预期的——两者**文件**不同
> （类型集合不同、程序集名不同），但**同名类型的同名方法**的 IL 一致。
> 复核时请比对方法级 IL，而非文件哈希。

---

## 5. 复核所需工具

| 工具 | 用途 | 获取 |
|---|---|---|
| Mono.Cecil 0.11.5 | 读取/导出 IL | NuGet `Mono.Cecil` |
| Microsoft.Net.Compilers.Toolset 3.4.0 | 重新编译 | NuGet |
| Unity 2020.1.0f1 引擎程序集 | 参照程序集 | 原始构建的 `Managed/` 目录 |

比对脚本本身不依赖任何 Unity 环境：读 IL 用 Mono.Cecil，
逐指令比对在普通 .NET 宿主中完成即可。
