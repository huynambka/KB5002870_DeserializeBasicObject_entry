using System;
using System.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetLineData : IBatchableEdit
{
	private TimesheetDataSet.LinesRow LineRow { get; set; }

	private DataRowVersion Version { get; set; }

	public DataRowState State => LineRow.RowState;

	public Guid ClassUid => LineRow.Field<Guid>("TS_LINE_CLASS_UID", Version);

	public string TaskHierarchy
	{
		get
		{
			return LineRow.Field<string>("TS_LINE_TASK_HIERARCHY", Version);
		}
		set
		{
			LineRow.TS_LINE_TASK_HIERARCHY = value;
		}
	}

	public virtual Guid LineUid
	{
		get
		{
			return LineRow.Field<Guid>("TS_LINE_UID", Version);
		}
		internal set
		{
			LineRow.TS_LINE_UID = value;
		}
	}

	public Guid? StatusManagerUid => LineRow.Field<Guid?>("MGR_UID");

	public Guid? AssignmentUid
	{
		get
		{
			return LineRow.Field<Guid?>("ASSN_UID", Version);
		}
		set
		{
			LineRow.ASSN_UID = value.Value;
		}
	}

	public Guid? TaskUid
	{
		get
		{
			return LineRow.Field<Guid?>("TASK_UID", Version);
		}
		set
		{
			LineRow.TASK_UID = value.Value;
		}
	}

	public Guid ProjectUid
	{
		get
		{
			return LineRow.Field<Guid?>("PROJ_UID", Version) ?? Guid.Empty;
		}
		internal set
		{
			LineRow.PROJ_UID = value;
		}
	}

	public TimesheetEnum.LineStatus ApprovalStatus
	{
		get
		{
			return (TimesheetEnum.LineStatus)LineRow.Field<byte>("TS_LINE_STATUS", Version);
		}
		set
		{
			LineRow.TS_LINE_STATUS = (byte)value;
		}
	}

	public DateTime ModDate
	{
		get
		{
			return LineRow.Field<DateTime?>("MOD_DATE", Version) ?? DateTime.UtcNow;
		}
		set
		{
			LineRow.SetField("MOD_DATE", value);
		}
	}

	public TimesheetEnum.ValidationType ValidationType
	{
		get
		{
			return (TimesheetEnum.ValidationType)LineRow.Field<byte>("TS_LINE_VALIDATION_TYPE", Version);
		}
		set
		{
			LineRow.TS_LINE_VALIDATION_TYPE = (byte)value;
		}
	}

	public bool IsStandardLine
	{
		get
		{
			if (ValidationType == TimesheetEnum.ValidationType.Verified)
			{
				return ClassUid == TimesheetConst.const_StandardLineClassGuid;
			}
			return false;
		}
	}

	public string Comment
	{
		get
		{
			return LineRow.Field<string>("TS_LINE_COMMENT", Version);
		}
		set
		{
			LineRow.TS_LINE_COMMENT = value;
		}
	}

	public string ProjectName
	{
		get
		{
			return LineRow.Field<string>("TS_LINE_CACHED_PROJ_NAME", Version);
		}
		internal set
		{
			LineRow.TS_LINE_CACHED_PROJ_NAME = value;
		}
	}

	public string TaskName
	{
		get
		{
			return LineRow.Field<string>("TS_LINE_CACHED_ASSIGN_NAME", Version);
		}
		set
		{
			LineRow.TS_LINE_CACHED_ASSIGN_NAME = value;
		}
	}

	public Guid? ApproverUid
	{
		get
		{
			return LineRow.Field<Guid?>("TS_LINE_APPROVER_UID", Version);
		}
		set
		{
			LineRow.SetField("TS_LINE_APPROVER_UID", value);
		}
	}

	public string ApproverName
	{
		get
		{
			return LineRow.Field<string>("TS_LINE_CACHED_APPROVER_RES_NAME", Version);
		}
		set
		{
			LineRow.SetField("TS_LINE_CACHED_APPROVER_RES_NAME", value);
		}
	}

	public Guid? AssignmentTransUid
	{
		get
		{
			return LineRow.Field<Guid?>("ASSN_TRANS_UID", Version);
		}
		set
		{
			LineRow.SetField("ASSN_TRANS_UID", value);
		}
	}

	public bool? lineAddedInTS
	{
		get
		{
			return LineRow.Field<bool?>("TS_LINE_ADDED_IN_TS", Version);
		}
		set
		{
			LineRow.SetField("TS_LINE_ADDED_IN_TS", value);
		}
	}

	public bool ReadOnly { get; set; }

	void IBatchableEdit.BeginEdit()
	{
		LineRow.BeginEdit();
	}

	void IBatchableEdit.EndEdit()
	{
		LineRow.EndEdit();
	}

	internal TimesheetLineData(TimesheetDataSet.LinesRow lineRow, DataRowVersion version)
	{
		if (lineRow == null)
		{
			throw new ArgumentNullException("lineRow");
		}
		LineRow = lineRow;
		Version = version;
	}

	public T Field<T>(string fieldName)
	{
		return LineRow.Field<T>(fieldName, Version);
	}

	public void SetField<T>(string fieldName, T value)
	{
		LineRow.SetField(fieldName, value);
	}
}
