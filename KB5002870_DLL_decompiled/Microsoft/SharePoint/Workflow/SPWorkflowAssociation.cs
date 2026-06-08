using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

[ClientCallableType(Name = "WorkflowAssociation", ServerTypeId = "{5b590642-3966-4f67-b937-c1db8528a1d3}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPWorkflowAssociation : SPAutoSerializingObject, IComparer
{
	internal const int k_cchNameMax = 255;

	private bool m_bDataInitialized;

	private uint m_index;

	private object[,] m_arrData;

	internal bool[] m_createdProp = new bool[23];

	[Persisted]
	internal bool[] m_updatedProp = new bool[23];

	[Persisted]
	internal string m_strName;

	[Persisted]
	internal string m_strDescription;

	[Persisted]
	internal SPBasePermissions m_bpermManual;

	[Persisted]
	internal int m_autoCleanupDays = 60;

	[Persisted]
	internal Guid m_id;

	[Persisted]
	internal Guid m_baseId;

	[Persisted]
	internal Guid m_parentId;

	internal Guid m_siteId;

	internal Guid m_webId;

	internal Guid m_listId;

	internal SPContentTypeId m_contentTypeId;

	[Persisted]
	internal string m_strContentTypeId;

	[Persisted]
	internal Guid m_taskListId;

	[Persisted]
	internal Guid m_historyListId;

	[Persisted]
	internal string m_strTaskListTitle;

	[Persisted]
	internal string m_strHistoryListTitle;

	[Persisted]
	private string m_strStatusFieldName;

	[Persisted]
	internal DateTime m_created;

	[Persisted]
	internal DateTime m_modified;

	[Persisted]
	internal string m_associationData;

	[Persisted]
	internal int m_author;

	internal int m_version;

	private bool m_createdTemplateIdSet;

	private SPWorkflowTemplateIdSet m_templateIdSet;

	private SPWorkflowAssociationCollection m_templates;

	private int m_runningInstances;

	[Persisted]
	internal SPWorkflowAssociationCollection.Configuration m_configuration;

	private Guid m_associationIdToFetch;

	private SPWorkflowTemplate m_initiedFromBaseTemplate;

	public object this[string property]
	{
		get
		{
			return BaseTemplate?[property];
		}
		set
		{
			throw new ArgumentOutOfRangeException();
		}
	}

	internal int ConfigurationForWSP
	{
		get
		{
			return (int)Configuration & ~SPWorkflowAssociationCollection.WSPConfigurationIgnoreMask;
		}
		set
		{
			ModifyConfiguration((SPWorkflowAssociationCollection.Configuration)value, bSetTrue: true);
		}
	}

	internal SPWorkflowAssociationCollection ParentCollection
	{
		get
		{
			return m_templates;
		}
		set
		{
			m_templates = value;
			m_siteId = ParentSite.ID;
			m_webId = ParentWeb.ID;
			SPListWorkflowAssociationCollection sPListWorkflowAssociationCollection = value as SPListWorkflowAssociationCollection;
			SPWebWorkflowAssociationCollection sPWebWorkflowAssociationCollection = value as SPWebWorkflowAssociationCollection;
			if (value is SPContentTypeWorkflowAssociationCollection sPContentTypeWorkflowAssociationCollection)
			{
				m_listId = Guid.Empty;
				m_contentTypeId = sPContentTypeWorkflowAssociationCollection.ParentContentType.Id;
			}
			else if (sPListWorkflowAssociationCollection != null)
			{
				m_listId = sPListWorkflowAssociationCollection.ParentList.ID;
				m_contentTypeId = SPContentTypeId.Root;
			}
			else
			{
				if (sPWebWorkflowAssociationCollection == null)
				{
					throw new ArgumentNullException();
				}
				m_listId = Guid.Empty;
				m_contentTypeId = SPContentTypeId.Root;
			}
			SetUpdated(SPWorkflowAssociationCollection.Schema.ListId);
			SetUpdated(SPWorkflowAssociationCollection.Schema.ContentTypeId);
		}
	}

	public SPSite ParentSite => m_templates.ParentSite;

	public SPWeb ParentWeb => m_templates.ParentWeb;

	public SPList ParentList => m_templates.ParentList;

	public SPContentType ParentContentType
	{
		get
		{
			if (m_templates is SPContentTypeWorkflowAssociationCollection sPContentTypeWorkflowAssociationCollection)
			{
				return sPContentTypeWorkflowAssociationCollection.ParentContentType;
			}
			return null;
		}
	}

	public SPWorkflowTemplate BaseTemplate
	{
		get
		{
			SPWorkflowTemplate sPWorkflowTemplate = null;
			if (m_initiedFromBaseTemplate != null)
			{
				return m_initiedFromBaseTemplate;
			}
			if (IsDeclarative)
			{
				SplitName(out var name, out var configName);
				sPWorkflowTemplate = SPWorkflowManager.GetNoCodeTemplate(configName);
				if (sPWorkflowTemplate != null)
				{
					return sPWorkflowTemplate;
				}
				sPWorkflowTemplate = ParentWeb.WorkflowTemplates[BaseId];
				if (sPWorkflowTemplate != null && (string)sPWorkflowTemplate["DeclarativeConfiguration"] != configName)
				{
					string text = (string)sPWorkflowTemplate["Visibility"];
					SPWeb web = ParentWeb;
					if (!string.IsNullOrEmpty(text) && SPUtility.StsCompareStrings("RootPublic", text))
					{
						web = ParentWeb.Site.RootWeb;
					}
					SPWorkflowTemplate sPWorkflowTemplate2 = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(web, sPWorkflowTemplate.Name, configName);
					if (sPWorkflowTemplate2 != null)
					{
						sPWorkflowTemplate = sPWorkflowTemplate2;
					}
				}
				if (sPWorkflowTemplate == null)
				{
					sPWorkflowTemplate = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(ParentWeb, name, configName);
				}
				if (sPWorkflowTemplate == null)
				{
					try
					{
						sPWorkflowTemplate = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(ParentWeb.Site.RootWeb, name, configName);
						if (sPWorkflowTemplate != null)
						{
							string text2 = (string)sPWorkflowTemplate["Visibility"];
							if (string.IsNullOrEmpty(text2) || (!SPUtility.StsCompareStrings("DraftRootPublic", text2) && !SPUtility.StsCompareStrings("RootPublic", text2)))
							{
								sPWorkflowTemplate = null;
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(3496152u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error checking for globally reusable workflow template: {0}", ex);
					}
				}
				if (sPWorkflowTemplate != null)
				{
					SPWorkflowManager.AddNoCodeTemplate(configName, sPWorkflowTemplate);
				}
			}
			else
			{
				sPWorkflowTemplate = ParentWeb.WorkflowTemplates[BaseId];
				if (sPWorkflowTemplate == null)
				{
					CultureInfo ci = new CultureInfo((int)ParentWeb.Language);
					int platformVersion = 15;
					if (ParentWeb != null && ParentWeb.Site != null)
					{
						platformVersion = ParentWeb.Site.CompatibilityLevel;
					}
					sPWorkflowTemplate = SPWorkflowManager.DeployedWorkflowTemplateFromId(BaseId, ci, platformVersion);
				}
			}
			return sPWorkflowTemplate;
		}
	}

	internal SPWorkflowTemplateIdSet TemplateIdSet
	{
		get
		{
			if (!m_createdTemplateIdSet)
			{
				SPWorkflowTemplate baseTemplate = BaseTemplate;
				if (baseTemplate != null)
				{
					m_createdTemplateIdSet = true;
					m_templateIdSet = baseTemplate.TemplateIdSet.Factory(Id);
				}
			}
			return m_templateIdSet;
		}
	}

	[ClientCallable]
	public string InstantiationUrl
	{
		get
		{
			string result = null;
			SPWorkflowTemplate baseTemplate = BaseTemplate;
			if (baseTemplate != null)
			{
				result = baseTemplate.InstantiationUrl;
			}
			return result;
		}
	}

	public string ModificationUrl
	{
		get
		{
			string result = null;
			SPWorkflowTemplate baseTemplate = BaseTemplate;
			if (baseTemplate != null)
			{
				result = baseTemplate.ModificationUrl;
			}
			return result;
		}
	}

	public string StatusUrl
	{
		get
		{
			if (BaseTemplate != null)
			{
				return BaseTemplate.StatusUrl;
			}
			return null;
		}
	}

	public SPContentTypeId TaskListContentTypeId
	{
		get
		{
			SPContentTypeId result = SPBuiltInContentTypeId.WorkflowTask;
			SPWorkflowTemplate baseTemplate = BaseTemplate;
			if (baseTemplate != null)
			{
				result = baseTemplate.TaskListContentTypeId;
			}
			return result;
		}
	}

	internal SPContentTypeId[] TaskListContentTypeIds
	{
		get
		{
			SPContentTypeId[] array = null;
			SPWorkflowTemplate baseTemplate = BaseTemplate;
			if (baseTemplate != null)
			{
				return baseTemplate.TaskListContentTypeIds;
			}
			return new SPContentTypeId[1] { TaskListContentTypeId };
		}
	}

	[ClientCallable]
	public string AssociationData
	{
		get
		{
			if (!m_createdProp[21])
			{
				m_associationData = (string)retrieveSchema(SPWorkflowAssociationCollection.Schema.AssociationParams);
			}
			return m_associationData;
		}
		set
		{
			SetUpdated(SPWorkflowAssociationCollection.Schema.AssociationParams);
			m_associationData = value;
		}
	}

	internal SPWorkflowAssociationCollection.Configuration Configuration
	{
		get
		{
			if (!m_createdProp[22])
			{
				m_configuration = (SPWorkflowAssociationCollection.Configuration)retrieveSchema(SPWorkflowAssociationCollection.Schema.Configuration);
			}
			return m_configuration;
		}
		set
		{
			if (m_configuration != value)
			{
				SetUpdated(SPWorkflowAssociationCollection.Schema.Configuration);
				m_configuration = value;
			}
		}
	}

	internal string CanonicalId => SPObjectFactory.GetWorkflowAssociationCanonicalId(this);

	[ClientCallable]
	public Guid Id
	{
		get
		{
			if (!m_bDataInitialized && m_associationIdToFetch != Guid.Empty)
			{
				return m_associationIdToFetch;
			}
			if (!m_createdProp[0])
			{
				m_id = retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.Id);
			}
			return m_id;
		}
	}

	[ClientCallable]
	public Guid BaseId
	{
		get
		{
			if (!m_createdProp[1])
			{
				m_baseId = retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.BaseId);
			}
			return m_baseId;
		}
	}

	public Guid ParentAssociationId
	{
		get
		{
			if (!m_createdProp[2])
			{
				m_parentId = retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.ParentId);
			}
			return m_parentId;
		}
	}

	public Guid SiteId
	{
		get
		{
			if (!m_createdProp[6])
			{
				m_siteId = retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.SiteId);
			}
			return m_siteId;
		}
	}

	[ClientCallable]
	public Guid WebId
	{
		get
		{
			if (!m_createdProp[7])
			{
				m_webId = retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.WebId);
			}
			return m_webId;
		}
	}

	[ClientCallable]
	internal Guid ListId
	{
		get
		{
			if (!m_createdProp[8])
			{
				m_listId = retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.ListId);
			}
			return m_listId;
		}
	}

	internal SPContentTypeId ContentTypeId
	{
		get
		{
			if (!m_createdProp[9])
			{
				byte[] array = (byte[])retrieveSchema(SPWorkflowAssociationCollection.Schema.ContentTypeId);
				if (array != null)
				{
					m_contentTypeId = new SPContentTypeId(array);
				}
			}
			return m_contentTypeId;
		}
	}

	public bool ContentTypePushDown
	{
		get
		{
			return !CheckConfiguration(SPWorkflowAssociationCollection.Configuration.SkipContentTypePushDown);
		}
		set
		{
			ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.SkipContentTypePushDown, !value);
		}
	}

	[ClientCallable]
	public string InternalName
	{
		get
		{
			if (!m_createdProp[3])
			{
				m_strName = (string)retrieveSchema(SPWorkflowAssociationCollection.Schema.Name);
			}
			return m_strName;
		}
	}

	[ClientCallable]
	public string Name
	{
		get
		{
			SplitName(out var name, out var _);
			return name;
		}
		set
		{
			SplitName(out var _, out var configName);
			m_strName = MergeName(value, configName);
			SetUpdated(SPWorkflowAssociationCollection.Schema.Name);
		}
	}

	[ClientCallable]
	public string Description
	{
		get
		{
			if (!m_createdProp[4])
			{
				m_strDescription = (string)retrieveSchema(SPWorkflowAssociationCollection.Schema.Description);
			}
			return m_strDescription;
		}
		set
		{
			SetUpdated(SPWorkflowAssociationCollection.Schema.Description);
			m_strDescription = value;
		}
	}

	internal string InternalNameStatusField
	{
		get
		{
			if (!m_createdProp[5])
			{
				m_strStatusFieldName = (string)retrieveSchema(SPWorkflowAssociationCollection.Schema.StatusFieldName);
			}
			return m_strStatusFieldName;
		}
		set
		{
			SetUpdated(SPWorkflowAssociationCollection.Schema.StatusFieldName);
			m_strStatusFieldName = value;
		}
	}

	public Guid TaskListId
	{
		get
		{
			if (!m_createdProp[11])
			{
				m_taskListId = retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.TaskListId);
			}
			return m_taskListId;
		}
	}

	public Guid HistoryListId
	{
		get
		{
			if (!m_createdProp[12])
			{
				m_historyListId = retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.HistoryListId);
			}
			return m_historyListId;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string TaskListTitle
	{
		get
		{
			if (!m_createdProp[13])
			{
				m_strTaskListTitle = (string)retrieveSchema(SPWorkflowAssociationCollection.Schema.TaskListTitle);
			}
			return m_strTaskListTitle;
		}
		set
		{
			value = SPWorkflowTemplate.RectifyString(value);
			SetUpdated(SPWorkflowAssociationCollection.Schema.TaskListTitle);
			m_strTaskListTitle = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string HistoryListTitle
	{
		get
		{
			if (!m_createdProp[14])
			{
				m_strHistoryListTitle = (string)retrieveSchema(SPWorkflowAssociationCollection.Schema.HistoryListTitle);
			}
			return m_strHistoryListTitle;
		}
		set
		{
			value = SPWorkflowTemplate.RectifyString(value);
			SetUpdated(SPWorkflowAssociationCollection.Schema.HistoryListTitle);
			m_strHistoryListTitle = value;
		}
	}

	public int Author
	{
		get
		{
			if (!m_createdProp[15])
			{
				m_author = (int)retrieveSchema(SPWorkflowAssociationCollection.Schema.Author);
			}
			return m_author;
		}
	}

	internal int Version
	{
		get
		{
			if (!m_createdProp[19])
			{
				m_version = (int)retrieveSchema(SPWorkflowAssociationCollection.Schema.Version);
			}
			return m_version;
		}
	}

	[ClientCallable]
	public bool AllowManual
	{
		get
		{
			return CheckConfiguration(SPWorkflowAssociationCollection.Configuration.AllowManualStart);
		}
		set
		{
			if (BaseTemplate.AllowManual)
			{
				ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AllowManualStart, value);
			}
		}
	}

	public SPBasePermissions PermissionsManual
	{
		get
		{
			if (!m_createdProp[18])
			{
				try
				{
					m_bpermManual = (SPBasePermissions)Convert.ToUInt64(retrieveSchema(SPWorkflowAssociationCollection.Schema.PermissionsManual), CultureInfo.InvariantCulture);
				}
				catch
				{
					m_bpermManual = SPBasePermissions.EditListItems;
				}
			}
			return m_bpermManual;
		}
		set
		{
			SetUpdated(SPWorkflowAssociationCollection.Schema.PermissionsManual);
			SPWorkflowTemplate baseTemplate = BaseTemplate;
			if (baseTemplate != null)
			{
				value = baseTemplate.PermissionsManual | value;
			}
			m_bpermManual = SPBasePermissions.ViewListItems | value;
		}
	}

	public int AutoCleanupDays
	{
		get
		{
			if (!m_createdProp[20])
			{
				m_autoCleanupDays = (int)retrieveSchema(SPWorkflowAssociationCollection.Schema.AutoCleanupDays);
			}
			return m_autoCleanupDays;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException();
			}
			SetUpdated(SPWorkflowAssociationCollection.Schema.AutoCleanupDays);
			m_autoCleanupDays = value;
		}
	}

	public int RunningInstances
	{
		get
		{
			if (!m_createdProp[10])
			{
				m_runningInstances = (int)retrieveSchema(SPWorkflowAssociationCollection.Schema.InstanceCount);
			}
			return m_runningInstances;
		}
	}

	[ClientCallable]
	public bool AutoStartCreate
	{
		get
		{
			return CheckConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartAdd);
		}
		set
		{
			if (BaseTemplate.AutoStartCreate)
			{
				ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartAdd, value);
			}
		}
	}

	[ClientCallable]
	public bool AutoStartChange
	{
		get
		{
			return CheckConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartChange);
		}
		set
		{
			if (BaseTemplate.AutoStartChange)
			{
				ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartChange, value);
			}
		}
	}

	public bool LockItem
	{
		get
		{
			return CheckConfiguration(SPWorkflowAssociationCollection.Configuration.LockItem);
		}
		set
		{
			ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.LockItem, value);
		}
	}

	public bool AllowAsyncManualStart
	{
		get
		{
			return CheckConfiguration(SPWorkflowAssociationCollection.Configuration.AllowAsyncManualStart);
		}
		set
		{
			ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AllowAsyncManualStart, value);
		}
	}

	public bool StatusColumn => CheckConfiguration(SPWorkflowAssociationCollection.Configuration.HasStatusColumn);

	internal bool StatusColumnShown
	{
		get
		{
			return CheckConfiguration((SPWorkflowAssociationCollection.Configuration)2048);
		}
		set
		{
			ModifyConfiguration((SPWorkflowAssociationCollection.Configuration)2048, value);
		}
	}

	public bool CompressInstanceData => CheckConfiguration(SPWorkflowAssociationCollection.Configuration.CompressInstanceData);

	public bool SiteOverQuota => CheckConfiguration(SPWorkflowAssociationCollection.Configuration.SiteOverQuota);

	public bool SiteWriteLocked => CheckConfiguration(SPWorkflowAssociationCollection.Configuration.SiteWriteLocked);

	[ClientCallable]
	public bool IsDeclarative => CheckConfiguration(SPWorkflowAssociationCollection.Configuration.Declarative);

	[ClientCallable]
	public bool Enabled
	{
		get
		{
			return !CheckConfiguration(SPWorkflowAssociationCollection.Configuration.NoNewWorkflows | SPWorkflowAssociationCollection.Configuration.MarkedForDelete | SPWorkflowAssociationCollection.Configuration.GloballyDisabled);
		}
		[ClientCallableExceptionConstraint(FixedId = "0", Condition = "Value is TRUE and this association is based on a non-declarative workflow that has been deactivated.", ErrorType = typeof(InvalidOperationException))]
		set
		{
			if (value && ParentWeb.WorkflowTemplates[BaseId] == null && !IsDeclarative)
			{
				throw new InvalidOperationException(SPResource.GetString("EnableWorkflowInstancesDisabled", Name));
			}
			ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.NoNewWorkflows, !value);
		}
	}

	public bool GloballyEnabled => !CheckConfiguration(SPWorkflowAssociationCollection.Configuration.GloballyDisabled);

	internal bool AllowMultipleWorkflows => CheckConfiguration((SPWorkflowAssociationCollection.Configuration)256);

	public bool MarkedForDelete
	{
		get
		{
			return CheckConfiguration(SPWorkflowAssociationCollection.Configuration.MarkedForDelete);
		}
		set
		{
			ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.MarkedForDelete, value);
		}
	}

	[ClientCallable]
	public DateTime Modified
	{
		get
		{
			if (!m_createdProp[17])
			{
				m_modified = retrieveSchemaDateTime(SPWorkflowAssociationCollection.Schema.Modified);
			}
			return DateTime.SpecifyKind(m_modified, DateTimeKind.Utc);
		}
	}

	[ClientCallable]
	public DateTime Created
	{
		get
		{
			if (!m_createdProp[16])
			{
				m_created = retrieveSchemaDateTime(SPWorkflowAssociationCollection.Schema.Created);
			}
			return DateTime.SpecifyKind(m_created, DateTimeKind.Utc);
		}
	}

	internal Hashtable MetaData => BaseTemplate?.MetaData;

	internal bool IsReadOnly => ParentCollection is SPReadOnlyWorkflowAssociationCollection;

	public string SoapXml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("WorkflowTemplate");
			xmlTextWriter.WriteAttributeString("Name", Name);
			xmlTextWriter.WriteAttributeString("Description", Description);
			if (InstantiationUrl != null)
			{
				xmlTextWriter.WriteAttributeString("InstantiationUrl", InstantiationUrl);
			}
			xmlTextWriter.WriteStartElement("WorkflowTemplateIdSet");
			xmlTextWriter.WriteAttributeString("TemplateId", Id.ToString());
			xmlTextWriter.WriteAttributeString("BaseId", BaseId.ToString());
			xmlTextWriter.WriteEndElement();
			if (!string.IsNullOrEmpty(AssociationData))
			{
				xmlTextWriter.WriteStartElement("AssociationData");
				try
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(string));
					xmlSerializer.Serialize(xmlTextWriter, AssociationData);
				}
				catch
				{
				}
				finally
				{
					xmlTextWriter.WriteEndElement();
				}
			}
			Hashtable metaData = MetaData;
			xmlTextWriter.WriteStartElement("Metadata");
			foreach (DictionaryEntry item in metaData)
			{
				string text = (string)item.Key;
				if (text != "Instantiation_FormURI" && text != "Instantiation_FormURN" && text != "InitiationCategories" && text != "SigClientSettings" && text != "AssignmentStagesName")
				{
					continue;
				}
				xmlTextWriter.WriteStartElement(text);
				try
				{
					if (text != "Instantiation_Data")
					{
						if (item.Value == null)
						{
							throw new ArgumentNullException("m_htMetadata[key]");
						}
						XmlSerializer xmlSerializer2 = new XmlSerializer(item.Value.GetType());
						xmlSerializer2.Serialize(xmlTextWriter, item.Value);
					}
				}
				catch
				{
				}
				finally
				{
					xmlTextWriter.WriteEndElement();
				}
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndElement();
			return stringBuilder.ToString();
		}
	}

	public static SPWorkflowAssociation CreateListAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList)
	{
		return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList);
	}

	internal static SPWorkflowAssociation CreateListAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList, bool suppressCheckForPrivateBaseTemplate)
	{
		return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList, suppressCheckForPrivateBaseTemplate);
	}

	public static SPWorkflowAssociation CreateListContentTypeAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList)
	{
		return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList);
	}

	internal static SPWorkflowAssociation CreateListContentTypeAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList, bool suppressCheckForPrivateBaseTemplate)
	{
		return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList, suppressCheckForPrivateBaseTemplate);
	}

	[Obsolete("Use CreateWebContentTypeAssociation() instead")]
	public static SPWorkflowAssociation CreateSiteContentTypeAssociation(SPWorkflowTemplate baseTemplate, string name, string strTaskList, string strHistoryList)
	{
		return CreateWebContentTypeAssociation(baseTemplate, name, strTaskList, strHistoryList);
	}

	public static SPWorkflowAssociation CreateWebContentTypeAssociation(SPWorkflowTemplate baseTemplate, string name, string taskListName, string historyListName)
	{
		return new SPWorkflowAssociation(baseTemplate, name, taskListName, historyListName);
	}

	internal static SPWorkflowAssociation CreateWebContentTypeAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList, bool suppressCheckForPrivateBaseTemplate)
	{
		return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList, suppressCheckForPrivateBaseTemplate);
	}

	public static SPWorkflowAssociation CreateWebAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList)
	{
		return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList);
	}

	internal static SPWorkflowAssociation CreateWebAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList, bool suppressCheckForPrivateBaseTemplate)
	{
		return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList, suppressCheckForPrivateBaseTemplate);
	}

	internal SPWorkflowAssociation()
	{
		m_bDataInitialized = true;
		for (int i = 0; i < 23; i++)
		{
			m_createdProp[i] = true;
		}
	}

	internal SPWorkflowAssociation(SPWorkflowAssociationCollection templates, object[,] arrData, uint index)
	{
		if (arrData == null)
		{
			throw new ArgumentNullException();
		}
		if (index < 0 || index >= arrData.GetLength(1))
		{
			throw new ArgumentOutOfRangeException();
		}
		m_arrData = arrData;
		m_index = index;
		m_templates = templates;
		m_bDataInitialized = true;
	}

	internal SPWorkflowAssociation(SPWorkflowAssociationCollection templates, Guid associationId)
	{
		if (templates == null || associationId == Guid.Empty)
		{
			throw new ArgumentNullException();
		}
		m_templates = templates;
		m_associationIdToFetch = associationId;
	}

	internal SPWorkflowAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList)
	{
		if (name == null || baseTemplate == null || baseTemplate.IsPrivateTemplate)
		{
			throw new ArgumentNullException();
		}
		if (!baseTemplate.NoTaskList && taskList == null)
		{
			throw new ArgumentNullException();
		}
		if (!baseTemplate.NoHistoryList && historyList == null)
		{
			throw new ArgumentNullException();
		}
		InitCommon(baseTemplate, name);
		SetTaskList(taskList);
		SetHistoryList(historyList);
	}

	internal SPWorkflowAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList, bool suppressIsPrivateTemplateCheck)
	{
		if (name == null || baseTemplate == null)
		{
			throw new ArgumentNullException();
		}
		if (!suppressIsPrivateTemplateCheck && baseTemplate.IsPrivateTemplate)
		{
			throw new ArgumentNullException();
		}
		if (!baseTemplate.NoTaskList && taskList == null)
		{
			throw new ArgumentNullException();
		}
		if (!baseTemplate.NoHistoryList && historyList == null)
		{
			throw new ArgumentNullException();
		}
		InitCommon(baseTemplate, name);
		SetTaskList(taskList);
		SetHistoryList(historyList);
	}

	internal SPWorkflowAssociation(SPWorkflowTemplate baseTemplate, string name, string strTaskList, string strHistoryList)
	{
		if (baseTemplate == null || baseTemplate.IsPrivateTemplate)
		{
			throw new ArgumentNullException();
		}
		InitCommon(baseTemplate, name);
		TaskListTitle = strTaskList;
		HistoryListTitle = strHistoryList;
	}

	internal SPWorkflowAssociation(SPWeb web, Guid baseTemplateId)
	{
		m_bDataInitialized = true;
	}

	private void InitCommon(SPWorkflowTemplate baseTemplate, string name)
	{
		m_initiedFromBaseTemplate = baseTemplate;
		m_bDataInitialized = true;
		for (int i = 0; i < 23; i++)
		{
			m_createdProp[i] = true;
		}
		Description = baseTemplate.Description;
		m_id = Guid.NewGuid();
		m_parentId = m_id;
		m_baseId = baseTemplate.BaseId;
		AssociationData = baseTemplate.AssociationData;
		InitConfigurationFromTemplate(baseTemplate);
		if (IsDeclarative)
		{
			string configName = (string)baseTemplate.GetProperty("DeclarativeConfiguration");
			m_strName = MergeName(name, configName);
		}
		else
		{
			m_strName = MergeName(name, null);
		}
	}

	internal static SPList EnsureTaskList(SPWeb web, string workflowName, string createTaskListTitle, Guid createTaskListGuid, bool forceListCreation)
	{
		return EnsureUtilityList(web, workflowName, createTaskListTitle, createTaskListGuid, SPListTemplateType.Tasks, forceListCreation, "ImportWrkflTaskListNamePattern", "WorkflowTaskListDescription");
	}

	internal static SPList EnsureHistoryList(SPWeb web, string workflowName, string createHistoryListTitle, Guid createHistoryListGuid, bool forceListCreation)
	{
		SPList sPList = EnsureUtilityList(web, workflowName, createHistoryListTitle, createHistoryListGuid, SPListTemplateType.WorkflowHistory, forceListCreation, "ImportWrkflHistoryListNamePattern", "WorkflowHistoryListDescription");
		if (sPList != null && !sPList.Hidden)
		{
			sPList.Hidden = true;
			sPList.Update();
		}
		return sPList;
	}

	internal static SPList EnsureUtilityList(SPWeb web, string workflowName, string listTitle, Guid Id, SPListTemplateType templateType, bool forceListCreation, string alternateNameRes, string descriptionRes)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		SPList sPList = null;
		bool flag = string.IsNullOrEmpty(listTitle);
		bool flag2 = flag;
		try
		{
			if (!flag)
			{
				try
				{
					sPList = web.Lists[listTitle];
					if (sPList.BaseTemplate != templateType)
					{
						flag2 = true;
						sPList = null;
					}
				}
				catch
				{
				}
			}
			if (sPList == null && Id != Guid.Empty)
			{
				sPList = web.Lists[Id];
				if (sPList.BaseTemplate != templateType)
				{
					sPList = null;
				}
			}
		}
		catch
		{
		}
		if (sPList == null && forceListCreation)
		{
			if (flag2)
			{
				for (int i = 1; i < 100; i++)
				{
					listTitle = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(alternateNameRes), new object[1] { i.ToString(CultureInfo.InvariantCulture) });
					try
					{
						sPList = web.Lists[listTitle];
						if (sPList.BaseTemplate != templateType)
						{
							sPList = null;
							continue;
						}
					}
					catch
					{
					}
					break;
				}
			}
			if (sPList == null)
			{
				try
				{
					string description = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(descriptionRes), new object[1] { workflowName });
					sPList = web.Lists[web.Lists.Add(listTitle, description, templateType)];
				}
				catch
				{
					web.Lists.SetListsStateAsDirty();
					sPList = web.Lists.GetListByName(listTitle, bThrowException: false);
					if (sPList.BaseTemplate != templateType)
					{
						sPList = null;
					}
				}
			}
		}
		return sPList;
	}

	internal void InitConfigurationFromTemplate(SPWorkflowTemplate baseTemplate)
	{
		SPWorkflowTemplateIdSet templateIdSet = baseTemplate.TemplateIdSet;
		bool bSetTrue = templateIdSet.CodeBesideAssm != null && templateIdSet.CodeBesideAssm.StartsWith("<Xoml") && templateIdSet.CodeBesideAssm.EndsWith(".dll>");
		ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.Declarative, bSetTrue);
		ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AllowManualStart, baseTemplate.AllowManual);
		ModifyConfiguration((SPWorkflowAssociationCollection.Configuration)256, baseTemplate.AllowMultipleWorkflows);
		ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.HasStatusColumn, baseTemplate.StatusColumn);
		ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.CompressInstanceData, baseTemplate.CompressInstanceData);
		ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AllowAsyncManualStart, baseTemplate.AllowAsyncManualStart);
		ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartAdd, bSetTrue: false);
		ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartChange, bSetTrue: false);
		m_autoCleanupDays = baseTemplate.AutoCleanupDays;
		try
		{
			m_bpermManual = baseTemplate.PermissionsManual;
		}
		catch
		{
			m_bpermManual = SPBasePermissions.EditListItems;
		}
		if (baseTemplate.ParentCollection != null)
		{
			m_createdProp[7] = true;
			m_webId = baseTemplate.ParentCollection.ParentWeb.ID;
			m_createdProp[6] = true;
			m_siteId = baseTemplate.ParentCollection.ParentWeb.Site.ID;
		}
	}

	public void SetTaskList(SPList list)
	{
		if (BaseTemplate.NoTaskList)
		{
			return;
		}
		if (list == null)
		{
			throw new ArgumentNullException();
		}
		if (list.BaseTemplate != SPListTemplateType.Tasks)
		{
			throw new ArgumentException(SPResource.GetString("NonTaskListForWorkflow"));
		}
		EnsureListInThisWeb(list);
		if (HistoryListId != Guid.Empty)
		{
			try
			{
				_ = list.ParentWeb.Lists[HistoryListId];
			}
			catch
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb"));
			}
		}
		if (TaskListId != list.ID)
		{
			SetTaskListId(list.ID);
			TaskListTitle = list.Title;
		}
	}

	public void SetHistoryList(SPList list)
	{
		if (BaseTemplate.NoHistoryList)
		{
			return;
		}
		if (list == null)
		{
			throw new ArgumentNullException();
		}
		if (list.BaseTemplate != SPListTemplateType.WorkflowHistory)
		{
			throw new ArgumentException(SPResource.GetString("NonHistoryListForWorkflow"));
		}
		EnsureListInThisWeb(list);
		if (TaskListId != Guid.Empty)
		{
			try
			{
				_ = list.ParentWeb.Lists[TaskListId];
			}
			catch
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb"));
			}
		}
		if (HistoryListId != list.ID)
		{
			SetHistoryListId(list.ID);
			HistoryListTitle = list.Title;
		}
	}

	private void EnsureListInThisWeb(SPList list)
	{
		if (m_templates == null || !(list.ParentWeb.ID != m_templates.ParentWeb.ID))
		{
			return;
		}
		throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb"));
	}

	internal void ModifyConfiguration(SPWorkflowAssociationCollection.Configuration configurationFlags, bool bSetTrue)
	{
		if (bSetTrue)
		{
			Configuration |= configurationFlags;
		}
		else
		{
			Configuration &= ~configurationFlags;
		}
	}

	internal bool CheckConfiguration(SPWorkflowAssociationCollection.Configuration check)
	{
		return (Configuration & check) != 0;
	}

	internal void SetUpdated(SPWorkflowAssociationCollection.Schema schemaIndex)
	{
		if (!m_bDataInitialized)
		{
			FetchData();
		}
		m_createdProp[(int)schemaIndex] = true;
		m_updatedProp[(int)schemaIndex] = true;
	}

	internal void SetAllUpdatedFlags()
	{
		for (int i = 0; i < 23; i++)
		{
			m_updatedProp[i] = true;
		}
	}

	internal void SplitName(out string name, out string configName)
	{
		string internalName = InternalName;
		string baseName = null;
		name = null;
		configName = null;
		if (!string.IsNullOrEmpty(internalName))
		{
			if (!IsDeclarative || !SPWorkflowNoCodeSupport.DecodeAssociationName(internalName, out baseName, out configName))
			{
				baseName = InternalName;
			}
			name = baseName;
		}
	}

	internal string MergeName(string name, string configName)
	{
		string text = "";
		text = SPWorkflowTemplate.RectifyString(text + name);
		if (IsDeclarative && !string.IsNullOrEmpty(configName))
		{
			string text2 = SPWorkflowNoCodeSupport.CreateAssociationName(text, configName);
			if (text2.Length > 255)
			{
				text = text.Substring(0, text.Length - (text2.Length - 255));
				text2 = SPWorkflowNoCodeSupport.CreateAssociationName(text, configName);
			}
			text = text2;
		}
		return text;
	}

	internal void SetTaskListId(Guid taskListId)
	{
		SetUpdated(SPWorkflowAssociationCollection.Schema.TaskListId);
		m_taskListId = taskListId;
	}

	internal void SetHistoryListId(Guid historyListId)
	{
		SetUpdated(SPWorkflowAssociationCollection.Schema.HistoryListId);
		m_historyListId = historyListId;
	}

	internal void InitAuthor(int author)
	{
		m_author = author;
	}

	internal bool IsUpdated(SPWorkflowAssociationCollection.Schema schemaIndex)
	{
		return m_updatedProp[(int)schemaIndex];
	}

	public string ExportToXml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
		{
			Save(xmlTextWriter);
			xmlTextWriter.Flush();
		}
		return stringBuilder.ToString();
	}

	public static SPWorkflowAssociation ImportFromXml(SPWeb rootWeb, string xml)
	{
		if (rootWeb == null)
		{
			throw new ArgumentNullException("rootWeb");
		}
		if (string.IsNullOrEmpty(xml))
		{
			throw new ArgumentOutOfRangeException("xml");
		}
		SPWorkflowAssociation sPWorkflowAssociation = new SPWorkflowAssociation();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			sPWorkflowAssociation.Load(xmlTextReader);
			SPWorkflowTemplate sPWorkflowTemplate = rootWeb.WorkflowTemplates[sPWorkflowAssociation.BaseId];
			if (sPWorkflowTemplate != null)
			{
				string name = sPWorkflowAssociation.Name;
				if (sPWorkflowAssociation.IsDeclarative)
				{
					string configName = (string)sPWorkflowTemplate.GetProperty("DeclarativeConfiguration");
					sPWorkflowAssociation.m_strName = sPWorkflowAssociation.MergeName(name, configName);
				}
				else
				{
					sPWorkflowAssociation.m_strName = sPWorkflowAssociation.MergeName(name, null);
				}
			}
		}
		return sPWorkflowAssociation;
	}

	[SaveXml]
	internal void Save(XmlTextWriter xwtr)
	{
		GetAllPersistedProperties();
		XmlDocument stateXml = GetStateXml();
		stateXml.WriteTo(xwtr);
	}

	internal void ExportXml(XmlTextWriter xml, Guid listId)
	{
		GetAllPersistedProperties();
		XmlDocument stateXml = GetStateXml();
		xml.WriteStartElement("WorkflowAssociation");
		if (listId != Guid.Empty)
		{
			xml.WriteAttributeString("ListId", listId.ToString("B", CultureInfo.InvariantCulture).ToUpperInvariant());
		}
		stateXml.WriteTo(xml);
		xml.WriteEndElement();
	}

	private void GetAllPersistedProperties()
	{
		_ = Id;
		_ = BaseId;
		_ = ParentAssociationId;
		_ = TaskListId;
		_ = HistoryListId;
		_ = TaskListTitle;
		_ = HistoryListTitle;
		_ = Name;
		_ = Description;
		_ = Created;
		_ = Modified;
		_ = AssociationData;
		_ = Author;
		_ = AutoCleanupDays;
		_ = Configuration;
		_ = PermissionsManual;
		_ = InternalNameStatusField;
		_ = ContentTypeId;
		m_strContentTypeId = ContentTypeId.ToString();
	}

	[LoadXml]
	internal void Load(XmlReader xrdr)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(xrdr);
		SetStateXml(xmlDocument);
	}

	internal void Import(SPWeb web, SPList list, XmlNodeList xml, HybridDictionary guidMapper, HybridDictionary contentTypeIdMapper, int currentUserId)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		bool flag = guidMapper != null && guidMapper.Count > 0;
		SPContentTypeId sPContentTypeId = SPContentTypeId.Root;
		SetStateXml(xml);
		StatusColumnShown = false;
		if (contentTypeIdMapper != null && !string.IsNullOrEmpty(m_strContentTypeId))
		{
			m_contentTypeId = new SPContentTypeId(m_strContentTypeId);
			if (contentTypeIdMapper.Contains(m_strContentTypeId))
			{
				sPContentTypeId = m_contentTypeId;
				m_strContentTypeId = (string)contentTypeIdMapper[m_strContentTypeId];
				m_contentTypeId = new SPContentTypeId(m_strContentTypeId);
			}
		}
		if (!flag)
		{
			return;
		}
		bool flag2 = m_id != m_parentId;
		m_id = Guid.NewGuid();
		if (guidMapper.Contains(m_taskListId))
		{
			m_taskListId = (Guid)guidMapper[m_taskListId];
		}
		if (guidMapper.Contains(m_historyListId))
		{
			m_historyListId = (Guid)guidMapper[m_historyListId];
		}
		if (m_contentTypeId != sPContentTypeId)
		{
			if (list == null || !flag2)
			{
				m_parentId = m_id;
			}
			else
			{
				SPWorkflowAssociation sPWorkflowAssociation = (list.ContentTypes[m_contentTypeId]?.Parent)?.WorkflowAssociations.GetAssociationByName(m_strName, web.Locale);
				if (sPWorkflowAssociation != null && m_baseId == sPWorkflowAssociation.BaseId)
				{
					m_parentId = sPWorkflowAssociation.ParentAssociationId;
				}
				else
				{
					m_parentId = m_id;
				}
			}
		}
		m_author = currentUserId;
	}

	private DateTime retrieveSchemaDateTime(SPWorkflowAssociationCollection.Schema schemaIndex)
	{
		return SPUtility.CreateDateTimeFromSqlString((string)retrieveSchema(schemaIndex));
	}

	private Guid retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema schemaIndex)
	{
		return SPUtility.ObjectToGuid(retrieveSchema(schemaIndex));
	}

	private object retrieveSchema(SPWorkflowAssociationCollection.Schema schemaIndex)
	{
		m_createdProp[(int)schemaIndex] = true;
		if (!m_bDataInitialized)
		{
			FetchData();
		}
		if (m_arrData == null)
		{
			throw new ArgumentNullException();
		}
		return m_arrData[(uint)schemaIndex, m_index];
	}

	[ClientCallableExceptionConstraint(FixedId = "0", Condition = "This association is on an external data list", ErrorType = typeof(NotSupportedException))]
	[ClientCallableMethod(ReturnThisObjectState = true)]
	internal void Update()
	{
		if (m_templates == null)
		{
			return;
		}
		m_associationIdToFetch = Id;
		try
		{
			m_templates.Update(this);
		}
		finally
		{
			m_bDataInitialized = false;
		}
	}

	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	internal void Delete()
	{
		if (m_templates != null)
		{
			m_templates.Remove(Id);
		}
	}

	private void FetchData()
	{
		try
		{
			uint columnCount = 0u;
			uint rowCount = 0u;
			object variantAssociation = null;
			m_templates.GetAssociation(m_associationIdToFetch, out columnCount, out rowCount, out variantAssociation);
			if (variantAssociation == null)
			{
				throw new ArgumentNullException();
			}
			m_arrData = (object[,])variantAssociation;
			m_index = 0u;
		}
		finally
		{
			m_bDataInitialized = true;
			for (int i = 0; i < 23; i++)
			{
				m_createdProp[i] = false;
				m_updatedProp[i] = false;
			}
		}
	}

	int IComparer.Compare(object o1, object o2)
	{
		SPWorkflowAssociation sPWorkflowAssociation = (SPWorkflowAssociation)o1;
		SPWorkflowAssociation sPWorkflowAssociation2 = (SPWorkflowAssociation)o2;
		if (sPWorkflowAssociation == null && sPWorkflowAssociation2 == null)
		{
			return 0;
		}
		if (sPWorkflowAssociation == null)
		{
			return -1;
		}
		if (sPWorkflowAssociation2 == null)
		{
			return 1;
		}
		return string.Compare(sPWorkflowAssociation.InternalName, sPWorkflowAssociation2.InternalName, ignoreCase: false, CultureInfo.InvariantCulture);
	}
}
