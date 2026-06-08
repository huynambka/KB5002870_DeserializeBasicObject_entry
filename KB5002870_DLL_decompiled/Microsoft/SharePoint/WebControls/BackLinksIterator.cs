using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BackLinksIterator : FormComponent
{
	public override bool ComponentRequiresPostback => false;

	protected override string DefaultTemplateName => "BackLinksIterator";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (ControlTemplate == null)
		{
			throw new ArgumentException(SPResource.GetString("MissingControlTemplate"));
		}
		SPList list = base.List;
		if (list == null)
		{
			throw new SPException(SPResource.GetString("ListGone"));
		}
		SPListItem listItem = ListItem;
		if (listItem.ID == 0)
		{
			throw new SPException(SPResource.GetString("ItemGone"));
		}
		string text = null;
		if (listItem.File != null)
		{
			text = SPResourcePath.GetDecodedUrlOrDefault(listItem.File.ServerRelativePath);
		}
		else
		{
			if (listItem.Folder == null)
			{
				throw new SPException(SPResource.GetString("UnknownError"));
			}
			text = SPResourcePath.GetDecodedUrlOrDefault(listItem.Folder.ServerRelativePath);
		}
		if (listItem.Web == null)
		{
			throw new SPException(SPResource.GetString("NoWebException"));
		}
		string text2 = listItem.Web.ServerRelativeUrl;
		if (text2.EndsWith("/"))
		{
			text2 = text2.Substring(0, text2.Length - 1);
		}
		int length = text2.Length;
		string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.ServerRelativePath);
		int length2 = decodedUrlOrDefault.Length;
		Hashtable hashtable = new Hashtable();
		SPLinkCollection backwardLinks = listItem.BackwardLinks;
		foreach (SPLink item in backwardLinks)
		{
			string serverRelativeUrl = item.ServerRelativeUrl;
			if (hashtable[serverRelativeUrl] != null)
			{
				continue;
			}
			hashtable[serverRelativeUrl] = 1;
			if (serverRelativeUrl == text || !serverRelativeUrl.EndsWith(".aspx"))
			{
				continue;
			}
			string text3 = null;
			if (serverRelativeUrl.StartsWith(decodedUrlOrDefault + '/'))
			{
				text3 = serverRelativeUrl.Substring(length2 + 1);
			}
			else
			{
				if (!serverRelativeUrl.StartsWith(text2 + '/'))
				{
					continue;
				}
				text3 = serverRelativeUrl.Substring(length + 1);
			}
			string text4 = SPUtility.StripUrlFileExtension(text3);
			if (!string.IsNullOrEmpty(text4))
			{
				TemplateContainer templateContainer = new TemplateContainer();
				Controls.Add(templateContainer);
				ControlTemplate.InstantiateIn(templateContainer);
				HyperLink hyperLink = (HyperLink)templateContainer.FindControl("BackLink");
				if (hyperLink != null)
				{
					hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncode(serverRelativeUrl, allowHashParameter: false);
					hyperLink.Text = SPHttpUtility.HtmlEncode(text4);
				}
			}
		}
		SQM.DpIncrementOne(SQMDP.DATAID_WIKIINCLINKSPAGE);
	}
}
