using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal static class SQMLroLogger
{
	internal enum OperationType
	{
		MoveWeb,
		MoveItem,
		CopyObjects,
		DeleteObjects
	}

	internal enum OperationResult
	{
		Success,
		Failed
	}

	private const int StreamValuePositions = 9;

	internal static void AddSqmStream(uint[] values)
	{
		if (values == null || values.Length != 9)
		{
			ULS.SendTraceTag(947467114u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SQMLroLogger: Data values not in correct format");
		}
		else
		{
			SQM.AddToStream(SQMDP.DATAID_CMSSMTOPERATIONSSTREAM, ref values);
		}
	}
}
