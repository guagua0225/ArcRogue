# ASC 与 PlayerState

## ASC 放在哪

| | 放 PlayerState | 放 Character |
|---|---|---|
| 适合 | 玩家角色 | AI、怪物 |
| 优点 | 角色死亡重生后，属性和技能**保留** | 简单直接 |
| 缺点 | 要手动提高网络同步频率 | 角色被销毁，数据全丢 |

ArcLab 的玩家 ASC 放在 `AArcPlayerState` 上。

## ASC 相关的两个角色

| 名称 | 是谁 | 负责什么 |
|---|---|---|
| **Owner Actor** | PlayerState | 数据的主人，负责复制 |
| **Avatar Actor** | Character | 实际的身体，播动画、做碰撞 |

## PlayerState 构造函数要做的事

| 做什么 | 写法 |
|---|---|
| 创建 ASC | `AbilitySystemComponent = CreateDefaultSubobject<UArcAbilitySystemComponent>(TEXT("..."));` |
| 创建 AttributeSet | `AttributeSet = CreateDefaultSubobject<UArcAttributeSet>(TEXT("..."));` |
| 让 ASC 参与复制 | `AbilitySystemComponent->SetIsReplicated(true);` |
| 设置 GE 复制模式 | `AbilitySystemComponent->SetReplicationMode(EGameplayEffectReplicationMode::Mixed);` |
| 提高同步频率 | `SetNetUpdateFrequency(100.f);`（默认每秒只同步 1 次） |

AttributeSet 只要用 `CreateDefaultSubobject` 创建在 **ASC 所在的同一个 Actor** 上，ASC 初始化时会自动发现它，不需要手动注册。

## 三种 GE 复制模式

| 模式 | GE 发给谁 | 适合 |
|---|---|---|
| `Full` | 所有客户端 | 单机、小规模 |
| `Mixed` | 只发给拥有者，其他人只收 Tag 和 Cue | **玩家角色** |
| `Minimal` | 谁都不发，只发 Tag 和 Cue | **AI、怪物** |

## 容易混淆的函数

| 函数 | 作用对象 | 作用 |
|---|---|---|
| `SetReplicates(true)` | **Actor 自己** | 让这个 Actor 复制（PlayerState 默认就开着） |
| `SetIsReplicated(true)` | **组件** | 让这个组件复制。ASC 要调这个 |
| `SetReplicationMode(...)` | **ASC** | GE 的复制模式（Full / Mixed / Minimal） |
| `SetPhysicsReplicationMode(...)` | Actor | **物理模拟**的复制方式，和 GAS 无关 |

## 相关概念

| 名称 | 一句话 |
|---|---|
| `TObjectPtr<T>` | UE5 推荐的 UObject 成员指针写法。成员变量用它，局部变量用 `T*` |
| `CreateDefaultSubobject<T>()` | 在构造函数里创建组件的标准方式。**要把返回值赋给成员**，前面不需要 `xxx->` |
| **CDO** | Class Default Object。UE 启动时为每个类创建一个默认对象，会执行构造函数。所以构造函数写错，**编辑器一启动就可能崩溃** |
| `IAbilitySystemInterface` | 只有一个纯虚函数 `GetAbilitySystemComponent() const`，让 GAS 能从一个 Actor 找到它的 ASC。继承了就**必须实现**，返回成员变量 |

## Character 端的初始化时机

| 函数 | 在哪一端 | 时机 | 能不能用来初始化 ASC |
|---|---|---|---|
| `BeginPlay` | 两端 | Actor 生成后 | ❌ 不可靠：服务器上可能早于被占有（PlayerState 还是空的），客户端上 PlayerState 可能还没复制到 |
| `PossessedBy` | 服务器 | Controller 占有角色时，PlayerState 一定存在 | ✅ 服务器用这个 |
| `OnRep_PlayerState` | 客户端 | PlayerState 复制到客户端时 | ✅ 客户端用这个 |

## `showdebug abilitysystem` 从哪找 ASC

它从**你当前操控的角色**身上找 ASC：先看角色有没有实现 `IAbilitySystemInterface`，再看角色身上有没有 ASC 组件。

ASC 放在 PlayerState 上时，角色身上没有组件，所以**角色也必须实现 `IAbilitySystemInterface`**，返回 PlayerState 上的 ASC。否则 showdebug 什么都显示不出来。

## 两端各有一份对象（2026-12-10 复习补充）

| 容易想错的 | 实际情况 |
|---|---|
| “ASC 是服务器发给客户端的” | PlayerState、ASC、AttributeSet 在**两端各有一份**：客户端收到 PlayerState 复制时，在本地也跑一遍构造函数，自己创建 ASC 和 AttributeSet。复制同步的是它们里面的**数据**（属性值、标签），不是对象本身 |
| 客户端为什么不在 `PossessedBy` 里初始化 | `PossessedBy` 只在服务器上发生（占有是服务器决定的）。客户端的 PlayerState 是复制过来的，可能比角色晚到，只有 `OnRep_PlayerState` 能保证它已经到了 |
| 客户端为什么不施加初始属性 GE | 属性由服务器算好后复制下来。客户端自己再施加一次，要么被服务器的值覆盖，要么两端算出不同结果 |
| 角色为什么也要实现 `IAbilitySystemInterface` | 引擎和 GAS 拿到的往往是**角色**（showdebug 看你操控的角色、子弹打中的是角色、`UAbilitySystemBlueprintLibrary::GetAbilitySystemComponent(Actor)` 传进来的也是角色），它们都通过这个接口问“你的 ASC 是谁”。缓存一份是为了不用每次都去取 PlayerState 再转型 |

## 初始化顺序（服务器 `PossessedBy` 里）

| 顺序 | 做什么 | 哪一端 |
|---|---|---|
| 1 | `InitAbilityActorInfo(PlayerState, this)` | 两端（客户端在 `OnRep_PlayerState` 里做） |
| 2 | 施加初始属性 GE | 只在服务器 |
| 3 | 授予技能 `GiveAbility`（第 3 关） | 只在服务器 |

ASC 必须先知道 Owner 和 Avatar，后面的操作才有意义。

## 重生时会发生什么

角色死亡重生时会生成新的 Character，`PossessedBy` 会**再次调用**，而 PlayerState 和上面的 ASC 一直都在：

| 步骤 | 重生时再执行一次的结果 |
|---|---|
| `InitAbilityActorInfo` | ✅ 必须再做：身体换成了新的 Character |
| 初始属性 GE（Override） | ✅ 属性被重置为满值，相当于"满血复活"，通常正是想要的 |
| `GiveAbility` | ⚠️ 技能会被**重复授予**，需要防止（第 3 关处理） |

## 客户端按键 → 服务器执行

| 概念 | 说明 |
|---|---|
| `UFUNCTION(Server, Reliable)` | Server RPC：客户端调用，在服务器上执行。实现写在 `函数名_Implementation` 里 |
| 谁能发 Server RPC | 客户端只能在**自己拥有的 Actor** 上发。自己操控的 Character、自己的 PlayerController、自己的 PlayerState 都可以 |
| 在服务器上调用 Server RPC | 不走网络，**直接在本地执行**。所以不需要先判断 `HasAuthority()` |
| `HasAuthority()` | 这台机器是否对这个 Actor 有权威。监听服务器上，**主机自己的角色和其他玩家的角色都有权威** |
