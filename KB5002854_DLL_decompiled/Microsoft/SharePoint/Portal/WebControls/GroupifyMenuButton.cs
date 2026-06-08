using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class GroupifyMenuButton : WebControl
{
	private static readonly Guid dontGroupifyRegionRestrictedSites = new Guid("0F28A826-3255-4DA1-B223-D701E832129F");

	protected override void CreateChildControls()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		checked
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Put Connect Group menu button into site actions", TaggingUtilities.ReserveTag(24384014u), TaggingUtilities.ReserveTag(24384015u), TaggingUtilities.ReserveTag(24384016u), (SPLogType)0);
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupifyMenuButton))
			{
				if (SPContext.Current.Web.CurrentUser.IsSiteAdmin)
				{
					if (SPContext.Current.Web.IsRootWeb)
					{
						if (SPContext.Current.Web.Site.CompatibilityLevel >= 15)
						{
							SPWeb web = SPContext.Current.Web;
							if (web.ServerRelativeUrl != "/")
							{
								MenuItemTemplate val = new MenuItemTemplate();
								val.Text = SPUtility.GetLocalizedString("$Resources:spscore,GroupifyMenuButton_ButtonTitle", "core", (uint)CultureInfo.CurrentUICulture.LCID);
								((Control)(object)val).ID = "GroupifyMenuButton";
								val.ClientOnClickScript = "CreatePanel('" + web.Url + "/_layouts/creategroup.aspx?mode=connectgroup')";
								val.Description = SPUtility.GetLocalizedString("$Resources:spscore,GroupifyMenuButton_ButtonDescription", "core", (uint)CultureInfo.CurrentUICulture.LCID);
								val.Sequence = 80;
								Controls.Add((Control)(object)val);
								sPReliabilityMonitor.Success();
							}
							else
							{
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36446411u), "Web is the root web.");
							}
						}
						else
						{
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24473885u), "Site is in 14 mode.");
						}
					}
					else
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24384017u), "User is not admin.");
					}
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24384018u), "Web is not RootWeb.");
				}
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24384019u), "Flight is not enabled.");
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		base.OnLoad(e);
	}
}
