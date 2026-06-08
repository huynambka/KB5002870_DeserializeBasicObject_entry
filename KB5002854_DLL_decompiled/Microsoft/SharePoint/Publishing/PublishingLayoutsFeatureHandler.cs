using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PublishingLayoutsFeatureHandler : SPFeatureReceiver
{
	private const string UpgradeActionRemovePageLayoutGroupEventReceivers = "RemovePageLayoutGroupEventReceivers";

	private const string UpgradeActionRemoveRollupPages = "RemoveRollupPages";

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		ULS.SendTraceTag(104010u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingLayouts Feature activation event handled.");
		object parent = receiverProperties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		SetInstalledLanguages(val.RootWeb);
	}

	internal static void SetInstalledLanguages(SPWeb rootWeb)
	{
		ULS.SendTraceTag(4798241u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingLayouts Feature, setting installed languages.");
		LanguageLayoutsHandler languageLayoutsHandler = new LanguageLayoutsHandler(rootWeb);
		languageLayoutsHandler.AddLanguages(languageLayoutsHandler.GetNewLanguages());
		rootWeb.Update();
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties receiverProperties)
	{
		ULS.SendTraceTag(104014u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Layouts Feature deactivation event handled.");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties receiverProperties)
	{
		ULS.SendTraceTag(104015u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Layouts Feature installing.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties receiverProperties)
	{
		ULS.SendTraceTag(104016u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Layouts Feature uninstalling.");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(upgradeActionName, "upgradeActionName");
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		ULS.SendTraceTag(104017u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingLayouts Feature upgrade event handled.");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		SPLog instance = SPLog.GetInstance(typeof(PublishingLayoutsFeatureHandler));
		switch (upgradeActionName)
		{
		case "RemovePageLayoutGroupEventReceivers":
		{
			ULS.SendTraceTag(804740u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingLayouts Feature UpgradeActionRemovePageLayoutGroupEventReceivers started for '{0}'.", val.Url);
			instance.Info("Begin: Remove PageLayoutGroup (and DocSet) event receivers from site '{0}'.", new object[1] { val.Url });
			SPList catalog = val.RootWeb.GetCatalog((SPListTemplateType)116);
			PageLayoutGroupEventReceiver.Unregister(catalog);
			instance.Info("End: Remove PageLayoutGroup (and DocSet) event receivers from site '{0}'.", new object[1] { val.Url });
			instance.Info("Start: Remove PageLayoutGroup event receivers from site '{0}'.", new object[1] { val.Url });
			try
			{
				SPContentType val2 = null;
				foreach (SPContentType item in (SPBaseCollection)catalog.ContentTypes)
				{
					SPContentType val3 = item;
					SPContentTypeId id = val3.Id;
					if (((SPContentTypeId)(ref id)).IsChildOf(ContentTypeId.PageLayoutGroup))
					{
						val2 = val3;
						break;
					}
				}
				if (val2 != null)
				{
					val2.Delete();
				}
				else
				{
					ULS.SendTraceTag(804741u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Page Layout Group content type could not be found in the master page gallery of '{0}'.", val.Url);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(804742u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Page Layout Group could not be deleted from the master page gallery of '{0}': {1}.", val.Url, ex2.ToString());
			}
			instance.Info("End: Remove PageLayoutGroup event receivers from site '{0}'.", new object[1] { val.Url });
			ULS.SendTraceTag(804743u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingLayouts Feature UpgradeActionRemovePageLayoutGroupEventReceivers successfully finished for '{0}'.", val.Url);
			break;
		}
		case "RemoveRollupPages":
			ULS.SendTraceTag(2373387u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingLayouts Feature UpgradeActionRemoveRollupPages started for '{0}'.", val.Url);
			try
			{
				RollupPagesFeatureHandler.RemoveObsoleteRollupPageContent(val, instance);
				ULS.SendTraceTag(2373388u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "RollupPageLayouts Feature UpgradeActionRemoveRollupPages finished for '{0}'.", val.Url);
				break;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2373389u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingLayouts Feature UpgradeActionRemoveRollupPages failed for '{0}': {1}", val.Url, ex.ToString());
				break;
			}
		}
	}
}
