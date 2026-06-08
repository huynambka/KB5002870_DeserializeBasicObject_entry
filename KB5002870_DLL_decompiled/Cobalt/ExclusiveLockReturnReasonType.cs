namespace Cobalt;

[AutoRandomEnum]
public enum ExclusiveLockReturnReasonType : uint
{
	[ExcludeFromRandom]
	None,
	CoauthoringDisabled,
	CheckedOutByCurrentUser,
	CurrentUserHasExclusiveLock
}
