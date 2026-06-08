using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

[ClientCallableType(Name = "WorkflowAssociationCollection", ServerTypeId = "{4e1196ea-ce71-4aa9-b3c0-3f8da05deec9}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPWorkflowAssociation))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public abstract class SPWorkflowAssociationCollection : SPBaseCollection
{
	internal enum Schema
	{
		Id,
		BaseId,
		ParentId,
		Name,
		Description,
		StatusFieldName,
		SiteId,
		WebId,
		ListId,
		ContentTypeId,
		InstanceCount,
		TaskListId,
		HistoryListId,
		TaskListTitle,
		HistoryListTitle,
		Author,
		Created,
		Modified,
		PermissionsManual,
		Version,
		AutoCleanupDays,
		AssociationParams,
		Configuration,
		Max
	}

	[Flags]
	public enum Configuration
	{
		None = 0,
		AutoStartAdd = 1,
		AutoStartChange = 2,
		AutoStartColumnChange = 4,
		AllowManualStart = 8,
		HasStatusColumn = 0x10,
		LockItem = 0x20,
		Declarative = 0x40,
		NoNewWorkflows = 0x80,
		MarkedForDelete = 0x200,
		GloballyDisabled = 0x400,
		CompressInstanceData = 0x1000,
		SiteOverQuota = 0x2000,
		SiteWriteLocked = 0x4000,
		AllowAsyncManualStart = 0x8000,
		SkipContentTypePushDown = 0x10000
	}

	internal enum InternalConfiguration
	{
		AllowMultipleWorkflows = 0x100,
		StatusColumnShown = 0x800
	}

	internal static int WSPConfigurationIgnoreMask = 24576;

	private bool m_bDataInitialized;

	private uint m_dwCount;

	private object[,] m_arrData;

	internal SPSite m_parentSite;

	internal SPWeb m_parentWeb;

	internal HybridDictionary m_templateDict;

	private HybridDictionary m_templatesByBaseID;

	private static object _propertiesLock = new object();

	private static bool _allowAutodelete = true;

	public virtual SPList ParentList => null;

	internal abstract SPWorkflowAssociationCollectionType CollectionType { get; }

	public SPWorkflowAssociation this[[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)] int index]
	{
		get
		{
			if (IsDirty)
			{
				Undirty();
			}
			if (index >= 0 && index < m_dwCount && m_dwCount != 0)
			{
				return new SPWorkflowAssociation(this, m_arrData, (uint)index);
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	public virtual SPWorkflowAssociation this[Guid associationId]
	{
		[ClientCallableMethod(Name = "GetById", OperationType = OperationType.Read)]
		get
		{
			if (associationId == Guid.Empty)
			{
				return null;
			}
			if (IsDirty)
			{
				Undirty();
			}
			if (m_templateDict == null)
			{
				m_templateDict = new HybridDictionary();
				{
					IEnumerator enumerator = GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							SPWorkflowAssociation sPWorkflowAssociation = (SPWorkflowAssociation)enumerator.Current;
							m_templateDict.Add(sPWorkflowAssociation.Id, sPWorkflowAssociation);
						}
					}
					finally
					{
						IDisposable disposable = enumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
			}
			return (SPWorkflowAssociation)m_templateDict[associationId];
		}
	}

	public SPSite ParentSite => m_parentSite;

	public SPWeb ParentWeb => m_parentWeb;

	internal uint dwCount => m_dwCount;

	internal object[,] arrData => m_arrData;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (IsDirty)
			{
				Undirty();
			}
			return (int)m_dwCount;
		}
	}

	internal override bool IsDirty => !m_bDataInitialized;

	[XmlIgnore]
	public string SoapXml
	{
		get
		{
			if (!m_bDataInitialized)
			{
				FetchData();
			}
			StringBuilder stringBuilder = new StringBuilder("<WorkflowTemplates>");
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					SPWorkflowAssociation sPWorkflowAssociation = (SPWorkflowAssociation)enumerator.Current;
					stringBuilder.Append(sPWorkflowAssociation.SoapXml);
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			stringBuilder.Append("</WorkflowTemplates>");
			return stringBuilder.ToString();
		}
	}

	internal static bool AllowAutodelete
	{
		get
		{
			lock (_propertiesLock)
			{
				return _allowAutodelete;
			}
		}
		set
		{
			lock (_propertiesLock)
			{
				_allowAutodelete = value;
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
	protected SPWorkflowAssociationCollection()
	{
	}

	[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
	internal SPWorkflowAssociation Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWorkflowAssociationCreationInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		SPWorkflowAssociation workflowAssociation = null;
		switch (CollectionType)
		{
		case SPWorkflowAssociationCollectionType.List:
			workflowAssociation = SPWorkflowAssociation.CreateListAssociation(parameters.Template, parameters.Name, parameters.TaskList, parameters.HistoryList);
			break;
		case SPWorkflowAssociationCollectionType.ContentType:
			if (ParentList == null)
			{
				string text = parameters.ContentTypeAssociationTaskListName;
				if (text == null && parameters.TaskList != null)
				{
					text = parameters.TaskList.Title;
				}
				string text2 = parameters.ContentTypeAssociationHistoryListName;
				if (text2 == null && parameters.HistoryList != null)
				{
					text2 = parameters.HistoryList.Title;
				}
				workflowAssociation = SPWorkflowAssociation.CreateWebContentTypeAssociation(parameters.Template, parameters.Name, text, text2);
			}
			else
			{
				workflowAssociation = SPWorkflowAssociation.CreateListContentTypeAssociation(parameters.Template, parameters.Name, parameters.TaskList, parameters.HistoryList);
			}
			break;
		case SPWorkflowAssociationCollectionType.Web:
			workflowAssociation = SPWorkflowAssociation.CreateWebAssociation(parameters.Template, parameters.Name, parameters.TaskList, parameters.HistoryList);
			break;
		}
		return Add(workflowAssociation);
	}

	public abstract SPWorkflowAssociation Add(SPWorkflowAssociation workflowAssociation);

	public abstract void Update(SPWorkflowAssociation workflowAssociation);

	public abstract void Remove(Guid associationId);

	public void Remove(SPWorkflowAssociation association)
	{
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		Remove(association.Id);
	}

	internal abstract void GetAssociation(Guid associationIdToFetch, out uint columnCount, out uint rowCount, out object variantAssociation);

	internal abstract void GetWorkflowAssociations(SPWorkflowAssociationCollection workflowAssociations, out uint columnCount, out uint rowCount, out object variantAssociation);

	public SPWorkflowAssociation GetAssociationByName(string name, CultureInfo cultureInfo)
	{
		name = name.Trim();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPWorkflowAssociation sPWorkflowAssociation = (SPWorkflowAssociation)enumerator.Current;
				if (string.Compare(sPWorkflowAssociation.Name, name, ignoreCase: true, cultureInfo) == 0)
				{
					return sPWorkflowAssociation;
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return null;
	}

	[ClientCallableMethod(CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
	internal SPWorkflowAssociation GetByName(string name)
	{
		name = name.Trim();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPWorkflowAssociation sPWorkflowAssociation = (SPWorkflowAssociation)enumerator.Current;
				if (sPWorkflowAssociation.Name == name)
				{
					return sPWorkflowAssociation;
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return null;
	}

	public SPWorkflowAssociation GetAssociationByBaseID(Guid baseTemplateId)
	{
		return GetAssociationByBaseID(baseTemplateId, ignoreStartSettings: false);
	}

	internal SPWorkflowAssociation GetAssociationByBaseID(Guid baseTemplateId, bool ignoreStartSettings)
	{
		if (m_templatesByBaseID == null)
		{
			if (IsDirty)
			{
				Undirty();
			}
			m_templatesByBaseID = new HybridDictionary();
			{
				IEnumerator enumerator = GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						SPWorkflowAssociation sPWorkflowAssociation = (SPWorkflowAssociation)enumerator.Current;
						bool flag = sPWorkflowAssociation.AllowManual || sPWorkflowAssociation.AutoStartCreate || sPWorkflowAssociation.AutoStartChange;
						bool flag2 = ignoreStartSettings || flag;
						if (sPWorkflowAssociation.Enabled && flag2)
						{
							if (m_templatesByBaseID.Contains(sPWorkflowAssociation.BaseId))
							{
								m_templatesByBaseID.Remove(sPWorkflowAssociation.BaseId);
							}
							m_templatesByBaseID.Add(sPWorkflowAssociation.BaseId, sPWorkflowAssociation);
						}
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
		}
		return (SPWorkflowAssociation)m_templatesByBaseID[baseTemplateId];
	}

	internal static SPWorkflowAssociation RebaseAssociation(SPWeb web, SPWorkflowAssociation association)
	{
		SPWorkflowAssociationCollection sPWorkflowAssociationCollection = null;
		if (web == association.ParentWeb)
		{
			return association;
		}
		if (association.ParentCollection is SPListWorkflowAssociationCollection)
		{
			sPWorkflowAssociationCollection = new SPListWorkflowAssociationCollection(web.Lists[association.ListId], association.ParentCollection);
		}
		else if (association.ParentCollection is SPContentTypeWorkflowAssociationCollection)
		{
			SPContentType parentContentType = ((SPContentTypeWorkflowAssociationCollection)association.ParentCollection).ParentContentType;
			parentContentType = ((association.ParentList == null) ? web.ContentTypes[parentContentType.Id] : web.Lists[association.ParentList.ID].ContentTypes[parentContentType.Id]);
			sPWorkflowAssociationCollection = new SPContentTypeWorkflowAssociationCollection(parentContentType, association.ParentCollection);
		}
		else if (association.ParentCollection is SPWebWorkflowAssociationCollection)
		{
			sPWorkflowAssociationCollection = new SPWebWorkflowAssociationCollection(web, association.ParentCollection);
		}
		else
		{
			if (!(association.ParentCollection is SPReadOnlyWorkflowAssociationCollection))
			{
				return null;
			}
			sPWorkflowAssociationCollection = new SPReadOnlyWorkflowAssociationCollection(web, association.ParentCollection);
		}
		return sPWorkflowAssociationCollection[association.Id];
	}

	internal static SPWorkflowAssociation RefreshAssociationForListItem(SPListItem item, SPWorkflowAssociation association)
	{
		if (association == null)
		{
			throw new ArgumentNullException();
		}
		TriState tListAssociation = ((association.ParentCollection is SPListWorkflowAssociationCollection) ? TriState.True : ((!(association.ParentCollection is SPContentTypeWorkflowAssociationCollection)) ? TriState.NA : TriState.False));
		return GetAssociationForListItemById(item, association.Id, tListAssociation);
	}

	public static SPWorkflowAssociation GetAssociationForListItemById(SPListItem item, Guid associationId)
	{
		return GetAssociationForListItemById(item, associationId, TriState.NA);
	}

	internal static SPWorkflowAssociation GetAssociationForListItemById(SPListItem item, Guid associationId, TriState tListAssociation)
	{
		if (item == null)
		{
			throw new ArgumentNullException();
		}
		if (tListAssociation == TriState.NA)
		{
			item.EnsureWorkflowInformation(retrieveAssociations: true, retrieveWorkflows: false);
		}
		SPWorkflowAssociation sPWorkflowAssociation = null;
		if (tListAssociation == TriState.True || tListAssociation == TriState.NA)
		{
			sPWorkflowAssociation = item.ParentList.WorkflowAssociations[associationId];
		}
		if (sPWorkflowAssociation == null && (tListAssociation == TriState.False || tListAssociation == TriState.NA))
		{
			sPWorkflowAssociation = item.ContentType.WorkflowAssociations[associationId];
		}
		return sPWorkflowAssociation;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected void AddCore(SPWorkflowAssociation wa, Guid id, SPList list, bool forceUtilityListCreation)
	{
		SPWeb parentWeb = ParentWeb;
		if (parentWeb == null)
		{
			throw new ArgumentNullException();
		}
		if (SPWorkflowManager.IsLegacyWorkflowDisabled(parentWeb.Site))
		{
			throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled"));
		}
		if (wa.AllowManual && (wa.PermissionsManual & SPBasePermissions.EditListItems) == 0 && (wa.BaseTemplate.PermissionsManual & SPBasePermissions.EditListItems) != 0)
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationManualNoEditItemsError"));
		}
		if (wa.IsDeclarative && !parentWeb.Site.UserDefinedWorkflowsEnabled)
		{
			throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled"));
		}
		if (wa.IsDeclarative)
		{
			if (list != null)
			{
				SPWorkflowNoCodeSupport.CreateListColumnsFromTemplate(parentWeb, list, wa.BaseTemplate);
			}
			SPList taskList = SPWorkflowAssociation.EnsureTaskList(parentWeb, wa.Name, wa.TaskListTitle, wa.TaskListId, forceUtilityListCreation);
			string text = (string)wa.BaseTemplate.GetProperty("ContentTypes");
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<ContentTypes>" + text + "</ContentTypes>");
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/ContentTypes/ContentType");
			foreach (XmlNode item in xmlNodeList)
			{
				if (item is XmlElement xmlElement)
				{
					string attribute = xmlElement.GetAttribute("ContentTypeID");
					if (!string.IsNullOrEmpty(attribute))
					{
						WebPartPagesWebService.UpdateContentTypeXmlDocuments(taskList, parentWeb, xmlElement);
					}
				}
			}
			if (list != null)
			{
				_ = wa.TaskListId;
				if (wa.TaskListId.Equals(list.ID))
				{
					list.DirtyProps();
				}
			}
		}
		if (list != null)
		{
			list.DoesUserHavePermissions(SPBasePermissions.ManageLists);
		}
		else
		{
			parentWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
		}
		if (wa.Author == 0 && parentWeb.CurrentUser != null)
		{
			wa.InitAuthor(parentWeb.CurrentUser.ID);
		}
		if (list != null)
		{
			SetUtilityLists(wa, forceUtilityListCreation);
			SPSecurity.SetListInHttpContext(HttpContext.Current, list.InternalName);
			if (wa.AutoStartCreate || wa.AutoStartChange)
			{
				SPWorkflowManager.AddAutoStartToList(list, wa.AutoStartCreate, wa.AutoStartChange);
			}
		}
		Guid pListId = wa.ListId;
		Guid pTaskListId = wa.TaskListId;
		Guid pHistoryListId = wa.HistoryListId;
		SPRequest request = parentWeb.Request;
		request.AddWorkflowAssociation(parentWeb.Url, id, wa.BaseId, wa.ParentAssociationId, wa.InternalName, wa.Description, wa.InternalNameStatusField, ref pListId, wa.ContentTypeId.ToByteArray(), ref pTaskListId, ref pHistoryListId, wa.TaskListTitle, wa.HistoryListTitle, wa.Author, (int)wa.Configuration, wa.AutoCleanupDays, (ulong)wa.PermissionsManual, wa.AssociationData);
		MakeDirty();
		if (list != null && !list.WorkflowsAssociated)
		{
			list.SetWorkflowsAssociated(bWorkflowsAssociated: true);
			list.Update();
			list.Lists.SetListsStateAsDirty();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected void UpdateCore(Guid id, SPWorkflowAssociation associationTemplate, SPList list)
	{
		SPWeb parentWeb = ParentWeb;
		if (parentWeb == null)
		{
			throw new ArgumentNullException();
		}
		if (associationTemplate.AllowManual && (associationTemplate.PermissionsManual & SPBasePermissions.EditListItems) == 0 && (associationTemplate.BaseTemplate.PermissionsManual & SPBasePermissions.EditListItems) != 0)
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationManualNoEditItemsError"));
		}
		if (list != null && (associationTemplate.AutoStartCreate || associationTemplate.AutoStartChange))
		{
			SPWorkflowManager.AddAutoStartToList(list, associationTemplate.AutoStartCreate, associationTemplate.AutoStartChange);
		}
		if (list != null)
		{
			list.DoesUserHavePermissions(SPBasePermissions.ManageLists);
		}
		else
		{
			parentWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
		}
		try
		{
			Guid pTaskListId = (associationTemplate.IsUpdated(Schema.TaskListId) ? associationTemplate.TaskListId : Guid.Empty);
			Guid pHistoryListId = (associationTemplate.IsUpdated(Schema.HistoryListId) ? associationTemplate.HistoryListId : Guid.Empty);
			SPRequest request = parentWeb.Request;
			request.UpdateWorkflowAssociation(parentWeb.Url, id, associationTemplate.IsUpdated(Schema.Name) ? associationTemplate.InternalName : null, associationTemplate.IsUpdated(Schema.Description) ? associationTemplate.Description : null, associationTemplate.IsUpdated(Schema.StatusFieldName) ? associationTemplate.InternalNameStatusField : null, ref pTaskListId, ref pHistoryListId, associationTemplate.IsUpdated(Schema.TaskListTitle) ? associationTemplate.TaskListTitle : null, associationTemplate.IsUpdated(Schema.HistoryListTitle) ? associationTemplate.HistoryListTitle : null, (int)associationTemplate.Configuration, associationTemplate.AutoCleanupDays, (ulong)associationTemplate.PermissionsManual, associationTemplate.IsUpdated(Schema.AssociationParams) ? associationTemplate.AssociationData : null, associationTemplate.Version);
			if (list != null)
			{
				parentWeb.Lists.SetListsStateAsDirty();
			}
			MakeDirty();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926049914u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMemberOutParam)]
	protected void GetAssociationCore(Guid associationIdToFetch, out uint columnCount, out uint rowCount, out object variantAssociation)
	{
		columnCount = 0u;
		rowCount = 0u;
		variantAssociation = null;
		try
		{
			SPWeb parentWeb = ParentWeb;
			if (parentWeb == null)
			{
				throw new ArgumentNullException();
			}
			SPRequest request = parentWeb.Request;
			request.GetWorkflowAssociationAsSafeArray(parentWeb.Url, associationIdToFetch, out columnCount, out rowCount, out variantAssociation);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926050096u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
	}

	protected internal void SetUtilityLists(SPWorkflowAssociation wa, bool forceUtilityListCreation)
	{
		SPList sPList = null;
		if (!wa.BaseTemplate.NoTaskList)
		{
			sPList = SPWorkflowAssociation.EnsureTaskList(ParentWeb, wa.Name, wa.TaskListTitle, wa.TaskListId, forceUtilityListCreation);
		}
		if (sPList != null)
		{
			if (wa.TaskListId == Guid.Empty || wa.TaskListId != sPList.ID)
			{
				wa.SetHistoryListId(Guid.Empty);
			}
			wa.SetTaskList(sPList);
		}
		else
		{
			wa.SetTaskListId(Guid.Empty);
		}
		SPList sPList2 = null;
		if (!wa.BaseTemplate.NoHistoryList)
		{
			sPList2 = SPWorkflowAssociation.EnsureHistoryList(ParentWeb, wa.Name, wa.HistoryListTitle, wa.HistoryListId, forceUtilityListCreation);
		}
		if (sPList2 != null)
		{
			wa.SetHistoryList(sPList2);
		}
		else
		{
			wa.SetHistoryListId(Guid.Empty);
		}
	}

	internal override object ItemAtIndex(int index)
	{
		return this[index];
	}

	internal override void Undirty()
	{
		FetchData();
	}

	internal void MakeDirty()
	{
		m_bDataInitialized = false;
		m_templateDict = null;
		m_templatesByBaseID = null;
		m_dwCount = 0u;
		m_arrData = null;
	}

	internal void FetchData()
	{
		uint columnCount = 0u;
		uint rowCount = 0u;
		object variantAssociation = null;
		if (ParentList == null || ParentList.WorkflowsAssociated)
		{
			GetWorkflowAssociations(this, out columnCount, out rowCount, out variantAssociation);
		}
		InitFromArrData(columnCount, rowCount, variantAssociation);
	}

	internal void InitFromArrData(uint iColCount, uint idwCount, object variant)
	{
		MakeDirty();
		m_bDataInitialized = true;
		if (variant != null && idwCount != 0)
		{
			m_arrData = (object[,])variant;
			m_dwCount = idwCount;
		}
	}

	internal bool ExportXml(StringBuilder strXml, Guid listId)
	{
		bool flag = false;
		XmlTextWriter xml = null;
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPWorkflowAssociation sPWorkflowAssociation = (SPWorkflowAssociation)enumerator.Current;
				if (!flag)
				{
					flag = true;
					xml = new XmlTextWriter(new StringWriter(strXml, CultureInfo.InvariantCulture));
				}
				sPWorkflowAssociation.ExportXml(xml, listId);
			}
			return flag;
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	public bool UpdateAssociationsToLatestVersion()
	{
		if (SPWorkflowManager.IsLegacyWorkflowDisabled(ParentWeb.Site))
		{
			return false;
		}
		if (!ParentWeb.Site.UserDefinedWorkflowsEnabled)
		{
			return false;
		}
		List<SPWorkflowTemplate> alTemplates = new List<SPWorkflowTemplate>();
		List<SPWorkflowAssociation> alAssociations = new List<SPWorkflowAssociation>();
		List<SPWorkflowAssociation> alDelete = new List<SPWorkflowAssociation>();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPWorkflowAssociation sPWorkflowAssociation = (SPWorkflowAssociation)enumerator.Current;
				if (!sPWorkflowAssociation.IsDeclarative)
				{
					continue;
				}
				SPWorkflowTemplate sPWorkflowTemplate = ParentWeb.WorkflowTemplates[sPWorkflowAssociation.BaseId];
				sPWorkflowAssociation.SplitName(out var _, out var configName);
				if (sPWorkflowAssociation.BaseTemplate == null && sPWorkflowTemplate == null && AllowAutodelete)
				{
					ULS.SendTraceTag(6561867u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Removing out of date global workflow association: {0} with configname of {1}", sPWorkflowAssociation.Id, configName);
					alDelete.Add(sPWorkflowAssociation);
				}
				else if (sPWorkflowAssociation.Enabled && sPWorkflowAssociation.BaseTemplate != null && sPWorkflowTemplate != null)
				{
					string text = (string)sPWorkflowAssociation.BaseTemplate["Visibility"];
					bool flag = !string.IsNullOrEmpty(text) && SPUtility.StsCompareStrings("RootPublic", text);
					if (((!string.IsNullOrEmpty(text) && SPUtility.StsCompareStrings("Public", text)) || flag) && !((string)sPWorkflowTemplate["DeclarativeConfiguration"] == configName))
					{
						alTemplates.Add(sPWorkflowTemplate);
						alAssociations.Add(sPWorkflowAssociation);
					}
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		if (alAssociations.Count > 0 || alDelete.Count > 0)
		{
			HttpContext current = HttpContext.Current;
			SPSite elevSite = null;
			SPWeb elevWeb = null;
			try
			{
				HttpContext.Current = null;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					elevSite = new SPSite(ParentWeb.Site.ID, ParentWeb.Site.Zone);
					elevSite.AllowUnsafeUpdates = true;
					elevWeb = elevSite.OpenWeb(ParentWeb.ID);
					elevWeb.AllowUnsafeUpdates = true;
					for (int i = 0; i < alAssociations.Count; i++)
					{
						SPWorkflowAssociation association = alAssociations[i];
						SPWorkflowAssociation oldAssociation = RebaseAssociation(elevWeb, association);
						SPWorkflowTemplate template = alTemplates[i];
						try
						{
							SPWorkflowNoCodeSupport.ReassociateDeclarativeWorkflow(elevWeb, template, oldAssociation);
						}
						catch (ArgumentException)
						{
						}
					}
					for (int j = 0; j < alDelete.Count; j++)
					{
						SPWorkflowAssociation association2 = alDelete[j];
						SPWorkflowAssociation sPWorkflowAssociation2 = RebaseAssociation(elevWeb, association2);
						sPWorkflowAssociation2.Delete();
					}
					MakeDirty();
				});
			}
			catch
			{
				throw;
			}
			finally
			{
				if (elevWeb != null)
				{
					elevWeb.Close();
				}
				if (elevSite != null)
				{
					elevSite.Close();
				}
				HttpContext.Current = current;
			}
			return true;
		}
		return false;
	}
}
