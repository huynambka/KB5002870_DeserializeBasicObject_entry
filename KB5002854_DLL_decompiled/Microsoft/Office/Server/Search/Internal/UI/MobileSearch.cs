using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.MobileControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class MobileSearch : SPMobilePage
{
	protected SPMobileControlContainer SearchBody;

	protected MobileSearchControls SearchControls;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((SPMobilePage)this).RightsRequired | 0x20000);

	protected override void OnLoad(EventArgs e)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		((MobilePage)this).OnLoad(e);
		((MobilePage)this).ActiveForm.Title = StringResourceManager.GetString(LocStringId.MobileSearch_SearchTitle);
		try
		{
			SearchServiceApplicationProxy searchServiceApplicationProxy = MobileSearchCommon.GetSearchServiceApplicationProxy();
			if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
			{
				return;
			}
		}
		catch (SearchServiceNotFoundException)
		{
			throw new SPException(StringResourceManager.GetString(LocStringId.MobileSearch_NoSearchServiceProxy));
		}
		SearchControls = new MobileSearchControls();
		SearchControls.Create(((Control)(object)SearchBody).Controls);
	}
}
