using System;
using System.Data;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Actuals : ActualsData, IBatchableEdit
{
	public ActualsData OriginalValues { get; private set; }

	public override DateTime StartDate
	{
		get
		{
			return base.StartDate;
		}
		set
		{
			if (value < WinConst.s_min_availibility_date || value > WinConst.s_max_availibility_date)
			{
				base.ParentLine.ParentTimesheet.Context.Error.AddRowErrorTag(653512u, ULSCat.msoulscat_PS_ProjectTimesheet, base.ActualsRow, PSErrorID.GeneralInvalidColumnValue, value);
				throw new ArgumentOutOfRangeException("value");
			}
			base.ActualsRow.TS_ACT_START_DATE = value.Date;
		}
	}

	public override DateTime FinishDate
	{
		get
		{
			return base.FinishDate;
		}
		set
		{
			if (value < WinConst.s_min_availibility_date || value > WinConst.s_max_availibility_date)
			{
				base.ParentLine.ParentTimesheet.Context.Error.AddRowErrorTag(653513u, ULSCat.msoulscat_PS_ProjectTimesheet, base.ActualsRow, PSErrorID.GeneralInvalidColumnValue, value);
				throw new ArgumentOutOfRangeException("value");
			}
			base.ActualsRow.TS_ACT_FINISH_DATE = value.Date.AddDays(1.0).AddSeconds(-1.0);
		}
	}

	public override decimal ActualWork
	{
		get
		{
			return base.ActualWork;
		}
		set
		{
			base.ActualsRow.TS_ACT_VALUE = value;
		}
	}

	public override decimal OvertimeWork
	{
		get
		{
			return base.OvertimeWork;
		}
		set
		{
			base.ActualsRow.TS_ACT_OVT_VALUE = value;
		}
	}

	public override decimal NonbillableWork
	{
		get
		{
			return base.NonbillableWork;
		}
		set
		{
			base.ActualsRow.TS_ACT_NON_BILLABLE_VALUE = value;
		}
	}

	public override decimal NonbillableOvertimeWork
	{
		get
		{
			return base.NonbillableOvertimeWork;
		}
		set
		{
			base.ActualsRow.TS_ACT_NON_BILLABLE_OVT_VALUE = value;
		}
	}

	public override decimal Planned
	{
		get
		{
			return base.Planned;
		}
		set
		{
			base.ActualsRow.TS_ACT_PLAN_VALUE = value;
		}
	}

	public override string Comment
	{
		get
		{
			return base.Comment;
		}
		set
		{
			base.ActualsRow.TS_ACT_COMMENT = value;
		}
	}

	internal Actuals(TimesheetDataSet.ActualsRow actualsRow, TimesheetLine parentLine)
		: base(actualsRow, DataRowVersion.Current, parentLine)
	{
		OriginalValues = new ActualsData(actualsRow, DataRowVersion.Original, parentLine);
	}

	void IBatchableEdit.BeginEdit()
	{
		base.ActualsRow.BeginEdit();
	}

	void IBatchableEdit.EndEdit()
	{
		base.ActualsRow.EndEdit();
	}

	internal void AcceptChanges()
	{
		base.ActualsRow.AcceptChanges();
	}

	internal void RevertUnchangedData()
	{
		if (base.State == DataRowState.Modified && ActualWork == OriginalValues.ActualWork && OvertimeWork == OriginalValues.OvertimeWork && NonbillableWork == OriginalValues.NonbillableWork && NonbillableOvertimeWork == OriginalValues.NonbillableOvertimeWork && Planned == OriginalValues.Planned)
		{
			base.ActualsRow.AcceptChanges();
		}
	}
}
