using System;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Generated;

internal abstract class CalendarBase : BusinessObject
{
	private Security _securityWorkerObject;

	public CalendarBase(IPlatformContext context)
		: base(context)
	{
	}

	protected Security GetSecurityWorkerObject()
	{
		if (_securityWorkerObject == null)
		{
			_securityWorkerObject = new Security(_context);
		}
		return _securityWorkerObject;
	}

	protected void VerifyCheckedOutCalendars(Guid[] array)
	{
		if (array != null && array.Length != 0)
		{
			DataSet ds = _context.Dal.Operational.Calendar.VerifyCheckedOutCalendars(array);
			ConvertDataSetToErrors(ds);
		}
	}

	public virtual void CheckOutCalendars(Guid[] array)
	{
		if (array == null || array.Length == 0)
		{
			return;
		}
		FirePreCheckOutEvent(array);
		if (!_context.Error.HasErrors)
		{
			DataSet ds = _context.Dal.Operational.Calendar.CheckOutCalendars(array, checkOnly: false);
			ConvertDataSetToErrors(ds);
			if (!_context.Error.HasErrors)
			{
				FirePostCheckOutEvent(array);
			}
		}
	}

	protected bool CanCheckinCalendars(Guid[] array, bool force)
	{
		if (force)
		{
			if (GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageCheckIns))
			{
				return true;
			}
			int count = _context.Error.Count;
			VerifyCheckedOutCalendars(array);
			if (count == _context.Error.Count)
			{
				return true;
			}
			_context.Error.ClearAllGeneralErrors();
			_context.Error.AddGeneralErrorTag(1768323181u, ULSCat.msoulscat_Unknown, "User does not have permission to force checkin Calendars", PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		VerifyCheckedOutCalendars(array);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		return true;
	}

	public virtual void CheckInCalendars(Guid[] array, Guid userGuid, bool force)
	{
		if (array == null || array.Length == 0 || !CanCheckinCalendars(array, force))
		{
			return;
		}
		FirePreCheckInEvent(array, force);
		if (!_context.Error.HasErrors)
		{
			DataSet ds = _context.Dal.Operational.Calendar.CheckInCalendars(array, userGuid, force);
			DoPostCheckinActions(array, userGuid, force);
			ConvertDataSetToErrors(ds);
			if (!_context.Error.HasErrors)
			{
				FirePostCheckInEvent(array, force);
			}
		}
	}

	public virtual void CheckInCalendars(Guid[] array, bool force)
	{
		if (array == null || array.Length == 0 || !CanCheckinCalendars(array, force))
		{
			return;
		}
		FirePreCheckInEvent(array, force);
		if (!_context.Error.HasErrors)
		{
			DataSet ds = _context.Dal.Operational.Calendar.CheckInCalendars(array, force);
			DoPostCheckinActions(array, force);
			ConvertDataSetToErrors(ds);
			if (!_context.Error.HasErrors)
			{
				FirePostCheckInEvent(array, force);
			}
		}
	}

	public virtual void DoPostCheckinActions(Guid[] array, bool force)
	{
	}

	public virtual void DoPostCheckinActions(Guid[] array, Guid userGuid, bool force)
	{
	}

	public void ConvertDataSetToErrors(DataSet ds)
	{
		if (ds == null || ds.Tables == null || ds.Tables.Count == 0 || ds.Tables[0] == null || ds.Tables[0].Rows == null || ds.Tables[0].Rows.Count == 0)
		{
			return;
		}
		bool flag = true;
		foreach (DataRow row in ds.Tables[0].Rows)
		{
			if (row.IsNull("CAL_UID"))
			{
				_context.Error.AddArrayItemErrorTag(1768323182u, ULSCat.msoulscat_Unknown, (Guid)row["TokenVal"], "Array", PSErrorID.GeneralItemDoesNotExist);
				flag = false;
			}
			else if (row.IsNull("CAL_CHECKOUTBY"))
			{
				_context.Error.AddArrayItemErrorTag(1768323183u, ULSCat.msoulscat_Unknown, (Guid)row["TokenVal"], "Array", PSErrorID.CICONotCheckedOut);
			}
			else if (row["CAL_CHECKOUTBY"].Equals(_context.ResId))
			{
				_context.Error.AddArrayItemErrorTag(1768323184u, ULSCat.msoulscat_Unknown, (Guid)row["TokenVal"], "Array", PSErrorID.CICOAlreadyCheckedOutToYou);
			}
			else
			{
				_context.Error.AddArrayItemErrorTag(1768323186u, ULSCat.msoulscat_Unknown, (Guid)row["TokenVal"], "Array", PSErrorID.CICOCheckedOutToOtherUser);
			}
		}
		if (flag)
		{
			ds.Tables[0].PrimaryKey = new DataColumn[1] { ds.Tables[0].Columns["CAL_UID"] };
		}
	}

	protected bool FirePreCheckOutEvent(Guid[] uids)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		CalendarCheckOutPreEventArgs e = new CalendarCheckOutPreEventArgs(uids);
		serverEventManager.Calendar.FireCheckingOut(_context, e);
		return !_context.Error.HasErrors;
	}

	protected bool FirePostCheckOutEvent(Guid[] uids)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		CalendarCheckOutPostEventArgs e = new CalendarCheckOutPostEventArgs(uids);
		serverEventManager.Calendar.FireCheckedOut(_context, e);
		return !_context.Error.HasErrors;
	}

	protected bool FirePreCheckInEvent(Guid[] uids, bool force)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		CalendarCheckInPreEventArgs e = new CalendarCheckInPreEventArgs(uids, force);
		serverEventManager.Calendar.FireCheckingIn(_context, e);
		return !_context.Error.HasErrors;
	}

	protected bool FirePostCheckInEvent(Guid[] uids, bool force)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		CalendarCheckInPostEventArgs e = new CalendarCheckInPostEventArgs(uids, force);
		serverEventManager.Calendar.FireCheckedIn(_context, e);
		return !_context.Error.HasErrors;
	}
}
