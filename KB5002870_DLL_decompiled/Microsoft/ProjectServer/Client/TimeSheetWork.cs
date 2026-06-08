using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.TimeSheetWork", ServerTypeId = "{62b130e5-37af-4e26-854c-bb2feb846795}")]
public class TimeSheetWork : ClientObject
{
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
	public string Comment
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Comment");
			return (string)((ClientObject)this).ObjectData.Properties["Comment"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Comment"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Comment", (object)value));
			}
		}
	}

	[Remote]
	public DateTime End
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("End");
			return (DateTime)((ClientObject)this).ObjectData.Properties["End"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["End"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "End", (object)value));
			}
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
	public string NonBillableOvertimeWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NonBillableOvertimeWork");
			return (string)((ClientObject)this).ObjectData.Properties["NonBillableOvertimeWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NonBillableOvertimeWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NonBillableOvertimeWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan NonBillableOvertimeWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NonBillableOvertimeWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["NonBillableOvertimeWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NonBillableOvertimeWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NonBillableOvertimeWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public string NonBillableWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NonBillableWork");
			return (string)((ClientObject)this).ObjectData.Properties["NonBillableWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NonBillableWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NonBillableWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan NonBillableWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NonBillableWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["NonBillableWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NonBillableWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NonBillableWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public string OvertimeWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeWork");
			return (string)((ClientObject)this).ObjectData.Properties["OvertimeWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OvertimeWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OvertimeWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan OvertimeWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["OvertimeWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OvertimeWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OvertimeWorkTimeSpan", (object)value));
			}
		}
	}

	[Remote]
	public string PlannedWork
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PlannedWork");
			return (string)((ClientObject)this).ObjectData.Properties["PlannedWork"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PlannedWork"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PlannedWork", (object)value));
			}
		}
	}

	[Remote]
	public TimeSpan PlannedWorkTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PlannedWorkTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["PlannedWorkTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PlannedWorkTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PlannedWorkTimeSpan", (object)value));
			}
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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TimeSheetWork(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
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
		case "Comment":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Comment"] = reader.ReadString();
			break;
		case "End":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["End"] = reader.ReadDateTime();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "NonBillableOvertimeWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NonBillableOvertimeWork"] = reader.ReadString();
			break;
		case "NonBillableOvertimeWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NonBillableOvertimeWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "NonBillableWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NonBillableWork"] = reader.ReadString();
			break;
		case "NonBillableWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NonBillableWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "OvertimeWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeWork"] = reader.ReadString();
			break;
		case "OvertimeWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "PlannedWork":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PlannedWork"] = reader.ReadString();
			break;
		case "PlannedWorkTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PlannedWorkTimeSpan"] = reader.ReadTimeSpan();
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Start"] = reader.ReadDateTime();
			break;
		}
		return flag;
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
