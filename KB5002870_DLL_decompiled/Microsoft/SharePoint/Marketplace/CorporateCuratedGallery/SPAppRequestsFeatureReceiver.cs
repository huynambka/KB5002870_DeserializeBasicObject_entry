using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal sealed class SPAppRequestsFeatureReceiver : SPFeatureReceiver
{
	private SPLog log;

	private SPLog Log
	{
		get
		{
			if (log == null)
			{
				log = SPLog.GetInstance(GetType());
			}
			return log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		SPWeb web = properties.Feature.Parent as SPWeb;
		SPCorporateCuratedGalleryHelper.EnsureListOnQuickLaunch(web, "334DFC83-8655-48A1-B79D-68B7F6C63222");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (!(properties.Feature.Parent is SPWeb sPWeb))
		{
			Log.ErrorTag(2467097u, "Cannot find the parent site");
			return;
		}
		SPList listByTemplateFeatureId = SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureId(sPWeb, "334DFC83-8655-48A1-B79D-68B7F6C63222");
		if (listByTemplateFeatureId == null)
		{
			Log.ErrorTag(2467098u, "Cannot find the app requests list on web {0}", sPWeb.Url);
			return;
		}
		Log.InfoTag(2470560u, "Begin {0} [SPWeb Url={1}]", upgradeActionName, sPWeb.Url);
		switch (upgradeActionName)
		{
		case "EnsureAppRequestsFieldsAndViews":
			EnsureFieldsAndViews(listByTemplateFeatureId);
			break;
		case "AddListToQuickLaunch":
			listByTemplateFeatureId.OnQuickLaunch = true;
			listByTemplateFeatureId.Update();
			break;
		case "UpdateInstanceIcon":
			listByTemplateFeatureId.ImageUrl = SPUrlUtility.CombineUrl(Microsoft.SharePoint.Utilities.SPUtility.GetImagesRoot(sPWeb.Site), "itapprequests.png");
			listByTemplateFeatureId.Update();
			break;
		}
		Log.InfoTag(2470561u, "End {0}", upgradeActionName);
	}

	private void EnsureFieldsAndViews(SPList appRequestList)
	{
		Log.InfoTag(2467101u, "Ensure field {0} in all views of list {1}.", "AppRequestIsSiteLicense", appRequestList.Title);
		int count = appRequestList.Views.Count;
		for (int i = 0; i < count; i++)
		{
			try
			{
				SPView sPView = appRequestList.Views[i];
				if (sPView != null)
				{
					log.InfoTag(2474058u, "Updating view {0}", sPView.Title);
					bool flag = false;
					if (!sPView.ViewFields.Exists("AppRequestIsSiteLicense"))
					{
						sPView.ViewFields.Add("AppRequestIsSiteLicense");
						flag = true;
					}
					if (flag)
					{
						sPView.Update();
						log.InfoTag(2474059u, "Successfully added field {0} to view {0}", "AppRequestIsSiteLicense", sPView.Title);
					}
					else
					{
						log.InfoTag(2474060u, "View {0} already contains field {1}. Skip.", sPView.Title, "AppRequestIsSiteLicense");
					}
				}
			}
			catch (Exception exception)
			{
				Log.ErrorTag(2467102u, "Cannot add field {0} to the view", exception, "AppRequestIsSiteLicense");
				throw;
			}
		}
	}
}
