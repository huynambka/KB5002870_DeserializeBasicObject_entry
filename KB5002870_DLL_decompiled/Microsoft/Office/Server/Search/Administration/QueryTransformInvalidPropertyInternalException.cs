using System;

namespace Microsoft.Office.Server.Search.Administration;

internal class QueryTransformInvalidPropertyInternalException : Exception
{
	internal string PropertyName { get; private set; }

	internal QueryTransformInvalidPropertyInternalException(string propertyName)
	{
		if (!string.IsNullOrEmpty(propertyName))
		{
			PropertyName = propertyName;
		}
		else
		{
			PropertyName = string.Empty;
		}
	}
}
