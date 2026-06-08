using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.LookupNumber", ServerTypeId = "{3d9ab7cd-e571-4c22-abc6-78aa17fb4816}")]
public class LookupNumber : LookupEntry
{
	[Remote]
	public decimal Value
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Value");
			return (decimal)((ClientObject)this).ObjectData.Properties["Value"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Value"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Value", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public LookupNumber(ClientRuntimeContext context, ObjectPath objectPath)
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
		if ((text = peekedName) != null && text == "Value")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Value"] = reader.ReadDecimal();
		}
		return flag;
	}
}
