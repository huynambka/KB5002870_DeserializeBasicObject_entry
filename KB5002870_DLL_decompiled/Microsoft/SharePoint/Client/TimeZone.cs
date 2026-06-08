using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.TimeZone", ServerTypeId = "{5519d02c-ce37-4b91-b61d-a1cefe0fc85e}")]
public class TimeZone : ClientObject
{
	[Remote]
	public string Description
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Description");
			return (string)((ClientObject)this).ObjectData.Properties["Description"];
		}
	}

	[Remote]
	public int Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (int)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public TimeZoneInformation Information
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Information");
			return (TimeZoneInformation)((ClientObject)this).ObjectData.Properties["Information"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public TimeZone(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadInt32();
			break;
		case "Information":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Information"] = reader.Read<TimeZoneInformation>();
			break;
		}
		return flag;
	}

	[Remote]
	public ClientResult<DateTime> LocalTimeToUTC(DateTime date)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "LocalTimeToUTC", new object[1] { date });
		context.AddQuery(val);
		ClientResult<DateTime> val2 = new ClientResult<DateTime>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<DateTime> UTCToLocalTime(DateTime date)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UTCToLocalTime", new object[1] { date });
		context.AddQuery(val);
		ClientResult<DateTime> val2 = new ClientResult<DateTime>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
