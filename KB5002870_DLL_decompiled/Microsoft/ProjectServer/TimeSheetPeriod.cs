using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "A16076F0-F988-42C9-A1BD-681B06462611", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(TimeSheetPeriodObjectFactory), SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')")]
public class TimeSheetPeriod : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')";

	private Lazy<Uri> _urlPath;

	private Lazy<TimeSheet> _timeSheet;

	internal TimesheetListDataSet.TimesheetsRow ListRow { get; set; }

	internal TimesheetListDataSet ListData { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => base.ClientId.ToString(null, CultureInfo.InvariantCulture);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty(Name = "TimeSheet")]
	public TimeSheet TimeSheet => _timeSheet.Value;

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			if (!ListRow.IsWPRD_NAMENull())
			{
				return ListRow.WPRD_NAME;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public DateTime Start
	{
		get
		{
			if (!ListRow.IsWPRD_START_DATENull())
			{
				return ListRow.WPRD_START_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime End
	{
		get
		{
			if (!ListRow.IsWPRD_FINISH_DATENull())
			{
				return ListRow.WPRD_FINISH_DATE;
			}
			return default(DateTime);
		}
	}

	internal TimeSheetPeriod()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/TimeSheetPeriods", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_timeSheet = new Lazy<TimeSheet>(() => (!ListRow.IsTS_UIDNull()) ? CreateTimeSheetInternal() : null);
	}

	private TimeSheet CreateTimeSheetInternal()
	{
		TimeSheet timeSheet = new TimeSheet();
		timeSheet.ClientId = base.ClientId;
		timeSheet.Period = this;
		return timeSheet;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public TimeSheet CreateTimeSheet()
	{
		TimeSheetPeriodCollection.CheckTimeSheetAppPermission(submit: true);
		if (!_timeSheet.IsValueCreated || _timeSheet.Value == null)
		{
			_timeSheet = new Lazy<TimeSheet>(() => CreateTimeSheetInternal());
		}
		return _timeSheet.Value;
	}
}
