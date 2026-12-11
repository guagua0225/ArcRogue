# 错误与 Bug 速查

## 编译期错误

| 报错特征 | 阶段 | 意思 | 常见原因 |
|---|---|---|---|
| `C2259` / 含 **abstract** | 编译 | 类是抽象的，不能实例化 | 继承了接口或基类，但有**纯虚函数没实现**（`= 0` 的函数） |
| `LNK2001` / `LNK2019` / **unresolved external symbol** | 链接 | 声明了但找不到定义 | 忘了写定义；定义和声明签名不一致（包括 `const`）；`Build.cs` 缺模块 |
| 没有 C 编号、只有一句英文描述 | UHT | UE 的代码生成器报的 | 例：`Replication notification function 'OnRep_Health' not found` → 写了 `ReplicatedUsing` 但没声明对应函数 |

> **UHT**（Unreal Header Tool）：编译 C++ 之前先运行的工具，读 `UCLASS` / `UPROPERTY` / `UFUNCTION` 并生成 `.generated.h`。

## 能编译、但运行出错

编译器只检查语法和类型，**不检查逻辑**。下面这些都能编译通过：

| Bug | 例子 | 后果 |
|---|---|---|
| 无限递归 | 函数里 `return 自己();` | 栈溢出，崩溃 |
| 通过空指针调用 | `Member->CreateDefaultSubobject<>()`，此时 Member 还是空 | 崩溃 |
| 返回值被丢弃 | 调了 `CreateDefaultSubobject` 但没赋值给成员 | 成员一直是空的 |
| 隐式转换 | `GAMEPLAYATTRIBUTE_REPNOTIFY(..., COND_None)` | 枚举被自动转成属性值 0，数据错误 |
| 改错对象 | 在 `PreAttributeChange` 里改成员而不是 `NewValue` | 钳制不生效 |
| 占位代码 | `return nullptr; // TODO` | GAS 认为没有 ASC，什么都不显示 |
| 空的 OnRep | 没写 `GAMEPLAYATTRIBUTE_REPNOTIFY` | 数值对，但 UI 收不到通知 |
| 少了 `UFUNCTION()` | OnRep 函数没加 | 回调静默不触发 |

## 习惯

```
改代码 → 编译通过 → 打开编辑器点一次 Play → 没崩溃 → 提交
```

**编译通过 ≠ 能运行。**

## GAS 初始化相关

| 现象 | 原因 |
|---|---|
| `showdebug abilitysystem` 什么都不显示 | 角色没实现 `IAbilitySystemInterface`，调试工具从角色身上找不到放在 PlayerState 上的 ASC |
| 属性全是 0 | 没有施加初始属性的 GE（`GE_InitStats`） |
| 有时能初始化、有时不能；服务器正常、客户端没有 | 在 `BeginPlay` 里初始化，时机不可靠。改用 `PossessedBy` + `OnRep_PlayerState` |

## 网络 / RPC 相关

| 现象 | 原因 |
|---|---|
| 客户端窗口按键有效，**主机（监听服务器）窗口按键没反应** | 写了 `if (!HasAuthority()) ServerRPC();`。主机自己的角色 `HasAuthority()` 为真，于是什么都没调用。**直接调用 Server RPC 即可**：在服务器上调用 Server RPC 会直接在本地执行 |

## 伤害结算相关

| 现象 | 原因 |
|---|---|
| 满血时挨打完全没反应；有护盾时挨打反而**加血** | 溢出伤害算成了 `护盾 - 伤害`（负数），`Health - 负数` 变成加血。满血时加的血又被钳制削掉，所以看起来"没反应" |
| 死后 `IncomingDamage` 不清零，复活后第一刀伤害异常 | 死亡判断的 `return` 放在了读取并清零 `IncomingDamage` **之前** |

> 钳制会把某些错误"藏起来"：结果被截回合法范围，看上去只是"没效果"，而不是明显的错。
