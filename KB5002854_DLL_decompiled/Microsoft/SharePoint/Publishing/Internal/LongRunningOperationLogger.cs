using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class LongRunningOperationLogger : LongRunningOperationJob, IVariationsLog
{
	private bool autoCommit = true;

	bool IVariationsLog.AutoCommit
	{
		get
		{
			return autoCommit;
		}
		set
		{
			autoCommit = value;
		}
	}

	private LongRunningOperationLogger()
	{
	}

	internal LongRunningOperationLogger(string title, OperationType operationType, SPWeb currentUserWeb)
	{
		base.Title = title;
		base.TypeOfOperation = operationType;
		Start(currentUserWeb);
	}

	public override void DoWork()
	{
	}

	void IVariationsLog.LogErrors(List<VariationCreateUpdateError> errors)
	{
		foreach (VariationCreateUpdateError error in errors)
		{
			base.StatusDescription = base.StatusDescription + error.ErrorMessage + "<br>";
			SetError(error.ErrorMessage);
		}
		if (errors.Count > 0)
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			if (!guid.Equals(Guid.Empty))
			{
				SetError(Resources.GetFormattedString("VariationCorrelationEntry", guid.ToString()));
			}
		}
		UpdateStatusRunning();
	}

	void IVariationsLog.AddSuccess(string s)
	{
		AddSuccess(s);
		if (autoCommit)
		{
			UpdateStatusRunning();
		}
	}

	void IVariationsLog.AddError(string s)
	{
		SetError(s);
		if (autoCommit)
		{
			UpdateStatusRunning();
		}
	}

	void IVariationsLog.CloseSiteAndWeb()
	{
		CloseSiteAndWeb();
	}

	void IVariationsLog.Update()
	{
		UpdateStatusRunning();
	}
}
