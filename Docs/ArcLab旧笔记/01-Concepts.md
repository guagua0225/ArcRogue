# GAS 核心概念

## 概念总览

| 缩写 | 全称 | 是什么 | 比喻 |
|---|---|---|---|
| **GAS** | Gameplay Ability **System** | 整套系统的名字 | 整个游戏的战斗规则 |
| **ASC** | Ability System **Component** | 核心组件，管理下面所有东西 | 角色的"大脑" |
| — | **Attribute Set** | 属性集，定义有哪些数值 | 角色的"数值面板" |
| **GE** | Gameplay **Effect** | 修改属性、加标签的规则 | "药水"、"debuff" |
| **GA** | Gameplay **Ability** | 技能，一段可以激活的逻辑 | "火球术"、"冲锋" |
| — | Gameplay **Tag** | 层级化的状态标记 | "眩晕中"、"冷却中" |
| **GC** | Gameplay **Cue** | 特效、音效等表现 | 火球爆炸的粒子和声音 |

## 它们之间的关系

```
ASC（大脑）
 ├── 持有 AttributeSet   → 有哪些数值：血量、体力、护盾
 ├── 持有 GA 列表        → 会哪些技能：冲锋、火球
 ├── 持有生效中的 GE     → 身上有哪些效果：冷却中、+15 护盾
 └── 持有 Tag            → 当前处于什么状态：施法中、眩晕

GA 激活 → 施加 GE → GE 修改 AttributeSet 的数值、给 ASC 加 Tag
                  → 触发 GC 播放特效
```

**一句话：技能（GA）通过效果（GE）去改数值（AttributeSet），全程由 ASC 管理。**

## 标签和属性的分界

| 用标签 | 用属性 |
|---|---|
| 回答"**是什么**状态" | 回答"**有多少**" |
| `State.Stunned`（晕了没有） | `Health`（还剩多少血） |
| `State.Dead`（死没死） | `Shield`（护盾剩多少） |
| `Cooldown.Charge`（在不在冷却） | `Stamina`（体力多少） |

能用大于、小于比较的东西，就不该用标签表达。例如"有没有护盾"要判断 `Shield > 0`，不要用标签。

## 松散标签（Loose Tag）

不经过 GE、直接用代码加到 ASC 上的标签。

| 函数 | 作用 |
|---|---|
| `AddLooseGameplayTag(标签, 数量, 复制方式)` | 加标签 |
| `RemoveLooseGameplayTag(标签, 数量, 复制方式)` | 移除标签，复制方式要和添加时一致 |
| `HasMatchingGameplayTag(标签)` | 有没有这个标签 |

标签是**带计数的**：加两次计数为 2，移除一次还剩 1。所以加之前通常要先用 `HasMatchingGameplayTag` 判断。

### 复制方式 `EGameplayTagReplicationState`

除 `None` 外，其他方式都**必须在服务器上添加**（客户端可以预测）。

| 值 | 意思 | 适合 |
|---|---|---|
| `None` | 不复制，只在调用的那台机器上有 | 纯本地表现 |
| `SimulatedTagOnly` | 只发给**其他客户端**，操控者自己收不到 | GE 内部使用 |
| `TagOnly` | 发给**所有人**，只同步"有没有"，不同步数量 | **死亡、眩晕这类"有或没有"的状态** |
| `CountToOwner` | 所有人都能看到标签，**数量**只发给操控者 | 自己需要知道层数的状态 |
| `TagAndCountToAll` | 标签和数量都发给所有人 | 所有人都要看到层数 |

| 名词 | 意思 |
|---|---|
| Owner（操控者） | 控制这个角色的那个玩家的客户端 |
| Simulated Proxy（模拟代理） | 这个角色在**其他玩家**客户端上的那个副本 |

## GE 的标签条件

GE 的 **Target Tag Requirements** 组件可以规定"目标满足什么标签条件时，这个 GE 才生效"：

| 设置 | 作用 |
|---|---|
| Application Tag Requirements → **Require Tags** | 目标**必须有**这些标签才能施加 |
| Application Tag Requirements → **Ignore Tags** | 目标**有**这些标签就不施加 |

例：伤害 GE 的 Ignore Tags 填 `State.Dead`，人死后就不会再受伤害；眩晕 GE 的 Ignore Tags 填 `State.Immune.Stun`，就能实现眩晕免疫。
