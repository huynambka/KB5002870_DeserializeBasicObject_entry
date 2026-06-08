using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Translation;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TranslationFeatureHandler : SPFeatureReceiver
{
	private const string UpgradeActionTranslationStateListRenaming = "TranslationStateListRenaming";

	private const string UpgradeActionTranslationGroupRoleAdding = "TranslationGroupRoleAdding";

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull((object)receiverProperties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
		ULS.SendTraceTag(1639325u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationFeatureHandler.FeatureActivating: Feature activating.");
		try
		{
			SPSite currentSite = default(SPSite);
			ref SPSite reference = ref currentSite;
			object parent = receiverProperties.Feature.Parent;
			reference = (SPSite)((parent is SPSite) ? parent : null);
			CmsSecurityUtilities.RunWithWebCulture(currentSite.RootWeb, (CodeToRun)delegate
			{
				CommonUtilities.ConfirmNotCentralAdminWebApp(currentSite.RootWeb);
				Provisioner.Provision(currentSite);
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639326u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslationFeatureHandler.FeatureActivating: Feature activation failed due to unexpected exception.  (Exception: {0})", ex);
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull((object)receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull((object)receiverProperties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
		ULS.SendTraceTag(1639327u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationFeatureHandler.FeatureDeactivating: Feature deactivating.");
		try
		{
			object parent = receiverProperties.Feature.Parent;
			SPSite site = (SPSite)((parent is SPSite) ? parent : null);
			Provisioner.Unprovision(site);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639328u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "TranslationFeatureHandler.FeatureDeactivating: Feature deactivation failed due to unexpected exception.  (Execption: {0})", ex);
			throw;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1639329u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationFeatureHandler.FeatureInstalled: Feature installed.");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		CommonUtilities.ConfirmNotNull((object)properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNullOrEmptyString(upgradeActionName, "upgradeActionName");
		ULS.SendTraceTag(2410244u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationFeatureHandler.FeatureUpgrading: Starting upgrade.");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(2410245u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationFeatureHandler.FeatureUpgrading: Returning early since site is null.");
			return;
		}
		switch (upgradeActionName)
		{
		case "TranslationStateListRenaming":
			ULS.SendTraceTag(2410246u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationFeatureHandler.FeatureUpgrading: Will add Translation Status list.");
			Provisioner.MoveTranslationStateList(val);
			ULS.SendTraceTag(2410247u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationFeatureHandler.FeatureUpgrading: Did add Translation Status list.");
			break;
		case "TranslationGroupRoleAdding":
			ULS.SendTraceTag(2490628u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationFeatureHandler.FeatureUpgrading: Adding Translator Group and Role.");
			Provisioner.AddTranslatorGroupAndRole(val);
			ULS.SendTraceTag(2490629u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationFeatureHandler.FeatureUpgrading: Successfully added Translator Group and Role.");
			break;
		}
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1639330u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationFeatureHandler.FeatureUninstalling: Feature uninstalling.");
	}
}
