using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ListFormPageTitle : SPControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("ListFormPageTitle Control Render"))
		{
			SPFormContext formContext = SPContext.Current.FormContext;
			SPList list = SPContext.Current.List;
			if (SPContext.Current.InSavePostBack || formContext == null || list == null)
			{
				return;
			}
			output.Write(SPHttpUtility.HtmlEncode(list.Title));
			if (formContext.FormMode == SPControlMode.New)
			{
				output.Write(" - ");
				output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("NewFormTitleNewItem")));
				return;
			}
			SPListItem listItem = SPContext.Current.ListItem;
			if (list == null || listItem == null)
			{
				return;
			}
			if (list.AllowContentTypes && listItem.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.Link))
			{
				string text = ParseUrlTitle((string)listItem.GetValue("URL", bThrowException: false));
				if (!string.IsNullOrEmpty(text))
				{
					output.Write(" - ");
					output.Write(SPHttpUtility.HtmlEncode(SPUtility.SummarizeText(text, 40)));
				}
			}
			else if (SPContext.Current.ItemId == 0)
			{
				if (formContext.FormMode == SPControlMode.Display)
				{
					output.Write(" - ");
					output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("DisplayFormTitleViewItem")));
				}
				else if (formContext.FormMode == SPControlMode.Edit)
				{
					output.Write(" - ");
					output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("EditFormTitleEditItem")));
				}
			}
			else if (list.BaseType == SPBaseType.DocumentLibrary)
			{
				if (list.BaseTemplate != SPListTemplateType.WebPageLibrary && list.BaseTemplate != SPListTemplateType.PictureLibrary)
				{
					output.Write(" - ");
					output.Write(SPHttpUtility.HtmlEncode(SPUtility.SummarizeText(listItem.Name, 40)));
				}
			}
			else
			{
				output.Write(" - ");
				string text2 = null;
				text2 = ((!list.HasExternalDataSource) ? listItem.Title : SPExternalList.GetEntityName(list));
				output.Write(SPHttpUtility.HtmlEncode(SPUtility.SummarizeText(text2, 40)));
			}
		}
	}

	private static string ParseUrlTitle(string sUrl)
	{
		string result = null;
		if (!string.IsNullOrEmpty(sUrl))
		{
			int num = sUrl.IndexOf(',');
			if (num > -1 && num < sUrl.Length - 1)
			{
				return sUrl.Substring(num + 1);
			}
		}
		return result;
	}
}
