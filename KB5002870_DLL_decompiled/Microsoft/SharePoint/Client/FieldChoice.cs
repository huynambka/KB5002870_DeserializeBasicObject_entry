using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldChoice", ServerTypeId = "{a0b73943-fabc-47d3-b2c8-ec41b1216b1d}")]
public class FieldChoice : FieldMultiChoice
{
	[Remote]
	public ChoiceFormatType EditFormat
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EditFormat");
			return (ChoiceFormatType)((ClientObject)this).ObjectData.Properties["EditFormat"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EditFormat"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EditFormat", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldChoice(ClientRuntimeContext context, ObjectPath objectPath)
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
		if ((text = peekedName) != null && text == "EditFormat")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EditFormat"] = reader.ReadEnum<ChoiceFormatType>();
		}
		return flag;
	}
}
