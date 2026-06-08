using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.DataEdit.Reporting;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal abstract class ContourBasedTimephasedDataSync<TTimephasedDataUdtRecord, TEntityIdInfo> : TimephasedDataSync where TTimephasedDataUdtRecord : new()
{
	private const int OneDayIntervalInMinutes = 1440;

	protected readonly ReportingData _timephasedDataSerializer;

	protected abstract DataTable EntitiesWithTimephasedDataTable { get; }

	protected ContourBasedTimephasedDataSync(Guid projectUid, ReportingProjectData nonTimephasedData, ReportingData timephasedDataSerializer, ReportingProjectDal dal, IPlatformContext context, Action<string, int> logStatsDelegate)
		: base(projectUid, nonTimephasedData, dal, context, logStatsDelegate)
	{
		if (timephasedDataSerializer == null)
		{
			throw new ArgumentNullException("timephasedDataSerializer");
		}
		_timephasedDataSerializer = timephasedDataSerializer;
		_taskBatchList = new List<List<Guid>>();
	}

	protected override void SyncTimephasedDataToReporting()
	{
		_context.Dal.Transact(delegate
		{
			TEntityIdInfo[] array = (from row in EntitiesWithTimephasedDataTable.Rows.OfType<DataRow>()
				select GetEntityIdInfo(row)).ToArray();
			int index = 0;
			int num = 0;
			while (num < array.Length)
			{
				_error.SendTraceTag(2488071u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "{0}: Skipping {1} guids and reading the rest.", SyncPhaseName, num);
				DataTable timephasedDataForEntities = GetTimephasedDataForEntities(array.Skip(num), 1440, out index);
				_error.SendTraceTag(18958484u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "{0}: Begin Inserted Data for {1} guids", SyncPhaseName, index);
				List<Guid> item = (from row in timephasedDataForEntities.AsEnumerable()
					select row.Field<Guid>("TaskUID")).Distinct().ToList();
				_taskBatchList.Add(item);
				_error.SendTraceTag(2488072u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "{0}: Read Data for {1} guids successfully", SyncPhaseName, index);
				WriteTimephasedDataRecords(GetTimephasedDataStreamed(timephasedDataForEntities));
				num += index;
				_error.SendTraceTag(2488073u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "{0}: Complete Inserted Data for {1} guids successfully", SyncPhaseName, index);
			}
		}, delegate
		{
			_error.SendTraceTag(7725581u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Failed to sync entity: {0} to RDB", SyncPhaseName);
		}, IsolationLevel.Serializable);
	}

	protected abstract TEntityIdInfo GetEntityIdInfo(DataRow entityRow);

	protected abstract DataTable GetTimephasedDataForEntities(IEnumerable<TEntityIdInfo> entities, int interval, out int index);

	protected abstract void WriteTimephasedDataRecords(IEnumerable<TTimephasedDataUdtRecord> recordsToWrite);

	protected abstract void FillUdtRecordFromRow(DataRow timephasedDataRow, ref TTimephasedDataUdtRecord record);

	private IEnumerable<TTimephasedDataUdtRecord> GetTimephasedDataStreamed(DataTable timephasedDataTable)
	{
		int recordsCount = 0;
		TTimephasedDataUdtRecord record = new TTimephasedDataUdtRecord();
		foreach (DataRow row in timephasedDataTable.Rows)
		{
			recordsCount++;
			FillUdtRecordFromRow(row, ref record);
			yield return record;
		}
		_error.SendTraceTag(2155668u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "{0}: Preparing to sync {1} records", SyncPhaseName, recordsCount);
		_logStatsDelegate(StatsText, recordsCount);
	}
}
