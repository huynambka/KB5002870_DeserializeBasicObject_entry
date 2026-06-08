using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldMultiChoice", ServerTypeId = "{284c160f-3783-4344-a471-80e032719f26}")]
public class FieldMultiChoice : Field
{
	[Remote]
	public bool FillInChoice
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FillInChoice");
			return (bool)((ClientObject)this).ObjectData.Properties["FillInChoice"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["FillInChoice"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "FillInChoice", (object)value));
			}
		}
	}

	[Remote]
	public string Mappings
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Mappings");
			return (string)((ClientObject)this).ObjectData.Properties["Mappings"];
		}
	}

	[Remote]
	public string[] Choices
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Choices");
			return (string[])((ClientObject)this).ObjectData.Properties["Choices"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Choices"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Choices", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldMultiChoice(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "FillInChoice":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FillInChoice"] = reader.ReadBoolean();
			break;
		case "Mappings":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Mappings"] = reader.ReadString();
			break;
		case "Choices":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Choices"] = reader.ReadStringArray();
			break;
		}
		return flag;
	}
}
