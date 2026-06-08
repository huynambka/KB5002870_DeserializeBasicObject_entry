using System;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Generated;

internal abstract class CustomFieldsBase : BusinessObject
{
	private Security _securityWorkerObject;

	public CustomFieldsBase(IPlatformContext context)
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

	protected void VerifyCheckedOutCustomFields(Guid[] array)
	{
		if (array != null && array.Length != 0)
		{
			DataSet ds = _context.Dal.Metadata.VerifyCheckedOutCustomFields(array);
			ConvertDataSetToErrors(ds);
		}
	}

	public virtual void CheckOutCustomFields(Guid[] array)
	{
		if (array == null || array.Length == 0)
		{
			return;
		}
		FirePreCheckOutEvent(array);
		if (!_context.Error.HasErrors)
		{
			DataSet ds = _context.Dal.Metadata.CheckOutCustomFields(array, checkOnly: false);
			ConvertDataSetToErrors(ds);
			if (!_context.Error.HasErrors)
			{
				FirePostCheckOutEvent(array);
			}
		}
	}

	protected bool CanCheckinCustomFields(Guid[] array, bool force)
	{
		if (force)
		{
			if (GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageCheckIns))
			{
				return true;
			}
			int count = _context.Error.Count;
			VerifyCheckedOutCustomFields(array);
			if (count == _context.Error.Count)
			{
				return true;
			}
			_context.Error.ClearAllGeneralErrors();
			_context.Error.AddGeneralErrorTag(1768323181u, ULSCat.msoulscat_Unknown, "User does not have permission to force checkin CustomFields", PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		VerifyCheckedOutCustomFields(array);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		return true;
	}

	public virtual void CheckInCustomFields(Guid[] array, Guid userGuid, bool force)
	{
		if (array == null || array.Length == 0 || !CanCheckinCustomFields(array, force))
		{
			return;
		}
		FirePreCheckInEvent(array, force);
		if (!_context.Error.HasErrors)
		{
			DataSet ds = _context.Dal.Metadata.CheckInCustomFields(array, userGuid, force);
			DoPostCheckinActions(array, userGuid, force);
			ConvertDataSetToErrors(ds);
			if (!_context.Error.HasErrors)
			{
				FirePostCheckInEvent(array, force);
			}
		}
	}

	public virtual void CheckInCustomFields(Guid[] array, bool force)
	{
		if (array == null || array.Length == 0 || !CanCheckinCustomFields(array, force))
		{
			return;
		}
		FirePreCheckInEvent(array, force);
		if (!_context.Error.HasErrors)
		{
			DataSet ds = _context.Dal.Metadata.CheckInCustomFields(array, force);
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
			if (row.IsNull("MD_PROP_UID"))
			{
				_context.Error.AddArrayItemErrorTag(1768323182u, ULSCat.msoulscat_Unknown, (Guid)row["TokenVal"], "Array", PSErrorID.GeneralItemDoesNotExist);
				flag = false;
			}
			else if (row.IsNull("MD_PROP_CHECKOUTBY"))
			{
				_context.Error.AddArrayItemErrorTag(1768323183u, ULSCat.msoulscat_Unknown, (Guid)row["TokenVal"], "Array", PSErrorID.CICONotCheckedOut);
			}
			else if (row["MD_PROP_CHECKOUTBY"].Equals(_context.ResId))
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
			ds.Tables[0].PrimaryKey = new DataColumn[1] { ds.Tables[0].Columns["MD_PROP_UID"] };
		}
	}

	protected bool FirePreCheckOutEvent(Guid[] uids)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		CustomFieldsCheckOutPreEventArgs e = new CustomFieldsCheckOutPreEventArgs(uids);
		serverEventManager.CustomFields.FireCheckingOut(_context, e);
		return !_context.Error.HasErrors;
	}

	protected bool FirePostCheckOutEvent(Guid[] uids)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		CustomFieldsCheckOutPostEventArgs e = new CustomFieldsCheckOutPostEventArgs(uids);
		serverEventManager.CustomFields.FireCheckedOut(_context, e);
		return !_context.Error.HasErrors;
	}

	protected bool FirePreCheckInEvent(Guid[] uids, bool force)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		CustomFieldsCheckInPreEventArgs e = new CustomFieldsCheckInPreEventArgs(uids, force);
		serverEventManager.CustomFields.FireCheckingIn(_context, e);
		return !_context.Error.HasErrors;
	}

	protected bool FirePostCheckInEvent(Guid[] uids, bool force)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		CustomFieldsCheckInPostEventArgs e = new CustomFieldsCheckInPostEventArgs(uids, force);
		serverEventManager.CustomFields.FireCheckedIn(_context, e);
		return !_context.Error.HasErrors;
	}
}
