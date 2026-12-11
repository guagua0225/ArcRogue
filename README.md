# ArcRogue

UE 5.9 + GAS 的联机肉鸽 demo，第三人称射击。2026-12-11 从头新建（旧工程 `guagua0225/ArcLab` 留作参考）。

- 引擎版本：**UE 5.9**
- 模板：第三人称（C++）
- 类前缀：`Arc`（如 `UArcAttributeSet`、`AArcPlayerState`）

## 目标

做一个**枪火重生式联机肉鸽的垂直切片** demo，**2027 年 3 月 31 日**完成。每周约 8 小时。

必做：2 人联机（Listen Server）、第三人称射击、1 个英雄（2 把枪、2 个技能，含冲锋）、2 种敌人（近战、远程）+ 1 个 Boss、3 个房间随机顺序、清房间三选一 buff、1 种元素异常（燃烧）、基本 UI。
有时间再做：第 3 种敌人、第二种元素异常、更多房间、第二个英雄、随机生成关卡、更多武器和卷轴。

内容靠数据扩展（系统做好后加内容很便宜，每个约 0.5~2 小时）：buff 至少 12 个（每个是一个 GE 或 Tag，包括改变开枪行为的，如弹射、命中挂燃烧），敌人加 3 个精英词缀（狂暴、护盾、分裂），buff 之间用 Tag 做联动。一局目标 8~10 分钟。

第三人称的动画：优先用模板自带的人物和动画，瞄准和开火只做最简版本，不让动画占用 GAS 的时间。

**1/17（M2 结束）复查进度**：提前了就按顺序从“有时间再做”里拿回来：第 3 种敌人 → 第二种元素异常（和燃烧联动）→ 更多房间 → 第二个英雄；落后了先砍精英词缀数量，系统不砍。

| 里程碑 | 时间 | 内容 | 状态 |
|------|------|------|------|
| M1 | 12/14 – 12/27 | 联机地基：ASC 放 PlayerState、属性复制、钳制、按键测试伤害（题目见 `Docs/M1_联机地基.md`） | 进行中 |
| M2 | 12/28 – 1/17 | 射击：开枪是 Ability、服务器判定命中、伤害管线（先扣护盾再扣血）、死亡、客户端预测 | 未开始 |
| M3 | 1/18 – 2/14（含春节） | 敌人：近战、远程 2 种 AI 敌人，共用 GAS | 未开始 |
| M4 | 2/15 – 3/7 | 英雄技能（冲锋 `GA_Charge` + 1 个）、冷却、Tag 互斥、Gameplay Cue | 未开始 |
| M5 | 3/8 – 3/21 | 肉鸽循环：3 个房间随机顺序、三选一 buff（至少 12 个）、精英词缀 3 个、燃烧异常 | 未开始 |
| M6 | 3/22 – 3/31 | Boss、基本 UI、录演示视频 | 未开始 |

## 目录约定

```
Source/ArcRogue/
├── AbilitySystem/
│   ├── ArcAbilitySystemComponent.h/.cpp
│   ├── ArcAttributeSet.h/.cpp
│   └── Abilities/
├── Character/
│   ├── ArcCharacter.h/.cpp
│   └── ArcPlayerState.h/.cpp
└── System/
```

## 拉下来之后要做的

0. 这台电脑上先运行一次 `git lfs install`（资产走 Git LFS）
1. 右键 `ArcRogue.uproject` → **Generate Visual Studio project files**（选 UE 5.9）
2. 打开 `ArcRogue.sln`，编译 `Development Editor`
3. 首次打开编辑器会重新生成 DDC，需要等几分钟

## 让 Claude 直接看编辑器（Unreal MCP）

UE 5.9 自带实验性插件 **Unreal MCP**（`ModelContextProtocol`，默认启用），在本机起一个服务 `http://127.0.0.1:8000/mcp`，仓库里的 `.mcp.json` 已经配好。

- 启动：编辑器控制台输入 `ModelContextProtocol.StartServer`；或在 编辑器偏好设置 → Model Context Protocol 里勾选自动启动
- 只监听本机，不对外开放

## 调试

游戏内按 `~` 打开控制台：

```
showdebug abilitysystem
```

可以看到所有属性、已激活的 GameplayEffect 和当前持有的标签。`Page Up` / `Page Down` 切换查看目标。
