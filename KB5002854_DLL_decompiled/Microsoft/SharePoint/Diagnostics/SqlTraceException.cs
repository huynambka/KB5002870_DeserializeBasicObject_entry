using System;

namespace Microsoft.SharePoint.Diagnostics;

internal class SqlTraceException : Exception
{
	internal SqlTraceException(string description)
		: base(description)
	{
	}
}
