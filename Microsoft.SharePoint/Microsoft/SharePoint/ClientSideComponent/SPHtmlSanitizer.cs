using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010B8 RID: 4280
	internal sealed class SPHtmlSanitizer
	{
		// Token: 0x0600AC6F RID: 44143 RVA: 0x004560FC File Offset: 0x004542FC
		internal static string SanitizeHtml(string inputHtml)
		{
			if (string.IsNullOrWhiteSpace(inputHtml))
			{
				return string.Empty;
			}
			object obj = null;
			string text;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPHtmlSanitizer.SPHtmlSanitizer", TaggingUtilities.ReserveTag(20997914U), TaggingUtilities.ReserveTag(20997915U), TaggingUtilities.ReserveTag(20997916U), SPLogType.Engagement, null))
			{
				try
				{
					DelegateControl delegateControl = new DelegateControl();
					delegateControl.ControlId = "SPHtmlSanitizerDelegateControl";
					delegateControl.CreateChildControlsInternal();
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("InputHtml", inputHtml);
					dictionary.Add("OutputHtml", string.Empty);
					delegateControl.CallFormSaveForChildren(dictionary);
					if (!dictionary.TryGetValue("OutputHtml", out obj))
					{
						ULS.SendTraceTag(20997917U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPHtmlSanitizer::SanitizeHtml HTML sanitization failed. Input html = {0}", new object[] { inputHtml });
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(20997918U, ULSCat.msoulscat_WSS_General, ex, "SPHtmlSanitizer::SPHtmlSanitizer : exception occurred. Input html = {0}", new object[] { inputHtml });
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20997919U), ex, null);
					obj = null;
				}
				text = obj as string;
			}
			return text;
		}

		// Token: 0x04006307 RID: 25351
		private const string InputHtml = "InputHtml";

		// Token: 0x04006308 RID: 25352
		private const string OutputHtml = "OutputHtml";
	}
}
