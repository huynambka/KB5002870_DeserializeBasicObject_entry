using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileWikiTextPageNavigation : SPMobileLinkNavigation
{
	protected override bool DisplayNavigation
	{
		get
		{
			if (!(base.MobilePage is WebPartMobilePage webPartMobilePage))
			{
				return false;
			}
			try
			{
				ListItem = webPartMobilePage.TargetItem;
			}
			catch (FileNotFoundException)
			{
				return false;
			}
			if (ListItem != null && AllowView(ListItem))
			{
				SPList parentList = ListItem.ParentList;
				if (parentList.BaseTemplate == SPListTemplateType.WebPageLibrary)
				{
					return SPMobileUtility.ContainsWikiText(ListItem);
				}
			}
			return false;
		}
	}

	protected override string GenerateUrl()
	{
		return SPMobileUtility.GetMobileUrlForTextOnlyWiki(ListItem);
	}
}
