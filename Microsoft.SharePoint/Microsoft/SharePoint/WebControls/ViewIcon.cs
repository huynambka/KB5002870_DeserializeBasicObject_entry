using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002225 RID: 8741
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ViewIcon : AlphaImage
	{
		// Token: 0x170065FC RID: 26108
		// (get) Token: 0x0601575A RID: 87898 RVA: 0x0083FC74 File Offset: 0x0083DE74
		// (set) Token: 0x0601575B RID: 87899 RVA: 0x0083FE58 File Offset: 0x0083E058
		public override string Src
		{
			get
			{
				if (string.IsNullOrEmpty(base.Src))
				{
					if (SPContext.Current.IsDesignTime)
					{
						string absolutePageUrl = SPContext.Current.AbsolutePageUrl;
						if (string.IsNullOrEmpty(absolutePageUrl))
						{
							goto IL_01B2;
						}
						string serverRelativeUrlFromUrl = SPContext.Current.Web.GetServerRelativeUrlFromUrl(absolutePageUrl);
						using (IEnumerator enumerator = SPContext.Current.List.LightweightViews.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								SPView spview = (SPView)obj;
								if (SPUtility.StsCompareStrings(spview.ServerRelativeUrl, serverRelativeUrlFromUrl))
								{
									return spview.ImageUrl;
								}
							}
							goto IL_01B2;
						}
					}
					Guid guid = Guid.Empty;
					SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.Page);
					if (spwebPartManager == null || spwebPartManager.WebParts == null || spwebPartManager.WebParts.Count <= 0)
					{
						goto IL_01B2;
					}
					global::System.Web.UI.WebControls.WebParts.WebPart webPart = spwebPartManager.WebParts[0];
					guid = spwebPartManager.GetStorageKey(webPart);
					SPContext spcontext = null;
					SPList splist = null;
					if (webPart is XsltListViewWebPart)
					{
						spcontext = SPContext.GetContext(this.Context, guid, new Guid(((XsltListViewWebPart)webPart).ListName), ((XsltListViewWebPart)webPart).Web);
					}
					if (spcontext != null)
					{
						splist = spcontext.List;
					}
					if (splist == null)
					{
						splist = SPContext.Current.List;
					}
					if (splist != null)
					{
						foreach (object obj2 in splist.LightweightViews)
						{
							SPView spview2 = (SPView)obj2;
							if (spview2.ID == guid)
							{
								return spview2.ImageUrl;
							}
						}
					}
				}
				IL_01B2:
				return base.Src;
			}
			set
			{
				base.Src = value;
			}
		}

		// Token: 0x170065FD RID: 26109
		// (get) Token: 0x0601575C RID: 87900 RVA: 0x0083FE61 File Offset: 0x0083E061
		public override string ID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (string.IsNullOrEmpty(base.ID))
				{
					return "onetidtpweb1";
				}
				return base.ID;
			}
		}
	}
}
