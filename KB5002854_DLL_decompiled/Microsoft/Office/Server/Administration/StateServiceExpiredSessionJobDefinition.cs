using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Guid("3EB1762B-CE2B-4279-87E5-C8B64F885BE4")]
internal sealed class StateServiceExpiredSessionJobDefinition : SPFirstAvailableServiceJobDefinition
{
	internal const string DefaultName = "StateServiceExpiredSessionJobDefinition";

	public override string DisplayName => StringResourceManager.GetString("StateServiceDeleteSessionsJobTitle");

	public override string Description => StringResourceManager.GetString("StateServiceDeleteSessionsJobDescription");

	public StateServiceExpiredSessionJobDefinition()
	{
	}

	private StateServiceExpiredSessionJobDefinition(string name, SPService service)
		: base(name, service)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		((SPJobDefinition)this).Schedule = (SPSchedule)new SPHourlySchedule();
	}

	public override void Execute(SPJobState jobState)
	{
		ULS.SendTraceTag(1651862580u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceExpiredSessionJobDefinition Executed.");
		foreach (StateDatabase item in new SPPersistedTypeCollection<StateDatabase>(SPFarm.Local))
		{
			try
			{
				StateSqlSession.DeleteExpiredSessions(item);
			}
			catch (StateServiceLocalizedException)
			{
			}
		}
	}

	internal static void EnsureJob(SPFarm farm)
	{
		if ((SPPersistedObject)(object)((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)farm.TimerService).JobDefinitions).GetValue<StateServiceExpiredSessionJobDefinition>("StateServiceExpiredSessionJobDefinition") == (SPPersistedObject)null)
		{
			StateServiceExpiredSessionJobDefinition stateServiceExpiredSessionJobDefinition = new StateServiceExpiredSessionJobDefinition("StateServiceExpiredSessionJobDefinition", (SPService)(object)farm.TimerService);
			try
			{
				((SPPersistedObject)stateServiceExpiredSessionJobDefinition).Update(true);
				ULS.SendTraceTag(1651862581u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceExpiredSessionJobDefinition created.");
			}
			catch (SPConcurrencyException)
			{
				ULS.SendTraceTag(1651862582u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "Ignoring SPConcurrencyException. StateServiceExpiredSessionJobDefinition created somewhere else.");
			}
			catch (SPDuplicateObjectException)
			{
				ULS.SendTraceTag(1651862584u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "EnsureJob - Ignoring SPDuplicateObjectException. StateServiceExpiredSessionJobDefinition created somewhere else.");
			}
		}
	}
}
