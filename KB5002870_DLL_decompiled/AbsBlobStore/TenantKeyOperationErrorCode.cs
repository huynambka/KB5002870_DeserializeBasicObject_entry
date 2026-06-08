namespace AbsBlobStore;

public enum TenantKeyOperationErrorCode
{
	Uninitialized,
	Unknown,
	Nil,
	Canceled,
	Forbidden,
	ServiceUnavailable,
	NotFound,
	Incompatible,
	DuplicatePrimaryUri,
	DuplicateSecondaryUri,
	SamePrimarySecondaryUri,
	NotInRecoveryMode,
	InRecoveryMode
}
