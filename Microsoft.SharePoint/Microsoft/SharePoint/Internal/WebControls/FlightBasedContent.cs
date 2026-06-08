using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Internal.WebControls
{
	// Token: 0x020022BB RID: 8891
	[ParseChildren(ChildrenAsProperties = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FlightBasedContent : WebControl, INamingContainer
	{
		// Token: 0x170067D3 RID: 26579
		// (get) Token: 0x06015D2A RID: 89386 RVA: 0x0085CE28 File Offset: 0x0085B028
		// (set) Token: 0x06015D2B RID: 89387 RVA: 0x0085CE30 File Offset: 0x0085B030
		[TemplateContainer(typeof(FlightBasedContent))]
		[TemplateInstance(TemplateInstance.Single)]
		public ITemplate FlightEnabledContent
		{
			get
			{
				return this.m_enabledFlightContent;
			}
			set
			{
				this.m_enabledFlightContent = value;
			}
		}

		// Token: 0x170067D4 RID: 26580
		// (get) Token: 0x06015D2C RID: 89388 RVA: 0x0085CE39 File Offset: 0x0085B039
		// (set) Token: 0x06015D2D RID: 89389 RVA: 0x0085CE41 File Offset: 0x0085B041
		[TemplateInstance(TemplateInstance.Single)]
		[TemplateContainer(typeof(FlightBasedContent))]
		public ITemplate FlightDisabledContent
		{
			get
			{
				return this.m_disabledFlightContent;
			}
			set
			{
				this.m_disabledFlightContent = value;
			}
		}

		// Token: 0x170067D5 RID: 26581
		// (get) Token: 0x06015D2E RID: 89390 RVA: 0x0085CE4A File Offset: 0x0085B04A
		// (set) Token: 0x06015D2F RID: 89391 RVA: 0x0085CE52 File Offset: 0x0085B052
		public string ExpFeature { get; set; }

		// Token: 0x170067D6 RID: 26582
		// (get) Token: 0x06015D30 RID: 89392 RVA: 0x0085CE5B File Offset: 0x0085B05B
		// (set) Token: 0x06015D31 RID: 89393 RVA: 0x0085CE63 File Offset: 0x0085B063
		public string KillSwitchId { get; set; }

		// Token: 0x170067D7 RID: 26583
		// (get) Token: 0x06015D32 RID: 89394 RVA: 0x0085CE6C File Offset: 0x0085B06C
		// (set) Token: 0x06015D33 RID: 89395 RVA: 0x0085CE74 File Offset: 0x0085B074
		public string KillSwitchLastModifiedDate { get; set; }

		// Token: 0x170067D8 RID: 26584
		// (get) Token: 0x06015D34 RID: 89396 RVA: 0x0085CE7D File Offset: 0x0085B07D
		// (set) Token: 0x06015D35 RID: 89397 RVA: 0x0085CE85 File Offset: 0x0085B085
		public string KillSwitchLabel { get; set; }

		// Token: 0x170067D9 RID: 26585
		// (get) Token: 0x06015D36 RID: 89398 RVA: 0x0085CE8E File Offset: 0x0085B08E
		// (set) Token: 0x06015D37 RID: 89399 RVA: 0x0085CE96 File Offset: 0x0085B096
		public bool UseGlobalSettings { get; set; }

		// Token: 0x170067DA RID: 26586
		// (get) Token: 0x06015D38 RID: 89400 RVA: 0x0085CEA0 File Offset: 0x0085B0A0
		private string CookieOverriddenFeatures
		{
			get
			{
				if (this.m_cookieOverriddenFeatures == null)
				{
					this.m_cookieOverriddenFeatures = "";
					if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect2)) && SPContext.Current.HttpRequestContext.Request.Cookies["cof"] != null)
					{
						string value = SPContext.Current.HttpRequestContext.Request.Cookies["cof"].Value;
						if (!string.IsNullOrEmpty(value))
						{
							this.m_cookieOverriddenFeatures = value.ToUpperInvariant();
							if (!this.m_cookieOverriddenFeatures.StartsWith("|", StringComparison.OrdinalIgnoreCase))
							{
								this.m_cookieOverriddenFeatures = "|" + this.m_cookieOverriddenFeatures;
							}
							if (!this.m_cookieOverriddenFeatures.EndsWith("|", StringComparison.OrdinalIgnoreCase))
							{
								this.m_cookieOverriddenFeatures += "|";
							}
						}
					}
				}
				return this.m_cookieOverriddenFeatures;
			}
		}

		// Token: 0x170067DB RID: 26587
		// (get) Token: 0x06015D39 RID: 89401 RVA: 0x0085CFAF File Offset: 0x0085B1AF
		private bool ShouldRenderEnabledFlightContent
		{
			get
			{
				if (this.m_shouldRender == null)
				{
					this.m_shouldRender = new bool?(this.CheckKillSwitch() && this.CheckFlight());
				}
				return this.m_shouldRender.Value;
			}
		}

		// Token: 0x170067DC RID: 26588
		// (get) Token: 0x06015D3A RID: 89402 RVA: 0x0085CFE5 File Offset: 0x0085B1E5
		public override ControlCollection Controls
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		// Token: 0x06015D3B RID: 89403 RVA: 0x0085CFF4 File Offset: 0x0085B1F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.m_enabledFlightContent != null && this.ShouldRenderEnabledFlightContent)
			{
				this.m_enabledFlightContent.InstantiateIn(this);
			}
			if (this.m_disabledFlightContent != null && !this.ShouldRenderEnabledFlightContent)
			{
				this.m_disabledFlightContent.InstantiateIn(this);
			}
		}

		// Token: 0x06015D3C RID: 89404 RVA: 0x0085D044 File Offset: 0x0085B244
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
		}

		// Token: 0x06015D3D RID: 89405 RVA: 0x0085D054 File Offset: 0x0085B254
		private bool CheckFlight()
		{
			bool flag = false;
			if (this.ExpFeature == null)
			{
				flag = true;
			}
			else
			{
				string[] array = this.ExpFeature.Split(new char[] { '|' });
				foreach (string text in array)
				{
					ExpFeatureId expFeatureId;
					if (!Enum.TryParse<ExpFeatureId>(text, out expFeatureId) || !Enum.IsDefined(typeof(ExpFeatureId), expFeatureId) || (this.UseGlobalSettings && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(expFeatureId)) || (!this.UseGlobalSettings && SPContext.IsCurrentContextInitialized && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, expFeatureId)) || this.CookieOverriddenFeatures.Contains("|" + text.ToUpperInvariant() + "|"))
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06015D3E RID: 89406 RVA: 0x0085D12C File Offset: 0x0085B32C
		private bool CheckKillSwitch()
		{
			bool flag = false;
			Guid empty = Guid.Empty;
			if (!string.IsNullOrEmpty(this.KillSwitchId))
			{
				empty = new Guid(this.KillSwitchId);
			}
			Guid.Empty != empty;
			if (Guid.Empty == empty || !SPKillSwitch.IsActivated(empty, this.KillSwitchLastModifiedDate, this.KillSwitchLabel))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0400E069 RID: 57449
		private ITemplate m_enabledFlightContent;

		// Token: 0x0400E06A RID: 57450
		private ITemplate m_disabledFlightContent;

		// Token: 0x0400E06B RID: 57451
		private string m_cookieOverriddenFeatures;

		// Token: 0x0400E06C RID: 57452
		private bool? m_shouldRender = null;
	}
}
