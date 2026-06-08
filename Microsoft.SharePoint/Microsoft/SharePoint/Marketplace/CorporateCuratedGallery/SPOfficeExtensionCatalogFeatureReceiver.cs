using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CAF RID: 7343
	internal sealed class SPOfficeExtensionCatalogFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x1700586B RID: 22635
		// (get) Token: 0x06012308 RID: 74504 RVA: 0x006FE57C File Offset: 0x006FC77C
		private SPLog Log
		{
			get
			{
				if (this.log == null)
				{
					this.log = SPLog.GetInstance(base.GetType());
				}
				return this.log;
			}
		}

		// Token: 0x06012309 RID: 74505 RVA: 0x006FE5A0 File Offset: 0x006FC7A0
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			SPCorporateCuratedGalleryHelper.EnsureListOnQuickLaunch(spweb, "61E874CD-3AC3-4531-8628-28C3ACB78279");
		}

		// Token: 0x0601230A RID: 74506 RVA: 0x006FE5CC File Offset: 0x006FC7CC
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			SPList officeExtensionCatalog = SPCorporateCuratedGalleryHelper.GetOfficeExtensionCatalog(spweb);
			if (officeExtensionCatalog == null)
			{
				this.Log.ErrorTag(2467106U, "Cannot find app catalog on site {0}.", new object[] { spweb.Url });
				return;
			}
			SPOfficeExtensionCatalogUpgrader spofficeExtensionCatalogUpgrader = new SPOfficeExtensionCatalogUpgrader(officeExtensionCatalog, this.Log);
			this.Log.InfoTag(2467107U, "Begin {0} [SPWeb Url={1}]", new object[] { upgradeActionName, spweb.Url });
			if (upgradeActionName != null)
			{
				if (!(upgradeActionName == "EnsureFieldsAndViewsInOfficeExtensionCatalog"))
				{
					if (!(upgradeActionName == "UpdateOECatalogInstanceIcon"))
					{
						if (!(upgradeActionName == "EnsureIsValidFieldInViewsOfOfficeExtensionCatalog"))
						{
							if (upgradeActionName == "AddListToQuickLaunch")
							{
								officeExtensionCatalog.OnQuickLaunch = true;
								officeExtensionCatalog.Update();
							}
						}
						else
						{
							spofficeExtensionCatalogUpgrader.EnsureIsValidFieldInViews();
						}
					}
					else
					{
						officeExtensionCatalog.ImageUrl = SPUrlUtility.CombineUrl(Microsoft.SharePoint.Utilities.SPUtility.GetImagesRoot(spweb.Site), "itappcatalog.png");
						officeExtensionCatalog.Update();
					}
				}
				else
				{
					spofficeExtensionCatalogUpgrader.EnsureFieldsAndViews();
				}
			}
			this.Log.InfoTag(2467136U, "End {0}", new object[] { upgradeActionName });
		}

		// Token: 0x0400BD24 RID: 48420
		private SPLog log;
	}
}
