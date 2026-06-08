using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "C9CBFCEB-A676-404D-B2D0-36ADC487E9BC", CollectionChildItemType = typeof(TimeSheetPeriod), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods")]
public class TimeSheetPeriodCollection : PJClientCallable, IEnumerable<TimeSheetPeriod>, IEnumerable
{
	internal const string UrlSegment = "TimeSheetPeriods";

	internal const string UrlPath = "ProjectServer/TimeSheetPeriods";

	internal const string SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods";

	private Lazy<TimeSheetSettingsDataSet> _settingsData;

	private Lazy<TimesheetListDataSet> _listData;

	private Lazy<Dictionary<Guid, TimeSheetPeriod>> _periods;

	private bool _usingTestDataSet;

	internal static TimeSheetPeriodCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new TimeSheetPeriodCollection()).Value;

	internal TimeSheetSettingsDataSet.TimeSheetSettingsRow SettingsRow => _settingsData.Value.TimeSheetSettings.OfType<TimeSheetSettingsDataSet.TimeSheetSettingsRow>().FirstOrDefault();

	internal TimesheetListDataSet TestDataSet
	{
		get
		{
			if (!_usingTestDataSet)
			{
				return null;
			}
			return _listData.Value;
		}
		set
		{
			_usingTestDataSet = true;
			_listData = new Lazy<TimesheetListDataSet>(() => value);
		}
	}

	private TimeSheetPeriodCollection()
	{
		CheckTimeSheetAppPermission(submit: false);
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_settingsData = new Lazy<TimeSheetSettingsDataSet>(() => CallPSITag(1667288u, caller, (PSI psi) => psi.AdminWebService.ReadTimeSheetSettings()));
		_listData = new Lazy<TimesheetListDataSet>(() => CallPSITag(1667289u, caller, (PSI psi) => psi.CSOMWebService.ReadTimesheetList(EnterpriseResource.Self.Id, ValidationConst.MinProjectDate, ValidationConst.MaxProjectDate, 32)));
		Func<Dictionary<Guid, TimeSheetPeriod>> valueFactory = () => (from r in _listData.Value.Timesheets.OfType<TimesheetListDataSet.TimesheetsRow>()
			where r.RowState != DataRowState.Deleted
			select r).ToDictionary((TimesheetListDataSet.TimesheetsRow r) => r.WPRD_UID, (TimesheetListDataSet.TimesheetsRow r) => CreateTimeSheetPeriod(r));
		_periods = new Lazy<Dictionary<Guid, TimeSheetPeriod>>(valueFactory);
	}

	private TimeSheetPeriod CreateTimeSheetPeriod(TimesheetListDataSet.TimesheetsRow row)
	{
		TimeSheetPeriod timeSheetPeriod = new TimeSheetPeriod();
		timeSheetPeriod.ClientId = row.WPRD_UID;
		timeSheetPeriod.ListRow = row;
		timeSheetPeriod.ListData = _listData.Value;
		return timeSheetPeriod;
	}

	internal static void CheckTimeSheetAppPermission(bool submit)
	{
		if (!AppPermission.Check(AppPermissions.Scope.Statusing, AppPermissions.Right.SubmitStatus) && (submit || !AppPermission.Check(AppPermissions.Scope.EnterpriseResources, AppPermissions.Right.Read | AppPermissions.Right.Write)))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public TimeSheetPeriod GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public TimeSheetPeriod GetByGuid(Guid uid)
	{
		_periods.Value.TryGetValue(uid, out var value);
		return value;
	}

	public IEnumerator<TimeSheetPeriod> GetEnumerator()
	{
		return _periods.Value.Values.OrderBy((TimeSheetPeriod p) => p.Start).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
