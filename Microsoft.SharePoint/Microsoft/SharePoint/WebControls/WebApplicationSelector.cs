using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002394 RID: 9108
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class WebApplicationSelector : PersistedObjectContextSelector<SPWebApplication>
	{
		// Token: 0x06016515 RID: 91413 RVA: 0x0088A948 File Offset: 0x00888B48
		public WebApplicationSelector()
		{
			base.NameDirection = ContentDirection.LeftToRight;
			base.DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight", new object[0]), NumberFormatInfo.InvariantInfo);
			base.DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth", new object[0]), NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x17006AA1 RID: 27297
		// (get) Token: 0x06016516 RID: 91414 RVA: 0x0088A9A2 File Offset: 0x00888BA2
		internal virtual WebApplicationShowMode ShowMode
		{
			get
			{
				if (!this.AllowAdministrationWebApplication)
				{
					return WebApplicationShowMode.NoAdministration;
				}
				return WebApplicationShowMode.All;
			}
		}

		// Token: 0x17006AA2 RID: 27298
		// (get) Token: 0x06016517 RID: 91415 RVA: 0x0088A9AF File Offset: 0x00888BAF
		// (set) Token: 0x06016518 RID: 91416 RVA: 0x0088A9DA File Offset: 0x00888BDA
		public bool AllowAdministrationWebApplication
		{
			get
			{
				return this.ViewState["AllowAdministrationWebApplication"] == null || (bool)this.ViewState["AllowAdministrationWebApplication"];
			}
			set
			{
				this.ViewState["AllowAdministrationWebApplication"] = value;
			}
		}

		// Token: 0x06016519 RID: 91417 RVA: 0x0088A9F4 File Offset: 0x00888BF4
		protected override SPWebApplication GetItem()
		{
			SPWebApplication item = base.GetItem();
			if (!this.AllowAdministrationWebApplication && item is SPAdministrationWebApplication)
			{
				return null;
			}
			return item;
		}

		// Token: 0x0601651A RID: 91418 RVA: 0x0088AA1C File Offset: 0x00888C1C
		protected override string DefaultSelectionId()
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				using (IEnumerator<SPWebApplication> enumerator = contentService.WebApplications.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						SPWebApplication spwebApplication = enumerator.Current;
						return spwebApplication.Id.ToString();
					}
				}
			}
			return null;
		}

		// Token: 0x17006AA3 RID: 27299
		// (get) Token: 0x0601651B RID: 91419 RVA: 0x0088AA8C File Offset: 0x00888C8C
		protected override string NavigateUrl
		{
			get
			{
				return SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/SelectWebApplication.aspx", "Mode", this.ShowMode.ToString());
			}
		}

		// Token: 0x17006AA4 RID: 27300
		// (get) Token: 0x0601651C RID: 91420 RVA: 0x0088AAAD File Offset: 0x00888CAD
		protected override string TypeName
		{
			get
			{
				return SPResource.GetString("WebApplicationTypeName", new object[0]);
			}
		}

		// Token: 0x17006AA5 RID: 27301
		// (get) Token: 0x0601651D RID: 91421 RVA: 0x0088AAC0 File Offset: 0x00888CC0
		public override string CurrentName
		{
			get
			{
				if (base.CurrentItem != null)
				{
					SPSite contextSite = SPControl.GetContextSite(this.Context);
					return base.CurrentItem.GetResponseUri(contextSite.Zone).ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x17006AA6 RID: 27302
		// (get) Token: 0x0601651E RID: 91422 RVA: 0x0088AB04 File Offset: 0x00888D04
		protected override string IdFromQueryString
		{
			get
			{
				string idFromQueryString = base.IdFromQueryString;
				if (idFromQueryString == null)
				{
					string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "VirtualServer");
					if (!string.IsNullOrEmpty(value))
					{
						SPWebApplication spwebApplication = SPWebApplication.Lookup(new Uri(value));
						if (spwebApplication != null)
						{
							return spwebApplication.Id.ToString();
						}
					}
				}
				return idFromQueryString;
			}
		}

		// Token: 0x17006AA7 RID: 27303
		// (get) Token: 0x0601651F RID: 91423 RVA: 0x0088AB64 File Offset: 0x00888D64
		protected override string Key
		{
			get
			{
				return "WebApplicationId";
			}
		}

		// Token: 0x06016520 RID: 91424 RVA: 0x0088AB6B File Offset: 0x00888D6B
		public string AppendWebApplicationIdToUrl(string strUrl)
		{
			return SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "WebApplicationId", base.CurrentId);
		}
	}
}
