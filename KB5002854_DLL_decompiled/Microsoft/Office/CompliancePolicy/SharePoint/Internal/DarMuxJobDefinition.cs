using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("F6F9BA12-4184-4EE1-9DB5-77709B9FEE70")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class DarMuxJobDefinition<T> : SPContentDatabaseJobDefinition where T : DarMuxJobDefinition<T>, new()
{
	private const int maxRuningTimeOfIntervals = 10;

	private string defaultJobName;

	private SPMultiInstanceJobDBSelector<T> dbSelector;

	protected virtual bool FlightingEnabled => true;

	protected TimeSpan MaxRunTime
	{
		get
		{
			SPSchedule schedule = ((SPJobDefinition)this).Schedule;
			SPSecondSchedule val = (SPSecondSchedule)(object)((schedule is SPSecondSchedule) ? schedule : null);
			if (val != null)
			{
				return TimeSpan.FromSeconds(val.Interval * 10);
			}
			SPMinuteSchedule val2 = (SPMinuteSchedule)(object)((schedule is SPMinuteSchedule) ? schedule : null);
			if (val2 != null)
			{
				return TimeSpan.FromMinutes(val2.Interval * 10);
			}
			SPHourlySchedule val3 = (SPHourlySchedule)(object)((schedule is SPHourlySchedule) ? schedule : null);
			if (val3 != null)
			{
				return TimeSpan.FromHours(10.0);
			}
			return TimeSpan.FromDays(1.0);
		}
	}

	protected DarMuxJobDefinition(string defaultJobName, int maxJobCount)
	{
		if (string.IsNullOrEmpty(defaultJobName))
		{
			throw new ArgumentNullException("defaultJobName");
		}
		if (maxJobCount <= 0)
		{
			throw new ArgumentNullException("maxJobCount");
		}
		dbSelector = new SPMultiInstanceJobDBSelector<T>(this as T, defaultJobName, (string)null, maxJobCount);
		this.defaultJobName = defaultJobName;
	}

	protected DarMuxJobDefinition(string name, SPWebApplication webApplication, string defaultJobName, int maxJobCount)
		: base(name, webApplication)
	{
		if (string.IsNullOrEmpty(defaultJobName))
		{
			throw new ArgumentNullException("defaultJobName");
		}
		if (maxJobCount <= 0)
		{
			throw new ArgumentNullException("maxJobCount");
		}
		dbSelector = new SPMultiInstanceJobDBSelector<T>(this as T, defaultJobName, (string)null, maxJobCount);
		this.defaultJobName = defaultJobName;
	}

	protected virtual bool CanExecute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (!FlightingEnabled)
		{
			ULS.SendTraceTag(9281761u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Job [{0}] cannot run as job flighting is not enabled for current farm.", ((SPPersistedObject)this).Name);
			return false;
		}
		if (!dbSelector.CanExecute(contentDatabase))
		{
			ULS.SendTraceTag(9281762u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Job [{0}] skips database {1} as another instance will take care of it.", ((SPPersistedObject)this).Name, ((SPPersistedObject)contentDatabase).Name);
			return false;
		}
		if (jobState.ShouldStop)
		{
			ULS.SendTraceTag(9281763u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Job [{0}] skips database {1} as a stop signal is received.", ((SPPersistedObject)this).Name, ((SPPersistedObject)contentDatabase).Name);
			return false;
		}
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase))
		{
			ULS.SendTraceTag(9281792u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Job [{0}] skips database {1} as it's [Status={2}, ReadOnly={3}].", ((SPPersistedObject)this).Name, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status, ((SPDatabase)contentDatabase).IsReadOnly);
			return false;
		}
		if (SPWorkItemCollection.GetWorkItemCount(contentDatabase, SPComplianceConstants.DarTaskInfoWorkItemType) == 0)
		{
			ULS.SendTraceTag(9281793u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Job [{0}] skips database {1} as it has no Dar task work item.", ((SPPersistedObject)this).Name, ((SPPersistedObject)contentDatabase).Name);
			return false;
		}
		return true;
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (!CanExecute(contentDatabase, jobState))
		{
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		SPMonitoredScope val = new SPMonitoredScope(defaultJobName + "-Processing");
		try
		{
			Process(contentDatabase, jobState, utcNow);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void Validate()
	{
		SPComplianceUtility.ValidateComplianceTimerJob((SPJobDefinition)(object)this);
		((SPJobDefinition)this).Validate();
	}

	protected abstract void Process(SPContentDatabase contentDatabase, SPJobState jobState, DateTime startTime);
}
