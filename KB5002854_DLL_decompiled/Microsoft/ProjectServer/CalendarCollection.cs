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

[ClientCallableType(ServerTypeId = "6B87F4A3-A6DE-4D12-9DDF-12A93B9677CE", CollectionChildItemType = typeof(Calendar), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Calendars")]
public class CalendarCollection : PJClientCallable, IEnumerable<Calendar>, IEnumerable
{
	internal const string UrlSegment = "Calendars";

	internal const string UrlPath = "ProjectServer/Calendars";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Calendars";

	private Lazy<CalendarDataSet> _calendarsData;

	private Lazy<Dictionary<Guid, Calendar>> _calendars;

	private bool _usingTestDataSet;

	private static Lazy<string> _filterXml = new Lazy<string>(delegate
	{
		Filter filter = new Filter();
		CalendarDataSet template = new CalendarDataSet();
		Calendar.DataSetColumnMap.Select((KeyValuePair<string, string> kvp) => new Filter.Field(template.Calendars.TableName, kvp.Key, Filter.SortOrderTypeEnum.None)).Apply(delegate(Filter.Field f)
		{
			filter.Fields.Add(f);
		});
		CalendarException.DataSetColumnMap.Select((KeyValuePair<string, string> kvp) => new Filter.Field(template.CalendarExceptions.TableName, kvp.Key, Filter.SortOrderTypeEnum.None)).Apply(delegate(Filter.Field f)
		{
			filter.Fields.Add(f);
		});
		return filter.GetXml();
	});

	internal static CalendarCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new CalendarCollection()).Value;

	internal CalendarDataSet TestDataSet
	{
		get
		{
			if (!_usingTestDataSet)
			{
				return null;
			}
			return _calendarsData.Value;
		}
		set
		{
			_usingTestDataSet = true;
			_calendarsData = new Lazy<CalendarDataSet>(() => value);
		}
	}

	private CalendarCollection()
	{
		CheckCalendarAppPermission();
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_calendarsData = new Lazy<CalendarDataSet>(() => CallPSITag(1943696u, caller, (PSI psi) => psi.CSOMWebService.ReadCalendarsForCurrentUser(_filterXml.Value)));
		Func<Dictionary<Guid, Calendar>> valueFactory = () => (from r in _calendarsData.Value.Calendars.OfType<CalendarDataSet.CalendarsRow>()
			where r.RowState != DataRowState.Deleted
			select CreateCalendar(r)).ToDictionary((Calendar c) => c.ClientId);
		_calendars = new Lazy<Dictionary<Guid, Calendar>>(valueFactory);
	}

	private Calendar CreateCalendar(CalendarDataSet.CalendarsRow row)
	{
		Calendar calendar = new Calendar();
		calendar.ClientId = row.CAL_UID;
		calendar.CalendarData = _calendarsData.Value;
		calendar.CalendarRow = row;
		return calendar;
	}

	internal static void CheckCalendarAppPermission()
	{
		if (!AppPermission.Check(AppPermissions.Scope.Administrative, AppPermissions.Right.Manage))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "A custom calendar with the specified Id already exists.", ErrorType = typeof(PJClientCallableException), ErrorCode = 13022)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "A new calendar can only be created by copying an existing calendar.", ErrorType = typeof(PJClientCallableException), ErrorCode = 13035)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The original calendar must already exist and cannot be added in the same update.", ErrorType = typeof(PJClientCallableException), ErrorCode = 13038)]
	[ClientCallableExceptionConstraint(FixedId = "d", Condition = "The user or the App acting on their behalf does not have permission to modify custom calendars.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public Calendar Add(CalendarCreationInformation parameters)
	{
		CheckCalendarAppPermission();
		Calendar calendar = null;
		if (parameters.OriginalId == default(Guid))
		{
			throw new PJClientCallableException(PSErrorID.CalCalendarUniqueIdToDuplicateShouldBeNull);
		}
		CalendarDataSet.CalendarsRow calendarsRow = _calendarsData.Value.Calendars.FindByCAL_UID(parameters.OriginalId);
		if (calendarsRow == null || calendarsRow.RowState != DataRowState.Unchanged)
		{
			throw new PJClientCallableException(PSErrorID.CalendarInvalidUniqueIdToDuplicate);
		}
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		CalendarDataSet.CalendarsRow calendarsRow2 = (flag ? null : _calendarsData.Value.Calendars.FindByCAL_UID(parameters.Id));
		if (calendarsRow2 != null)
		{
			throw new PJClientCallableException(PSErrorID.CalendarAlreadyExists);
		}
		calendarsRow2 = _calendarsData.Value.Calendars.NewCalendarsRow();
		calendarsRow2.CAL_UID = parameters.Id;
		calendarsRow2.CAL_NAME = parameters.Name;
		calendarsRow2.CalendarUniqueIdToDuplicate = parameters.OriginalId;
		calendarsRow2.CAL_IS_STANDARD_CAL = calendarsRow.CAL_IS_STANDARD_CAL;
		_calendarsData.Value.Calendars.AddCalendarsRow(calendarsRow2);
		calendar = CreateCalendar(calendarsRow2);
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(calendar);
		}
		if (RESTfulOperationContext.Current != null)
		{
			Update();
		}
		if (_calendars.IsValueCreated)
		{
			_calendars.Value.Add(parameters.Id, calendar);
		}
		return calendar;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify custom calendars.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(Calendar calendar)
	{
		CheckCalendarAppPermission();
		bool flag = false;
		Guid clientId = calendar.ClientId;
		flag = _calendars.Value.Remove(clientId);
		if (flag)
		{
			calendar.CalendarRow.Delete();
		}
		return flag;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public Calendar GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public Calendar GetByGuid(Guid uid)
	{
		Calendar value = null;
		_calendars.Value.TryGetValue(uid, out value);
		return value;
	}

	public IEnumerator<Calendar> GetEnumerator()
	{
		return _calendars.Value.Values.OrderBy((Calendar c) => c.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify calendars.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Update()
	{
		CheckCalendarAppPermission();
		if (!_calendarsData.IsValueCreated || !_calendarsData.Value.HasChanges())
		{
			return;
		}
		IEnumerable<CalendarDataSet> source = _calendarsData.Value.SplitChanges(_calendarsData.Value.Calendars);
		CalendarDataSet created = null;
		source.Where((CalendarDataSet c) => c.Calendars[0].RowState == DataRowState.Added).Apply(delegate(CalendarDataSet c)
		{
			if (created == null)
			{
				created = c;
			}
			else
			{
				created.Merge(c);
			}
		});
		CalendarDataSet modified = null;
		source.Where((CalendarDataSet c) => c.Calendars[0].RowState == DataRowState.Modified || c.Calendars[0].RowState == DataRowState.Unchanged).Apply(delegate(CalendarDataSet c)
		{
			if (modified == null)
			{
				modified = c;
			}
			else
			{
				modified.Merge(c);
			}
		});
		CalendarDataSet deleted = null;
		source.Where((CalendarDataSet c) => c.Calendars[0].RowState == DataRowState.Deleted).Apply(delegate(CalendarDataSet c)
		{
			if (deleted == null)
			{
				deleted = c;
			}
			else
			{
				deleted.Merge(c);
			}
		});
		if (!_usingTestDataSet)
		{
			bool checkedOut = false;
			Guid[] calendarIds = null;
			CallPSITag(1943697u, delegate(PSI psi)
			{
				if (created != null)
				{
					psi.CSOMWebService.CreateCalendars(created, validateOnly: false, autoCheckIn: true);
				}
				if (modified != null)
				{
					calendarIds = (from r in modified.Calendars.OfType<CalendarDataSet.CalendarsRow>()
						select r.CAL_UID).ToArray();
					psi.CSOMWebService.CheckOutCalendars(calendarIds);
					checkedOut = true;
					psi.CSOMWebService.UpdateCalendars(modified, validateOnly: false, autoCheckIn: true);
					checkedOut = false;
				}
				if (deleted != null)
				{
					calendarIds = (from r in deleted.Calendars.OfType<CalendarDataSet.CalendarsRow>()
						select (Guid)r[deleted.Calendars.CAL_UIDColumn, DataRowVersion.Original]).ToArray();
					psi.CSOMWebService.CheckOutCalendars(calendarIds);
					checkedOut = true;
					psi.CSOMWebService.DeleteCalendars(calendarIds);
					checkedOut = false;
				}
			}, delegate(PSI psi, PSClientError err)
			{
				if (checkedOut)
				{
					psi.CSOMWebService.CheckInCalendars(calendarIds, force: false);
				}
			});
		}
		_calendarsData.Value.AcceptChanges();
	}
}
