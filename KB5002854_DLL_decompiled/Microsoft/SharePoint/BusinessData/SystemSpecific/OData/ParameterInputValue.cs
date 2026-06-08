using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class ParameterInputValue
{
	public string ParameterName { get; set; }

	public IParameter Parameter { get; set; }

	public object Value { get; set; }

	public static int Comparer(ParameterInputValue s1, ParameterInputValue s2)
	{
		string parameterName = s1.ParameterName;
		string parameterName2 = s2.ParameterName;
		if (parameterName == null)
		{
			if (parameterName2 == null)
			{
				return 0;
			}
			return -1;
		}
		if (parameterName2 == null)
		{
			return 1;
		}
		int num = parameterName2.Length.CompareTo(parameterName.Length);
		if (num != 0)
		{
			return num;
		}
		return string.Compare(parameterName, parameterName2, StringComparison.OrdinalIgnoreCase);
	}
}
