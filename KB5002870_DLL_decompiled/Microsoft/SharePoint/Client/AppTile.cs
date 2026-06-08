using System;
using System.ComponentModel;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppTile", ServerTypeId = "{c84b5b09-0ab8-43f0-8a01-6a7a2ec4c7b9}")]
public class AppTile : ClientObject
{
	[Remote]
	public Guid AppId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppId");
			return (Guid)((ClientObject)this).ObjectData.Properties["AppId"];
		}
	}

	[Remote]
	public string AppPrincipalId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppPrincipalId");
			return (string)((ClientObject)this).ObjectData.Properties["AppPrincipalId"];
		}
	}

	[Remote]
	public AppSource AppSource
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppSource");
			return (AppSource)((ClientObject)this).ObjectData.Properties["AppSource"];
		}
	}

	[Remote]
	public AppStatus AppStatus
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppStatus");
			return (AppStatus)((ClientObject)this).ObjectData.Properties["AppStatus"];
		}
	}

	[Remote]
	public AppType AppType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppType");
			return (AppType)((ClientObject)this).ObjectData.Properties["AppType"];
		}
	}

	[Remote]
	public string AssetId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AssetId");
			return (string)((ClientObject)this).ObjectData.Properties["AssetId"];
		}
	}

	[Remote]
	public ListTemplateType BaseTemplate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaseTemplate");
			return (ListTemplateType)((ClientObject)this).ObjectData.Properties["BaseTemplate"];
		}
	}

	[Remote]
	public int ChildCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ChildCount");
			return (int)((ClientObject)this).ObjectData.Properties["ChildCount"];
		}
	}

	[Remote]
	public string ContentMarket
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContentMarket");
			return (string)((ClientObject)this).ObjectData.Properties["ContentMarket"];
		}
	}

	[Remote]
	public string CustomSettingsUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CustomSettingsUrl");
			return (string)((ClientObject)this).ObjectData.Properties["CustomSettingsUrl"];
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
	public bool IsCorporateCatalogSite
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsCorporateCatalogSite");
			return (bool)((ClientObject)this).ObjectData.Properties["IsCorporateCatalogSite"];
		}
	}

	[Remote]
	public string LastModified
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastModified");
			return (string)((ClientObject)this).ObjectData.Properties["LastModified"];
		}
	}

	[Remote]
	public DateTime LastModifiedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastModifiedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastModifiedDate"];
		}
	}

	[Remote]
	public Guid ProductId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProductId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ProductId"];
		}
	}

	[Remote]
	public string Target
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Target");
			return (string)((ClientObject)this).ObjectData.Properties["Target"];
		}
	}

	[Remote]
	public string Thumbnail
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Thumbnail");
			return (string)((ClientObject)this).ObjectData.Properties["Thumbnail"];
		}
	}

	[Remote]
	public string Title
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Title");
			return (string)((ClientObject)this).ObjectData.Properties["Title"];
		}
	}

	[Remote]
	public string Version
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Version");
			return (string)((ClientObject)this).ObjectData.Properties["Version"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AppTile(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AppId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppId"] = reader.ReadGuid();
			break;
		case "AppPrincipalId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppPrincipalId"] = reader.ReadString();
			break;
		case "AppSource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppSource"] = reader.ReadEnum<AppSource>();
			break;
		case "AppStatus":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppStatus"] = reader.ReadEnum<AppStatus>();
			break;
		case "AppType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppType"] = reader.ReadEnum<AppType>();
			break;
		case "AssetId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AssetId"] = reader.ReadString();
			break;
		case "BaseTemplate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaseTemplate"] = reader.ReadEnum<ListTemplateType>();
			break;
		case "ChildCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ChildCount"] = reader.ReadInt32();
			break;
		case "ContentMarket":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContentMarket"] = reader.ReadString();
			break;
		case "CustomSettingsUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CustomSettingsUrl"] = reader.ReadString();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "IsCorporateCatalogSite":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsCorporateCatalogSite"] = reader.ReadBoolean();
			break;
		case "LastModified":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastModified"] = reader.ReadString();
			break;
		case "LastModifiedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastModifiedDate"] = reader.ReadDateTime();
			break;
		case "ProductId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProductId"] = reader.ReadGuid();
			break;
		case "Target":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Target"] = reader.ReadString();
			break;
		case "Thumbnail":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Thumbnail"] = reader.ReadString();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "Version":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Version"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
