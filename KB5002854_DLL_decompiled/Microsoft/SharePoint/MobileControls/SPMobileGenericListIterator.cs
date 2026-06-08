using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGenericListIterator : SPMobileComponent
{
	private List<SPList> GenericLists = new List<SPList>();

	private List<SPList> DocumentLists = new List<SPList>();

	private List<SPList> PictureLists = new List<SPList>();

	public override string DefaultTemplateName => "MobileListIterator";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		foreach (SPList item in MobileContext.CachedListCollection)
		{
			if (string.IsNullOrEmpty(item.MobileDefaultViewUrl) || IsListExcluded(item))
			{
				continue;
			}
			if (item.BaseType == SPBaseType.GenericList)
			{
				GenericLists.Add(item);
			}
			if (item.BaseType == SPBaseType.DocumentLibrary)
			{
				if (item.BaseTemplate != SPListTemplateType.PictureLibrary)
				{
					DocumentLists.Add(item);
				}
				else
				{
					PictureLists.Add(item);
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		CreateLabelForLists(SPResource.GetString("mobile_listcategory_genericlists"), GenericLists);
		CreateLabelForLists(SPResource.GetString("mobile_listcategory_documents"), DocumentLists);
		CreateLabelForLists(SPResource.GetString("mobile_listcategory_pictures"), PictureLists);
	}

	private void CreateLabelForLists(string category, List<SPList> lists)
	{
		if (string.IsNullOrEmpty(category) || lists == null)
		{
			return;
		}
		SPMobileLabel sPMobileLabel = new SPMobileLabel();
		sPMobileLabel.Text = category;
		Controls.Add(sPMobileLabel);
		foreach (SPList list in lists)
		{
			SPMobileTemplateContainer sPMobileTemplateContainer = new SPMobileTemplateContainer();
			sPMobileTemplateContainer.List = list;
			sPMobileTemplateContainer.MobileDefaultViewUrl = list.MobileDefaultViewUrl;
			Template.InstantiateIn(sPMobileTemplateContainer);
			Controls.Add(sPMobileTemplateContainer);
			if (SPMobileUtility.SupportsTouchUserInterface(Context))
			{
				Controls.Add(new SPMobileLabel());
			}
		}
	}

	private bool IsListExcluded(SPList list)
	{
		if (list == null || list.Hidden)
		{
			return true;
		}
		if ((list.Flags & 0x10) != 0)
		{
			return true;
		}
		return false;
	}
}
