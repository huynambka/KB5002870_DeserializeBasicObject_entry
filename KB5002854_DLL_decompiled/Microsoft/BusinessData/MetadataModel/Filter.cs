using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel;

[ScriptType("SP.BusinessData.Filter", ServerTypeId = "{ea36af83-3d6a-4ae3-9eb1-4ed8e85eb176}")]
public sealed class Filter : ClientObject
{
	[Remote]
	public string DefaultDisplayName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultDisplayName");
			return (string)((ClientObject)this).ObjectData.Properties["DefaultDisplayName"];
		}
	}

	[Remote]
	public string FilterField
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FilterField");
			return (string)((ClientObject)this).ObjectData.Properties["FilterField"];
		}
	}

	[Remote]
	public string FilterType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FilterType");
			return (string)((ClientObject)this).ObjectData.Properties["FilterType"];
		}
	}

	[Remote]
	public string LocalizedDisplayName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LocalizedDisplayName");
			return (string)((ClientObject)this).ObjectData.Properties["LocalizedDisplayName"];
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
	}

	[Remote]
	public int ValueCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ValueCount");
			return (int)((ClientObject)this).ObjectData.Properties["ValueCount"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Filter(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "DefaultDisplayName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultDisplayName"] = reader.ReadString();
			break;
		case "FilterField":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FilterField"] = reader.ReadString();
			break;
		case "FilterType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FilterType"] = reader.ReadString();
			break;
		case "LocalizedDisplayName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LocalizedDisplayName"] = reader.ReadString();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "ValueCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ValueCount"] = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
