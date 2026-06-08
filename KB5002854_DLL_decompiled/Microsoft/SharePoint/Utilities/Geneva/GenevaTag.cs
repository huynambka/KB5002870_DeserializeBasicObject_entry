using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities.Geneva;

internal class GenevaTag : IGenevaTag
{
	public SPComponentId Component { get; private set; }

	public SPFeatureId Feature { get; private set; }

	public SPOperationId Operation { get; private set; }

	public GenevaTag(string operationIdStr)
	{
		Operation = TryParseGenevaEnumId<SPOperationId>(operationIdStr);
		SetProperitesByOperationStr(operationIdStr);
	}

	public GenevaTag(SPOperationId operationId)
	{
		Operation = operationId;
		SetProperitesByOperationStr(operationId.ToString());
	}

	private void SetProperitesByOperationStr(string operationIdStr)
	{
		int num = -1;
		int num2 = -1;
		if (!string.IsNullOrWhiteSpace(operationIdStr))
		{
			num = operationIdStr.IndexOf('_');
			num2 = operationIdStr.IndexOf('_', num + 1);
		}
		string input = ((num > 0) ? operationIdStr.Substring(0, num) : null);
		string input2 = ((num2 > 0) ? operationIdStr.Substring(0, num2) : null);
		Component = TryParseGenevaEnumId<SPComponentId>(input);
		Feature = TryParseGenevaEnumId<SPFeatureId>(input2);
	}

	private static T TryParseGenevaEnumId<T>(string input)
	{
		try
		{
			return string.IsNullOrWhiteSpace(input) ? default(T) : ((T)Enum.Parse(typeof(T), input, ignoreCase: true));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24916510u, GenevaLogger.GetULSCat(), ULSTraceLevel.Unexpected, "Parse '{0}' to GenevaId failed for {1}", input, ex);
			return default(T);
		}
	}
}
