using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Feature", ServerTypeId = "{4e46b28c-e27f-4964-a8d4-fc25658d86d1}")]
public sealed class Feature : ClientObject
{
	[Remote]
	public Guid DefinitionId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefinitionId");
			return (Guid)((ClientObject)this).ObjectData.Properties["DefinitionId"];
		}
	}

	[Remote]
	public string DisplayName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisplayName");
			return (string)((ClientObject)this).ObjectData.Properties["DisplayName"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Feature(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "DefinitionId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefinitionId"] = reader.ReadGuid();
			break;
		case "DisplayName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisplayName"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
