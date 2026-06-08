using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WssNavPage : PJWebPage
{
	protected Literal idPageDescription;

	protected Guid projectGuid;

	protected int listType;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		projectGuid = new Guid(((Page)(object)this).Request.QueryString["Project"]);
		if (((Page)(object)this).Request.QueryString["WSSListType"] != null)
		{
			int.TryParse(((Page)(object)this).Request.QueryString["WSSListType"], out listType);
		}
		string qS = GetQS("View");
		bool flag = ((Page)(object)this).Request.QueryString["Task"] != null;
		Guid taskUid = (flag ? new Guid(((Page)(object)this).Request.QueryString["Task"]) : Guid.Empty);
		if (flag)
		{
			string text = base.PjContext.PSI.PWAWebService.ProjectGetTaskItemLink(projectGuid, taskUid);
			if (string.IsNullOrEmpty(text))
			{
				idPageDescription.Text = PJUtility.GetLocalizedString("LIBRARY_WSSNAV_NO_SHAREPOINT_ITEM_CONFIGURED_TEXT");
				return;
			}
			if (((Page)(object)this).Request.QueryString["ShowRelatedItems"] == "1")
			{
				text += "&ShowRelatedItems=1";
			}
			((Page)(object)this).Response.Redirect(text);
		}
		string text2 = ((Page)(object)this).Request.QueryString["WSSLayoutPage"];
		ProjectWSSInfoDataSet projectWSSInfoDataSet = base.PjContext.PSI.WssInteropWebService.ReadWssData(projectGuid);
		if (projectWSSInfoDataSet != null && projectWSSInfoDataSet.ProjWssInfo.Rows.Count > 0)
		{
			ProjectWSSInfoDataSet.ProjWssInfoRow projWssInfoRow = projectWSSInfoDataSet.ProjWssInfo[0];
			string text3 = projWssInfoRow.PROJECT_WORKSPACE_URL;
			if (!string.IsNullOrEmpty(text2))
			{
				switch (text2.ToLower())
				{
				case "user.aspx":
				case "aclinv.aspx?isdlg=1":
					((Page)(object)this).Response.Redirect(SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(text3, SPUtility.GetLayoutsFolder(base.PjContext.Site)), text2));
					return;
				}
				ULS.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, "Received unexpected value in query param 'WSSLayoutPage' in WssNav URL: {0}", text2);
			}
			if (text3 == string.Empty)
			{
				text3 = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority) + "/" + projectGuid.ToString();
			}
			if (!flag)
			{
				switch (listType)
				{
				case 101:
					text3 = projWssInfoRow.PROJECT_DOCUMENTS_URL;
					break;
				case 1100:
					text3 = projWssInfoRow.PROJECT_ISSUES_URL;
					break;
				case 1101:
					text3 = projWssInfoRow.PROJECT_RISKS_URL;
					break;
				case 1104:
					text3 = projWssInfoRow.PROJECT_COMMITMENTS_URL;
					break;
				}
				if (qS != null && qS != string.Empty)
				{
					if ("MyItems".Equals(qS, StringComparison.OrdinalIgnoreCase))
					{
						string oldValue = text3.Substring(text3.LastIndexOf('/') + 1);
						text3 = text3.Replace(oldValue, qS + ".aspx");
					}
					else
					{
						ULS.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, "Received unexpected value in query param 'View' in WssNav URL: {0}", qS);
					}
				}
				((Page)(object)this).Response.Redirect(text3);
			}
		}
		LogUserEngagement("WssNav");
	}
}
