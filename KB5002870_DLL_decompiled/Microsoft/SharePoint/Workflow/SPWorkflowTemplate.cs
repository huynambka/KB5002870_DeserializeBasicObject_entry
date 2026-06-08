using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

[ClientCallableType(Name = "WorkflowTemplate", ServerTypeId = "{36de6dbb-60d6-4131-b47f-e895798e1e93}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/workflowtemplates({workflowtemplateid})")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPWorkflowTemplate : SPAutoSerializingObject, IComparer, ICloneable
{
	private const int k_cchNameMax = 255;

	[Persisted]
	private SPWorkflowTemplateIdSet m_templateIdSet;

	[Persisted]
	internal SPWorkflowAssociationCollection.Configuration m_configuration;

	internal string m_strName;

	[Persisted]
	internal string m_strDescription;

	[Persisted]
	private bool m_bAllowManual = true;

	[Persisted]
	internal SPBasePermissions m_bpermManual = SPBasePermissions.EditListItems;

	[Persisted]
	private bool m_bAutoStartCreate = true;

	[Persisted]
	private bool m_bAutoStartChange = true;

	[Persisted]
	private bool m_bStatusColumn = true;

	[Persisted]
	private bool m_bUseInstanceDataCompression = true;

	[Persisted]
	private bool m_bAllowAsyncManualStart;

	[Persisted]
	internal int m_autoCleanupDays = 60;

	[Persisted]
	private bool m_allowMultipleWorkflows;

	[Persisted]
	private string m_associationUrl = "";

	[Persisted]
	private string m_instantiationUrl = SPUtility.ContextLayoutsFolder + "/IniWrkflIp.aspx";

	[Persisted]
	private string m_modificationUrl;

	[Persisted]
	private string m_statusUrl = SPUtility.ContextLayoutsFolder + "/WrkStat.aspx";

	[Persisted]
	private string m_strCTIDTask;

	[Persisted]
	private bool m_bAllowDefaultContentApproval;

	[NonSerialized]
	private SPWorkflowTemplateCollection m_parentCollection;

	[NonSerialized]
	private SPContentTypeId[] m_taskContentTypes;

	private Hashtable m_htMetadata;

	[NonSerialized]
	private bool m_noTaskList;

	[NonSerialized]
	private bool m_noHistoryList;

	private int m_ownerID = -1;

	private StringCollection m_StatusChoices;

	private bool m_isPrivateTemplate;

	internal SPWorkflowTemplateIdSet TemplateIdSet => m_templateIdSet;

	internal string CanonicalId => SPObjectFactory.GetWorkflowTemplateCanonicalId(this);

	[ClientCallable]
	public Guid Id => m_templateIdSet.TemplateId;

	public Guid BaseId => m_templateIdSet.BaseId;

	[ClientCallable]
	public bool IsDeclarative
	{
		get
		{
			if (m_templateIdSet.CodeBesideAssm != null && m_templateIdSet.CodeBesideAssm.StartsWith("<Xoml"))
			{
				return m_templateIdSet.CodeBesideAssm.EndsWith(".dll>");
			}
			return false;
		}
	}

	internal bool AllowMultipleWorkflows
	{
		get
		{
			return m_allowMultipleWorkflows;
		}
		set
		{
			m_allowMultipleWorkflows = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Name => m_strName;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeUrl)]
	[ClientCallable]
	public string AssociationUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(m_associationUrl) && m_associationUrl.StartsWith("~layouts/", StringComparison.Ordinal))
			{
				return SPUtility.GetServerRelativeUrlFromPrefixedUrl(m_associationUrl);
			}
			return m_associationUrl;
		}
	}

	public string InstantiationUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(m_instantiationUrl) && m_instantiationUrl.StartsWith("~layouts/", StringComparison.Ordinal))
			{
				return SPUtility.GetServerRelativeUrlFromPrefixedUrl(m_instantiationUrl);
			}
			return m_instantiationUrl;
		}
	}

	public string ModificationUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(m_modificationUrl) && m_modificationUrl.StartsWith("~layouts/", StringComparison.Ordinal))
			{
				return SPUtility.GetServerRelativeUrlFromPrefixedUrl(m_modificationUrl);
			}
			return m_modificationUrl;
		}
	}

	public string StatusUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(m_statusUrl) && m_statusUrl.StartsWith("~layouts/", StringComparison.Ordinal))
			{
				return SPUtility.GetServerRelativeUrlFromPrefixedUrl(m_statusUrl);
			}
			return m_statusUrl;
		}
	}

	public SPContentTypeId TaskListContentTypeId
	{
		get
		{
			if (m_strCTIDTask == null)
			{
				m_strCTIDTask = SPBuiltInContentTypeId.WorkflowTask.ToString();
			}
			return new SPContentTypeId(m_strCTIDTask);
		}
	}

	internal SPContentTypeId[] TaskListContentTypeIds
	{
		get
		{
			if (m_taskContentTypes == null)
			{
				m_taskContentTypes = new SPContentTypeId[1] { TaskListContentTypeId };
			}
			return m_taskContentTypes;
		}
		set
		{
			m_taskContentTypes = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableProperty(SetProperty = false)]
	public string Description
	{
		get
		{
			return m_strDescription;
		}
		set
		{
			m_strDescription = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public bool AllowManual
	{
		get
		{
			return m_bAllowManual;
		}
		set
		{
			m_bAllowManual = value;
		}
	}

	public SPBasePermissions PermissionsManual
	{
		get
		{
			return m_bpermManual;
		}
		set
		{
			m_bpermManual = value | SPBasePermissions.EditListItems;
		}
	}

	[ClientCallable(Name = "PermissionsManual")]
	internal SPBasePermissions_Client PermissionsManual_Client => new SPBasePermissions_Client(m_bpermManual);

	public int AutoCleanupDays
	{
		get
		{
			return m_autoCleanupDays;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException();
			}
			m_autoCleanupDays = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public bool AutoStartCreate
	{
		get
		{
			return m_bAutoStartCreate;
		}
		set
		{
			m_bAutoStartCreate = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public bool AutoStartChange
	{
		get
		{
			return m_bAutoStartChange;
		}
		set
		{
			m_bAutoStartChange = value;
		}
	}

	public bool AllowDefaultContentApproval
	{
		get
		{
			return m_bAllowDefaultContentApproval;
		}
		set
		{
			m_bAllowDefaultContentApproval = value;
		}
	}

	public bool StatusColumn
	{
		get
		{
			return m_bStatusColumn;
		}
		set
		{
			m_bStatusColumn = value;
		}
	}

	public bool CompressInstanceData
	{
		get
		{
			return m_bUseInstanceDataCompression;
		}
		set
		{
			m_bUseInstanceDataCompression = value;
		}
	}

	public bool AllowAsyncManualStart
	{
		get
		{
			return m_bAllowAsyncManualStart;
		}
		set
		{
			m_bAllowAsyncManualStart = value;
		}
	}

	internal Hashtable MetaData => m_htMetadata;

	internal int OwnerID
	{
		get
		{
			return m_ownerID;
		}
		set
		{
			m_ownerID = value;
		}
	}

	internal bool IsRootPublic
	{
		get
		{
			if (string.IsNullOrEmpty((string)this["Visibility"]))
			{
				return false;
			}
			return (string)this["Visibility"] == "RootPublic";
		}
	}

	public string AssociationData
	{
		get
		{
			string result = null;
			try
			{
				result = (string)this["AssociationData"];
			}
			catch
			{
			}
			return result;
		}
		set
		{
			this["AssociationData"] = value;
		}
	}

	internal SPWorkflowTemplateCollection ParentCollection
	{
		get
		{
			return m_parentCollection;
		}
		set
		{
			m_parentCollection = value;
		}
	}

	internal bool NoTaskList
	{
		get
		{
			return m_noTaskList;
		}
		set
		{
			m_noTaskList = value;
		}
	}

	internal bool NoHistoryList
	{
		get
		{
			return m_noHistoryList;
		}
		set
		{
			m_noHistoryList = value;
		}
	}

	public object this[string property]
	{
		get
		{
			return m_htMetadata[property];
		}
		set
		{
			m_htMetadata[property] = value;
		}
	}

	public string Xml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("WorkflowTemplate");
			xmlTextWriter.WriteAttributeString("Name", Name);
			xmlTextWriter.WriteAttributeString("Description", Description);
			if (AllowMultipleWorkflows)
			{
				xmlTextWriter.WriteAttributeString("AllowMultipleWorkflows", AllowMultipleWorkflows.ToString());
			}
			if (InstantiationUrl != null)
			{
				xmlTextWriter.WriteAttributeString("InstantiationUrl", InstantiationUrl);
			}
			xmlTextWriter.WriteRaw(TemplateIdSet.Xml);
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
				xmlTextWriter.WriteStartElement(text);
				try
				{
					if (text != "AssociationData")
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

	internal bool IsPrivateTemplate
	{
		get
		{
			return m_isPrivateTemplate;
		}
		set
		{
			m_isPrivateTemplate = value;
		}
	}

	internal SPWorkflowTemplate()
	{
	}

	internal SPWorkflowTemplate(string associationUrl, string instantiationUrl, string modificationUrl, string statusUrl, SPContentTypeId taskListContentTypeId, SPWorkflowTemplateIdSet templateIdSet)
	{
		if (!string.IsNullOrEmpty(associationUrl))
		{
			m_associationUrl = associationUrl;
		}
		m_instantiationUrl = instantiationUrl;
		if (!string.IsNullOrEmpty(modificationUrl))
		{
			m_modificationUrl = modificationUrl;
		}
		if (!string.IsNullOrEmpty(statusUrl))
		{
			m_statusUrl = statusUrl;
		}
		if (taskListContentTypeId != SPBuiltInContentTypeId.System)
		{
			m_strCTIDTask = taskListContentTypeId.ToString();
		}
		m_templateIdSet = templateIdSet;
		m_htMetadata = new Hashtable();
	}

	internal SPWorkflowTemplate(string name, string associationUrl, string instantiationUrl, string modificationUrl, string statusUrl, SPContentTypeId taskListContentTypeId, SPWorkflowTemplateIdSet templateIdSet)
	{
		SetName(name);
		if (!string.IsNullOrEmpty(associationUrl))
		{
			m_associationUrl = associationUrl;
		}
		m_instantiationUrl = instantiationUrl;
		if (!string.IsNullOrEmpty(modificationUrl))
		{
			m_modificationUrl = modificationUrl;
		}
		if (!string.IsNullOrEmpty(statusUrl))
		{
			m_statusUrl = statusUrl;
		}
		if (taskListContentTypeId != SPBuiltInContentTypeId.System)
		{
			m_strCTIDTask = taskListContentTypeId.ToString();
		}
		m_templateIdSet = templateIdSet;
		m_htMetadata = new Hashtable();
	}

	internal SPWorkflowTemplate(string name, string associationUrl, string instantiationUrl, string modificationUrl, string statusUrl, SPContentTypeId taskListContentTypeId, SPWorkflowTemplateIdSet templateIdSet, Hashtable metadata)
	{
		SetName(name);
		if (!string.IsNullOrEmpty(associationUrl))
		{
			m_associationUrl = associationUrl;
		}
		m_instantiationUrl = instantiationUrl;
		if (!string.IsNullOrEmpty(modificationUrl))
		{
			m_modificationUrl = modificationUrl;
		}
		if (!string.IsNullOrEmpty(statusUrl))
		{
			m_statusUrl = statusUrl;
		}
		if (taskListContentTypeId != SPBuiltInContentTypeId.System)
		{
			m_strCTIDTask = taskListContentTypeId.ToString();
		}
		m_templateIdSet = templateIdSet;
		m_htMetadata = metadata;
	}

	internal void SetName(string name)
	{
		m_strName = RectifyString(name);
	}

	internal void SetProperty(string property, string strValue)
	{
		FieldInfo fieldInfo = null;
		PropertyInfo propertyInfo = null;
		object value = null;
		Type type = null;
		propertyInfo = GetType().GetProperty(property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetProperty | BindingFlags.SetProperty);
		if (propertyInfo != null)
		{
			if (propertyInfo.CanWrite)
			{
				type = propertyInfo.PropertyType;
			}
		}
		else
		{
			fieldInfo = GetType().GetField(property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.SetField);
			if (fieldInfo != null)
			{
				type = fieldInfo.FieldType;
			}
		}
		if (type != null)
		{
			if (type.IsEnum)
			{
				type = Enum.GetUnderlyingType(type);
			}
			if (type == typeof(Guid))
			{
				value = new Guid(strValue);
			}
			else if (type == typeof(bool))
			{
				value = Convert.ToBoolean(strValue, CultureInfo.InvariantCulture);
			}
			else if (type == typeof(int))
			{
				value = Convert.ToInt32(strValue, CultureInfo.InvariantCulture);
			}
			else if (type == typeof(uint))
			{
				value = Convert.ToUInt32(strValue, CultureInfo.InvariantCulture);
			}
			else if (type == typeof(ulong))
			{
				value = SPUtility.StringToUInt64(strValue);
			}
			else if (type == typeof(long))
			{
				value = Convert.ToInt64(strValue, CultureInfo.InvariantCulture);
			}
			else
			{
				propertyInfo = null;
				fieldInfo = null;
			}
		}
		if (propertyInfo != null && propertyInfo.CanWrite)
		{
			propertyInfo.SetValue(this, value, null);
		}
		else if (fieldInfo != null)
		{
			fieldInfo.SetValue(this, value);
		}
		else
		{
			m_htMetadata[property] = strValue;
		}
	}

	internal object GetProperty(string property)
	{
		FieldInfo field = GetType().GetField(property);
		if (field != null && field.IsPublic)
		{
			return field.GetValue(this);
		}
		PropertyInfo property2 = GetType().GetProperty(property);
		if (property2 != null && property2.CanRead)
		{
			return property2.GetValue(this, null);
		}
		return m_htMetadata[property];
	}

	public StringCollection GetStatusChoices(SPWeb web)
	{
		m_StatusChoices = new StringCollection();
		string text = (string)this["StatusColumnValues"];
		if (text != null)
		{
			ReadStatusChoiceXML(text);
		}
		else
		{
			m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusNotStarted"));
			m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusFailedToStart"));
			m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusInProgress"));
			m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusFaulting"));
			m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusStoppedByUser"));
			m_StatusChoices.Add(SPResource.GetString(web.LanguageCulture, "WorkflowStatusCompleted"));
			m_StatusChoices.Add(SPResource.GetString("WorkflowStatusFailedToStartRetry"));
			m_StatusChoices.Add(SPResource.GetString("WorkflowStatusFaultingRetry"));
			m_StatusChoices.Add(string.Empty);
		}
		text = (string)this["ExtendedStatusColumnValues"];
		if (text != null)
		{
			while (m_StatusChoices.Count < 15)
			{
				m_StatusChoices.Add(string.Empty);
			}
			ReadStatusChoiceXML(text);
		}
		return m_StatusChoices;
	}

	private void ReadStatusChoiceXML(string statusXml)
	{
		if (statusXml == null)
		{
			return;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<Root>" + statusXml + "</Root>"));
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		xmlTextReader.Read();
		while (!xmlTextReader.EOF)
		{
			xmlTextReader.Read();
			if (xmlTextReader.IsStartElement() && xmlTextReader.LocalName == "StatusColumnValue")
			{
				string text = xmlTextReader.ReadString();
				if (text.Length > 100)
				{
					text.Remove(101);
				}
				m_StatusChoices.Add(text);
			}
		}
	}

	public static bool IsCategoryApplicable(string strAllCategs, string[] rgReqCateg)
	{
		if (rgReqCateg == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(strAllCategs))
		{
			strAllCategs = "List;#ContentType";
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string text = strAllCategs.ToLower(invariantCulture);
		foreach (string text2 in rgReqCateg)
		{
			if (text2 != null)
			{
				string text3 = text2.ToLower(invariantCulture);
				if (text.Equals(text3) || text.StartsWith(text3 + ";#") || text.EndsWith(";#" + text3) || text.Contains(";#" + text3 + ";#"))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static string RectifyString(string str)
	{
		if (str == null)
		{
			throw new ArgumentNullException();
		}
		str = str.Trim();
		if (str.Length <= 0)
		{
			throw new ArgumentException();
		}
		if (str.Length > 255)
		{
			str = str.Substring(0, 255);
		}
		return str;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	int IComparer.Compare(object o1, object o2)
	{
		SPWorkflowTemplate sPWorkflowTemplate = (SPWorkflowTemplate)o1;
		SPWorkflowTemplate sPWorkflowTemplate2 = (SPWorkflowTemplate)o2;
		if (sPWorkflowTemplate == null && sPWorkflowTemplate2 == null)
		{
			return 0;
		}
		if (sPWorkflowTemplate == null)
		{
			return -1;
		}
		if (sPWorkflowTemplate2 == null)
		{
			return 1;
		}
		return sPWorkflowTemplate.TemplateIdSet.TemplateId.CompareTo(sPWorkflowTemplate2.TemplateIdSet.TemplateId);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public object Clone()
	{
		return MemberwiseClone();
	}
}
