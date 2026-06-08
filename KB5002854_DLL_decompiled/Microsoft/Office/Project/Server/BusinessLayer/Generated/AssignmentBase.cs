using System;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Generated;

internal abstract class AssignmentBase : BusinessObject
{
	private Security _securityWorkerObject;

	public AssignmentBase(IPlatformContext context)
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

	protected void VerifyCheckedOutSummaryResourceAssignments(Guid[] array)
	{
		if (array != null && array.Length != 0)
		{
			DataSet ds = _context.Dal.Assignment.VerifyCheckedOutSummaryResourceAssignments(array);
			ConvertDataSetToErrors(ds);
		}
	}

	public virtual void CheckOutSummaryResourceAssignments(Guid[] array)
	{
		if (array != null && array.Length != 0)
		{
			DataSet ds = _context.Dal.Assignment.CheckOutSummaryResourceAssignments(array, checkOnly: false);
			ConvertDataSetToErrors(ds);
		}
	}

	protected bool CanCheckinSummaryResourceAssignments(Guid[] array, bool force)
	{
		if (force)
		{
			if (GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageCheckIns))
			{
				return true;
			}
			int count = _context.Error.Count;
			VerifyCheckedOutSummaryResourceAssignments(array);
			if (count == _context.Error.Count)
			{
				return true;
			}
			_context.Error.ClearAllGeneralErrors();
			_context.Error.AddGeneralErrorTag(1768323181u, ULSCat.msoulscat_Unknown, "User does not have permission to force checkin SummaryResourceAssignments", PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		VerifyCheckedOutSummaryResourceAssignments(array);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		return true;
	}

	public virtual void CheckInSummaryResourceAssignments(Guid[] array, Guid userGuid, bool force)
	{
		if (array != null && array.Length != 0 && CanCheckinSummaryResourceAssignments(array, force))
		{
			DataSet ds = _context.Dal.Assignment.CheckInSummaryResourceAssignments(array, userGuid, force);
			DoPostCheckinActions(array, userGuid, force);
			ConvertDataSetToErrors(ds);
		}
	}

	public virtual void CheckInSummaryResourceAssignments(Guid[] array, bool force)
	{
		if (array != null && array.Length != 0 && CanCheckinSummaryResourceAssignments(array, force))
		{
			DataSet ds = _context.Dal.Assignment.CheckInSummaryResourceAssignments(array, force);
			DoPostCheckinActions(array, force);
			ConvertDataSetToErrors(ds);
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
			if (row.IsNull("ASSN_UID"))
			{
				_context.Error.AddArrayItemErrorTag(1768323182u, ULSCat.msoulscat_Unknown, (Guid)row["TokenVal"], "Array", PSErrorID.GeneralItemDoesNotExist);
				flag = false;
			}
			else if (row.IsNull("ASSN_CHECKOUTBY"))
			{
				_context.Error.AddArrayItemErrorTag(1768323183u, ULSCat.msoulscat_Unknown, (Guid)row["TokenVal"], "Array", PSErrorID.CICONotCheckedOut);
			}
			else if (row["ASSN_CHECKOUTBY"].Equals(_context.ResId))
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
			ds.Tables[0].PrimaryKey = new DataColumn[1] { ds.Tables[0].Columns["ASSN_UID"] };
		}
	}
}
