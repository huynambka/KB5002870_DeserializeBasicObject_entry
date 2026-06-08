using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "Calendar")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/", Name = "Calendar", Description = "Contains the Calendar web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class CalendarImpl : BusinessObjectWrapperBase, ICalendar
{
	internal CalendarImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "Calendar", errorConversionDelegate)
	{
	}

	internal CalendarImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "Calendar", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutCalendars(Guid[] array)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutCalendars", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars);
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				calendar.CheckOutCalendars(array);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInCalendars(Guid[] array, bool force)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInCalendars", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				calendar.CheckInCalendars(array, force);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateCalendars", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars);
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				calendar.CreateCalendars(calendarDataSet, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteCalendars(Guid[] calendarGuids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteCalendars", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars);
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				calendar.DeleteCalendars(calendarGuids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public CalendarDataSet ListCalendars()
	{
		CalendarDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ListCalendars", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				retval = calendar.ListCalendars();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CalendarDataSet ReadCalendars(string filter, bool autoCheckOut)
	{
		CalendarDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCalendars", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars);
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				retval = calendar.ReadCalendars(filter, autoCheckOut);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateCalendars", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars);
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				calendar.UpdateCalendars(calendarDataSet, validateOnly, autoCheckIn);
			}
		});
	}
}
