using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024C7 RID: 9415
	internal class SPWorkflowUtility
	{
		// Token: 0x17006E35 RID: 28213
		// (get) Token: 0x0601703A RID: 94266 RVA: 0x008C8098 File Offset: 0x008C6298
		private static string StrFont
		{
			get
			{
				return SPResource.GetString("WorkflowTaskEmailFont", new object[0]);
			}
		}

		// Token: 0x0601703B RID: 94267 RVA: 0x008C80AC File Offset: 0x008C62AC
		internal static string StrFormattedForEmail(string str)
		{
			return string.Concat(new string[]
			{
				"<div style=\"font: ",
				SPWorkflowUtility.StrFont,
				"\">",
				str,
				"</div>"
			});
		}

		// Token: 0x0601703C RID: 94268 RVA: 0x008C80EC File Offset: 0x008C62EC
		internal static string StrConditional(string strUpLevel, string strDownLevel)
		{
			return string.Concat(new string[] { "<!--[if gte mso 12]>", strUpLevel, "<![endif]--><![if !(gte mso 12)]>", strDownLevel, "<![endif]>" });
		}

		// Token: 0x0601703D RID: 94269 RVA: 0x008C8128 File Offset: 0x008C6328
		internal static string StrUrlDispFormTask(SPWeb web, SPList list, string strID)
		{
			SPForm spform = list.Forms[PAGETYPE.PAGE_DISPLAYFORM];
			return string.Concat(new object[] { web.Url, '/', spform.Url, "?ID=", strID });
		}

		// Token: 0x0601703E RID: 94270 RVA: 0x008C8178 File Offset: 0x008C6378
		internal static string StrDirectionAttribForListDirection(string strDirection)
		{
			string text;
			if (strDirection == "ltr")
			{
				text = "dir=ltr";
			}
			else if (strDirection == "rtl")
			{
				text = "dir=rtl";
			}
			else
			{
				text = "dir=" + SPResource.GetString("DirectionDirValue", new object[0]);
			}
			return text;
		}

		// Token: 0x0601703F RID: 94271 RVA: 0x008C81D0 File Offset: 0x008C63D0
		internal static string StrFormattedEmailBody(string strDirection, string strRow1, string strRow2, string strRow3, string strTrailing)
		{
			string text = SPWorkflowUtility.StrDirectionAttribForListDirection(strDirection);
			string @string = SPResource.GetString("WorkflowTaskEmailTitleFont", new object[0]);
			if (strRow3 != null)
			{
				strRow3 = "<tr class=\"footer\"><td class=\"footer\">" + strRow3 + "</td></tr>\n";
			}
			object[] array = new object[]
			{
				text,
				SPWorkflowUtility.StrFont,
				@string,
				strRow1,
				strRow2,
				strRow3,
				strTrailing
			};
			return string.Format(CultureInfo.InvariantCulture, "<html>\n  <head>\n    <style>\ntable.mail\n{{\n    border-collapse:collapse; width:100%;\n    font: {1};\n}}\n\ntd.header {{ background:#F8F8F9; border:1px solid #E8EAEC;              padding: 12pt 10px 20px 10px; font: {2}}}\ntd.body {{ border-top:1px solid #E8EAEC; border-bottom:1px solid #E8EAEC; padding: 12pt 10px 24pt 10px; }}\ntd.footer {{ border-top:1px solid #E8EAEC; border-bottom:1px solid #9CA3AD; padding: 4pt 10px 4pt 10px; }}\na {{ color:#003399; text-decoration:none; }}\na:visited {{ color:#aa00aa; }}.bodytext\n{{\n    font: {1};\n    color: #000000;\n}}\n\n    </style>\n  </head>\n  <body class=\"bodytext\">\n    <table class=\"mail\" cellspacing=\"0\" {0}>\n      <tr class=\"header\">\n        <td class=\"header\">{3}</td>\n      </tr>\n      <tr class=\"body\">\n        <td class=\"body\">{4}</td>\n      </tr>\n      {5}\n    </table>\n    {6}\n  </body>\n</html>", array);
		}

		// Token: 0x06017040 RID: 94272 RVA: 0x008C8244 File Offset: 0x008C6444
		internal static void TraceChannelException(Exception e)
		{
			ULS.SendTraceTag(926049650U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { e.ToString() });
		}

		// Token: 0x06017041 RID: 94273 RVA: 0x008C8278 File Offset: 0x008C6478
		internal static bool IsRunOption(int runOpt, int checkOpt)
		{
			return (runOpt & checkOpt) == checkOpt;
		}

		// Token: 0x06017042 RID: 94274 RVA: 0x008C8280 File Offset: 0x008C6480
		internal static bool IsRunOption(SPWorkflowRunOptions runOpt, SPWorkflowRunOptionsInternal checkOpt)
		{
			return SPWorkflowUtility.IsRunOption((int)runOpt, (int)checkOpt);
		}

		// Token: 0x06017043 RID: 94275 RVA: 0x008C8289 File Offset: 0x008C6489
		internal static bool IsRunOption(SPWorkflowRunOptionsInternal runOpt, SPWorkflowRunOptionsInternal checkOpt)
		{
			return SPWorkflowUtility.IsRunOption((int)runOpt, (int)checkOpt);
		}

		// Token: 0x06017044 RID: 94276 RVA: 0x008C8292 File Offset: 0x008C6492
		internal static bool ValidateRunOptions(int runOpt)
		{
			return (!SPWorkflowUtility.IsRunOption(runOpt, 4) || SPWorkflowUtility.IsRunOption(runOpt, 2)) && SPWorkflowUtility.IsRunOption(runOpt, 4) != SPWorkflowUtility.IsRunOption(runOpt, 1);
		}

		// Token: 0x0400EF30 RID: 61232
		internal const int k_cchTextFieldMost = 255;

		// Token: 0x0400EF31 RID: 61233
		private const string k_strTemplate = "<html>\n  <head>\n    <style>\ntable.mail\n{{\n    border-collapse:collapse; width:100%;\n    font: {1};\n}}\n\ntd.header {{ background:#F8F8F9; border:1px solid #E8EAEC;              padding: 12pt 10px 20px 10px; font: {2}}}\ntd.body {{ border-top:1px solid #E8EAEC; border-bottom:1px solid #E8EAEC; padding: 12pt 10px 24pt 10px; }}\ntd.footer {{ border-top:1px solid #E8EAEC; border-bottom:1px solid #9CA3AD; padding: 4pt 10px 4pt 10px; }}\na {{ color:#003399; text-decoration:none; }}\na:visited {{ color:#aa00aa; }}.bodytext\n{{\n    font: {1};\n    color: #000000;\n}}\n\n    </style>\n  </head>\n  <body class=\"bodytext\">\n    <table class=\"mail\" cellspacing=\"0\" {0}>\n      <tr class=\"header\">\n        <td class=\"header\">{3}</td>\n      </tr>\n      <tr class=\"body\">\n        <td class=\"body\">{4}</td>\n      </tr>\n      {5}\n    </table>\n    {6}\n  </body>\n</html>";
	}
}
