using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "A97FC58A-D322-4664-A152-916F64F8BF02", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(ResourceCalendarExceptionObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/ResourceCalendarExceptions({id})")]
public class ResourceCalendarException : CalendarException
{
	internal const string UrlSegment = "ResourceCalendarExceptions";

	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/ResourceCalendarExceptions({id})";

	private Lazy<Uri> _urlPath;

	internal EnterpriseResource Resource { get; set; }

	internal ResourceDataSet.CalendarExceptionsRow ExceptionRow { get; set; }

	internal override Uri UrlPath => _urlPath.Value;

	protected override Guid EntityId => Resource.ClientId;

	public override Calendar Calendar => CalendarCollection.Instance.GetByGuid(Resource.CalendarId);

	public override DateTime Finish => ExceptionRow.Finish;

	public override string Name => ExceptionRow.Name;

	public override CalendarRecurrenceDays RecurrenceDays
	{
		get
		{
			if (!ExceptionRow.IsRecurrenceDaysNull())
			{
				return EnumConverter.ToEnumValue<CalendarRecurrenceDays>(ExceptionRow.RecurrenceDays);
			}
			return CalendarRecurrenceDays.NotSpecified;
		}
	}

	public override int RecurrenceFrequency => ExceptionRow.RecurrenceFrequency;

	public override int RecurrenceMonth
	{
		get
		{
			if (!ExceptionRow.IsRecurrenceMonthNull())
			{
				return ExceptionRow.RecurrenceMonth;
			}
			return 0;
		}
	}

	public override int RecurrenceMonthDay
	{
		get
		{
			if (!ExceptionRow.IsRecurrenceMonthDayNull())
			{
				return ExceptionRow.RecurrenceMonthDay;
			}
			return 0;
		}
	}

	public override CalendarRecurrenceWeek RecurrenceWeek
	{
		get
		{
			if (!ExceptionRow.IsRecurrencePositionNull())
			{
				return EnumConverter.ToEnumValue<CalendarRecurrenceWeek>(ExceptionRow.RecurrencePosition);
			}
			return CalendarRecurrenceWeek.NotSpecified;
		}
	}

	public override CalendarConstants.CalendarRecurrenceType RecurrenceType => (CalendarConstants.CalendarRecurrenceType)ExceptionRow.RecurrenceType;

	public override int Shift1Finish
	{
		get
		{
			if (!ExceptionRow.IsShift1FinishNull())
			{
				return ExceptionRow.Shift1Finish;
			}
			return 0;
		}
	}

	public override int Shift1Start
	{
		get
		{
			if (!ExceptionRow.IsShift1StartNull())
			{
				return ExceptionRow.Shift1Start;
			}
			return 0;
		}
	}

	public override int Shift2Finish
	{
		get
		{
			if (!ExceptionRow.IsShift2FinishNull())
			{
				return ExceptionRow.Shift2Finish;
			}
			return 0;
		}
	}

	public override int Shift2Start
	{
		get
		{
			if (!ExceptionRow.IsShift2StartNull())
			{
				return ExceptionRow.Shift2Start;
			}
			return 0;
		}
	}

	public override int Shift3Finish
	{
		get
		{
			if (!ExceptionRow.IsShift3FinishNull())
			{
				return ExceptionRow.Shift3Finish;
			}
			return 0;
		}
	}

	public override int Shift3Start
	{
		get
		{
			if (!ExceptionRow.IsShift3StartNull())
			{
				return ExceptionRow.Shift3Start;
			}
			return 0;
		}
	}

	public override int Shift4Finish
	{
		get
		{
			if (!ExceptionRow.IsShift4FinishNull())
			{
				return ExceptionRow.Shift4Finish;
			}
			return 0;
		}
	}

	public override int Shift4Start
	{
		get
		{
			if (!ExceptionRow.IsShift4StartNull())
			{
				return ExceptionRow.Shift4Start;
			}
			return 0;
		}
	}

	public override int Shift5Finish
	{
		get
		{
			if (!ExceptionRow.IsShift5FinishNull())
			{
				return ExceptionRow.Shift5Finish;
			}
			return 0;
		}
	}

	public override int Shift5Start
	{
		get
		{
			if (!ExceptionRow.IsShift5StartNull())
			{
				return ExceptionRow.Shift5Start;
			}
			return 0;
		}
	}

	public override DateTime Start => ExceptionRow.Start;

	internal ResourceCalendarException()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}({2})", new object[3] { Resource.UrlPath, "ResourceCalendarExceptions", base.Id }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	internal override void DeleteExceptionRow()
	{
		ExceptionRow.Delete();
	}

	internal static Collection<CalendarException> LoadExceptions(EnterpriseResource resource)
	{
		int count = 0;
		return new Collection<CalendarException>((from r in resource.ResourcesData.CalendarExceptions.OfType<ResourceDataSet.CalendarExceptionsRow>()
			where r.RowState != DataRowState.Deleted && r.RES_UID == resource.ClientId
			select CreateResourceCalendarException(count++, resource, r)).Cast<CalendarException>().ToList());
	}

	private static ResourceCalendarException CreateResourceCalendarException(int index, EnterpriseResource resource, ResourceDataSet.CalendarExceptionsRow row)
	{
		ResourceCalendarException ex = new ResourceCalendarException();
		ex.Id = index;
		ex.Resource = resource;
		ex.ExceptionRow = row;
		return ex;
	}

	internal override void Update()
	{
		Resource.Update();
	}

	public override void DeleteObject()
	{
		if (Resource.ResourceCalendarExceptions.Remove(this))
		{
			Resource.Update();
		}
	}

	public static CalendarException CreateException(EnterpriseResource resource, CalendarExceptionCreationInformation parameters)
	{
		ResourceDataSet.CalendarExceptionsDataTable calendarExceptions = resource.ResourcesData.CalendarExceptions;
		ResourceDataSet.CalendarExceptionsRow calendarExceptionsRow = calendarExceptions.NewCalendarExceptionsRow();
		calendarExceptionsRow.RES_UID = resource.ClientId;
		calendarExceptionsRow.Name = parameters.Name;
		calendarExceptionsRow.Start = parameters.Start;
		calendarExceptionsRow.Finish = parameters.Finish;
		calendarExceptionsRow.RecurrenceType = (int)parameters.RecurrenceType;
		switch (parameters.RecurrenceType)
		{
		case CalendarConstants.CalendarRecurrenceType.Weekly:
			calendarExceptionsRow.RecurrenceDays = (int)parameters.RecurrenceDays;
			break;
		case CalendarConstants.CalendarRecurrenceType.Monthly:
		case CalendarConstants.CalendarRecurrenceType.Yearly:
			if (parameters.RecurrenceDays == CalendarRecurrenceDays.NotSpecified)
			{
				calendarExceptionsRow.RecurrenceMonthDay = parameters.RecurrenceMonthDay;
				break;
			}
			calendarExceptionsRow.RecurrenceDays = EnumConverter.ToInt(parameters.RecurrenceDays);
			calendarExceptionsRow.RecurrencePosition = (int)parameters.RecurrenceWeek;
			break;
		}
		if (parameters.RecurrenceType == CalendarConstants.CalendarRecurrenceType.Yearly)
		{
			calendarExceptionsRow.RecurrenceMonth = parameters.RecurrenceMonth;
		}
		calendarExceptionsRow.RecurrenceFrequency = Math.Max(1, parameters.RecurrenceFrequency);
		if (parameters.Shift1Finish != 0)
		{
			calendarExceptionsRow.Shift1Finish = parameters.Shift1Finish;
		}
		if (parameters.Shift1Start != 0)
		{
			calendarExceptionsRow.Shift1Start = parameters.Shift1Start;
		}
		if (parameters.Shift2Finish != 0)
		{
			calendarExceptionsRow.Shift2Finish = parameters.Shift2Finish;
		}
		if (parameters.Shift2Start != 0)
		{
			calendarExceptionsRow.Shift2Start = parameters.Shift2Start;
		}
		if (parameters.Shift3Finish != 0)
		{
			calendarExceptionsRow.Shift3Finish = parameters.Shift3Finish;
		}
		if (parameters.Shift3Start != 0)
		{
			calendarExceptionsRow.Shift3Start = parameters.Shift3Start;
		}
		if (parameters.Shift4Finish != 0)
		{
			calendarExceptionsRow.Shift4Finish = parameters.Shift4Finish;
		}
		if (parameters.Shift4Start != 0)
		{
			calendarExceptionsRow.Shift4Start = parameters.Shift4Start;
		}
		if (parameters.Shift5Finish != 0)
		{
			calendarExceptionsRow.Shift5Finish = parameters.Shift5Finish;
		}
		if (parameters.Shift5Start != 0)
		{
			calendarExceptionsRow.Shift5Start = parameters.Shift5Start;
		}
		int count = calendarExceptions.Count;
		calendarExceptions.AddCalendarExceptionsRow(calendarExceptionsRow);
		return CreateResourceCalendarException(count, resource, calendarExceptionsRow);
	}
}
