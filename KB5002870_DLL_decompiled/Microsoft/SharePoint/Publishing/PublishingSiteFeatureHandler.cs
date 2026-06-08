using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PublishingSiteFeatureHandler : SPFeatureReceiver
{
	internal static void ValidateThatPublishingFeatureIsOffOnAllWebs(SPSite site)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (site == null)
		{
			return;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			SPFeatureQueryResultCollection val = site.QueryFeatures(FeatureIds.OfficePublishingWeb);
			using IEnumerator<SPFeature> enumerator = val.GetEnumerator();
			if (enumerator.MoveNext())
			{
				SPFeature current = enumerator.Current;
				string text = "";
				object parent = current.Parent;
				SPWeb val2 = (SPWeb)((parent is SPWeb) ? parent : null);
				if (val2 != null)
				{
					text = val2.Url;
				}
				throw new SPException(Resources.GetFormattedString("PreReqFeatureFoundBeforeDeactivating", Resources.GetBrandString("PublishingUberSiteFeatureTitle"), text));
			}
		});
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		object parent = properties.Feature.Parent;
		SPSite site = (SPSite)((parent is SPSite) ? parent : null);
		EnsureTranslationFeatureActivated(site);
	}

	internal static void EnsureTranslationFeatureActivated(SPSite site)
	{
		if (!TranslationFeatureActivated(site))
		{
			ULS.SendTraceTag(4551629u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Translation feature not activated. Activating translation feature: '{0}'", site.Url);
			site.Features.Add(SmsFeatureIds.Translation);
		}
	}

	internal static bool TranslationFeatureActivated(SPSite site)
	{
		return ((IEnumerable<SPFeature>)site.QueryFeatures(SmsFeatureIds.Translation)).Any((SPFeature feature) => feature.DefinitionId.Equals(SmsFeatureIds.Translation));
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		ULS.SendTraceTag(1587169u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Site Feature deactivation event handled.");
		object parent = properties.Feature.Parent;
		SPSite site = (SPSite)((parent is SPSite) ? parent : null);
		ValidateThatPublishingFeatureIsOffOnAllWebs(site);
		ULS.SendTraceTag(1587170u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Site Feature deactivation completed successfully.");
	}
}
