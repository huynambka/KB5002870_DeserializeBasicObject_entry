using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002406 RID: 9222
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class WebAdministrationSelector : ContextSelector<SPWeb>
	{
		// Token: 0x06016AAD RID: 92845 RVA: 0x008A8CF8 File Offset: 0x008A6EF8
		public WebAdministrationSelector()
		{
			base.DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight", new object[0]), NumberFormatInfo.InvariantInfo);
			base.DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth", new object[0]), NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x17006CA3 RID: 27811
		// (get) Token: 0x06016AAE RID: 92846 RVA: 0x008A8D4C File Offset: 0x008A6F4C
		protected override string NavigateUrl
		{
			get
			{
				string text = "/_admin/SelectWeb.aspx";
				if (this.SiteSelector.UseContentDatabaseOnly)
				{
					text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "UseContentDatabase", "1");
				}
				return SPUtilityInternal.AppendQueryStringParameterToUrl(text, "SiteId", this.SiteSelector.CurrentId);
			}
		}

		// Token: 0x17006CA4 RID: 27812
		// (get) Token: 0x06016AAF RID: 92847 RVA: 0x008A8D93 File Offset: 0x008A6F93
		protected override string TypeName
		{
			get
			{
				return SPResource.GetString("WebTypeName", new object[0]);
			}
		}

		// Token: 0x17006CA5 RID: 27813
		// (get) Token: 0x06016AB0 RID: 92848 RVA: 0x008A8DA5 File Offset: 0x008A6FA5
		// (set) Token: 0x06016AB1 RID: 92849 RVA: 0x008A8DAD File Offset: 0x008A6FAD
		public SiteAdministrationSelector SiteSelector
		{
			get
			{
				return this.m_SiteSelector;
			}
			set
			{
				this.m_SiteSelector = value;
			}
		}

		// Token: 0x06016AB2 RID: 92850 RVA: 0x008A8DB8 File Offset: 0x008A6FB8
		protected override SPWeb GetItem()
		{
			try
			{
				if (!string.IsNullOrEmpty(base.CurrentId))
				{
					Guid guid = new Guid(base.CurrentId);
					SPSiteAdministration currentItem = this.SiteSelector.CurrentItem;
					if (currentItem.Exists)
					{
						return currentItem.Site.AllWebs[guid];
					}
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x17006CA6 RID: 27814
		// (get) Token: 0x06016AB3 RID: 92851 RVA: 0x008A8E20 File Offset: 0x008A7020
		public override string CurrentName
		{
			get
			{
				if (base.CurrentItem != null)
				{
					return base.CurrentItem.ServerRelativeUrl;
				}
				return string.Empty;
			}
		}

		// Token: 0x17006CA7 RID: 27815
		// (get) Token: 0x06016AB4 RID: 92852 RVA: 0x008A8E3B File Offset: 0x008A703B
		protected override string Key
		{
			get
			{
				return "WebId";
			}
		}

		// Token: 0x06016AB5 RID: 92853 RVA: 0x008A8E42 File Offset: 0x008A7042
		protected override string DefaultSelectionId()
		{
			return null;
		}

		// Token: 0x0400E801 RID: 59393
		private SiteAdministrationSelector m_SiteSelector;
	}
}
