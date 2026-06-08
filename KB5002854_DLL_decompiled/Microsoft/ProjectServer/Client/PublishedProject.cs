using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.PublishedProject", ServerTypeId = "{94083bd1-9d58-40b3-becf-c4703547d63c}")]
public class PublishedProject : Project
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
	public PublishedAssignmentCollection Assignments
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedAssignmentCollection publishedAssignmentCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Assignments", out var value))
			{
				publishedAssignmentCollection = (PublishedAssignmentCollection)value;
			}
			else
			{
				publishedAssignmentCollection = new PublishedAssignmentCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Assignments"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Assignments"] = publishedAssignmentCollection;
			}
			return publishedAssignmentCollection;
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
	}

	[Remote]
	public string CurrencyCode
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrencyCode");
			return (string)((ClientObject)this).ObjectData.Properties["CurrencyCode"];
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
	}

	[Remote]
	public CurrencySymbolPosition CurrencyPosition
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrencyPosition");
			return (CurrencySymbolPosition)((ClientObject)this).ObjectData.Properties["CurrencyPosition"];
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
	}

	[Remote]
	public DateTime CurrentDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrentDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["CurrentDate"];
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
	}

	[Remote]
	public bool DefaultEffortDriven
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultEffortDriven");
			return (bool)((ClientObject)this).ObjectData.Properties["DefaultEffortDriven"];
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
	}

	[Remote]
	public FixedCostAccrual DefaultFixedCostAccrual
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultFixedCostAccrual");
			return (FixedCostAccrual)((ClientObject)this).ObjectData.Properties["DefaultFixedCostAccrual"];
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
	}

	[Remote]
	public double DefaultStandardRate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultStandardRate");
			return (double)((ClientObject)this).ObjectData.Properties["DefaultStandardRate"];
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
	}

	[Remote]
	public WorkFormat DefaultWorkFormat
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultWorkFormat");
			return (WorkFormat)((ClientObject)this).ObjectData.Properties["DefaultWorkFormat"];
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
	}

	[Remote]
	public DraftProject Draft
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftProject draftProject;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Draft", out var value))
			{
				draftProject = (DraftProject)value;
			}
			else
			{
				draftProject = new DraftProject(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Draft"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Draft"] = draftProject;
			}
			return draftProject;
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
	}

	[Remote]
	public short FiscalYearStartMonth
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FiscalYearStartMonth");
			return (short)((ClientObject)this).ObjectData.Properties["FiscalYearStartMonth"];
		}
	}

	[Remote]
	public PublishedProject IncludeCustomFields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedProject publishedProject;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("IncludeCustomFields", out var value))
			{
				publishedProject = (PublishedProject)value;
			}
			else
			{
				publishedProject = new PublishedProject(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "IncludeCustomFields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["IncludeCustomFields"] = publishedProject;
			}
			return publishedProject;
		}
	}

	[Remote]
	public bool IsEnterpriseProject
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsEnterpriseProject");
			return (bool)((ClientObject)this).ObjectData.Properties["IsEnterpriseProject"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsEnterpriseProject"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsEnterpriseProject", (object)value));
			}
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
	}

	[Remote]
	public int MinutesPerWeek
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MinutesPerWeek");
			return (int)((ClientObject)this).ObjectData.Properties["MinutesPerWeek"];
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
	}

	[Remote]
	public bool NewTasksAreManual
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NewTasksAreManual");
			return (bool)((ClientObject)this).ObjectData.Properties["NewTasksAreManual"];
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
	}

	[Remote]
	public PublishedProjectResourceCollection ProjectResources
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedProjectResourceCollection publishedProjectResourceCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ProjectResources", out var value))
			{
				publishedProjectResourceCollection = (PublishedProjectResourceCollection)value;
			}
			else
			{
				publishedProjectResourceCollection = new PublishedProjectResourceCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ProjectResources"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ProjectResources"] = publishedProjectResourceCollection;
			}
			return publishedProjectResourceCollection;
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
	}

	[Remote]
	public bool ScheduledFromStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ScheduledFromStart");
			return (bool)((ClientObject)this).ObjectData.Properties["ScheduledFromStart"];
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
	}

	[Remote]
	public DateTime StartDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StartDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["StartDate"];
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
	}

	[Remote]
	public PublishedTaskLinkCollection TaskLinks
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedTaskLinkCollection publishedTaskLinkCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TaskLinks", out var value))
			{
				publishedTaskLinkCollection = (PublishedTaskLinkCollection)value;
			}
			else
			{
				publishedTaskLinkCollection = new PublishedTaskLinkCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TaskLinks"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TaskLinks"] = publishedTaskLinkCollection;
			}
			return publishedTaskLinkCollection;
		}
	}

	[Remote]
	public PublishedTaskCollection Tasks
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedTaskCollection publishedTaskCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Tasks", out var value))
			{
				publishedTaskCollection = (PublishedTaskCollection)value;
			}
			else
			{
				publishedTaskCollection = new PublishedTaskCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Tasks"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Tasks"] = publishedTaskCollection;
			}
			return publishedTaskCollection;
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
	}

	[Remote]
	public DateTime UtilizationDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UtilizationDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["UtilizationDate"];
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
	}

	[Remote]
	public short WeekStartDay
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WeekStartDay");
			return (short)((ClientObject)this).ObjectData.Properties["WeekStartDay"];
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
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public PublishedProject(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Draft":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Draft", (object)Draft, reader);
			((ClientObject)Draft).FromJson(reader);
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
		case "IsEnterpriseProject":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsEnterpriseProject"] = reader.ReadBoolean();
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
	public DraftProject CheckOut()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		DraftProject draftProject = new DraftProject(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "CheckOut", (object[])null));
		((ClientObject)draftProject).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)draftProject).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)draftProject);
		context.AddQuery((ClientAction)(object)val);
		ObjectIdentityQuery val2 = new ObjectIdentityQuery(((ClientObject)this).Path);
		((ClientObject)this).Context.AddQueryIdAndResultObject(((ClientAction)val2).Id, (object)this);
		((ClientObject)this).Context.AddQuery((ClientAction)(object)val2);
		return draftProject;
	}

	[Remote]
	public void SubmitToWorkflow()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SubmitToWorkflow", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public QueueJob DeleteObject()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		QueueJob result = new QueueJob(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "DeleteObject", (object[])null));
		((ClientObject)this).RemoveFromParentCollection();
		return result;
	}

	[Remote]
	public QueueJob UpdateVisibilityCustomFields()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new QueueJob(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "UpdateVisibilityCustomFields", (object[])null));
	}

	[Remote]
	public void CreateProjectSite(string siteName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateProjectSite", new object[1] { siteName });
		context.AddQuery(val);
	}
}
