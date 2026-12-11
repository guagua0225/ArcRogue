#pragma once

#include "CoreMinimal.h"
#include "AbilitySystemComponent.h"
#include "ArcAbilitySystemComponent.generated.h"

/**
 * 项目自己的 ASC（技能系统组件）。
 * 现在先空着，只是继承引擎的 UAbilitySystemComponent；
 * 以后要加“按输入激活技能”之类的项目专用功能，就加在这里。
 */
UCLASS()
class ARCROGUE_API UArcAbilitySystemComponent : public UAbilitySystemComponent
{
	GENERATED_BODY()
};
