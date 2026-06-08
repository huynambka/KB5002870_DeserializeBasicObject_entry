using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.DraftProject", ServerTypeId = "{e4ecf863-df42-46dd-b72a-d8c813969224}")]
public class DraftProject : Project
{
	public Dictionary<string, object> FieldValues
	{
		get
		{
			Dictionary<string, object> dictionary = null;
			object value = null;
			if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("$m_dict", out value))
			{
				dictionary = value as Dictionary<string, object>;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
				((ClientObject)this).ObjectData.MethodReturnObjects["$m_dict"] = dictionary;
			}
			return dictionary;
		}
	}

	public object this[string fieldName]
	{
		[PseudoRemote(Name = "GetFieldValue")]
		get
		{
			return GetFieldValue(fieldName);
		}
		[Remote(Name = "SetCustomFieldValue")]
		set
		{
			SetCustomFieldValue(fieldName, value);
		}
	}

	[Remote]
	public DraftAssignmentCollection Assignments
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftAssignmentCollection draftAssignmentCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Assignments", out var value))
			{
				draftAssignmentCollection = (DraftAssignmentCollection)value;
			}
			else
			{
				draftAssignmentCollection = new DraftAssignmentCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Assignments"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Assignments"] = draftAssignmentCollection;
			}
			return draftAssignmentCollection;
		}
	}

	[Remote]
	public Calendar Calendar
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Calendar calendar;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Calendar", out var value))
			{
				calendar = (Calendar)value;
			}
			else
			{
				calendar = new Calendar(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Calendar"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Calendar"] = calendar;
			}
			return calendar;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["Calendar"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Calendar", (object)value));
			}
		}
	}

	[Remote]
	public string CurrencyCode
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrencyCode");
			return (string)((ClientObject)this).ObjectData.Properties["CurrencyCode"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CurrencyCode"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CurrencyCode", (object)value));
			}
		}
	}

	[Remote]
	public int CurrencyDigits
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrencyDigits");
			return (int)((ClientObject)this).ObjectData.Properties["CurrencyDigits"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CurrencyDigits"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CurrencyDigits", (object)value));
			}
		}
	}

	[Remote]
	public CurrencySymbolPosition CurrencyPosition
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrencyPosition");
			return (CurrencySymbolPosition)((ClientObject)this).ObjectData.Properties["CurrencyPosition"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CurrencyPosition"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CurrencyPosition", (object)value));
			}
		}
	}

	[Remote]
	public string CurrencySymbol
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrencySymbol");
			return (string)((ClientObject)this).ObjectData.Properties["CurrencySymbol"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CurrencySymbol"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CurrencySymbol", (object)value));
			}
		}
	}

	[Remote]
	public DateTime CurrentDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrentDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["CurrentDate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CurrentDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CurrentDate", (object)value));
			}
		}
	}

	[Remote]
	public short DaysPerMonth
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DaysPerMonth");
			return (short)((ClientObject)this).ObjectData.Properties["DaysPerMonth"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DaysPerMonth"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DaysPerMonth", (object)value));
			}
		}
	}

	[Remote]
	public bool DefaultEffortDriven
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultEffortDriven");
			return (bool)((ClientObject)this).ObjectData.Properties["DefaultEffortDriven"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultEffortDriven"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultEffortDriven", (object)value));
			}
		}
	}

	[Remote]
	public bool DefaultEstimatedDuration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultEstimatedDuration");
			return (bool)((ClientObject)this).ObjectData.Properties["DefaultEstimatedDuration"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultEstimatedDuration"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultEstimatedDuration", (object)value));
			}
		}
	}

	[Remote]
	public FixedCostAccrual DefaultFixedCostAccrual
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultFixedCostAccrual");
			return (FixedCostAccrual)((ClientObject)this).ObjectData.Properties["DefaultFixedCostAccrual"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultFixedCostAccrual"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultFixedCostAccrual", (object)value));
			}
		}
	}

	[Remote]
	public double DefaultOvertimeRate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultOvertimeRate");
			return (double)((ClientObject)this).ObjectData.Properties["DefaultOvertimeRate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultOvertimeRate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultOvertimeRate", (object)value));
			}
		}
	}

	[Remote]
	public double DefaultStandardRate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultStandardRate");
			return (double)((ClientObject)this).ObjectData.Properties["DefaultStandardRate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultStandardRate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultStandardRate", (object)value));
			}
		}
	}

	[Remote]
	public TaskType DefaultTaskType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultTaskType");
			return (TaskType)((ClientObject)this).ObjectData.Properties["DefaultTaskType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultTaskType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultTaskType", (object)value));
			}
		}
	}

	[Remote]
	public WorkFormat DefaultWorkFormat
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultWorkFormat");
			return (WorkFormat)((ClientObject)this).ObjectData.Properties["DefaultWorkFormat"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultWorkFormat"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultWorkFormat", (object)value));
			}
		}
	}

	[Remote]
	public string Description
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Description");
			return (string)((ClientObject)this).ObjectData.Properties["Description"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Description"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Description", (object)value));
			}
		}
	}

	[Remote]
	public DateTime FinishDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FinishDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["FinishDate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["FinishDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "FinishDate", (object)value));
			}
		}
	}

	[Remote]
	public short FiscalYearStartMonth
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FiscalYearStartMonth");
			return (short)((ClientObject)this).ObjectData.Properties["FiscalYearStartMonth"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["FiscalYearStartMonth"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "FiscalYearStartMonth", (object)value));
			}
		}
	}

	[Remote]
	public DraftProject IncludeCustomFields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftProject draftProject;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("IncludeCustomFields", out var value))
			{
				draftProject = (DraftProject)value;
			}
			else
			{
				draftProject = new DraftProject(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "IncludeCustomFields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["IncludeCustomFields"] = draftProject;
			}
			return draftProject;
		}
	}

	[Remote]
	public int MinutesPerDay
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MinutesPerDay");
			return (int)((ClientObject)this).ObjectData.Properties["MinutesPerDay"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MinutesPerDay"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MinutesPerDay", (object)value));
			}
		}
	}

	[Remote]
	public int MinutesPerWeek
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MinutesPerWeek");
			return (int)((ClientObject)this).ObjectData.Properties["MinutesPerWeek"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MinutesPerWeek"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MinutesPerWeek", (object)value));
			}
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Name"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Name", (object)value));
			}
		}
	}

	[Remote]
	public bool NewTasksAreManual
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NewTasksAreManual");
			return (bool)((ClientObject)this).ObjectData.Properties["NewTasksAreManual"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NewTasksAreManual"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NewTasksAreManual", (object)value));
			}
		}
	}

	[Remote]
	public bool NumberFiscalYearFromStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NumberFiscalYearFromStart");
			return (bool)((ClientObject)this).ObjectData.Properties["NumberFiscalYearFromStart"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NumberFiscalYearFromStart"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NumberFiscalYearFromStart", (object)value));
			}
		}
	}

	[Remote]
	public User Owner
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			User val;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Owner", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Owner"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Owner"] = val;
			}
			return val;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["Owner"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Owner", (object)value));
			}
		}
	}

	[Remote]
	public string ProjectIdentifier
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProjectIdentifier");
			return (string)((ClientObject)this).ObjectData.Properties["ProjectIdentifier"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ProjectIdentifier"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ProjectIdentifier", (object)value));
			}
		}
	}

	[Remote]
	public DraftProjectResourceCollection ProjectResources
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftProjectResourceCollection draftProjectResourceCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ProjectResources", out var value))
			{
				draftProjectResourceCollection = (DraftProjectResourceCollection)value;
			}
			else
			{
				draftProjectResourceCollection = new DraftProjectResourceCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ProjectResources"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ProjectResources"] = draftProjectResourceCollection;
			}
			return draftProjectResourceCollection;
		}
	}

	[Remote]
	public bool ProtectedActualsSynch
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProtectedActualsSynch");
			return (bool)((ClientObject)this).ObjectData.Properties["ProtectedActualsSynch"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ProtectedActualsSynch"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ProtectedActualsSynch", (object)value));
			}
		}
	}

	[Remote]
	public bool ScheduledFromStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ScheduledFromStart");
			return (bool)((ClientObject)this).ObjectData.Properties["ScheduledFromStart"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ScheduledFromStart"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ScheduledFromStart", (object)value));
			}
		}
	}

	[Remote]
	public bool ShowEstimatedDurations
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShowEstimatedDurations");
			return (bool)((ClientObject)this).ObjectData.Properties["ShowEstimatedDurations"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ShowEstimatedDurations"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ShowEstimatedDurations", (object)value));
			}
		}
	}

	[Remote]
	public DateTime StartDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StartDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["StartDate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["StartDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "StartDate", (object)value));
			}
		}
	}

	[Remote]
	public DateTime StatusDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StatusDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["StatusDate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["StatusDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "StatusDate", (object)value));
			}
		}
	}

	[Remote]
	public DraftTaskLinkCollection TaskLinks
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftTaskLinkCollection draftTaskLinkCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TaskLinks", out var value))
			{
				draftTaskLinkCollection = (DraftTaskLinkCollection)value;
			}
			else
			{
				draftTaskLinkCollection = new DraftTaskLinkCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TaskLinks"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TaskLinks"] = draftTaskLinkCollection;
			}
			return draftTaskLinkCollection;
		}
	}

	[Remote]
	public DraftTaskCollection Tasks
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftTaskCollection draftTaskCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Tasks", out var value))
			{
				draftTaskCollection = (DraftTaskCollection)value;
			}
			else
			{
				draftTaskCollection = new DraftTaskCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Tasks"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Tasks"] = draftTaskCollection;
			}
			return draftTaskCollection;
		}
	}

	[Remote]
	public TrackingMode TrackingMode
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TrackingMode");
			return (TrackingMode)((ClientObject)this).ObjectData.Properties["TrackingMode"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TrackingMode"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TrackingMode", (object)value));
			}
		}
	}

	[Remote]
	public DateTime UtilizationDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UtilizationDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["UtilizationDate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UtilizationDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UtilizationDate", (object)value));
			}
		}
	}

	[Remote]
	public ProjectUtilizationType UtilizationType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UtilizationType");
			return (ProjectUtilizationType)((ClientObject)this).ObjectData.Properties["UtilizationType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UtilizationType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UtilizationType", (object)value));
			}
		}
	}

	[Remote]
	public short WeekStartDay
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WeekStartDay");
			return (short)((ClientObject)this).ObjectData.Properties["WeekStartDay"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WeekStartDay"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WeekStartDay", (object)value));
			}
		}
	}

	[Remote]
	public decimal WinprojVersion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WinprojVersion");
			return (decimal)((ClientObject)this).ObjectData.Properties["WinprojVersion"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WinprojVersion"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WinprojVersion", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DraftProject(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override void InitNonPropertyFieldFromJson(string peekedName, JsonReader reader)
	{
		KeyValuePair<string, object> keyValuePair = reader.ReadKeyValue();
		FieldValues[keyValuePair.Key] = keyValuePair.Value;
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = base.InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "Assignments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Assignments", (object)Assignments, reader);
			((ClientObject)Assignments).FromJson(reader);
			break;
		case "Calendar":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Calendar", (object)Calendar, reader);
			((ClientObject)Calendar).FromJson(reader);
			break;
		case "CurrencyCode":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CurrencyCode"] = reader.ReadString();
			break;
		case "CurrencyDigits":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CurrencyDigits"] = reader.ReadInt32();
			break;
		case "CurrencyPosition":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CurrencyPosition"] = reader.ReadEnum<CurrencySymbolPosition>();
			break;
		case "CurrencySymbol":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CurrencySymbol"] = reader.ReadString();
			break;
		case "CurrentDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CurrentDate"] = reader.ReadDateTime();
			break;
		case "DaysPerMonth":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DaysPerMonth"] = reader.ReadInt16();
			break;
		case "DefaultEffortDriven":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultEffortDriven"] = reader.ReadBoolean();
			break;
		case "DefaultEstimatedDuration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultEstimatedDuration"] = reader.ReadBoolean();
			break;
		case "DefaultFixedCostAccrual":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultFixedCostAccrual"] = reader.ReadEnum<FixedCostAccrual>();
			break;
		case "DefaultOvertimeRate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultOvertimeRate"] = reader.ReadDouble();
			break;
		case "DefaultStandardRate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultStandardRate"] = reader.ReadDouble();
			break;
		case "DefaultTaskType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultTaskType"] = reader.ReadEnum<TaskType>();
			break;
		case "DefaultWorkFormat":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultWorkFormat"] = reader.ReadEnum<WorkFormat>();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "FinishDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FinishDate"] = reader.ReadDateTime();
			break;
		case "FiscalYearStartMonth":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FiscalYearStartMonth"] = reader.ReadInt16();
			break;
		case "IncludeCustomFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("IncludeCustomFields", (object)IncludeCustomFields, reader);
			((ClientObject)IncludeCustomFields).FromJson(reader);
			break;
		case "MinutesPerDay":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MinutesPerDay"] = reader.ReadInt32();
			break;
		case "MinutesPerWeek":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MinutesPerWeek"] = reader.ReadInt32();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "NewTasksAreManual":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NewTasksAreManual"] = reader.ReadBoolean();
			break;
		case "NumberFiscalYearFromStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NumberFiscalYearFromStart"] = reader.ReadBoolean();
			break;
		case "Owner":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Owner", (object)Owner, reader);
			((ClientObject)Owner).FromJson(reader);
			break;
		case "ProjectIdentifier":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProjectIdentifier"] = reader.ReadString();
			break;
		case "ProjectResources":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ProjectResources", (object)ProjectResources, reader);
			((ClientObject)ProjectResources).FromJson(reader);
			break;
		case "ProtectedActualsSynch":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProtectedActualsSynch"] = reader.ReadBoolean();
			break;
		case "ScheduledFromStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ScheduledFromStart"] = reader.ReadBoolean();
			break;
		case "ShowEstimatedDurations":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShowEstimatedDurations"] = reader.ReadBoolean();
			break;
		case "StartDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StartDate"] = reader.ReadDateTime();
			break;
		case "StatusDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StatusDate"] = reader.ReadDateTime();
			break;
		case "TaskLinks":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TaskLinks", (object)TaskLinks, reader);
			((ClientObject)TaskLinks).FromJson(reader);
			break;
		case "Tasks":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Tasks", (object)Tasks, reader);
			((ClientObject)Tasks).FromJson(reader);
			break;
		case "TrackingMode":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TrackingMode"] = reader.ReadEnum<TrackingMode>();
			break;
		case "UtilizationDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UtilizationDate"] = reader.ReadDateTime();
			break;
		case "UtilizationType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UtilizationType"] = reader.ReadEnum<ProjectUtilizationType>();
			break;
		case "WeekStartDay":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WeekStartDay"] = reader.ReadInt16();
			break;
		case "WinprojVersion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WinprojVersion"] = reader.ReadDecimal();
			break;
		}
		return flag;
	}

	[PseudoRemote]
	internal object GetFieldValue(string fieldName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		object value = null;
		if (FieldValues.TryGetValue(fieldName, out value))
		{
			return value;
		}
		throw new PropertyOrFieldNotInitializedException();
	}

	public override void RefreshLoad()
	{
		((ClientObject)this).RefreshLoad();
		((ClientObject)this).LoadExpandoFields();
	}

	protected override void LoadExpandoFields()
	{
		foreach (string key in FieldValues.Keys)
		{
			((ClientObject)this).Retrieve(new string[1] { key });
		}
	}

	[Remote]
	public void Validate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Validate", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public virtual QueueJob Update()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new QueueJob(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Update", (object[])null));
	}

	[Remote]
	public QueueJob Publish(bool checkIn)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		QueueJob result = new QueueJob(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Publish", new object[1] { checkIn }));
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)this).Path);
		((ClientObject)this).Context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)this);
		((ClientObject)this).Context.AddQuery((ClientAction)(object)val);
		return result;
	}

	[Remote]
	public QueueJob PublishSummary(bool checkIn)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		QueueJob result = new QueueJob(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "PublishSummary", new object[1] { checkIn }));
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)this).Path);
		((ClientObject)this).Context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)this);
		((ClientObject)this).Context.AddQuery((ClientAction)(object)val);
		return result;
	}

	[Remote]
	public QueueJob CheckIn(bool force)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		QueueJob result = new QueueJob(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "CheckIn", new object[1] { force }));
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)this).Path);
		((ClientObject)this).Context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)this);
		((ClientObject)this).Context.AddQuery((ClientAction)(object)val);
		return result;
	}
}
