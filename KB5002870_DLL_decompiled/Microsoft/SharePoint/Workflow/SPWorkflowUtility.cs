using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowUtility
{
	internal const int k_cchTextFieldMost = 255;

	private const string k_strTemplate = "<html>\n  <head>\n    <style>\ntable.mail\n{{\n    border-collapse:collapse; width:100%;\n    font: {1};\n}}\n\ntd.header {{ background:#F8F8F9; border:1px solid #E8EAEC;              padding: 12pt 10px 20px 10px; font: {2}}}\ntd.body {{ border-top:1px solid #E8EAEC; border-bottom:1px solid #E8EAEC; padding: 12pt 10px 24pt 10px; }}\ntd.footer {{ border-top:1px solid #E8EAEC; border-bottom:1px solid #9CA3AD; padding: 4pt 10px 4pt 10px; }}\na {{ color:#003399; text-decoration:none; }}\na:visited {{ color:#aa00aa; }}.bodytext\n{{\n    font: {1};\n    color: #000000;\n}}\n\n    </style>\n  </head>\n  <body class=\"bodytext\">\n    <table class=\"mail\" cellspacing=\"0\" {0}>\n      <tr class=\"header\">\n        <td class=\"header\">{3}</td>\n      </tr>\n      <tr class=\"body\">\n        <td class=\"body\">{4}</td>\n      </tr>\n      {5}\n    </table>\n    {6}\n  </body>\n</html>";

	private static string StrFont => SPResource.GetString("WorkflowTaskEmailFont");

	internal static string StrFormattedForEmail(string str)
	{
		return "<div style=\"font: " + StrFont + "\">" + str + "</div>";
	}

	internal static string StrConditional(string strUpLevel, string strDownLevel)
	{
		return "<!--[if gte mso 12]>" + strUpLevel + "<![endif]--><![if !(gte mso 12)]>" + strDownLevel + "<![endif]>";
	}

	internal static string StrUrlDispFormTask(SPWeb web, SPList list, string strID)
	{
		SPForm sPForm = list.Forms[PAGETYPE.PAGE_DISPLAYFORM];
		return web.Url + '/' + sPForm.Url + "?ID=" + strID;
	}

	internal static string StrDirectionAttribForListDirection(string strDirection)
	{
		string text = null;
		if (strDirection == "ltr")
		{
			return "dir=ltr";
		}
		if (strDirection == "rtl")
		{
			return "dir=rtl";
		}
		return "dir=" + SPResource.GetString("DirectionDirValue");
	}

	internal static string StrFormattedEmailBody(string strDirection, string strRow1, string strRow2, string strRow3, string strTrailing)
	{
		string text = StrDirectionAttribForListDirection(strDirection);
		string text2 = SPResource.GetString("WorkflowTaskEmailTitleFont");
		if (strRow3 != null)
		{
			strRow3 = "<tr class=\"footer\"><td class=\"footer\">" + strRow3 + "</td></tr>\n";
		}
		object[] args = new object[7] { text, StrFont, text2, strRow1, strRow2, strRow3, strTrailing };
		return string.Format(CultureInfo.InvariantCulture, "<html>\n  <head>\n    <style>\ntable.mail\n{{\n    border-collapse:collapse; width:100%;\n    font: {1};\n}}\n\ntd.header {{ background:#F8F8F9; border:1px solid #E8EAEC;              padding: 12pt 10px 20px 10px; font: {2}}}\ntd.body {{ border-top:1px solid #E8EAEC; border-bottom:1px solid #E8EAEC; padding: 12pt 10px 24pt 10px; }}\ntd.footer {{ border-top:1px solid #E8EAEC; border-bottom:1px solid #9CA3AD; padding: 4pt 10px 4pt 10px; }}\na {{ color:#003399; text-decoration:none; }}\na:visited {{ color:#aa00aa; }}.bodytext\n{{\n    font: {1};\n    color: #000000;\n}}\n\n    </style>\n  </head>\n  <body class=\"bodytext\">\n    <table class=\"mail\" cellspacing=\"0\" {0}>\n      <tr class=\"header\">\n        <td class=\"header\">{3}</td>\n      </tr>\n      <tr class=\"body\">\n        <td class=\"body\">{4}</td>\n      </tr>\n      {5}\n    </table>\n    {6}\n  </body>\n</html>", args);
	}

	internal static void TraceChannelException(Exception e)
	{
		ULS.SendTraceTag(926049650u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", e.ToString());
	}

	internal static bool IsRunOption(int runOpt, int checkOpt)
	{
		return (runOpt & checkOpt) == checkOpt;
	}

	internal static bool IsRunOption(SPWorkflowRunOptions runOpt, SPWorkflowRunOptionsInternal checkOpt)
	{
		return IsRunOption((int)runOpt, (int)checkOpt);
	}

	internal static bool IsRunOption(SPWorkflowRunOptionsInternal runOpt, SPWorkflowRunOptionsInternal checkOpt)
	{
		return IsRunOption((int)runOpt, (int)checkOpt);
	}

	internal static bool ValidateRunOptions(int runOpt)
	{
		if (IsRunOption(runOpt, 4) && !IsRunOption(runOpt, 2))
		{
			return false;
		}
		if (IsRunOption(runOpt, 4) == IsRunOption(runOpt, 1))
		{
			return false;
		}
		return true;
	}
}
