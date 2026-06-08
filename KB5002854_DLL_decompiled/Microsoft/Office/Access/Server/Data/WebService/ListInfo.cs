using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Data.WebService;

internal class ListInfo
{
	private SPList m_list;

	private SPListItemCollection m_listItems;

	private Dictionary<int, int> m_clientIdToServerId;

	private Dictionary<string, string> m_fieldNameToRelatedListName;

	private Dictionary<int, Update> m_SuccessfulUpdatesById;

	private Dictionary<string, SPFieldType> m_ClientFieldsToType;

	private int m_numUpdates;

	private int m_itemCount;

	private bool m_hasLookups;

	private AfterEvents m_afterEvents;

	private bool m_cannotStartAfterEvents;

	public SPList List => m_list;

	public SPListItemCollection ListItems
	{
		get
		{
			if (m_listItems == null)
			{
				m_listItems = m_list.GetItems(TrivialQuery);
				m_listItems.BeginLoadData();
			}
			return m_listItems;
		}
	}

	public Dictionary<int, int> ClientIdToServerId
	{
		get
		{
			if (m_clientIdToServerId == null)
			{
				m_clientIdToServerId = new Dictionary<int, int>(m_numUpdates);
			}
			return m_clientIdToServerId;
		}
	}

	public Dictionary<string, string> FieldNameToListInfoLookup => m_fieldNameToRelatedListName;

	public Dictionary<int, Update> SuccessfulUpdatesById
	{
		get
		{
			if (m_SuccessfulUpdatesById == null)
			{
				m_SuccessfulUpdatesById = new Dictionary<int, Update>(m_numUpdates);
			}
			return m_SuccessfulUpdatesById;
		}
	}

	public Dictionary<string, SPFieldType> ClientFieldsToType => m_ClientFieldsToType;

	public bool HasLookups => m_hasLookups;

	public int ItemCount => m_itemCount;

	public AfterEvents AfterEvents => m_afterEvents;

	public bool CannotStartAfterEvents
	{
		get
		{
			return m_cannotStartAfterEvents;
		}
		set
		{
			m_cannotStartAfterEvents = value;
		}
	}

	internal static SPQuery TrivialQuery
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPQuery val = new SPQuery();
			val.Query = "<Where><Eq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">-1</Value></Eq></Where>";
			val.ViewFields = "<FieldRef Name=\"ID\"/>";
			return val;
		}
	}

	public ListInfo(SPList list, int numUpdates)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		m_list = list;
		m_numUpdates = numUpdates;
		m_itemCount = list.ItemCount;
		m_fieldNameToRelatedListName = new Dictionary<string, string>();
		m_ClientFieldsToType = new Dictionary<string, SPFieldType>();
		foreach (SPField item in (SPBaseCollection)m_list.Fields)
		{
			SPField val = item;
			if (val.Hidden && !string.Equals(val.InternalName, "owshiddenversion", StringComparison.Ordinal))
			{
				continue;
			}
			m_ClientFieldsToType.Add(val.InternalName, val.Type);
			if ((int)val.Type != 7)
			{
				continue;
			}
			SPFieldLookup val2 = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
			if (val2 == null || !(val2.LookupWebId == m_list.ParentWeb.ID))
			{
				continue;
			}
			string value;
			try
			{
				if (!string.IsNullOrEmpty(val2.LookupList))
				{
					Guid guid = new Guid(val2.LookupList);
					SPList val3 = list.ParentWeb.Lists[guid];
					value = val3.Title;
				}
				else
				{
					value = val2.LookupList;
				}
			}
			catch (FormatException)
			{
				value = val2.LookupList;
			}
			if (!string.IsNullOrEmpty(value))
			{
				m_fieldNameToRelatedListName.Add(val.InternalName, value);
				m_hasLookups = true;
			}
		}
		m_afterEvents = DataMacrosHelper.GetAfterEventsForList(list);
	}

	internal void IncrementItemCount()
	{
		m_itemCount++;
	}

	internal void DecrementItemCount()
	{
		m_itemCount--;
	}

	internal string GetViewFields()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		CamlBuilder camlBuilder = new CamlBuilder(m_ClientFieldsToType.Count);
		foreach (string key in m_ClientFieldsToType.Keys)
		{
			if ((int)m_ClientFieldsToType[key] == 7)
			{
				camlBuilder.WriteLookupFieldRef(key);
			}
			else
			{
				camlBuilder.WriteFieldRef(key);
			}
		}
		return camlBuilder.ToString();
	}
}
