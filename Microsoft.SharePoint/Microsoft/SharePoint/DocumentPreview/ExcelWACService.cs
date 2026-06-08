using System;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A03 RID: 6659
	internal class ExcelWACService : WACPreviewService
	{
		// Token: 0x06010C44 RID: 68676 RVA: 0x0067CC50 File Offset: 0x0067AE50
		protected override Stream GetWACResponseStream(HttpContext httpContext, SPFile spFile, out int contentLength, out string mimeType, params string[] args)
		{
			if (args.Length < 2)
			{
				throw new ArgumentException("Expected REST part and REST query in the argument list");
			}
			string text = string.Format(CultureInfo.InvariantCulture, "&wdRestPart={0}&wdRestQuery={1}", new object[]
			{
				args[0],
				args[1]
			});
			return WACPreviewService.DoGetWacResponseStream(httpContext, spFile, SPWOPIAction.Rest, text, out contentLength, out mimeType);
		}
	}
}
