using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("D8D80701-B2ED-4938-B693-2DF0E07BB97A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class UnifiedRetentionMuxJobDefinition<T> : SPContentDatabaseJobDefinition where T : UnifiedRetentionMuxJobDefinition<T>, new()
{
	private string defaultJobName;

	private SPMultiInstanceJobDBSelector<T> dbSelector;

	protected virtual bool FlightingEnabled => true;

	protected UnifiedRetentionMuxJobDefinition(string defaultJobName, int maxJobCount)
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

	protected UnifiedRetentionMuxJobDefinition(string name, SPWebApplication webApplication, string defaultJobName, int maxJobCount)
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
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (!FlightingEnabled)
		{
			ULS.SendTraceTag(18953423u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Job [{0}] cannot run as job flighting is not enabled for current farm.", ((SPPersistedObject)this).Name);
			return false;
		}
		if (!dbSelector.CanExecute(contentDatabase))
		{
			ULS.SendTraceTag(18953424u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Job [{0}] skips database {1} as another instance will take care of it.", ((SPPersistedObject)this).Name, ((SPPersistedObject)contentDatabase).Name);
			return false;
		}
		if (jobState.ShouldStop)
		{
			ULS.SendTraceTag(18953425u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Job [{0}] skips database {1} as a stop signal is received.", ((SPPersistedObject)this).Name, ((SPPersistedObject)contentDatabase).Name);
			return false;
		}
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase))
		{
			ULS.SendTraceTag(18953426u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Job [{0}] skips database {1} as it's [Status={2}, ReadOnly={3}].", ((SPPersistedObject)this).Name, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status, ((SPDatabase)contentDatabase).IsReadOnly);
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

	protected abstract void Process(SPContentDatabase contentDatabase, SPJobState jobState, DateTime startTime);
}
