using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "172753F4-E546-48C5-ACCA-AA13D3B28C63", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(TimeSheetObjectFactory), PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')/TimeSheet")]
public class TimeSheet : PJClientCallable
{
	internal const string UrlSegment = "TimeSheet";

	internal const string SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')/TimeSheet";

	private Lazy<Uri> _urlPath;

	private Lazy<TimeSheetLineCollection> _lines;

	private Lazy<TimesheetDataSet> _timeSheetData;

	private bool _usingTestDataSet;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(12)
	{
		{ "TS_NAME", "Name" },
		{ "TS_COMMENTS", "Comments" },
		{ "TS_ENTRY_MODE_ENUM", "EntryMode" },
		{ "TS_IS_CONTROLLED_BY_OWNER", "IsControlledByOwner" },
		{ "TS_IS_PROCESSED", "IsProcessed" },
		{ "TS_STATUS_ENUM", "Status" },
		{ "TS_TOTAL_ACT_VALUE", "TotalActualWork" },
		{ "TS_GRAND_TOTAL_ACT_VALUE", "TotalWork" },
		{ "TS_TOTAL_ACT_NON_BILLABLE_VALUE", "TotalNonBillableWork" },
		{ "TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE", "TotalNonBillableOvertimeWork" },
		{ "TS_TOTAL_ACT_OVT_VALUE", "TotalOvertimeWork" },
		{ "TS_WEEK_STARTS_ON", "WeekStartsOn" }
	});

	internal TimesheetDataSet TimeSheetData => _timeSheetData.Value;

	internal TimesheetDataSet.HeadersRow TimeSheetRow => TimeSheetData.Headers.OfType<TimesheetDataSet.HeadersRow>().FirstOrDefault();

	internal TimesheetListDataSet.TimesheetsRow ListRow => Period.ListRow;

	internal TimesheetListDataSet ListData => Period.ListData;

	internal TimesheetDataSet TestDataSet
	{
		get
		{
			if (!_usingTestDataSet)
			{
				return null;
			}
			return _timeSheetData.Value;
		}
		set
		{
			_usingTestDataSet = true;
			_timeSheetData = new Lazy<TimesheetDataSet>(() => value);
		}
	}

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => base.ClientId.ToString(null, CultureInfo.InvariantCulture);

	[ClientCallableProperty]
	public Guid Id => TimeSheetRow.TS_UID;

	[ClientCallableProperty(SetProperty = false)]
	public TimeSheetPeriod Period { get; internal set; }

	[ClientCallableProperty]
	public SPUser Creator
	{
		get
		{
			if (!TimeSheetRow.IsTS_CREATOR_RES_UIDNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(TimeSheetRow.TS_CREATOR_RES_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public SPUser Manager
	{
		get
		{
			if (!TimeSheetRow.IsRES_TIMESHEET_MGR_UIDNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(TimeSheetRow.RES_TIMESHEET_MGR_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty(Name = "Lines")]
	public TimeSheetLineCollection Lines => _lines.Value;

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			if (!TimeSheetRow.IsTS_NAMENull())
			{
				return TimeSheetRow.TS_NAME;
			}
			return null;
		}
		set
		{
			TimeSheetRow.TS_NAME = value;
		}
	}

	[ClientCallableProperty]
	public string Comments
	{
		get
		{
			if (!TimeSheetRow.IsTS_COMMENTSNull())
			{
				return TimeSheetRow.TS_COMMENTS;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public TimeSheetEntryMode EntryMode
	{
		get
		{
			return EnumConverter.ToEnumValue<TimeSheetEntryMode>(TimeSheetRow.TS_ENTRY_MODE_ENUM);
		}
		set
		{
			if (value != TimeSheetEntryMode.NotSpecified)
			{
				TimeSheetRow.TS_ENTRY_MODE_ENUM = (byte)EnumConverter.ToInt(value);
			}
		}
	}

	[ClientCallableProperty]
	public bool IsControlledByOwner
	{
		get
		{
			if (!TimeSheetRow.IsTS_IS_CONTROLLED_BY_OWNERNull())
			{
				return TimeSheetRow.TS_IS_CONTROLLED_BY_OWNER;
			}
			return false;
		}
		set
		{
			TimeSheetRow.TS_IS_CONTROLLED_BY_OWNER = value;
		}
	}

	[ClientCallableProperty]
	public bool IsProcessed
	{
		get
		{
			if (!TimeSheetRow.IsTS_IS_PROCESSEDNull())
			{
				return TimeSheetRow.TS_IS_PROCESSED;
			}
			return false;
		}
		set
		{
			TimeSheetRow.TS_IS_PROCESSED = value;
		}
	}

	[ClientCallableProperty]
	public TimeSheetStatus Status
	{
		get
		{
			if (!TimeSheetRow.IsTS_STATUS_ENUMNull())
			{
				return EnumConverter.ToEnumValue<TimeSheetStatus>(TimeSheetRow.TS_STATUS_ENUM);
			}
			return TimeSheetStatus.NotSpecified;
		}
		set
		{
			if (value == TimeSheetStatus.NotSpecified)
			{
				TimeSheetRow.SetTS_STATUS_ENUMNull();
			}
			else
			{
				TimeSheetRow.TS_STATUS_ENUM = (byte)EnumConverter.ToInt(value);
			}
		}
	}

	protected IWork TotalActualWorkBase
	{
		get
		{
			if (TimeSheetRow.IsTS_TOTAL_ACT_VALUENull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)TimeSheetRow.TS_TOTAL_ACT_VALUE;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				TimeSheetRow.SetTS_TOTAL_ACT_VALUENull();
			}
			else
			{
				TimeSheetRow.TS_TOTAL_ACT_VALUE = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan TotalActualWorkTimeSpan
	{
		get
		{
			IWork totalActualWorkBase = TotalActualWorkBase;
			if (totalActualWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * totalActualWorkBase.Value);
		}
		set
		{
			IWork totalActualWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				totalActualWorkBase = work;
			}
			TotalActualWorkBase = totalActualWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int TotalActualWorkMilliseconds
	{
		get
		{
			TimeSpan totalActualWorkTimeSpan = TotalActualWorkTimeSpan;
			if (totalActualWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)totalActualWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan totalActualWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				totalActualWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			TotalActualWorkTimeSpan = totalActualWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string TotalActualWork
	{
		get
		{
			return FormatWork(TotalActualWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			TotalActualWorkBase = work;
		}
	}

	protected IWork TotalWorkBase
	{
		get
		{
			if (TimeSheetRow.IsTS_GRAND_TOTAL_ACT_VALUENull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)TimeSheetRow.TS_GRAND_TOTAL_ACT_VALUE;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				TimeSheetRow.SetTS_GRAND_TOTAL_ACT_VALUENull();
			}
			else
			{
				TimeSheetRow.TS_GRAND_TOTAL_ACT_VALUE = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan TotalWorkTimeSpan
	{
		get
		{
			IWork totalWorkBase = TotalWorkBase;
			if (totalWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * totalWorkBase.Value);
		}
		set
		{
			IWork totalWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				totalWorkBase = work;
			}
			TotalWorkBase = totalWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int TotalWorkMilliseconds
	{
		get
		{
			TimeSpan totalWorkTimeSpan = TotalWorkTimeSpan;
			if (totalWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)totalWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan totalWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				totalWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			TotalWorkTimeSpan = totalWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string TotalWork
	{
		get
		{
			return FormatWork(TotalWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			TotalWorkBase = work;
		}
	}

	protected IWork TotalNonBillableWorkBase
	{
		get
		{
			if (TimeSheetRow.IsTS_TOTAL_ACT_NON_BILLABLE_VALUENull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)TimeSheetRow.TS_TOTAL_ACT_NON_BILLABLE_VALUE;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				TimeSheetRow.SetTS_TOTAL_ACT_NON_BILLABLE_VALUENull();
			}
			else
			{
				TimeSheetRow.TS_TOTAL_ACT_NON_BILLABLE_VALUE = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan TotalNonBillableWorkTimeSpan
	{
		get
		{
			IWork totalNonBillableWorkBase = TotalNonBillableWorkBase;
			if (totalNonBillableWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * totalNonBillableWorkBase.Value);
		}
		set
		{
			IWork totalNonBillableWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				totalNonBillableWorkBase = work;
			}
			TotalNonBillableWorkBase = totalNonBillableWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int TotalNonBillableWorkMilliseconds
	{
		get
		{
			TimeSpan totalNonBillableWorkTimeSpan = TotalNonBillableWorkTimeSpan;
			if (totalNonBillableWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)totalNonBillableWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan totalNonBillableWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				totalNonBillableWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			TotalNonBillableWorkTimeSpan = totalNonBillableWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string TotalNonBillableWork
	{
		get
		{
			return FormatWork(TotalNonBillableWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			TotalNonBillableWorkBase = work;
		}
	}

	protected IWork TotalNonBillableOvertimeWorkBase
	{
		get
		{
			if (TimeSheetRow.IsTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUENull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)TimeSheetRow.TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				TimeSheetRow.SetTS_TOTAL_ACT_NON_BILLABLE_OVT_VALUENull();
			}
			else
			{
				TimeSheetRow.TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan TotalNonBillableOvertimeWorkTimeSpan
	{
		get
		{
			IWork totalNonBillableOvertimeWorkBase = TotalNonBillableOvertimeWorkBase;
			if (totalNonBillableOvertimeWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * totalNonBillableOvertimeWorkBase.Value);
		}
		set
		{
			IWork totalNonBillableOvertimeWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				totalNonBillableOvertimeWorkBase = work;
			}
			TotalNonBillableOvertimeWorkBase = totalNonBillableOvertimeWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int TotalNonBillableOvertimeWorkMilliseconds
	{
		get
		{
			TimeSpan totalNonBillableOvertimeWorkTimeSpan = TotalNonBillableOvertimeWorkTimeSpan;
			if (totalNonBillableOvertimeWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)totalNonBillableOvertimeWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan totalNonBillableOvertimeWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				totalNonBillableOvertimeWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			TotalNonBillableOvertimeWorkTimeSpan = totalNonBillableOvertimeWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string TotalNonBillableOvertimeWork
	{
		get
		{
			return FormatWork(TotalNonBillableOvertimeWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			TotalNonBillableOvertimeWorkBase = work;
		}
	}

	protected IWork TotalOvertimeWorkBase
	{
		get
		{
			if (TimeSheetRow.IsTS_TOTAL_ACT_OVT_VALUENull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)TimeSheetRow.TS_TOTAL_ACT_OVT_VALUE;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				TimeSheetRow.SetTS_TOTAL_ACT_OVT_VALUENull();
			}
			else
			{
				TimeSheetRow.TS_TOTAL_ACT_OVT_VALUE = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan TotalOvertimeWorkTimeSpan
	{
		get
		{
			IWork totalOvertimeWorkBase = TotalOvertimeWorkBase;
			if (totalOvertimeWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * totalOvertimeWorkBase.Value);
		}
		set
		{
			IWork totalOvertimeWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				totalOvertimeWorkBase = work;
			}
			TotalOvertimeWorkBase = totalOvertimeWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int TotalOvertimeWorkMilliseconds
	{
		get
		{
			TimeSpan totalOvertimeWorkTimeSpan = TotalOvertimeWorkTimeSpan;
			if (totalOvertimeWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)totalOvertimeWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan totalOvertimeWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				totalOvertimeWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			TotalOvertimeWorkTimeSpan = totalOvertimeWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string TotalOvertimeWork
	{
		get
		{
			return FormatWork(TotalOvertimeWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			TotalOvertimeWorkBase = work;
		}
	}

	[ClientCallableProperty]
	public byte WeekStartsOn
	{
		get
		{
			if (!TimeSheetRow.IsTS_WEEK_STARTS_ONNull())
			{
				return TimeSheetRow.TS_WEEK_STARTS_ON;
			}
			return 0;
		}
		set
		{
			TimeSheetRow.TS_WEEK_STARTS_ON = value;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal TimeSheet()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { Period.UrlPath, "TimeSheet" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_lines = new Lazy<TimeSheetLineCollection>(() => new TimeSheetLineCollection
		{
			ClientId = base.ClientId,
			TimeSheet = this
		});
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_timeSheetData = new Lazy<TimesheetDataSet>(() => CallPSITag(1667290u, caller, delegate(PSI psi)
		{
			if (ListRow.IsTS_UIDNull())
			{
				Guid tS_UID = PSUtility.NewSequentialUid();
				Guid id = EnterpriseResource.Self.Id;
				TimeSheetSettingsDataSet.TimeSheetSettingsRow settingsRow = TimeSheetPeriodCollection.Instance.SettingsRow;
				TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
				TimesheetDataSet.HeadersRow headersRow = timesheetDataSet.Headers.NewHeadersRow();
				headersRow.TS_UID = tS_UID;
				headersRow.WPRD_UID = base.ClientId;
				headersRow.RES_UID = id;
				headersRow.TS_CREATOR_RES_UID = id;
				headersRow.TS_NAME = ListRow.WPRD_NAME;
				headersRow.TS_ENTRY_MODE_ENUM = settingsRow?.WADMIN_TS_DEF_ENTRY_MODE_ENUM ?? 0;
				timesheetDataSet.Headers.AddHeadersRow(headersRow);
				psi.CSOMWebService.CreateTimesheet(timesheetDataSet, TimesheetEnum.PreloadType.All);
				ListRow.TS_UID = tS_UID;
			}
			return psi.CSOMWebService.ReadTimesheet(ListRow.TS_UID);
		}));
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ReturnThisObjectState = true)]
	public void Update()
	{
		TimeSheetPeriodCollection.CheckTimeSheetAppPermission(submit: true);
		if ((_timeSheetData.IsValueCreated || ListRow.IsTS_UIDNull()) && _timeSheetData.Value.HasChanges())
		{
			CallPSITag(1667291u, delegate(PSI psi)
			{
				psi.CSOMWebService.QueueUpdateTimesheet(PSUtility.NewSequentialUid(), TimeSheetRow.TS_UID, TimeSheetData);
			});
			TimeSheetData.AcceptChanges();
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void DeleteObject()
	{
		TimeSheetPeriodCollection.CheckTimeSheetAppPermission(submit: true);
		CallPSITag(1667292u, delegate(PSI psi)
		{
			psi.CSOMWebService.QueueDeleteTimesheet(PSUtility.NewSequentialUid(), TimeSheetRow.TS_UID);
		});
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Submit(string comment)
	{
		TimeSheetPeriodCollection.CheckTimeSheetAppPermission(submit: true);
		Update();
		CallPSITag(1667293u, delegate(PSI psi)
		{
			psi.CSOMWebService.QueueSubmitTimesheet(PSUtility.NewSequentialUid(), TimeSheetRow.TS_UID, TimeSheetRow.IsRES_TIMESHEET_MGR_UIDNull() ? EnterpriseResource.Self.Id : TimeSheetRow.RES_TIMESHEET_MGR_UID, comment ?? string.Empty);
		});
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Recall()
	{
		TimeSheetPeriodCollection.CheckTimeSheetAppPermission(submit: true);
		CallPSITag(1667294u, delegate(PSI psi)
		{
			psi.CSOMWebService.QueueRecallTimesheet(PSUtility.NewSequentialUid(), TimeSheetRow.TS_UID);
		});
	}
}
