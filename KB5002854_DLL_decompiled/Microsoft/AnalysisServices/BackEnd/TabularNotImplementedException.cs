using System;
using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

public class TabularNotImplementedException : NotImplementedException
{
	private static string GetMessage(string what)
	{
		if (!string.IsNullOrEmpty(what))
		{
			return string.Format(CultureInfo.InvariantCulture, what);
		}
		return "Not implemented";
	}

	public TabularNotImplementedException(string message = null)
		: base(GetMessage(message))
	{
	}

	public static void ThrowIfTabular(DataModelingSandbox sandbox, string message = null)
	{
		if (sandbox.IsTabularMetadata)
		{
			throw new TabularNotImplementedException(message);
		}
	}
}
