using System;
using System.Data;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ActualsData
{
	private DataRowVersion Version { get; set; }

	public TimesheetLine ParentLine { get; internal set; }

	protected TimesheetDataSet.ActualsRow ActualsRow { get; private set; }

	public DataRowState State => ActualsRow.RowState;

	public virtual DateTime StartDate
	{
		get
		{
			return ActualsRow.Field<DateTime>("TS_ACT_START_DATE", Version);
		}
		set
		{
			throw new InvalidOperationException("Start Date cannot be set for the base object");
		}
	}

	public virtual DateTime FinishDate
	{
		get
		{
			return ActualsRow.Field<DateTime>("TS_ACT_FINISH_DATE", Version);
		}
		set
		{
			throw new InvalidOperationException("Finish Date cannot be set for the base object");
		}
	}

	public virtual decimal ActualWork
	{
		get
		{
			return ActualsRow.Field<decimal>("TS_ACT_VALUE", Version);
		}
		set
		{
			throw new InvalidOperationException("Actual work cannot be set for the base object");
		}
	}

	public virtual decimal OvertimeWork
	{
		get
		{
			return ActualsRow.Field<decimal>("TS_ACT_OVT_VALUE", Version);
		}
		set
		{
			throw new InvalidOperationException("Overtime work cannot be set for the base object");
		}
	}

	public virtual decimal NonbillableWork
	{
		get
		{
			return ActualsRow.Field<decimal>("TS_ACT_NON_BILLABLE_VALUE", Version);
		}
		set
		{
			throw new InvalidOperationException("Non-billable work cannot be set for the base object");
		}
	}

	public virtual decimal NonbillableOvertimeWork
	{
		get
		{
			return ActualsRow.Field<decimal>("TS_ACT_NON_BILLABLE_OVT_VALUE", Version);
		}
		set
		{
			throw new InvalidOperationException("Non-billable overtime work cannot be set for the base object");
		}
	}

	public virtual decimal Planned
	{
		get
		{
			return ActualsRow.Field<decimal>("TS_ACT_PLAN_VALUE", Version);
		}
		set
		{
			throw new InvalidOperationException("Planned work cannot be set for the base object");
		}
	}

	public Guid LineUid => ActualsRow.Field<Guid>("TS_LINE_UID", Version);

	public virtual string Comment
	{
		get
		{
			return ActualsRow.Field<string>("TS_ACT_COMMENT");
		}
		set
		{
			throw new InvalidOperationException("Comment cannot be set for the base object");
		}
	}

	internal ActualsData(TimesheetDataSet.ActualsRow actualsRow, DataRowVersion rowVersion, TimesheetLine parentLine)
	{
		if (actualsRow == null)
		{
			throw new ArgumentNullException("actualsRow");
		}
		ActualsRow = actualsRow;
		Version = rowVersion;
		ParentLine = parentLine;
	}

	internal void Delete()
	{
		ActualsRow.Delete();
	}
}
