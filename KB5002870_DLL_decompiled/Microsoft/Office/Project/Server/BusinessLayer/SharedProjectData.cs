using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SharedProjectData : IProjData, ICustomFieldData
{
	private IProject _project;

	private IProjectNodeConsistency _projectNC;

	public Guid projGuid
	{
		get
		{
			return _project.Guid;
		}
		set
		{
			_project.Guid = value;
		}
	}

	public bool isVisibilityMode
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int projType
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Guid projCalendar
	{
		get
		{
			return _project.CalendarGuid;
		}
		set
		{
			_project.CalendarGuid = value;
		}
	}

	public Guid baselineCalendar
	{
		get
		{
			return Guid.Empty;
		}
		set
		{
		}
	}

	public bool fSchedFromStart
	{
		get
		{
			return _project.ScheduledFromStart;
		}
		set
		{
			_project.ScheduledFromStart = value;
		}
	}

	public DateTime dtStart
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_project.Start);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_project.Start = new AbsDateTime(value);
		}
	}

	public DateTime dtCurrent
	{
		get
		{
			return _projectNC.dtCurrent;
		}
		set
		{
			_projectNC.dtCurrent = value;
		}
	}

	public DateTime dtStatus
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_project.Status);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_project.Status = new AbsDateTime(value);
		}
	}

	public DateTime dtFinish
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_project.Finish);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_project.Finish = new AbsDateTime(value);
		}
	}

	public string projName
	{
		get
		{
			return _projectNC.projName;
		}
		set
		{
			_projectNC.projName = value;
		}
	}

	public int minsPerDay
	{
		get
		{
			return _projectNC.minsPerDay;
		}
		set
		{
			_projectNC.minsPerDay = value;
		}
	}

	public int minsPerWeek
	{
		get
		{
			return minsPerDay * 5;
		}
		set
		{
		}
	}

	public short daysPerMonth
	{
		get
		{
			return 20;
		}
		set
		{
		}
	}

	public DateTime defaultStartTime
	{
		get
		{
			return new DateTime(2000, 1, 1, 8, 0, 0);
		}
		set
		{
		}
	}

	public DateTime defaultFinishTime
	{
		get
		{
			return new DateTime(2000, 1, 1, 17, 0, 0);
		}
		set
		{
		}
	}

	public bool fMoveActualIfLater
	{
		get
		{
			return _projectNC.fMoveActualIfLater;
		}
		set
		{
			_projectNC.fMoveActualIfLater = value;
		}
	}

	public bool fMoveRemainingToStatus
	{
		get
		{
			return _projectNC.fMoveRemainingToStatus;
		}
		set
		{
			_projectNC.fMoveRemainingToStatus = value;
		}
	}

	public bool fMoveRemainingIfEarlier
	{
		get
		{
			return _projectNC.fMoveRemainingIfEarlier;
		}
		set
		{
			_projectNC.fMoveRemainingIfEarlier = value;
		}
	}

	public bool fMoveActualToStatus
	{
		get
		{
			return _projectNC.fMoveActualToStatus;
		}
		set
		{
			_projectNC.fMoveActualToStatus = value;
		}
	}

	public bool fNewTasksAreManual
	{
		get
		{
			return _projectNC.fNewTasksAreManual;
		}
		set
		{
			_projectNC.fNewTasksAreManual = value;
		}
	}

	public BasicCalendar defaultCalendar
	{
		get
		{
			return _project.DefaultCalendar;
		}
		set
		{
			_project.DefaultCalendar = value;
		}
	}

	public bool fEditableActualCosts
	{
		get
		{
			return _project.EditableActualCosts;
		}
		set
		{
			_project.EditableActualCosts = value;
		}
	}

	public int firstDayOfWeek
	{
		get
		{
			return _projectNC.firstDayOfWeek;
		}
		set
		{
			_projectNC.firstDayOfWeek = value;
		}
	}

	public short durFormat
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public short wrkFormat
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool fEffortDriven
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool fNewTasksEstimated
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public short fixedCostAccrual
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public short taskType
	{
		get
		{
			return _projectNC.taskType;
		}
		set
		{
			_projectNC.taskType = value;
		}
	}

	public bool fActualCostSpreadToStatus
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string currencySymbol
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int currencyDigits
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int currencyPosition
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public string currencyCode
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool tasksHonorConstraints
	{
		get
		{
			return _project.TasksHonorConstraints;
		}
		set
		{
			_project.TasksHonorConstraints = value;
		}
	}

	public int trackingMode
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Guid managerGuid
	{
		get
		{
			return Guid.Empty;
		}
		set
		{
		}
	}

	public bool HasCustomFields => false;

	public SharedProjectData(IProject project, IProjectNodeConsistency projectNC)
	{
		_project = project;
		_projectNC = projectNC;
	}

	public static SharedProjectData Create(IProject project, IProjectNodeConsistency projectNC)
	{
		return new SharedProjectData(project, projectNC);
	}

	public object GetCustomFieldValue(Guid propertyID)
	{
		return null;
	}

	public void SetCustomFieldValue(Guid propertyID, object value, bool multivalued)
	{
	}

	public void CopyCustomFieldValuesTo(Dictionary<Guid, object> table)
	{
	}

	public void CopyCustomFieldNamesTo(Dictionary<Guid, string> table)
	{
	}

	public string GetCustomFieldName(Guid propertyID)
	{
		return null;
	}

	public void SetCustomFieldName(Guid propertyID, string propertyName)
	{
	}
}
