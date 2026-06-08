using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldUser", ServerTypeId = "{ebd2fb89-e8a2-46c4-b317-9b2347121765}")]
public class FieldUser : FieldLookup
{
	[Remote]
	public bool AllowDisplay
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowDisplay");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowDisplay"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowDisplay"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowDisplay", (object)value));
			}
		}
	}

	[Remote]
	public bool Presence
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Presence");
			return (bool)((ClientObject)this).ObjectData.Properties["Presence"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Presence"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Presence", (object)value));
			}
		}
	}

	[Remote]
	public int SelectionGroup
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SelectionGroup");
			return (int)((ClientObject)this).ObjectData.Properties["SelectionGroup"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SelectionGroup"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SelectionGroup", (object)value));
			}
		}
	}

	[Remote]
	public FieldUserSelectionMode SelectionMode
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SelectionMode");
			return (FieldUserSelectionMode)((ClientObject)this).ObjectData.Properties["SelectionMode"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SelectionMode"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SelectionMode", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldUser(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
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
		case "AllowDisplay":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowDisplay"] = reader.ReadBoolean();
			break;
		case "Presence":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Presence"] = reader.ReadBoolean();
			break;
		case "SelectionGroup":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SelectionGroup"] = reader.ReadInt32();
			break;
		case "SelectionMode":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SelectionMode"] = reader.ReadEnum<FieldUserSelectionMode>();
			break;
		}
		return flag;
	}
}
