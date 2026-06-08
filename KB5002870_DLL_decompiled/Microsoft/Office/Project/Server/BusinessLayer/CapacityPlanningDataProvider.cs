using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class CapacityPlanningDataProvider : IDisposable
{
	internal class CapacityPlanningDataParameters
	{
		internal Dictionary<Guid, string> ResourceUidToName { get; private set; }

		internal ISet<Guid> ExpectedMissingCapacityResourcesIds { get; private set; }

		internal CapacityPlanningConsts.TimeScale Timescale { get; private set; }

		internal DateTime TimeRangeStart { get; private set; }

		internal DateTime TimeRangeEnd { get; private set; }

		internal bool IncludeProposedBookings { get; private set; }

		internal CapacityPlanningConsts.WorkUnits WorkUnits { get; private set; }

		internal CapacityPlanningDataParameters(Dictionary<Guid, string> resourceUidToName, ISet<Guid> expectedMissingCapacityResourcesIds, DateTime timeRangeStart, DateTime timeRangeEnd, CapacityPlanningConsts.TimeScale timescale, CapacityPlanningConsts.WorkUnits workUnits, bool includeProposedBookings)
		{
			ResourceUidToName = resourceUidToName;
			ExpectedMissingCapacityResourcesIds = expectedMissingCapacityResourcesIds;
			TimeRangeStart = timeRangeStart;
			TimeRangeEnd = timeRangeEnd;
			Timescale = timescale;
			WorkUnits = workUnits;
			IncludeProposedBookings = includeProposedBookings;
		}
	}

	private DAL _dal;

	private Lazy<CapacityPlanningWorkUnitTranslatorDispatcher> _translatorDispatcher;

	private ICollection<TimephasedPeriod> _intervals;

	private Dictionary<DateTime, TimephasedPeriod> _intervalMap;

	private IEnumerable<IResourceCapacity> _resourceCapacities;

	private IEnumerable<ITimephasedWorkCollection> _workCollections;

	private ReportingResourceCapacityPlanningDataSet _reportingData;

	private Lazy<int> _firstDayOfWeek;

	private bool disposedValue;

	protected CapacityPlanningDataParameters DataParameters { get; private set; }

	protected ReportingResourceCapacityPlanningDataSet ReportingData
	{
		get
		{
			if (_reportingData == null)
			{
				_reportingData = new ReportingResourceCapacityPlanningDataSet();
				ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest("CapacityPlanning");
				QueueDataRequests(sqlBatchRequest, _dal);
				sqlBatchRequest.ProcessRequests();
			}
			return _reportingData;
		}
	}

	internal bool IsFTE => DataParameters.WorkUnits == CapacityPlanningConsts.WorkUnits.FTEs;

	internal ICollection<TimephasedPeriod> Intervals
	{
		get
		{
			if (_intervals == null)
			{
				ProcessIntervals();
			}
			return _intervals;
		}
	}

	internal IEnumerable<IResourceCapacity> ResourceCapacities
	{
		get
		{
			if (_resourceCapacities == null)
			{
				InitCapacityData();
			}
			return _resourceCapacities.Select((IResourceCapacity c) => WrapCapacity(c)).ToArray();
		}
	}

	internal IEnumerable<ITimephasedWorkCollection> WorkCollections
	{
		get
		{
			if (_workCollections == null)
			{
				_workCollections = ProcessAssignmentData();
			}
			return _workCollections;
		}
	}

	protected virtual IEnumerable<DateTime> IntervalStartDates
	{
		get
		{
			if (SPKillSwitch.IsActivated(CapacityPlanningData.CapacityPlanningTeamResourceKillSwitch, "09/25/2017", "ProjectServer_CapacityPlanningTeamResource") || (ReportingData.CapacityData != null && ReportingData.CapacityData.Rows.Count > 0))
			{
				return from row in ReportingData.CapacityData.OfType<ReportingResourceCapacityPlanningDataSet.CapacityDataRow>()
					select row.TimeByDay;
			}
			return new TimephasedIntervals(DataParameters.TimeRangeStart, DataParameters.TimeRangeEnd, capacityPlanningTimescaleToTimeScaleClass(DataParameters.Timescale), (DayOfWeek)FirstDayOfWeek).Select((TimephasedInterval interval) => interval.IntervalStart);
		}
	}

	protected int FirstDayOfWeek => _firstDayOfWeek.Value;

	internal TimephasedPeriod GetTimephasedPeriodByDate(DateTime date)
	{
		if (_intervalMap == null)
		{
			ProcessIntervals();
		}
		if (!_intervalMap.TryGetValue(date.Date, out var value))
		{
			ULS.SendTraceTag(20730010u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Unexpected, "Did not find timephased date {0} in our interval map spanning from {1} to {2}", date, _intervalMap.Keys.Min(), _intervalMap.Keys.Max());
			throw new InvalidOperationException("Cannot request a date outside of the valid timephased range.");
		}
		return value;
	}

	protected virtual void QueueDataRequests(ISqlBatchRequest batchRequest, DAL dal)
	{
		dal.Reporting.ReportingResource.GetCapacityForResources2(batchRequest, DataParameters.ResourceUidToName.Keys.ToSet(), (int)DataParameters.Timescale, DataParameters.TimeRangeStart, DataParameters.TimeRangeEnd, FirstDayOfWeek, delegate(BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> result)
		{
			ReportingData.Merge(result.DataSet);
		});
	}

	protected CapacityPlanningDataProvider(IPlatformContext context, CapacityPlanningDataParameters dataParameters)
	{
		CapacityPlanningDataProvider capacityPlanningDataProvider = this;
		if (dataParameters == null)
		{
			throw new ArgumentNullException("dataParameters");
		}
		if (dataParameters.ResourceUidToName == null)
		{
			throw new ArgumentException("dataParameters must specify a non-null set of resource Uids.");
		}
		_dal = context.Dal;
		DataParameters = dataParameters;
		_translatorDispatcher = new Lazy<CapacityPlanningWorkUnitTranslatorDispatcher>(delegate
		{
			capacityPlanningDataProvider.InitCapacityData();
			return new CapacityPlanningWorkUnitTranslatorDispatcher(context, capacityPlanningDataProvider.DataParameters.WorkUnits, capacityPlanningDataProvider._resourceCapacities.ToDictionary((Func<IResourceCapacity, Guid>)((IResourceCapacity cap) => cap.ResourceUid), (Func<IResourceCapacity, IResourceCapacityProvider>)((IResourceCapacity cap) => new ResourceCapacityFromTimephasedProvider(cap.Select((ITimephasedIntervalData c) => capacityPlanningDataProvider.CapacityIntervalFromTimephasedIntervalData(c))))));
		});
		_firstDayOfWeek = new Lazy<int>(delegate
		{
			Admin admin = new Admin(context);
			int firstDayOfWeek = admin.GetFirstDayOfWeek();
			return (firstDayOfWeek != 0) ? firstDayOfWeek : (firstDayOfWeek + 7);
		});
	}

	protected CapacityPlanningDataProvider(ReportingResourceCapacityPlanningDataSet ds, CapacityPlanningDataParameters dataParams, CapacityPlanningWorkUnitTranslatorDispatcher dispatcher, int firstDayOfWeek)
	{
		_reportingData = ds;
		DataParameters = dataParams;
		Func<CapacityPlanningWorkUnitTranslatorDispatcher> valueFactory = () => dispatcher;
		_translatorDispatcher = new Lazy<CapacityPlanningWorkUnitTranslatorDispatcher>(valueFactory);
		_firstDayOfWeek = new Lazy<int>(() => firstDayOfWeek);
	}

	private void InitCapacityData()
	{
		if (_resourceCapacities != null)
		{
			return;
		}
		if (SPKillSwitch.IsActivated(CapacityPlanningData.CapacityPlanningTeamResourceKillSwitch, "09/25/2017", "ProjectServer_CapacityPlanningTeamResource"))
		{
			_resourceCapacities = (from row in (ReportingData.CapacityData ?? new ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable()).Rows.OfType<ReportingResourceCapacityPlanningDataSet.CapacityDataRow>()
				group row by row.ResourceUID into grp
				select new ResourceTimephasedCapacity(grp)).ToArray();
			return;
		}
		Dictionary<Guid, IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.CapacityDataRow>> lookup = (from row in (ReportingData.CapacityData ?? new ReportingResourceCapacityPlanningDataSet.CapacityDataDataTable()).Rows.OfType<ReportingResourceCapacityPlanningDataSet.CapacityDataRow>()
			group row by row.ResourceUID).ToDictionary((IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.CapacityDataRow> grp) => grp.Key);
		IEnumerable<DateTime> timephasedPeriods = Intervals.Select((TimephasedPeriod timephasedPeriod) => timephasedPeriod.Start);
		_resourceCapacities = ((IEnumerable<IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.CapacityDataRow>>)lookup.Values).Select((Func<IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.CapacityDataRow>, IResourceCapacity>)((IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.CapacityDataRow> grp) => new ResourceTimephasedCapacity(grp))).Concat(from guid in DataParameters.ExpectedMissingCapacityResourcesIds ?? new HashSet<Guid>()
			where !lookup.ContainsKey(guid) && DataParameters.ResourceUidToName.ContainsKey(guid)
			select new EmptyCapacityTranslationAdapter(timephasedPeriods, guid, DataParameters.ResourceUidToName[guid])).ToArray();
	}

	private void ProcessIntervals()
	{
		SortedSet<DateTime> sortedSet = new SortedSet<DateTime>(IntervalStartDates);
		sortedSet.Add(DataParameters.TimeRangeEnd.AddDays(1.0).Date);
		List<DateTime> list = sortedSet.ToList();
		List<TimephasedPeriod> list2 = new List<TimephasedPeriod>();
		_intervalMap = new Dictionary<DateTime, TimephasedPeriod>();
		for (int i = 0; i < list.Count - 1; i++)
		{
			TimephasedPeriod timephasedPeriod = new TimephasedPeriod();
			timephasedPeriod.Index = i;
			timephasedPeriod.Start = list[i];
			timephasedPeriod.End = list[i + 1];
			TimephasedPeriod timephasedPeriod2 = timephasedPeriod;
			list2.Add(timephasedPeriod2);
			DateTime dateTime = timephasedPeriod2.Start.Date;
			while (dateTime < timephasedPeriod2.End.Date)
			{
				_intervalMap[dateTime] = timephasedPeriod2;
				dateTime = dateTime.AddDays(1.0);
			}
		}
		_intervals = list2;
	}

	protected abstract IEnumerable<ITimephasedWorkCollection> ProcessAssignmentData();

	protected virtual ITimephasedWork WrapTimephasedWorkObject(ITimephasedWork work, Guid resUid)
	{
		return new TimephasedWorkTranslationAdapter(work, _translatorDispatcher.Value.GetAssignmentWorkTranslator(resUid), (DateTime date) => GetTimephasedPeriodByDate(date));
	}

	protected IResourceCapacity WrapCapacity(IResourceCapacity capacity)
	{
		ITimephasedWorkUnitTranslator translator = ((capacity.ResourceUid == Guid.Empty) ? _translatorDispatcher.Value.GetCapacitySumTranslator(ResourceCapacities) : _translatorDispatcher.Value.GetCapacityTranslator(capacity.ResourceUid));
		return new ResourceCapacityTranslationAdapter(capacity, translator, (DateTime date) => GetTimephasedPeriodByDate(date));
	}

	private IResourceCapacityInterval CapacityIntervalFromTimephasedIntervalData(ITimephasedIntervalData intervalData)
	{
		ResourceCapacityInterval resourceCapacityInterval = new ResourceCapacityInterval();
		resourceCapacityInterval.Capacity = intervalData.Value;
		resourceCapacityInterval.IntervalStart = intervalData.Date;
		resourceCapacityInterval.IntervalEnd = GetTimephasedPeriodByDate(intervalData.Date).End;
		return resourceCapacityInterval;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (disposing && _reportingData != null)
			{
				_reportingData.Dispose();
			}
			_translatorDispatcher = null;
			_intervals = null;
			_intervalMap = null;
			_resourceCapacities = null;
			_workCollections = null;
			disposedValue = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private TimeScaleClass.TimeScale capacityPlanningTimescaleToTimeScaleClass(CapacityPlanningConsts.TimeScale capacityPlanningTimeScale)
	{
		return capacityPlanningTimeScale switch
		{
			CapacityPlanningConsts.TimeScale.Weeks => TimeScaleClass.TimeScale.Weeks, 
			CapacityPlanningConsts.TimeScale.Months => TimeScaleClass.TimeScale.Months, 
			CapacityPlanningConsts.TimeScale.Quarters => TimeScaleClass.TimeScale.Quarters, 
			CapacityPlanningConsts.TimeScale.Years => TimeScaleClass.TimeScale.Years, 
			_ => TimeScaleClass.TimeScale.Days, 
		};
	}
}
