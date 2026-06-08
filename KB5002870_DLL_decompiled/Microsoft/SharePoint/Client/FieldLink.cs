using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldLink", ServerTypeId = "{e2d99203-868f-4211-ac76-f6bca0ff94ee}")]
public class FieldLink : ClientObject
{
	[Remote]
	public string DisplayName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisplayName");
			return (string)((ClientObject)this).ObjectData.Properties["DisplayName"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DisplayName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DisplayName", (object)value));
			}
		}
	}

	[Remote]
	public bool Hidden
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Hidden");
			return (bool)((ClientObject)this).ObjectData.Properties["Hidden"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Hidden"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Hidden", (object)value));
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
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
	}

	[Remote]
	public bool ReadOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReadOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["ReadOnly"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ReadOnly"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ReadOnly", (object)value));
			}
		}
	}

	[Remote]
	public bool Required
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Required");
			return (bool)((ClientObject)this).ObjectData.Properties["Required"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Required"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Required", (object)value));
			}
		}
	}

	[Remote]
	public bool ShowInDisplayForm
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShowInDisplayForm");
			return (bool)((ClientObject)this).ObjectData.Properties["ShowInDisplayForm"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ShowInDisplayForm"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ShowInDisplayForm", (object)value));
			}
		}
	}

	internal void InitFromCreationInformation(FieldLinkCreationInformation creation)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldLink(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "DisplayName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisplayName"] = reader.ReadString();
			break;
		case "Hidden":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Hidden"] = reader.ReadBoolean();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "ReadOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReadOnly"] = reader.ReadBoolean();
			break;
		case "Required":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Required"] = reader.ReadBoolean();
			break;
		case "ShowInDisplayForm":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShowInDisplayForm"] = reader.ReadBoolean();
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
