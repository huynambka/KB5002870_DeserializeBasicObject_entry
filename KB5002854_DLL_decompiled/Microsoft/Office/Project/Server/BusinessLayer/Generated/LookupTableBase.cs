using System;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Generated;

internal abstract class LookupTableBase : BusinessObject
{
	private Security _securityWorkerObject;

	public LookupTableBase(IPlatformContext context)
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

	protected void VerifyCheckedOutLookupTables(Guid[] array)
	{
		if (array != null && array.Length != 0)
		{
			DataSet ds = _context.Dal.LookupTable.VerifyCheckedOutLookupTables(array);
			ConvertDataSetToErrors(ds);
		}
	}

	public virtual void CheckOutLookupTables(Guid[] array)
	{
		if (array == null || array.Length == 0)
		{
			return;
		}
		FirePreCheckOutEvent(array);
		if (!_context.Error.HasErrors)
		{
			DataSet ds = _context.Dal.LookupTable.CheckOutLookupTables(array, checkOnly: false);
			ConvertDataSetToErrors(ds);
			if (!_context.Error.HasErrors)
			{
				FirePostCheckOutEvent(array);
			}
		}
	}

	protected bool CanCheckinLookupTables(Guid[] array, bool force)
	{
		if (force)
		{
			if (GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageCheckIns))
			{
				return true;
			}
			int count = _context.Error.Count;
			VerifyCheckedOutLookupTables(array);
			if (count == _context.Error.Count)
			{
				return true;
			}
			_context.Error.ClearAllGeneralErrors();
			_context.Error.AddGeneralErrorTag(1768323181u, ULSCat.msoulscat_Unknown, "User does not have permission to force checkin LookupTables", PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		VerifyCheckedOutLookupTables(array);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		return true;
	}

	public virtual void CheckInLookupTables(Guid[] array, Guid userGuid, bool force)
	{
		if (array == null || array.Length == 0 || !CanCheckinLookupTables(array, force))
		{
			return;
		}
		FirePreCheckInEvent(array, force);
		if (!_context.Error.HasErrors)
		{
			DataSet ds = _context.Dal.LookupTable.CheckInLookupTables(array, userGuid, force);
			DoPostCheckinActions(array, userGuid, force);
			ConvertDataSetToErrors(ds);
			if (!_context.Error.HasErrors)
			{
				FirePostCheckInEvent(array, force);
			}
		}
	}

	public virtual void CheckInLookupTables(Guid[] array, bool force)
	{
		if (array == null || array.Length == 0 || !CanCheckinLookupTables(array, force))
		{
			return;
		}
		FirePreCheckInEvent(array, force);
		if (!_context.Error.HasErrors)
		{
			DataSet ds = _context.Dal.LookupTable.CheckInLookupTables(array, force);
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
			if (row.IsNull("LT_UID"))
			{
				_context.Error.AddArrayItemErrorTag(1768323182u, ULSCat.msoulscat_Unknown, (Guid)row["TokenVal"], "Array", PSErrorID.GeneralItemDoesNotExist);
				flag = false;
			}
			else if (row.IsNull("LT_CHECKOUTBY"))
			{
				_context.Error.AddArrayItemErrorTag(1768323183u, ULSCat.msoulscat_Unknown, (Guid)row["TokenVal"], "Array", PSErrorID.CICONotCheckedOut);
			}
			else if (row["LT_CHECKOUTBY"].Equals(_context.ResId))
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
			ds.Tables[0].PrimaryKey = new DataColumn[1] { ds.Tables[0].Columns["LT_UID"] };
		}
	}

	protected bool FirePreCheckOutEvent(Guid[] uids)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		LookupTableCheckOutPreEventArgs e = new LookupTableCheckOutPreEventArgs(uids);
		serverEventManager.LookupTable.FireCheckingOut(_context, e);
		return !_context.Error.HasErrors;
	}

	protected bool FirePostCheckOutEvent(Guid[] uids)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		LookupTableCheckOutPostEventArgs e = new LookupTableCheckOutPostEventArgs(uids);
		serverEventManager.LookupTable.FireCheckedOut(_context, e);
		return !_context.Error.HasErrors;
	}

	protected bool FirePreCheckInEvent(Guid[] uids, bool force)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		LookupTableCheckInPreEventArgs e = new LookupTableCheckInPreEventArgs(uids, force);
		serverEventManager.LookupTable.FireCheckingIn(_context, e);
		return !_context.Error.HasErrors;
	}

	protected bool FirePostCheckInEvent(Guid[] uids, bool force)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		LookupTableCheckInPostEventArgs e = new LookupTableCheckInPostEventArgs(uids, force);
		serverEventManager.LookupTable.FireCheckedIn(_context, e);
		return !_context.Error.HasErrors;
	}
}
