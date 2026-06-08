using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CFD RID: 7421
	internal sealed class SPAppRequestsFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x1700592F RID: 22831
		// (get) Token: 0x060125B4 RID: 75188 RVA: 0x0070B63D File Offset: 0x0070983D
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

		// Token: 0x060125B5 RID: 75189 RVA: 0x0070B660 File Offset: 0x00709860
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			SPCorporateCuratedGalleryHelper.EnsureListOnQuickLaunch(spweb, "334DFC83-8655-48A1-B79D-68B7F6C63222");
		}

		// Token: 0x060125B6 RID: 75190 RVA: 0x0070B68C File Offset: 0x0070988C
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				this.Log.ErrorTag(2467097U, "Cannot find the parent site");
				return;
			}
			SPList listByTemplateFeatureId = SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureId(spweb, "334DFC83-8655-48A1-B79D-68B7F6C63222");
			if (listByTemplateFeatureId == null)
			{
				this.Log.ErrorTag(2467098U, "Cannot find the app requests list on web {0}", new object[] { spweb.Url });
				return;
			}
			this.Log.InfoTag(2470560U, "Begin {0} [SPWeb Url={1}]", new object[] { upgradeActionName, spweb.Url });
			if (upgradeActionName != null)
			{
				if (!(upgradeActionName == "EnsureAppRequestsFieldsAndViews"))
				{
					if (!(upgradeActionName == "AddListToQuickLaunch"))
					{
						if (upgradeActionName == "UpdateInstanceIcon")
						{
							listByTemplateFeatureId.ImageUrl = SPUrlUtility.CombineUrl(Microsoft.SharePoint.Utilities.SPUtility.GetImagesRoot(spweb.Site), "itapprequests.png");
							listByTemplateFeatureId.Update();
						}
					}
					else
					{
						listByTemplateFeatureId.OnQuickLaunch = true;
						listByTemplateFeatureId.Update();
					}
				}
				else
				{
					this.EnsureFieldsAndViews(listByTemplateFeatureId);
				}
			}
			this.Log.InfoTag(2470561U, "End {0}", new object[] { upgradeActionName });
		}

		// Token: 0x060125B7 RID: 75191 RVA: 0x0070B7B4 File Offset: 0x007099B4
		private void EnsureFieldsAndViews(SPList appRequestList)
		{
			this.Log.InfoTag(2467101U, "Ensure field {0} in all views of list {1}.", new object[] { "AppRequestIsSiteLicense", appRequestList.Title });
			int count = appRequestList.Views.Count;
			for (int i = 0; i < count; i++)
			{
				try
				{
					SPView spview = appRequestList.Views[i];
					if (spview != null)
					{
						this.log.InfoTag(2474058U, "Updating view {0}", new object[] { spview.Title });
						bool flag = false;
						if (!spview.ViewFields.Exists("AppRequestIsSiteLicense"))
						{
							spview.ViewFields.Add("AppRequestIsSiteLicense");
							flag = true;
						}
						if (flag)
						{
							spview.Update();
							this.log.InfoTag(2474059U, "Successfully added field {0} to view {0}", new object[] { "AppRequestIsSiteLicense", spview.Title });
						}
						else
						{
							this.log.InfoTag(2474060U, "View {0} already contains field {1}. Skip.", new object[] { spview.Title, "AppRequestIsSiteLicense" });
						}
					}
				}
				catch (Exception ex)
				{
					this.Log.ErrorTag(2467102U, "Cannot add field {0} to the view", ex, new object[] { "AppRequestIsSiteLicense" });
					throw;
				}
			}
		}

		// Token: 0x0400C19B RID: 49563
		private SPLog log;
	}
}
