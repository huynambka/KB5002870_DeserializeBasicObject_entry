using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldText", ServerTypeId = "{47cba3a7-3327-4fa1-ac10-73a7a182fe05}")]
public class FieldText : Field
{
	[Remote]
	public int MaxLength
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MaxLength");
			return (int)((ClientObject)this).ObjectData.Properties["MaxLength"];
		}
		set
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value < 1)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
				if (value > 255)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["MaxLength"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MaxLength", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldText(ClientRuntimeContext context, ObjectPath objectPath)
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
		if ((text = peekedName) != null && text == "MaxLength")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MaxLength"] = reader.ReadInt32();
		}
		return flag;
	}
}
