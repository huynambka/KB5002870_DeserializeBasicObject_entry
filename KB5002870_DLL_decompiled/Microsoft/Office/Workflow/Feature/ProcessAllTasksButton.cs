using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Workflow.Feature;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ProcessAllTasksButton : MenuItemTemplate
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		((MenuItemTemplate)this).OnInit(e);
		((MenuItemTemplate)this).MenuGroupId = 500;
		((MenuItemTemplate)this).Text = (string)HttpContext.GetGlobalResourceObject("dlc", "BulkWrk_ButtonName", CultureInfo.CurrentUICulture);
		((MenuItemTemplate)this).Description = (string)HttpContext.GetGlobalResourceObject("dlc", "BulkWrk_ButtonDescription", CultureInfo.CurrentUICulture);
		SPWeb web = SPContext.Current.Web;
		SPList list = SPContext.Current.List;
		if (web != null && list != null)
		{
			string text = web.ServerRelativeUrl;
			if (!text.EndsWith("/", StringComparison.Ordinal))
			{
				text += "/";
			}
			string text2 = text + SPUtility.GetLayoutsFolder(web) + "/bulkWrkTaskHandler.aspx?List=";
			((Control)(object)this).Visible = false;
			foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val = item;
				SPContentTypeId id = val.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
				{
					((Control)(object)this).Visible = true;
					break;
				}
			}
			if (((Control)(object)this).Visible)
			{
				string text3 = SPContext.Current.ListId.ToString("B").ToUpperInvariant();
				string text4 = SPContext.Current.ViewContext.ViewId.ToString("B").ToUpperInvariant();
				((MenuItemTemplate)this).ClientOnClickScript = "GoToPage('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(text2, true) + SPHttpUtility.UrlKeyValueEncode(text3) + "&View=" + SPHttpUtility.UrlKeyValueEncode(text4)) + "');";
				((MenuItemTemplate)this).ImageUrl = SPUtility.GetLayoutsFolder(web) + "/images/CompleteAllWFTasks.gif";
			}
		}
		else
		{
			((Control)(object)this).Visible = false;
		}
	}
}
