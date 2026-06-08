using System;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class NonHeatmapGridDataSetProvider : GridDataSetProvider
{
	private IPlatformContext _context;

	private bool _utilizationColumnFlightEnabled;

	private Lazy<string> _utilizationFromEngagementsUIString;

	private Lazy<string> _projectAssnUIGroupString;

	private Lazy<string> _utilizationFromProjectAndEngagementsResourcePlanUIString;

	private Lazy<string> _utilizationFromTimesheetUIString;

	private Lazy<string> _timesheetGroupUIString;

	internal NonHeatmapGridDataSetProvider(CapacityPlanningDataProvider dataProvider, IPlatformContext context)
		: base(dataProvider)
	{
		_context = context;
		_utilizationColumnFlightEnabled = Flighting.IsFlightEnabled(context, ExpFeatureId.ProjectServer_CapacityPlanningUtilizationColumn);
		_projectAssnUIGroupString = new Lazy<string>(() => PSResourceManager.PSI.GetString("CAPACITY_PLANNING_PROJECT_ASSIGNMENTS"));
		_timesheetGroupUIString = new Lazy<string>(() => PSResourceManager.PSI.GetString("CAPACITY_PLANNING_TIMESHEETS"));
		_utilizationFromEngagementsUIString = new Lazy<string>(() => PSResourceManager.PSI.GetString("CAPACITY_PLANNING_HEATMAP_RESOURCE_ENGAGEMENTS"));
		_utilizationFromProjectAndEngagementsResourcePlanUIString = new Lazy<string>(() => PSResourceManager.PSI.GetString("CAPACITY_PLANNING_UTILIZATION_BOTH"));
		_utilizationFromTimesheetUIString = new Lazy<string>(() => PSResourceManager.PSI.GetString("CAPACITY_PLANNING_TIMESHEETS"));
	}

	protected override void AddRowsForResource(IResourceCapacity capacityData, ITimephasedWorkCollection workCollection)
	{
		DataRow availabilityRow = CreateAndPopulateCapacityRow(addAndReturnAvailabilityRow: true, capacityData);
		CreateAndPopulateWorkRows(workCollection, availabilityRow);
	}

	private DataRow CreateAndPopulateCapacityRow(bool addAndReturnAvailabilityRow, IResourceCapacity capacityData)
	{
		DataRow dataRow = CreateTimephasedRow(add: true, base.CapacityUIString, capacityData.ResourceName, base.CapacityUIString, Guid.Empty, capacityData.ResourceUid, string.Empty);
		AddTimephasedDataToRow(dataRow, capacityData);
		DataRow dataRow2 = null;
		if (addAndReturnAvailabilityRow)
		{
			dataRow2 = base.TimephasedTable.NewRow();
			dataRow2.ItemArray = dataRow.ItemArray;
			dataRow2[0] = PSUtility.NewSequentialUid();
			dataRow2[1] = base.AvailabilityUIString;
			dataRow2[3] = base.AvailabilityUIString;
			base.TimephasedTable.Rows.Add(dataRow2);
		}
		if (!addAndReturnAvailabilityRow)
		{
			return dataRow;
		}
		return dataRow2;
	}

	private void CreateAndPopulateWorkRows(ITimephasedWorkCollection work, DataRow availabilityRow = null)
	{
		if (work == null)
		{
			return;
		}
		foreach (ITimephasedWork item in work)
		{
			if (!TryGetTimephasedRowStrings(item, out var rowType, out var utilization))
			{
				ULS.SendTraceTag(20730011u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Unexpected, "{0}.CreateAndPopulateWorkRows could not get the proper rowType and Utilization string.", GetType().Name);
			}
			DataRow row = CreateTimephasedRow(add: false, item.Name, work.Name, rowType, item.Id, work.Id, utilization);
			if (AddTimephasedDataToRow(row, item, (!KillSwitch.CapacityPlanningShowCompleteTSDataKillSwitch_IsActivated && ShowCompleteTSDataInCapacityPlanningDatabaseUpgrade.IsInstalled(_context.Dal) && GetWrappedTimephasedWorkType(item) is ITimesheetWork) ? null : availabilityRow))
			{
				base.TimephasedTable.Rows.Add(row);
			}
		}
	}

	private static ITimephasedWork GetWrappedTimephasedWorkType(ITimephasedWork work)
	{
		while (work is TimephasedWorkTranslationAdapter)
		{
			work = ((TimephasedWorkTranslationAdapter)work).WrappedObject;
		}
		return work;
	}

	private bool TryGetTimephasedRowStrings(ITimephasedWork work, out string rowType, out string utilization)
	{
		bool result = true;
		work = GetWrappedTimephasedWorkType(work);
		if (work is ITimesheetWork)
		{
			rowType = (utilization = _timesheetGroupUIString.Value);
			if (_utilizationColumnFlightEnabled)
			{
				utilization = _utilizationFromTimesheetUIString.Value;
			}
		}
		else if (work is IAssignmentWithUtilization)
		{
			Microsoft.Office.Project.Server.Library.ResourcePlan.UtilizationType utilizationSetting = (Microsoft.Office.Project.Server.Library.ResourcePlan.UtilizationType)((IAssignmentWithUtilization)work).UtilizationSetting;
			rowType = (utilization = _projectAssnUIGroupString.Value);
			if (_utilizationColumnFlightEnabled)
			{
				switch (utilizationSetting)
				{
				case Microsoft.Office.Project.Server.Library.ResourcePlan.UtilizationType.FromResourcePlan:
					utilization = _utilizationFromEngagementsUIString.Value;
					break;
				case Microsoft.Office.Project.Server.Library.ResourcePlan.UtilizationType.FromProjectPlanThenResourcePlan:
					utilization = _utilizationFromProjectAndEngagementsResourcePlanUIString.Value;
					break;
				default:
					utilization = rowType;
					break;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(20730012u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Unexpected, "TryGetTimephasedRowStrings did not find an expected type. Type received: {0}", work.GetType().FullName);
			rowType = (utilization = string.Empty);
			result = false;
		}
		return result;
	}
}
