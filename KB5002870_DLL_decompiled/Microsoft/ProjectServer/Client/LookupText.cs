using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.LookupText", ServerTypeId = "{de66d57e-c57b-495c-9ddf-fd383b41d818}")]
public class LookupText : LookupEntry
{
	[Remote]
	public bool HasChildren
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasChildren");
			return (bool)((ClientObject)this).ObjectData.Properties["HasChildren"];
		}
	}

	[Remote]
	public LookupMask Mask
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Mask");
			return (LookupMask)((ClientObject)this).ObjectData.Properties["Mask"];
		}
	}

	[Remote]
	public LookupText Parent
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			LookupText lookupText;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Parent", out var value))
			{
				lookupText = (LookupText)value;
			}
			else
			{
				lookupText = new LookupText(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Parent"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Parent"] = lookupText;
			}
			return lookupText;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["Parent"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Parent", (object)value));
			}
		}
	}

	[Remote]
	public string Value
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Value");
			return (string)((ClientObject)this).ObjectData.Properties["Value"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Value"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Value", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public LookupText(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "HasChildren":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasChildren"] = reader.ReadBoolean();
			break;
		case "Mask":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Mask"] = reader.Read<LookupMask>();
			break;
		case "Parent":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Parent", (object)Parent, reader);
			((ClientObject)Parent).FromJson(reader);
			break;
		case "Value":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Value"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
