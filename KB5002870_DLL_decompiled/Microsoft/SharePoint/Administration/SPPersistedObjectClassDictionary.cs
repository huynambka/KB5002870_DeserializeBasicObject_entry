using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPPersistedObjectClassDictionary
{
	private Dictionary<Guid, SPPersistedObjectClassRecord> m_Classes;

	internal Dictionary<Guid, SPPersistedObjectClassRecord> Classes => m_Classes;

	public bool Initialize(SPConfigurationDatabase configDb)
	{
		Dictionary<Guid, SPPersistedObjectClassRecord> classes = null;
		bool result = false;
		try
		{
			using SqlCommand command = new SqlCommand("SELECT Id, BaseClassId FROM Classes");
			using SqlDataReader dr = configDb.SqlSession.ExecuteReader(command, retryForDeadLock: true);
			m_Classes = ReadFromReader(dr);
			result = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17946009u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectClassDictionary.Initialize: Failed to initialize class cache. Exception: {0}", ex);
			m_Classes = null;
			result = false;
		}
		if (m_Classes == null)
		{
			m_Classes = classes;
		}
		return result;
	}

	private static Dictionary<Guid, SPPersistedObjectClassRecord> ReadFromReader(SqlDataReader dr)
	{
		Dictionary<Guid, SPPersistedObjectClassRecord> dictionary = new Dictionary<Guid, SPPersistedObjectClassRecord>();
		while (dr.Read())
		{
			Guid guid = dr.GetGuid(0);
			Guid guid2 = dr.GetGuid(1);
			SPPersistedObjectClassRecord value = new SPPersistedObjectClassRecord(guid, guid2);
			if (dictionary.ContainsKey(guid))
			{
				dictionary.TryGetValue(guid, out var value2);
				ULS.SendTraceTag(17946010u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectClassDictionary.ReadFromReader: Detected duplicate entry [{0}], will not add new entry [{1}].", value2.ToString(), value.ToString());
			}
			else
			{
				dictionary.Add(guid, value);
			}
		}
		return dictionary;
	}

	internal bool InitializeFromReader(SqlDataReader dr)
	{
		m_Classes = ReadFromReader(dr);
		return m_Classes != null;
	}

	internal bool InitializeFromDictionary(Dictionary<Guid, SPPersistedObjectClassRecord> classes)
	{
		m_Classes = new Dictionary<Guid, SPPersistedObjectClassRecord>(classes);
		return m_Classes != null;
	}

	public bool IsSubclassOf(Guid subClassId, Guid parentId)
	{
		bool result = false;
		Guid key = subClassId;
		SPPersistedObjectClassRecord value;
		while (m_Classes.TryGetValue(key, out value))
		{
			if (value.Id == parentId)
			{
				result = true;
				break;
			}
			if (value.Id == value.BaseClassId)
			{
				break;
			}
			key = value.BaseClassId;
		}
		return result;
	}

	public Guid GetBaseClass(Guid classId)
	{
		Guid result = Guid.Empty;
		if (m_Classes.TryGetValue(classId, out var value))
		{
			result = value.BaseClassId;
		}
		return result;
	}
}
