namespace Microsoft.SharePoint;

internal enum SPFeatureDependencyErrorBehavior
{
	Uninitialized,
	ThrowOnFirstError,
	CollectAllErrorsAndWarn,
	IgnoreAllErrors
}
