using System;
using System.ComponentModel;
using System.IO;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListTemplate", ServerTypeId = "{d772ecd1-daa3-4cb1-9ea1-feea1e383fb2}")]
public class ListTemplate : ClientObject
{
	[Remote]
	public bool AllowsFolderCreation
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowsFolderCreation");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowsFolderCreation"];
		}
	}

	[Remote]
	public BaseType BaseType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaseType");
			return (BaseType)((ClientObject)this).ObjectData.Properties["BaseType"];
		}
	}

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
	public Guid FeatureId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FeatureId");
			return (Guid)((ClientObject)this).ObjectData.Properties["FeatureId"];
		}
	}

	[Remote]
	public bool Hidden
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Hidden");
			return (bool)((ClientObject)this).ObjectData.Properties["Hidden"];
		}
	}

	[Remote]
	public string ImageUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ImageUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ImageUrl"];
		}
	}

	[Remote]
	public string InternalName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("InternalName");
			return (string)((ClientObject)this).ObjectData.Properties["InternalName"];
		}
	}

	[Remote]
	public bool IsCustomTemplate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsCustomTemplate");
			return (bool)((ClientObject)this).ObjectData.Properties["IsCustomTemplate"];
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
	public bool OnQuickLaunch
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OnQuickLaunch");
			return (bool)((ClientObject)this).ObjectData.Properties["OnQuickLaunch"];
		}
	}

	[Remote]
	public int ListTemplateTypeKind
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListTemplateTypeKind");
			return (int)((ClientObject)this).ObjectData.Properties["ListTemplateTypeKind"];
		}
	}

	[Remote]
	public bool Unique
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Unique");
			return (bool)((ClientObject)this).ObjectData.Properties["Unique"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ListTemplate(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AllowsFolderCreation":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowsFolderCreation"] = reader.ReadBoolean();
			break;
		case "BaseType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaseType"] = reader.ReadEnum<BaseType>();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "FeatureId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FeatureId"] = reader.ReadGuid();
			break;
		case "Hidden":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Hidden"] = reader.ReadBoolean();
			break;
		case "ImageUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ImageUrl"] = reader.ReadString();
			break;
		case "InternalName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["InternalName"] = reader.ReadString();
			break;
		case "IsCustomTemplate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsCustomTemplate"] = reader.ReadBoolean();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "OnQuickLaunch":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OnQuickLaunch"] = reader.ReadBoolean();
			break;
		case "ListTemplateTypeKind":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListTemplateTypeKind"] = reader.ReadInt32();
			break;
		case "Unique":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Unique"] = reader.ReadBoolean();
			break;
		}
		return flag;
	}

	[Remote]
	public ClientResult<Stream> GetGlobalSchemaXml()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetGlobalSchemaXml", (object[])null);
		context.AddQuery(val);
		ClientResult<Stream> val2 = new ClientResult<Stream>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
