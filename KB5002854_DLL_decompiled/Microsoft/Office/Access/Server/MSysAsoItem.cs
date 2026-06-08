using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

internal class MSysAsoItem : IMSysAsoItem
{
	private SPListItem m_listItem;

	private SPItemEventDataCollection m_itemDataCollection;

	private int m_listItemId;

	private bool m_validateServerObjects;

	private bool m_nameCached;

	private bool m_objectTypeCached;

	private bool m_serverObjectCached;

	private bool m_serverObjectLastUpdatedCached;

	private bool m_serverObjectLastCompiledCached;

	private bool m_serverObjectPropertiesCached;

	private bool m_supportingObjectsCached;

	private bool m_objectStatusCached;

	private bool m_flagsCached;

	private bool m_uniqueNameTypeCached;

	private bool m_revisionCached;

	private string m_name;

	private AccessServerObjectType m_objectType;

	private string m_serverObject;

	private DateTime m_serverObjectLastUpdated;

	private DateTime m_serverObjectLastCompiled;

	private string m_serverObjectProperties;

	private bool m_objectGuidCached;

	private Guid m_objectGuid;

	private UniqueList<Dependency> m_supportingObjects;

	private AccessServerObjectStatus m_objectStatus;

	private AccessServerObjectFlags m_flags;

	private string m_uniqueNameType;

	private int m_revision;

	private MSysAso m_msysAso;

	public int ID => m_listItemId;

	public MSysAso MSysAso => m_msysAso;

	public string Name
	{
		get
		{
			if (!m_nameCached)
			{
				if (m_itemDataCollection != null)
				{
					m_name = (string)m_itemDataCollection["Title"];
					if (m_name == null && m_listItem != null)
					{
						m_name = (string)((SPItem)m_listItem)["Title"];
					}
				}
				else
				{
					m_name = (string)((SPItem)m_listItem)["Title"];
				}
				m_nameCached = true;
			}
			return m_name;
		}
	}

	public AccessServerObjectType ObjectType
	{
		get
		{
			if (!m_objectTypeCached)
			{
				int result;
				if (m_itemDataCollection != null)
				{
					string text = (string)m_itemDataCollection["Type"];
					if (text == null && m_listItem != null)
					{
						result = (int)((SPItem)m_listItem)["Type"];
					}
					else if (!int.TryParse(text, out result))
					{
						result = -1;
					}
				}
				else
				{
					result = (int)((SPItem)m_listItem)["Type"];
				}
				m_objectType = (AccessServerObjectType)result;
				m_objectTypeCached = true;
			}
			return m_objectType;
		}
	}

	public string UniqueNameType
	{
		get
		{
			if (!m_uniqueNameTypeCached)
			{
				if (m_itemDataCollection != null)
				{
					m_uniqueNameType = (string)m_itemDataCollection["UniqueNameType"];
				}
				else
				{
					m_uniqueNameType = (string)((SPItem)m_listItem)["UniqueNameType"];
				}
				m_uniqueNameTypeCached = true;
			}
			return m_uniqueNameType;
		}
		set
		{
			if (m_itemDataCollection != null)
			{
				m_uniqueNameType = value;
				m_uniqueNameTypeCached = true;
			}
		}
	}

	public int Revision
	{
		get
		{
			if (!m_revisionCached)
			{
				if (m_itemDataCollection != null)
				{
					m_revision = (int)m_itemDataCollection["Revision"];
				}
				else
				{
					object obj = ((SPItem)m_listItem)["Revision"];
					if (obj == null)
					{
						m_revision = 1;
					}
					else
					{
						m_revision = (int)obj;
					}
				}
				m_revisionCached = true;
			}
			return m_revision;
		}
		set
		{
			m_revision = value;
			m_revisionCached = true;
		}
	}

	public string ServerObject
	{
		get
		{
			if (!m_serverObjectCached)
			{
				if (m_itemDataCollection != null)
				{
					m_serverObject = (string)m_itemDataCollection["ServerObject"];
					if (m_serverObject == null && m_listItem != null)
					{
						m_serverObject = (string)((SPItem)m_listItem)["ServerObject"];
					}
				}
				else
				{
					m_serverObject = (string)((SPItem)m_listItem)["ServerObject"];
				}
				if (m_serverObject == null)
				{
					m_serverObject = string.Empty;
				}
				m_serverObjectCached = true;
			}
			return m_serverObject;
		}
		set
		{
			m_serverObject = value;
			m_serverObjectCached = true;
		}
	}

	public string ServerObjectProperties
	{
		get
		{
			if (!m_serverObjectPropertiesCached)
			{
				if (m_itemDataCollection != null)
				{
					m_serverObjectProperties = (string)m_itemDataCollection["ServerObjectProperties"];
				}
				else
				{
					m_serverObjectProperties = (string)((SPItem)m_listItem)["ServerObjectProperties"];
					if (m_serverObjectProperties == null)
					{
						m_serverObjectProperties = string.Empty;
					}
				}
				m_serverObjectPropertiesCached = true;
			}
			return m_serverObjectProperties;
		}
		set
		{
			m_serverObjectProperties = value;
			m_serverObjectPropertiesCached = true;
		}
	}

	public UniqueList<Dependency> SupportingObjects
	{
		get
		{
			if (!m_supportingObjectsCached)
			{
				string supNamesString = ((m_itemDataCollection == null) ? ((string)((SPItem)m_listItem)["SupportingObjectNames"]) : ((string)m_itemDataCollection["SupportingObjectNames"]));
				m_supportingObjects = GetSupportingNamesList(supNamesString);
				m_supportingObjectsCached = true;
			}
			return m_supportingObjects;
		}
		set
		{
			if (value == null)
			{
				m_supportingObjects = new UniqueList<Dependency>();
			}
			else
			{
				m_supportingObjects = value;
			}
			m_supportingObjectsCached = true;
		}
	}

	public Guid ObjectGuid
	{
		get
		{
			if (!m_objectGuidCached)
			{
				try
				{
					if (m_itemDataCollection != null)
					{
						object obj = m_itemDataCollection["ObjectGuid"];
						if (obj != null)
						{
							m_objectGuid = (Guid)m_itemDataCollection["ObjectGuid"];
						}
						else
						{
							m_objectGuid = Guid.Empty;
						}
					}
					else
					{
						string text = (string)((SPItem)m_listItem)["ObjectGuid"];
						if (text == null)
						{
							m_objectGuid = Guid.Empty;
						}
						else
						{
							m_objectGuid = new Guid(text);
						}
					}
				}
				catch (InvalidCastException)
				{
					m_objectGuid = Guid.Empty;
				}
				m_objectGuidCached = true;
			}
			return m_objectGuid;
		}
		set
		{
			m_objectGuid = value;
			m_objectGuidCached = true;
		}
	}

	public SPWeb Web => m_listItem.Web;

	public bool IsSystemObject => (Flags & AccessServerObjectFlags.SystemObject) != 0;

	public AccessServerObjectStatus ObjectStatus
	{
		get
		{
			if (!m_objectStatusCached)
			{
				int result;
				if (m_itemDataCollection != null)
				{
					string s = (string)m_itemDataCollection["Status"];
					if (!int.TryParse(s, out result))
					{
						result = 0;
					}
				}
				else
				{
					result = (int)((SPItem)m_listItem)["Status"];
				}
				m_objectStatus = (AccessServerObjectStatus)result;
				m_objectStatusCached = true;
			}
			return m_objectStatus;
		}
		internal set
		{
			m_objectStatus = value;
			m_objectStatusCached = true;
		}
	}

	internal bool Validate
	{
		get
		{
			return m_validateServerObjects;
		}
		set
		{
			m_validateServerObjects = value;
		}
	}

	internal DateTime ServerObjectLastUpdated
	{
		get
		{
			if (!m_serverObjectLastUpdatedCached)
			{
				if (m_itemDataCollection != null)
				{
					string s = (string)m_itemDataCollection["ServerObjectLastUpdated"];
					if (!DateTime.TryParse(s, out m_serverObjectLastUpdated))
					{
						m_serverObjectLastUpdated = AccessServerConstants.WssMaximumDateTime;
					}
				}
				else
				{
					object obj = ((SPItem)m_listItem)["ServerObjectLastUpdated"];
					if (obj != null)
					{
						m_serverObjectLastUpdated = (DateTime)obj;
					}
					else
					{
						m_serverObjectLastUpdated = AccessServerConstants.WssMaximumDateTime;
					}
				}
			}
			return m_serverObjectLastUpdated;
		}
		set
		{
			m_serverObjectLastUpdated = value;
			m_serverObjectLastUpdatedCached = true;
		}
	}

	internal DateTime ServerObjectLastCompiled
	{
		get
		{
			if (!m_serverObjectLastCompiledCached)
			{
				if (m_itemDataCollection != null)
				{
					string s = (string)m_itemDataCollection["ServerObjectLastCompiled"];
					if (!DateTime.TryParse(s, out m_serverObjectLastCompiled))
					{
						m_serverObjectLastCompiled = AccessServerConstants.WssMinimumDateTime;
					}
				}
				else
				{
					object obj = ((SPItem)m_listItem)["ServerObjectLastCompiled"];
					if (obj != null)
					{
						m_serverObjectLastCompiled = (DateTime)obj;
					}
					else
					{
						m_serverObjectLastCompiled = AccessServerConstants.WssMinimumDateTime;
					}
				}
			}
			return m_serverObjectLastCompiled;
		}
		set
		{
			m_serverObjectLastCompiled = value;
			m_serverObjectLastCompiledCached = true;
		}
	}

	internal AccessServerObjectFlags Flags
	{
		get
		{
			if (!m_flagsCached)
			{
				int result = 0;
				if (m_itemDataCollection != null)
				{
					string s = (string)m_itemDataCollection["Flags"];
					int.TryParse(s, out result);
				}
				else
				{
					object obj = ((SPItem)m_listItem)["Flags"];
					if (obj != null)
					{
						result = (int)obj;
					}
				}
				m_flags = (AccessServerObjectFlags)result;
				m_flagsCached = true;
			}
			return m_flags;
		}
		set
		{
			m_flags = value;
			m_flagsCached = true;
		}
	}

	internal bool HasAttachments => m_listItem.Attachments.Count > 0;

	internal bool IsUserDefinedEntity
	{
		get
		{
			if (ObjectType == AccessServerObjectType.Entity && !string.Equals(Name, "UserInfo", StringComparison.OrdinalIgnoreCase) && !string.Equals(Name, "USysApplicationLog", StringComparison.OrdinalIgnoreCase) && !string.Equals(Name, "MSysASO", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
	}

	internal MSysAsoItem(MSysAso msysAso, SPListItem listItem)
		: this(msysAso, listItem, validate: true)
	{
	}

	internal MSysAsoItem(MSysAso msysAso, SPListItem listItem, bool validate)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		if (validate)
		{
			ValidateWeb(msysAso, listItem.Web);
			ValidateListIsMSysASO(msysAso, listItem);
		}
		m_listItem = listItem;
		m_listItemId = ((SPItem)m_listItem).ID;
		m_msysAso = msysAso;
	}

	internal MSysAsoItem(MSysAso msysAso, SPWeb web)
	{
		ValidateWeb(msysAso, web);
		m_listItem = msysAso.List.AddItem();
		m_msysAso = msysAso;
	}

	internal MSysAsoItem(MSysAso msysAso, SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ValidateWeb(msysAso, msysAso.List.ParentWeb);
		m_itemDataCollection = properties.AfterProperties;
		m_listItemId = properties.ListItemId;
		m_listItem = properties.ListItem;
		m_msysAso = msysAso;
	}

	public void Update()
	{
		WriteToCache();
		if (m_listItem != null && m_itemDataCollection == null)
		{
			((SPItem)m_listItem).Update();
			Refresh();
		}
	}

	public void SystemUpdate(bool incrementListItemVersion)
	{
		WriteToCache();
		if (m_listItem != null && m_itemDataCollection == null)
		{
			m_listItem.SystemUpdate(incrementListItemVersion);
		}
	}

	public void Refresh()
	{
		m_nameCached = false;
		m_objectTypeCached = false;
		m_serverObjectCached = false;
		m_serverObjectPropertiesCached = false;
		m_objectGuidCached = false;
		m_supportingObjectsCached = false;
		m_objectStatusCached = false;
	}

	public SPList EnsureList(SPWeb web)
	{
		if (ObjectType != AccessServerObjectType.Entity)
		{
			return null;
		}
		return web.GetBindableList(ObjectGuid);
	}

	internal bool HasValidObjectName()
	{
		return DataUtilities.IsObjectNameValid(Name, IsSystemQuery());
	}

	internal bool IsServerObject()
	{
		switch (ObjectType)
		{
		case AccessServerObjectType.Entity:
		case AccessServerObjectType.Image:
		case AccessServerObjectType.Cluster:
		case AccessServerObjectType.CompilationStatus:
			return true;
		case AccessServerObjectType.Query:
		case AccessServerObjectType.Form:
		case AccessServerObjectType.Report:
		case AccessServerObjectType.Macro:
			if (!string.IsNullOrEmpty(ServerObject))
			{
				return true;
			}
			break;
		}
		return false;
	}

	internal bool UpdateStatusAndTimeStamp(AccessServerObjectStatus status)
	{
		return UpdateStatusAndTimeStamp(status, updateUserInformation: false);
	}

	internal bool UpdateStatusAndTimeStamp(AccessServerObjectStatus status, bool updateUserInformation)
	{
		//IL_0052: Expected O, but got Unknown
		try
		{
			switch (status)
			{
			case AccessServerObjectStatus.NeedsCompile:
			case AccessServerObjectStatus.Compiling:
			case AccessServerObjectStatus.CompileNotRequired:
				ServerObjectLastUpdated = DateTime.Now;
				break;
			case AccessServerObjectStatus.Compiled:
				ServerObjectLastCompiled = DateTime.Now;
				break;
			}
			ObjectStatus = status;
			if (updateUserInformation)
			{
				Update();
			}
			else
			{
				SystemUpdate(incrementListItemVersion: true);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			switch (ex2.ErrorCode)
			{
			case -2130575339:
			case -2130575338:
			case -2130575305:
				ULS.SendTraceTag(1718563681u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysASOItem.UpdateStatusAndTimeStamp: Item updated or deleted during compilation. ID: {0}. Name: {1}. Type: {2}. {3}", ID, Name, ObjectType, ex2);
				return false;
			default:
				throw;
			}
		}
		return true;
	}

	private static void ValidateWeb(MSysAso msysAso, SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (msysAso == null || msysAso.List == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "web must contain a {0} list.", new object[1] { "MSysASO" }), "web");
		}
	}

	private static void ValidateListIsMSysASO(MSysAso msysAso, SPListItem listItem)
	{
		if (msysAso == null || msysAso.ID != listItem.ParentList.ID)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "listItem must be a {0} list.", new object[1] { "MSysASO" }), "listItem");
		}
	}

	private static UniqueList<Dependency> GetSupportingNamesList(string supNamesString)
	{
		if (string.IsNullOrEmpty(supNamesString))
		{
			return new UniqueList<Dependency>();
		}
		string[] array = supNamesString.Split(AccessServerConstants.DependencyListSeparatorArray);
		UniqueList<Dependency> uniqueList = new UniqueList<Dependency>();
		for (int i = 0; i < array.Length - 1; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				if (!Dependency.TryParse(array[i], out var result))
				{
					throw new ArgumentException("supNamesString");
				}
				uniqueList.Add(result);
			}
		}
		return uniqueList;
	}

	private static string GetSupportingNamesString(UniqueList<Dependency> supNamesList)
	{
		if (supNamesList.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(supNamesList.Count * 40);
		stringBuilder.Append('#');
		for (int i = 0; i < supNamesList.Count; i++)
		{
			stringBuilder.Append(supNamesList[i].ToString());
			stringBuilder.Append('#');
		}
		return stringBuilder.ToString();
	}

	private void WriteToCache()
	{
		if (m_itemDataCollection != null)
		{
			if (m_serverObjectCached)
			{
				m_itemDataCollection.ChangedProperties["ServerObject"] = m_serverObject;
			}
			if (m_serverObjectLastUpdatedCached)
			{
				m_itemDataCollection.ChangedProperties["ServerObjectLastUpdated"] = SPUtility.CreateISO8601DateTimeFromSystemDateTime(m_serverObjectLastUpdated);
			}
			if (m_serverObjectLastCompiledCached)
			{
				m_itemDataCollection.ChangedProperties["ServerObjectLastCompiled"] = SPUtility.CreateISO8601DateTimeFromSystemDateTime(m_serverObjectLastCompiled);
			}
			if (m_serverObjectPropertiesCached)
			{
				m_itemDataCollection.ChangedProperties["ServerObjectProperties"] = m_serverObjectProperties;
			}
			if (m_objectGuidCached)
			{
				m_itemDataCollection.ChangedProperties["ObjectGuid"] = m_objectGuid.ToString();
			}
			if (m_supportingObjectsCached)
			{
				m_itemDataCollection.ChangedProperties["SupportingObjectNames"] = GetSupportingNamesString(m_supportingObjects);
			}
			if (m_objectStatusCached)
			{
				m_itemDataCollection.ChangedProperties["Status"] = (int)m_objectStatus;
			}
			if (m_flagsCached)
			{
				m_itemDataCollection.ChangedProperties["Flags"] = (int)m_flags;
			}
			if (m_uniqueNameTypeCached)
			{
				m_itemDataCollection.ChangedProperties["UniqueNameType"] = m_uniqueNameType;
			}
			if (m_revisionCached)
			{
				m_itemDataCollection.ChangedProperties["Revision"] = m_revision;
			}
		}
		else
		{
			if (m_serverObjectCached)
			{
				((SPItem)m_listItem)["ServerObject"] = m_serverObject;
			}
			if (m_serverObjectPropertiesCached)
			{
				((SPItem)m_listItem)["ServerObjectProperties"] = m_serverObjectProperties;
			}
			if (m_serverObjectLastUpdatedCached)
			{
				((SPItem)m_listItem)["ServerObjectLastUpdated"] = m_serverObjectLastUpdated;
			}
			if (m_serverObjectLastCompiledCached)
			{
				((SPItem)m_listItem)["ServerObjectLastCompiled"] = m_serverObjectLastCompiled;
			}
			if (m_objectGuidCached)
			{
				((SPItem)m_listItem)["ObjectGuid"] = m_objectGuid;
			}
			if (m_supportingObjectsCached)
			{
				((SPItem)m_listItem)["SupportingObjectNames"] = GetSupportingNamesString(m_supportingObjects);
			}
			if (m_objectStatusCached)
			{
				((SPItem)m_listItem)["Status"] = (int)m_objectStatus;
			}
			if (m_flagsCached)
			{
				((SPItem)m_listItem)["Flags"] = (int)m_flags;
			}
			if (m_revisionCached)
			{
				((SPItem)m_listItem)["Revision"] = m_revision;
			}
		}
	}

	private bool IsSystemQuery()
	{
		if (ObjectType == AccessServerObjectType.Query)
		{
			return IsSystemObject;
		}
		return false;
	}
}
