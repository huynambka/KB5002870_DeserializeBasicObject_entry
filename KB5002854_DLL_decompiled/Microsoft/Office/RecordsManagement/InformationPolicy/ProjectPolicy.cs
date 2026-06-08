using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[ClientCallableType(ServerTypeId = "EC5E0A70-0CC3-408f-A4DC-1BB3495AAC75", FactoryType = typeof(ProjectPolicyObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public class ProjectPolicy
{
	private enum ProjectPolicyCSOMPermissionType
	{
		ViewWeb,
		ManageWeb,
		UpdatePolicy
	}

	internal const string ProjectPolicyIdPropertyName = "ProjectPolicyId";

	internal const string ProjectTeamMailBoxIdPropertyName = "ExchangeTeamMailboxEmailAddress";

	internal const string nsContentTypeSync = "Microsoft.SharePoint.Taxonomy.ContentTypeSync";

	internal const string XmlAttributeContentTypeId = "ContentTypeId";

	internal const string ProjectPolicyNamePropertyName = "PolicyName";

	internal const string ProjectPolicyCTIdPropertyName = "PolicyCTId";

	internal const string ProjectIsClosedPropertyName = "SiteClosed";

	internal const string ProjectCloseDatePropertyName = "CloseDate";

	internal const string ProjectDeleteDatePropertyName = "DeleteDate";

	internal const string nsProjectPolicy = "http://schemas.microsoft.com/office/server/projectpolicy";

	internal const string DefaultXPath = "//pp:ProjectPolicy/";

	internal const string DefaultXML = "<pp:ProjectPolicy xmlns:pp='http://schemas.microsoft.com/office/server/projectpolicy' />";

	internal const string DefaultPrefix = "pp";

	internal const string LastModifiedAttribute = "LastModified";

	internal const string Days = "days";

	internal const string Months = "months";

	internal const string Years = "years";

	internal const string EmailTokenFormat = "<!--{0}-->";

	internal const string EmailTokenSiteUrl = "SiteUrl";

	internal const string EmailTokenSiteDeleteDate = "SiteDeleteDate";

	internal const string EmailTokenTeamMailboxId = "TeamMailboxId";

	internal const int NumberOfTimePeriodBeforeShowStatusBar = -3;

	internal const string TimePeriodBeforeShowStatusBar = "months";

	private const string CustomData = "<p:CustomData><Schedules nextStageId=\"{0}\"><Schedule type=\"Default\"><stages>{1}</stages></Schedule></Schedules></p:CustomData>";

	private const string CustomDataOnWorkflow = "<data stageId=\"{0}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>{1}</number><property>ProjectCreateDate</property><propertyId></propertyId><period>{2}</period></formula><action type=\"ProjectWorkflow\" id=\"{3}\"/></data>";

	private const string CustomDataOnWorkflowRecur = "<data stageId=\"{0}\" recur=\"true\" offset=\"{1}\" unit=\"{2}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>{3}</number><property>ProjectCreateDate</property><propertyId></propertyId><period>{4}</period></formula><action type=\"ProjectWorkflow\" id=\"{5}\"/></data>";

	private const string CustomDataOnClose = "<data stageId=\"{0}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>0</number><property>ProjectCloseDate</property><propertyId></propertyId><period>days</period></formula><action type=\"action\" id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Skip\"/></data>";

	private const string CustomDataOnEmailNotificationNoFollowUp = "<data stageId=\"{0}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>{1}</number><property>ProjectExpirationDate</property><propertyId></propertyId><period>{2}</period></formula><action type=\"action\" id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.EmailNotificationOnProjectDeletion\"/></data>";

	private const string CustomDataOnEmailNotificationWithFollowUp = "<data stageId=\"{0}\" recur=\"true\" offset=\"{1}\" unit=\"{2}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>{3}</number><property>ProjectExpirationDate</property><propertyId></propertyId><period>{4}</period></formula><action type=\"action\" id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.EmailNotificationOnProjectDeletion\"/></data>";

	private const string CustomDataOnProjectDeletion = "<data stageId=\"{0}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>0</number><property>ProjectExpirationDate</property><propertyId></propertyId><period>days</period></formula><action type=\"action\" id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeleteProject\"/></data>";

	private const string CloseDeleteOptionXmlName = "CloseDeleteOption";

	private const string WorkflowIdXmlName = "WorkflowId";

	private const string NumberOfTimePeriodOnWorkflowXmlName = "NumberOfTimePeriodOnWorkflow";

	private const string TimePeriodOnWorkflowXmlName = "TimePeriodOnWorkflow";

	private const string AllowWorkflowRecurXmlName = "AllowWorkflowRecur";

	private const string NumberOfTimePeriodOnWorkflowRecurXmlName = "NumberOfTimePeriodOnWorkflowRecur";

	private const string TimePeriodOnWorkflowRecurXmlName = "TimePeriodOnWorkflowRecur";

	private const string NumberOfTimePeriodOnCloseXmlName = "NumberOfTimePeriodOnClose";

	private const string TimePeriodOnCloseXmlName = "TimePeriodOnClose";

	private const string FieldNameOnDeleteXmlName = "FieldNameOnDelete";

	private const string NumberOfTimePeriodOnDeleteXmlName = "NumberOfTimePeriodOnDelete";

	private const string TimePeriodOnDeleteXmlName = "TimePeriodOnDelete";

	private const string AllowEmailNotificationXmlName = "AllowEmailNotification";

	private const string NumberOfTimePeriodOnEmailNotificationXmlName = "NumberOfTimePeriodOnEmailNotification";

	private const string TimePeriodOnEmailNotificationXmlName = "TimePeriodOnEmailNotification";

	private const string AllowEmailFollowUpXmlName = "AllowEmailFollowUp";

	private const string NumberOfTimePeriodOnEmailFollowUpXmlName = "NumberOfTimePeriodOnEmailFollowUp";

	private const string TimePeriodOnEmailFollowUpXmlName = "TimePeriodOnEmailFollowUp";

	private const string AllowPostponeXmlName = "AllowPostpone";

	private const string NumberOfTimePeriodOnPostponeXmlName = "NumberOfTimePeriodOnPostpone";

	private const string TimePeriodOnPostponeXmlName = "TimePeriodOnPostpone";

	private const string CloseToReadOnlyXmlName = "CloseToReadOnly";

	private const string EmailSubjectXmlName = "EmailSubject";

	private const string EmailBodyXmlName = "EmailBody";

	private const string EmailBodyWithTeamMailboxXmlName = "EmailBodyWithTeamMailbox";

	private Policy policy;

	private SPContentType contentType;

	private string strXml = string.Empty;

	private DateTime lastModified = DateTime.MinValue;

	internal static DateTime ProjectDeleteDateNone = DateTime.MaxValue;

	private ProjectClosureDeletionOption closeDeleteOption;

	private string workflowId;

	private int numberOfTimePeriodOnWorkflow;

	private string timePeriodOnWorkflow;

	private bool allowWorkflowRecur;

	private int numberOfTimePeriodOnWorkflowRecur;

	private string timePeriodOnWorkflowRecur;

	private int numberOfTimePeriodOnClose;

	private string timePeriodOnClose;

	private string fieldNameOnDelete;

	private int numberOfTimePeriodOnDelete;

	private string timePeriodOnDelete;

	private bool allowEmailNotification;

	private int numberOfTimePeriodOnEmailNotification;

	private string timePeriodOnEmailNotification;

	private bool allowEmailFollowUp;

	private int numberOfTimePeriodOnEmailFollowUp;

	private string timePeriodOnEmailFollowUp;

	private bool allowPostpone;

	private int numberOfTimePeriodOnPostpone;

	private string timePeriodOnPostpone;

	private bool closeToReadOnly;

	private string emailSubject;

	private string emailBody;

	private string emailBodyWithTeamMailbox;

	internal SPContentTypeId ContentTypeId => contentType.Id;

	internal unsafe bool IsSyndicatedPolicy
	{
		get
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			bool result = false;
			string text = contentType.XmlDocuments["Microsoft.SharePoint.Taxonomy.ContentTypeSync"];
			if (!string.IsNullOrEmpty(text))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using XmlReader reader = XmlReader.Create(new StringReader(text));
				xmlDocument.Load(reader);
				XmlAttribute xmlAttribute = xmlDocument.DocumentElement.Attributes["ContentTypeId"];
				if (xmlAttribute != null)
				{
					try
					{
						SPContentTypeId val = default(SPContentTypeId);
						((SPContentTypeId)(ref val))._002Ector(xmlAttribute.Value);
						object obj = contentType.Id;
						result = ((object)(*(SPContentTypeId*)(&val))/*cast due to .constrained prefix*/).Equals(obj);
					}
					catch (ArgumentException)
					{
						result = false;
					}
				}
			}
			return result;
		}
	}

	internal ProjectClosureDeletionOption CloseDeleteOption
	{
		get
		{
			return closeDeleteOption;
		}
		set
		{
			closeDeleteOption = value;
		}
	}

	internal string WorkflowId
	{
		get
		{
			return workflowId;
		}
		set
		{
			workflowId = value;
		}
	}

	internal int NumberOfTimePeriodOnWorkflow
	{
		get
		{
			return numberOfTimePeriodOnWorkflow;
		}
		set
		{
			numberOfTimePeriodOnWorkflow = value;
		}
	}

	internal string TimePeriodOnWorkflow
	{
		get
		{
			return timePeriodOnWorkflow;
		}
		set
		{
			timePeriodOnWorkflow = value;
		}
	}

	internal bool AllowWorkflowRecur
	{
		get
		{
			return allowWorkflowRecur;
		}
		set
		{
			allowWorkflowRecur = value;
		}
	}

	internal int NumberOfTimePeriodOnWorkflowRecur
	{
		get
		{
			return numberOfTimePeriodOnWorkflowRecur;
		}
		set
		{
			numberOfTimePeriodOnWorkflowRecur = value;
		}
	}

	internal string TimePeriodOnWorkflowRecur
	{
		get
		{
			return timePeriodOnWorkflowRecur;
		}
		set
		{
			timePeriodOnWorkflowRecur = value;
		}
	}

	internal int NumberOfTimePeriodOnClose
	{
		get
		{
			return numberOfTimePeriodOnClose;
		}
		set
		{
			numberOfTimePeriodOnClose = value;
		}
	}

	internal string TimePeriodOnClose
	{
		get
		{
			return timePeriodOnClose;
		}
		set
		{
			timePeriodOnClose = value;
		}
	}

	internal string FieldNameOnDelete
	{
		get
		{
			return fieldNameOnDelete;
		}
		set
		{
			fieldNameOnDelete = value;
		}
	}

	internal int NumberOfTimePeriodOnDelete
	{
		get
		{
			return numberOfTimePeriodOnDelete;
		}
		set
		{
			numberOfTimePeriodOnDelete = value;
		}
	}

	internal string TimePeriodOnDelete
	{
		get
		{
			return timePeriodOnDelete;
		}
		set
		{
			timePeriodOnDelete = value;
		}
	}

	internal bool AllowEmailNotification
	{
		get
		{
			return allowEmailNotification;
		}
		set
		{
			allowEmailNotification = value;
		}
	}

	internal int NumberOfTimePeriodOnEmailNotification
	{
		get
		{
			return numberOfTimePeriodOnEmailNotification;
		}
		set
		{
			numberOfTimePeriodOnEmailNotification = value;
		}
	}

	internal string TimePeriodOnEmailNotification
	{
		get
		{
			return timePeriodOnEmailNotification;
		}
		set
		{
			timePeriodOnEmailNotification = value;
		}
	}

	internal bool AllowEmailFollowUp
	{
		get
		{
			return allowEmailFollowUp;
		}
		set
		{
			allowEmailFollowUp = value;
		}
	}

	internal int NumberOfTimePeriodOnEmailFollowUp
	{
		get
		{
			return numberOfTimePeriodOnEmailFollowUp;
		}
		set
		{
			numberOfTimePeriodOnEmailFollowUp = value;
		}
	}

	internal string TimePeriodOnEmailFollowUp
	{
		get
		{
			return timePeriodOnEmailFollowUp;
		}
		set
		{
			timePeriodOnEmailFollowUp = value;
		}
	}

	internal bool AllowPostpone
	{
		get
		{
			return allowPostpone;
		}
		set
		{
			allowPostpone = value;
		}
	}

	internal int NumberOfTimePeriodOnPostpone
	{
		get
		{
			return numberOfTimePeriodOnPostpone;
		}
		set
		{
			numberOfTimePeriodOnPostpone = value;
		}
	}

	internal string TimePeriodOnPostpone
	{
		get
		{
			return timePeriodOnPostpone;
		}
		set
		{
			timePeriodOnPostpone = value;
		}
	}

	internal bool CloseToReadOnly
	{
		get
		{
			return closeToReadOnly;
		}
		set
		{
			closeToReadOnly = value;
		}
	}

	internal string CanonicalId => ProjectPolicyObjectFactory.GetCanonicalId(this);

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Name
	{
		get
		{
			return policy.Name;
		}
		internal set
		{
			policy.Name = value;
			contentType.Name = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Description
	{
		get
		{
			return policy.Description;
		}
		internal set
		{
			policy.Description = value;
			contentType.Description = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string EmailSubject
	{
		get
		{
			string resourceString = emailSubject;
			if (string.IsNullOrEmpty(resourceString))
			{
				resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.ProjectPolicyEmailNotificationSubject);
			}
			return resourceString;
		}
		set
		{
			emailSubject = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string EmailBody
	{
		get
		{
			return emailBody;
		}
		set
		{
			emailBody = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string EmailBodyWithTeamMailbox
	{
		get
		{
			return emailBodyWithTeamMailbox;
		}
		set
		{
			emailBodyWithTeamMailbox = value;
		}
	}

	internal ProjectPolicy(SPContentType ct)
	{
		contentType = ct;
		policy = Policy.GetPolicy(ct, overwriteStaleSiteCollectionPolicy: false);
		if (contentType != null)
		{
			strXml = contentType.XmlDocuments["http://schemas.microsoft.com/office/server/projectpolicy"];
		}
		else
		{
			strXml = string.Empty;
		}
		Initialize();
	}

	internal static ProjectPolicy CreateProjectPolicy(SPSite site, string name)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		ULS.SendTraceTag(4208094u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Creating project policy {0} on site {1}.", name, site.Url);
		ProjectPolicy projectPolicy = null;
		SPContentTypeCollection contentTypes = site.RootWeb.ContentTypes;
		SPContentType val = contentTypes[DlcContentTypeIds.ProjectPolicy];
		SPContentType val2 = new SPContentType(val, contentTypes, name);
		val2 = contentTypes.Add(val2);
		val2.Group = val.Group;
		val2.Hidden = true;
		val2.Update();
		Policy.CreatePolicy(val2, null);
		projectPolicy = new ProjectPolicy(val2);
		ULS.SendTraceTag(4035487u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully created project policy {0} on site {1}.", name, site.Url);
		return projectPolicy;
	}

	internal static void DeleteProjectPolicy(SPSite site, SPList projectPolicyItemList, ProjectPolicy projectPolicy)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(4208095u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Deleting project policy {0} on site {1}.", projectPolicy.Name, site.Url);
		if (projectPolicyItemList != null)
		{
			SPContentTypeCollection contentTypes = projectPolicyItemList.ContentTypes;
			SPContentType val = contentTypes[projectPolicy.Name];
			if (val != null)
			{
				contentTypes.Delete(val.Id);
			}
		}
		site.RootWeb.ContentTypes.Delete(projectPolicy.ContentTypeId);
		ULS.SendTraceTag(4035488u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully deleted project policy {0} on site {1}.", projectPolicy.Name, site.Url);
	}

	internal static ProjectPolicy GetProjectPolicy(SPContentType ct)
	{
		ProjectPolicy projectPolicy = null;
		return new ProjectPolicy(ct);
	}

	internal static List<ProjectPolicy> GetProjectPolicyCollection(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		return GetProjectPolicyCollection(site.RootWeb);
	}

	internal unsafe static List<ProjectPolicy> GetProjectPolicyCollection(SPWeb web)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)web, "web");
		List<ProjectPolicy> list = new List<ProjectPolicy>();
		foreach (SPContentType item in (SPBaseCollection)web.AvailableContentTypes)
		{
			SPContentType val = item;
			SPContentTypeId id = val.Id;
			if (((SPContentTypeId)(ref id)).IsChildOf(DlcContentTypeIds.ProjectPolicy))
			{
				object obj = DlcContentTypeIds.ProjectPolicy;
				if (!((object)(*(SPContentTypeId*)(&id))/*cast due to .constrained prefix*/).Equals(obj))
				{
					ProjectPolicy projectPolicy = GetProjectPolicy(val);
					list.Add(projectPolicy);
				}
			}
		}
		return list;
	}

	private void Initialize()
	{
		if (!string.IsNullOrEmpty(strXml))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using XmlReader reader = XmlReader.Create(new StringReader(strXml));
			xmlDocument.Load(reader);
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("pp", "http://schemas.microsoft.com/office/server/projectpolicy");
			closeDeleteOption = GetCloseDeleteOptionXmlElement(xmlDocument, xmlNamespaceManager);
			workflowId = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "WorkflowId", string.Empty);
			numberOfTimePeriodOnWorkflow = GetIntegerXmlElement(xmlDocument, xmlNamespaceManager, "NumberOfTimePeriodOnWorkflow", 0);
			timePeriodOnWorkflow = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "TimePeriodOnWorkflow", "months");
			allowWorkflowRecur = GetBooleanXmlElement(xmlDocument, xmlNamespaceManager, "AllowWorkflowRecur", defaultValue: false);
			numberOfTimePeriodOnWorkflowRecur = GetIntegerXmlElement(xmlDocument, xmlNamespaceManager, "NumberOfTimePeriodOnWorkflowRecur", 0);
			timePeriodOnWorkflowRecur = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "TimePeriodOnWorkflowRecur", "months");
			numberOfTimePeriodOnClose = GetIntegerXmlElement(xmlDocument, xmlNamespaceManager, "NumberOfTimePeriodOnClose", 0);
			timePeriodOnClose = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "TimePeriodOnClose", "years");
			fieldNameOnDelete = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "FieldNameOnDelete", ProjectPolicyFieldNames.ProjectCloseDate);
			numberOfTimePeriodOnDelete = GetIntegerXmlElement(xmlDocument, xmlNamespaceManager, "NumberOfTimePeriodOnDelete", 0);
			timePeriodOnDelete = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "TimePeriodOnDelete", "months");
			allowEmailNotification = GetBooleanXmlElement(xmlDocument, xmlNamespaceManager, "AllowEmailNotification", defaultValue: true);
			numberOfTimePeriodOnEmailNotification = GetIntegerXmlElement(xmlDocument, xmlNamespaceManager, "NumberOfTimePeriodOnEmailNotification", 3);
			timePeriodOnEmailNotification = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "TimePeriodOnEmailNotification", "months");
			allowEmailFollowUp = GetBooleanXmlElement(xmlDocument, xmlNamespaceManager, "AllowEmailFollowUp", defaultValue: true);
			numberOfTimePeriodOnEmailFollowUp = GetIntegerXmlElement(xmlDocument, xmlNamespaceManager, "NumberOfTimePeriodOnEmailFollowUp", 14);
			timePeriodOnEmailFollowUp = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "TimePeriodOnEmailFollowUp", "days");
			allowPostpone = GetBooleanXmlElement(xmlDocument, xmlNamespaceManager, "AllowPostpone", defaultValue: true);
			numberOfTimePeriodOnPostpone = GetIntegerXmlElement(xmlDocument, xmlNamespaceManager, "NumberOfTimePeriodOnPostpone", 1);
			timePeriodOnPostpone = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "TimePeriodOnPostpone", "months");
			closeToReadOnly = GetBooleanXmlElement(xmlDocument, xmlNamespaceManager, "CloseToReadOnly", defaultValue: false);
			emailSubject = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "EmailSubject", string.Empty);
			emailBody = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "EmailBody", string.Empty);
			emailBodyWithTeamMailbox = GetStringXmlElement(xmlDocument, xmlNamespaceManager, "EmailBodyWithTeamMailbox", string.Empty);
			return;
		}
		closeDeleteOption = ProjectClosureDeletionOption.NoCloseDelete;
		workflowId = string.Empty;
		numberOfTimePeriodOnWorkflow = 0;
		timePeriodOnWorkflow = "months";
		allowWorkflowRecur = false;
		numberOfTimePeriodOnWorkflowRecur = 0;
		timePeriodOnWorkflowRecur = "months";
		numberOfTimePeriodOnClose = 0;
		timePeriodOnClose = "years";
		fieldNameOnDelete = ProjectPolicyFieldNames.ProjectCloseDate;
		numberOfTimePeriodOnDelete = 0;
		timePeriodOnDelete = "months";
		allowEmailNotification = true;
		numberOfTimePeriodOnEmailNotification = 3;
		timePeriodOnEmailNotification = "months";
		allowEmailFollowUp = true;
		numberOfTimePeriodOnEmailFollowUp = 14;
		timePeriodOnEmailFollowUp = "days";
		allowPostpone = true;
		numberOfTimePeriodOnPostpone = 1;
		timePeriodOnPostpone = "months";
		closeToReadOnly = false;
		emailSubject = string.Empty;
		emailBody = string.Empty;
		emailBodyWithTeamMailbox = string.Empty;
	}

	internal void Save()
	{
		XmlDocument xmlDocument = new XmlDocument();
		CommonUtility.LoadXmlString(xmlDocument, "<pp:ProjectPolicy xmlns:pp='http://schemas.microsoft.com/office/server/projectpolicy' />");
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("LastModified");
		documentElement.Attributes.Append(xmlAttribute);
		lastModified = DateTime.UtcNow;
		xmlAttribute.Value = lastModified.ToString(CultureInfo.InvariantCulture);
		AddCloseDeleteOptionXmlElement(xmlDocument, documentElement, closeDeleteOption);
		AddStringXmlElement(xmlDocument, documentElement, "WorkflowId", workflowId);
		AddIntegerXmlElement(xmlDocument, documentElement, "NumberOfTimePeriodOnWorkflow", numberOfTimePeriodOnWorkflow);
		AddStringXmlElement(xmlDocument, documentElement, "TimePeriodOnWorkflow", timePeriodOnWorkflow);
		AddBooleanXmlElement(xmlDocument, documentElement, "AllowWorkflowRecur", allowWorkflowRecur);
		AddIntegerXmlElement(xmlDocument, documentElement, "NumberOfTimePeriodOnWorkflowRecur", numberOfTimePeriodOnWorkflowRecur);
		AddStringXmlElement(xmlDocument, documentElement, "TimePeriodOnWorkflowRecur", timePeriodOnWorkflowRecur);
		AddIntegerXmlElement(xmlDocument, documentElement, "NumberOfTimePeriodOnClose", numberOfTimePeriodOnClose);
		AddStringXmlElement(xmlDocument, documentElement, "TimePeriodOnClose", timePeriodOnClose);
		AddStringXmlElement(xmlDocument, documentElement, "FieldNameOnDelete", fieldNameOnDelete);
		AddIntegerXmlElement(xmlDocument, documentElement, "NumberOfTimePeriodOnDelete", numberOfTimePeriodOnDelete);
		AddStringXmlElement(xmlDocument, documentElement, "TimePeriodOnDelete", timePeriodOnDelete);
		AddBooleanXmlElement(xmlDocument, documentElement, "AllowEmailNotification", allowEmailNotification);
		AddIntegerXmlElement(xmlDocument, documentElement, "NumberOfTimePeriodOnEmailNotification", numberOfTimePeriodOnEmailNotification);
		AddStringXmlElement(xmlDocument, documentElement, "TimePeriodOnEmailNotification", timePeriodOnEmailNotification);
		AddBooleanXmlElement(xmlDocument, documentElement, "AllowEmailFollowUp", allowEmailFollowUp);
		AddIntegerXmlElement(xmlDocument, documentElement, "NumberOfTimePeriodOnEmailFollowUp", numberOfTimePeriodOnEmailFollowUp);
		AddStringXmlElement(xmlDocument, documentElement, "TimePeriodOnEmailFollowUp", timePeriodOnEmailFollowUp);
		AddBooleanXmlElement(xmlDocument, documentElement, "AllowPostpone", allowPostpone);
		AddIntegerXmlElement(xmlDocument, documentElement, "NumberOfTimePeriodOnPostpone", numberOfTimePeriodOnPostpone);
		AddStringXmlElement(xmlDocument, documentElement, "TimePeriodOnPostpone", timePeriodOnPostpone);
		AddBooleanXmlElement(xmlDocument, documentElement, "CloseToReadOnly", closeToReadOnly);
		AddStringXmlElement(xmlDocument, documentElement, "EmailSubject", emailSubject);
		AddStringXmlElement(xmlDocument, documentElement, "EmailBody", emailBody);
		AddStringXmlElement(xmlDocument, documentElement, "EmailBodyWithTeamMailbox", emailBodyWithTeamMailbox);
		contentType.XmlDocuments.Delete("http://schemas.microsoft.com/office/server/projectpolicy");
		contentType.XmlDocuments.Add(xmlDocument);
	}

	internal void Update()
	{
		policy.Update();
		UpdatePolicyItem();
	}

	private void UpdatePolicyItem()
	{
		PolicyFeatureCollection featureList = PolicyCatalog.FeatureList;
		PolicyFeature policyFeature = featureList[Expiration.PolicyId];
		PolicyItem policyItem = policy.Items[policyFeature.Id];
		string customData = GetCustomData();
		if (CloseDeleteOption != ProjectClosureDeletionOption.NoCloseDelete)
		{
			if (policyItem == null)
			{
				policy.Items.Add(policyFeature.Id, customData);
			}
			else if (policyItem.CustomData != customData)
			{
				policyItem.CustomData = customData;
				policyItem.Update();
			}
		}
		else if (policyItem != null)
		{
			policy.Items.Delete(policyFeature.Id);
		}
	}

	internal string GetCustomData()
	{
		string result = string.Empty;
		if (CloseDeleteOption != ProjectClosureDeletionOption.NoCloseDelete)
		{
			int num = 1;
			StringBuilder stringBuilder = new StringBuilder();
			if (CloseDeleteOption == ProjectClosureDeletionOption.Workflow)
			{
				if (AllowWorkflowRecur)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<data stageId=\"{0}\" recur=\"true\" offset=\"{1}\" unit=\"{2}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>{3}</number><property>ProjectCreateDate</property><propertyId></propertyId><period>{4}</period></formula><action type=\"ProjectWorkflow\" id=\"{5}\"/></data>", num, NumberOfTimePeriodOnWorkflowRecur, TimePeriodOnWorkflowRecur, NumberOfTimePeriodOnWorkflow, TimePeriodOnWorkflow, WorkflowId));
					num++;
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<data stageId=\"{0}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>0</number><property>ProjectCloseDate</property><propertyId></propertyId><period>days</period></formula><action type=\"action\" id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Skip\"/></data>", new object[1] { num }));
				}
				else
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<data stageId=\"{0}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>{1}</number><property>ProjectCreateDate</property><propertyId></propertyId><period>{2}</period></formula><action type=\"ProjectWorkflow\" id=\"{3}\"/></data>", num, NumberOfTimePeriodOnWorkflow, TimePeriodOnWorkflow, WorkflowId));
				}
				num++;
			}
			if (AllowEmailNotification)
			{
				if (AllowEmailFollowUp)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<data stageId=\"{0}\" recur=\"true\" offset=\"{1}\" unit=\"{2}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>{3}</number><property>ProjectExpirationDate</property><propertyId></propertyId><period>{4}</period></formula><action type=\"action\" id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.EmailNotificationOnProjectDeletion\"/></data>", num, NumberOfTimePeriodOnEmailFollowUp, TimePeriodOnEmailFollowUp, -1 * NumberOfTimePeriodOnEmailNotification, TimePeriodOnEmailNotification));
				}
				else
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<data stageId=\"{0}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>{1}</number><property>ProjectExpirationDate</property><propertyId></propertyId><period>{2}</period></formula><action type=\"action\" id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.EmailNotificationOnProjectDeletion\"/></data>", new object[3]
					{
						num,
						-1 * NumberOfTimePeriodOnEmailNotification,
						TimePeriodOnEmailNotification
					}));
				}
				num++;
			}
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<data stageId=\"{0}\"><formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\"><number>0</number><property>ProjectExpirationDate</property><propertyId></propertyId><period>days</period></formula><action type=\"action\" id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeleteProject\"/></data>", new object[1] { num }));
			num++;
			result = string.Format(CultureInfo.InvariantCulture, "<p:CustomData><Schedules nextStageId=\"{0}\"><Schedule type=\"Default\"><stages>{1}</stages></Schedule></Schedules></p:CustomData>", new object[2]
			{
				num,
				stringBuilder.ToString()
			});
		}
		return result;
	}

	internal DateTime? ComputeProjectDeleteDate(SPListItem item)
	{
		return ComputeNextDate(item, FieldNameOnDelete, NumberOfTimePeriodOnDelete, TimePeriodOnDelete);
	}

	internal static DateTime? ComputeNextDate(SPListItem item, string fieldName, int number, string period)
	{
		DateTime? result = null;
		if (item != null)
		{
			object obj = null;
			if (((SPItem)item).Fields.ContainsField(fieldName))
			{
				obj = ((SPItem)item)[fieldName];
			}
			if (obj != null)
			{
				DateTime current = (DateTime)obj;
				result = ComputeNextDate(current, number, period);
			}
		}
		return result;
	}

	internal static DateTime ComputeNextDate(DateTime current, int number, string period)
	{
		DateTime result = current;
		switch (period)
		{
		case "days":
			result = current.AddDays(number);
			break;
		case "months":
			result = current.AddMonths(number);
			break;
		case "years":
			result = current.AddYears(number);
			break;
		}
		return result;
	}

	internal static bool GetBooleanXmlElement(XmlDocument doc, XmlNamespaceManager nsmgr, string name, bool defaultValue)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.SelectSingleNode("//pp:ProjectPolicy/" + name, nsmgr);
		bool result = defaultValue;
		if (xmlNode != null)
		{
			result = bool.TrueString.Equals(xmlNode.InnerText, StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}

	internal static void AddBooleanXmlElement(XmlDocument doc, XmlElement element, string name, bool value)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, name, null);
		xmlNode.InnerText = (value ? bool.TrueString : bool.FalseString);
		element.AppendChild(xmlNode);
	}

	internal static string GetStringXmlElement(XmlDocument doc, XmlNamespaceManager nsmgr, string name, string defaultValue)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.SelectSingleNode("//pp:ProjectPolicy/" + name, nsmgr);
		string result = defaultValue;
		if (xmlNode != null)
		{
			result = xmlNode.InnerText;
		}
		return result;
	}

	internal static void AddStringXmlElement(XmlDocument doc, XmlElement element, string name, string value)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, name, null);
		xmlNode.InnerText = value ?? string.Empty;
		element.AppendChild(xmlNode);
	}

	internal static int GetIntegerXmlElement(XmlDocument doc, XmlNamespaceManager nsmgr, string name, int defaultValue)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.SelectSingleNode("//pp:ProjectPolicy/" + name, nsmgr);
		int result = defaultValue;
		if (xmlNode != null && !int.TryParse(xmlNode.InnerText, out result))
		{
			result = defaultValue;
		}
		return result;
	}

	internal static void AddIntegerXmlElement(XmlDocument doc, XmlElement element, string name, int value)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, name, null);
		xmlNode.InnerText = value.ToString(NumberFormatInfo.InvariantInfo);
		element.AppendChild(xmlNode);
	}

	internal static ProjectClosureDeletionOption GetCloseDeleteOptionXmlElement(XmlDocument doc, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		XmlNode xmlNode = doc.SelectSingleNode("//pp:ProjectPolicy/CloseDeleteOption", nsmgr);
		ProjectClosureDeletionOption result = ProjectClosureDeletionOption.NoCloseDelete;
		if (xmlNode != null)
		{
			result = (ProjectClosureDeletionOption)Enum.Parse(typeof(ProjectClosureDeletionOption), xmlNode.InnerText);
		}
		return result;
	}

	internal static void AddCloseDeleteOptionXmlElement(XmlDocument doc, XmlElement element, ProjectClosureDeletionOption value)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, "CloseDeleteOption", null);
		xmlNode.InnerText = Enum.Format(typeof(ProjectClosureDeletionOption), value, "g");
		element.AppendChild(xmlNode);
	}

	private static bool DoesProjectPolicyExistInWeb(SPWeb web, ProjectPolicy projectPolicy)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)web, "web");
		CommonUtilities.ConfirmNotNull((object)projectPolicy, "projectPolicy");
		return web.AvailableContentTypes[projectPolicy.ContentTypeId] != null;
	}

	private static SPList GetProjectPolicyItemList(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull((object)web, "web");
		return ProjectPolicyItemListUtility.GetProjectPolicyItemList(web.Site);
	}

	private static SPListItem GetProjectPolicyItem(SPWeb web)
	{
		SPListItem result = null;
		SPList projectPolicyItemList = GetProjectPolicyItemList(web);
		if (projectPolicyItemList != null)
		{
			result = ProjectPolicyItemListUtility.GetProjectPolicyItemWithProjectWebGuid(projectPolicyItemList, web.ID);
		}
		return result;
	}

	internal static void DeleteProjectPolicy(SPSite site, ProjectPolicy projectPolicy)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		CommonUtilities.ConfirmNotNull((object)projectPolicy, "projectPolicy");
		SPList projectPolicyItemList = ProjectPolicyItemListUtility.GetProjectPolicyItemList(site);
		DeleteProjectPolicy(site, projectPolicyItemList, projectPolicy);
	}

	internal static void LockSiteAsArchived(SPSite site)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			site.Archived = true;
		});
	}

	internal static void UnlockArchivedSite(SPSite site)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			site.Archived = false;
		});
	}

	internal static void UpdateWebProperties(SPWeb web, DateTime closeDate, DateTime deleteDate, bool isClosed)
	{
		UpdateWebProperties(web, closeDate, deleteDate, isClosed, null, null);
	}

	internal static void UpdateWebProperties(SPWeb web, DateTime closeDate, DateTime deleteDate, bool isClosed, string policyName, string policyCTId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, (CodeToRun)delegate
		{
			Hashtable allProperties = web.AllProperties;
			UpdateDateTimeWebProperty(allProperties, closeDate, "CloseDate");
			UpdateDateTimeWebProperty(allProperties, deleteDate, "DeleteDate");
			allProperties["SiteClosed"] = (isClosed ? bool.TrueString : bool.FalseString);
			if (!string.IsNullOrEmpty(policyName))
			{
				allProperties["PolicyName"] = policyName;
			}
			if (!string.IsNullOrEmpty(policyCTId))
			{
				allProperties["PolicyCTId"] = policyCTId;
			}
			CommonUtility.UpdateWebWithACPPermissions(web);
			UpdateProjectPolicyCache(web, deleteDate);
		});
	}

	private static void UpdateDateTimeWebProperty(Hashtable properties, DateTime value, string propertyName)
	{
		if (DateTime.MaxValue != value)
		{
			if (DateTime.MinValue == value)
			{
				properties.Remove(propertyName);
			}
			else
			{
				properties[propertyName] = value.ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	private static void UpdateProjectPolicyCache(SPWeb web, DateTime deleteDate)
	{
		if (DateTime.MaxValue != deleteDate)
		{
			if (DateTime.MinValue == deleteDate)
			{
				ProjectPolicyCache.Cache.SetDeleteDate(web, ProjectDeleteDateNone);
			}
			else
			{
				ProjectPolicyCache.Cache.SetDeleteDate(web, deleteDate);
			}
		}
	}

	internal static void RemoveWebProperties(SPWeb web)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, (CodeToRun)delegate
		{
			Hashtable allProperties = web.AllProperties;
			allProperties.Remove("PolicyName");
			allProperties.Remove("PolicyCTId");
			allProperties.Remove("CloseDate");
			allProperties.Remove("DeleteDate");
			CommonUtility.UpdateWebWithACPPermissions(web);
			UpdateProjectPolicyCache(web, DateTime.MinValue);
		});
	}

	internal static void EnsureWebPropertiesIndexed(SPWeb web)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, (CodeToRun)delegate
		{
			if (!web.IndexedPropertyKeys.Contains("SiteClosed"))
			{
				web.IndexedPropertyKeys.Add("SiteClosed");
				CommonUtility.UpdateWebWithACPPermissions(web);
			}
		});
	}

	private static void CheckPermissionForCSOM(SPWeb web, ProjectPolicyCSOMPermissionType operationType)
	{
		CommonUtilities.ConfirmNotNull((object)web, "web");
		bool flag = false;
		if ((web.Site.Archived ? (web.Site.UserIsSiteAdminInSystem ? 1 : 0) : (operationType switch
		{
			ProjectPolicyCSOMPermissionType.ViewWeb => ((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)1) ? 1 : 0, 
			ProjectPolicyCSOMPermissionType.ManageWeb => ((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)1073741824) ? 1 : 0, 
			_ => web.UserIsSiteAdmin ? 1 : 0, 
		})) == 0)
		{
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SiteNotShared", new object[0]));
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void SavePolicy()
	{
		CheckPermissionForCSOM(contentType.ParentWeb, ProjectPolicyCSOMPermissionType.UpdatePolicy);
		Save();
		Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Web is null.")]
	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static List<ProjectPolicy> GetProjectPolicies([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web)
	{
		CheckPermissionForCSOM(web, ProjectPolicyCSOMPermissionType.ManageWeb);
		return GetProjectPolicyCollection(web);
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Web is null.")]
	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static ProjectPolicy GetCurrentlyAppliedProjectPolicyOnWeb([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web)
	{
		CheckPermissionForCSOM(web, ProjectPolicyCSOMPermissionType.ManageWeb);
		ProjectPolicy result = null;
		SPListItem projectPolicyItem = GetProjectPolicyItem(web);
		if (projectPolicyItem != null)
		{
			SPContentType val = projectPolicyItem.ContentType;
			SPContentType parent = val.Parent;
			result = GetProjectPolicy(parent);
		}
		return result;
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Web is null or ProjectPolicy is null.")]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void ApplyProjectPolicy([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] ProjectPolicy projectPolicy)
	{
		CheckPermissionForCSOM(web, ProjectPolicyCSOMPermissionType.ManageWeb);
		CommonUtilities.ConfirmNotNull((object)projectPolicy, "projectPolicy");
		SPList projectPolicyItemList = GetProjectPolicyItemList(web);
		if (projectPolicyItemList == null || !DoesProjectPolicyExistInWeb(web, projectPolicy))
		{
			return;
		}
		SPListItem projectPolicyItemWithProjectWebGuid = ProjectPolicyItemListUtility.GetProjectPolicyItemWithProjectWebGuid(projectPolicyItemList, web.ID);
		if (projectPolicyItemWithProjectWebGuid == null || !ProjectPolicyItemListUtility.GetProjectIsClosedProperty(projectPolicyItemWithProjectWebGuid))
		{
			ULS.SendTraceTag(4208096u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Applying project policy {0} on web {1}.", projectPolicy.Name, web.Url);
			SPContentType val = projectPolicy.contentType;
			if (projectPolicyItemList.ContentTypes[val.Name] == null)
			{
				projectPolicyItemList.ContentTypes.Add(val);
				projectPolicyItemList.Update();
			}
			if (projectPolicyItemWithProjectWebGuid == null)
			{
				ProjectPolicyItemListUtility.AddProjectPolicyItem(projectPolicyItemList, web, val);
			}
			else
			{
				projectPolicyItemWithProjectWebGuid[SPBuiltInFieldId.ContentType] = val.Name;
				((SPItem)projectPolicyItemWithProjectWebGuid).Update();
				ProjectPolicyItemListUtility.UpdateProjectPolicyItemOnProjectPolicyChange(web, projectPolicyItemWithProjectWebGuid, projectPolicy);
			}
			ULS.SendTraceTag(4208097u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully applied project policy {0} on web {1}.", projectPolicy.Name, web.Url);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Web is null.")]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void OpenProject([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web)
	{
		CheckPermissionForCSOM(web, ProjectPolicyCSOMPermissionType.ManageWeb);
		SPListItem projectPolicyItem = GetProjectPolicyItem(web);
		if (projectPolicyItem != null)
		{
			ProjectPolicyItemListUtility.OpenProject(web, projectPolicyItem);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Web is null.")]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void CloseProject([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web)
	{
		CheckPermissionForCSOM(web, ProjectPolicyCSOMPermissionType.ManageWeb);
		SPListItem projectPolicyItem = GetProjectPolicyItem(web);
		if (projectPolicyItem != null)
		{
			ProjectPolicyItemListUtility.CloseProject(web, projectPolicyItem);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Web is null.")]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void PostponeProject([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web)
	{
		CheckPermissionForCSOM(web, ProjectPolicyCSOMPermissionType.ManageWeb);
		SPListItem projectPolicyItem = GetProjectPolicyItem(web);
		if (projectPolicyItem != null)
		{
			ProjectPolicyItemListUtility.PostponeProject(web, projectPolicyItem);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Web is null.")]
	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static bool DoesProjectHavePolicy([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web)
	{
		CheckPermissionForCSOM(web, ProjectPolicyCSOMPermissionType.ViewWeb);
		SPListItem projectPolicyItem = GetProjectPolicyItem(web);
		return projectPolicyItem != null;
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Web is null.")]
	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static bool IsProjectClosed([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web)
	{
		CheckPermissionForCSOM(web, ProjectPolicyCSOMPermissionType.ViewWeb);
		bool result = false;
		SPListItem projectPolicyItem = GetProjectPolicyItem(web);
		if (projectPolicyItem != null)
		{
			result = ProjectPolicyItemListUtility.GetProjectIsClosedProperty(projectPolicyItem);
		}
		return result;
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Web is null.")]
	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static DateTime GetProjectCloseDate([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web)
	{
		CheckPermissionForCSOM(web, ProjectPolicyCSOMPermissionType.ViewWeb);
		DateTime result = DateTime.MinValue;
		SPListItem projectPolicyItem = GetProjectPolicyItem(web);
		if (projectPolicyItem != null)
		{
			DateTime? projectCloseDateProperty = ProjectPolicyItemListUtility.GetProjectCloseDateProperty(projectPolicyItem);
			if (projectCloseDateProperty.HasValue)
			{
				result = projectCloseDateProperty.Value;
			}
		}
		return result;
	}

	[ClientCallableExceptionConstraint(FixedId = "ArgumentNullException", ErrorType = typeof(ArgumentNullException), Condition = "Web is null.")]
	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static DateTime GetProjectExpirationDate([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWeb web)
	{
		CheckPermissionForCSOM(web, ProjectPolicyCSOMPermissionType.ViewWeb);
		DateTime result = DateTime.MinValue;
		SPListItem projectPolicyItem = GetProjectPolicyItem(web);
		if (projectPolicyItem != null)
		{
			DateTime? projectExpirationDateProperty = ProjectPolicyItemListUtility.GetProjectExpirationDateProperty(projectPolicyItem);
			if (projectExpirationDateProperty.HasValue)
			{
				result = projectExpirationDateProperty.Value;
			}
		}
		return result;
	}
}
