# 无立管轻型井干预装备 · 海上部署演示

**Riserless Light Well Intervention (RLWI) — Offshore Deployment Demo & Interactive 3D Roaming**

<p>
  <img alt="Unity" src="https://img.shields.io/badge/Unity-2020.1.0f1-000000?style=flat-square&logo=unity&logoColor=white">
  <img alt="C#" src="https://img.shields.io/badge/C%23-7.3-239120?style=flat-square">
  <img alt="IL verified" src="https://img.shields.io/badge/IL%20verified-22%2F22-brightgreen?style=flat-square">
  <img alt="Scope" src="https://img.shields.io/badge/scope-roaming%20module-blue?style=flat-square">
</p>

把一次**无立管轻型井干预装备的海上部署**，做成可以在桌面端"走进去看"的实时 3D 场景：
重型起吊船就位、装备吊放入水、水下对位井口、工具串穿越压力控制头下放——全程可第一人称自由漫游、可回放工步。

本仓库公开这套演示的**漫游与交互控制模块源码**（7 个 C# 脚本 / 22 个方法，已与发布版程序集逐指令比对），
以及**《01 装备下放》作业演示视频**。船舶与装备的几何模型、贴图、动画及第三方商业插件不在公开范围内。

<details>
<summary><b>English abstract</b></summary>

<br>

A real-time 3D demonstration of an offshore deployment sequence for a **Riserless Light Well Intervention (RLWI)** system:
the heavy-lift vessel arrives on station, the intervention stack is lifted over the stern and lowered into the water,
then guided onto the subsea wellhead before the tool string is run through the pressure control head.

This repository publishes the **first-person roaming and interaction module** of that demo (7 C# scripts, 22 methods,
instruction-level verified against the shipped assembly) together with the **deployment video**. Ship/equipment geometry,
textures, animations and third-party assets (e.g. AQUAS) are not included.

</details>

---

## 演示视频：01 装备下放

<p align="center">
  <a href="https://cdn.jsdelivr.net/gh/APEX-Start/3D-Roam-Riserless-Light-Well-Intervention-System@main/media/01-equipment-deployment.mp4">
    <img src="media/preview-deployment.gif" alt="无立管轻型井干预装备 01 装备下放 · 演示预览" width="640">
  </a>
</p>

<p align="center">
  <sub>上图为 8 秒循环预览 ｜ <b>点击画面播放完整 56 秒视频</b>（1280×720，MP4，12 MB）</sub><br>
  <sub>备用直链：<a href="https://raw.githubusercontent.com/APEX-Start/3D-Roam-Riserless-Light-Well-Intervention-System/main/media/01-equipment-deployment.mp4">GitHub Raw</a> ｜ 高清原片（1080p60）可联系作者</sub>
</p>

**镜头顺序**：船舶就位 → 甲板装备 → 船尾吊放入水 → 水下接近井口 → 装备串下放

---

## 这是什么

| 项目 | 说明 |
|---|---|
| **演示对象** | 无立管轻型井干预装备（RLWI）在海上的一次完整部署动作 |
| **呈现方式** | Unity 2020.1 实时 3D 场景：重型起吊船 + 甲板工艺模块 + 水下井口 |
| **交互方式** | 第一人称自由漫游、受限包围盒、虚拟相机轮切、工步动画正放 / 倒放 / 暂停 |
| **本仓库内容** | 漫游模块 7 个 C# 脚本、编译产物、演示视频、源码重建与等价性验证文档 |

无立管（riserless）意味着**不起隔水管**：装备从船舷直接下放到水下井口，井控屏障由装备自身建立。
相比传统重型修井，这套模式轻量化、模块化、部署周期短，但对**动态密封**与**应急封井**的要求更高——
这也正是 3D 演示要讲清楚的部分：装备怎么下去、怎么对接、工具串怎么带压穿行。

> **为什么只公开漫游模块**：模型与美术资产不便公开，而"在一个受限空间里自由走动、切换机位、回放工步"
> 恰好是这类海工演示最通用、也最难写好的部分。它不依赖任何船舶或装备专用代码，可以独立复用。

---

## 作业流程

一次完整介入作业可拆成 6 个常规工步与 2 个应急工况。本演示按工步组织动画，逐段回放：

```mermaid
flowchart LR
    subgraph N["常规作业链"]
        direction LR
        A["01 装备下放"] --> B["02 PCH-ULP<br/>连接"] --> C["03 管线连接"]
        C --> D["04 工具串下放"] --> E["05 LLP 药剂注入"] --> F["06 化学药剂注入"]
    end
    subgraph EM["应急工况"]
        direction LR
        G["07 紧急解脱"] --> H["08 密封剪切球阀"]
    end
    F -. "应急触发" .-> G
```

| # | 工步 | 动作要点 |
|---|---|---|
| 01 | 装备下放 | 吊机将装备串吊离甲板、越过船舷，沿导向下放入水 |
| 02 | PCH-ULP 连接 | 压力控制头与上防喷阀总成完成机械对接与液压锁紧 |
| 03 | 管线连接 | 连接液压管线 / 脐带缆，建立水面控制与供能通道 |
| 04 | 工具串下放 | 钢丝 / 电缆工具串穿过 PCH 主通道下入井筒 |
| 05 | LLP 药剂注入 | 经 LLP 注入通道按设定压力、流量泵送药剂 |
| 06 | 化学药剂注入 | 化学药剂泵站连续注入，配合井筒压力管理 |
| 07 | 紧急解脱 | 船舶漂移、设备故障等工况下快速脱开，保住船舶与人员安全 |
| 08 | 密封剪切球阀 | 剪断井筒内钢丝绳并关闭球阀，实现井筒完全封闭 |

> 以上工步与作业视频素材一一对应；本仓库当前公开第 **01** 段，其余段落整理后陆续补充。

---

## 装备组成

场景中水面以上是船舶与甲板工艺模块，水面以下是这套井控装备串：

| 总成 | 作用 | 关键点 |
|---|---|---|
| **WCP** 井控总成 | 井口压力屏障与应急封井 | 液压驱动，PLC 双机热备冗余 |
| **ULP** 上防喷阀总成 | 剪断井下作业钢丝绳并封闭井筒 | 可剪断 Φ9 mm 钢丝绳，剪切后 10 MPa 密封 |
| **PCH** 压力控制头总成 | 工具串带压穿行时的动态密封 | 油脂静压密封 + 机械抱紧密封双重机制 |
| **主控站** 总成 | 电液控制、数据采集、安全联锁 | 双冗余设计，覆盖常规与应急工况 |

其中 **PCH** 是整套系统的"咽喉"：向工具串与腔体的环形间隙持续注入高压密封脂，
形成高于井筒压力的油脂屏障，再由液压活塞径向抱紧密封元件——
既让工具串自由穿行，又把井下高压流体挡在井筒里。这是无立管模式能够成立的前提。

---

## 3D 漫游与交互

<table>
<tr>
<td width="50%"><img src="media/still-01-vessel-on-station.jpg" alt="船舶就位"></td>
<td width="50%"><img src="media/still-02-deck-equipment.jpg" alt="甲板装备"></td>
</tr>
<tr>
<td align="center"><sub><b>船舶就位</b>：重型起吊船进入作业海域</sub></td>
<td align="center"><sub><b>甲板装备</b>：下水前的装备串与工具</sub></td>
</tr>
<tr>
<td width="50%"><img src="media/still-03-subsea-approach.jpg" alt="水下接近井口"></td>
<td width="50%"><img src="media/still-04-string-lowering.jpg" alt="装备串下放"></td>
</tr>
<tr>
<td align="center"><sub><b>水下对位</b>：装备串接近水下井口</sub></td>
<td align="center"><sub><b>全串下放</b>：沿导向绳继续下行</sub></td>
</tr>
</table>

在场景里可以做的事：

- **第一人称自由漫游**：在甲板与作业区内行走、升降、转视角，观察装备与船体结构关系；
- **受限包围盒**：相机被约束在作业空间内，不会穿模飞出船外，也不会掉进海里；
- **多机位轮切**：Cinemachine 虚拟相机循环切换，一键从总览切到局部特写；
- **工步动画回放**：任意工步可正放、倒放、暂停，反复看某一次对接或下放动作；
- **指针锁定**：漫游时锁定鼠标，按 `Alt` 临时释放，松手自动恢复；
- **绞车联动**：滚筒按扭矩驱动，并与运动模糊联动，下放时能看出速度感。

### 操作方式

以下按键表逐条来自编译后程序集的 IL 反汇编，而非文档推测：

| 按键 | 功能 | 实现位置 |
|---|---|---|
| `W` / `S`（或 `↑` / `↓`） | 前进 / 后退（Unity Input `Vertical` 轴） | `QuanJingCamera` |
| `A` / `D`（或 `←` / `→`） | 左右平移（Unity Input `Horizontal` 轴） | `QuanJingCamera` |
| **按住鼠标中键** + 移动鼠标 | **转动视角**（偏航作用于相机本体，俯仰作用于 `HeadObj`） | `QuanJingCamera` |
| `E` | 上升（沿世界 Y 轴，速度 = 帧间隔 × `sleeps`） | `QuanJingCamera` |
| `Q` | 下降（沿世界 Y 轴） | `QuanJingCamera` |
| `B` | 在 Cinemachine 虚拟相机之间循环切换 | `CameraSwitcher` |
| `J` / `K` / `L` | 动画 **正放 / 倒放 / 暂停**（Animator 的 `speed` 取 `1` / `-1` / `0`） | `AnimationPlayControl` |
| `↑` / `↓` | 车轮施加反向 / 正向扭矩（与前后移动同时生效） | `ExampleWheelController` |
| 按住 `左 Alt` | 临时释放鼠标指针（松开后自动恢复锁定） | `cursorlockhide` |
| `ESC` | 退出程序 | `SmoothFollow` |

> **视角必须按住鼠标中键**才会响应——这是原始实现的行为，不是 bug。只按左键或右键不会转动视角。

---

## 仓库结构

```
.
├── media/                          # 演示视频与关键帧
│   ├── 01-equipment-deployment.mp4 # 《01 装备下放》56 s
│   ├── preview-deployment.gif      # 8 s 循环预览（README 中自动播放）
│   └── still-*.jpg                 # 关键帧（README 图集）
├── src/                            # 漫游系统源码（7 个 C# 脚本）
│   ├── QuanJingCamera.cs           # 第一人称漫游相机核心
│   ├── SmoothFollow.cs             # 平滑跟随相机（ESC 退出）
│   ├── CameraSwitcher.cs           # Cinemachine 虚拟相机循环切换
│   ├── AnimationPlayControl.cs     # 动画 正放 / 倒放 / 暂停
│   ├── cursorlockhide.cs           # 鼠标指针锁定 / 释放
│   ├── DestroyTimed.cs             # 延时销毁物体
│   └── ExampleWheelController.cs   # 车轮扭矩 + 运动模糊联动
├── bin/
│   └── RoamingSystem.dll           # 由上方源码编译的同名程序集（仅含这 7 个类型）
├── docs/
│   ├── RECONSTRUCTION.md           # 源码重建与等价性验证的完整过程
│   └── UNITY_SETUP.md              # 在 Unity 工程中接入这套脚本的步骤
└── README.md
```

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

## 实现要点

### 受限包围盒：先判位置，再做位移

移动只在相机处于水平包围盒内时发生；位移以**世界空间**施加，方向取自第 0 号子物体：

```csharp
if (transform.position.x <= Max_x && transform.position.x >= Min_x &&
    transform.position.z <= Max_z && transform.position.z >= Min_z)
{
    Vector3 forward = transform.GetChild(0).forward;
    transform.Translate(forward * vertical, Space.World);
    transform.Translate(transform.right * horizontal, Space.World);
}
```

移动后依次对 X、Z、Y 做**硬钳制**（直接写回 `transform.position`），越界即置为边界值。
这样即使一帧内位移很大，也不会穿出作业区。

### 视角：偏航与俯仰分离

```csharp
Quaternion yaw   = transform.localRotation * Quaternion.Euler(0f, mouseX, 0f);
Quaternion pitch = HeadObj.transform.localRotation * Quaternion.Euler(-mouseY, 0f, 0f);
```

偏航改相机本体，俯仰改 `HeadObj` 子节点——即"身体转向 + 头部俯仰"。
`Quaternion.Lerp(a, b, 1f)` 的系数为 1，等价于直接赋值；保留该写法是为了与原始实现完全一致，
想加阻尼把 `1f` 换成随 `Time.deltaTime` 变化的小系数即可。

### `sleeps`：唯一的手感旋钮

| 量 | 公式 |
|---|---|
| 平移速度 | 输入轴 × `Time.deltaTime` × `sleeps` |
| 转动速度 | 鼠标轴 × `sleeps` / 10 |

调大走得快、转得快，调小手感更稳。升降（`E` / `Q`）同样用 `sleeps`，与平移保持一致。

### 工步动画：一个 `speed` 管三种状态

```csharp
ani.speed = 1f;   // J 正放
ani.speed = -1f;  // K 倒放
ani.speed = 0f;   // L 暂停
```

倒放不是"从头再播一遍"，而是把 Animator 的 `speed` 取负，因此可以在任意帧停住再往回走，
适合反复观察对接、入水这类关键动作。

---

## 一致性验证

本仓库的源码不是"照着文档猜出来的"，而是从工程发布版的 `Assembly-CSharp.dll`
经 **IL 反汇编 → 人工重建 → 重新编译 → 逐指令比对** 得到。

| 验证项 | 结果 |
|---|---|
| 参与比对的方法数 | **22 / 22 全部通过** |
| IL 指令序列一致 | **22 / 22**（逐指令字节级一致） |
| 语义签名（API 调用 / 字段访问 / 字面常量）一致 | **22 / 22** |
| 字段集合与常量默认值一致 | 7 / 7 类型 |

关键前提是**用同一套编译器**：重建产物使用 **Roslyn 3.4.0**（Unity 2020.1 自带版本）
配合 `/optimize+` 编译，参照程序集为同版本 Unity 2020.1 引擎程序集。
换用其他编译器会产生代码生成差异，但语义保持一致。

完整的验证方法、反汇编工具与中间结论见 [`docs/RECONSTRUCTION.md`](docs/RECONSTRUCTION.md)。

### 原始程序集指纹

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
如需在自有工程中复用，请先联系作者（[@APEX-Start](https://github.com/APEX-Start)）取得许可。
