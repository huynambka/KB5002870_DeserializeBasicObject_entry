using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Microsoft.SharePoint.Client.Workflow;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.List", ServerTypeId = "{d89f0b18-614e-4b4a-bac0-fd6142b55448}")]
public class List : SecurableObject
{
	[Remote]
	public bool AllowContentTypes
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowContentTypes");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowContentTypes"];
		}
	}

	[Remote]
	public bool AllowDeletion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowDeletion");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowDeletion"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowDeletion"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowDeletion", (object)value));
			}
		}
	}

	[Remote]
	public int BaseTemplate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaseTemplate");
			return (int)((ClientObject)this).ObjectData.Properties["BaseTemplate"];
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
	public BrowserFileHandling BrowserFileHandling
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BrowserFileHandling");
			return (BrowserFileHandling)((ClientObject)this).ObjectData.Properties["BrowserFileHandling"];
		}
	}

	[Remote]
	public ContentTypeCollection ContentTypes
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ContentTypeCollection contentTypeCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ContentTypes", out var value))
			{
				contentTypeCollection = (ContentTypeCollection)value;
			}
			else
			{
				contentTypeCollection = new ContentTypeCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ContentTypes"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ContentTypes"] = contentTypeCollection;
			}
			return contentTypeCollection;
		}
	}

	[Remote]
	public bool ContentTypesEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContentTypesEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["ContentTypesEnabled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ContentTypesEnabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ContentTypesEnabled", (object)value));
			}
		}
	}

	[Remote]
	public bool CrawlNonDefaultViews
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CrawlNonDefaultViews");
			return (bool)((ClientObject)this).ObjectData.Properties["CrawlNonDefaultViews"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CrawlNonDefaultViews"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CrawlNonDefaultViews", (object)value));
			}
		}
	}

	[Remote]
	public CreatablesInfo CreatablesInfo
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			CreatablesInfo creatablesInfo;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CreatablesInfo", out var value))
			{
				creatablesInfo = (CreatablesInfo)value;
			}
			else
			{
				creatablesInfo = new CreatablesInfo(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CreatablesInfo"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CreatablesInfo"] = creatablesInfo;
			}
			return creatablesInfo;
		}
	}

	[Remote]
	public DateTime Created
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Created");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Created"];
		}
	}

	[Remote]
	public ChangeToken CurrentChangeToken
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CurrentChangeToken");
			return (ChangeToken)((ClientObject)this).ObjectData.Properties["CurrentChangeToken"];
		}
	}

	[Remote]
	public CustomActionElementCollection CustomActionElements
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CustomActionElements");
			return (CustomActionElementCollection)((ClientObject)this).ObjectData.Properties["CustomActionElements"];
		}
	}

	[Remote]
	public ListDataSource DataSource
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DataSource");
			return (ListDataSource)((ClientObject)this).ObjectData.Properties["DataSource"];
		}
	}

	[Remote]
	public Guid DefaultContentApprovalWorkflowId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultContentApprovalWorkflowId");
			return (Guid)((ClientObject)this).ObjectData.Properties["DefaultContentApprovalWorkflowId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultContentApprovalWorkflowId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultContentApprovalWorkflowId", (object)value));
			}
		}
	}

	[Remote]
	public string DefaultDisplayFormUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultDisplayFormUrl");
			return (string)((ClientObject)this).ObjectData.Properties["DefaultDisplayFormUrl"];
		}
		set
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length == 0)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["DefaultDisplayFormUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultDisplayFormUrl", (object)value));
			}
		}
	}

	[Remote]
	public string DefaultEditFormUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultEditFormUrl");
			return (string)((ClientObject)this).ObjectData.Properties["DefaultEditFormUrl"];
		}
		set
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length == 0)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["DefaultEditFormUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultEditFormUrl", (object)value));
			}
		}
	}

	[Remote]
	public bool DefaultItemOpenUseListSetting
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultItemOpenUseListSetting");
			return (bool)((ClientObject)this).ObjectData.Properties["DefaultItemOpenUseListSetting"];
		}
	}

	[Remote]
	public string DefaultNewFormUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultNewFormUrl");
			return (string)((ClientObject)this).ObjectData.Properties["DefaultNewFormUrl"];
		}
		set
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length == 0)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["DefaultNewFormUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultNewFormUrl", (object)value));
			}
		}
	}

	[Remote]
	public View DefaultView
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			View view;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("DefaultView", out var value))
			{
				view = (View)value;
			}
			else
			{
				view = new View(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "DefaultView"));
				((ClientObject)this).ObjectData.ClientObjectProperties["DefaultView"] = view;
			}
			return view;
		}
	}

	[Remote]
	public ResourcePath DefaultViewPath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultViewPath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["DefaultViewPath"];
		}
	}

	[Remote]
	public string DefaultViewUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultViewUrl");
			return (string)((ClientObject)this).ObjectData.Properties["DefaultViewUrl"];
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
		set
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value == null)
			{
				throw ClientUtility.CreateArgumentNullException("value");
			}
			((ClientObject)this).ObjectData.Properties["Description"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Description", (object)value));
			}
		}
	}

	[Remote]
	public UserResource DescriptionResource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			UserResource userResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("DescriptionResource", out var value))
			{
				userResource = (UserResource)value;
			}
			else
			{
				userResource = new UserResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "DescriptionResource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["DescriptionResource"] = userResource;
			}
			return userResource;
		}
	}

	[Remote]
	public string Direction
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Direction");
			return (string)((ClientObject)this).ObjectData.Properties["Direction"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Direction"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Direction", (object)value));
			}
		}
	}

	[Remote]
	public string DocumentTemplateUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DocumentTemplateUrl");
			return (string)((ClientObject)this).ObjectData.Properties["DocumentTemplateUrl"];
		}
		set
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value != null && value.Length == 0)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
				if (value != null && (!value.StartsWith("/", StringComparison.Ordinal) || !Uri.TryCreate(value, UriKind.Relative, out var _)))
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["DocumentTemplateUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DocumentTemplateUrl", (object)value));
			}
		}
	}

	[Remote]
	public DraftVisibilityType DraftVersionVisibility
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DraftVersionVisibility");
			return (DraftVisibilityType)((ClientObject)this).ObjectData.Properties["DraftVersionVisibility"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DraftVersionVisibility"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DraftVersionVisibility", (object)value));
			}
		}
	}

	[Remote]
	public BasePermissions EffectiveBasePermissions
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EffectiveBasePermissions");
			return (BasePermissions)((ClientObject)this).ObjectData.Properties["EffectiveBasePermissions"];
		}
	}

	[Remote]
	public BasePermissions EffectiveBasePermissionsForUI
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EffectiveBasePermissionsForUI");
			return (BasePermissions)((ClientObject)this).ObjectData.Properties["EffectiveBasePermissionsForUI"];
		}
	}

	[Remote]
	public bool EnableAssignToEmail
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableAssignToEmail");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableAssignToEmail"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableAssignToEmail"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableAssignToEmail", (object)value));
			}
		}
	}

	[Remote]
	public bool EnableAttachments
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableAttachments");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableAttachments"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableAttachments"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableAttachments", (object)value));
			}
		}
	}

	[Remote]
	public bool EnableFolderCreation
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableFolderCreation");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableFolderCreation"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableFolderCreation"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableFolderCreation", (object)value));
			}
		}
	}

	[Remote]
	public bool EnableMinorVersions
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableMinorVersions");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableMinorVersions"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableMinorVersions"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableMinorVersions", (object)value));
			}
		}
	}

	[Remote]
	public bool EnableModeration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableModeration");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableModeration"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableModeration"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableModeration", (object)value));
			}
		}
	}

	[Remote]
	public bool EnableVersioning
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableVersioning");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableVersioning"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableVersioning"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableVersioning", (object)value));
			}
		}
	}

	[Remote]
	public string EntityTypeName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EntityTypeName");
			return (string)((ClientObject)this).ObjectData.Properties["EntityTypeName"];
		}
	}

	[Remote]
	public EventReceiverDefinitionCollection EventReceivers
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EventReceiverDefinitionCollection eventReceiverDefinitionCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("EventReceivers", out var value))
			{
				eventReceiverDefinitionCollection = (EventReceiverDefinitionCollection)value;
			}
			else
			{
				eventReceiverDefinitionCollection = new EventReceiverDefinitionCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "EventReceivers"));
				((ClientObject)this).ObjectData.ClientObjectProperties["EventReceivers"] = eventReceiverDefinitionCollection;
			}
			return eventReceiverDefinitionCollection;
		}
	}

	[Remote]
	public bool ExcludeFromOfflineClient
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExcludeFromOfflineClient");
			return (bool)((ClientObject)this).ObjectData.Properties["ExcludeFromOfflineClient"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ExcludeFromOfflineClient"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ExcludeFromOfflineClient", (object)value));
			}
		}
	}

	[Remote]
	public bool ExemptFromBlockDownloadOfNonViewableFiles
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExemptFromBlockDownloadOfNonViewableFiles");
			return (bool)((ClientObject)this).ObjectData.Properties["ExemptFromBlockDownloadOfNonViewableFiles"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ExemptFromBlockDownloadOfNonViewableFiles"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ExemptFromBlockDownloadOfNonViewableFiles", (object)value));
			}
		}
	}

	[Remote]
	public FieldCollection Fields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FieldCollection fieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Fields", out var value))
			{
				fieldCollection = (FieldCollection)value;
			}
			else
			{
				fieldCollection = new FieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Fields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Fields"] = fieldCollection;
			}
			return fieldCollection;
		}
	}

	[Remote]
	public bool FileSavePostProcessingEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FileSavePostProcessingEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["FileSavePostProcessingEnabled"];
		}
	}

	[Remote]
	public bool ForceCheckout
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ForceCheckout");
			return (bool)((ClientObject)this).ObjectData.Properties["ForceCheckout"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ForceCheckout"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ForceCheckout", (object)value));
			}
		}
	}

	[Remote]
	public FormCollection Forms
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FormCollection formCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Forms", out var value))
			{
				formCollection = (FormCollection)value;
			}
			else
			{
				formCollection = new FormCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Forms"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Forms"] = formCollection;
			}
			return formCollection;
		}
	}

	[Remote]
	public bool HasExternalDataSource
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasExternalDataSource");
			return (bool)((ClientObject)this).ObjectData.Properties["HasExternalDataSource"];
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Hidden"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Hidden", (object)value));
			}
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public ResourcePath ImagePath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ImagePath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["ImagePath"];
		}
		set
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.DecodedUrl != null && value.DecodedUrl.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["ImagePath"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ImagePath", (object)value));
			}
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
		set
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["ImageUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ImageUrl", (object)value));
			}
		}
	}

	[Remote]
	public InformationRightsManagementSettings InformationRightsManagementSettings
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			InformationRightsManagementSettings informationRightsManagementSettings;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("InformationRightsManagementSettings", out var value))
			{
				informationRightsManagementSettings = (InformationRightsManagementSettings)value;
			}
			else
			{
				informationRightsManagementSettings = new InformationRightsManagementSettings(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "InformationRightsManagementSettings"));
				((ClientObject)this).ObjectData.ClientObjectProperties["InformationRightsManagementSettings"] = informationRightsManagementSettings;
			}
			return informationRightsManagementSettings;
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IrmEnabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IrmEnabled", (object)value));
			}
		}
	}

	[Remote]
	public bool IrmExpire
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IrmExpire");
			return (bool)((ClientObject)this).ObjectData.Properties["IrmExpire"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IrmExpire"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IrmExpire", (object)value));
			}
		}
	}

	[Remote]
	public bool IrmReject
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IrmReject");
			return (bool)((ClientObject)this).ObjectData.Properties["IrmReject"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IrmReject"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IrmReject", (object)value));
			}
		}
	}

	[Remote]
	public bool IsApplicationList
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsApplicationList");
			return (bool)((ClientObject)this).ObjectData.Properties["IsApplicationList"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsApplicationList"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsApplicationList", (object)value));
			}
		}
	}

	[Remote]
	public bool IsCatalog
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsCatalog");
			return (bool)((ClientObject)this).ObjectData.Properties["IsCatalog"];
		}
	}

	[Remote]
	public bool IsEnterpriseGalleryLibrary
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsEnterpriseGalleryLibrary");
			return (bool)((ClientObject)this).ObjectData.Properties["IsEnterpriseGalleryLibrary"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsEnterpriseGalleryLibrary"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsEnterpriseGalleryLibrary", (object)value));
			}
		}
	}

	[Remote]
	public bool IsPrivate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsPrivate");
			return (bool)((ClientObject)this).ObjectData.Properties["IsPrivate"];
		}
	}

	[Remote]
	public bool IsSiteAssetsLibrary
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSiteAssetsLibrary");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSiteAssetsLibrary"];
		}
	}

	[Remote]
	public bool IsSystemList
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsSystemList");
			return (bool)((ClientObject)this).ObjectData.Properties["IsSystemList"];
		}
	}

	[Remote]
	public int ItemCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ItemCount");
			return (int)((ClientObject)this).ObjectData.Properties["ItemCount"];
		}
	}

	[Remote]
	public DateTime LastItemDeletedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastItemDeletedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastItemDeletedDate"];
		}
	}

	[Remote]
	public DateTime LastItemModifiedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastItemModifiedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastItemModifiedDate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LastItemModifiedDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LastItemModifiedDate", (object)value));
			}
		}
	}

	[Remote]
	public DateTime LastItemUserModifiedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastItemUserModifiedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastItemUserModifiedDate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LastItemUserModifiedDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LastItemUserModifiedDate", (object)value));
			}
		}
	}

	[Remote]
	public ListExperience ListExperienceOptions
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListExperienceOptions");
			return (ListExperience)((ClientObject)this).ObjectData.Properties["ListExperienceOptions"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ListExperienceOptions"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ListExperienceOptions", (object)value));
			}
		}
	}

	[Remote]
	public string ListItemEntityTypeFullName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListItemEntityTypeFullName");
			return (string)((ClientObject)this).ObjectData.Properties["ListItemEntityTypeFullName"];
		}
	}

	[Remote]
	public int MajorVersionLimit
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MajorVersionLimit");
			return (int)((ClientObject)this).ObjectData.Properties["MajorVersionLimit"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MajorVersionLimit"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MajorVersionLimit", (object)value));
			}
		}
	}

	[Remote]
	public int MajorWithMinorVersionsLimit
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MajorWithMinorVersionsLimit");
			return (int)((ClientObject)this).ObjectData.Properties["MajorWithMinorVersionsLimit"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MajorWithMinorVersionsLimit"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MajorWithMinorVersionsLimit", (object)value));
			}
		}
	}

	[Remote]
	public bool MultipleDataList
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MultipleDataList");
			return (bool)((ClientObject)this).ObjectData.Properties["MultipleDataList"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MultipleDataList"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MultipleDataList", (object)value));
			}
		}
	}

	[Remote]
	public bool NoCrawl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NoCrawl");
			return (bool)((ClientObject)this).ObjectData.Properties["NoCrawl"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NoCrawl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NoCrawl", (object)value));
			}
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OnQuickLaunch"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OnQuickLaunch", (object)value));
			}
		}
	}

	[Remote]
	public ListPageRenderType PageRenderType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PageRenderType");
			return (ListPageRenderType)((ClientObject)this).ObjectData.Properties["PageRenderType"];
		}
	}

	[Remote]
	public Web ParentWeb
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Web web;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ParentWeb", out var value))
			{
				web = (Web)value;
			}
			else
			{
				web = new Web(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ParentWeb"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ParentWeb"] = web;
			}
			return web;
		}
	}

	[Remote]
	public ResourcePath ParentWebPath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ParentWebPath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["ParentWebPath"];
		}
	}

	[Remote]
	public string ParentWebUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ParentWebUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ParentWebUrl"];
		}
	}

	[Remote]
	public bool ParserDisabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ParserDisabled");
			return (bool)((ClientObject)this).ObjectData.Properties["ParserDisabled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ParserDisabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ParserDisabled", (object)value));
			}
		}
	}

	[Remote]
	public int ReadSecurity
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReadSecurity");
			return (int)((ClientObject)this).ObjectData.Properties["ReadSecurity"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ReadSecurity"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ReadSecurity", (object)value));
			}
		}
	}

	[Remote]
	public Folder RootFolder
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Folder folder;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("RootFolder", out var value))
			{
				folder = (Folder)value;
			}
			else
			{
				folder = new Folder(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "RootFolder"));
				((ClientObject)this).ObjectData.ClientObjectProperties["RootFolder"] = folder;
			}
			return folder;
		}
	}

	[Remote]
	public string SchemaXml
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SchemaXml");
			return (string)((ClientObject)this).ObjectData.Properties["SchemaXml"];
		}
	}

	[Remote]
	public bool ServerTemplateCanCreateFolders
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerTemplateCanCreateFolders");
			return (bool)((ClientObject)this).ObjectData.Properties["ServerTemplateCanCreateFolders"];
		}
	}

	[Remote]
	public Guid TemplateFeatureId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TemplateFeatureId");
			return (Guid)((ClientObject)this).ObjectData.Properties["TemplateFeatureId"];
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
		set
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["Title"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Title", (object)value));
			}
		}
	}

	[Remote]
	public UserResource TitleResource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			UserResource userResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TitleResource", out var value))
			{
				userResource = (UserResource)value;
			}
			else
			{
				userResource = new UserResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TitleResource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TitleResource"] = userResource;
			}
			return userResource;
		}
	}

	[Remote]
	public UserCustomActionCollection UserCustomActions
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			UserCustomActionCollection userCustomActionCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("UserCustomActions", out var value))
			{
				userCustomActionCollection = (UserCustomActionCollection)value;
			}
			else
			{
				userCustomActionCollection = new UserCustomActionCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "UserCustomActions"));
				((ClientObject)this).ObjectData.ClientObjectProperties["UserCustomActions"] = userCustomActionCollection;
			}
			return userCustomActionCollection;
		}
	}

	[Remote]
	public string ValidationFormula
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ValidationFormula");
			return (string)((ClientObject)this).ObjectData.Properties["ValidationFormula"];
		}
		set
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length > 1023)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["ValidationFormula"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ValidationFormula", (object)value));
			}
		}
	}

	[Remote]
	public string ValidationMessage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ValidationMessage");
			return (string)((ClientObject)this).ObjectData.Properties["ValidationMessage"];
		}
		set
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length > 1024)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["ValidationMessage"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ValidationMessage", (object)value));
			}
		}
	}

	[Remote]
	public ViewCollection Views
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ViewCollection viewCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Views", out var value))
			{
				viewCollection = (ViewCollection)value;
			}
			else
			{
				viewCollection = new ViewCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Views"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Views"] = viewCollection;
			}
			return viewCollection;
		}
	}

	[Remote]
	public WorkflowAssociationCollection WorkflowAssociations
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			WorkflowAssociationCollection workflowAssociationCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("WorkflowAssociations", out var value))
			{
				workflowAssociationCollection = (WorkflowAssociationCollection)value;
			}
			else
			{
				workflowAssociationCollection = new WorkflowAssociationCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "WorkflowAssociations"));
				((ClientObject)this).ObjectData.ClientObjectProperties["WorkflowAssociations"] = workflowAssociationCollection;
			}
			return workflowAssociationCollection;
		}
	}

	[Remote]
	public int WriteSecurity
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WriteSecurity");
			return (int)((ClientObject)this).ObjectData.Properties["WriteSecurity"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["WriteSecurity"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "WriteSecurity", (object)value));
			}
		}
	}

	internal void InitFromCreationInformation(ListCreationInformation creation)
	{
		if (creation != null)
		{
			((ClientObject)this).ObjectData.Properties["Description"] = creation.Description;
			((ClientObject)this).ObjectData.Properties["TemplateFeatureId"] = creation.TemplateFeatureId;
			((ClientObject)this).ObjectData.Properties["Title"] = creation.Title;
		}
	}

	public ListItem GetItemById(string id)
	{
		return GetItemByStringId(id);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public List(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AllowContentTypes":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowContentTypes"] = reader.ReadBoolean();
			break;
		case "AllowDeletion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowDeletion"] = reader.ReadBoolean();
			break;
		case "BaseTemplate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaseTemplate"] = reader.ReadInt32();
			break;
		case "BaseType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaseType"] = reader.ReadEnum<BaseType>();
			break;
		case "BrowserFileHandling":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BrowserFileHandling"] = reader.ReadEnum<BrowserFileHandling>();
			break;
		case "ContentTypes":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ContentTypes", (object)ContentTypes, reader);
			((ClientObject)ContentTypes).FromJson(reader);
			break;
		case "ContentTypesEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContentTypesEnabled"] = reader.ReadBoolean();
			break;
		case "CrawlNonDefaultViews":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CrawlNonDefaultViews"] = reader.ReadBoolean();
			break;
		case "CreatablesInfo":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CreatablesInfo", (object)CreatablesInfo, reader);
			((ClientObject)CreatablesInfo).FromJson(reader);
			break;
		case "Created":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Created"] = reader.ReadDateTime();
			break;
		case "CurrentChangeToken":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CurrentChangeToken"] = reader.Read<ChangeToken>();
			break;
		case "CustomActionElements":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CustomActionElements"] = reader.Read<CustomActionElementCollection>();
			break;
		case "DataSource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DataSource"] = reader.Read<ListDataSource>();
			break;
		case "DefaultContentApprovalWorkflowId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultContentApprovalWorkflowId"] = reader.ReadGuid();
			break;
		case "DefaultDisplayFormUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultDisplayFormUrl"] = reader.ReadString();
			break;
		case "DefaultEditFormUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultEditFormUrl"] = reader.ReadString();
			break;
		case "DefaultItemOpenUseListSetting":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultItemOpenUseListSetting"] = reader.ReadBoolean();
			break;
		case "DefaultNewFormUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultNewFormUrl"] = reader.ReadString();
			break;
		case "DefaultView":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("DefaultView", (object)DefaultView, reader);
			((ClientObject)DefaultView).FromJson(reader);
			break;
		case "DefaultViewPath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultViewPath"] = reader.Read<ResourcePath>();
			break;
		case "DefaultViewUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultViewUrl"] = reader.ReadString();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Description"] = reader.ReadString();
			break;
		case "DescriptionResource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("DescriptionResource", (object)DescriptionResource, reader);
			((ClientObject)DescriptionResource).FromJson(reader);
			break;
		case "Direction":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Direction"] = reader.ReadString();
			break;
		case "DocumentTemplateUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DocumentTemplateUrl"] = reader.ReadString();
			break;
		case "DraftVersionVisibility":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DraftVersionVisibility"] = reader.ReadEnum<DraftVisibilityType>();
			break;
		case "EffectiveBasePermissions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EffectiveBasePermissions"] = reader.Read<BasePermissions>();
			break;
		case "EffectiveBasePermissionsForUI":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EffectiveBasePermissionsForUI"] = reader.Read<BasePermissions>();
			break;
		case "EnableAssignToEmail":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableAssignToEmail"] = reader.ReadBoolean();
			break;
		case "EnableAttachments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableAttachments"] = reader.ReadBoolean();
			break;
		case "EnableFolderCreation":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableFolderCreation"] = reader.ReadBoolean();
			break;
		case "EnableMinorVersions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableMinorVersions"] = reader.ReadBoolean();
			break;
		case "EnableModeration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableModeration"] = reader.ReadBoolean();
			break;
		case "EnableVersioning":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableVersioning"] = reader.ReadBoolean();
			break;
		case "EntityTypeName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EntityTypeName"] = reader.ReadString();
			break;
		case "EventReceivers":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("EventReceivers", (object)EventReceivers, reader);
			((ClientObject)EventReceivers).FromJson(reader);
			break;
		case "ExcludeFromOfflineClient":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExcludeFromOfflineClient"] = reader.ReadBoolean();
			break;
		case "ExemptFromBlockDownloadOfNonViewableFiles":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExemptFromBlockDownloadOfNonViewableFiles"] = reader.ReadBoolean();
			break;
		case "Fields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Fields", (object)Fields, reader);
			((ClientObject)Fields).FromJson(reader);
			break;
		case "FileSavePostProcessingEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FileSavePostProcessingEnabled"] = reader.ReadBoolean();
			break;
		case "ForceCheckout":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ForceCheckout"] = reader.ReadBoolean();
			break;
		case "Forms":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Forms", (object)Forms, reader);
			((ClientObject)Forms).FromJson(reader);
			break;
		case "HasExternalDataSource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasExternalDataSource"] = reader.ReadBoolean();
			break;
		case "Hidden":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Hidden"] = reader.ReadBoolean();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "ImagePath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ImagePath"] = reader.Read<ResourcePath>();
			break;
		case "ImageUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ImageUrl"] = reader.ReadString();
			break;
		case "InformationRightsManagementSettings":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("InformationRightsManagementSettings", (object)InformationRightsManagementSettings, reader);
			((ClientObject)InformationRightsManagementSettings).FromJson(reader);
			break;
		case "IrmEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IrmEnabled"] = reader.ReadBoolean();
			break;
		case "IrmExpire":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IrmExpire"] = reader.ReadBoolean();
			break;
		case "IrmReject":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IrmReject"] = reader.ReadBoolean();
			break;
		case "IsApplicationList":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsApplicationList"] = reader.ReadBoolean();
			break;
		case "IsCatalog":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsCatalog"] = reader.ReadBoolean();
			break;
		case "IsEnterpriseGalleryLibrary":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsEnterpriseGalleryLibrary"] = reader.ReadBoolean();
			break;
		case "IsPrivate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsPrivate"] = reader.ReadBoolean();
			break;
		case "IsSiteAssetsLibrary":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSiteAssetsLibrary"] = reader.ReadBoolean();
			break;
		case "IsSystemList":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsSystemList"] = reader.ReadBoolean();
			break;
		case "ItemCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ItemCount"] = reader.ReadInt32();
			break;
		case "LastItemDeletedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastItemDeletedDate"] = reader.ReadDateTime();
			break;
		case "LastItemModifiedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastItemModifiedDate"] = reader.ReadDateTime();
			break;
		case "LastItemUserModifiedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastItemUserModifiedDate"] = reader.ReadDateTime();
			break;
		case "ListExperienceOptions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListExperienceOptions"] = reader.ReadEnum<ListExperience>();
			break;
		case "ListItemEntityTypeFullName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListItemEntityTypeFullName"] = reader.ReadString();
			break;
		case "MajorVersionLimit":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MajorVersionLimit"] = reader.ReadInt32();
			break;
		case "MajorWithMinorVersionsLimit":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MajorWithMinorVersionsLimit"] = reader.ReadInt32();
			break;
		case "MultipleDataList":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MultipleDataList"] = reader.ReadBoolean();
			break;
		case "NoCrawl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NoCrawl"] = reader.ReadBoolean();
			break;
		case "OnQuickLaunch":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OnQuickLaunch"] = reader.ReadBoolean();
			break;
		case "PageRenderType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PageRenderType"] = reader.ReadEnum<ListPageRenderType>();
			break;
		case "ParentWeb":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ParentWeb", (object)ParentWeb, reader);
			((ClientObject)ParentWeb).FromJson(reader);
			break;
		case "ParentWebPath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ParentWebPath"] = reader.Read<ResourcePath>();
			break;
		case "ParentWebUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ParentWebUrl"] = reader.ReadString();
			break;
		case "ParserDisabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ParserDisabled"] = reader.ReadBoolean();
			break;
		case "ReadSecurity":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReadSecurity"] = reader.ReadInt32();
			break;
		case "RootFolder":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("RootFolder", (object)RootFolder, reader);
			((ClientObject)RootFolder).FromJson(reader);
			break;
		case "SchemaXml":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SchemaXml"] = reader.ReadString();
			break;
		case "ServerTemplateCanCreateFolders":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerTemplateCanCreateFolders"] = reader.ReadBoolean();
			break;
		case "TemplateFeatureId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TemplateFeatureId"] = reader.ReadGuid();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "TitleResource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TitleResource", (object)TitleResource, reader);
			((ClientObject)TitleResource).FromJson(reader);
			break;
		case "UserCustomActions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("UserCustomActions", (object)UserCustomActions, reader);
			((ClientObject)UserCustomActions).FromJson(reader);
			break;
		case "ValidationFormula":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ValidationFormula"] = reader.ReadString();
			break;
		case "ValidationMessage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ValidationMessage"] = reader.ReadString();
			break;
		case "Views":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Views", (object)Views, reader);
			((ClientObject)Views).FromJson(reader);
			break;
		case "WorkflowAssociations":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("WorkflowAssociations", (object)WorkflowAssociations, reader);
			((ClientObject)WorkflowAssociations).FromJson(reader);
			break;
		case "WriteSecurity":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WriteSecurity"] = reader.ReadInt32();
			break;
		}
		return flag;
	}

	[Remote]
	public ClientResult<string> GetSpecialFolderUrl(SpecialFolderType type, bool bForceCreate, Guid existingFolderGuid)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetSpecialFolderUrl", new object[3] { type, bForceCreate, existingFolderGuid });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> GetWebDavUrl(string sourceUrl)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetWebDavUrl", new object[1] { sourceUrl });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public CheckedOutFileCollection GetCheckedOutFiles()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new CheckedOutFileCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetCheckedOutFiles", (object[])null));
	}

	[Remote]
	public ClientResult<BasePermissions> GetUserEffectivePermissions(string userName)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && userName == null)
		{
			throw ClientUtility.CreateArgumentNullException("userName");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetUserEffectivePermissions", new object[1] { userName });
		context.AddQuery(val);
		ClientResult<BasePermissions> val2 = new ClientResult<BasePermissions>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ListBloomFilter GetBloomFilter(int startItemId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ListBloomFilter(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetBloomFilter", new object[1] { startItemId }));
	}

	[Remote]
	public ListBloomFilter GetBloomFilterWithCustomFields(int listItemStartingID, IList<string> internalFieldNames)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ListBloomFilter(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetBloomFilterWithCustomFields", new object[2] { listItemStartingID, internalFieldNames }));
	}

	[Remote]
	public ClientResult<string> SaveAsNewView(string oldName, string newName, bool privateView, string uri)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SaveAsNewView", new object[4] { oldName, newName, privateView, uri });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public View CreateMappedView(AppViewCreationInfo appViewCreationInfo, VisualizationAppTarget visualizationTarget)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new View(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "CreateMappedView", new object[2] { appViewCreationInfo, visualizationTarget }));
	}

	[Remote]
	public VisualizationAppSynchronizationResult ValidateAppName(string appDisplayName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new VisualizationAppSynchronizationResult(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "ValidateAppName", new object[1] { appDisplayName }));
	}

	[Remote]
	public View PublishMappedView(Guid appId, VisualizationAppTarget visualizationTarget)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new View(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "PublishMappedView", new object[2] { appId, visualizationTarget }));
	}

	[Remote]
	public View UnpublishMappedView(Guid appId, VisualizationAppTarget visualizationTarget)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new View(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "UnpublishMappedView", new object[2] { appId, visualizationTarget }));
	}

	[Remote]
	public VisualizationAppSynchronizationResult GetMappedApp(Guid appId, VisualizationAppTarget visualizationAppTarget)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new VisualizationAppSynchronizationResult(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetMappedApp", new object[2] { appId, visualizationAppTarget }));
	}

	[Remote]
	public VisualizationAppSynchronizationResult GetMappedApps(VisualizationAppTarget visualizationAppTarget)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new VisualizationAppSynchronizationResult(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetMappedApps", new object[1] { visualizationAppTarget }));
	}

	[Remote]
	public FlowSynchronizationResult SyncFlowTemplates(string category)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new FlowSynchronizationResult(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "SyncFlowTemplates", new object[1] { category }));
	}

	[Remote]
	public FlowSynchronizationResult SyncFlowInstances()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new FlowSynchronizationResult(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "SyncFlowInstances", (object[])null));
	}

	[Remote]
	public FlowSynchronizationResult SyncFlowInstance(Guid flowID)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new FlowSynchronizationResult(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "SyncFlowInstance", new object[1] { flowID }));
	}

	[Remote]
	public FlowSynchronizationResult SyncFlowCallbackUrl(string flowId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new FlowSynchronizationResult(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "SyncFlowCallbackUrl", new object[1] { flowId }));
	}

	[Remote]
	public ClientResult<string> CreateDocumentAndGetEditLink(string fileName, string folderPath, int documentTemplateType, string templateUrl)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateDocumentAndGetEditLink", new object[4] { fileName, folderPath, documentTemplateType, templateUrl });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> CreateDocumentWithDefaultName(string folderPath, string extension)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateDocumentWithDefaultName", new object[2] { folderPath, extension });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ListItem CreateDocument(string fileName, Folder targetFolder, DocumentTemplateType templateType)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "CreateDocument", new object[3] { fileName, targetFolder, templateType }));
	}

	[Remote]
	public ListItem CreateDocumentFromTemplateStream(string fileName, Folder targetFolder, string extension, Stream templateStream)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "CreateDocumentFromTemplateStream", new object[4] { fileName, targetFolder, extension, templateStream }));
	}

	[Remote]
	public ListItem CreateDocumentFromTemplateBytes(string fileName, Folder targetFolder, byte[] templateBytes, string extension)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "CreateDocumentFromTemplateBytes", new object[4] { fileName, targetFolder, templateBytes, extension }));
	}

	[Remote]
	public ListItem CreateDocumentFromTemplate(string fileName, Folder targetFolder, string templateUrl)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "CreateDocumentFromTemplate", new object[3] { fileName, targetFolder, templateUrl }));
	}

	[Remote]
	public ListItem CreateDocumentFromTemplateUsingPath(ResourcePath filePath, Folder targetFolder, ResourcePath templatePath)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "CreateDocumentFromTemplateUsingPath", new object[3] { filePath, targetFolder, templatePath }));
	}

	[Remote]
	public void SaveAsTemplate(string strFileName, string strName, string strDescription, bool bSaveData)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SaveAsTemplate", new object[4] { strFileName, strName, strDescription, bSaveData });
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<int> ReserveListItemId()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ReserveListItemId", (object[])null);
		context.AddQuery(val);
		ClientResult<int> val2 = new ClientResult<int>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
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

	[Remote]
	public View GetView(Guid viewGuid)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, View> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetView", out var value))
		{
			dictionary = (Dictionary<Guid, View>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, View>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetView"] = dictionary;
		}
		View value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(viewGuid, out value2))
		{
			return value2;
		}
		value2 = new View(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetView", new object[1] { viewGuid }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[viewGuid] = value2;
		}
		return value2;
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}

	[Remote]
	public ClientResult<Guid> Recycle()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Recycle", (object[])null);
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		((ClientObject)this).RemoveFromParentCollection();
		return val2;
	}

	[Remote]
	public ChangeCollection GetChanges(ChangeQuery query)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && query == null)
		{
			throw ClientUtility.CreateArgumentNullException("query");
		}
		return new ChangeCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetChanges", new object[1] { query }));
	}

	[Remote]
	public ClientResult<string> RenderExtendedListFormData(int itemId, string formId, int mode, RenderListFormDataOptions options, int cutoffVersion)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && formId == null)
		{
			throw ClientUtility.CreateArgumentNullException("formId");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RenderExtendedListFormData", new object[5] { itemId, formId, mode, options, cutoffVersion });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> RenderListFormData(int itemId, string formId, int mode)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && formId == null)
		{
			throw ClientUtility.CreateArgumentNullException("formId");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RenderListFormData", new object[3] { itemId, formId, mode });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> RenderListData(string viewXml)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && viewXml == null)
		{
			throw ClientUtility.CreateArgumentNullException("viewXml");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RenderListData", new object[1] { viewXml });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<Stream> GetListDataAsStream(ClientRuntimeContext context, string listFullUrl, RenderListDataParameters parameters, RenderListDataOverrideParameters overrideParameters)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient && parameters == null)
		{
			throw ClientUtility.CreateArgumentNullException("parameters");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{d89f0b18-614e-4b4a-bac0-fd6142b55448}", "GetListDataAsStream", new object[3] { listFullUrl, parameters, overrideParameters });
		context.AddQuery(val);
		ClientResult<Stream> val2 = new ClientResult<Stream>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<Stream> RenderListDataAsStream(RenderListDataParameters parameters, RenderListDataOverrideParameters overrideParameters)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && parameters == null)
		{
			throw ClientUtility.CreateArgumentNullException("parameters");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RenderListDataAsStream", new object[2] { parameters, overrideParameters });
		context.AddQuery(val);
		ClientResult<Stream> val2 = new ClientResult<Stream>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<Stream> RenderListFilterData(RenderListFilterDataParameters parameters)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RenderListFilterData", new object[1] { parameters });
		context.AddQuery(val);
		ClientResult<Stream> val2 = new ClientResult<Stream>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<Stream> RenderListContextMenuData(RenderListContextMenuDataParameters parameters)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RenderListContextMenuData", new object[1] { parameters });
		context.AddQuery(val);
		ClientResult<Stream> val2 = new ClientResult<Stream>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ListItemCollection GetItems(CamlQuery query)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (query == null)
			{
				throw ClientUtility.CreateArgumentNullException("query");
			}
			if (query != null && query.FolderServerRelativeUrl != null && (!query.FolderServerRelativeUrl.StartsWith("/", StringComparison.Ordinal) || !Uri.TryCreate(query.FolderServerRelativeUrl, UriKind.Relative, out var _)))
			{
				throw ClientUtility.CreateArgumentException("query.FolderServerRelativeUrl");
			}
		}
		return new ListItemCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetItems", new object[1] { query }));
	}

	[Remote]
	public ListItem GetItemById(int id)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<int, ListItem> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetItemById", out var value))
		{
			dictionary = (Dictionary<int, ListItem>)value;
		}
		else
		{
			dictionary = new Dictionary<int, ListItem>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetItemById"] = dictionary;
		}
		ListItem value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetItemById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}

	[Remote]
	internal ListItem GetItemByStringId(string sId)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (sId == null)
			{
				throw ClientUtility.CreateArgumentNullException("sId");
			}
			if (sId != null && sId.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("sId");
			}
		}
		Dictionary<string, ListItem> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetItemByStringId", out var value))
		{
			dictionary = (Dictionary<string, ListItem>)value;
		}
		else
		{
			dictionary = new Dictionary<string, ListItem>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetItemByStringId"] = dictionary;
		}
		ListItem value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(sId, out value2))
		{
			return value2;
		}
		value2 = new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetItemByStringId", new object[1] { sId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[sId] = value2;
		}
		return value2;
	}

	[Remote]
	public void SetExemptFromBlockDownloadOfNonViewableFiles(bool value)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetExemptFromBlockDownloadOfNonViewableFiles", new object[1] { value });
		context.AddQuery(val);
	}

	[Remote]
	public ListItem GetItemByUniqueId(Guid uniqueId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<Guid, ListItem> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetItemByUniqueId", out var value))
		{
			dictionary = (Dictionary<Guid, ListItem>)value;
		}
		else
		{
			dictionary = new Dictionary<Guid, ListItem>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetItemByUniqueId"] = dictionary;
		}
		ListItem value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(uniqueId, out value2))
		{
			return value2;
		}
		value2 = new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetItemByUniqueId", new object[1] { uniqueId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[uniqueId] = value2;
		}
		return value2;
	}

	[Remote]
	public RelatedFieldCollection GetRelatedFields()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new RelatedFieldCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetRelatedFields", (object[])null));
	}

	[Remote]
	public ListItem AddItem(ListItemCreationInformation parameters)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && parameters != null && parameters.LeafName != null && parameters.LeafName.Length > 128)
		{
			throw ClientUtility.CreateArgumentException("parameters.LeafName");
		}
		ListItem listItem = new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddItem", new object[1] { parameters }));
		listItem.InitFromCreationInformation(parameters);
		return listItem;
	}

	[Remote]
	public ListItem AddItemUsingPath(ListItemCreationInformationUsingPath parameters)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ListItem listItem = new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddItemUsingPath", new object[1] { parameters }));
		listItem.InitFromCreationInformationUsingPath(parameters);
		return listItem;
	}
}
