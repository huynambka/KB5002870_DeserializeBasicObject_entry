using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023D3 RID: 9171
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ListAdministrationSelector : ContextSelector<SPList>
	{
		// Token: 0x06016894 RID: 92308 RVA: 0x0089F460 File Offset: 0x0089D660
		public ListAdministrationSelector()
		{
			base.DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight", new object[0]), NumberFormatInfo.InvariantInfo);
			base.DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth", new object[0]), NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x17006C07 RID: 27655
		// (get) Token: 0x06016895 RID: 92309 RVA: 0x0089F4B3 File Offset: 0x0089D6B3
		// (set) Token: 0x06016896 RID: 92310 RVA: 0x0089F4BB File Offset: 0x0089D6BB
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

		// Token: 0x17006C08 RID: 27656
		// (get) Token: 0x06016897 RID: 92311 RVA: 0x0089F4C4 File Offset: 0x0089D6C4
		// (set) Token: 0x06016898 RID: 92312 RVA: 0x0089F4CC File Offset: 0x0089D6CC
		public WebAdministrationSelector WebSelector
		{
			get
			{
				return this.m_WebSelector;
			}
			set
			{
				this.m_WebSelector = value;
			}
		}

		// Token: 0x17006C09 RID: 27657
		// (get) Token: 0x06016899 RID: 92313 RVA: 0x0089F4D8 File Offset: 0x0089D6D8
		protected override string NavigateUrl
		{
			get
			{
				string text = "/_admin/SelectList.aspx";
				if (this.SiteSelector.UseContentDatabaseOnly)
				{
					text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "UseContentDatabase", "1");
				}
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "SiteId", this.SiteSelector.CurrentId);
				if (this.WebSelector == null)
				{
					return text;
				}
				return SPUtilityInternal.AppendQueryStringParameterToUrl(text, "WebId", this.WebSelector.CurrentId);
			}
		}

		// Token: 0x17006C0A RID: 27658
		// (get) Token: 0x0601689A RID: 92314 RVA: 0x0089F542 File Offset: 0x0089D742
		protected override string TypeName
		{
			get
			{
				return SPResource.GetString("ListTypeName", new object[0]);
			}
		}

		// Token: 0x0601689B RID: 92315 RVA: 0x0089F554 File Offset: 0x0089D754
		protected override SPList GetItem()
		{
			try
			{
				if (!string.IsNullOrEmpty(base.CurrentId))
				{
					Guid guid = new Guid(base.CurrentId);
					SPWeb currentItem = this.WebSelector.CurrentItem;
					if (currentItem != null)
					{
						return currentItem.Lists[guid];
					}
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x17006C0B RID: 27659
		// (get) Token: 0x0601689C RID: 92316 RVA: 0x0089F5B4 File Offset: 0x0089D7B4
		public override string CurrentName
		{
			get
			{
				if (base.CurrentItem != null)
				{
					return base.CurrentItem.Title;
				}
				return string.Empty;
			}
		}

		// Token: 0x17006C0C RID: 27660
		// (get) Token: 0x0601689D RID: 92317 RVA: 0x0089F5CF File Offset: 0x0089D7CF
		protected override string Key
		{
			get
			{
				return "ListId";
			}
		}

		// Token: 0x0601689E RID: 92318 RVA: 0x0089F5D6 File Offset: 0x0089D7D6
		protected override string DefaultSelectionId()
		{
			return null;
		}

		// Token: 0x0400E696 RID: 59030
		private SiteAdministrationSelector m_SiteSelector;

		// Token: 0x0400E697 RID: 59031
		private WebAdministrationSelector m_WebSelector;
	}
}
