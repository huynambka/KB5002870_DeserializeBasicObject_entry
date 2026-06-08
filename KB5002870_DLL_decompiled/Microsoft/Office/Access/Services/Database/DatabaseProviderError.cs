using System;

namespace Microsoft.Office.Access.Services.Database;

[Serializable]
public enum DatabaseProviderError
{
	UndefinedError,
	ServiceContextError,
	InvalidArgument,
	NotSupported
}
