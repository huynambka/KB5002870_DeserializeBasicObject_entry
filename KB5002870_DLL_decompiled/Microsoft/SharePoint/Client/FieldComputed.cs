using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldComputed", ServerTypeId = "{379b8994-f0e7-4c74-a1e6-185eb8600c3c}")]
public class FieldComputed : Field
{
	[Remote]
	public bool EnableLookup
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableLookup");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableLookup"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableLookup"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableLookup", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldComputed(ClientRuntimeContext context, ObjectPath objectPath)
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
		string text;
		if ((text = peekedName) != null && text == "EnableLookup")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableLookup"] = reader.ReadBoolean();
		}
		return flag;
	}
}
