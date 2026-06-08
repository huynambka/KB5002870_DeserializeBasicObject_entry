using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client.SiteHealth;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Site", ServerTypeId = "{e1bb82e8-0d1e-4e52-b90c-684802ab4ef6}")]
public class Site : ClientObject
{
	[Remote]
	public bool AllowCreateDeclarativeWorkflow
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowCreateDeclarativeWorkflow");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowCreateDeclarativeWorkflow"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowCreateDeclarativeWorkflow"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowCreateDeclarativeWorkflow", (object)value));
			}
		}
	}

	[Remote]
	public bool AllowDesigner
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowDesigner");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowDesigner"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowDesigner"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowDesigner", (object)value));
			}
		}
	}

	[Remote]
	public ScriptSafeExternalEmbedding AllowExternalEmbeddingWrapper
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowExternalEmbeddingWrapper");
			return (ScriptSafeExternalEmbedding)((ClientObject)this).ObjectData.Properties["AllowExternalEmbeddingWrapper"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowExternalEmbeddingWrapper"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowExternalEmbeddingWrapper", (object)value));
			}
		}
	}

	[Remote]
	public bool AllowMasterPageEditing
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowMasterPageEditing");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowMasterPageEditing"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowMasterPageEditing"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowMasterPageEditing", (object)value));
			}
		}
	}

	[Remote]
	public bool AllowRevertFromTemplate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowRevertFromTemplate");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowRevertFromTemplate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowRevertFromTemplate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowRevertFromTemplate", (object)value));
			}
		}
	}

	[Remote]
	public bool AllowSaveDeclarativeWorkflowAsTemplate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowSaveDeclarativeWorkflowAsTemplate");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowSaveDeclarativeWorkflowAsTemplate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowSaveDeclarativeWorkflowAsTemplate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowSaveDeclarativeWorkflowAsTemplate", (object)value));
			}
		}
	}

	[Remote]
	public bool AllowSavePublishDeclarativeWorkflow
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowSavePublishDeclarativeWorkflow");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowSavePublishDeclarativeWorkflow"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowSavePublishDeclarativeWorkflow"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowSavePublishDeclarativeWorkflow", (object)value));
			}
		}
	}

	[Remote]
	public bool AllowSelfServiceUpgrade
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowSelfServiceUpgrade");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowSelfServiceUpgrade"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowSelfServiceUpgrade"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowSelfServiceUpgrade", (object)value));
			}
		}
	}

	[Remote]
	public bool AllowSelfServiceUpgradeEvaluation
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowSelfServiceUpgradeEvaluation");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowSelfServiceUpgradeEvaluation"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowSelfServiceUpgradeEvaluation"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowSelfServiceUpgradeEvaluation", (object)value));
			}
		}
	}

	[Remote]
	public Audit Audit
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Audit audit;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Audit", out var value))
			{
				audit = (Audit)value;
			}
			else
			{
				audit = new Audit(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Audit"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Audit"] = audit;
			}
			return audit;
		}
	}

	[Remote]
	public int AuditLogTrimmingRetention
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AuditLogTrimmingRetention");
			return (int)((ClientObject)this).ObjectData.Properties["AuditLogTrimmingRetention"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AuditLogTrimmingRetention"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AuditLogTrimmingRetention", (object)value));
			}
		}
	}

	[Remote]
	public bool CanUpgrade
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanUpgrade");
			return (bool)((ClientObject)this).ObjectData.Properties["CanUpgrade"];
		}
	}

	[Remote]
	public string Classification
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Classification");
			return (string)((ClientObject)this).ObjectData.Properties["Classification"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Classification"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Classification", (object)value));
			}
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
	public int CompatibilityLevel
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CompatibilityLevel");
			return (int)((ClientObject)this).ObjectData.Properties["CompatibilityLevel"];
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
	public SPScriptSafeDomainsCollection CustomScriptSafeDomains
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			SPScriptSafeDomainsCollection sPScriptSafeDomainsCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CustomScriptSafeDomains", out var value))
			{
				sPScriptSafeDomainsCollection = (SPScriptSafeDomainsCollection)value;
			}
			else
			{
				sPScriptSafeDomainsCollection = new SPScriptSafeDomainsCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CustomScriptSafeDomains"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CustomScriptSafeDomains"] = sPScriptSafeDomainsCollection;
			}
			return sPScriptSafeDomainsCollection;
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
	public bool DisableCompanyWideSharingLinks
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DisableCompanyWideSharingLinks");
			return (bool)((ClientObject)this).ObjectData.Properties["DisableCompanyWideSharingLinks"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DisableCompanyWideSharingLinks"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DisableCompanyWideSharingLinks", (object)value));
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
	public bool ExternalSharingTipsEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExternalSharingTipsEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["ExternalSharingTipsEnabled"];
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
	public string GeoLocation
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GeoLocation");
			return (string)((ClientObject)this).ObjectData.Properties["GeoLocation"];
		}
	}

	[Remote]
	public Guid GroupId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GroupId");
			return (Guid)((ClientObject)this).ObjectData.Properties["GroupId"];
		}
	}

	[Remote]
	public Guid HubSiteId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HubSiteId");
			return (Guid)((ClientObject)this).ObjectData.Properties["HubSiteId"];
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
	public bool IsHubSite
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsHubSite");
			return (bool)((ClientObject)this).ObjectData.Properties["IsHubSite"];
		}
	}

	[Remote]
	public string LockIssue
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LockIssue");
			return (string)((ClientObject)this).ObjectData.Properties["LockIssue"];
		}
	}

	[Remote]
	public uint MaxItemsPerThrottledOperation
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MaxItemsPerThrottledOperation");
			return (uint)((ClientObject)this).ObjectData.Properties["MaxItemsPerThrottledOperation"];
		}
	}

	[Remote]
	public bool NeedsB2BUpgrade
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("NeedsB2BUpgrade");
			return (bool)((ClientObject)this).ObjectData.Properties["NeedsB2BUpgrade"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["NeedsB2BUpgrade"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "NeedsB2BUpgrade", (object)value));
			}
		}
	}

	[Remote]
	public User Owner
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Owner", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Owner"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Owner"] = user;
			}
			return user;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["Owner"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Owner", (object)value));
			}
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
	public string PrimaryUri
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PrimaryUri");
			return (string)((ClientObject)this).ObjectData.Properties["PrimaryUri"];
		}
	}

	[Remote]
	public bool ReadOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReadOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["ReadOnly"];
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
	public string RequiredDesignerVersion
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequiredDesignerVersion");
			return (string)((ClientObject)this).ObjectData.Properties["RequiredDesignerVersion"];
		}
	}

	[Remote]
	public Web RootWeb
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Web web;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("RootWeb", out var value))
			{
				web = (Web)value;
			}
			else
			{
				web = new Web(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "RootWeb"));
				((ClientObject)this).ObjectData.ClientObjectProperties["RootWeb"] = web;
			}
			return web;
		}
	}

	[Remote]
	public SandboxedCodeActivationCapabilities SandboxedCodeActivationCapability
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SandboxedCodeActivationCapability");
			return (SandboxedCodeActivationCapabilities)((ClientObject)this).ObjectData.Properties["SandboxedCodeActivationCapability"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["SandboxedCodeActivationCapability"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SandboxedCodeActivationCapability", (object)value));
			}
		}
	}

	[Remote]
	public User SecondaryContact
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			User user;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("SecondaryContact", out var value))
			{
				user = (User)value;
			}
			else
			{
				user = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "SecondaryContact"));
				((ClientObject)this).ObjectData.ClientObjectProperties["SecondaryContact"] = user;
			}
			return user;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["SecondaryContact"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "SecondaryContact", (object)value));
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
	}

	[Remote]
	public bool ShareByEmailEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShareByEmailEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["ShareByEmailEnabled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ShareByEmailEnabled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ShareByEmailEnabled", (object)value));
			}
		}
	}

	[Remote]
	public bool ShareByLinkEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShareByLinkEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["ShareByLinkEnabled"];
		}
	}

	[Remote]
	public bool ShowPeoplePickerSuggestionsForGuestUsers
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShowPeoplePickerSuggestionsForGuestUsers");
			return (bool)((ClientObject)this).ObjectData.Properties["ShowPeoplePickerSuggestionsForGuestUsers"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ShowPeoplePickerSuggestionsForGuestUsers"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ShowPeoplePickerSuggestionsForGuestUsers", (object)value));
			}
		}
	}

	[Remote]
	public bool ShowUrlStructure
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ShowUrlStructure");
			return (bool)((ClientObject)this).ObjectData.Properties["ShowUrlStructure"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ShowUrlStructure"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ShowUrlStructure", (object)value));
			}
		}
	}

	[Remote]
	public string StatusBarLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StatusBarLink");
			return (string)((ClientObject)this).ObjectData.Properties["StatusBarLink"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["StatusBarLink"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "StatusBarLink", (object)value));
			}
		}
	}

	[Remote]
	public string StatusBarText
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StatusBarText");
			return (string)((ClientObject)this).ObjectData.Properties["StatusBarText"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["StatusBarText"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "StatusBarText", (object)value));
			}
		}
	}

	[Remote]
	public bool ThicketSupportDisabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ThicketSupportDisabled");
			return (bool)((ClientObject)this).ObjectData.Properties["ThicketSupportDisabled"];
		}
	}

	[Remote]
	public bool TrimAuditLog
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TrimAuditLog");
			return (bool)((ClientObject)this).ObjectData.Properties["TrimAuditLog"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TrimAuditLog"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TrimAuditLog", (object)value));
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
	public UpgradeInfo UpgradeInfo
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UpgradeInfo");
			return (UpgradeInfo)((ClientObject)this).ObjectData.Properties["UpgradeInfo"];
		}
	}

	[Remote]
	public DateTime UpgradeReminderDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UpgradeReminderDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["UpgradeReminderDate"];
		}
	}

	[Remote]
	public bool UpgradeScheduled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UpgradeScheduled");
			return (bool)((ClientObject)this).ObjectData.Properties["UpgradeScheduled"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UpgradeScheduled"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UpgradeScheduled", (object)value));
			}
		}
	}

	[Remote]
	public DateTime UpgradeScheduledDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UpgradeScheduledDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["UpgradeScheduledDate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UpgradeScheduledDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UpgradeScheduledDate", (object)value));
			}
		}
	}

	[Remote]
	public bool Upgrading
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Upgrading");
			return (bool)((ClientObject)this).ObjectData.Properties["Upgrading"];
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
	public UsageInfo Usage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Usage");
			return (UsageInfo)((ClientObject)this).ObjectData.Properties["Usage"];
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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Site(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AllowCreateDeclarativeWorkflow":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowCreateDeclarativeWorkflow"] = reader.ReadBoolean();
			break;
		case "AllowDesigner":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowDesigner"] = reader.ReadBoolean();
			break;
		case "AllowExternalEmbeddingWrapper":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowExternalEmbeddingWrapper"] = reader.ReadEnum<ScriptSafeExternalEmbedding>();
			break;
		case "AllowMasterPageEditing":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowMasterPageEditing"] = reader.ReadBoolean();
			break;
		case "AllowRevertFromTemplate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowRevertFromTemplate"] = reader.ReadBoolean();
			break;
		case "AllowSaveDeclarativeWorkflowAsTemplate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowSaveDeclarativeWorkflowAsTemplate"] = reader.ReadBoolean();
			break;
		case "AllowSavePublishDeclarativeWorkflow":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowSavePublishDeclarativeWorkflow"] = reader.ReadBoolean();
			break;
		case "AllowSelfServiceUpgrade":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowSelfServiceUpgrade"] = reader.ReadBoolean();
			break;
		case "AllowSelfServiceUpgradeEvaluation":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowSelfServiceUpgradeEvaluation"] = reader.ReadBoolean();
			break;
		case "Audit":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Audit", (object)Audit, reader);
			((ClientObject)Audit).FromJson(reader);
			break;
		case "AuditLogTrimmingRetention":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AuditLogTrimmingRetention"] = reader.ReadInt32();
			break;
		case "CanUpgrade":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanUpgrade"] = reader.ReadBoolean();
			break;
		case "Classification":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Classification"] = reader.ReadString();
			break;
		case "CommentsOnSitePagesDisabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CommentsOnSitePagesDisabled"] = reader.ReadBoolean();
			break;
		case "CompatibilityLevel":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CompatibilityLevel"] = reader.ReadInt32();
			break;
		case "CurrentChangeToken":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CurrentChangeToken"] = reader.Read<ChangeToken>();
			break;
		case "CustomScriptSafeDomains":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CustomScriptSafeDomains", (object)CustomScriptSafeDomains, reader);
			((ClientObject)CustomScriptSafeDomains).FromJson(reader);
			break;
		case "DisableAppViews":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisableAppViews"] = reader.ReadBoolean();
			break;
		case "DisableCompanyWideSharingLinks":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisableCompanyWideSharingLinks"] = reader.ReadBoolean();
			break;
		case "DisableFlows":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DisableFlows"] = reader.ReadBoolean();
			break;
		case "EventReceivers":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("EventReceivers", (object)EventReceivers, reader);
			((ClientObject)EventReceivers).FromJson(reader);
			break;
		case "ExternalSharingTipsEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExternalSharingTipsEnabled"] = reader.ReadBoolean();
			break;
		case "Features":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Features", (object)Features, reader);
			((ClientObject)Features).FromJson(reader);
			break;
		case "GeoLocation":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GeoLocation"] = reader.ReadString();
			break;
		case "GroupId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GroupId"] = reader.ReadGuid();
			break;
		case "HubSiteId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HubSiteId"] = reader.ReadGuid();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "IsHubSite":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsHubSite"] = reader.ReadBoolean();
			break;
		case "LockIssue":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LockIssue"] = reader.ReadString();
			break;
		case "MaxItemsPerThrottledOperation":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MaxItemsPerThrottledOperation"] = reader.ReadUInt32();
			break;
		case "NeedsB2BUpgrade":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["NeedsB2BUpgrade"] = reader.ReadBoolean();
			break;
		case "Owner":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Owner", (object)Owner, reader);
			((ClientObject)Owner).FromJson(reader);
			break;
		case "ResourcePath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ResourcePath"] = reader.Read<ResourcePath>();
			break;
		case "PrimaryUri":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PrimaryUri"] = reader.ReadString();
			break;
		case "ReadOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReadOnly"] = reader.ReadBoolean();
			break;
		case "RecycleBin":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("RecycleBin", (object)RecycleBin, reader);
			((ClientObject)RecycleBin).FromJson(reader);
			break;
		case "RequiredDesignerVersion":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequiredDesignerVersion"] = reader.ReadString();
			break;
		case "RootWeb":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("RootWeb", (object)RootWeb, reader);
			((ClientObject)RootWeb).FromJson(reader);
			break;
		case "SandboxedCodeActivationCapability":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SandboxedCodeActivationCapability"] = reader.ReadEnum<SandboxedCodeActivationCapabilities>();
			break;
		case "SecondaryContact":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("SecondaryContact", (object)SecondaryContact, reader);
			((ClientObject)SecondaryContact).FromJson(reader);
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
		case "ShareByEmailEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShareByEmailEnabled"] = reader.ReadBoolean();
			break;
		case "ShareByLinkEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShareByLinkEnabled"] = reader.ReadBoolean();
			break;
		case "ShowPeoplePickerSuggestionsForGuestUsers":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShowPeoplePickerSuggestionsForGuestUsers"] = reader.ReadBoolean();
			break;
		case "ShowUrlStructure":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ShowUrlStructure"] = reader.ReadBoolean();
			break;
		case "StatusBarLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StatusBarLink"] = reader.ReadString();
			break;
		case "StatusBarText":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StatusBarText"] = reader.ReadString();
			break;
		case "ThicketSupportDisabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ThicketSupportDisabled"] = reader.ReadBoolean();
			break;
		case "TrimAuditLog":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TrimAuditLog"] = reader.ReadBoolean();
			break;
		case "UIVersionConfigurationEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UIVersionConfigurationEnabled"] = reader.ReadBoolean();
			break;
		case "UpgradeInfo":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UpgradeInfo"] = reader.Read<UpgradeInfo>();
			break;
		case "UpgradeReminderDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UpgradeReminderDate"] = reader.ReadDateTime();
			break;
		case "UpgradeScheduled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UpgradeScheduled"] = reader.ReadBoolean();
			break;
		case "UpgradeScheduledDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UpgradeScheduledDate"] = reader.ReadDateTime();
			break;
		case "Upgrading":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Upgrading"] = reader.ReadBoolean();
			break;
		case "Url":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Url"] = reader.ReadString();
			break;
		case "Usage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Usage"] = reader.Read<UsageInfo>();
			break;
		case "UserCustomActions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("UserCustomActions", (object)UserCustomActions, reader);
			((ClientObject)UserCustomActions).FromJson(reader);
			break;
		}
		return flag;
	}

	[Remote]
	public ClientResult<ProvisionedMigrationContainersInfo> ProvisionMigrationContainers()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ProvisionMigrationContainers", (object[])null);
		context.AddQuery(val);
		ClientResult<ProvisionedMigrationContainersInfo> val2 = new ClientResult<ProvisionedMigrationContainersInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<ProvisionedMigrationQueueInfo> ProvisionMigrationQueue()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ProvisionMigrationQueue", (object[])null);
		context.AddQuery(val);
		ClientResult<ProvisionedMigrationQueueInfo> val2 = new ClientResult<ProvisionedMigrationQueueInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<CustomerKeyStatusInfo> OnboardTenantForBringYourOwnKey(CustomerKeyInfo keyInfo)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "OnboardTenantForBringYourOwnKey", new object[1] { keyInfo });
		context.AddQuery(val);
		ClientResult<CustomerKeyStatusInfo> val2 = new ClientResult<CustomerKeyStatusInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<CustomerKeyStatusInfo> RollTenantBringYourOwnKey(CustomerKeyVaultKeyType keyType, CustomerKeyVaultInfo keyVaultInfo)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RollTenantBringYourOwnKey", new object[2] { keyType, keyVaultInfo });
		context.AddQuery(val);
		ClientResult<CustomerKeyStatusInfo> val2 = new ClientResult<CustomerKeyStatusInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<CustomerKeyStatusInfo> GetBringYourOwnKeyTenantStatus()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetBringYourOwnKeyTenantStatus", (object[])null);
		context.AddQuery(val);
		ClientResult<CustomerKeyStatusInfo> val2 = new ClientResult<CustomerKeyStatusInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<CustomerKeyStatusInfo> GetBringYourOwnKeySiteStatus()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetBringYourOwnKeySiteStatus", (object[])null);
		context.AddQuery(val);
		ClientResult<CustomerKeyStatusInfo> val2 = new ClientResult<CustomerKeyStatusInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<CustomerKeyStatusInfo> RecoverTenantForBringYourOwnKey(CustomerKeyInfo keyInfo)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RecoverTenantForBringYourOwnKey", new object[1] { keyInfo });
		context.AddQuery(val);
		ClientResult<CustomerKeyStatusInfo> val2 = new ClientResult<CustomerKeyStatusInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void UpdateClientObjectModelUseRemoteAPIsPermissionSetting(bool requireUseRemoteAPIs)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateClientObjectModelUseRemoteAPIsPermissionSetting", new object[1] { requireUseRemoteAPIs });
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<bool> NeedsUpgradeByType(bool versionUpgrade, bool recursive)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "NeedsUpgradeByType", new object[2] { versionUpgrade, recursive });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public SiteHealthSummary RunHealthCheck(Guid ruleId, bool bRepair, bool bRunAlways)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new SiteHealthSummary(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "RunHealthCheck", new object[3] { ruleId, bRepair, bRunAlways }));
	}

	[Remote]
	public void CreatePreviewSPSite(bool upgrade, bool sendemail)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreatePreviewSPSite", new object[2] { upgrade, sendemail });
		context.AddQuery(val);
	}

	[Remote]
	public void RunUpgradeSiteSession(bool versionUpgrade, bool queueOnly, bool sendEmail)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RunUpgradeSiteSession", new object[3] { versionUpgrade, queueOnly, sendEmail });
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<bool> DeleteMigrationJob(Guid id)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteMigrationJob", new object[1] { id });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public SPMigrationJobStatusCollection GetMigrationStatus()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new SPMigrationJobStatusCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetMigrationStatus", (object[])null));
	}

	[Remote]
	public ClientResult<MigrationJobState> GetMigrationJobStatus(Guid id)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetMigrationJobStatus", new object[1] { id });
		context.AddQuery(val);
		ClientResult<MigrationJobState> val2 = new ClientResult<MigrationJobState>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<Guid> CreateMigrationJob(Guid gWebId, string azureContainerSourceUri, string azureContainerManifestUri, string azureQueueReportUri)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateMigrationJob", new object[4] { gWebId, azureContainerSourceUri, azureContainerManifestUri, azureQueueReportUri });
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<Guid> CreateMigrationJobEncrypted(Guid gWebId, string azureContainerSourceUri, string azureContainerManifestUri, string azureQueueReportUri, EncryptionOption options)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateMigrationJobEncrypted", new object[5] { gWebId, azureContainerSourceUri, azureContainerManifestUri, azureQueueReportUri, options });
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<Guid> CreateMigrationIngestionJob(Guid gWebId, string azureContainerSourceUri, string azureContainerManifestUri, string azureQueueReportUri, IngestionTaskKey ingestionTaskKey)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateMigrationIngestionJob", new object[5] { gWebId, azureContainerSourceUri, azureContainerManifestUri, azureQueueReportUri, ingestionTaskKey });
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ClientResult<CopyMigrationInfo> CreateCopyJob(string[] exportObjectUris, string destinationUri, CopyMigrationOptions options)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateCopyJob", new object[3] { exportObjectUris, destinationUri, options });
		context.AddQuery(val);
		ClientResult<CopyMigrationInfo> val2 = new ClientResult<CopyMigrationInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public IList<CopyMigrationInfo> CreateCopyJobs(string[] exportObjectUris, string destinationUri, CopyMigrationOptions options)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "CreateCopyJobs", new object[3] { exportObjectUris, destinationUri, options });
		context.AddQuery(val);
		IList<CopyMigrationInfo> list = new List<CopyMigrationInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<CopyMigrationInfo>(list));
		return list;
	}

	[Remote]
	public ClientResult<CopyJobProgress> GetCopyJobProgress(CopyMigrationInfo copyJobInfo)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetCopyJobProgress", new object[1] { copyJobInfo });
		context.AddQuery(val);
		ClientResult<CopyJobProgress> val2 = new ClientResult<CopyJobProgress>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ChangeCollection GetChanges(ChangeQuery query)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ChangeCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetChanges", new object[1] { query }));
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
	public Web OpenWeb(string strUrl)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && strUrl == null)
		{
			throw ClientUtility.CreateArgumentNullException("strUrl");
		}
		Dictionary<string, Web> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("OpenWeb", out var value))
		{
			dictionary = (Dictionary<string, Web>)value;
		}
		else
		{
			dictionary = new Dictionary<string, Web>(StringComparer.OrdinalIgnoreCase);
			((ClientObject)this).ObjectData.MethodReturnObjects["OpenWeb"] = dictionary;
		}
		Web value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(strUrl, out value2))
		{
			return value2;
		}
		value2 = new Web(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "OpenWeb", new object[1] { strUrl }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[strUrl] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}

	[Remote]
	public Web OpenWebUsingPath(ResourcePath path)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && path == null)
		{
			throw ClientUtility.CreateArgumentNullException("path");
		}
		return new Web(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "OpenWebUsingPath", new object[1] { path }));
	}

	[Remote]
	public Web OpenWebById(Guid gWebId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new Web(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "OpenWebById", new object[1] { gWebId }));
	}

	[Remote]
	public ClientResult<ResourcePath> GetWebPath(Guid siteId, Guid webId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetWebPath", new object[2] { siteId, webId });
		context.AddQuery(val);
		ClientResult<ResourcePath> val2 = new ClientResult<ResourcePath>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void ExtendUpgradeReminderDate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ExtendUpgradeReminderDate", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public WebTemplateCollection GetWebTemplates(uint LCID, int overrideCompatLevel)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new WebTemplateCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetWebTemplates", new object[2] { LCID, overrideCompatLevel }));
	}

	[Remote]
	public ListTemplateCollection GetCustomListTemplates(Web web)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ListTemplateCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetCustomListTemplates", new object[1] { web }));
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
	public virtual void Invalidate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Invalidate", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public static ClientResult<bool> Exists(ClientRuntimeContext context, string url)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{e1bb82e8-0d1e-4e52-b90c-684802ab4ef6}", "Exists", new object[1] { url });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
