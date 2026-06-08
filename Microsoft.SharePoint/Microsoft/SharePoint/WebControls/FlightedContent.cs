using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022BC RID: 8892
	[ParseChildren(false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FlightedContent : WebControl, INamingContainer
	{
		// Token: 0x170067DD RID: 26589
		// (get) Token: 0x06015D40 RID: 89408 RVA: 0x0085D19F File Offset: 0x0085B39F
		// (set) Token: 0x06015D41 RID: 89409 RVA: 0x0085D1A7 File Offset: 0x0085B3A7
		public string ExpFeature { get; set; }

		// Token: 0x170067DE RID: 26590
		// (get) Token: 0x06015D42 RID: 89410 RVA: 0x0085D1B0 File Offset: 0x0085B3B0
		// (set) Token: 0x06015D43 RID: 89411 RVA: 0x0085D1B8 File Offset: 0x0085B3B8
		public string FarmPropertyRequiredForFeature
		{
			get
			{
				return this.m_farmPropertyRequiredForFeature;
			}
			set
			{
				this.m_farmPropertyRequiredForFeature = ("SpoTAConfigPath".Equals(value, StringComparison.Ordinal) ? "TenantXP_ShellEndpointAddress" : value);
			}
		}

		// Token: 0x170067DF RID: 26591
		// (get) Token: 0x06015D44 RID: 89412 RVA: 0x0085D1D6 File Offset: 0x0085B3D6
		// (set) Token: 0x06015D45 RID: 89413 RVA: 0x0085D1DE File Offset: 0x0085B3DE
		public bool RenderIfInFlight { get; set; }

		// Token: 0x170067E0 RID: 26592
		// (get) Token: 0x06015D46 RID: 89414 RVA: 0x0085D1E7 File Offset: 0x0085B3E7
		// (set) Token: 0x06015D47 RID: 89415 RVA: 0x0085D1EF File Offset: 0x0085B3EF
		public bool UseGlobalSettings { get; set; }

		// Token: 0x170067E1 RID: 26593
		// (get) Token: 0x06015D48 RID: 89416 RVA: 0x0085D1F8 File Offset: 0x0085B3F8
		private string CookieOverriddenFeatures
		{
			get
			{
				if (this.m_cookieOverriddenFeatures == null)
				{
					this.m_cookieOverriddenFeatures = "";
					if (SPContext.Current != null && (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect2)) && SPContext.Current.HttpRequestContext.Request.Cookies["cof"] != null)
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

		// Token: 0x170067E2 RID: 26594
		// (get) Token: 0x06015D49 RID: 89417 RVA: 0x0085D300 File Offset: 0x0085B500
		private bool ShouldRender
		{
			get
			{
				if (this.m_shouldRender == null)
				{
					bool flag = false;
					if (string.IsNullOrEmpty(this.FarmPropertyRequiredForFeature) || SPFarm.Local.InitializationSettings.ContainsKey(this.FarmPropertyRequiredForFeature))
					{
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
								if (!Enum.TryParse<ExpFeatureId>(text, out expFeatureId) || !Enum.IsDefined(typeof(ExpFeatureId), expFeatureId) || (this.UseGlobalSettings && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(expFeatureId)) || (!this.UseGlobalSettings && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, expFeatureId)) || this.CookieOverriddenFeatures.Contains("|" + text.ToUpperInvariant() + "|"))
								{
									flag = true;
									break;
								}
							}
						}
					}
					this.m_shouldRender = new bool?(this.RenderIfInFlight == flag);
				}
				return this.m_shouldRender.Value;
			}
		}

		// Token: 0x170067E3 RID: 26595
		// (get) Token: 0x06015D4A RID: 89418 RVA: 0x0085D422 File Offset: 0x0085B622
		// (set) Token: 0x06015D4B RID: 89419 RVA: 0x0085D437 File Offset: 0x0085B637
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Visible && this.ShouldRender;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06015D4C RID: 89420 RVA: 0x0085D440 File Offset: 0x0085B640
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.ShouldRender)
			{
				base.Render(output);
			}
		}

		// Token: 0x06015D4D RID: 89421 RVA: 0x0085D451 File Offset: 0x0085B651
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderBeginTag(HtmlTextWriter output)
		{
		}

		// Token: 0x06015D4E RID: 89422 RVA: 0x0085D453 File Offset: 0x0085B653
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderEndTag(HtmlTextWriter output)
		{
		}

		// Token: 0x06015D4F RID: 89423 RVA: 0x0085D455 File Offset: 0x0085B655
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.ShouldRender)
			{
				base.CreateChildControls();
				return;
			}
			this.Controls.Clear();
		}

		// Token: 0x0400E072 RID: 57458
		private string m_farmPropertyRequiredForFeature;

		// Token: 0x0400E073 RID: 57459
		private string m_cookieOverriddenFeatures;

		// Token: 0x0400E074 RID: 57460
		private bool? m_shouldRender = null;
	}
}
