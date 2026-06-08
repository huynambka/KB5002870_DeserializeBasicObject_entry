using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Client.Utilities;
using Microsoft.SharePoint.Client.Workflow;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Web", ServerTypeId = "{a489add2-5d3a-4de8-9445-49259462dceb}")]
public class Web : SecurableObject
{
	[Remote]
	public AlertCollection Alerts
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			AlertCollection alertCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Alerts", out var value))
			{
				alertCollection = (AlertCollection)value;
			}
			else
			{
				alertCollection = new AlertCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Alerts"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Alerts"] = alertCollection;
			}
			return alertCollection;
		}
	}

	[Remote]
	public bool AllowAutomaticASPXPageIndexing
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowAutomaticASPXPageIndexing");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowAutomaticASPXPageIndexing"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowAutomaticASPXPageIndexing"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowAutomaticASPXPageIndexing", (object)value));
			}
		}
	}

	[Remote]
	public bool AllowCreateDeclarativeWorkflowForCurrentUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowCreateDeclarativeWorkflowForCurrentUser");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowCreateDeclarativeWorkflowForCurrentUser"];
		}
	}

	[Remote]
	public bool AllowDesignerForCurrentUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowDesignerForCurrentUser");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowDesignerForCurrentUser"];
		}
	}

	[Remote]
	public bool AllowMasterPageEditingForCurrentUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowMasterPageEditingForCurrentUser");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowMasterPageEditingForCurrentUser"];
		}
	}

	[Remote]
	public bool AllowRevertFromTemplateForCurrentUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowRevertFromTemplateForCurrentUser");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowRevertFromTemplateForCurrentUser"];
		}
	}

	[Remote]
	public bool AllowRssFeeds
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowRssFeeds");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowRssFeeds"];
		}
	}

	[Remote]
	public bool AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser"];
		}
	}

	[Remote]
	public bool AllowSavePublishDeclarativeWorkflowForCurrentUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowSavePublishDeclarativeWorkflowForCurrentUser");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowSavePublishDeclarativeWorkflowForCurrentUser"];
		}
	}

	[Remote]
	public PropertyValues AllProperties
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PropertyValues propertyValues;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("AllProperties", out var value))
			{
				propertyValues = (PropertyValues)value;
			}
			else
			{
				propertyValues = new PropertyValues(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "AllProperties"));
				((ClientObject)this).ObjectData.ClientObjectProperties["AllProperties"] = propertyValues;
			}
			return propertyValues;
		}
	}

	[Remote]
	public string AlternateCssUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AlternateCssUrl");
			return (string)((ClientObject)this).ObjectData.Properties["AlternateCssUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AlternateCssUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AlternateCssUrl", (object)value));
			}
		}
	}

	[Remote]
	public Guid AppInstanceId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AppInstanceId");
			return (Guid)((ClientObject)this).ObjectData.Properties["AppInstanceId"];
		}
	}

	[Remote]
	public AppTileCollection AppTiles
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			AppTileCollection appTileCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("AppTiles", out var value))
			{
				appTileCollection = (AppTileCollection)value;
			}
			else
			{
				appTileCollection = new AppTileCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "AppTiles"));
				((ClientObject)this).ObjectData.ClientObjectProperties["AppTiles"] = appTileCollection;
			}
			return appTileCollection;
		}
	}

	[Remote]
	public Group AssociatedMemberGroup
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Group obj;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("AssociatedMemberGroup", out var value))
			{
				obj = (Group)value;
			}
			else
			{
				obj = new Group(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "AssociatedMemberGroup"));
				((ClientObject)this).ObjectData.ClientObjectProperties["AssociatedMemberGroup"] = obj;
			}
			return obj;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["AssociatedMemberGroup"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AssociatedMemberGroup", (object)value));
			}
		}
	}

	[Remote]
	public Group AssociatedOwnerGroup
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Group obj;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("AssociatedOwnerGroup", out var value))
			{
				obj = (Group)value;
			}
			else
			{
				obj = new Group(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "AssociatedOwnerGroup"));
				((ClientObject)this).ObjectData.ClientObjectProperties["AssociatedOwnerGroup"] = obj;
			}
			return obj;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["AssociatedOwnerGroup"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AssociatedOwnerGroup", (object)value));
			}
		}
	}

	[Remote]
	public Group AssociatedVisitorGroup
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Group obj;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("AssociatedVisitorGroup", out var value))
			{
				obj = (Group)value;
			}
			else
			{
				obj = new Group(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "AssociatedVisitorGroup"));
				((ClientObject)this).ObjectData.ClientObjectProperties["AssociatedVisitorGroup"] = obj;
			}
			return obj;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["AssociatedVisitorGroup"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AssociatedVisitorGroup", (object)value));
			}
		}
	}

	[Remote]
	public User Author
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Author", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Author"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Author"] = user;
			}
			return user;
		}
	}

	[Remote]
	public ContentTypeCollection AvailableContentTypes
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ContentTypeCollection contentTypeCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("AvailableContentTypes", out var value))
			{
				contentTypeCollection = (ContentTypeCollection)value;
			}
			else
			{
				contentTypeCollection = new ContentTypeCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "AvailableContentTypes"));
				((ClientObject)this).ObjectData.ClientObjectProperties["AvailableContentTypes"] = contentTypeCollection;
			}
			return contentTypeCollection;
		}
	}

	[Remote]
	public FieldCollection AvailableFields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FieldCollection fieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("AvailableFields", out var value))
			{
				fieldCollection = (FieldCollection)value;
			}
			else
			{
				fieldCollection = new FieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "AvailableFields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["AvailableFields"] = fieldCollection;
			}
			return fieldCollection;
		}
	}

	[Remote]
	public bool CommentsOnSitePagesDisabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CommentsOnSitePagesDisabled");
			return (bool)((ClientObject)this).ObjectData.Properties["CommentsOnSitePagesDisabled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CommentsOnSitePagesDisabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CommentsOnSitePagesDisabled", (object)value));
			}
		}
	}

	[Remote]
	public short Configuration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Configuration");
			return (short)((ClientObject)this).ObjectData.Properties["Configuration"];
		}
	}

	[Remote]
	public bool ContainsConfidentialInfo
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContainsConfidentialInfo");
			return (bool)((ClientObject)this).ObjectData.Properties["ContainsConfidentialInfo"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ContainsConfidentialInfo"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ContainsConfidentialInfo", (object)value));
			}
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
	public User CurrentUser
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CurrentUser", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CurrentUser"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CurrentUser"] = user;
			}
			return user;
		}
	}

	[Remote]
	public string CustomMasterUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CustomMasterUrl");
			return (string)((ClientObject)this).ObjectData.Properties["CustomMasterUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CustomMasterUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CustomMasterUrl", (object)value));
			}
		}
	}

	[Remote]
	public SPDataLeakagePreventionStatusInfo DataLeakagePreventionStatusInfo
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			SPDataLeakagePreventionStatusInfo sPDataLeakagePreventionStatusInfo;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("DataLeakagePreventionStatusInfo", out var value))
			{
				sPDataLeakagePreventionStatusInfo = (SPDataLeakagePreventionStatusInfo)value;
			}
			else
			{
				sPDataLeakagePreventionStatusInfo = new SPDataLeakagePreventionStatusInfo(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "DataLeakagePreventionStatusInfo"));
				((ClientObject)this).ObjectData.ClientObjectProperties["DataLeakagePreventionStatusInfo"] = sPDataLeakagePreventionStatusInfo;
			}
			return sPDataLeakagePreventionStatusInfo;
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
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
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
	public string DesignerDownloadUrlForCurrentUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DesignerDownloadUrlForCurrentUser");
			return (string)((ClientObject)this).ObjectData.Properties["DesignerDownloadUrlForCurrentUser"];
		}
	}

	[Remote]
	public Guid DesignPackageId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DesignPackageId");
			return (Guid)((ClientObject)this).ObjectData.Properties["DesignPackageId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DesignPackageId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DesignPackageId", (object)value));
			}
		}
	}

	[Remote]
	public bool DisableAppViews
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisableAppViews");
			return (bool)((ClientObject)this).ObjectData.Properties["DisableAppViews"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DisableAppViews"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DisableAppViews", (object)value));
			}
		}
	}

	[Remote]
	public bool DisableFlows
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisableFlows");
			return (bool)((ClientObject)this).ObjectData.Properties["DisableFlows"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DisableFlows"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DisableFlows", (object)value));
			}
		}
	}

	[Remote]
	public bool DocumentLibraryCalloutOfficeWebAppPreviewersDisabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DocumentLibraryCalloutOfficeWebAppPreviewersDisabled");
			return (bool)((ClientObject)this).ObjectData.Properties["DocumentLibraryCalloutOfficeWebAppPreviewersDisabled"];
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
	public bool EnableMinimalDownload
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnableMinimalDownload");
			return (bool)((ClientObject)this).ObjectData.Properties["EnableMinimalDownload"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EnableMinimalDownload"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EnableMinimalDownload", (object)value));
			}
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
	public FeatureCollection Features
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FeatureCollection featureCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Features", out var value))
			{
				featureCollection = (FeatureCollection)value;
			}
			else
			{
				featureCollection = new FeatureCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Features"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Features"] = featureCollection;
			}
			return featureCollection;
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
	public FolderCollection Folders
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			FolderCollection folderCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Folders", out var value))
			{
				folderCollection = (FolderCollection)value;
			}
			else
			{
				folderCollection = new FolderCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Folders"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Folders"] = folderCollection;
			}
			return folderCollection;
		}
	}

	[Remote]
	public SPVariantThemeType HeaderEmphasis
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HeaderEmphasis");
			return (SPVariantThemeType)((ClientObject)this).ObjectData.Properties["HeaderEmphasis"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["HeaderEmphasis"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "HeaderEmphasis", (object)value));
			}
		}
	}

	[Remote]
	public bool HorizontalQuickLaunch
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HorizontalQuickLaunch");
			return (bool)((ClientObject)this).ObjectData.Properties["HorizontalQuickLaunch"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["HorizontalQuickLaunch"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "HorizontalQuickLaunch", (object)value));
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
	public bool IsMultilingual
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsMultilingual");
			return (bool)((ClientObject)this).ObjectData.Properties["IsMultilingual"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsMultilingual"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsMultilingual", (object)value));
			}
		}
	}

	[Remote]
	public uint Language
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Language");
			return (uint)((ClientObject)this).ObjectData.Properties["Language"];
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
	}

	[Remote]
	public DateTime LastItemUserModifiedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastItemUserModifiedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastItemUserModifiedDate"];
		}
	}

	[Remote]
	public ListCollection Lists
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ListCollection listCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Lists", out var value))
			{
				listCollection = (ListCollection)value;
			}
			else
			{
				listCollection = new ListCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Lists"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Lists"] = listCollection;
			}
			return listCollection;
		}
	}

	[Remote]
	public ListTemplateCollection ListTemplates
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ListTemplateCollection listTemplateCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ListTemplates", out var value))
			{
				listTemplateCollection = (ListTemplateCollection)value;
			}
			else
			{
				listTemplateCollection = new ListTemplateCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ListTemplates"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ListTemplates"] = listTemplateCollection;
			}
			return listTemplateCollection;
		}
	}

	[Remote]
	public string MasterUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MasterUrl");
			return (string)((ClientObject)this).ObjectData.Properties["MasterUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MasterUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MasterUrl", (object)value));
			}
		}
	}

	[Remote]
	public bool MembersCanShare
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MembersCanShare");
			return (bool)((ClientObject)this).ObjectData.Properties["MembersCanShare"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MembersCanShare"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MembersCanShare", (object)value));
			}
		}
	}

	[Remote]
	public Navigation Navigation
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Navigation navigation;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Navigation", out var value))
			{
				navigation = (Navigation)value;
			}
			else
			{
				navigation = new Navigation(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Navigation"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Navigation"] = navigation;
			}
			return navigation;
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
	public bool NotificationsInOneDriveForBusinessEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NotificationsInOneDriveForBusinessEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["NotificationsInOneDriveForBusinessEnabled"];
		}
	}

	[Remote]
	public bool NotificationsInSharePointEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NotificationsInSharePointEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["NotificationsInSharePointEnabled"];
		}
	}

	[Remote]
	public bool OverwriteTranslationsOnChange
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OverwriteTranslationsOnChange");
			return (bool)((ClientObject)this).ObjectData.Properties["OverwriteTranslationsOnChange"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OverwriteTranslationsOnChange"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OverwriteTranslationsOnChange", (object)value));
			}
		}
	}

	[Remote]
	public WebInformation ParentWeb
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			WebInformation webInformation;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ParentWeb", out var value))
			{
				webInformation = (WebInformation)value;
			}
			else
			{
				webInformation = new WebInformation(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ParentWeb"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ParentWeb"] = webInformation;
			}
			return webInformation;
		}
	}

	[Remote]
	public ResourcePath ResourcePath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ResourcePath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["ResourcePath"];
		}
	}

	[Remote]
	public bool PreviewFeaturesEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PreviewFeaturesEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["PreviewFeaturesEnabled"];
		}
	}

	[Remote]
	public PushNotificationSubscriberCollection PushNotificationSubscribers
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PushNotificationSubscriberCollection pushNotificationSubscriberCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("PushNotificationSubscribers", out var value))
			{
				pushNotificationSubscriberCollection = (PushNotificationSubscriberCollection)value;
			}
			else
			{
				pushNotificationSubscriberCollection = new PushNotificationSubscriberCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "PushNotificationSubscribers"));
				((ClientObject)this).ObjectData.ClientObjectProperties["PushNotificationSubscribers"] = pushNotificationSubscriberCollection;
			}
			return pushNotificationSubscriberCollection;
		}
	}

	[Remote]
	public bool QuickLaunchEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("QuickLaunchEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["QuickLaunchEnabled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["QuickLaunchEnabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "QuickLaunchEnabled", (object)value));
			}
		}
	}

	[Remote]
	public RecycleBinItemCollection RecycleBin
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			RecycleBinItemCollection recycleBinItemCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("RecycleBin", out var value))
			{
				recycleBinItemCollection = (RecycleBinItemCollection)value;
			}
			else
			{
				recycleBinItemCollection = new RecycleBinItemCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "RecycleBin"));
				((ClientObject)this).ObjectData.ClientObjectProperties["RecycleBin"] = recycleBinItemCollection;
			}
			return recycleBinItemCollection;
		}
	}

	[Remote]
	public bool RecycleBinEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RecycleBinEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["RecycleBinEnabled"];
		}
	}

	[Remote]
	public RegionalSettings RegionalSettings
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			RegionalSettings regionalSettings;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("RegionalSettings", out var value))
			{
				regionalSettings = (RegionalSettings)value;
			}
			else
			{
				regionalSettings = new RegionalSettings(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "RegionalSettings"));
				((ClientObject)this).ObjectData.ClientObjectProperties["RegionalSettings"] = regionalSettings;
			}
			return regionalSettings;
		}
	}

	[Remote]
	public string RequestAccessEmail
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequestAccessEmail");
			return (string)((ClientObject)this).ObjectData.Properties["RequestAccessEmail"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RequestAccessEmail"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RequestAccessEmail", (object)value));
			}
		}
	}

	[Remote]
	public RoleDefinitionCollection RoleDefinitions
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			RoleDefinitionCollection roleDefinitionCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("RoleDefinitions", out var value))
			{
				roleDefinitionCollection = (RoleDefinitionCollection)value;
			}
			else
			{
				roleDefinitionCollection = new RoleDefinitionCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "RoleDefinitions"));
				((ClientObject)this).ObjectData.ClientObjectProperties["RoleDefinitions"] = roleDefinitionCollection;
			}
			return roleDefinitionCollection;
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
	public bool SaveSiteAsTemplateEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SaveSiteAsTemplateEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["SaveSiteAsTemplateEnabled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SaveSiteAsTemplateEnabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SaveSiteAsTemplateEnabled", (object)value));
			}
		}
	}

	[Remote]
	public ResourcePath ServerRelativePath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRelativePath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["ServerRelativePath"];
		}
	}

	[Remote]
	public string ServerRelativeUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRelativeUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"];
		}
		set
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value == null)
			{
				throw ClientUtility.CreateArgumentNullException("value");
			}
			((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ServerRelativeUrl", (object)value));
			}
		}
	}

	[Remote]
	public bool ShowUrlStructureForCurrentUser
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShowUrlStructureForCurrentUser");
			return (bool)((ClientObject)this).ObjectData.Properties["ShowUrlStructureForCurrentUser"];
		}
	}

	[Remote]
	public SiteCollectionCorporateCatalogAccessor SiteCollectionAppCatalog
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			SiteCollectionCorporateCatalogAccessor siteCollectionCorporateCatalogAccessor;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("SiteCollectionAppCatalog", out var value))
			{
				siteCollectionCorporateCatalogAccessor = (SiteCollectionCorporateCatalogAccessor)value;
			}
			else
			{
				siteCollectionCorporateCatalogAccessor = new SiteCollectionCorporateCatalogAccessor(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "SiteCollectionAppCatalog"));
				((ClientObject)this).ObjectData.ClientObjectProperties["SiteCollectionAppCatalog"] = siteCollectionCorporateCatalogAccessor;
			}
			return siteCollectionCorporateCatalogAccessor;
		}
	}

	[Remote]
	public GroupCollection SiteGroups
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			GroupCollection groupCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("SiteGroups", out var value))
			{
				groupCollection = (GroupCollection)value;
			}
			else
			{
				groupCollection = new GroupCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "SiteGroups"));
				((ClientObject)this).ObjectData.ClientObjectProperties["SiteGroups"] = groupCollection;
			}
			return groupCollection;
		}
	}

	[Remote]
	public string SiteLogoDescription
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SiteLogoDescription");
			return (string)((ClientObject)this).ObjectData.Properties["SiteLogoDescription"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SiteLogoDescription"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SiteLogoDescription", (object)value));
			}
		}
	}

	[Remote]
	public string SiteLogoUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SiteLogoUrl");
			return (string)((ClientObject)this).ObjectData.Properties["SiteLogoUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SiteLogoUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SiteLogoUrl", (object)value));
			}
		}
	}

	[Remote]
	public List SiteUserInfoList
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			List list;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("SiteUserInfoList", out var value))
			{
				list = (List)value;
			}
			else
			{
				list = new List(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "SiteUserInfoList"));
				((ClientObject)this).ObjectData.ClientObjectProperties["SiteUserInfoList"] = list;
			}
			return list;
		}
	}

	[Remote]
	public UserCollection SiteUsers
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			UserCollection userCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("SiteUsers", out var value))
			{
				userCollection = (UserCollection)value;
			}
			else
			{
				userCollection = new UserCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "SiteUsers"));
				((ClientObject)this).ObjectData.ClientObjectProperties["SiteUsers"] = userCollection;
			}
			return userCollection;
		}
	}

	[Remote]
	public IEnumerable<int> SupportedUILanguageIds
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SupportedUILanguageIds");
			return (IEnumerable<int>)((ClientObject)this).ObjectData.Properties["SupportedUILanguageIds"];
		}
	}

	[Remote]
	public bool SyndicationEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SyndicationEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["SyndicationEnabled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SyndicationEnabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SyndicationEnabled", (object)value));
			}
		}
	}

	[Remote]
	public TenantCorporateCatalogAccessor TenantAppCatalog
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			TenantCorporateCatalogAccessor tenantCorporateCatalogAccessor;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TenantAppCatalog", out var value))
			{
				tenantCorporateCatalogAccessor = (TenantCorporateCatalogAccessor)value;
			}
			else
			{
				tenantCorporateCatalogAccessor = new TenantCorporateCatalogAccessor(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TenantAppCatalog"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TenantAppCatalog"] = tenantCorporateCatalogAccessor;
			}
			return tenantCorporateCatalogAccessor;
		}
	}

	[Remote]
	public bool TenantTagPolicyEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TenantTagPolicyEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["TenantTagPolicyEnabled"];
		}
	}

	[Remote]
	public string ThemedCssFolderUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ThemedCssFolderUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ThemedCssFolderUrl"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ThemedCssFolderUrl"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ThemedCssFolderUrl", (object)value));
			}
		}
	}

	[Remote]
	public ThemeInfo ThemeInfo
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ThemeInfo themeInfo;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ThemeInfo", out var value))
			{
				themeInfo = (ThemeInfo)value;
			}
			else
			{
				themeInfo = new ThemeInfo(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ThemeInfo"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ThemeInfo"] = themeInfo;
			}
			return themeInfo;
		}
	}

	[Remote]
	public bool ThirdPartyMdmEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ThirdPartyMdmEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["ThirdPartyMdmEnabled"];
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
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value != null && value.Length > 255)
			{
				throw ClientUtility.CreateArgumentException("value");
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
	public bool TreeViewEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TreeViewEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["TreeViewEnabled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TreeViewEnabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TreeViewEnabled", (object)value));
			}
		}
	}

	[Remote]
	public int UIVersion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UIVersion");
			return (int)((ClientObject)this).ObjectData.Properties["UIVersion"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UIVersion"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UIVersion", (object)value));
			}
		}
	}

	[Remote]
	public bool UIVersionConfigurationEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UIVersionConfigurationEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["UIVersionConfigurationEnabled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UIVersionConfigurationEnabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UIVersionConfigurationEnabled", (object)value));
			}
		}
	}

	[Remote]
	public string Url
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Url");
			return (string)((ClientObject)this).ObjectData.Properties["Url"];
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
	public WebCollection Webs
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			WebCollection webCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Webs", out var value))
			{
				webCollection = (WebCollection)value;
			}
			else
			{
				webCollection = new WebCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Webs"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Webs"] = webCollection;
			}
			return webCollection;
		}
	}

	[Remote]
	public string WebTemplate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WebTemplate");
			return (string)((ClientObject)this).ObjectData.Properties["WebTemplate"];
		}
	}

	[Remote]
	public string WelcomePage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("WelcomePage");
			return (string)((ClientObject)this).ObjectData.Properties["WelcomePage"];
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
	public WorkflowTemplateCollection WorkflowTemplates
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			WorkflowTemplateCollection workflowTemplateCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("WorkflowTemplates", out var value))
			{
				workflowTemplateCollection = (WorkflowTemplateCollection)value;
			}
			else
			{
				workflowTemplateCollection = new WorkflowTemplateCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "WorkflowTemplates"));
				((ClientObject)this).ObjectData.ClientObjectProperties["WorkflowTemplates"] = workflowTemplateCollection;
			}
			return workflowTemplateCollection;
		}
	}

	internal void InitFromCreationInformation(WebCreationInformation creation)
	{
		if (creation != null)
		{
			((ClientObject)this).ObjectData.Properties["Description"] = creation.Description;
			((ClientObject)this).ObjectData.Properties["Title"] = creation.Title;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Web(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Alerts":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Alerts", (object)Alerts, reader);
			((ClientObject)Alerts).FromJson(reader);
			break;
		case "AllowAutomaticASPXPageIndexing":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowAutomaticASPXPageIndexing"] = reader.ReadBoolean();
			break;
		case "AllowCreateDeclarativeWorkflowForCurrentUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowCreateDeclarativeWorkflowForCurrentUser"] = reader.ReadBoolean();
			break;
		case "AllowDesignerForCurrentUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowDesignerForCurrentUser"] = reader.ReadBoolean();
			break;
		case "AllowMasterPageEditingForCurrentUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowMasterPageEditingForCurrentUser"] = reader.ReadBoolean();
			break;
		case "AllowRevertFromTemplateForCurrentUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowRevertFromTemplateForCurrentUser"] = reader.ReadBoolean();
			break;
		case "AllowRssFeeds":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowRssFeeds"] = reader.ReadBoolean();
			break;
		case "AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser"] = reader.ReadBoolean();
			break;
		case "AllowSavePublishDeclarativeWorkflowForCurrentUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowSavePublishDeclarativeWorkflowForCurrentUser"] = reader.ReadBoolean();
			break;
		case "AllProperties":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("AllProperties", (object)AllProperties, reader);
			((ClientObject)AllProperties).FromJson(reader);
			break;
		case "AlternateCssUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AlternateCssUrl"] = reader.ReadString();
			break;
		case "AppInstanceId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AppInstanceId"] = reader.ReadGuid();
			break;
		case "AppTiles":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("AppTiles", (object)AppTiles, reader);
			((ClientObject)AppTiles).FromJson(reader);
			break;
		case "AssociatedMemberGroup":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("AssociatedMemberGroup", (object)AssociatedMemberGroup, reader);
			((ClientObject)AssociatedMemberGroup).FromJson(reader);
			break;
		case "AssociatedOwnerGroup":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("AssociatedOwnerGroup", (object)AssociatedOwnerGroup, reader);
			((ClientObject)AssociatedOwnerGroup).FromJson(reader);
			break;
		case "AssociatedVisitorGroup":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("AssociatedVisitorGroup", (object)AssociatedVisitorGroup, reader);
			((ClientObject)AssociatedVisitorGroup).FromJson(reader);
			break;
		case "Author":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Author", (object)Author, reader);
			((ClientObject)Author).FromJson(reader);
			break;
		case "AvailableContentTypes":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("AvailableContentTypes", (object)AvailableContentTypes, reader);
			((ClientObject)AvailableContentTypes).FromJson(reader);
			break;
		case "AvailableFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("AvailableFields", (object)AvailableFields, reader);
			((ClientObject)AvailableFields).FromJson(reader);
			break;
		case "CommentsOnSitePagesDisabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CommentsOnSitePagesDisabled"] = reader.ReadBoolean();
			break;
		case "Configuration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Configuration"] = reader.ReadInt16();
			break;
		case "ContainsConfidentialInfo":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContainsConfidentialInfo"] = reader.ReadBoolean();
			break;
		case "ContentTypes":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ContentTypes", (object)ContentTypes, reader);
			((ClientObject)ContentTypes).FromJson(reader);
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
		case "CurrentUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CurrentUser", (object)CurrentUser, reader);
			((ClientObject)CurrentUser).FromJson(reader);
			break;
		case "CustomMasterUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CustomMasterUrl"] = reader.ReadString();
			break;
		case "DataLeakagePreventionStatusInfo":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("DataLeakagePreventionStatusInfo", (object)DataLeakagePreventionStatusInfo, reader);
			((ClientObject)DataLeakagePreventionStatusInfo).FromJson(reader);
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
		case "DesignerDownloadUrlForCurrentUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DesignerDownloadUrlForCurrentUser"] = reader.ReadString();
			break;
		case "DesignPackageId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DesignPackageId"] = reader.ReadGuid();
			break;
		case "DisableAppViews":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisableAppViews"] = reader.ReadBoolean();
			break;
		case "DisableFlows":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisableFlows"] = reader.ReadBoolean();
			break;
		case "DocumentLibraryCalloutOfficeWebAppPreviewersDisabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DocumentLibraryCalloutOfficeWebAppPreviewersDisabled"] = reader.ReadBoolean();
			break;
		case "EffectiveBasePermissions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EffectiveBasePermissions"] = reader.Read<BasePermissions>();
			break;
		case "EnableMinimalDownload":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnableMinimalDownload"] = reader.ReadBoolean();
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
		case "Features":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Features", (object)Features, reader);
			((ClientObject)Features).FromJson(reader);
			break;
		case "Fields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Fields", (object)Fields, reader);
			((ClientObject)Fields).FromJson(reader);
			break;
		case "Folders":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Folders", (object)Folders, reader);
			((ClientObject)Folders).FromJson(reader);
			break;
		case "HeaderEmphasis":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HeaderEmphasis"] = reader.ReadEnum<SPVariantThemeType>();
			break;
		case "HorizontalQuickLaunch":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HorizontalQuickLaunch"] = reader.ReadBoolean();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "IsMultilingual":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsMultilingual"] = reader.ReadBoolean();
			break;
		case "Language":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Language"] = reader.ReadUInt32();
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
		case "Lists":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Lists", (object)Lists, reader);
			((ClientObject)Lists).FromJson(reader);
			break;
		case "ListTemplates":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ListTemplates", (object)ListTemplates, reader);
			((ClientObject)ListTemplates).FromJson(reader);
			break;
		case "MasterUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MasterUrl"] = reader.ReadString();
			break;
		case "MembersCanShare":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MembersCanShare"] = reader.ReadBoolean();
			break;
		case "Navigation":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Navigation", (object)Navigation, reader);
			((ClientObject)Navigation).FromJson(reader);
			break;
		case "NoCrawl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NoCrawl"] = reader.ReadBoolean();
			break;
		case "NotificationsInOneDriveForBusinessEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NotificationsInOneDriveForBusinessEnabled"] = reader.ReadBoolean();
			break;
		case "NotificationsInSharePointEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NotificationsInSharePointEnabled"] = reader.ReadBoolean();
			break;
		case "OverwriteTranslationsOnChange":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OverwriteTranslationsOnChange"] = reader.ReadBoolean();
			break;
		case "ParentWeb":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ParentWeb", (object)ParentWeb, reader);
			((ClientObject)ParentWeb).FromJson(reader);
			break;
		case "ResourcePath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ResourcePath"] = reader.Read<ResourcePath>();
			break;
		case "PreviewFeaturesEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PreviewFeaturesEnabled"] = reader.ReadBoolean();
			break;
		case "PushNotificationSubscribers":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("PushNotificationSubscribers", (object)PushNotificationSubscribers, reader);
			((ClientObject)PushNotificationSubscribers).FromJson(reader);
			break;
		case "QuickLaunchEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["QuickLaunchEnabled"] = reader.ReadBoolean();
			break;
		case "RecycleBin":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("RecycleBin", (object)RecycleBin, reader);
			((ClientObject)RecycleBin).FromJson(reader);
			break;
		case "RecycleBinEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RecycleBinEnabled"] = reader.ReadBoolean();
			break;
		case "RegionalSettings":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("RegionalSettings", (object)RegionalSettings, reader);
			((ClientObject)RegionalSettings).FromJson(reader);
			break;
		case "RequestAccessEmail":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequestAccessEmail"] = reader.ReadString();
			break;
		case "RoleDefinitions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("RoleDefinitions", (object)RoleDefinitions, reader);
			((ClientObject)RoleDefinitions).FromJson(reader);
			break;
		case "RootFolder":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("RootFolder", (object)RootFolder, reader);
			((ClientObject)RootFolder).FromJson(reader);
			break;
		case "SaveSiteAsTemplateEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SaveSiteAsTemplateEnabled"] = reader.ReadBoolean();
			break;
		case "ServerRelativePath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativePath"] = reader.Read<ResourcePath>();
			break;
		case "ServerRelativeUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"] = reader.ReadString();
			break;
		case "ShowUrlStructureForCurrentUser":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShowUrlStructureForCurrentUser"] = reader.ReadBoolean();
			break;
		case "SiteCollectionAppCatalog":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("SiteCollectionAppCatalog", (object)SiteCollectionAppCatalog, reader);
			((ClientObject)SiteCollectionAppCatalog).FromJson(reader);
			break;
		case "SiteGroups":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("SiteGroups", (object)SiteGroups, reader);
			((ClientObject)SiteGroups).FromJson(reader);
			break;
		case "SiteLogoDescription":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SiteLogoDescription"] = reader.ReadString();
			break;
		case "SiteLogoUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SiteLogoUrl"] = reader.ReadString();
			break;
		case "SiteUserInfoList":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("SiteUserInfoList", (object)SiteUserInfoList, reader);
			((ClientObject)SiteUserInfoList).FromJson(reader);
			break;
		case "SiteUsers":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("SiteUsers", (object)SiteUsers, reader);
			((ClientObject)SiteUsers).FromJson(reader);
			break;
		case "SupportedUILanguageIds":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SupportedUILanguageIds"] = reader.ReadList<int>();
			break;
		case "SyndicationEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SyndicationEnabled"] = reader.ReadBoolean();
			break;
		case "TenantAppCatalog":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TenantAppCatalog", (object)TenantAppCatalog, reader);
			((ClientObject)TenantAppCatalog).FromJson(reader);
			break;
		case "TenantTagPolicyEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TenantTagPolicyEnabled"] = reader.ReadBoolean();
			break;
		case "ThemedCssFolderUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ThemedCssFolderUrl"] = reader.ReadString();
			break;
		case "ThemeInfo":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ThemeInfo", (object)ThemeInfo, reader);
			((ClientObject)ThemeInfo).FromJson(reader);
			break;
		case "ThirdPartyMdmEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ThirdPartyMdmEnabled"] = reader.ReadBoolean();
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
		case "TreeViewEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TreeViewEnabled"] = reader.ReadBoolean();
			break;
		case "UIVersion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UIVersion"] = reader.ReadInt32();
			break;
		case "UIVersionConfigurationEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UIVersionConfigurationEnabled"] = reader.ReadBoolean();
			break;
		case "Url":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Url"] = reader.ReadString();
			break;
		case "UserCustomActions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("UserCustomActions", (object)UserCustomActions, reader);
			((ClientObject)UserCustomActions).FromJson(reader);
			break;
		case "Webs":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Webs", (object)Webs, reader);
			((ClientObject)Webs).FromJson(reader);
			break;
		case "WebTemplate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WebTemplate"] = reader.ReadString();
			break;
		case "WelcomePage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["WelcomePage"] = reader.ReadString();
			break;
		case "WorkflowAssociations":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("WorkflowAssociations", (object)WorkflowAssociations, reader);
			((ClientObject)WorkflowAssociations).FromJson(reader);
			break;
		case "WorkflowTemplates":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("WorkflowTemplates", (object)WorkflowTemplates, reader);
			((ClientObject)WorkflowTemplates).FromJson(reader);
			break;
		}
		return flag;
	}

	[Remote]
	public ClientResult<bool> DoesUserHavePermissions(BasePermissions permissionMask)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && permissionMask == null)
		{
			throw ClientUtility.CreateArgumentNullException("permissionMask");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DoesUserHavePermissions", new object[1] { permissionMask });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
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
	public void CreateDefaultAssociatedGroups(string userLogin, string userLogin2, string groupNameSeed)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateDefaultAssociatedGroups", new object[3] { userLogin, userLogin2, groupNameSeed });
		context.AddQuery(val);
	}

	[Remote]
	public PushNotificationSubscriber RegisterPushNotificationSubscriber(Guid deviceAppInstanceId, string serviceToken)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (serviceToken == null)
			{
				throw ClientUtility.CreateArgumentNullException("serviceToken");
			}
			if (serviceToken != null && serviceToken.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("serviceToken");
			}
		}
		return new PushNotificationSubscriber(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "RegisterPushNotificationSubscriber", new object[2] { deviceAppInstanceId, serviceToken }));
	}

	[Remote]
	public void UnregisterPushNotificationSubscriber(Guid deviceAppInstanceId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UnregisterPushNotificationSubscriber", new object[1] { deviceAppInstanceId });
		context.AddQuery(val);
	}

	[Remote]
	public PushNotificationSubscriberCollection GetPushNotificationSubscribersByArgs(string customArgs)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new PushNotificationSubscriberCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetPushNotificationSubscribersByArgs", new object[1] { customArgs }));
	}

	[Remote]
	public PushNotificationSubscriberCollection GetPushNotificationSubscribersByUser(string userName)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (userName == null)
			{
				throw ClientUtility.CreateArgumentNullException("userName");
			}
			if (userName != null && userName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("userName");
			}
		}
		return new PushNotificationSubscriberCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetPushNotificationSubscribersByUser", new object[1] { userName }));
	}

	[Remote]
	public ClientResult<bool> DoesPushNotificationSubscriberExist(Guid deviceAppInstanceId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DoesPushNotificationSubscriberExist", new object[1] { deviceAppInstanceId });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public PushNotificationSubscriber GetPushNotificationSubscriber(Guid deviceAppInstanceId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new PushNotificationSubscriber(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetPushNotificationSubscriber", new object[1] { deviceAppInstanceId }));
	}

	[Remote]
	public User GetUserById(int userId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<int, User> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetUserById", out var value))
		{
			dictionary = (Dictionary<int, User>)value;
		}
		else
		{
			dictionary = new Dictionary<int, User>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetUserById"] = dictionary;
		}
		User value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(userId, out value2))
		{
			return value2;
		}
		value2 = new User(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetUserById", new object[1] { userId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[userId] = value2;
		}
		return value2;
	}

	[Remote]
	public StorageEntity GetStorageEntity(string key)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new StorageEntity(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetStorageEntity", new object[1] { key }));
	}

	[Remote]
	public void SetStorageEntity(string key, string value, string description, string comments)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetStorageEntity", new object[4] { key, value, description, comments });
		context.AddQuery(val);
	}

	[Remote]
	public void RemoveStorageEntity(string key)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RemoveStorageEntity", new object[1] { key });
		context.AddQuery(val);
	}

	[Remote]
	public static SharingResult ShareObject(ClientRuntimeContext context, string url, string peoplePickerInput, string roleValue, int groupId, bool propagateAcl, bool sendEmail, bool includeAnonymousLinkInEmail, string emailSubject, string emailBody, bool useSimplifiedRoles)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new SharingResult(context, (ObjectPath)new ObjectPathStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "ShareObject", new object[10] { url, peoplePickerInput, roleValue, groupId, propagateAcl, sendEmail, includeAnonymousLinkInEmail, emailSubject, emailBody, useSimplifiedRoles }));
	}

	[Remote]
	public static SharingResult ForwardObjectLink(ClientRuntimeContext context, string url, string peoplePickerInput, string emailSubject, string emailBody)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new SharingResult(context, (ObjectPath)new ObjectPathStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "ForwardObjectLink", new object[4] { url, peoplePickerInput, emailSubject, emailBody }));
	}

	[Remote]
	public static SharingResult UnshareObject(ClientRuntimeContext context, string url)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new SharingResult(context, (ObjectPath)new ObjectPathStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "UnshareObject", new object[1] { url }));
	}

	[Remote]
	public static ObjectSharingSettings GetObjectSharingSettings(ClientRuntimeContext context, string objectUrl, int groupId, bool useSimplifiedRoles)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ObjectSharingSettings(context, (ObjectPath)new ObjectPathStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "GetObjectSharingSettings", new object[3] { objectUrl, groupId, useSimplifiedRoles }));
	}

	[Remote]
	public static ClientResult<string> CreateAnonymousLink(ClientRuntimeContext context, string url, bool isEditLink)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "CreateAnonymousLink", new object[2] { url, isEditLink });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<string> CreateAnonymousLinkWithExpiration(ClientRuntimeContext context, string url, bool isEditLink, string expirationString)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "CreateAnonymousLinkWithExpiration", new object[3] { url, isEditLink, expirationString });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static void DeleteAllAnonymousLinksForObject(ClientRuntimeContext context, string url)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "DeleteAllAnonymousLinksForObject", new object[1] { url });
		context.AddQuery(val);
	}

	[Remote]
	public static void DeleteAnonymousLinkForObject(ClientRuntimeContext context, string url, bool isEditLink, bool removeAssociatedSharingLinkGroup)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "DeleteAnonymousLinkForObject", new object[3] { url, isEditLink, removeAssociatedSharingLinkGroup });
		context.AddQuery(val);
	}

	[Remote]
	public static ClientResult<string> CreateOrganizationSharingLink(ClientRuntimeContext context, string url, bool isEditLink)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "CreateOrganizationSharingLink", new object[2] { url, isEditLink });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static void DestroyOrganizationSharingLink(ClientRuntimeContext context, string url, bool isEditLink, bool removeAssociatedSharingLinkGroup)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "DestroyOrganizationSharingLink", new object[3] { url, isEditLink, removeAssociatedSharingLinkGroup });
		context.AddQuery(val);
	}

	[Remote]
	public static ClientResult<SharingLinkKind> GetSharingLinkKind(ClientRuntimeContext context, string fileUrl)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient && fileUrl == null)
		{
			throw ClientUtility.CreateArgumentNullException("fileUrl");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "GetSharingLinkKind", new object[1] { fileUrl });
		context.AddQuery(val);
		ClientResult<SharingLinkKind> val2 = new ClientResult<SharingLinkKind>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<SharingLinkData> GetSharingLinkData(string linkUrl)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && linkUrl == null)
		{
			throw ClientUtility.CreateArgumentNullException("linkUrl");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetSharingLinkData", new object[1] { linkUrl });
		context.AddQuery(val);
		ClientResult<SharingLinkData> val2 = new ClientResult<SharingLinkData>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<string> MapToIcon(string fileName, string progId, IconSize size)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "MapToIcon", new object[3] { fileName, progId, size });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public WebTemplateCollection GetAvailableWebTemplates(uint lcid, bool doIncludeCrossLanguage)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new WebTemplateCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetAvailableWebTemplates", new object[2] { lcid, doIncludeCrossLanguage }));
	}

	[Remote]
	public List GetCatalog(int typeCatalog)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<int, List> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetCatalog", out var value))
		{
			dictionary = (Dictionary<int, List>)value;
		}
		else
		{
			dictionary = new Dictionary<int, List>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetCatalog"] = dictionary;
		}
		List value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(typeCatalog, out value2))
		{
			return value2;
		}
		value2 = new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetCatalog", new object[1] { typeCatalog }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[typeCatalog] = value2;
		}
		return value2;
	}

	[Remote]
	public RecycleBinItemCollection GetRecycleBinItems(string pagingInfo, int rowLimit, bool isAscending, RecycleBinOrderBy orderBy, RecycleBinItemState itemState)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new RecycleBinItemCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetRecycleBinItems", new object[5] { pagingInfo, rowLimit, isAscending, orderBy, itemState }));
	}

	[Remote]
	public RecycleBinItemCollection GetRecycleBinItemsByQueryInfo(RecycleBinQueryInformation queryInfo)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && queryInfo == null)
		{
			throw ClientUtility.CreateArgumentNullException("queryInfo");
		}
		return new RecycleBinItemCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetRecycleBinItemsByQueryInfo", new object[1] { queryInfo }));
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
	public File GetFileById(Guid uniqueId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFileById", new object[1] { uniqueId }));
	}

	[Remote]
	public Folder GetFolderById(Guid uniqueId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new Folder(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFolderById", new object[1] { uniqueId }));
	}

	[Remote]
	public File GetFileByLinkingUrl(string linkingUrl)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && linkingUrl == null)
		{
			throw ClientUtility.CreateArgumentNullException("linkingUrl");
		}
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFileByLinkingUrl", new object[1] { linkingUrl }));
	}

	[Remote]
	public File GetFileByGuestUrl(string guestUrl)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && guestUrl == null)
		{
			throw ClientUtility.CreateArgumentNullException("guestUrl");
		}
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFileByGuestUrl", new object[1] { guestUrl }));
	}

	[Remote]
	public File GetFileByGuestUrlEnsureAccess(string guestUrl, bool ensureAccess)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && guestUrl == null)
		{
			throw ClientUtility.CreateArgumentNullException("guestUrl");
		}
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFileByGuestUrlEnsureAccess", new object[2] { guestUrl, ensureAccess }));
	}

	[Remote]
	public File GetFileByWOPIFrameUrl(string wopiFrameUrl)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && wopiFrameUrl == null)
		{
			throw ClientUtility.CreateArgumentNullException("wopiFrameUrl");
		}
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFileByWOPIFrameUrl", new object[1] { wopiFrameUrl }));
	}

	[Remote]
	public File GetFileByUrl(string fileUrl)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && fileUrl == null)
		{
			throw ClientUtility.CreateArgumentNullException("fileUrl");
		}
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFileByUrl", new object[1] { fileUrl }));
	}

	[Remote]
	public Folder GetFolderByServerRelativeUrl(string serverRelativeUrl)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && serverRelativeUrl == null)
		{
			throw ClientUtility.CreateArgumentNullException("serverRelativeUrl");
		}
		Dictionary<string, Folder> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetFolderByServerRelativeUrl", out var value))
		{
			dictionary = (Dictionary<string, Folder>)value;
		}
		else
		{
			dictionary = new Dictionary<string, Folder>(StringComparer.OrdinalIgnoreCase);
			((ClientObject)this).ObjectData.MethodReturnObjects["GetFolderByServerRelativeUrl"] = dictionary;
		}
		Folder value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(serverRelativeUrl, out value2))
		{
			return value2;
		}
		value2 = new Folder(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFolderByServerRelativeUrl", new object[1] { serverRelativeUrl }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[serverRelativeUrl] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}

	[Remote]
	public Folder GetFolderByServerRelativePath(ResourcePath serverRelativePath)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && serverRelativePath == null)
		{
			throw ClientUtility.CreateArgumentNullException("serverRelativePath");
		}
		return new Folder(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFolderByServerRelativePath", new object[1] { serverRelativePath }));
	}

	[Remote]
	public List GetList(string strUrl)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, List> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetList", out var value))
		{
			dictionary = (Dictionary<string, List>)value;
		}
		else
		{
			dictionary = new Dictionary<string, List>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetList"] = dictionary;
		}
		List value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(strUrl, out value2))
		{
			return value2;
		}
		value2 = new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetList", new object[1] { strUrl }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[strUrl] = value2;
		}
		return value2;
	}

	[Remote]
	public List GetListUsingPath(ResourcePath path)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && path == null)
		{
			throw ClientUtility.CreateArgumentNullException("path");
		}
		return new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetListUsingPath", new object[1] { path }));
	}

	[Remote]
	public ListItem GetListItem(string strUrl)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetListItem", new object[1] { strUrl }));
	}

	[Remote]
	public ListItem GetListItemUsingPath(ResourcePath path)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && path == null)
		{
			throw ClientUtility.CreateArgumentNullException("path");
		}
		return new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetListItemUsingPath", new object[1] { path }));
	}

	[Remote]
	public ListItem GetListItemByResourceId(string resourceId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ListItem(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetListItemByResourceId", new object[1] { resourceId }));
	}

	[Remote]
	public Entity GetEntity(string @namespace, string name)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new Entity(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetEntity", new object[2] { @namespace, name }));
	}

	[Remote]
	public AppBdcCatalog GetAppBdcCatalogForAppInstance(Guid appInstanceId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && appInstanceId == Guid.Empty)
		{
			throw ClientUtility.CreateArgumentException("appInstanceId");
		}
		return new AppBdcCatalog(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetAppBdcCatalogForAppInstance", new object[1] { appInstanceId }));
	}

	[Remote]
	public AppBdcCatalog GetAppBdcCatalog()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new AppBdcCatalog(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetAppBdcCatalog", (object[])null));
	}

	[Remote]
	public WebCollection GetSubwebsForCurrentUser(SubwebQuery query)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new WebCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetSubwebsForCurrentUser", new object[1] { query }));
	}

	[Remote]
	public ClientResult<Stream> GetOnePageContextAsStream()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetOnePageContextAsStream", (object[])null);
		context.AddQuery(val);
		ClientResult<Stream> val2 = new ClientResult<Stream>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void ApplyWebTemplate(string webTemplate)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ApplyWebTemplate", new object[1] { webTemplate });
		context.AddQuery(val);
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
	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public View GetViewFromUrl(string listUrl)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new View(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetViewFromUrl", new object[1] { listUrl }));
	}

	[Remote]
	public View GetViewFromPath(ResourcePath listPath)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new View(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetViewFromPath", new object[1] { listPath }));
	}

	[Remote]
	public File GetFileByServerRelativeUrl(string serverRelativeUrl)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (serverRelativeUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("serverRelativeUrl");
			}
			if (serverRelativeUrl != null && serverRelativeUrl.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("serverRelativeUrl");
			}
		}
		Dictionary<string, File> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetFileByServerRelativeUrl", out var value))
		{
			dictionary = (Dictionary<string, File>)value;
		}
		else
		{
			dictionary = new Dictionary<string, File>(StringComparer.OrdinalIgnoreCase);
			((ClientObject)this).ObjectData.MethodReturnObjects["GetFileByServerRelativeUrl"] = dictionary;
		}
		File value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(serverRelativeUrl, out value2))
		{
			return value2;
		}
		value2 = new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFileByServerRelativeUrl", new object[1] { serverRelativeUrl }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[serverRelativeUrl] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}

	[Remote]
	public File GetFileByServerRelativePath(ResourcePath serverRelativePath)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && serverRelativePath == null)
		{
			throw ClientUtility.CreateArgumentNullException("serverRelativePath");
		}
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetFileByServerRelativePath", new object[1] { serverRelativePath }));
	}

	[Remote]
	public static IList<DocumentLibraryInformation> GetDocumentLibraries(ClientRuntimeContext context, string webFullUrl)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient && webFullUrl != null && !Uri.TryCreate(webFullUrl, UriKind.Absolute, out var _))
		{
			throw ClientUtility.CreateArgumentException("webFullUrl");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "GetDocumentLibraries", new object[1] { webFullUrl });
		context.AddQuery(val);
		IList<DocumentLibraryInformation> list = new List<DocumentLibraryInformation>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<DocumentLibraryInformation>(list));
		return list;
	}

	[Remote]
	public static IList<DocumentLibraryInformation> GetDocumentAndMediaLibraries(ClientRuntimeContext context, string webFullUrl, bool includePageLibraries)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient && webFullUrl != null && !Uri.TryCreate(webFullUrl, UriKind.Absolute, out var _))
		{
			throw ClientUtility.CreateArgumentException("webFullUrl");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "GetDocumentAndMediaLibraries", new object[2] { webFullUrl, includePageLibraries });
		context.AddQuery(val);
		IList<DocumentLibraryInformation> list = new List<DocumentLibraryInformation>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<DocumentLibraryInformation>(list));
		return list;
	}

	[Remote]
	public static ClientResult<DocumentLibraryInformation> DefaultDocumentLibraryUrl(ClientRuntimeContext context, string webUrl)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{a489add2-5d3a-4de8-9445-49259462dceb}", "DefaultDocumentLibraryUrl", new object[1] { webUrl });
		context.AddQuery(val);
		ClientResult<DocumentLibraryInformation> val2 = new ClientResult<DocumentLibraryInformation>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public List DefaultDocumentLibrary()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new List(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "DefaultDocumentLibrary", (object[])null));
	}

	[Remote]
	public void IncrementSiteClientTag()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "IncrementSiteClientTag", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public AppInstance GetAppInstanceById(Guid appInstanceId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new AppInstance(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetAppInstanceById", new object[1] { appInstanceId }));
	}

	[Remote]
	public ClientObjectList<AppInstance> GetAppInstancesByProductId(Guid productId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ClientObjectList<AppInstance>(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetAppInstancesByProductId", new object[1] { productId }));
	}

	[Remote]
	public AppInstance LoadAndInstallAppInSpecifiedLocale(Stream appPackageStream, int installationLocaleLCID)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		AppInstance appInstance = new AppInstance(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "LoadAndInstallAppInSpecifiedLocale", new object[2] { appPackageStream, installationLocaleLCID }));
		((ClientObject)appInstance).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)appInstance).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)appInstance);
		context.AddQuery((ClientAction)(object)val);
		return appInstance;
	}

	[Remote]
	public AppInstance LoadApp(Stream appPackageStream, int installationLocaleLCID)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		AppInstance appInstance = new AppInstance(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "LoadApp", new object[2] { appPackageStream, installationLocaleLCID }));
		((ClientObject)appInstance).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)appInstance).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)appInstance);
		context.AddQuery((ClientAction)(object)val);
		return appInstance;
	}

	[Remote]
	public AppInstance LoadAndInstallApp(Stream appPackageStream)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new AppInstance(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "LoadAndInstallApp", new object[1] { appPackageStream }));
	}

	[Remote]
	public void AddSupportedUILanguage(int lcid)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "AddSupportedUILanguage", new object[1] { lcid });
		context.AddQuery(val);
	}

	[Remote]
	public void RemoveSupportedUILanguage(int lcid)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RemoveSupportedUILanguage", new object[1] { lcid });
		context.AddQuery(val);
	}

	[Remote]
	public User EnsureUser(string logonName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new User(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "EnsureUser", new object[1] { logonName }));
	}

	[Remote]
	public void ApplyTheme(string colorPaletteUrl, string fontSchemeUrl, string backgroundImageUrl, bool shareGenerated)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (colorPaletteUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("colorPaletteUrl");
			}
			if (colorPaletteUrl != null && colorPaletteUrl.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("colorPaletteUrl");
			}
			if (colorPaletteUrl != null && (!colorPaletteUrl.StartsWith("/", StringComparison.Ordinal) || !Uri.TryCreate(colorPaletteUrl, UriKind.Relative, out var _)))
			{
				throw ClientUtility.CreateArgumentException("colorPaletteUrl");
			}
			if (fontSchemeUrl != null && (!fontSchemeUrl.StartsWith("/", StringComparison.Ordinal) || !Uri.TryCreate(fontSchemeUrl, UriKind.Relative, out var _)))
			{
				throw ClientUtility.CreateArgumentException("fontSchemeUrl");
			}
			if (backgroundImageUrl != null && (!backgroundImageUrl.StartsWith("/", StringComparison.Ordinal) || !Uri.TryCreate(backgroundImageUrl, UriKind.Relative, out var _)))
			{
				throw ClientUtility.CreateArgumentException("backgroundImageUrl");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ApplyTheme", new object[4] { colorPaletteUrl, fontSchemeUrl, backgroundImageUrl, shareGenerated });
		context.AddQuery(val);
	}
}
