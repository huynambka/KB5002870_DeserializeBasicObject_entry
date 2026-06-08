using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Base;

internal static class PlatformContextExtensions
{
	public static void SendTraceTag(this IPlatformContext context, uint ulsID, ULSCat catID, ULSTraceLevel traceLevel, string formatStr, params object[] attributeValues)
	{
		if (context != null && context.Error != null)
		{
			context.Error.SendTraceTag(ulsID, catID, traceLevel, formatStr, attributeValues);
		}
		else
		{
			ULS.SendTraceTag(ulsID, catID, traceLevel, formatStr, attributeValues);
		}
	}

	public static void AddGeneralErrorTag(this IPlatformContext context, uint ulsID, ULSCat catID, string name, PSErrorID errorNum, params object[] attributeValues)
	{
		if (context != null && context.Error != null)
		{
			context.Error.AddGeneralErrorTag(ulsID, catID, name, errorNum, attributeValues);
			return;
		}
		ULS.SendTraceTag(ulsID, catID, ULSTraceLevel.Medium, "AddGeneralErrorTag: errorNum = {0}, attributeValues = {1}", errorNum, string.Join(", ", attributeValues));
	}
}
