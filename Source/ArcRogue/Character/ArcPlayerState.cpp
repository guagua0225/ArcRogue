#include "Character/ArcPlayerState.h"
#include "AbilitySystem/ArcAbilitySystemComponent.h"

AArcPlayerState::AArcPlayerState()
{
	// 【你来写 4】在构造函数里：
	//   1. 创建 ASC 子对象
	//   2. 让 ASC 开启复制
	//   3. 复制模式设成 Mixed
	//   4. 把 PlayerState 的网络更新频率调到 100（默认很低，属性同步会慢）
}

// 【你来写 5】接口函数的实现：返回 ASC
