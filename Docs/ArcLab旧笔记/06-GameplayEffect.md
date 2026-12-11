# GameplayEffect（GE）

## 在 C++ 里施加一个 GE：三步

```cpp
FGameplayEffectContextHandle Context = ASC->MakeEffectContext();
FGameplayEffectSpecHandle   Spec    = ASC->MakeOutgoingSpec(GE类, 等级, Context);
if (Spec.IsValid())
{
    ASC->ApplyGameplayEffectSpecToSelf(*Spec.Data.Get());
}
```

| 步骤 | 函数 | 返回什么 | 作用 |
|---|---|---|---|
| 1 | `MakeEffectContext()` | `FGameplayEffectContextHandle` | "上下文"：记录这个效果**是谁发起的** |
| 2 | `MakeOutgoingSpec(GE类, 等级, 上下文)` | `FGameplayEffectSpecHandle` | "说明书"：根据 GE 类生成一份具体要怎么改的描述 |
| 3 | `ApplyGameplayEffectSpecToSelf(Spec)` | — | 把说明书施加到自己身上 |

> **GE 类**是菜谱，**Spec** 是按菜谱准备好、马上要下锅的那一份。每次施加都生成一份新的 Spec。
> 每一步的**返回值都要存进变量**，传给下一步。

## 相关类型

| 名称 | 一句话 |
|---|---|
| `...Handle` | "句柄"，内部包着一个共享指针，方便复制传递。GAS 里很多东西都用 Handle 包一层 |
| `Spec.Data` | Handle 里的共享指针（`TSharedPtr`） |
| `Spec.Data.Get()` | 从共享指针取出原始指针 |
| `*Spec.Data.Get()` | 再用 `*` 解引用，得到 Spec 本体。`ApplyGameplayEffectSpecToSelf` 要的是本体的引用 |
| `Spec.IsValid()` | Handle 里是否真的有东西。GE 类没配置时会是无效的 |
| `TSubclassOf<UGameplayEffect>` | "某个 GE 类"。声明成 `UPROPERTY(EditDefaultsOnly)` 就能在蓝图里下拉选择 |

## 初始属性 GE：`GE_InitStats`

| 字段 | 值 |
|---|---|
| Duration Policy | `Instant` |
| Modifiers | `MaxHealth` / `Health` / `MaxStamina` / `Stamina` 各一条 |
| Modifier Op | `Override`（直接覆盖为指定值） |
| Magnitude | 500 / 500 / 100 / 100 |

⚠️ `MaxHealth` 必须排在 `Health` 前面：钳制会把 Health 限制在 `[0, MaxHealth]`，先设 Health 时 MaxHealth 还是 0，Health 会被钳成 0。

只在服务器施加（`HasAuthority()`），客户端通过属性复制拿到结果。

## 相关 C++ 概念

| 概念 | 说明 |
|---|---|
| `virtual`（虚函数） | 意思是"**子类可以重写**"，和能不能调用**无关**。虚函数照样可以正常调用 |
| 能不能调用 | 由 `public` / `protected` / `private` 决定 |
| 函数末尾的 `const` | 承诺这个函数不修改对象，不影响调用 |
