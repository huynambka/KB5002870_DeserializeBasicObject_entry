using System;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal class ExcelWACService : WACPreviewService
{
	protected override Stream GetWACResponseStream(HttpContext httpContext, SPFile spFile, out int contentLength, out string mimeType, params string[] args)
	{
		if (args.Length < 2)
		{
			throw new ArgumentException("Expected REST part and REST query in the argument list");
		}
		string extraUrlQueryString = string.Format(CultureInfo.InvariantCulture, "&wdRestPart={0}&wdRestQuery={1}", new object[2]
		{
			args[0],
			args[1]
		});
		return WACPreviewService.DoGetWacResponseStream(httpContext, spFile, SPWOPIAction.Rest, extraUrlQueryString, out contentLength, out mimeType);
	}
}
