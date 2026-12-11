# 命名规范与代码习惯

## ArcLab 命名规范

| 类别 | 规则 | 例子 |
|---|---|---|
| 项目类前缀 | `Arc` | `UArcAttributeSet`、`AArcPlayerState` |
| 模板自带的类 | `ArcLab` 开头，当作第三方代码，**不修改** | `AArcLabCharacter` |
| GameplayAbility 资产 | `GA_技能名` | `GA_Charge` |
| GameplayEffect 资产 | `GE_所属技能_作用` | `GE_Charge_Cost`、`GE_Charge_Cooldown` |
| GameplayCue 资产 | `GC_` | `GC_Charge_Burst` |
| 其他蓝图 | `BP_` | `BP_ThirdPersonCharacter` |
| 标签根节点 | 表达"用来干什么" | `Ability.` `Cooldown.` `State.` `Event.` `InputTag.` `Data.` |
| 成员变量 | 写全称，不缩写 | `AbilitySystemComponent`，不写 `ASC` |

## 目录

```
Source/ArcLab/
├── AbilitySystem/    ASC、AttributeSet、Tags、Abilities/
└── Character/        Character、PlayerState
```

.h 和 .cpp 放在同一个文件夹（Lyra 风格），不用 Public/Private 分离。

## include 规则

| 情况 | 写法 |
|---|---|
| `.cpp` 引用自己配对的头文件 | `#include "ArcPlayerState.h"` |
| 跨文件夹引用 | `#include "AbilitySystem/ArcAttributeSet.h"`（从 `Source/ArcLab/` 算起） |

## 代码习惯

| 习惯 | 说明 |
|---|---|
| 删掉向导生成的样板代码 | 空的 `Tick`、`BeginPlay`、`bCanEverTick = true`，用不上就删。类里只留能说出"为什么在这"的代码 |
| 注释写"为什么" | 不要留被注释掉的旧代码，旧代码在 Git 历史里都有 |
| 错题记录放提交信息 | 源代码不是放笔记的地方 |
| 一个函数只用一种方式输出 | 要么返回值，要么引用参数，不要两个都用 |
| 名字不要一词多义 | 同一个类里 `Attribute` 不能既表示"哪个属性"又表示"旧值" |
| 声明和行为一致 | 不复制的属性，就别写 `ReplicatedUsing` |
| 能用引擎的就别自己写 | 例：`ATTRIBUTE_ACCESSORS_BASIC` |
| 占位代码加 `TODO` | Rider 的 TODO 窗口会收集，不会忘 |
| 每完成一块就提交 | 提交信息写具体，例如 `feat: ArcAttributeSet 属性复制与钳制` |
| 不确定的 API 去引擎源码里搜 | 比问任何人都准 |
| 共用函数自己做检查 | 抽出来的公共函数（如 `ApplyEffectToSelf`）要在**自己内部**判空，不要依赖调用者。调用者一多，总有一个会忘记检查 |
| 同样的逻辑只写一份 | 例：`ClampAttribute`、`ApplyEffectToSelf` |
| 一个变量只表示一个意思 | 不要让同一个变量中途换含义（例如 `Damage` 先表示总伤害、后来又表示溢出伤害），换含义就换个新变量名，很多符号错误就是这么来的 |

## 提交信息怎么写

格式：`类型: 一句话说明做了什么`，必要时空一行再写"为什么"。

| 类型 | 什么时候用 | 例子 |
|---|---|---|
| `feat` | 新功能 | `feat: 按 T 通过 Server RPC 施加测试伤害` |
| `fix` | 修 bug | `fix: ApplyEffectToSelf 缺少判空导致崩溃` |
| `refactor` | 不改功能，只改结构 | `refactor: 清理向导生成的样板代码` |
| `docs` | 只改文档、笔记 | `docs: 补充 RPC 与权威判断笔记` |
| `chore` | 配置、工具、杂项 | `chore: gitignore 忽略 Rider 个人设置` |

| 规则 | 说明 |
|---|---|
| 一次提交只做一件事 | 功能、清理、文档分开提交，以后翻历史好找、好回滚 |
| 摘要写具体 | 不要写"修改"、"定义和声明"这种看不出做了什么的 |
| 踩坑记录写在正文里 | 空一行后写原因，比写在代码注释里好 |

里程碑可以打标签（Tag），例如第 1 关完成后打 `level-1`，以后能一键回到这个状态。

## 改名与重定向（CoreRedirects）

在 Rider 里重命名带 `UPROPERTY` 的变量时，Rider 会往 `Config/DefaultEngine.ini` 的 `[CoreRedirects]` 里加一条"旧名字 → 新名字"。作用是让蓝图里**已经保存的配置**在改名后还能找到对应的变量。

| 规则 | 说明 |
|---|---|
| 每条规则让旧名字**直接**指向最终名字 | 多次改名会产生"A→B、B→A"这种互相指向的规则，很混乱 |
| 改名后：打开相关蓝图 → **编译 → 保存** | 保存后配置就用新名字存下来了 |
| 保存后可以删掉对应的重定向 | 重定向只是过渡用的，留着会越积越多 |
| 函数重定向通常用不上 | 只在蓝图里调用了这个函数时才需要 |

## .gitignore 写法

| 写法 | 匹配什么 |
|---|---|
| `*.log` | 所有以 `.log` 结尾的**文件** |
| `Saved/` | 名叫 `Saved` 的**文件夹**（末尾的 `/` 表示文件夹） |
| `Plugins/Developer/RiderLink/` | 从仓库根目录开始的这一个具体路径 |
| `*.Developer` | ❌ 只匹配以 `.Developer` 结尾的文件，**匹配不到** `Developer` 文件夹 |

验证某个文件有没有被忽略：`git check-ignore -v 文件路径`，有输出就是被忽略了，还会显示是哪一行规则起的作用。

RiderLink 是 Rider 自动装进工程的插件，每台电脑的 Rider 会自己安装，所以不进仓库。

## Rider 常用快捷键

| 快捷键 | 作用 |
|---|---|
| `Ctrl + Space` | 手动弹出代码联想 |
| `Alt + Enter` | 快速修复。符号标红时用它自动补 `#include` |
| `F12` | 跳到定义（看引擎源码） |
| `Ctrl + Shift + F` | 全局搜索 |
| `Ctrl + K` | 提交 |
| `Ctrl + Shift + K` | 推送 |
| `Ctrl + T` | 拉取（更新项目） |

联想支持模糊匹配：`TAG_State_Dead` 输入 `TAG_`、`Dead`、`TSD`（各段首字母）都能找到。所有标签统一用 `TAG_` 开头，输入 `TAG_` 就能列出全部。
