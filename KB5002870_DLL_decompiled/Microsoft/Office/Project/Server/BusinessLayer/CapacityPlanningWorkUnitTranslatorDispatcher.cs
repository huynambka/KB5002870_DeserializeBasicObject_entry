using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CapacityPlanningWorkUnitTranslatorDispatcher
{
	internal class CapacitySumWorkUnitTranslator : TimephasedWorkUnitTranslator
	{
		private Lazy<IDictionary<DateTime, double>> _aggregatedWorkByDate;

		internal CapacitySumWorkUnitTranslator(IEnumerable<IResourceCapacity> resourceCapacitiesInFTE)
		{
			if (resourceCapacitiesInFTE == null)
			{
				throw new ArgumentNullException("resourceCapacitiesInFTE");
			}
			_aggregatedWorkByDate = new Lazy<IDictionary<DateTime, double>>(() => (from timephasedCap in resourceCapacitiesInFTE.SelectMany((IResourceCapacity timephasedCap) => timephasedCap)
				group timephasedCap by timephasedCap.Date).ToDictionary((IGrouping<DateTime, ITimephasedIntervalData> grp) => grp.Key, (IGrouping<DateTime, ITimephasedIntervalData> grp) => grp.Sum((ITimephasedIntervalData interval) => interval.Value)));
		}

		public override double Translate(double work, DateTime intervalStart, DateTime intervalEnd)
		{
			if (!_aggregatedWorkByDate.Value.TryGetValue(intervalStart, out var value))
			{
				return 0.0;
			}
			return value;
		}
	}

	private IPlatformContext _context;

	private CapacityPlanningConsts.WorkUnits _workUnitType;

	private decimal _fteSetting;

	private double _workHoursPerDay;

	private Lazy<SvrDoc> _doc;

	private IFTEConverter _userDefinedConverter;

	private IDictionary<Guid, IFTEConverter> _workConverters = new Dictionary<Guid, IFTEConverter>();

	private IDictionary<Guid, IResourceCapacityProvider> _hourlyCapacityProvidersByResource;

	private IFTEConverter UserDefinedWorkFTEConverter
	{
		get
		{
			if (_userDefinedConverter == null)
			{
				long defaultCapacityPerDay = (long)(_fteSetting * 10000m);
				CompoundResourceCapacityProvider dbUnitsCapacityProvider = new CompoundResourceCapacityProvider(new StandardCalendarBasedCapacityProvider(_doc.Value.GetCalCntr().StandardCalendar, defaultCapacityPerDay), new AbsoluteDaysBasedCapacityProvider(defaultCapacityPerDay));
				ConvertDbUnitsToHoursCapacityProvider capacityProvider = new ConvertDbUnitsToHoursCapacityProvider(dbUnitsCapacityProvider);
				_userDefinedConverter = new FTEConverter(capacityProvider);
			}
			return _userDefinedConverter;
		}
	}

	internal CapacityPlanningWorkUnitTranslatorDispatcher(IPlatformContext context, CapacityPlanningConsts.WorkUnits workUnitsType, Dictionary<Guid, IResourceCapacityProvider> capacityInHoursProvidersByResource)
	{
		_context = context;
		_workUnitType = workUnitsType;
		if (workUnitsType == CapacityPlanningConsts.WorkUnits.FTEs)
		{
			_fteSetting = _context.Dal.Working.ResourcePlan.GetServerResPlanFTESetting();
		}
		if (capacityInHoursProvidersByResource != null)
		{
			_hourlyCapacityProvidersByResource = capacityInHoursProvidersByResource;
		}
		_doc = new Lazy<SvrDoc>(delegate
		{
			DalDataAccess dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
			return new SvrDoc(dalDataAccess.GetGlobalDocGuid(), dalDataAccess, null, bUseProjectResources: false);
		});
		if (workUnitsType == CapacityPlanningConsts.WorkUnits.Days)
		{
			_workHoursPerDay = (double)CapacityPlanningUtil.GetMinutesPerDay(_context, new Lazy<CalNode>(() => _doc.Value.GetCalCntr().GlobalStandardCalendar)) / 60.0;
		}
	}

	internal CapacityPlanningWorkUnitTranslatorDispatcher(CapacityPlanningConsts.WorkUnits workUnitsType, decimal fteSetting, double workHoursPerDay, SvrDoc doc, Dictionary<Guid, IResourceCapacityProvider> capacityProvidersByResource)
	{
		_workUnitType = workUnitsType;
		if (workUnitsType == CapacityPlanningConsts.WorkUnits.FTEs)
		{
			_fteSetting = fteSetting;
		}
		if (capacityProvidersByResource != null)
		{
			_hourlyCapacityProvidersByResource = capacityProvidersByResource;
		}
		_doc = new Lazy<SvrDoc>(() => doc);
		if (workUnitsType == CapacityPlanningConsts.WorkUnits.Days)
		{
			_workHoursPerDay = workHoursPerDay;
		}
	}

	internal ITimephasedWorkUnitTranslator GetAssignmentWorkTranslator(Guid resourceUid)
	{
		return _workUnitType switch
		{
			CapacityPlanningConsts.WorkUnits.Days => new WorkUnitsToDaysTranslator(_workHoursPerDay), 
			CapacityPlanningConsts.WorkUnits.Hours => new NoOpWorkUnitTranslator(), 
			CapacityPlanningConsts.WorkUnits.FTEs => new WorkUnitToFTETranslator(GetResourceWorkFTEConverter(resourceUid)), 
			_ => throw new NotSupportedException("Unsupported WorkUnits: " + _workUnitType), 
		};
	}

	internal ITimephasedWorkUnitTranslator GetCapacityTranslator(Guid resourceUid)
	{
		if (_workUnitType == CapacityPlanningConsts.WorkUnits.FTEs && _fteSetting < 0m)
		{
			return new ResourceCalendarBasedFTECapacityTranslator();
		}
		return GetAssignmentWorkTranslator(resourceUid);
	}

	internal ITimephasedWorkUnitTranslator GetCapacitySumTranslator(IEnumerable<IResourceCapacity> resourceCapacitiesInFTE)
	{
		if (_workUnitType == CapacityPlanningConsts.WorkUnits.FTEs)
		{
			if (_fteSetting < 0m)
			{
				return new CapacitySumWorkUnitTranslator(resourceCapacitiesInFTE);
			}
			return new UserDefinedHoursToFTECapacityTranslator(_doc.Value.GetCalCntr().StandardCalendar, _fteSetting);
		}
		return GetAssignmentWorkTranslator(Guid.Empty);
	}

	private IResourceCapacityProvider GetCapacityProviderForResource(Guid resUid)
	{
		CompoundResourceCapacityProvider dbUnitsCapacityProvider = new CompoundResourceCapacityProvider(new ResourceCalendarBasedCapacityProvider(_doc.Value, resUid), new AbsoluteDaysBasedCapacityProvider(_doc.Value.GetCalCntr().GetDefaultCapacityPerDay()));
		ConvertDbUnitsToHoursCapacityProvider convertDbUnitsToHoursCapacityProvider = new ConvertDbUnitsToHoursCapacityProvider(dbUnitsCapacityProvider);
		if (_hourlyCapacityProvidersByResource != null && _hourlyCapacityProvidersByResource.TryGetValue(resUid, out var value))
		{
			return new CompoundResourceCapacityProvider(value, convertDbUnitsToHoursCapacityProvider);
		}
		return convertDbUnitsToHoursCapacityProvider;
	}

	private IFTEConverter GetResourceWorkFTEConverter(Guid resUid)
	{
		if (_fteSetting < 0m)
		{
			if (!_workConverters.TryGetValue(resUid, out var value))
			{
				IResourceCapacityProvider capacityProviderForResource = GetCapacityProviderForResource(resUid);
				value = new FTEConverter(capacityProviderForResource);
				_workConverters[resUid] = value;
			}
			return value;
		}
		return UserDefinedWorkFTEConverter;
	}
}
