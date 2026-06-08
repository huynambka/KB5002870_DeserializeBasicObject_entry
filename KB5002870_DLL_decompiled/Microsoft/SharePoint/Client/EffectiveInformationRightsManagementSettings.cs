using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.EffectiveInformationRightsManagementSettings", ServerTypeId = "{7763bd9a-b98e-491d-82a8-252cbf76c64e}")]
public sealed class EffectiveInformationRightsManagementSettings : ClientObject
{
	[Remote]
	public bool AllowPrint
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowPrint");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowPrint"];
		}
	}

	[Remote]
	public bool AllowScript
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowScript");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowScript"];
		}
	}

	[Remote]
	public bool AllowWriteCopy
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowWriteCopy");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowWriteCopy"];
		}
	}

	[Remote]
	public bool DisableDocumentBrowserView
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisableDocumentBrowserView");
			return (bool)((ClientObject)this).ObjectData.Properties["DisableDocumentBrowserView"];
		}
	}

	[Remote]
	public int DocumentAccessExpireDays
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DocumentAccessExpireDays");
			return (int)((ClientObject)this).ObjectData.Properties["DocumentAccessExpireDays"];
		}
	}

	[Remote]
	public DateTime DocumentLibraryProtectionExpireDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DocumentLibraryProtectionExpireDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["DocumentLibraryProtectionExpireDate"];
		}
	}

	[Remote]
	public bool EnableDocumentAccessExpire
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableDocumentAccessExpire");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableDocumentAccessExpire"];
		}
	}

	[Remote]
	public bool EnableDocumentBrowserPublishingView
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableDocumentBrowserPublishingView");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableDocumentBrowserPublishingView"];
		}
	}

	[Remote]
	public bool EnableGroupProtection
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableGroupProtection");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableGroupProtection"];
		}
	}

	[Remote]
	public bool EnableLicenseCacheExpire
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableLicenseCacheExpire");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableLicenseCacheExpire"];
		}
	}

	[Remote]
	public string GroupName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GroupName");
			return (string)((ClientObject)this).ObjectData.Properties["GroupName"];
		}
	}

	[Remote]
	public bool IrmEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IrmEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["IrmEnabled"];
		}
	}

	[Remote]
	public int LicenseCacheExpireDays
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LicenseCacheExpireDays");
			return (int)((ClientObject)this).ObjectData.Properties["LicenseCacheExpireDays"];
		}
	}

	[Remote]
	public string PolicyDescription
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PolicyDescription");
			return (string)((ClientObject)this).ObjectData.Properties["PolicyDescription"];
		}
	}

	[Remote]
	public string PolicyTitle
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PolicyTitle");
			return (string)((ClientObject)this).ObjectData.Properties["PolicyTitle"];
		}
	}

	[Remote]
	public SPEffectiveInformationRightsManagementSettingsSource SettingSource
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SettingSource");
			return (SPEffectiveInformationRightsManagementSettingsSource)((ClientObject)this).ObjectData.Properties["SettingSource"];
		}
	}

	[Remote]
	public string TemplateId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TemplateId");
			return (string)((ClientObject)this).ObjectData.Properties["TemplateId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public EffectiveInformationRightsManagementSettings(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AllowPrint":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowPrint"] = reader.ReadBoolean();
			break;
		case "AllowScript":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowScript"] = reader.ReadBoolean();
			break;
		case "AllowWriteCopy":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowWriteCopy"] = reader.ReadBoolean();
			break;
		case "DisableDocumentBrowserView":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisableDocumentBrowserView"] = reader.ReadBoolean();
			break;
		case "DocumentAccessExpireDays":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DocumentAccessExpireDays"] = reader.ReadInt32();
			break;
		case "DocumentLibraryProtectionExpireDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DocumentLibraryProtectionExpireDate"] = reader.ReadDateTime();
			break;
		case "EnableDocumentAccessExpire":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableDocumentAccessExpire"] = reader.ReadBoolean();
			break;
		case "EnableDocumentBrowserPublishingView":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableDocumentBrowserPublishingView"] = reader.ReadBoolean();
			break;
		case "EnableGroupProtection":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableGroupProtection"] = reader.ReadBoolean();
			break;
		case "EnableLicenseCacheExpire":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableLicenseCacheExpire"] = reader.ReadBoolean();
			break;
		case "GroupName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GroupName"] = reader.ReadString();
			break;
		case "IrmEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IrmEnabled"] = reader.ReadBoolean();
			break;
		case "LicenseCacheExpireDays":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LicenseCacheExpireDays"] = reader.ReadInt32();
			break;
		case "PolicyDescription":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PolicyDescription"] = reader.ReadString();
			break;
		case "PolicyTitle":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PolicyTitle"] = reader.ReadString();
			break;
		case "SettingSource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SettingSource"] = reader.ReadEnum<SPEffectiveInformationRightsManagementSettingsSource>();
			break;
		case "TemplateId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TemplateId"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
