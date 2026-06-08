using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldUrl", ServerTypeId = "{b1ae9217-e0b0-4e34-9604-bd2462647ee9}")]
public class FieldUrl : Field
{
	[Remote]
	public UrlFieldFormatType DisplayFormat
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisplayFormat");
			return (UrlFieldFormatType)((ClientObject)this).ObjectData.Properties["DisplayFormat"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DisplayFormat"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DisplayFormat", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldUrl(ClientRuntimeContext context, ObjectPath objectPath)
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
		if ((text = peekedName) != null && text == "DisplayFormat")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisplayFormat"] = reader.ReadEnum<UrlFieldFormatType>();
		}
		return flag;
	}
}
