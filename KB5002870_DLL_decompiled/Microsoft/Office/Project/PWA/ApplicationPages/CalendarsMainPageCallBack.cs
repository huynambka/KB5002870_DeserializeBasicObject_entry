using System;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class CalendarsMainPageCallBack : PJServerCallBack
{
	protected override void ProcessRequest()
	{
		if (!base.PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageEnterpriseCalendars))
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		try
		{
			SetData("idOperation", GetInputAsString("idOperation"));
			switch (GetInputAsString("idOperation"))
			{
			case "CopyCalendar":
				CopyCalendar();
				break;
			case "DeleteCalendar":
				DeleteCalendar();
				break;
			default:
				base.Error = 13025;
				break;
			}
		}
		catch (SoapException e)
		{
			HandleSoapException(e);
		}
		catch (Exception e2)
		{
			HandleGeneralException(e2);
		}
	}

	private void CopyCalendar()
	{
		Guid inputAsGuid = GetInputAsGuid("idCalendarUID");
		string inputAsString = GetInputAsString("idNewCalendarName");
		CalendarDataSet calendarDataSet = new CalendarDataSet();
		CalendarDataSet.CalendarsRow calendarsRow = calendarDataSet.Calendars.NewCalendarsRow();
		calendarsRow.CAL_UID = PSUtility.NewSequentialUid();
		calendarsRow.CalendarUniqueIdToDuplicate = inputAsGuid;
		calendarsRow.CAL_NAME = inputAsString;
		calendarDataSet.Calendars.AddCalendarsRow(calendarsRow);
		base.PjContext.PSI.CalendarWebService.CreateCalendars(calendarDataSet, validateOnly: false, autoCheckIn: true);
	}

	private void DeleteCalendar()
	{
		Guid inputAsGuid = GetInputAsGuid("idCalendarUID");
		Guid[] array = new Guid[1] { inputAsGuid };
		base.PjContext.PSI.CalendarWebService.CheckOutCalendars(array);
		try
		{
			base.PjContext.PSI.CalendarWebService.DeleteCalendars(array);
		}
		catch (Exception)
		{
			try
			{
				base.PjContext.PSI.CalendarWebService.CheckInCalendars(array, force: false);
			}
			catch (Exception e)
			{
				HandleGeneralException(e);
			}
			throw;
		}
	}

	private void HandleSoapException(SoapException e)
	{
		string lineBreak = "\r\n";
		PSErrorInfo[] allErrors = new PSClientError(e).GetAllErrors();
		if (allErrors != null && allErrors.Length > 0)
		{
			base.Error = (int)allErrors[0].ErrId;
			if (allErrors[0].ErrId != PSErrorID.CalendarCannotDeleteCalendarUsedByProject)
			{
				return;
			}
			StringBuilder projectList = new StringBuilder();
			GuidListParser guidListParser = new GuidListParser(allErrors[0].ErrorAttributes[0], 4);
			while (guidListParser.MoveNext())
			{
				base.PjContext.TryPSITag(1439815u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI PSI)
				{
					string value = PSI.PWAWebService.ProjectGetProjectNameFromProjectUid(guidListParser.Current, DataStoreEnum.WorkingStore);
					if (projectList.Length > 0)
					{
						projectList.Append(lineBreak);
					}
					projectList.Append(value);
				}, delegate
				{
				}, () => false);
			}
			SetData("MoreListItemsThanReturnedFlag", (guidListParser.MoreGuidsThanExtracted ? 1 : 0).ToString(Thread.CurrentThread.CurrentCulture));
			SetData("list", projectList.ToString());
		}
		else
		{
			HandleGeneralException(e);
		}
	}

	private void HandleGeneralException(Exception e)
	{
		base.Error = 13025;
	}
}
