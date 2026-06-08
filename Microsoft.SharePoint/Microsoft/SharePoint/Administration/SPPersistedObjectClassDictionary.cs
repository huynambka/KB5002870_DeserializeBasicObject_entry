using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000967 RID: 2407
	internal class SPPersistedObjectClassDictionary
	{
		// Token: 0x17001C3B RID: 7227
		// (get) Token: 0x060063BF RID: 25535 RVA: 0x002EEF35 File Offset: 0x002ED135
		internal Dictionary<Guid, SPPersistedObjectClassRecord> Classes
		{
			get
			{
				return this.m_Classes;
			}
		}

		// Token: 0x060063C1 RID: 25537 RVA: 0x002EEF48 File Offset: 0x002ED148
		public bool Initialize(SPConfigurationDatabase configDb)
		{
			Dictionary<Guid, SPPersistedObjectClassRecord> dictionary = null;
			bool flag = false;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("SELECT Id, BaseClassId FROM Classes"))
				{
					using (SqlDataReader sqlDataReader = configDb.SqlSession.ExecuteReader(sqlCommand, true))
					{
						this.m_Classes = SPPersistedObjectClassDictionary.ReadFromReader(sqlDataReader);
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17946009U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectClassDictionary.Initialize: Failed to initialize class cache. Exception: {0}", new object[] { ex });
				this.m_Classes = null;
				flag = false;
			}
			if (this.m_Classes == null)
			{
				this.m_Classes = dictionary;
			}
			return flag;
		}

		// Token: 0x060063C2 RID: 25538 RVA: 0x002EF008 File Offset: 0x002ED208
		private static Dictionary<Guid, SPPersistedObjectClassRecord> ReadFromReader(SqlDataReader dr)
		{
			Dictionary<Guid, SPPersistedObjectClassRecord> dictionary = new Dictionary<Guid, SPPersistedObjectClassRecord>();
			while (dr.Read())
			{
				Guid guid = dr.GetGuid(0);
				Guid guid2 = dr.GetGuid(1);
				SPPersistedObjectClassRecord sppersistedObjectClassRecord = new SPPersistedObjectClassRecord(guid, guid2);
				if (dictionary.ContainsKey(guid))
				{
					SPPersistedObjectClassRecord sppersistedObjectClassRecord2;
					dictionary.TryGetValue(guid, out sppersistedObjectClassRecord2);
					ULS.SendTraceTag(17946010U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPPersistedObjectClassDictionary.ReadFromReader: Detected duplicate entry [{0}], will not add new entry [{1}].", new object[]
					{
						sppersistedObjectClassRecord2.ToString(),
						sppersistedObjectClassRecord.ToString()
					});
				}
				else
				{
					dictionary.Add(guid, sppersistedObjectClassRecord);
				}
			}
			return dictionary;
		}

		// Token: 0x060063C3 RID: 25539 RVA: 0x002EF09E File Offset: 0x002ED29E
		internal bool InitializeFromReader(SqlDataReader dr)
		{
			this.m_Classes = SPPersistedObjectClassDictionary.ReadFromReader(dr);
			return this.m_Classes != null;
		}

		// Token: 0x060063C4 RID: 25540 RVA: 0x002EF0B8 File Offset: 0x002ED2B8
		internal bool InitializeFromDictionary(Dictionary<Guid, SPPersistedObjectClassRecord> classes)
		{
			this.m_Classes = new Dictionary<Guid, SPPersistedObjectClassRecord>(classes);
			return this.m_Classes != null;
		}

		// Token: 0x060063C5 RID: 25541 RVA: 0x002EF0D4 File Offset: 0x002ED2D4
		public bool IsSubclassOf(Guid subClassId, Guid parentId)
		{
			bool flag = false;
			Guid guid = subClassId;
			SPPersistedObjectClassRecord sppersistedObjectClassRecord;
			while (this.m_Classes.TryGetValue(guid, out sppersistedObjectClassRecord))
			{
				if (sppersistedObjectClassRecord.Id == parentId)
				{
					flag = true;
					break;
				}
				if (sppersistedObjectClassRecord.Id == sppersistedObjectClassRecord.BaseClassId)
				{
					break;
				}
				guid = sppersistedObjectClassRecord.BaseClassId;
			}
			return flag;
		}

		// Token: 0x060063C6 RID: 25542 RVA: 0x002EF128 File Offset: 0x002ED328
		public Guid GetBaseClass(Guid classId)
		{
			Guid guid = Guid.Empty;
			SPPersistedObjectClassRecord sppersistedObjectClassRecord;
			if (this.m_Classes.TryGetValue(classId, out sppersistedObjectClassRecord))
			{
				guid = sppersistedObjectClassRecord.BaseClassId;
			}
			return guid;
		}

		// Token: 0x04003B87 RID: 15239
		private Dictionary<Guid, SPPersistedObjectClassRecord> m_Classes;
	}
}
