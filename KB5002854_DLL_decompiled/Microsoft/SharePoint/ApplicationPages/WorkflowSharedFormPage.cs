using System;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class WorkflowSharedFormPage : LayoutsPageBase
{
	private string SubstringOuter(string content, string start, string end, ref int offset)
	{
		if (offset < 0)
		{
			return string.Empty;
		}
		int num = content.IndexOf(start, offset, StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return string.Empty;
		}
		int num2 = content.IndexOf(end, num, StringComparison.OrdinalIgnoreCase);
		if (num2 < 0)
		{
			return string.Empty;
		}
		offset = num2 + end.Length;
		return content.Substring(num, num2 + end.Length - num);
	}

	private string GetInnerContent(SPWeb retrieveWeb, string formUri)
	{
		string text = "";
		string text2 = "";
		string fileAsString = retrieveWeb.GetFileAsString(formUri);
		int offset = 0;
		string text3 = SubstringOuter(fileAsString, "<%@", "%>", ref offset);
		while (!string.IsNullOrEmpty(text3))
		{
			if (text3.IndexOf("import ", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("register ", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				text += text3;
			}
			text3 = SubstringOuter(fileAsString, "<%@", "%>", ref offset);
		}
		SubstringOuter(fileAsString, "PlaceHolderMain", ">", ref offset);
		int num = offset;
		while (!string.IsNullOrEmpty(SubstringOuter(fileAsString, "<asp:Content", "</asp:Content", ref offset)))
		{
		}
		offset = fileAsString.IndexOf("</asp:Content", offset, StringComparison.OrdinalIgnoreCase);
		if (num >= 0 && offset >= 0)
		{
			text2 = fileAsString.Substring(num, offset - num);
		}
		return text + text2;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(594613834u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "Someone tried to access sharedwfform.aspx. Aborting.");
		HttpContext.Current.Request.Abort();
		throw new SPExperimentalFeatureException("This feature is no longer supported.");
	}
}
