using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.LookupDuration", ServerTypeId = "{33a4abd4-cea1-4c09-9347-3760045f124d}")]
public class LookupDuration : LookupEntry
{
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

	[Remote]
	public TimeSpan ValueTimeSpan
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ValueTimeSpan");
			return (TimeSpan)((ClientObject)this).ObjectData.Properties["ValueTimeSpan"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ValueTimeSpan"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ValueTimeSpan", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public LookupDuration(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Value":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Value"] = reader.ReadString();
			break;
		case "ValueTimeSpan":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ValueTimeSpan"] = reader.ReadTimeSpan();
			break;
		}
		return flag;
	}
}
