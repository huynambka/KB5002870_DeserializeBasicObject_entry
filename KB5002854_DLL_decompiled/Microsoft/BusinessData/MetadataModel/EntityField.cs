using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel;

[ScriptType("SP.BusinessData.EntityField", ServerTypeId = "{2ea29bd5-5a5e-407c-a956-ba7babc6dcc7}")]
public sealed class EntityField : ClientObject
{
	[Remote]
	public bool ContainsLocalizedDisplayName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContainsLocalizedDisplayName");
			return (bool)((ClientObject)this).ObjectData.Properties["ContainsLocalizedDisplayName"];
		}
	}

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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public EntityField(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "ContainsLocalizedDisplayName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContainsLocalizedDisplayName"] = reader.ReadBoolean();
			break;
		case "DefaultDisplayName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultDisplayName"] = reader.ReadString();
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
		}
		return flag;
	}
}
