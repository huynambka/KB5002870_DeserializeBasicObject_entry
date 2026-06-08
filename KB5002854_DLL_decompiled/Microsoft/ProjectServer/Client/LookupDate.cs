using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.LookupDate", ServerTypeId = "{000a23b2-3bc1-4ca4-8dd6-165bbd9b256c}")]
public class LookupDate : LookupEntry
{
	[Remote]
	public DateTime Value
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Value");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Value"];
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
	public LookupDate(ClientRuntimeContext context, ObjectPath objectPath)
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
			((ClientObject)this).ObjectData.Properties["Value"] = reader.ReadDateTime();
		}
		return flag;
	}
}
