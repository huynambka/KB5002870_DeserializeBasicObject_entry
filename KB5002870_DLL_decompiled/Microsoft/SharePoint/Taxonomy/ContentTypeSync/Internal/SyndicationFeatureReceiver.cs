using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal sealed class SyndicationFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		object parent = properties.Feature.Parent;
		SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		if (!((SPPersistedObject)(object)val == (SPPersistedObject)null) && !(val is SPAdministrationWebApplication))
		{
			EnsureSubscriberTimerJob(val);
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		object parent = properties.Feature.Parent;
		SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		if (!((SPPersistedObject)(object)val == (SPPersistedObject)null) && !(val is SPAdministrationWebApplication))
		{
			EnsureNoSubscriberTimerJob(val);
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	private static void EnsureSubscriberTimerJob(SPWebApplication webApplication)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		SubscriberTimerJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApplication.JobDefinitions).GetValue<SubscriberTimerJobDefinition>("MetadataSubscriberTimerJob");
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			value = new SubscriberTimerJobDefinition(webApplication);
			SPHourlySchedule val = new SPHourlySchedule();
			val.BeginMinute = 0;
			val.EndMinute = 59;
			((SPJobDefinition)value).Schedule = (SPSchedule)(object)val;
			((SPPersistedObject)value).Update();
			ULS.SendTraceTag(963535160u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Metadata subscriber timer job is created and associated with the web application {0}.", ((SPPersistedObject)webApplication).Name);
		}
	}

	private static void EnsureNoSubscriberTimerJob(SPWebApplication webApplication)
	{
		SubscriberTimerJobDefinition subscriberTimerJobDefinition = null;
		subscriberTimerJobDefinition = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApplication.JobDefinitions).GetValue<SubscriberTimerJobDefinition>("MetadataSubscriberTimerJob");
		if ((SPPersistedObject)(object)subscriberTimerJobDefinition != (SPPersistedObject)null)
		{
			((SPPersistedObject)subscriberTimerJobDefinition).Delete();
			ULS.SendTraceTag(963535201u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Removed metadata subscriber timer job from the web application {0}.", ((SPPersistedObject)webApplication).Name);
		}
	}
}
