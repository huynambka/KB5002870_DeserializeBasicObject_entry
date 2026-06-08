#define DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[Serializable]
public class WorkflowContext : IDisposable
{
	private class CacheRecord
	{
		private SPListItem m_item;

		private bool m_dirty;

		private bool m_isNew;

		private string m_newFileName;

		private Hashtable m_enitityInstanceFieldValues;

		private HybridDictionary m_permissions;

		private bool m_permissionsResetInCache;

		private bool m_hasNewCheckOutType;

		private SPCheckOutType m_newCheckOutType;

		public SPListItem Item => m_item;

		public bool Dirty
		{
			get
			{
				return m_dirty;
			}
			set
			{
				m_dirty = value;
			}
		}

		public bool IsNew
		{
			get
			{
				return m_isNew;
			}
			set
			{
				m_isNew = value;
			}
		}

		public string NewFileName
		{
			get
			{
				return m_newFileName;
			}
			set
			{
				m_newFileName = value;
			}
		}

		public HybridDictionary Permissions
		{
			get
			{
				return m_permissions;
			}
			set
			{
				m_permissions = value;
			}
		}

		public bool IsPermissionsResetInCache
		{
			get
			{
				return m_permissionsResetInCache;
			}
			set
			{
				m_permissionsResetInCache = value;
			}
		}

		public IDictionary EntityInstanceFieldValues
		{
			get
			{
				if (null == m_enitityInstanceFieldValues)
				{
					m_enitityInstanceFieldValues = new Hashtable();
				}
				return m_enitityInstanceFieldValues;
			}
		}

		public bool HasNewCheckOutType
		{
			get
			{
				return m_hasNewCheckOutType;
			}
			set
			{
				m_hasNewCheckOutType = value;
			}
		}

		public SPCheckOutType CheckOutType
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				return m_newCheckOutType;
			}
			set
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				m_newCheckOutType = value;
			}
		}

		public CacheRecord(SPListItem item)
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			m_item = item;
			m_dirty = false;
			m_isNew = false;
			m_permissions = null;
			m_newFileName = null;
			m_permissionsResetInCache = false;
			m_hasNewCheckOutType = false;
			m_newCheckOutType = (SPCheckOutType)2;
		}
	}

	private bool m_bInitialized = false;

	private SPWorkflowActivationProperties m_inProps;

	private Guid m_siteId;

	private Guid m_webId;

	private string m_listId;

	private int m_itemId = -1;

	[NonSerialized]
	private List<SPWeb> m_webs = null;

	[NonSerialized]
	private SPUser m_initiatorUser;

	[NonSerialized]
	private IWorkflowWebProvider m_workflowWebProvider;

	private SPWorkflowUserContext m_RunAsUser = (SPWorkflowUserContext)0;

	[NonSerialized]
	private Hashtable _listItemCache;

	[NonSerialized]
	private Hashtable _listItemCacheExternalData;

	private static readonly Guid s_supportPoundPercent = new Guid("627173C6-6924-473D-9AAE-CBB2B2B7CBC3");

	public IWorkflowWebProvider WorkflowWebProvider
	{
		get
		{
			return m_workflowWebProvider;
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			SPWorkflowUserContext runAsUser = RunAsUser;
			m_workflowWebProvider = value;
			if (RunAsUser != runAsUser)
			{
				RunAsUser = runAsUser;
			}
		}
	}

	public SPSite Site => Web.Site;

	public SPWeb Web
	{
		get
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Expected I4, but got Unknown
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Expected I4, but got Unknown
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Expected I4, but got Unknown
			if (WorkflowWebProvider == null)
			{
				if (m_webs == null)
				{
					m_webs = new List<SPWeb>();
					for (int i = 0; i < 3; i++)
					{
						m_webs.Add(null);
					}
				}
				if (m_webs[(int)RunAsUser] == null)
				{
					m_webs[(int)RunAsUser] = SPWinOEWSSService.GetWebForWorkflow(m_inProps.Workflow, RunAsUser);
				}
				return m_webs[(int)RunAsUser];
			}
			return WorkflowWebProvider.Web;
		}
	}

	public string ListId
	{
		get
		{
			if (string.IsNullOrEmpty(m_listId) && null != m_inProps)
			{
				m_listId = m_inProps.ListId.ToString();
			}
			return m_listId;
		}
	}

	public int ItemId
	{
		get
		{
			if (m_itemId < 0 && null != m_inProps)
			{
				m_itemId = m_inProps.ItemId;
			}
			return m_itemId;
		}
	}

	internal SPWorkflowUserContext RunAsUser
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if (WorkflowWebProvider != null)
			{
				return WorkflowWebProvider.RunAsUser;
			}
			return m_RunAsUser;
		}
		set
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (WorkflowWebProvider != null)
			{
				WorkflowWebProvider.RunAsUser = value;
				m_RunAsUser = value;
			}
			else
			{
				m_RunAsUser = value;
			}
		}
	}

	internal SPUser CurrentUser => Web.CurrentUser;

	internal SPSite SUSite
	{
		get
		{
			if (null != m_inProps)
			{
				return m_inProps.Site;
			}
			return null;
		}
	}

	internal SPWeb SUWeb
	{
		get
		{
			if (null != m_inProps)
			{
				return m_inProps.Web;
			}
			return null;
		}
	}

	public Guid WorkflowInstanceId
	{
		get
		{
			if (null != m_inProps)
			{
				return m_inProps.WorkflowId;
			}
			return Guid.Empty;
		}
	}

	public SPUser AssociatorUser
	{
		get
		{
			SPUser result = null;
			if (null != m_inProps)
			{
				try
				{
					SPWorkflowAssociation parentAssociation = m_inProps.Workflow.ParentAssociation;
					if (parentAssociation != null && parentAssociation.ParentWeb != null && null != parentAssociation.ParentWeb.SiteUsers)
					{
						result = parentAssociation.ParentWeb.SiteUsers.GetByID(parentAssociation.Author);
					}
				}
				catch (SPException)
				{
				}
			}
			return result;
		}
	}

	public SPUser InitiatorUser
	{
		get
		{
			if (null == m_initiatorUser && null != m_inProps)
			{
				m_initiatorUser = m_inProps.OriginatorUser;
			}
			return m_initiatorUser;
		}
	}

	public DateTime StartedDateTime
	{
		get
		{
			if (null != m_inProps)
			{
				SPWorkflow workflow = m_inProps.Workflow;
				if (null != workflow)
				{
					return DateTime.SpecifyKind(workflow.Created, DateTimeKind.Utc);
				}
			}
			return Helper.MinimumSharePointDate();
		}
	}

	public DateTime LastRunDateTime
	{
		get
		{
			if (null != m_inProps)
			{
				SPWorkflow workflow = m_inProps.Workflow;
				if (null != workflow)
				{
					return DateTime.SpecifyKind(workflow.Modified, DateTimeKind.Utc);
				}
			}
			return Helper.MinimumSharePointDate();
		}
	}

	public string AssociationTitle
	{
		get
		{
			if (null != m_inProps)
			{
				SPWorkflow workflow = m_inProps.Workflow;
				if (null != workflow)
				{
					return workflow.ParentAssociation.Name;
				}
			}
			return string.Empty;
		}
	}

	public string WorkflowStatusUrl
	{
		get
		{
			if (null != m_inProps)
			{
				SPWorkflow workflow = m_inProps.Workflow;
				if (null != workflow)
				{
					return SPUrlUtility.CombineUrl(m_inProps.WebUrl, workflow.StatusUrl);
				}
			}
			return string.Empty;
		}
	}

	public string ItemName
	{
		get
		{
			if (null != m_inProps)
			{
				SPWorkflow workflow = m_inProps.Workflow;
				if (null != workflow)
				{
					return workflow.ItemName;
				}
			}
			return string.Empty;
		}
	}

	public bool AllowManual
	{
		get
		{
			if (null != m_inProps)
			{
				SPWorkflow workflow = m_inProps.Workflow;
				if (workflow != null && null != workflow.ParentAssociation)
				{
					return workflow.ParentAssociation.AllowManual;
				}
			}
			return false;
		}
	}

	public bool PermissionsManual
	{
		get
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Invalid comparison between Unknown and I8
			if (null != m_inProps)
			{
				SPWorkflow workflow = m_inProps.Workflow;
				if (workflow != null && null != workflow.ParentAssociation)
				{
					return (long)workflow.ParentAssociation.PermissionsManual != 0;
				}
			}
			return false;
		}
	}

	public bool AutoStartCreate
	{
		get
		{
			if (null != m_inProps)
			{
				SPWorkflow workflow = m_inProps.Workflow;
				if (workflow != null && null != workflow.ParentAssociation)
				{
					return workflow.ParentAssociation.AutoStartCreate;
				}
			}
			return false;
		}
	}

	public bool AutoStartChange
	{
		get
		{
			if (null != m_inProps)
			{
				SPWorkflow workflow = m_inProps.Workflow;
				if (workflow != null && null != workflow.ParentAssociation)
				{
					return workflow.ParentAssociation.AutoStartChange;
				}
			}
			return false;
		}
	}

	public bool AllowDefaultContentApproval
	{
		get
		{
			if (null != m_inProps)
			{
				if (Guid.Empty == m_inProps.ListId)
				{
					return false;
				}
				SPWorkflow workflow = m_inProps.Workflow;
				SPWorkflowTemplate val = null;
				if (workflow != null && null != workflow.ParentAssociation)
				{
					val = workflow.ParentAssociation.BaseTemplate;
				}
				SPList val2 = Web.Lists[m_inProps.ListId];
				if (val2 != null && val != null && val.AllowDefaultContentApproval)
				{
					return workflow.ParentAssociation.Id == val2.DefaultContentApprovalWorkflowId;
				}
			}
			return false;
		}
	}

	public string TaskListGuid
	{
		get
		{
			if (null != m_inProps)
			{
				return m_inProps.TaskListId.ToString("B", CultureInfo.InvariantCulture);
			}
			return string.Empty;
		}
	}

	public string CurrentWebUrl
	{
		get
		{
			if (null != m_inProps)
			{
				return m_inProps.WebUrl;
			}
			return string.Empty;
		}
	}

	public string CurrentItemUrl
	{
		get
		{
			try
			{
				return m_inProps.Workflow.FieldUrlValueForParentItem.Url;
			}
			catch (NullReferenceException)
			{
			}
			return string.Empty;
		}
	}

	private static bool UsePath => SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_supportPoundPercent, "11/30/2016", "Support PoundPercent for Theming");

	public void Initialize(SPWorkflowActivationProperties inProps)
	{
		Initialize(inProps, null);
	}

	public void Initialize(SPWorkflowActivationProperties inProps, IWorkflowWebProvider inWorkflowWebProvider)
	{
		if (!m_bInitialized)
		{
			m_bInitialized = true;
			m_inProps = inProps;
			m_siteId = inProps.SiteId;
			m_webId = inProps.WebId;
		}
		WorkflowWebProvider = inWorkflowWebProvider;
	}

	public void Dispose()
	{
		if (WorkflowWebProvider == null && m_webs != null)
		{
			for (int i = 0; i < m_webs.Count; i++)
			{
				if (m_webs[i] != null)
				{
					m_webs[i].Site.Close();
				}
			}
		}
		m_webs = null;
		if (null != m_inProps)
		{
			m_inProps.Dispose();
		}
		GC.SuppressFinalize(this);
	}

	private Hashtable ListItemCache(SPList list)
	{
		if (list.HasExternalDataSource)
		{
			if (_listItemCacheExternalData == null)
			{
				_listItemCacheExternalData = new Hashtable();
			}
			return _listItemCacheExternalData;
		}
		if (_listItemCache == null)
		{
			_listItemCache = new Hashtable();
		}
		return _listItemCache;
	}

	private string KeyOfListItem(SPList list, int listItem)
	{
		return list.ID.ToString() + listItem;
	}

	private string KeyOfListItem(SPList list, string listItem)
	{
		return list.ID.ToString() + listItem;
	}

	private string KeyOfListItem(SPList list, SPItemKey listItem)
	{
		if (list.HasExternalDataSource)
		{
			return KeyOfListItem(list, listItem.Key);
		}
		return KeyOfListItem(list, listItem.Id);
	}

	private bool IsListItemCached(SPList list, int listItem)
	{
		return ListItemCache(list).ContainsKey(KeyOfListItem(list, listItem));
	}

	private bool IsListItemCached(SPList list, string listItem)
	{
		return ListItemCache(list).ContainsKey(KeyOfListItem(list, listItem));
	}

	private bool IsListItemCached(SPList list, SPItemKey listItem)
	{
		if (list.HasExternalDataSource)
		{
			return IsListItemCached(list, listItem.Key);
		}
		return IsListItemCached(list, listItem.Id);
	}

	private CacheRecord GetCacheRecord(SPList list, SPItemKey listItem)
	{
		CacheRecord cacheRecord = null;
		string key = KeyOfListItem(list, listItem);
		if (IsListItemCached(list, listItem))
		{
			return (CacheRecord)ListItemCache(list)[key];
		}
		cacheRecord = ((!list.HasExternalDataSource) ? new CacheRecord(list.GetItemById(listItem.Id)) : new CacheRecord(listItem.GetItemByIdFromList(list)));
		ListItemCache(list).Add(key, cacheRecord);
		return cacheRecord;
	}

	public SPListItem GetListItem(SPList list, int listItem)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		return GetListItem(list, new SPItemKey(listItem));
	}

	public SPListItem GetListItem(SPList list, SPItemKey listItem)
	{
		CacheRecord cacheRecord = GetCacheRecord(list, listItem);
		if (null == cacheRecord)
		{
			return null;
		}
		return cacheRecord.Item;
	}

	public void CacheFieldValue(SPList list, int listItem, string fieldname, object theval)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		CacheFieldValue(list, new SPItemKey(listItem), fieldname, theval);
	}

	internal void CacheFieldValue(SPList list, SPItemKey listItem, string fieldname, object theval)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		try
		{
			CacheRecord cacheRecord = GetCacheRecord(list, listItem);
			if (!list.HasExternalDataSource)
			{
				SPFieldType fieldType = Helper.GetFieldType(this, list.ID, fieldname);
				if ((int)fieldType == 23 && theval != null)
				{
					theval = Helper.IntValueFromModStatValue(theval.ToString());
				}
				((SPItem)cacheRecord.Item)[fieldname] = theval;
				if (cacheRecord.IsNew && (int)list.BaseType == 1 && string.CompareOrdinal(fieldname, "FileLeafRef") == 0 && theval is string)
				{
					cacheRecord.NewFileName = theval as string;
				}
			}
			else
			{
				cacheRecord.EntityInstanceFieldValues[fieldname] = theval;
			}
			cacheRecord.Dirty = true;
		}
		catch (Exception)
		{
		}
	}

	public void CacheUnsavedListItem(SPList list, int listItem, Hashtable properties)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		CacheUnsavedListItem(list, new SPItemKey(listItem), properties, null);
	}

	internal void CacheUnsavedListItem(SPList list, SPItemKey listItem, Hashtable properties)
	{
		CacheUnsavedListItem(list, listItem, properties, null);
	}

	internal void CacheUnsavedListItem(SPList list, int listItem, Hashtable properties, string fileName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		CacheUnsavedListItem(list, new SPItemKey(listItem), properties, fileName);
	}

	internal void CacheUnsavedListItem(SPList list, SPItemKey listItem, Hashtable properties, string fileName)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Invalid comparison between Unknown and I4
		try
		{
			SPListItem val = null;
			CacheRecord cacheRecord = null;
			if (SPItemKey.IsEmpty(listItem))
			{
				return;
			}
			string key = KeyOfListItem(list, listItem);
			if (!list.HasExternalDataSource)
			{
				val = list.Items.Add();
				val[SPBuiltInFieldId.ID] = listItem;
				val.IsNewForWorkflow = true;
			}
			if (IsListItemCached(list, listItem))
			{
				Debug.Assert(condition: false);
				return;
			}
			cacheRecord = new CacheRecord(val);
			cacheRecord.Dirty = true;
			cacheRecord.IsNew = true;
			cacheRecord.NewFileName = fileName;
			ListItemCache(list).Add(key, cacheRecord);
			if (null == properties)
			{
				return;
			}
			IDictionaryEnumerator enumerator = properties.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string text = enumerator.Key as string;
				object obj = enumerator.Value;
				if (list.HasExternalDataSource)
				{
					cacheRecord.EntityInstanceFieldValues[text] = obj;
					continue;
				}
				SPFieldType fieldType = Helper.GetFieldType(this, list.ID, text);
				if ((int)fieldType == 23 && obj != null)
				{
					obj = Helper.IntValueFromModStatValue(obj.ToString());
				}
				((SPItem)val)[text] = obj;
			}
		}
		catch (NotImplementedException)
		{
			throw;
		}
		catch
		{
		}
	}

	private bool FieldEquals(SPListItem item, string fieldname, object value)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Invalid comparison between Unknown and I4
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Invalid comparison between Unknown and I4
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Invalid comparison between Unknown and I4
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Invalid comparison between Unknown and I4
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Invalid comparison between Unknown and I4
		try
		{
			if (item.ParentList.HasExternalDataSource)
			{
				throw new NotImplementedException();
			}
			SPField field = item.ParentList.Fields.GetField(fieldname);
			SPFieldType type = field.Type;
			if ((int)type == 4)
			{
				object obj = ((SPItem)item)[fieldname];
				if (null != obj)
				{
					obj = DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Local);
				}
				return Helper.Compare("EqualNoTime", obj, value);
			}
			if (((int)type == 7 || (int)type == 20) && value is string)
			{
				string text = (string)((SPItem)item)[fieldname];
				int num = text.IndexOf(";#");
				if (num >= 0)
				{
					text = text.Substring(num + 2);
				}
				return Helper.Compare("Equal", text, value);
			}
			if ((int)type == 23 && value is string)
			{
				string text = (string)((SPItem)item)[fieldname];
				string rhsValue = Helper.IntValueFromModStatValue((string)value);
				return Helper.Compare("Equal", text, rhsValue);
			}
			if ((int)type == 9 || (int)type == 10)
			{
				if (!(value is double))
				{
					value = Convert.ToDouble(value, CultureInfo.InvariantCulture);
				}
				return Helper.Compare("Equal", ((SPItem)item)[fieldname], value);
			}
			if ((int)type == 11 && value is string)
			{
				string text2 = string.Empty;
				if (((SPItem)item)[fieldname] != null)
				{
					text2 = ((SPItem)item)[fieldname].ToString();
					int num2 = text2.IndexOf(", ");
					if (num2 > -1)
					{
						text2 = text2.Substring(0, num2);
					}
				}
				return Helper.Compare("Equal", text2, value);
			}
			if ((int)type == 15 && value is string)
			{
				string text2 = (string)value;
				int num3 = 0;
				int num4 = text2.Length;
				bool flag = false;
				if (text2.StartsWith(";#"))
				{
					flag = true;
					num3 = 2;
				}
				if (text2.EndsWith(";#"))
				{
					flag = true;
					num4 -= 2;
				}
				if (flag)
				{
					int num5 = num4 - num3;
					text2 = ((num5 > 0) ? text2.Substring(num3, num5) : string.Empty);
				}
				return Helper.Compare("Equal", text2, value);
			}
			return Helper.Compare("Equal", ((SPItem)item)[fieldname], value);
		}
		catch (NotImplementedException)
		{
			throw;
		}
		catch
		{
		}
		return false;
	}

	public SPItemKey GetMatchFromCache(SPList list, string fieldname, object value)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		SPItemKey val = null;
		string text = list.ID.ToString();
		IDictionaryEnumerator enumerator = ListItemCache(list).GetEnumerator();
		while (enumerator.MoveNext())
		{
			CacheRecord cacheRecord = (CacheRecord)enumerator.Value;
			if (!cacheRecord.Dirty || !((string)enumerator.Key).StartsWith(text))
			{
				continue;
			}
			string text2 = ((string)enumerator.Key).Substring(text.Length);
			if (!list.HasExternalDataSource)
			{
				if (FieldEquals(cacheRecord.Item, fieldname, value))
				{
					int num = int.Parse(text2);
					if (val == (SPItemKey)null || num < val.Id)
					{
						val = new SPItemKey(num);
					}
				}
			}
			else if (cacheRecord.EntityInstanceFieldValues.Contains(fieldname) && Helper.Compare("Equal", cacheRecord.EntityInstanceFieldValues[fieldname], value) && (val == (SPItemKey)null || string.Compare(text2, val.Key, StringComparison.Ordinal) < 0))
			{
				val = new SPItemKey(text2);
			}
		}
		return (val == (SPItemKey)null) ? SPItemKey.Empty : val;
	}

	public bool CacheNoLongerMatches(SPList list, int listItem, string fieldname, object value)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return CacheNoLongerMatches(list, new SPItemKey(listItem), fieldname, value);
	}

	internal bool CacheNoLongerMatches(SPList list, SPItemKey listItem, string fieldname, object value)
	{
		if (!IsListItemCached(list, listItem))
		{
			return false;
		}
		CacheRecord cacheRecord = (CacheRecord)ListItemCache(list)[KeyOfListItem(list, listItem.Key)];
		if (!cacheRecord.Dirty)
		{
			return false;
		}
		if (list.HasExternalDataSource)
		{
			return !cacheRecord.EntityInstanceFieldValues.Contains(fieldname) || !Helper.Compare("Equal", cacheRecord.EntityInstanceFieldValues[fieldname], value);
		}
		return !FieldEquals(cacheRecord.Item, fieldname, value);
	}

	internal void CachePermissions(SPList list, SPItemKey listItem, HybridDictionary permissions)
	{
		if (list == null)
		{
			throw new ArgumentNullException();
		}
		CacheRecord cacheRecord = GetCacheRecord(list, listItem);
		cacheRecord.Permissions = permissions;
		cacheRecord.IsPermissionsResetInCache = false;
	}

	internal void CacheResetPermissions(SPList list, SPItemKey listItem)
	{
		if (list == null)
		{
			throw new ArgumentNullException();
		}
		CacheRecord cacheRecord = GetCacheRecord(list, listItem);
		cacheRecord.Permissions = null;
		cacheRecord.IsPermissionsResetInCache = true;
	}

	private HybridDictionary GetPermissionsAsOwner(CacheRecord item)
	{
		if (item == null)
		{
			throw new ArgumentNullException();
		}
		HybridDictionary specialPermissions = new HybridDictionary();
		GetPermissionsAsOwnerInternal(item, Web, ref specialPermissions);
		return specialPermissions;
	}

	private static void GetPermissionsAsOwnerInternal(CacheRecord item, SPWeb ownerWeb, ref HybridDictionary specialPermissions)
	{
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Expected O, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected O, but got Unknown
		SPSecurableObject val = null;
		SPList val2 = ownerWeb.Lists[item.Item.ParentList.ID];
		if (val2.HasExternalDataSource)
		{
			throw new NotSupportedException();
		}
		if (item.IsNew || item.IsPermissionsResetInCache)
		{
			string text = null;
			SPResourcePath val3 = null;
			if (item.IsNew && !string.IsNullOrEmpty(item.NewFileName))
			{
				string directoryName = Path.GetDirectoryName(item.NewFileName);
				directoryName = directoryName.Replace('\\', '/');
				if (UsePath)
				{
					val3 = SPResourcePath.Concat(val2.RootFolder.Path, SPResourcePath.FromDecodedUrl("/" + directoryName));
				}
				else
				{
					text = val2.RootFolder.Url + "/" + directoryName;
				}
			}
			else if (item.Item.Url.LastIndexOf("/") > 0)
			{
				if (UsePath)
				{
					val3 = SPResourcePath.FromDecodedUrl(item.Item.Url.Substring(0, item.Item.Url.LastIndexOf("/")));
				}
				else
				{
					text = item.Item.Url.Substring(0, item.Item.Url.LastIndexOf("/"));
				}
			}
			if (UsePath && !SPResourcePath.IsNullOrEmpty(val3))
			{
				val3 = SPUrlUtility.CombineUrl(ownerWeb.ServerRelativePath, val3);
			}
			else if (!UsePath && string.IsNullOrEmpty(text))
			{
				text = SPUrlUtility.CombineUrl(ownerWeb.ServerRelativeUrl, text);
			}
			try
			{
				if (UsePath && !SPResourcePath.IsNullOrEmpty(val3))
				{
					val = (SPSecurableObject)(object)ownerWeb.GetListItem(val3);
				}
				else if (!UsePath && !string.IsNullOrEmpty(text))
				{
					val = (SPSecurableObject)(object)ownerWeb.GetListItem(text);
				}
			}
			catch (FileNotFoundException)
			{
			}
			if (val == null)
			{
				val = (SPSecurableObject)(object)val2;
			}
		}
		else
		{
			val = (SPSecurableObject)(object)val2.GetItemById(((SPItem)item.Item).ID);
		}
		foreach (SPRoleAssignment item2 in (SPBaseCollection)val.RoleAssignments)
		{
			SPRoleAssignment val4 = item2;
			ArrayList arrayList = new ArrayList();
			foreach (SPRoleDefinition item3 in (SPBaseCollection)val4.RoleDefinitionBindings)
			{
				SPRoleDefinition val5 = item3;
				arrayList.Add(val5.Id);
			}
			specialPermissions[((SPMember)val4.Member).ID] = arrayList;
		}
	}

	internal HybridDictionary GetCachedPermissions(SPList list, SPItemKey listItem)
	{
		if (list == null)
		{
			throw new ArgumentNullException();
		}
		CacheRecord cacheRecord = GetCacheRecord(list, listItem);
		if (cacheRecord.Permissions == null)
		{
			cacheRecord.Permissions = GetPermissionsAsOwner(cacheRecord);
			cacheRecord.IsPermissionsResetInCache = false;
		}
		return cacheRecord.Permissions;
	}

	internal SPCheckOutType GetCheckOutType(SPList list, SPItemKey item)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		CacheRecord cacheRecord = GetCacheRecord(list, item);
		SPCheckOutType result = (SPCheckOutType)2;
		if (cacheRecord.Item.File != null)
		{
			result = cacheRecord.Item.File.CheckOutType;
		}
		if (cacheRecord.HasNewCheckOutType)
		{
			result = cacheRecord.CheckOutType;
		}
		return result;
	}

	internal void SetCheckOutType(SPList list, SPItemKey item, SPCheckOutType type)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		CacheRecord cacheRecord = GetCacheRecord(list, item);
		if (cacheRecord.Item.File != null)
		{
			cacheRecord.HasNewCheckOutType = true;
			cacheRecord.CheckOutType = type;
		}
	}
}
