using System;

namespace Microsoft.Office.Access.Services.Proxy;

[Serializable]
internal class StringLimitExceededException : Exception
{
	internal StringLimitExceededException()
	{
	}
}
