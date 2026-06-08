using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "826C23F5-FD62-4FFA-9236-8C3916AD1A62", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(TimeSheetLineObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')/TimeSheet/Lines('{lineid}')")]
public class TimeSheetLine : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')/TimeSheet/Lines('{lineid}')";

	private Lazy<Uri> _urlPath;

	private Lazy<TimeSheetWorkCollection> _work;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(7)
	{
		{ "TS_LINE_CLASS_UID", "LineClass" },
		{ "TS_LINE_CACHED_PROJ_NAME", "ProjectName" },
		{ "TS_LINE_CACHED_ASSIGN_NAME", "TaskName" },
		{ "TS_LINE_COMMENT", "Comment" },
		{ "TS_LINE_STATUS", "Status" },
		{ "TS_LINE_ACT_SUM_VALUE", "TotalWork" },
		{ "TS_LINE_VALIDATION_TYPE", "ValidationType" }
	});

	internal TimeSheetLineCollection LineCollection { get; set; }

	internal TimesheetDataSet.LinesRow LineRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(LineCollection.ClientId, base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public PublishedAssignment Assignment
	{
		get
		{
			if (!LineRow.IsPROJ_UIDNull() && !LineRow.IsASSN_UIDNull())
			{
				PublishedProject byGuid = ProjectCollection.Instance.GetByGuid(LineRow.PROJ_UID);
				if (byGuid != null)
				{
					return byGuid.Assignments.GetByGuid(LineRow.ASSN_UID);
				}
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public TimeSheet TimeSheet => LineCollection.TimeSheet;

	[ClientCallableProperty]
	public TimeSheetWorkCollection Work => _work.Value;

	[ClientCallableProperty]
	public TimeSheetLineClass LineClass
	{
		get
		{
			return ConvertClassIdToEnum(LineRow.TS_LINE_CLASS_UID);
		}
		set
		{
			LineRow.TS_LINE_CLASS_UID = ConvertClassEnumToId(value);
		}
	}

	[ClientCallableProperty]
	public string ProjectName => LineRow.TS_LINE_CACHED_PROJ_NAME;

	[ClientCallableProperty]
	public string TaskName => LineRow.TS_LINE_CACHED_ASSIGN_NAME;

	[ClientCallableProperty]
	public string Comment
	{
		get
		{
			if (!LineRow.IsTS_LINE_COMMENTNull())
			{
				return LineRow.TS_LINE_COMMENT;
			}
			return null;
		}
		set
		{
			LineRow.TS_LINE_COMMENT = value;
		}
	}

	[ClientCallableProperty]
	public TimeSheetLineStatus Status
	{
		get
		{
			if (!LineRow.IsTS_LINE_STATUSNull())
			{
				return EnumConverter.ToEnumValue<TimeSheetLineStatus>(LineRow.TS_LINE_STATUS);
			}
			return TimeSheetLineStatus.NotSpecified;
		}
		set
		{
			if (value == TimeSheetLineStatus.NotSpecified)
			{
				LineRow.SetTS_LINE_STATUSNull();
			}
			else
			{
				LineRow.TS_LINE_STATUS = (byte)EnumConverter.ToInt(value);
			}
		}
	}

	protected IWork TotalWorkBase
	{
		get
		{
			if (LineRow.IsTS_LINE_ACT_SUM_VALUENull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)LineRow.TS_LINE_ACT_SUM_VALUE;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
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
	}

	[ClientCallableProperty]
	public string TotalWork => FormatWork(TotalWorkBase);

	[ClientCallableProperty]
	public TimesheetEnum.ValidationType ValidationType => (TimesheetEnum.ValidationType)LineRow.TS_LINE_VALIDATION_TYPE;

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal TimeSheetLine()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { LineCollection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_work = new Lazy<TimeSheetWorkCollection>(() => new TimeSheetWorkCollection
		{
			ClientId = base.ClientId,
			Line = this
		});
	}

	internal static TimeSheetLineClass ConvertClassIdToEnum(Guid id)
	{
		if (id == TimesheetConst.const_SickTimeLineClassGuid)
		{
			return TimeSheetLineClass.SickTimeLine;
		}
		if (id == TimesheetConst.const_VacationLineClassGuid)
		{
			return TimeSheetLineClass.VacationLine;
		}
		if (id == TimesheetConst.const_AdministrativeLineClassGuid)
		{
			return TimeSheetLineClass.AdministrativeLine;
		}
		return TimeSheetLineClass.StandardLine;
	}

	internal static Guid ConvertClassEnumToId(TimeSheetLineClass value)
	{
		return value switch
		{
			TimeSheetLineClass.SickTimeLine => TimesheetConst.const_SickTimeLineClassGuid, 
			TimeSheetLineClass.VacationLine => TimesheetConst.const_VacationLineClassGuid, 
			TimeSheetLineClass.AdministrativeLine => TimesheetConst.const_AdministrativeLineClassGuid, 
			_ => TimesheetConst.const_StandardLineClassGuid, 
		};
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Update()
	{
		LineCollection.TimeSheet.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (LineCollection.Remove(this))
		{
			Update();
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Submit(string comment)
	{
		TimeSheetPeriodCollection.CheckTimeSheetAppPermission(submit: true);
		Update();
		CallPSITag(1667296u, delegate(PSI psi)
		{
			psi.CSOMWebService.SubmitTimesheetLines(new Guid[1] { base.ClientId }, comment ?? string.Empty);
		});
	}
}
