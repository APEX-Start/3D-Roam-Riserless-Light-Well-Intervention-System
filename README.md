# 海上装备 3D 漫游系统 · 漫游系统源码

> **本仓库只公开「漫游系统」本身**——即第一人称相机漫游与交互控制的源码实现。
> **不包含**任何船舶几何模型、贴图、动画、场景数据或第三方付费插件（如 AQUAS）。
>
> 这是一套基于 **Unity 2020.1.0f1** 的海工装备场景漫游系统的核心脚本，
> 从工程发布版的编译产物中完整重建而来，并与原始程序集**逐指令验证等价**。

---

## 这是什么

在重型起吊船（heavy lift multiy vessel）的工艺模块场景中做第一人称自由漫游时，
真正需要单独沉淀下来的是这几件事：

- 一个**受限包围盒**的第一人称相机控制器（移动 + 视角 + 限位 + 升降）；
- Cinemachine 虚拟相机的**循环切换**；
- 工步动画的**正放 / 倒放 / 暂停**控制；
- 鼠标指针的**锁定与临时释放**；
- 绞车滚筒（车轮）的**扭矩驱动**与运动模糊联动。

这些就是本仓库的全部内容，共 **7 个脚本、22 个方法**。

## 目录结构

```
.
├── src/                       # 漫游系统源码（7 个 C# 脚本）
│   ├── QuanJingCamera.cs      # ★ 第一人称漫游相机核心
│   ├── SmoothFollow.cs        # 平滑跟随相机（ESC 退出）
│   ├── CameraSwitcher.cs      # Cinemachine 虚拟相机循环切换
│   ├── AnimationPlayControl.cs# 动画 正放/倒放/暂停
│   ├── cursorlockhide.cs      # 鼠标指针锁定 / 释放
│   ├── DestroyTimed.cs        # 延时销毁物体
│   └── ExampleWheelController.cs # 车轮扭矩 + 运动模糊联动
├── bin/
│   └── RoamingSystem.dll      # 由上方源码编译的同名程序集（仅含这 7 个类型）
├── docs/
│   ├── RECONSTRUCTION.md      # 源码重建与等价性验证的完整过程
│   └── UNITY_SETUP.md         # 在 Unity 工程中接入这套脚本的步骤
└── README.md
```

`bin/RoamingSystem.dll` 不依赖本仓库之外的任何代码即可反编译查看，
它与原始 Unity 构建中对应的 7 个类型 **IL 逐指令一致**（详见下文「一致性验证」）。

---

## 脚本清单

| 脚本 | 作用 | 关键字段 |
|---|---|---|
| `QuanJingCamera` | 第一人称漫游相机核心 | `sleeps`、`HeadObj`、`Min_x/Max_x`、`Min_y/Max_y`、`Min_z/Max_z` |
| `SmoothFollow` | 位置/朝向阻尼跟随 | `target`、`distance`、`height`、`damping`、`smoothRotation`、`rotationDamping` |
| `CameraSwitcher` | Cinemachine 虚拟相机轮切 | `virtualCameras` |
| `AnimationPlayControl` | 动画播放控制 | `ani` |
| `cursorlockhide` | 指针锁定 | — |
| `DestroyTimed` | 延时销毁 | `time` |
| `ExampleWheelController` | 车轮扭矩 | `acceleration`、`motionVectorRenderer` |

---

## 操作方式

以下按键表**逐条来自编译后程序集的 IL 反汇编**，而非文档推测：

| 按键 | 功能 | 实现位置 |
|---|---|---|
| `W` / `S`（或 `↑` / `↓`） | 前进 / 后退（Unity Input `Vertical` 轴） | `QuanJingCamera` |
| `A` / `D`（或 `←` / `→`） | 左右平移（Unity Input `Horizontal` 轴） | `QuanJingCamera` |
| **按住鼠标中键** + 移动鼠标 | **转动视角**（偏航作用于相机本体，俯仰作用于 `HeadObj`） | `QuanJingCamera` |
| `E` | 上升（沿世界 Y 轴，速度 = 帧间隔 × `sleeps`） | `QuanJingCamera` |
| `Q` | 下降（沿世界 Y 轴） | `QuanJingCamera` |
| `B` | 在 Cinemachine 虚拟相机之间循环切换 | `CameraSwitcher` |
| `J` / `K` / `L` | 动画 **正放 / 倒放 / 暂停**（Animator 的 `speed` 参数取 `1` / `-1` / `0`） | `AnimationPlayControl` |
| `↑` / `↓` | 车轮施加反向/正向扭矩（与前后移动同时生效） | `ExampleWheelController` |
| 按住 `左 Alt` | 临时释放鼠标指针（松开后自动恢复锁定） | `cursorlockhide` |
| `ESC` | 退出程序 | `SmoothFollow` |

> ⚠️ **视角必须按住鼠标中键**才会响应 —— 这是原始实现的行为，不是 bug。
> 只按左键或右键不会转动视角。

---

## 核心实现说明：`QuanJingCamera`

### 移动与限位

每帧先读取 `Horizontal` / `Vertical` 两个输入轴，再乘以 `Time.deltaTime` 与速度系数 `sleeps`：

```csharp
float axisHorizontal = Input.GetAxis("Horizontal");
float axisVertical   = Input.GetAxis("Vertical");
float horizontal = axisHorizontal * Time.deltaTime * sleeps;
float vertical   = axisVertical   * Time.deltaTime * sleeps;
```

移动**只在相机处于水平包围盒内时**才允许发生：

```csharp
if (transform.position.x <= Max_x && transform.position.x >= Min_x &&
    transform.position.z <= Max_z && transform.position.z >= Min_z)
{
    Vector3 forward = transform.GetChild(0).forward;   // 前进方向取自 0 号子物体
    transform.Translate(forward * vertical, Space.World);

    Vector3 right = transform.right;
    transform.Translate(right * horizontal, Space.World);
}
```

位移以**世界空间**施加，而方向向量取自 `transform.GetChild(0).forward`——
也就是说相机永远沿其子相机的朝向前进，即使相机本体自身被旋转过。

移动之后依次对 X、Z、Y 三个轴做**硬钳制**（直接写回 `transform.position`）：

| 轴 | 钳制区间 | 越界处理 |
|---|---|---|
| X | `Min_x` ~ `Max_x` | 置为边界值 |
| Z | `Min_z` ~ `Max_z` | 置为边界值 |
| Y | `Min_y` ~ `Max_y` | 触顶/触底时锁死在边界值 |

### 升降

`E` 上升、`Q` 下降，两者的位移量都是 `帧间隔 × sleeps`：

```csharp
// E（使用带 Space.World 的四参数重载）
transform.Translate(0f, Time.deltaTime * sleeps, 0f, Space.World);

// Q（使用三参数重载，默认即世界空间）
transform.Translate(0f, Time.deltaTime * -sleeps, 0f);
```

两处调用重载不同是原始实现的原样保留——反编译时发现并如实还原，行为上二者等价。

### 视角

```csharp
if (Input.GetMouseButton(1))            // 必须按住中键
{
    float mouseX = Input.GetAxis("Mouse X") * sleeps / 10f;
    float mouseY = Input.GetAxis("Mouse Y") * sleeps / 10f;

    Quaternion yaw   = transform.localRotation * Quaternion.Euler(0f, mouseX, 0f);
    Quaternion pitch = HeadObj.transform.localRotation * Quaternion.Euler(-mouseY, 0f, 0f);

    transform.localRotation = Quaternion.Lerp(transform.localRotation, yaw, 1f);
    HeadObj.transform.localRotation = Quaternion.Lerp(HeadObj.transform.localRotation, pitch, 1f);
}
```

两点值得注意：

1. **偏航与俯仰分开作用**——偏航（yaw）改相机本体的 `localRotation`，
   俯仰（pitch）改 `HeadObj` 子节点的 `localRotation`。这是「身体转向 + 头部俯仰」的常见做法。
2. `Quaternion.Lerp(a, b, 1f)` 的插值系数是 1，等价于直接赋值 `b`。
   这里保留 `Lerp` 写法是为了与原始实现完全一致；如果想改成带阻尼的平滑转动，
   把 `1f` 换成一个随 `Time.deltaTime` 变化的小系数即可。

### 速度系数 `sleeps`

`sleeps` 同时控制**平移速度**与**转动速度**，是整套漫游手感唯一的调节旋钮：

- 平移：位移量 = 输入轴 × `deltaTime` × `sleeps`
- 转动：角度量 = 鼠标轴 × `sleeps` / 10

---

## 在 Unity 中接入

见 [`docs/UNITY_SETUP.md`](docs/UNITY_SETUP.md)，要点：

1. 把 `src/` 下 7 个 `.cs` 文件拖进 Unity 工程；
2. 创建一个空物体挂 `QuanJingCamera`，把摄像头放在它的**第 0 号子物体**上，
   再建一个子节点作为 `HeadObj`（负责俯仰）；
3. 按场景实际范围填写 `Min_x/Max_x`、`Min_y/Max_y`、`Min_z/Max_z`；
4. 调节 `sleeps` 到合适的手感。

> 本工程使用 Unity 旧版 Input Manager（`Input.GetAxis` / `Input.GetKey`）。
> 若你的工程启用了新版 Input System，需要在 Project Settings 里
> 设置 `Active Input Handling = Both`，或改写输入读取部分。

---

## 一致性验证

本仓库的源码不是「照着文档猜出来的」，而是从工程发布版的 `Assembly-CSharp.dll`
经 **IL 反汇编 → 人工重建 → 重新编译 → 逐指令比对** 得到。

| 验证项 | 结果 |
|---|---|
| 参与比对的方法数 | **22 / 22 全部通过** |
| IL 指令序列一致 | **22 / 22**（逐指令字节级一致） |
| 语义签名（API 调用 / 字段访问 / 字面常量）一致 | **22 / 22** |
| 字段集合与常量默认值一致 | 7 / 7 类型 |

关键前提是**用同一套编译器**：重建产物使用 **Roslyn 3.4.0**（即 Unity 2020.1 自带的
C# 编译器版本）配合 `/optimize+` 编译，参照程序集为同版本的 Unity 2020.1 引擎程序集。
换用其他编译器会产生代码生成差异，但语义保持一致。

完整的验证方法、反汇编工具与中间结论见 [`docs/RECONSTRUCTION.md`](docs/RECONSTRUCTION.md)。

### 原始程序集指纹

如需自行复核，可对工程发布版中的程序集计算哈希并对照：

```
success02_Data/Managed/Assembly-CSharp.dll
SHA-256 = 86e480caf4f2b1776c9ae35a0d2dbacad8212cafa30784134323d10f14cc97ee
大小     = 155648 字节
```

该程序集内除本仓库的 7 个类型外，还混编了 AQUAS 水下效果、Unity Post Processing v1
等第三方插件以及与船舶/海洋模拟相关的脚本；**这些均不在本仓库范围内，也未公开**。

---

## 许可

本仓库**未授予任何开源许可，保留全部权利**。仅供阅读与学习参考；
如需在自有工程中复用，请先联系作者取得许可。
