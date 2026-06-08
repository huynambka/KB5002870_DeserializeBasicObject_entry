using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "1DC8706E-36E9-4812-8740-6D353FCF82B5", CollectionChildItemType = typeof(CalendarException), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add")]
public class CalendarExceptionCollection : PJClientCallable, IEnumerable<CalendarException>, IEnumerable
{
	private Lazy<Collection<CalendarException>> _exceptions;

	private Func<CalendarExceptionCreationInformation, CalendarException> _createFunc;

	private CalendarExceptionCollection()
	{
	}

	internal static CalendarExceptionCollection CreateBaseCalendarExceptionCollection(Calendar calendar)
	{
		CalendarExceptionCollection calendarExceptionCollection = new CalendarExceptionCollection();
		calendarExceptionCollection._exceptions = new Lazy<Collection<CalendarException>>(() => BaseCalendarException.LoadExceptions(calendar));
		calendarExceptionCollection._createFunc = (CalendarExceptionCreationInformation parameters) => BaseCalendarException.CreateException(calendar, parameters);
		return calendarExceptionCollection;
	}

	internal static CalendarExceptionCollection CreateResourceCalendarExceptionCollection(EnterpriseResource resource)
	{
		CalendarExceptionCollection calendarExceptionCollection = new CalendarExceptionCollection();
		calendarExceptionCollection._exceptions = new Lazy<Collection<CalendarException>>(() => ResourceCalendarException.LoadExceptions(resource));
		calendarExceptionCollection._createFunc = (CalendarExceptionCreationInformation parameters) => ResourceCalendarException.CreateException(resource, parameters);
		return calendarExceptionCollection;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public CalendarException GetById(int id)
	{
		return _exceptions.Value.FirstOrDefault((CalendarException e) => e.Id == id);
	}

	public IEnumerator<CalendarException> GetEnumerator()
	{
		return _exceptions.Value.OrderBy((CalendarException e) => e.Finish).ThenBy((CalendarException e) => e.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify calendar exceptions.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true)]
	public CalendarException Add(CalendarExceptionCreationInformation parameters)
	{
		CalendarCollection.CheckCalendarAppPermission();
		CalendarException ex = _createFunc(parameters);
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(ex);
		}
		if (RESTfulOperationContext.Current != null)
		{
			ex.Update();
		}
		_exceptions.Value.Add(ex);
		return ex;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify custom calendar exceptions.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(CalendarException exception)
	{
		CalendarCollection.CheckCalendarAppPermission();
		bool flag = _exceptions.Value.Remove(exception);
		if (flag)
		{
			exception.DeleteExceptionRow();
		}
		return flag;
	}
}
