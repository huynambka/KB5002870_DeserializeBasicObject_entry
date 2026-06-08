using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

[Guid("CDC157BA-B410-46bd-8490-D0076E3B8D4A")]
internal class SubscriberTimerJobDefinition : SPAllSitesJobDefinition
{
	internal const string TimerJobName = "MetadataSubscriberTimerJob";

	private Subscriber subscriber;

	public override bool EnableBackup => true;

	public override string DisplayName => Resources.GetString("SubscriberTimerJobTitle");

	public override string Description => Resources.GetString("DescriptionSubscriberTimerJob");

	public SubscriberTimerJobDefinition()
	{
	}

	internal SubscriberTimerJobDefinition(SPWebApplication webApplication)
		: base("MetadataSubscriberTimerJob", webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SubscriberTimerJobDefinition.Execute", TaggingUtilities.ReserveTag(7693025u), TaggingUtilities.ReserveTag(7693026u), TaggingUtilities.ReserveTag(7693027u), (SPLogType)0);
		ULS.SendTraceTag(947484976u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Content type subscriber timer job starts.");
		if ((int)((SPPersistedObject)((SPJobDefinition)this).WebApplication).Status != 0)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7693056u), "web app is not online.");
			return;
		}
		subscriber = new Subscriber();
		try
		{
			((SPAllSitesJobDefinition)this).Execute(contentDatabase, jobState);
		}
		finally
		{
			ULS.SendTraceTag(947485236u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ContentTypeSynchronize in finally block");
			subscriber.Dispose();
		}
		ULS.SendTraceTag(963535155u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Content type subscriber timer job ends.");
		sPReliabilityMonitor.Success();
	}

	public override void ProcessSite(SPSite site, SPJobState jobState)
	{
		subscriber.ProcessSite(site);
	}
}
