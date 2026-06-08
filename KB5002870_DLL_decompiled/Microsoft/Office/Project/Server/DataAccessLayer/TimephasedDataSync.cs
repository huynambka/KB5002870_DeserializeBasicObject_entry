using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal abstract class TimephasedDataSync
{
	protected readonly ReportingProjectData _nonTimephasedProjectData;

	protected readonly ReportingProjectDal _dal;

	protected readonly Guid _projectUid;

	protected readonly Action<string, int> _logStatsDelegate;

	protected readonly IPSError _error;

	protected IPlatformContext _context;

	protected List<List<Guid>> _taskBatchList;

	public List<List<Guid>> TaskBatchList => _taskBatchList;

	protected abstract string SyncPhaseName { get; }

	protected abstract string StatsText { get; }

	protected abstract bool HasNewTimephasedDataForSync { get; }

	protected TimephasedDataSync(Guid projectUid, ReportingProjectData nonTimephasedData, ReportingProjectDal dal, IPlatformContext context, Action<string, int> logStatsDelegate)
	{
		if (dal == null)
		{
			throw new ArgumentNullException("dal");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (logStatsDelegate == null)
		{
			throw new ArgumentNullException("logStatsDelegate");
		}
		if (nonTimephasedData == null)
		{
			throw new ArgumentNullException("nonTimephasedData");
		}
		if (projectUid == Guid.Empty)
		{
			throw new ArgumentException("The project unique identifier is not valid", "projectUid");
		}
		_nonTimephasedProjectData = nonTimephasedData;
		_logStatsDelegate = logStatsDelegate;
		_dal = dal;
		_context = context;
		_error = context.Error;
	}

	public virtual void PerformSync()
	{
		if (!HasNewTimephasedDataForSync)
		{
			_error.SendTraceTag(2155669u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0}: Skipped because there is nothing to sync", new object[1] { SyncPhaseName }));
		}
		else
		{
			SyncTimephasedDataToReporting();
		}
	}

	protected abstract void SyncTimephasedDataToReporting();
}
