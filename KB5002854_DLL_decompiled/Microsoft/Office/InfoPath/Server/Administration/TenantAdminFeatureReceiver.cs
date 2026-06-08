using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.Administration;

internal abstract class TenantAdminFeatureReceiver : SPFeatureReceiver
{
	protected abstract string LoggingName { get; }

	protected abstract string PropertyName { get; }

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if ((int)properties.Definition.Scope != 3 || !(properties.Feature.Parent is SPWeb))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_administration, ULSTraceLevel.High))
			{
				ULS.SendTraceTag(1832007543u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.High, "{0}: FeatureActivated called for unexpected feature: {1}", LoggingName, properties.Definition.Name);
			}
		}
		else if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832007544u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose, "{0}: activated {1}", LoggingName, properties.Definition.Name);
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if ((int)properties.Definition.Scope != 3 || !(properties.Feature.Parent is SPWeb))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_administration, ULSTraceLevel.High))
			{
				ULS.SendTraceTag(1832007545u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.High, "{0}: FeatureDeactivating called for unexpected feature: {1}", LoggingName, properties.Definition.Name);
			}
			return;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832007546u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose, "{0}: deactivating {1}", LoggingName, properties.Definition.Name);
		}
		SPSiteSubscriptionPropertyCollection propertyCollection = GetPropertyCollection(properties);
		if (propertyCollection != null)
		{
			propertyCollection.SetValue(PropertyName, false);
			((SPSiteSubscriptionSettingsObject)propertyCollection).Update();
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1832007728u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose, "{0}: setting subscription property {1} to false", LoggingName, PropertyName);
			}
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832007729u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose, "{0}: installing {1}", LoggingName, properties.Definition.Name);
		}
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832007730u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose, "{0}: uninstalling {1}", LoggingName, properties.Definition.Name);
		}
	}

	private static SPSiteSubscriptionPropertyCollection GetPropertyCollection(SPFeatureReceiverProperties properties)
	{
		SPSiteSubscriptionPropertyCollection result = null;
		try
		{
			object parent = properties.Feature.Parent;
			SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
			SPSiteSubscription siteSubscription = val.Site.SiteSubscription;
			if (siteSubscription == null)
			{
				ULS.SendTraceTag(1832007731u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.High, "{0}: Feature requires a site inside a site subscription");
			}
			else
			{
				SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
				if (local == null)
				{
					ULS.SendTraceTag(1832007732u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.High, "{0}: Feature requires Subscription Settings Service is running");
				}
				else
				{
					result = local.GetProperties(siteSubscription);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1832007733u, ULSCat.msoulscat_formservices_administration, ex);
			throw;
		}
		return result;
	}
}
