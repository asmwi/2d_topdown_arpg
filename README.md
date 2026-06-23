# 2D 俯视角 ARPG

一个基于 Unity 2022.3 LTS 开发的 2D 俯视角动作 ARPG 项目。

## 项目简介

玩家在多波次关卡中切换近战与远程两种攻击模式击败敌人，可召唤浮游炮协助索敌；最终面对多阶段 Boss（一阶段弹幕 / 二阶段激光+弹幕）。关卡之间通过场景传送流转，角色生命、蓝量、金币、背包等数据自动继承。

## 核心玩法

- **双模式战斗**：Q 键切换近战范围攻击与远程弹道追踪攻击
- **浮游炮系统**：E 键召唤浮游炮，自动寻找最近目标并用激光攻击
- **多阶段 Boss 战**：Boss 血量降至阈值后切换阶段，攻击模式与激光转速发生变化
- **A* 寻路 AI 敌人**：敌人具备巡逻、追击、攻击、击退、掉落等行为
- **多波次关卡刷怪**：清完当前波次后进入下一波，最终激活场景出口
- **道具与背包系统**：消耗品、装备、任务道具等类型，支持拾取、使用、叠加
- **场景切换与数据持久化**：自动保存并恢复玩家状态与背包数据

## 技术栈

- 引擎：Unity 2022.3.8f1c1
- 语言：C#
- 核心架构：有限状态机（IState）、单例模式、UnityEvent 事件解耦
- 数据驱动：ScriptableObject
- 寻路：A* Pathfinding Project
- 输入：Unity Input System + Joystick Pack
- 动画/镜头：Cinemachine、DOTween
- 2D 瓦片：Unity 2D Tilemap Extras

## 运行环境

- Unity 2022.3 LTS 或更高兼容版本
- 建议分辨率：16:9、4:3、21:9
- 输入设备：键盘鼠标 / 手柄（Joystick Pack 支持）

## 依赖插件

以下插件/素材包**未包含在本仓库**中，请从 Unity Asset Store 自行购买/下载并导入到 `Assets/` 目录下，保持原有文件夹名称：

| 插件/素材 | 用途 | 目标路径 |
|---|---|---|
| A* Pathfinding Project | 敌人 AI 寻路与路径规划 | `Assets/AstarPathfindingProject/` |
| Joystick Pack | 移动端/手柄虚拟摇杆与按键输入 | `Assets/Joystick Pack/` |
| Tiny RPG Forest | 2D 像素美术素材包（地图、角色等） | `Assets/Tiny RPG Forest/` |

导入后，Unity 会自动解析对应脚本引用与场景中的资源引用。

## 安装步骤

1. 安装 Unity 2022.3 LTS（建议 2022.3.8f1c1 或更高）。
2. 克隆本仓库：
   ```bash
   git clone https://github.com/你的用户名/仓库名.git
   ```
3. 打开 Unity Hub，选择 `Add project from disk`，加载仓库目录。
4. 待 Unity 自动解析 Package Manager 依赖。
5. 从 Unity Asset Store 导入上述三个插件/素材包，保持默认文件夹名称。
6. 打开 `Assets/Scenes/` 下的起始场景，点击 Play 运行。

## 项目结构

```
Assets/
├── Scenes/            # 场景与关卡
├── Scenes/Scripts/    # 游戏核心脚本（玩家、敌人、Boss、UI、存档等）
├── Resources/         # 运行时动态加载资源
├── AstarPathfindingProject/  # 需自行导入（已排除）
├── Joystick Pack/     # 需自行导入（已排除）
├── Tiny RPG Forest/   # 需自行导入（已排除）
├── Plugins/           # 其他插件（如 DOTween）
├── TextMesh Pro/      # 字体与文本
└── 2d-extras-1.8.2-preview/  # Unity 2D Tilemap Extras
```

## 说明

- 本仓库仅包含项目原创代码与配置，不包含第三方付费插件/素材的源代码或美术资源。
- 若你未购买上述 Asset Store 资源，请导入功能等价的开源替代方案，或移除相关引用后运行。
- 项目代码与资源使用方式请遵守各自 License。

## 作者

[你的名字](https://github.com/你的用户名)
