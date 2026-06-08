using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023A4 RID: 9124
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class LayoutsPageBase : UnsecuredLayoutsPageBase
	{
		// Token: 0x17006B02 RID: 27394
		// (get) Token: 0x0601660A RID: 91658 RVA: 0x00892DD8 File Offset: 0x00890FD8
		protected virtual bool EnsureTenantAdministratorAllowed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006B03 RID: 27395
		// (get) Token: 0x0601660B RID: 91659 RVA: 0x00892DDB File Offset: 0x00890FDB
		// (set) Token: 0x0601660C RID: 91660 RVA: 0x00892DE3 File Offset: 0x00890FE3
		protected ISecurableObject PageTarget
		{
			get
			{
				return this.PageTargetSecurableObject;
			}
			set
			{
				this.PageTargetSecurableObject = value as SPSecurableObject;
			}
		}

		// Token: 0x17006B04 RID: 27396
		// (get) Token: 0x0601660D RID: 91661 RVA: 0x00892DF1 File Offset: 0x00890FF1
		// (set) Token: 0x0601660E RID: 91662 RVA: 0x00892E0D File Offset: 0x0089100D
		protected SPSecurableObject PageTargetSecurableObject
		{
			get
			{
				if (this.m_PageTarget == null)
				{
					this.m_PageTarget = base.Web;
				}
				return this.m_PageTarget;
			}
			set
			{
				this.m_PageTarget = value;
				SPContext.Current.UpdateContextFromTarget(value);
			}
		}

		// Token: 0x17006B05 RID: 27397
		// (get) Token: 0x0601660F RID: 91663 RVA: 0x00892E21 File Offset: 0x00891021
		protected virtual bool RequireDefaultLayoutsRights
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006B06 RID: 27398
		// (get) Token: 0x06016610 RID: 91664 RVA: 0x00892E24 File Offset: 0x00891024
		// (set) Token: 0x06016611 RID: 91665 RVA: 0x00892E2C File Offset: 0x0089102C
		protected LayoutsPageBase.RightsCheckModes RightsCheckMode
		{
			get
			{
				return this.m_rightsCheckMode;
			}
			set
			{
				this.m_rightsCheckMode = value;
			}
		}

		// Token: 0x17006B07 RID: 27399
		// (get) Token: 0x06016612 RID: 91666 RVA: 0x00892E35 File Offset: 0x00891035
		protected virtual SPBasePermissions RightsRequired
		{
			get
			{
				return LayoutsPageBase.DefaultLayoutsRights;
			}
		}

		// Token: 0x17006B08 RID: 27400
		// (get) Token: 0x06016613 RID: 91667 RVA: 0x00892E3C File Offset: 0x0089103C
		protected virtual bool RequireSiteAdministrator
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006B09 RID: 27401
		// (get) Token: 0x06016614 RID: 91668 RVA: 0x00892E40 File Offset: 0x00891040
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
				bool flag3 = flag && pageCustomActionClientSideComponentIds != null && pageCustomActionClientSideComponentIds.Length > 0;
				return flag2 || flag3;
			}
		}

		// Token: 0x17006B0A RID: 27402
		// (get) Token: 0x06016615 RID: 91669 RVA: 0x00892EC9 File Offset: 0x008910C9
		protected virtual bool SupportsReadOnlySite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06016616 RID: 91670 RVA: 0x00892ECC File Offset: 0x008910CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
		}

		// Token: 0x06016617 RID: 91671 RVA: 0x00892ED5 File Offset: 0x008910D5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreInit(EventArgs e)
		{
			base.OnPreInit(e);
			if (!this.IsClientRenderBasedContent && (this.RightsCheckMode & LayoutsPageBase.RightsCheckModes.OnPreInit) != LayoutsPageBase.RightsCheckModes.None)
			{
				this.CheckRights();
			}
		}

		// Token: 0x06016618 RID: 91672 RVA: 0x00892EF6 File Offset: 0x008910F6
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			if (!this.IsClientRenderBasedContent && (this.RightsCheckMode & LayoutsPageBase.RightsCheckModes.OnLoadComplete) != LayoutsPageBase.RightsCheckModes.None)
			{
				this.CheckRights();
			}
		}

		// Token: 0x06016619 RID: 91673 RVA: 0x00892F18 File Offset: 0x00891118
		protected void CheckRights()
		{
			if (this.EnsureTenantAdministratorAllowed && SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				return;
			}
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			bool flag = currentUser != null && currentUser.IsSiteAuditor;
			if (!this.RequireSiteAdministrator && !flag)
			{
				if (this.PageTarget == null)
				{
					this.PageTarget = base.Web;
				}
				SPBasePermissions spbasePermissions = this.RightsRequired;
				if (this.RequireDefaultLayoutsRights)
				{
					spbasePermissions |= LayoutsPageBase.DefaultLayoutsRights;
				}
				flag = this.PageTarget.DoesUserHavePermissions(spbasePermissions);
			}
			if (flag && !this.SupportsReadOnlySite && base.Site != null)
			{
				flag = !base.Site.ReadOnly;
			}
			if (!flag)
			{
				SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
			}
		}

		// Token: 0x0601661A RID: 91674 RVA: 0x00892FC4 File Offset: 0x008911C4
		protected void SendResponseForPopUI()
		{
			this.Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
			this.Context.Response.Flush();
			this.Context.Response.End();
		}

		// Token: 0x0601661B RID: 91675 RVA: 0x00892FFB File Offset: 0x008911FB
		protected static string MakeImageUrl(string imageFile)
		{
			return "/" + SPUtility.ContextLayoutsFolder + "/images/" + imageFile;
		}

		// Token: 0x0400E53B RID: 58683
		public static readonly SPBasePermissions DefaultLayoutsRights = SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages;

		// Token: 0x0400E53C RID: 58684
		private SPSecurableObject m_PageTarget;

		// Token: 0x0400E53D RID: 58685
		private LayoutsPageBase.RightsCheckModes m_rightsCheckMode = LayoutsPageBase.RightsCheckModes.OnLoadComplete;

		// Token: 0x020023A5 RID: 9125
		[Flags]
		protected enum RightsCheckModes
		{
			// Token: 0x0400E53F RID: 58687
			None = 0,
			// Token: 0x0400E540 RID: 58688
			OnPreInit = 1,
			// Token: 0x0400E541 RID: 58689
			OnLoadComplete = 2
		}
	}
}
