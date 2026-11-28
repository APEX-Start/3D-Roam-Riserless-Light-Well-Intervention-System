# 在 Unity 工程中接入漫游系统

本文说明如何把 `src/` 下的脚本装进一个 Unity 工程，并跑起一套可用的第一人称漫游。

适用版本：**Unity 2020.1.0f1**（与原始工程一致）。脚本使用旧版 Input Manager，
在更高版本 Unity 中同样可用，但需要确认工程的输入后端设置。

---

## 1. 导入脚本

把 `src/` 下的 7 个 `.cs` 文件直接拖进 Unity 工程窗口（保持全局命名空间，
与原始实现一致，无需改动命名空间或程序集定义）。

编译后 Unity 会在 `Assets` 下生成同名 `.meta` 文件——可以正常提交，也可以忽略。

外部依赖：

| 依赖 | 用途 | 来源 |
|---|---|---|
| **Cinemachine** | `CameraSwitcher` 使用的 `CinemachineVirtualCamera` | Unity 官方包 / Asset Store |
| Unity 引擎程序集 | 全部脚本 | Unity 2020.1 内置 |

---

## 2. 搭建漫游相机层级

关键点：**`QuanJingCamera` 的第 0 号子物体才是真正的镜头朝向来源**。

```
RoamingCamera            ← 挂 QuanJingCamera（移动与限位作用于本体）
├── CameraPivot          ← 第 0 号子物体：其 forward 决定前进方向
│   └── MainCamera       ← 实际渲染的 Camera
└── HeadObj              ← 俯仰节点（QuanJingCamera.HeadObj 指向它）
```

搭建步骤：

1. 新建空物体 `RoamingCamera`，挂载 `QuanJingCamera` 组件；
2. 在其下新建子物体 `CameraPivot`，再在 `CameraPivot` 下放 `MainCamera`（或已有镜头）；
3. 再建一个子物体 `HeadObj`，把 `RoamingCamera` 的 **HeadObj** 字段指向它；
4. 把 `MainCamera` 挂到 `HeadObj` 下（这样俯仰才会带动镜头），
   或者让 `HeadObj` 与 `MainCamera` 处于同一层级并同步旋转——取决于你要的分工。

> **常见坑**：前进方向取自 `transform.GetChild(0).forward`。
> 如果 `CameraPivot` 下面还排了别的子物体、导致镜头不是第 0 个，
> 前进方向就会错乱。确认 `CameraPivot` 确实是 `RoamingCamera` 的第 0 号子物体。

---

## 3. 填写限位包围盒

在 Inspector 中设置 `QuanJingCamera` 的六个边界字段：

| 字段 | 含义 | 建议 |
|---|---|---|
| `Min_x` / `Max_x` | 可漫游区域的 X 范围 | 按场景实际尺寸填写 |
| `Min_z` / `Max_z` | 可漫游区域的 Z 范围 | 同上 |
| `Min_y` / `Max_y` | 可升降的 Y 范围 | 一般 `Min_y` 取地面高度附近 |

行为要点：

- 水平方向（X/Z）越界后会被**硬钳制**回边界；
- 水平方向**越界状态下禁止移动**（需要先走回范围内）；
- Y 方向触顶/触底时会被锁死在边界值，此时 `E` / `Q` 不再产生位移。

---

## 4. 调整手感

`sleeps` 是唯一的全局手感旋钮，同时影响平移与转向：

```
平移速度 = 输入轴 × Time.deltaTime × sleeps
转动速度 = 鼠标轴 × sleeps ÷ 10
```

建议从 `2` 左右起步，偏慢就调大。转向比平移敏感得多（除以 10 之前还要乘 `sleeps`），
如果觉得转头太灵敏而平移太慢，可以把「平移」与「转动」拆成两个系数——
但那样就不再与原始实现一致了。

---

## 5. 可选：虚拟相机切换

`CameraSwitcher` 用于在多个 Cinemachine 虚拟相机之间用 `B` 键轮换：

1. 安装并配置 Cinemachine；
2. 新建空物体挂 `CameraSwitcher`；
3. 把要参与切换的 `CinemachineVirtualCamera` 组件拖进 `virtualCameras` 数组。

切换逻辑是：先关闭当前激活的那个，再激活下一个（按下标循环取模）。

---

## 6. 可选：动画播放控制

`AnimationPlayControl` 通过 Animator 的 **`speed` 浮点参数**控制动画：

- `J` → `speed = 1`（正放）
- `K` → `speed = -1`（倒放）
- `L` → `speed = 0`（暂停）

前提是你的 Animator Controller 里存在一个名为 `speed` 的 float 参数。

---

## 7. 输入后端

脚本使用 `UnityEngine.Input`（旧版 Input Manager）。若你的工程启用了新版
Input System Package，请在 `Project Settings → Player → Active Input Handling`
中设为 **Both**，否则 `Input.GetAxis` / `Input.GetKey` 会抛异常或读不到数据。

指针锁定由 `cursorlockhide` 处理：进入场景时锁定光标，
按住**左 Alt** 临时释放（方便操作 UI），松开后自动重新锁定。

---

## 8. 自检清单

接入后可以按这个顺序验证：

| 检查项 | 预期 |
|---|---|
| 启动后光标被锁定、画面无鼠标指针 | `cursorlockhide.Start()` 生效 |
| 按住**中键**移动鼠标，视角转动 | 偏航转本体、俯仰转 `HeadObj` |
| 松开中键，视角不再转动 | 中键是硬性开关 |
| `W` / `S` 前进后退，方向始终朝 `CameraPivot` 朝向 | `GetChild(0).forward` 生效 |
| 走到边界后被挡住，且不能继续移动 | 水平限位 + 越界禁行 |
| `E` / `Q` 升降，到顶/到底后停住 | Y 轴钳制 |
| `B` 在多个虚拟相机间切换 | `CameraSwitcher` |
| `J` / `K` / `L` 控制动画正放/倒放/暂停 | Animator `speed` 参数 |
| `↑` / `↓` 车轮转动（同时也会前进后退） | 两个脚本同时响应同一组键 |
| 按住左 Alt 出现鼠标指针 | `CursorLockMode.None` |
| `ESC` 退出程序 | `SmoothFollow.Update` |
