using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.InformationRightsManagementSettings", ServerTypeId = "{dc0556de-b544-4702-b2dc-9886ac31b25f}")]
public sealed class InformationRightsManagementSettings : ClientObject
{
	[Remote]
	public bool AllowPrint
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowPrint");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowPrint"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowPrint"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowPrint", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowScript"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowScript", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowWriteCopy"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowWriteCopy", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DisableDocumentBrowserView"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DisableDocumentBrowserView", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DocumentAccessExpireDays"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DocumentAccessExpireDays", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DocumentLibraryProtectionExpireDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DocumentLibraryProtectionExpireDate", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableDocumentAccessExpire"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableDocumentAccessExpire", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableDocumentBrowserPublishingView"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableDocumentBrowserPublishingView", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableGroupProtection"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableGroupProtection", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableLicenseCacheExpire"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableLicenseCacheExpire", (object)value));
			}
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
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["GroupName"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "GroupName", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LicenseCacheExpireDays"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LicenseCacheExpireDays", (object)value));
			}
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
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PolicyDescription"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PolicyDescription", (object)value));
			}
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
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PolicyTitle"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PolicyTitle", (object)value));
			}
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
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TemplateId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TemplateId", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public InformationRightsManagementSettings(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "TemplateId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TemplateId"] = reader.ReadString();
			break;
		}
		return flag;
	}

	[Remote]
	public void Reset()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Reset", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
	}
}
