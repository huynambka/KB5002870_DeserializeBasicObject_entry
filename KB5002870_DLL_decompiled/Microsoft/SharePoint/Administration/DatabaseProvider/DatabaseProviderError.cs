using System;

namespace Microsoft.SharePoint.Administration.DatabaseProvider;

[Serializable]
public enum DatabaseProviderError
{
	UndefinedError,
	ServiceContextError,
	InvalidArgument,
	NotSupported
}
