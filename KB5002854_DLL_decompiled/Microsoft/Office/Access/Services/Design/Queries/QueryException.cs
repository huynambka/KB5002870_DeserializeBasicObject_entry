using System;

namespace Microsoft.Office.Access.Services.Design.Queries;

[Serializable]
internal class QueryException : ApplicationDesignException
{
	internal QueryException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
