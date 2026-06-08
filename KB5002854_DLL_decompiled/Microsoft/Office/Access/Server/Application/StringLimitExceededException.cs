using System;

namespace Microsoft.Office.Access.Server.Application;

[Serializable]
internal class StringLimitExceededException : Exception
{
	internal StringLimitExceededException()
	{
	}
}
