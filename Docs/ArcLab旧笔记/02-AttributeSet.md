# 属性集 AttributeSet

## 每个属性有两层值

| 层 | 含义 | 谁会改它 |
|---|---|---|
| **BaseValue** | 永久值 | Instant GE（扣血、治疗）、Periodic GE |
| **CurrentValue** | BaseValue 叠加所有 buff 后的最终值，外界读到的是它 | Duration / Infinite GE（持续 buff） |

buff 结束时，GAS 把对应的修改器摘掉再重新计算 CurrentValue，这就是"撤销"。所以属性类型必须是 `FGameplayAttributeData`，不能用 `float`。

## 属性的声明

```cpp
UPROPERTY(BlueprintReadOnly, ReplicatedUsing = OnRep_Health, Category = "属性")
FGameplayAttributeData Health;
ATTRIBUTE_ACCESSORS_BASIC(UArcAttributeSet, Health)
```

| 写法 | 作用 |
|---|---|
| `FGameplayAttributeData` | 属性本体，内含 BaseValue 和 CurrentValue |
| `BlueprintReadOnly` | 蓝图只能读不能写，防止绕过 GE 直接改数值 |
| `ReplicatedUsing = OnRep_Health` | 需要复制，客户端收到新值时调用 `OnRep_Health` |
| `Category` | 只影响编辑器里的分组显示 |
| `ATTRIBUTE_ACCESSORS_BASIC` | 引擎内置的宏，生成 4 个配套函数（见下） |

## `ATTRIBUTE_ACCESSORS_BASIC` 生成的 4 个函数

| 函数 | 作用 | 什么时候用 |
|---|---|---|
| `GetHealthAttribute()` | 返回"Health 是谁"（**身份证**，不是数值） | 判断正在改的是哪个属性；GE 里指定属性 |
| `GetHealth()` | 返回 **CurrentValue** | 读数值 |
| `SetHealth(值)` | 通过 ASC 修改 BaseValue，**会触发回调**（包括钳制） | 游戏过程中改值 |
| `InitHealth(值)` | 直接写 Base 和 Current，**不触发任何回调** | 只在初始化时用 |

> 这个宏需要 `UPROPERTY`：它通过反射按名字查找成员，没有 `UPROPERTY` 运行时会崩溃。
> 宏里的 `##` 是拼接符，`Get##Health##Attribute` 拼成 `GetHealthAttribute`。

## 复制：三处必须对得上

| 位置 | 写什么 | 漏了会怎样 |
|---|---|---|
| `.h` 属性上 | `UPROPERTY(ReplicatedUsing = OnRep_Health)` | 编译报错 |
| `.h` 函数声明 | `UFUNCTION() void OnRep_Health(const FGameplayAttributeData& OldValue);` | 少了 `UFUNCTION()`：能编译，回调**静默不触发** |
| `.cpp` 登记 | `DOREPLIFETIME_CONDITION_NOTIFY(...)` | 能编译，属性**根本不复制** |

`OnRep_` 函数体里必须写：

```cpp
GAMEPLAYATTRIBUTE_REPNOTIFY(UArcAttributeSet, Health, OldValue);
```

作用：通知客户端的 ASC"服务器发来了新值"，ASC 会重新计算并通知所有监听者（比如血条 UI）。**空着不写**，数值看起来正确，但 UI 收不到通知、预测会出错。

> ⚠️ 第三个参数是 `OldValue`，不是 `COND_None`。传错了**能编译**（枚举被隐式转换成了一个值为 0 的属性），但每次都会告诉 ASC"旧值是 0"。

## `DOREPLIFETIME_CONDITION_NOTIFY` 的参数

```cpp
DOREPLIFETIME_CONDITION_NOTIFY(类名, 变量名, 复制条件, OnRep策略);
```

写在 `GetLifetimeReplicatedProps` 里，需要 `#include "Net/UnrealNetwork.h"`，开头先调 `Super::`。

| 复制条件 | 意思 |
|---|---|
| `COND_None` | 发给所有客户端 |
| `COND_OwnerOnly` | 只发给拥有者 |
| `COND_SkipOwner` | 发给除拥有者之外的所有人 |
| `COND_InitialOnly` | 只在第一次同步时发一次 |

| OnRep 策略 | 意思 |
|---|---|
| `REPNOTIFY_OnChanged` | 值变了才调 OnRep（默认） |
| `REPNOTIFY_Always` | 每次收到都调，哪怕值没变。**GAS 属性必须用这个**，因为预测回滚会出现"值来回变但最后没变" |

## Meta 属性

`IncomingDamage` 这类属性只是伤害的"信箱"：服务器上收到伤害、结算、立刻清零。客户端不需要知道它，所以**不复制**，声明里也不写 `ReplicatedUsing`。

## 钳制（Clamp）

把值限制在范围内，比如血量永远在 `[0, MaxHealth]`。

### 三个相关函数

| 函数 | 守哪一层 | 时机 | 用途 |
|---|---|---|---|
| `PreAttributeChange` | CurrentValue | 写入**之前** | 只做钳制 |
| `PreAttributeBaseChange` | BaseValue | 写入**之前** | 只做钳制 |
| `PostGameplayEffectExecute` | — | Instant GE 执行**之后** | 游戏逻辑：处理伤害、死亡判定（第 2 关） |

### 引擎内部的写入顺序

```
1. PreAttributeChange(属性, NewValue)    ← 改 NewValue
2. CurrentValue = NewValue               ← 真正写入
3. PostAttributeChange(...)              ← 写完后的通知
```

**钳制要改参数 `NewValue`，不要改成员变量。** 直接改 `Health`，会在第 2 步被 `NewValue` 覆盖回去。

### 触发与不触发

| 会触发 `PreAttributeChange` | 不会触发 |
|---|---|
| 施加 Instant GE（Base 和 Current 两个守门员都会调） | `InitHealth()` |
| 施加 / 移除 Duration、Infinite GE | 直接写 `Health.SetCurrentValue()` |
| 调用 `SetHealth()` | **别的属性**变化时（比如 MaxHealth 变了，Health 的不会调） |

### 为什么两个守门员都要写

只写 `PreAttributeChange` 时：

```
血量 500，受 600 伤害 → BaseValue = -100（没人拦）  CurrentValue = 0（被钳住）
治疗 +50            → BaseValue = -50              CurrentValue = 0
结果：治疗看起来没效果
```

### 规则只写一份

```
PreAttributeChange      ──┐
                          ├──→  ClampAttribute()   ← 规则只写在这里
PreAttributeBaseChange  ──┘
```

`PreAttributeBaseChange` 带 `const`，**`const` 成员函数只能调用 `const` 成员函数**，所以 `ClampAttribute` 也要带 `const`。`const` 只禁止改成员，改参数 `NewValue` 不受影响。

### 注意事项

- 上限用 `GetMaxHealth()`（CurrentValue），不要用 `MaxHealth.GetBaseValue()`，否则"+最大生命"的 buff 无效
- `PreAttributeChange` 里只做钳制，**不写游戏逻辑**：它可能被调用多次、也可能在客户端跑
- MaxHealth 变小时，Health 不会自动被钳，要等 Health 下次变化。需要处理的话在 `PostAttributeChange` 里做

## 常用数学函数 `FMath`

| 函数 | 返回 | 例子 |
|---|---|---|
| `FMath::Min(a, b)` | 两者中**较小**的 | `Min(15, 40)` = 15 |
| `FMath::Max(a, b)` | 两者中**较大**的 | `Max(-5, 0)` = 0，常用来"不小于 0" |
| `FMath::Clamp(值, 下限, 上限)` | 截到 `[下限, 上限]` 内 | `Clamp(620, 0, 500)` = 500 |

两个参数类型要一致，`float` 和 `int` 混用会编译报错，写 `0.f` 而不是 `0`。

### 护盾吸收：`Absorbed = FMath::Min(Shield, Damage)`

"护盾能挡掉多少" = **护盾剩余量** 和 **伤害量** 中较小的那个：

| 护盾 | 伤害 | 吸收 `Min` | 护盾剩 | 溢出扣血 |
|---|---|---|---|---|
| 15 | 40 | 15（护盾不够，全用光） | 0 | 25 |
| 45 | 40 | 40（伤害不够大，只挡伤害那么多） | 5 | 0 |
| 0 | 40 | 0（没有护盾） | 0 | 40 |

`Min` 同时保证了护盾不会扣成负数、溢出量不会算错，不需要写 `if/else`。
