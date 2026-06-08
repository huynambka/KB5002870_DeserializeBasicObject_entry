using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "6F9FEE8D-874F-4440-9151-B84B537CAB52", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(CalendarObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/Calendars('{calendarid}')")]
public class Calendar : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Calendars('{calendarid}')";

	private Lazy<Uri> _urlPath;

	private Lazy<CalendarExceptionCollection> _exceptions;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(4)
	{
		{ "CAL_NAME", "Name" },
		{ "CAL_IS_STANDARD_CAL", "IsStandardCalendar" },
		{ "CREATED_DATE", "Created" },
		{ "MOD_DATE", "Modified" }
	});

	internal CalendarDataSet CalendarData { get; set; }

	internal CalendarDataSet.CalendarsRow CalendarRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid OriginalId => default(Guid);

	[ClientCallableProperty(Name = "BaseCalendarExceptions")]
	public CalendarExceptionCollection BaseCalendarExceptions => _exceptions.Value;

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			if (!CalendarRow.IsCAL_NAMENull())
			{
				return CalendarRow.CAL_NAME;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public bool IsStandardCalendar
	{
		get
		{
			if (!CalendarRow.IsCAL_IS_STANDARD_CALNull())
			{
				return CalendarRow.CAL_IS_STANDARD_CAL;
			}
			return true;
		}
	}

	[ClientCallableProperty]
	public DateTime Created
	{
		get
		{
			if (!CalendarRow.IsCREATED_DATENull())
			{
				return CalendarRow.CREATED_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime Modified
	{
		get
		{
			if (!CalendarRow.IsMOD_DATENull())
			{
				return CalendarRow.MOD_DATE;
			}
			return default(DateTime);
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal Calendar()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/Calendars", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_exceptions = new Lazy<CalendarExceptionCollection>(() => CalendarExceptionCollection.CreateBaseCalendarExceptionCollection(this));
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify calendars.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Update()
	{
		CalendarCollection.Instance.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify calendars.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ReturnObjectIdentity = true)]
	public Calendar CopyTo(string name)
	{
		Calendar calendar = CalendarCollection.Instance.Add(new CalendarCreationInformation
		{
			Name = name,
			OriginalId = base.ClientId
		});
		if (calendar != null)
		{
			Update();
		}
		return calendar;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify calendars.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (CalendarCollection.Instance.Remove(this))
		{
			Update();
		}
	}
}
