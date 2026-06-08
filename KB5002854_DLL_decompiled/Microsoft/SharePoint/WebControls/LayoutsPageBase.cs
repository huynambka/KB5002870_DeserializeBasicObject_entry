using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class LayoutsPageBase : UnsecuredLayoutsPageBase
{
	[Flags]
	protected enum RightsCheckModes
	{
		None = 0,
		OnPreInit = 1,
		OnLoadComplete = 2
	}

	public static readonly SPBasePermissions DefaultLayoutsRights = SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages;

	private SPSecurableObject m_PageTarget;

	private RightsCheckModes m_rightsCheckMode = RightsCheckModes.OnLoadComplete;

	protected virtual bool EnsureTenantAdministratorAllowed => false;

	protected ISecurableObject PageTarget
	{
		get
		{
			return PageTargetSecurableObject;
		}
		set
		{
			PageTargetSecurableObject = value as SPSecurableObject;
		}
	}

	protected SPSecurableObject PageTargetSecurableObject
	{
		get
		{
			if (m_PageTarget == null)
			{
				m_PageTarget = base.Web;
			}
			return m_PageTarget;
		}
		set
		{
			m_PageTarget = value;
			SPContext.Current.UpdateContextFromTarget(value);
		}
	}

	protected virtual bool RequireDefaultLayoutsRights => true;

	protected RightsCheckModes RightsCheckMode
	{
		get
		{
			return m_rightsCheckMode;
		}
		set
		{
			m_rightsCheckMode = value;
		}
	}

	protected virtual SPBasePermissions RightsRequired => DefaultLayoutsRights;

	protected virtual bool RequireSiteAdministrator => false;

	protected override bool ShouldLoadSPFramework
	{
		get
		{
			if (!base.IsClientRender)
			{
				return false;
			}
			bool flag = !SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant") && ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CustomActionsInModernPage)) || SPClientSideFrameworkFlights.IsTenantDevSite());
			bool flag2 = flag && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "loadSpfx");
			Guid[] pageCustomActionClientSideComponentIds = base.PageCustomActionClientSideComponentIds;
			bool result = flag && pageCustomActionClientSideComponentIds != null && pageCustomActionClientSideComponentIds.Length > 0;
			if (!flag2)
			{
				return result;
			}
			return true;
		}
	}

	protected virtual bool SupportsReadOnlySite => true;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		base.OnPreInit(e);
		if (!IsClientRenderBasedContent && (RightsCheckMode & RightsCheckModes.OnPreInit) != RightsCheckModes.None)
		{
			CheckRights();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		base.OnLoadComplete(e);
		if (!IsClientRenderBasedContent && (RightsCheckMode & RightsCheckModes.OnLoadComplete) != RightsCheckModes.None)
		{
			CheckRights();
		}
	}

	protected void CheckRights()
	{
		if (EnsureTenantAdministratorAllowed && SPTenantAdmin.IsCurrentUserTenantAdministrator())
		{
			return;
		}
		bool flag = SPContext.Current.Web.CurrentUser?.IsSiteAuditor ?? false;
		if (!RequireSiteAdministrator && !flag)
		{
			if (PageTarget == null)
			{
				PageTarget = base.Web;
			}
			SPBasePermissions sPBasePermissions = RightsRequired;
			if (RequireDefaultLayoutsRights)
			{
				sPBasePermissions |= DefaultLayoutsRights;
			}
			flag = PageTarget.DoesUserHavePermissions(sPBasePermissions);
		}
		if (flag && !SupportsReadOnlySite && base.Site != null)
		{
			flag = !base.Site.ReadOnly;
		}
		if (!flag)
		{
			SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
		}
	}

	protected void SendResponseForPopUI()
	{
		Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
		Context.Response.Flush();
		Context.Response.End();
	}

	protected static string MakeImageUrl(string imageFile)
	{
		return "/" + SPUtility.ContextLayoutsFolder + "/images/" + imageFile;
	}
}
