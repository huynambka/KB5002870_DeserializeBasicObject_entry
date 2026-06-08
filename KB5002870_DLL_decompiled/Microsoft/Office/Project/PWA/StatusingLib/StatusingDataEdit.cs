using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.StatusingLib;

[Serializable]
internal class StatusingDataEdit : ISvrEdit
{
	[NonSerialized]
	private PJContext m_pjContext;

	[NonSerialized]
	private StatusingDataAccess m_dataAccess;

	private byte[] m_serializedData;

	[NonSerialized]
	private Dictionary<Guid, ISvrDocEdit> m_DocCache;

	[NonSerialized]
	private StatusingSecurityDescriptors m_securityMap;

	[NonSerialized]
	private Dictionary<Guid, StatusingCustomFieldMetadata> m_enterpriseCustomFields;

	[NonSerialized]
	private Dictionary<Guid, Dictionary<Guid, StatusingCustomFieldMetadata>> m_localCustomFields;

	private Dictionary<Guid, Dictionary<Guid, object>> m_enterpriseLtFullValues = new Dictionary<Guid, Dictionary<Guid, object>>();

	private Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, object>>> m_localLtFullValues = new Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, object>>>();

	private Dictionary<Guid, LookupTableDataSet> m_assnEnterpriseCFLookupTables = new Dictionary<Guid, LookupTableDataSet>();

	private Dictionary<Guid, LookupTableDataSet> m_assnEnterpriseCFLookupTablesLeafOnly = new Dictionary<Guid, LookupTableDataSet>();

	private Dictionary<Guid, Dictionary<Guid, LookupTableDataSet>> m_assnLocalCFLookupTables = new Dictionary<Guid, Dictionary<Guid, LookupTableDataSet>>();

	private Dictionary<Guid, Dictionary<Guid, LookupTableDataSet>> m_assnLocalCFLookupTablesLeafOnly = new Dictionary<Guid, Dictionary<Guid, LookupTableDataSet>>();

	[NonSerialized]
	private Dictionary<Guid, object> m_enterpriseAssignmentCustomFields;

	[NonSerialized]
	private Dictionary<Guid, Dictionary<Guid, object>> m_localAssignmentCustomFields;

	[NonSerialized]
	private Dictionary<Guid, Guid> m_enterpriseTaskOrResToAssnCustomFields;

	[NonSerialized]
	private Dictionary<Guid, Dictionary<Guid, Guid>> m_localTaskOrResToAssnCustomFields;

	private StatusingChangeLog[] m_taskChanges;

	private StatusingChangeLog[] m_assnChanges;

	private List<StatusingChangeLog> m_savedTaskChanges = new List<StatusingChangeLog>();

	private List<StatusingChangeLog> m_savedAssnChanges = new List<StatusingChangeLog>();

	private static readonly Guid TaskEntityTypeGuid = new Guid(EntityCollection.Entities.TaskEntity.UniqueId);

	private static readonly Guid EnterpriseResourceEntityTypeGuid = new Guid(EntityCollection.Entities.ResourceEntity.UniqueId);

	private static readonly Guid ProjectResourceEntityTypeGuid = Microsoft.Office.Project.Server.Library.Resource.LocalResourceEntityTypeGuid;

	internal PJContext PjContext
	{
		get
		{
			return m_pjContext;
		}
		set
		{
			m_pjContext = value;
		}
	}

	public Dictionary<Guid, ISvrDocEdit> CachedDocs => m_DocCache;

	public StatusingSecurityDescriptors Security => m_securityMap;

	public bool IsDirty
	{
		get
		{
			foreach (ISvrDocEdit value in m_DocCache.Values)
			{
				if (value.HasChanges())
				{
					return true;
				}
			}
			return false;
		}
	}

	public StatusingDataEdit(StatusingDataAccess svrDataAccess)
	{
		if (svrDataAccess == null)
		{
			throw new ArgumentException("No data access");
		}
		m_dataAccess = svrDataAccess;
		CacheNCData(onDeserialized: false);
	}

	private void CacheNCData(bool onDeserialized)
	{
		m_DocCache = new Dictionary<Guid, ISvrDocEdit>();
		m_enterpriseCustomFields = new Dictionary<Guid, StatusingCustomFieldMetadata>();
		m_localCustomFields = new Dictionary<Guid, Dictionary<Guid, StatusingCustomFieldMetadata>>();
		m_enterpriseAssignmentCustomFields = new Dictionary<Guid, object>();
		m_localAssignmentCustomFields = new Dictionary<Guid, Dictionary<Guid, object>>();
		m_enterpriseTaskOrResToAssnCustomFields = new Dictionary<Guid, Guid>();
		m_localTaskOrResToAssnCustomFields = new Dictionary<Guid, Dictionary<Guid, Guid>>();
		StatusingDataSet dataCache = m_dataAccess.DataCache;
		StatusingDataSet.AssignmentsDataTable assignments = dataCache.Assignments;
		ISvrDocEdit svrDocEdit = null;
		Guid guid = Guid.Empty;
		foreach (StatusingDataSet.AssignmentsRow row in assignments.Rows)
		{
			if (guid != row.PROJ_UID)
			{
				guid = row.PROJ_UID;
				if (m_DocCache.ContainsKey(guid))
				{
					svrDocEdit = m_DocCache[guid];
				}
				else
				{
					svrDocEdit = new SvrDoc(guid, m_dataAccess, null, bUseProjectResources: true);
					svrDocEdit.LoggingEnabled = true;
					m_DocCache.Add(guid, svrDocEdit);
				}
			}
			svrDocEdit.LoadAssignment(row.ASSN_UID);
		}
		CacheCustomFieldMetadata(dataCache.EnterpriseCustomFieldMetadata, dataCache.LocalCustomFieldMetadata);
		if (!onDeserialized)
		{
			CacheLookupTableFullValues(dataCache.EnterpriseLookupTableFullValues, dataCache.LocalLookupTableFullValues);
			dataCache.EnterpriseLookupTableFullValues.Clear();
			dataCache.LocalLookupTableFullValues.Clear();
			dataCache.AcceptChanges();
		}
		StatusingDataSet.TaskCustomFieldsDataTable taskCustomFields = dataCache.TaskCustomFields;
		StatusingDataSet.AssnCustomFieldsDataTable assnCustomFields = dataCache.AssnCustomFields;
		StatusingDataSet.ResourceCustomFieldsDataTable resourceCustomFields = dataCache.ResourceCustomFields;
		m_dataAccess.FillCustomFieldData(this, assnCustomFields, taskCustomFields, resourceCustomFields);
		m_securityMap = new StatusingSecurityDescriptors(dataCache.GroupedFieldAccessInfo, dataCache.EnterpriseCustomFieldAccessInfo, dataCache.LocalCustomFieldMetadata);
	}

	[OnSerializing]
	private void OnSerializing(StreamingContext context)
	{
		if (m_serializedData == null && m_dataAccess != null && m_dataAccess.DataCache != null)
		{
			using MemoryStream memoryStream = new MemoryStream(1048576);
			m_dataAccess.DataCache.WriteXml(memoryStream, XmlWriteMode.DiffGram);
			m_serializedData = memoryStream.ToArray();
		}
		GetChangesForSerialization();
	}

	private void GetChangesForSerialization()
	{
		if (!IsDirty)
		{
			return;
		}
		List<StatusingChangeLog> list = new List<StatusingChangeLog>();
		List<StatusingChangeLog> list2 = new List<StatusingChangeLog>();
		foreach (ISvrDocEdit value in m_DocCache.Values)
		{
			if (!value.HasChanges())
			{
				continue;
			}
			IProjData projData = value.GetProjData();
			ArrayList allLoadedData = value.GetAllLoadedData(3);
			foreach (IAssnData item in allLoadedData)
			{
				ChangeLog changeLog = value.GetChangeLog(3, item.assnGuid);
				if (changeLog.Count > 0)
				{
					list2.Add(new StatusingChangeLog(projData.projGuid, item.assnGuid, changeLog));
				}
			}
			ArrayList allLoadedData2 = value.GetAllLoadedData(1);
			foreach (ITaskData item2 in allLoadedData2)
			{
				ChangeLog changeLog2 = value.GetChangeLog(1, item2.taskGuid);
				if (changeLog2.Count > 0)
				{
					list.Add(new StatusingChangeLog(projData.projGuid, item2.taskGuid, changeLog2));
				}
			}
		}
		if (0 < list.Count)
		{
			m_taskChanges = list.ToArray();
		}
		if (0 < list2.Count)
		{
			m_assnChanges = list2.ToArray();
		}
	}

	[OnSerialized]
	private void OnSerialized(StreamingContext context)
	{
		m_taskChanges = null;
		m_assnChanges = null;
	}

	[OnDeserialized]
	private void OnDeserialized(StreamingContext context)
	{
		StatusingDataSet statusingDataSet = new StatusingDataSet();
		statusingDataSet.Resources.Constraints.Clear();
		statusingDataSet.Resources.Columns.Add(new DataColumn("PROJ_UID", typeof(Guid)));
		if (m_serializedData != null && 0 < m_serializedData.Length)
		{
			using MemoryStream input = new MemoryStream(m_serializedData);
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			XmlReaderSettings settings = xmlReaderSettings;
			statusingDataSet.ReadXml(XmlReader.Create(input, settings), XmlReadMode.DiffGram);
		}
		m_dataAccess = new StatusingDataAccess(statusingDataSet);
		CacheNCData(onDeserialized: true);
		ApplyChanges();
	}

	private void ApplyChanges()
	{
		if (m_savedTaskChanges != null && 0 < m_savedTaskChanges.Count)
		{
			for (int i = 0; i < m_savedTaskChanges.Count; i++)
			{
				StatusingChangeLog statusingChangeLog = m_savedTaskChanges[i];
				if (m_DocCache.ContainsKey(statusingChangeLog.m_projectGuid))
				{
					m_DocCache[statusingChangeLog.m_projectGuid]?.Apply(1, statusingChangeLog.m_entityGuid, statusingChangeLog.m_changes);
				}
			}
		}
		if (m_savedAssnChanges != null && 0 < m_savedAssnChanges.Count)
		{
			for (int j = 0; j < m_savedAssnChanges.Count; j++)
			{
				StatusingChangeLog statusingChangeLog2 = m_savedAssnChanges[j];
				if (m_DocCache.ContainsKey(statusingChangeLog2.m_projectGuid))
				{
					m_DocCache[statusingChangeLog2.m_projectGuid]?.Apply(3, statusingChangeLog2.m_entityGuid, statusingChangeLog2.m_changes);
				}
			}
		}
		foreach (ISvrDocEdit value in m_DocCache.Values)
		{
			if (value.HasChanges())
			{
				value.ClearAllChangeLogs();
				value.ClearAllDocProperties();
			}
		}
		if (m_taskChanges != null && 0 < m_taskChanges.Length)
		{
			for (int k = 0; k < m_taskChanges.Length; k++)
			{
				StatusingChangeLog statusingChangeLog3 = m_taskChanges[k];
				if (m_DocCache.ContainsKey(statusingChangeLog3.m_projectGuid))
				{
					m_DocCache[statusingChangeLog3.m_projectGuid]?.Apply(1, statusingChangeLog3.m_entityGuid, statusingChangeLog3.m_changes);
				}
			}
		}
		if (m_assnChanges != null && 0 < m_assnChanges.Length)
		{
			for (int l = 0; l < m_assnChanges.Length; l++)
			{
				StatusingChangeLog statusingChangeLog4 = m_assnChanges[l];
				if (m_DocCache.ContainsKey(statusingChangeLog4.m_projectGuid))
				{
					m_DocCache[statusingChangeLog4.m_projectGuid]?.Apply(3, statusingChangeLog4.m_entityGuid, statusingChangeLog4.m_changes);
				}
			}
		}
		m_taskChanges = null;
		m_assnChanges = null;
	}

	internal static StatusingDataSet ReadStatusFromServer(PJContext pjContext, Guid assnid, DateTime mindate, DateTime maxdate)
	{
		return pjContext.PSI.PWAWebService.StatusingReadStatusForStatusingViews(assnid, mindate, maxdate);
	}

	private void CacheCustomFieldMetadata(StatusingDataSet.EnterpriseCustomFieldMetadataDataTable enterpriseCFMetadata, StatusingDataSet.LocalCustomFieldMetadataDataTable localCFMetadata)
	{
		if (enterpriseCFMetadata != null && enterpriseCFMetadata.Rows != null && 0 < enterpriseCFMetadata.Rows.Count)
		{
			foreach (StatusingDataSet.EnterpriseCustomFieldMetadataRow row in enterpriseCFMetadata.Rows)
			{
				StatusingCustomFieldMetadata value = new StatusingCustomFieldMetadata(row);
				m_enterpriseCustomFields[row.MD_PROP_UID] = value;
				if (!row.IsMD_PROP_UID_SECONDARYNull() && !Guid.Empty.Equals(row.MD_PROP_UID_SECONDARY))
				{
					m_enterpriseCustomFields[row.MD_PROP_UID_SECONDARY] = value;
					m_enterpriseAssignmentCustomFields[row.MD_PROP_UID_SECONDARY] = null;
					m_enterpriseTaskOrResToAssnCustomFields[row.MD_PROP_UID] = row.MD_PROP_UID_SECONDARY;
				}
			}
		}
		if (localCFMetadata == null || localCFMetadata.Rows == null || 0 >= localCFMetadata.Rows.Count)
		{
			return;
		}
		foreach (StatusingDataSet.LocalCustomFieldMetadataRow row2 in localCFMetadata.Rows)
		{
			Dictionary<Guid, StatusingCustomFieldMetadata> dictionary = null;
			if (m_localCustomFields.ContainsKey(row2.PROJ_UID))
			{
				dictionary = m_localCustomFields[row2.PROJ_UID];
			}
			else
			{
				dictionary = new Dictionary<Guid, StatusingCustomFieldMetadata>();
				m_localCustomFields[row2.PROJ_UID] = dictionary;
			}
			Dictionary<Guid, Guid> dictionary2 = null;
			if (m_localTaskOrResToAssnCustomFields.ContainsKey(row2.PROJ_UID))
			{
				dictionary2 = m_localTaskOrResToAssnCustomFields[row2.PROJ_UID];
			}
			else
			{
				dictionary2 = new Dictionary<Guid, Guid>();
				m_localTaskOrResToAssnCustomFields[row2.PROJ_UID] = dictionary2;
			}
			Dictionary<Guid, object> dictionary3 = null;
			if (m_localAssignmentCustomFields.ContainsKey(row2.PROJ_UID))
			{
				dictionary3 = m_localAssignmentCustomFields[row2.PROJ_UID];
			}
			else
			{
				dictionary3 = new Dictionary<Guid, object>();
				m_localAssignmentCustomFields[row2.PROJ_UID] = dictionary3;
			}
			StatusingCustomFieldMetadata value2 = new StatusingCustomFieldMetadata(row2);
			dictionary[row2.MD_PROP_UID] = value2;
			if (!row2.IsMD_PROP_UID_SECONDARYNull() && !Guid.Empty.Equals(row2.MD_PROP_UID_SECONDARY))
			{
				dictionary[row2.MD_PROP_UID_SECONDARY] = value2;
				dictionary3[row2.MD_PROP_UID_SECONDARY] = null;
				dictionary2[row2.MD_PROP_UID] = row2.MD_PROP_UID_SECONDARY;
			}
		}
	}

	private void CacheLookupTableFullValues(StatusingDataSet.EnterpriseLookupTableFullValuesDataTable enterpriseLTFullValues, StatusingDataSet.LocalLookupTableFullValuesDataTable localLTFullValues)
	{
		if (enterpriseLTFullValues != null && enterpriseLTFullValues.Rows != null && 0 < enterpriseLTFullValues.Rows.Count)
		{
			foreach (StatusingDataSet.EnterpriseLookupTableFullValuesRow row in enterpriseLTFullValues.Rows)
			{
				Guid assignmentCustomFieldGuid = GetAssignmentCustomFieldGuid(Guid.Empty, row.MD_PROP_UID);
				if (!Guid.Empty.Equals(assignmentCustomFieldGuid))
				{
					Dictionary<Guid, object> dictionary = null;
					if (m_enterpriseLtFullValues.ContainsKey(assignmentCustomFieldGuid))
					{
						dictionary = m_enterpriseLtFullValues[assignmentCustomFieldGuid];
					}
					else
					{
						dictionary = new Dictionary<Guid, object>();
						m_enterpriseLtFullValues[assignmentCustomFieldGuid] = dictionary;
					}
					dictionary[row.CODE_VALUE] = GetValueForLookupTableRow(row);
				}
			}
		}
		if (localLTFullValues == null || localLTFullValues.Rows == null || 0 >= localLTFullValues.Rows.Count)
		{
			return;
		}
		foreach (StatusingDataSet.LocalLookupTableFullValuesRow row2 in localLTFullValues.Rows)
		{
			Guid assignmentCustomFieldGuid2 = GetAssignmentCustomFieldGuid(row2.PROJ_UID, row2.MD_PROP_UID);
			if (!Guid.Empty.Equals(assignmentCustomFieldGuid2))
			{
				Dictionary<Guid, Dictionary<Guid, object>> dictionary2 = null;
				if (m_localLtFullValues.ContainsKey(row2.PROJ_UID))
				{
					dictionary2 = m_localLtFullValues[row2.PROJ_UID];
				}
				else
				{
					dictionary2 = new Dictionary<Guid, Dictionary<Guid, object>>();
					m_localLtFullValues[row2.PROJ_UID] = dictionary2;
				}
				Dictionary<Guid, object> dictionary3 = null;
				dictionary3 = (dictionary2.ContainsKey(assignmentCustomFieldGuid2) ? dictionary2[assignmentCustomFieldGuid2] : (dictionary2[assignmentCustomFieldGuid2] = new Dictionary<Guid, object>()));
				dictionary3[row2.CODE_VALUE] = GetValueForLookupTableRow(row2);
			}
		}
	}

	public bool IsEnterpriseCustomField(Guid propGuid)
	{
		Guid assignmentCustomFieldGuid = GetAssignmentCustomFieldGuid(Guid.Empty, propGuid);
		return m_enterpriseAssignmentCustomFields.ContainsKey(assignmentCustomFieldGuid);
	}

	public bool IsMultiValueCustomField(Guid projGuid, Guid propGuid)
	{
		StatusingCustomFieldMetadata customFieldInfo = GetCustomFieldInfo(projGuid, propGuid);
		if (customFieldInfo != null)
		{
			return 1 < customFieldInfo.MD_PROP_MAX_VALUES;
		}
		return false;
	}

	public bool IsLookupTableCustomField(Guid projGuid, Guid propGuid)
	{
		StatusingCustomFieldMetadata customFieldInfo = GetCustomFieldInfo(projGuid, propGuid);
		if (customFieldInfo != null)
		{
			return !Guid.Empty.Equals(customFieldInfo.MD_LOOKUP_TABLE_UID);
		}
		return false;
	}

	public object GetCustomFieldValue(Guid projGuid, Guid assnGuid, Guid propGuid)
	{
		Guid assignmentCustomFieldGuid = GetAssignmentCustomFieldGuid(projGuid, propGuid);
		if (Guid.Empty.Equals(assignmentCustomFieldGuid))
		{
			return null;
		}
		if (!CachedDocs.ContainsKey(projGuid))
		{
			return null;
		}
		ISvrDocEdit svrDocEdit = CachedDocs[projGuid];
		IAssnData dataForAssignment = svrDocEdit.GetDataForAssignment(assnGuid);
		if (dataForAssignment == null)
		{
			return null;
		}
		object customFieldValue = dataForAssignment.CustomFields.GetCustomFieldValue(assignmentCustomFieldGuid);
		if (customFieldValue == null)
		{
			StatusingCustomFieldMetadata customFieldInfo = GetCustomFieldInfo(projGuid, assignmentCustomFieldGuid);
			if (customFieldInfo == null)
			{
				return null;
			}
			if (customFieldInfo.MD_PROP_ROLLDOWN_TO_ASSN)
			{
				Guid mD_PROP_UID = customFieldInfo.MD_PROP_UID;
				if (EnterpriseResourceEntityTypeGuid.Equals(customFieldInfo.MD_ENT_TYPE_UID) || ProjectResourceEntityTypeGuid.Equals(customFieldInfo.MD_ENT_TYPE_UID))
				{
					IRscData dataForResource = svrDocEdit.GetDataForResource(dataForAssignment.rscGuid);
					if (dataForResource != null)
					{
						customFieldValue = dataForResource.GetCustomFieldValue(mD_PROP_UID);
					}
				}
				else if (TaskEntityTypeGuid.Equals(customFieldInfo.MD_ENT_TYPE_UID))
				{
					ITaskData dataForTask = svrDocEdit.GetDataForTask(dataForAssignment.taskGuid);
					if (dataForTask != null)
					{
						customFieldValue = dataForTask.GetCustomFieldValue(mD_PROP_UID);
					}
				}
			}
			if (customFieldValue == null && !Guid.Empty.Equals(customFieldInfo.MD_LOOKUP_TABLE_UID))
			{
				if (1 < customFieldInfo.MD_PROP_MAX_VALUES)
				{
					if (customFieldInfo.MD_PROP_ROLLDOWN_TO_ASSN && !Guid.Empty.Equals(customFieldInfo.MD_PROP_DEFAULT_VALUE))
					{
						return new LookupTableValueData[1]
						{
							new LookupTableValueData(customFieldInfo.MD_PROP_DEFAULT_VALUE, GetLookupTableFullValue(projGuid, customFieldInfo.MD_PROP_UID, customFieldInfo.MD_PROP_DEFAULT_VALUE))
						};
					}
					return new LookupTableValueData[0];
				}
				if (customFieldInfo.MD_PROP_ROLLDOWN_TO_ASSN && !Guid.Empty.Equals(customFieldInfo.MD_PROP_DEFAULT_VALUE))
				{
					return new LookupTableValueData(customFieldInfo.MD_PROP_DEFAULT_VALUE, GetLookupTableFullValue(projGuid, customFieldInfo.MD_PROP_UID, customFieldInfo.MD_PROP_DEFAULT_VALUE));
				}
				return new LookupTableValueData(Guid.Empty, null);
			}
		}
		return customFieldValue;
	}

	public object GetLookupTableFullValue(Guid projGuid, Guid cfGuid, Guid ltValueGuid)
	{
		Guid assignmentCustomFieldGuid = GetAssignmentCustomFieldGuid(projGuid, cfGuid);
		if (m_enterpriseLtFullValues.ContainsKey(assignmentCustomFieldGuid))
		{
			Dictionary<Guid, object> dictionary = m_enterpriseLtFullValues[assignmentCustomFieldGuid];
			if (dictionary.ContainsKey(ltValueGuid))
			{
				return dictionary[ltValueGuid];
			}
		}
		else if (m_localLtFullValues.ContainsKey(projGuid))
		{
			Dictionary<Guid, Dictionary<Guid, object>> dictionary2 = m_localLtFullValues[projGuid];
			if (dictionary2.ContainsKey(assignmentCustomFieldGuid))
			{
				Dictionary<Guid, object> dictionary3 = dictionary2[assignmentCustomFieldGuid];
				if (dictionary3.ContainsKey(ltValueGuid))
				{
					return dictionary3[ltValueGuid];
				}
			}
		}
		return null;
	}

	public Guid GetAssignmentCustomFieldGuid(Guid projGuid, Guid propGuid)
	{
		if (m_enterpriseAssignmentCustomFields.ContainsKey(propGuid) || (m_localAssignmentCustomFields.ContainsKey(projGuid) && m_localAssignmentCustomFields[projGuid].ContainsKey(propGuid)))
		{
			return propGuid;
		}
		if (m_enterpriseTaskOrResToAssnCustomFields.ContainsKey(propGuid))
		{
			return m_enterpriseTaskOrResToAssnCustomFields[propGuid];
		}
		if (!Guid.Empty.Equals(projGuid) && m_localTaskOrResToAssnCustomFields.ContainsKey(projGuid) && m_localTaskOrResToAssnCustomFields[projGuid].ContainsKey(propGuid))
		{
			return m_localTaskOrResToAssnCustomFields[projGuid][propGuid];
		}
		if (!Guid.Empty.Equals(projGuid) && CustomFields.IsLocalCustomField(propGuid))
		{
			Guid empty = Guid.Empty;
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			if (CustomFields.IsTaskLocalCustomField(propGuid))
			{
				guid = propGuid;
				empty = CustomFields.GetAssignmentCustomFieldGuidForTaskLocalField(propGuid);
			}
			else if (CustomFields.IsResourceLocalCustomField(propGuid))
			{
				guid2 = propGuid;
				empty = CustomFields.GetAssignmentCustomFieldGuidForResourceLocalField(propGuid);
			}
			else
			{
				empty = propGuid;
				if (CustomFields.IsResourceAssignmentLocalCustomField(empty))
				{
					guid2 = CustomFields.GetResourceCustomFieldGuidForAssignmentLocalField(empty);
				}
				else
				{
					guid = CustomFields.GetTaskCustomFieldGuidForAssignmentLocalField(empty);
				}
			}
			if (!Guid.Empty.Equals(empty))
			{
				Dictionary<Guid, StatusingCustomFieldMetadata> dictionary = null;
				if (m_localCustomFields.ContainsKey(projGuid))
				{
					dictionary = m_localCustomFields[projGuid];
				}
				else
				{
					dictionary = new Dictionary<Guid, StatusingCustomFieldMetadata>();
					m_localCustomFields[projGuid] = dictionary;
				}
				Dictionary<Guid, Guid> dictionary2 = null;
				if (m_localTaskOrResToAssnCustomFields.ContainsKey(projGuid))
				{
					dictionary2 = m_localTaskOrResToAssnCustomFields[projGuid];
				}
				else
				{
					dictionary2 = new Dictionary<Guid, Guid>();
					m_localTaskOrResToAssnCustomFields[projGuid] = dictionary2;
				}
				Dictionary<Guid, object> dictionary3 = null;
				if (m_localAssignmentCustomFields.ContainsKey(projGuid))
				{
					dictionary3 = m_localAssignmentCustomFields[projGuid];
				}
				else
				{
					dictionary3 = new Dictionary<Guid, object>();
					m_localAssignmentCustomFields[projGuid] = dictionary3;
				}
				dictionary3[empty] = null;
				if (!Guid.Empty.Equals(guid))
				{
					dictionary2[guid] = empty;
				}
				if (!Guid.Empty.Equals(guid2))
				{
					dictionary2[guid2] = empty;
				}
				if (dictionary.ContainsKey(empty))
				{
					return empty;
				}
				if (dictionary.ContainsKey(propGuid))
				{
					StatusingCustomFieldMetadata statusingCustomFieldMetadata = dictionary[propGuid];
					if (empty.Equals(statusingCustomFieldMetadata.MD_PROP_UID_SECONDARY))
					{
						dictionary[empty] = statusingCustomFieldMetadata;
						return empty;
					}
				}
				if (!Guid.Empty.Equals(guid) && dictionary.ContainsKey(guid))
				{
					StatusingCustomFieldMetadata statusingCustomFieldMetadata2 = dictionary[guid];
					if (empty.Equals(statusingCustomFieldMetadata2.MD_PROP_UID_SECONDARY))
					{
						dictionary[empty] = statusingCustomFieldMetadata2;
						return empty;
					}
				}
				if (!Guid.Empty.Equals(guid2) && dictionary.ContainsKey(guid2))
				{
					StatusingCustomFieldMetadata statusingCustomFieldMetadata3 = dictionary[guid2];
					if (empty.Equals(statusingCustomFieldMetadata3.MD_PROP_UID_SECONDARY))
					{
						dictionary[empty] = statusingCustomFieldMetadata3;
						return empty;
					}
				}
				if (!Guid.Empty.Equals(guid2) && dictionary.ContainsKey(guid2))
				{
					StatusingCustomFieldMetadata statusingCustomFieldMetadata4 = dictionary[guid2];
					statusingCustomFieldMetadata4.MD_PROP_UID_SECONDARY = empty;
					dictionary[empty] = statusingCustomFieldMetadata4;
					return empty;
				}
				if (!Guid.Empty.Equals(guid) && dictionary.ContainsKey(guid))
				{
					StatusingCustomFieldMetadata statusingCustomFieldMetadata5 = dictionary[guid];
					statusingCustomFieldMetadata5.MD_PROP_UID_SECONDARY = empty;
					dictionary[empty] = statusingCustomFieldMetadata5;
					return empty;
				}
				if (!Guid.Empty.Equals(guid2))
				{
					CustomField.LocalType resourceLocalCustomFieldType = CustomFields.GetResourceLocalCustomFieldType(guid2);
					StatusingCustomFieldMetadata value = (dictionary[guid2] = new StatusingCustomFieldMetadata(projGuid, guid2, empty, ProjectResourceEntityTypeGuid, (byte)resourceLocalCustomFieldType));
					dictionary[empty] = value;
					return empty;
				}
				if (!Guid.Empty.Equals(guid))
				{
					CustomField.LocalType taskLocalCustomFieldType = CustomFields.GetTaskLocalCustomFieldType(guid);
					StatusingCustomFieldMetadata value2 = (dictionary[guid2] = new StatusingCustomFieldMetadata(projGuid, guid, empty, TaskEntityTypeGuid, (byte)taskLocalCustomFieldType));
					dictionary[empty] = value2;
					return empty;
				}
			}
		}
		return Guid.Empty;
	}

	public static object GetValueForLookupTableRow(DataRow row)
	{
		if (row["LT_VALUE_DUR"] != DBNull.Value)
		{
			return row["LT_VALUE_DUR"];
		}
		if (row["LT_VALUE_NUM"] != DBNull.Value)
		{
			return row["LT_VALUE_NUM"];
		}
		if (row["LT_VALUE_DATE"] != DBNull.Value)
		{
			return row["LT_VALUE_DATE"];
		}
		return row["LT_VALUE_FULL"];
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public LookupTableDataSet GetLookupTable(Guid projGuid, Guid propGuid)
	{
		Guid assignmentCustomFieldGuid = GetAssignmentCustomFieldGuid(projGuid, propGuid);
		if (Guid.Empty.Equals(propGuid))
		{
			return new LookupTableDataSet();
		}
		LookupTableDataSet lookupTableDataSet = null;
		if (IsEnterpriseCustomField(assignmentCustomFieldGuid))
		{
			StatusingCustomFieldMetadata statusingCustomFieldMetadata = m_enterpriseCustomFields[assignmentCustomFieldGuid];
			if (!Guid.Empty.Equals(statusingCustomFieldMetadata.MD_LOOKUP_TABLE_UID))
			{
				Dictionary<Guid, LookupTableDataSet> dictionary = null;
				dictionary = ((!statusingCustomFieldMetadata.MD_PROP_IS_LEAF_NODE_ONLY) ? m_assnEnterpriseCFLookupTables : m_assnEnterpriseCFLookupTablesLeafOnly);
				lookupTableDataSet = ((!dictionary.ContainsKey(statusingCustomFieldMetadata.MD_LOOKUP_TABLE_UID)) ? PjContext.PSI.PWAWebService.StatusingReadLookupTableForEnterpriseCustomField(projGuid, statusingCustomFieldMetadata.MD_PROP_UID, PjContext.PageLCID) : dictionary[statusingCustomFieldMetadata.MD_LOOKUP_TABLE_UID]);
				if (lookupTableDataSet != null)
				{
					dictionary[statusingCustomFieldMetadata.MD_LOOKUP_TABLE_UID] = lookupTableDataSet;
					Dictionary<Guid, object> dictionary2 = null;
					if (!m_enterpriseLtFullValues.ContainsKey(assignmentCustomFieldGuid))
					{
						dictionary2 = new Dictionary<Guid, object>(lookupTableDataSet.LookupTableTrees.Rows.Count);
						m_enterpriseLtFullValues[assignmentCustomFieldGuid] = dictionary2;
					}
					else
					{
						dictionary2 = m_enterpriseLtFullValues[assignmentCustomFieldGuid];
					}
					if (dictionary2.Count < lookupTableDataSet.LookupTableTrees.Rows.Count)
					{
						foreach (LookupTableDataSet.LookupTableTreesRow row in lookupTableDataSet.LookupTableTrees.Rows)
						{
							if (!dictionary2.ContainsKey(row.LT_STRUCT_UID))
							{
								dictionary2.Add(row.LT_STRUCT_UID, GetValueForLookupTableRow(row));
							}
						}
					}
				}
			}
			else
			{
				lookupTableDataSet = new LookupTableDataSet();
			}
			return lookupTableDataSet;
		}
		StatusingCustomFieldMetadata statusingCustomFieldMetadata2 = m_localCustomFields[projGuid][assignmentCustomFieldGuid];
		Dictionary<Guid, Dictionary<Guid, LookupTableDataSet>> dictionary3 = null;
		dictionary3 = ((!statusingCustomFieldMetadata2.MD_PROP_IS_LEAF_NODE_ONLY) ? m_assnLocalCFLookupTables : m_assnLocalCFLookupTablesLeafOnly);
		Dictionary<Guid, LookupTableDataSet> dictionary4 = null;
		dictionary4 = (dictionary3.ContainsKey(projGuid) ? dictionary3[projGuid] : (dictionary3[projGuid] = new Dictionary<Guid, LookupTableDataSet>()));
		if (!Guid.Empty.Equals(statusingCustomFieldMetadata2.MD_LOOKUP_TABLE_UID))
		{
			lookupTableDataSet = ((!dictionary4.ContainsKey(statusingCustomFieldMetadata2.MD_LOOKUP_TABLE_UID)) ? PjContext.PSI.PWAWebService.StatusingReadLookupTableForProjectCustomField(projGuid, statusingCustomFieldMetadata2.MD_PROP_UID) : dictionary4[statusingCustomFieldMetadata2.MD_LOOKUP_TABLE_UID]);
			if (lookupTableDataSet != null)
			{
				dictionary4[statusingCustomFieldMetadata2.MD_LOOKUP_TABLE_UID] = lookupTableDataSet;
				Dictionary<Guid, Dictionary<Guid, object>> dictionary6 = null;
				Dictionary<Guid, object> dictionary7 = null;
				if (!m_localLtFullValues.ContainsKey(projGuid))
				{
					dictionary6 = new Dictionary<Guid, Dictionary<Guid, object>>();
					m_localLtFullValues[projGuid] = dictionary6;
				}
				else
				{
					dictionary6 = m_localLtFullValues[projGuid];
				}
				dictionary7 = (dictionary6.ContainsKey(assignmentCustomFieldGuid) ? dictionary6[assignmentCustomFieldGuid] : (dictionary6[assignmentCustomFieldGuid] = new Dictionary<Guid, object>(lookupTableDataSet.LookupTableTrees.Rows.Count)));
				if (dictionary7.Count < lookupTableDataSet.LookupTableTrees.Rows.Count)
				{
					foreach (LookupTableDataSet.LookupTableTreesRow row2 in lookupTableDataSet.LookupTableTrees.Rows)
					{
						if (!dictionary7.ContainsKey(row2.LT_STRUCT_UID))
						{
							dictionary7.Add(row2.LT_STRUCT_UID, GetValueForLookupTableRow(row2));
						}
					}
				}
			}
		}
		else
		{
			lookupTableDataSet = new LookupTableDataSet();
		}
		return lookupTableDataSet;
	}

	public StatusingCustomFieldMetadata GetCustomFieldInfo(Guid projGuid, Guid propUid)
	{
		Guid assignmentCustomFieldGuid = GetAssignmentCustomFieldGuid(projGuid, propUid);
		if (Guid.Empty.Equals(assignmentCustomFieldGuid))
		{
			return null;
		}
		if (m_enterpriseCustomFields.ContainsKey(assignmentCustomFieldGuid))
		{
			return m_enterpriseCustomFields[assignmentCustomFieldGuid];
		}
		if (!Guid.Empty.Equals(projGuid) && m_localCustomFields.ContainsKey(projGuid) && m_localCustomFields[projGuid].ContainsKey(assignmentCustomFieldGuid))
		{
			return m_localCustomFields[projGuid][assignmentCustomFieldGuid];
		}
		return null;
	}

	public CustomField.LocalType GetCustomFieldType(Guid projGuid, Guid propUid)
	{
		return (CustomField.LocalType)(GetCustomFieldInfo(projGuid, propUid)?.MD_PROP_TYPE_ENUM ?? 21);
	}

	public object ConvertToLookupTableValue(Guid projGuid, Guid propGuid, object value)
	{
		if (value == null)
		{
			return null;
		}
		if (value is Guid guid)
		{
			object lookupTableFullValue = GetLookupTableFullValue(projGuid, propGuid, guid);
			return new LookupTableValueData(guid, lookupTableFullValue);
		}
		if (value is Guid[])
		{
			Guid[] array = (Guid[])value;
			List<LookupTableValueData> list = new List<LookupTableValueData>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				Guid guid2 = array[i];
				object lookupTableFullValue2 = GetLookupTableFullValue(projGuid, propGuid, guid2);
				list[i] = new LookupTableValueData(guid2, lookupTableFullValue2);
			}
			return list;
		}
		return value;
	}

	public ISvrDocEdit InitSvrEditForDoc(Guid docGuid)
	{
		if (m_DocCache.ContainsKey(docGuid))
		{
			return m_DocCache[docGuid];
		}
		ISvrDocEdit svrDocEdit = new SvrDoc(docGuid, m_dataAccess, null, bUseProjectResources: true);
		svrDocEdit.LoggingEnabled = true;
		m_DocCache.Add(docGuid, svrDocEdit);
		return svrDocEdit;
	}

	public void UpdateAllLoadedAssignments()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Changes>");
		bool flag = false;
		foreach (ISvrDocEdit value in m_DocCache.Values)
		{
			if (!value.HasChanges())
			{
				continue;
			}
			flag = true;
			IProjData projData = value.GetProjData();
			stringBuilder.AppendFormat("<Proj ID=\"{0}\">", projData.projGuid.ToString("B"));
			ArrayList allLoadedData = value.GetAllLoadedData(3);
			foreach (IAssnData item in allLoadedData)
			{
				ChangeLog changeLog = value.GetChangeLog(3, item.assnGuid);
				if (changeLog.Count <= 0)
				{
					continue;
				}
				stringBuilder.AppendFormat("<Assn ID=\"{0}\">", item.assnGuid.ToString("B"));
				foreach (Change item2 in changeLog)
				{
					if (item2.Value is PeriodData)
					{
						PeriodData periodData = (PeriodData)item2.Value;
						stringBuilder.AppendFormat("<PeriodChange PID=\"{0}\" Start=\"{1}\" End=\"{2}\"><![CDATA[{3}]]></PeriodChange>", item2.Pid.ToString(CultureInfo.InvariantCulture), periodData.Start.ToString("s", CultureInfo.InvariantCulture), periodData.End.ToString("s", CultureInfo.InvariantCulture), ChangeValueToString(periodData.Value));
					}
					else if (item2.Value is CustomFieldChangeData)
					{
						CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)item2.Value;
						CustomField.LocalType cFType = customFieldChangeData.CFType;
						string text = CustomFieldType(cFType);
						bool flag2 = customFieldChangeData.Value is LookupTableValueData || customFieldChangeData.Value is IEnumerable<LookupTableValueData>;
						bool flag3 = customFieldChangeData.Value is IEnumerable<LookupTableValueData>;
						string text2 = (flag2 ? "" : ChangeValueToString(customFieldChangeData.Value));
						string text3 = (flag2 ? LookupTableValuesToXml(customFieldChangeData.Value) : "");
						if (flag2)
						{
							stringBuilder.AppendFormat("<LookupTableCustomFieldChange CustomFieldType=\"{0}\" CustomFieldGuid=\"{1}\" IsMultiValued=\"{2}\" CustomFieldName=\"{3}\" >{4}</LookupTableCustomFieldChange>", text, customFieldChangeData.Pid.ToString("B"), flag3 ? "1" : "0", customFieldChangeData.CFName, text3);
						}
						else
						{
							stringBuilder.AppendFormat("<SimpleCustomFieldChange CustomFieldType=\"{0}\" CustomFieldGuid=\"{1}\" CustomFieldName=\"{2}\" ><![CDATA[{3}]]></SimpleCustomFieldChange>", text, customFieldChangeData.Pid.ToString("B"), customFieldChangeData.CFName, text2);
						}
					}
					else
					{
						stringBuilder.AppendFormat("<Change PID=\"{0}\"><![CDATA[{1}]]></Change>", item2.Pid.ToString(CultureInfo.InvariantCulture), ChangeValueToString(item2.Value));
					}
				}
				stringBuilder.Append("</Assn>");
				m_savedAssnChanges.Add(new StatusingChangeLog(projData.projGuid, item.assnGuid, changeLog.Clone()));
			}
			ArrayList allLoadedData2 = value.GetAllLoadedData(1);
			foreach (ITaskData item3 in allLoadedData2)
			{
				ChangeLog changeLog2 = value.GetChangeLog(1, item3.taskGuid);
				if (changeLog2.Count <= 0)
				{
					continue;
				}
				stringBuilder.AppendFormat("<Task ID=\"{0}\">", item3.taskGuid.ToString("B"));
				foreach (Change item4 in changeLog2)
				{
					stringBuilder.AppendFormat("<Change PID=\"{0}\"><![CDATA[{1}]]></Change>", item4.Pid.ToString(CultureInfo.InvariantCulture), ChangeValueToString(item4.Value));
				}
				stringBuilder.Append("</Task>");
				m_savedTaskChanges.Add(new StatusingChangeLog(projData.projGuid, item3.taskGuid, changeLog2.Clone()));
			}
			value.ClearAllChangeLogs();
			value.ClearAllDocProperties();
			stringBuilder.Append("</Proj>");
		}
		stringBuilder.Append("</Changes>");
		if (flag)
		{
			PjContext.PSI.StatusingWebService.UpdateStatus(stringBuilder.ToString());
		}
	}

	private static string LookupTableValuesToXml(object o)
	{
		if (o == null)
		{
			return string.Empty;
		}
		if (o is LookupTableValueData lookupTableValueData)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<LookupTableValue Guid=\"{0}\"><![CDATA[{1}]]></LookupTableValue>", lookupTableValueData.LTGuid.ToString("B"), ChangeValueToString(lookupTableValueData.LTValue));
			return stringBuilder.ToString();
		}
		if (o is IEnumerable<LookupTableValueData>)
		{
			IEnumerable<LookupTableValueData> enumerable = (IEnumerable<LookupTableValueData>)o;
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (LookupTableValueData item in enumerable)
			{
				stringBuilder2.AppendFormat("<LookupTableValue Guid=\"{0}\"><![CDATA[{1}]]></LookupTableValue>", item.LTGuid.ToString("B"), ChangeValueToString(item.LTValue));
			}
			return stringBuilder2.ToString();
		}
		return ChangeValueToString(o);
	}

	private static string ChangeValueToString(object o)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (o == null)
		{
			return string.Empty;
		}
		if (o is RelTime)
		{
			int units = ((RelTime)o).Units;
			return units.ToString(CultureInfo.InvariantCulture);
		}
		if (o is TimeSpan)
		{
			return GeneralConvert.WinProjDurationFromTimeSpan((TimeSpan)o).ToString(CultureInfo.InvariantCulture);
		}
		if (o is DateTime dateTime)
		{
			return dateTime.ToString("s", CultureInfo.InvariantCulture);
		}
		return o.ToString();
	}

	private static string CustomFieldType(CustomField.LocalType cfType)
	{
		return cfType switch
		{
			CustomField.LocalType.Cost => "Cost", 
			CustomField.LocalType.Date => "Date", 
			CustomField.LocalType.FinishDate => "FinishDate", 
			CustomField.LocalType.StartDate => "StartDate", 
			CustomField.LocalType.Duration => "Duration", 
			CustomField.LocalType.Flag => "Flag", 
			CustomField.LocalType.Number => "Number", 
			CustomField.LocalType.Text => "Text", 
			_ => throw new InvalidEnumArgumentException("invalid custom field type: " + cfType), 
		};
	}

	public double GetAvailability(Guid rscGuid, DateTime dtStart, DateTime dtEnd)
	{
		return 0.0;
	}
}
