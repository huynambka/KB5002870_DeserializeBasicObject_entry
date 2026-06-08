using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Change", ServerTypeId = "{c717121b-f82f-4afb-a2b7-25f67522120f}")]
public class Change : ClientObject
{
	[Remote]
	public ChangeToken ChangeToken
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ChangeToken");
			return (ChangeToken)((ClientObject)this).ObjectData.Properties["ChangeToken"];
		}
	}

	[Remote]
	public ChangeType ChangeType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ChangeType");
			return (ChangeType)((ClientObject)this).ObjectData.Properties["ChangeType"];
		}
	}

	[Remote]
	public string RelativeTime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RelativeTime");
			return (string)((ClientObject)this).ObjectData.Properties["RelativeTime"];
		}
	}

	[Remote]
	public Guid SiteId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SiteId");
			return (Guid)((ClientObject)this).ObjectData.Properties["SiteId"];
		}
	}

	[Remote]
	public DateTime Time
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Time");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Time"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Change(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ChangeToken":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ChangeToken"] = reader.Read<ChangeToken>();
			break;
		case "ChangeType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ChangeType"] = reader.ReadEnum<ChangeType>();
			break;
		case "RelativeTime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RelativeTime"] = reader.ReadString();
			break;
		case "SiteId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SiteId"] = reader.ReadGuid();
			break;
		case "Time":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Time"] = reader.ReadDateTime();
			break;
		}
		return flag;
	}
}
