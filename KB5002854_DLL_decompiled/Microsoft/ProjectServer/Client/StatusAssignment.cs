using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.StatusAssignment", ServerTypeId = "{756f4346-380d-4951-aed0-a3ebfe083888}")]
public class StatusAssignment : ClientObject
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
	public DateTime ActualFinish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualFinish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ActualFinish"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualFinish"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualFinish", (object)value));
			}
		}
	}

	[Remote]
	public string ActualOvertime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualOvertime");
			return (string)((ClientObject)this).ObjectData.Properties["ActualOvertime"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualOvertime"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualOvertime", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan ActualOvertimeTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualOvertimeTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ActualOvertimeTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualOvertimeTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualOvertimeTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public DateTime ActualStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ActualStart"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualStart"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualStart", (object)value));
			}
		}
	}

	[Remote]
	public string ActualWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualWork");
			return (string)((ClientObject)this).ObjectData.Properties["ActualWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan ActualWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ActualWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ActualWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ActualWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ActualWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public StatusApprovalType ApprovalStatus
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ApprovalStatus");
			return (StatusApprovalType)((ClientObject)this).ObjectData.Properties["ApprovalStatus"];
		}
	}

	[Remote]
	public string Comments
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Comments");
			return (string)((ClientObject)this).ObjectData.Properties["Comments"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Comments"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Comments", (object)value));
			}
		}
	}

	[Remote]
	public CustomFieldCollection CustomFields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			CustomFieldCollection customFieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CustomFields", out var value))
			{
				customFieldCollection = (CustomFieldCollection)value;
			}
			else
			{
				customFieldCollection = new CustomFieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CustomFields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CustomFields"] = customFieldCollection;
			}
			return customFieldCollection;
		}
	}

	[Remote]
	public DateTime Finish
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Finish");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Finish"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Finish"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Finish", (object)value));
			}
		}
	}

	[Remote]
	public StatusAssignmentHistoryLineCollection History
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			StatusAssignmentHistoryLineCollection statusAssignmentHistoryLineCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("History", out var value))
			{
				statusAssignmentHistoryLineCollection = (StatusAssignmentHistoryLineCollection)value;
			}
			else
			{
				statusAssignmentHistoryLineCollection = new StatusAssignmentHistoryLineCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "History"));
				((ClientObject)this).ObjectData.ClientObjectProperties["History"] = statusAssignmentHistoryLineCollection;
			}
			return statusAssignmentHistoryLineCollection;
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public bool IsConfirmed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsConfirmed");
			return (bool)((ClientObject)this).ObjectData.Properties["IsConfirmed"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsConfirmed"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsConfirmed", (object)value));
			}
		}
	}

	[Remote]
	public DateTime Modified
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Modified");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Modified"];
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
	public string Overtime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Overtime");
			return (string)((ClientObject)this).ObjectData.Properties["Overtime"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Overtime"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Overtime", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan OvertimeTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["OvertimeTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OvertimeTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OvertimeTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public short PercentComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PercentComplete");
			return (short)((ClientObject)this).ObjectData.Properties["PercentComplete"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PercentComplete"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PercentComplete", (object)value));
			}
		}
	}

	[Remote]
	public PublishedProject Project
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PublishedProject publishedProject;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Project", out var value))
			{
				publishedProject = (PublishedProject)value;
			}
			else
			{
				publishedProject = new PublishedProject(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Project"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Project"] = publishedProject;
			}
			return publishedProject;
		}
	}

	[Remote]
	public string RegularWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RegularWork");
			return (string)((ClientObject)this).ObjectData.Properties["RegularWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RegularWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RegularWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan RegularWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RegularWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RegularWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RegularWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RegularWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public string RemainingOvertime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingOvertime");
			return (string)((ClientObject)this).ObjectData.Properties["RemainingOvertime"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingOvertime"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingOvertime", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan RemainingOvertimeTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingOvertimeTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RemainingOvertimeTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingOvertimeTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public string RemainingWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingWork");
			return (string)((ClientObject)this).ObjectData.Properties["RemainingWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan RemainingWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RemainingWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["RemainingWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RemainingWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RemainingWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public EnterpriseResource Resource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EnterpriseResource enterpriseResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Resource", out var value))
			{
				enterpriseResource = (EnterpriseResource)value;
			}
			else
			{
				enterpriseResource = new EnterpriseResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Resource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Resource"] = enterpriseResource;
			}
			return enterpriseResource;
		}
	}

	[Remote]
	public DateTime Start
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Start");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Start"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Start"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Start", (object)value));
			}
		}
	}

	[Remote]
	public StatusTask Task
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			StatusTask statusTask;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Task", out var value))
			{
				statusTask = (StatusTask)value;
			}
			else
			{
				statusTask = new StatusTask(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Task"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Task"] = statusTask;
			}
			return statusTask;
		}
	}

	[Remote]
	public string Work
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Work");
			return (string)((ClientObject)this).ObjectData.Properties["Work"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Work"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Work", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan WorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["WorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WorkTimeSpan", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public StatusAssignment(ClientRuntimeContext context, ObjectPath objectPath)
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
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "ActualFinish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualFinish"] = reader.ReadDateTime();
			break;
		case "ActualOvertime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualOvertime"] = reader.ReadString();
			break;
		case "ActualOvertimeTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualOvertimeTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "ActualStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualStart"] = reader.ReadDateTime();
			break;
		case "ActualWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualWork"] = reader.ReadString();
			break;
		case "ActualWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ActualWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "ApprovalStatus":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ApprovalStatus"] = reader.ReadEnum<StatusApprovalType>();
			break;
		case "Comments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Comments"] = reader.ReadString();
			break;
		case "CustomFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CustomFields", (object)CustomFields, reader);
			((ClientObject)CustomFields).FromJson(reader);
			break;
		case "Finish":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Finish"] = reader.ReadDateTime();
			break;
		case "History":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("History", (object)History, reader);
			((ClientObject)History).FromJson(reader);
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "IsConfirmed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsConfirmed"] = reader.ReadBoolean();
			break;
		case "Modified":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Modified"] = reader.ReadDateTime();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "Overtime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Overtime"] = reader.ReadString();
			break;
		case "OvertimeTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "PercentComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PercentComplete"] = reader.ReadInt16();
			break;
		case "Project":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Project", (object)Project, reader);
			((ClientObject)Project).FromJson(reader);
			break;
		case "RegularWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RegularWork"] = reader.ReadString();
			break;
		case "RegularWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RegularWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "RemainingOvertime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingOvertime"] = reader.ReadString();
			break;
		case "RemainingOvertimeTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingOvertimeTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "RemainingWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingWork"] = reader.ReadString();
			break;
		case "RemainingWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RemainingWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Resource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Resource", (object)Resource, reader);
			((ClientObject)Resource).FromJson(reader);
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Start"] = reader.ReadDateTime();
			break;
		case "Task":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Task", (object)Task, reader);
			((ClientObject)Task).FromJson(reader);
			break;
		case "Work":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Work"] = reader.ReadString();
			break;
		case "WorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WorkTimeSpan"] = reader.ReadTimeSpan();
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
	internal void SetCustomFieldValue(string fieldName, object value)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		FieldValues[fieldName] = value;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetCustomFieldValue", new object[2] { fieldName, value });
		if (context != null)
		{
			context.AddQuery(val);
		}
	}

	[Remote]
	public void SubmitStatusUpdates(string comment)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SubmitStatusUpdates", new object[1] { comment });
		context.AddQuery(val);
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}
}
