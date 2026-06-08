using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardWhereaboutListCurrentGroupLabel : SPMobileComponent
{
	private SPMobileLabel m_label;

	private WhereaboutsWebPart m_sharedWhereaboutsWebPart;

	private SPMobileLabel LabelControl
	{
		get
		{
			if (m_label == null)
			{
				m_label = new SPMobileLabel
				{
					BreakAfter = BreakAfter
				};
			}
			return m_label;
		}
	}

	private WhereaboutsWebPart SharedWhereaboutsWebPart
	{
		get
		{
			if (m_sharedWhereaboutsWebPart == null)
			{
				Control control = SPMobileUtility.FindControl("__Whereabout_SharedComponent", base.Form);
				if (control is SPMobileWhereaboutSharedComponent sPMobileWhereaboutSharedComponent)
				{
					m_sharedWhereaboutsWebPart = sPMobileWhereaboutSharedComponent.TopPageWhereaboutsWebPart;
				}
			}
			return m_sharedWhereaboutsWebPart;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		int currentGroupId = GroupBoardMobileUtility.GetCurrentGroupId(SharedWhereaboutsWebPart);
		if (currentGroupId == -1)
		{
			return;
		}
		Controls.Clear();
		if (currentGroupId == -2)
		{
			LabelControl.Text = SPResource.GetString("AllUsers");
		}
		else
		{
			GbwPickerEntity gbwPickerEntity = new GbwPickerEntity(Web, currentGroupId);
			if (gbwPickerEntity != null)
			{
				if (gbwPickerEntity.Type == GbwPickerEntityTypes.SPUser)
				{
					LabelControl.Text = GetUser(Web, gbwPickerEntity.Id).Name;
				}
				else if (gbwPickerEntity.Type == GbwPickerEntityTypes.Organization)
				{
					LabelControl.Text = gbwPickerEntity.DisplayText;
				}
			}
		}
		Controls.Add(LabelControl);
	}

	private SPUserCollection GetSiteUsers(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		return web.SiteUsers;
	}

	private SPUser GetUser(SPWeb web, int ID)
	{
		SPUser result = null;
		try
		{
			SPUserCollection siteUsers = GetSiteUsers(web);
			result = siteUsers.GetByID(ID);
		}
		catch (SPException)
		{
		}
		return result;
	}
}
