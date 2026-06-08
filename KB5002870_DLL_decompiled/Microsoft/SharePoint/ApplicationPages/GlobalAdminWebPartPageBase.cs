using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class GlobalAdminWebPartPageBase : WebPartPage
{
	protected virtual bool AccessibleBySharePointAdminGroup => true;

	protected virtual bool AccessibleByDelegatedAdminGroup => false;

	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		SPUtilityInternal.EnsureNTAuthentication(((Control)(object)this).Context);
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		bool flag = true;
		if (AccessibleBySharePointAdminGroup)
		{
			flag = !local.CurrentUserIsAdministrator();
			if (flag && AccessibleByDelegatedAdminGroup)
			{
				SPAdministrationWebApplication local2 = SPAdministrationWebApplication.Local;
				if ((SPPersistedObject)null != (SPPersistedObject)(object)local2 && local2.CurrentUserIsDelegatedAdministrator())
				{
					flag = false;
				}
			}
		}
		else
		{
			SPRequestAny requestAny = SPFarm.RequestAny;
			try
			{
				if (requestAny == null)
				{
					throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
				}
				flag = !requestAny.Request.IsCurrentUserMachineAdmin();
			}
			finally
			{
				((IDisposable)requestAny)?.Dispose();
			}
		}
		if (flag)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException(SPResource.GetString("AdminVs401Message", new object[0])));
		}
		HideQuickLaunchHeaderAndFooter();
	}

	private void HideQuickLaunchHeaderAndFooter()
	{
		if (((Page)this).Master != null && ((Page)this).Master.FindControl("PlaceHolderLeftNavBar") is ContentPlaceHolder contentPlaceHolder)
		{
			if (contentPlaceHolder.FindControl("PlaceHolderQuickLaunchTop") is ContentPlaceHolder contentPlaceHolder2)
			{
				contentPlaceHolder2.Visible = false;
			}
			if (contentPlaceHolder.FindControl("PlaceHolderQuickLaunchBottom") is ContentPlaceHolder contentPlaceHolder3)
			{
				contentPlaceHolder3.Visible = false;
			}
		}
	}
}
