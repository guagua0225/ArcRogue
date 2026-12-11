#pragma once

#include "CoreMinimal.h"
#include "GameFramework/PlayerState.h"
#include "AbilitySystemInterface.h"
#include "ArcPlayerState.generated.h"

class UArcAbilitySystemComponent;

/**
 * 玩家状态。ASC 放在这里（Lyra 的做法），角色死了重生，技能和属性还在。
 */
UCLASS()
class ARCROGUE_API AArcPlayerState : public APlayerState
	// 【你来写 1】还要继承哪个接口？（提示：头文件已经 include 了）
{
	GENERATED_BODY()

public:
	AArcPlayerState();

	// 【你来写 2】重写接口里那个“把 ASC 交出去”的函数

private:
	// 【你来写 3】ASC 成员：UArcAbilitySystemComponent 指针，
	// 要加 UPROPERTY（想一想为什么一定要加，提示：GC）
};
