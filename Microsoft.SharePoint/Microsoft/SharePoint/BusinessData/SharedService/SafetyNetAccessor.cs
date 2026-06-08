using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.BusinessData.SystemSpecific;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200388C RID: 14476
	internal class SafetyNetAccessor
	{
		// Token: 0x060217FB RID: 137211 RVA: 0x00BAC2E1 File Offset: 0x00BAA4E1
		protected SafetyNetAccessor()
		{
		}

		// Token: 0x1700A89A RID: 43162
		// (get) Token: 0x060217FC RID: 137212 RVA: 0x00BAC2EC File Offset: 0x00BAA4EC
		public static SafetyNetAccessor Value
		{
			get
			{
				if (SafetyNetAccessor.value == null)
				{
					lock (SafetyNetAccessor.syncRoot)
					{
						if (SafetyNetAccessor.value == null)
						{
							SafetyNetAccessor.value = new SafetyNetAccessor();
						}
					}
				}
				return SafetyNetAccessor.value;
			}
		}

		// Token: 0x060217FD RID: 137213 RVA: 0x00BAC344 File Offset: 0x00BAA544
		public SafetyNetStruct[] GetSafetyNetStructs(DbSessionWrapper dbSessionWrapper)
		{
			if (dbSessionWrapper == null)
			{
				throw new ArgumentNullException("dbSessionWrapper");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSafetyNetConfigs", dbSessionWrapper);
			List<SafetyNetStruct> list = new List<SafetyNetStruct>();
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				bool flag = dataReader.Read();
				while (flag)
				{
					list.Add(this.GetStruct(dataReader));
					flag = dataReader.Read();
				}
			}
			return list.ToArray();
		}

		// Token: 0x060217FE RID: 137214 RVA: 0x00BAC3C0 File Offset: 0x00BAA5C0
		public void SetSafetyNetStruct(SafetyNetStruct safetyNetStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (safetyNetStruct == null)
			{
				throw new ArgumentNullException("safetyNetStruct");
			}
			if (dbSessionWrapper == null)
			{
				throw new ArgumentNullException("dbSessionWrapper");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_SetSafetyNetConfig", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("ThrottleScope", DbType.Int32, safetyNetStruct.ThrottleScope, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("ThrottleType", DbType.Int32, safetyNetStruct.ThrottleType, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("MaxValue", DbType.Int32, safetyNetStruct.MaxLimit, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("DefaultValue", DbType.Int32, safetyNetStruct.DefaultLimit, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("Enabled", DbType.Int32, safetyNetStruct.Enabled, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("ProxyId", DbType.Guid, safetyNetStruct.ProxyId, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
		}

		// Token: 0x060217FF RID: 137215 RVA: 0x00BAC4B8 File Offset: 0x00BAA6B8
		public void RemoveSafetyNetStruct(SafetyNetStruct safetyNetStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (safetyNetStruct == null)
			{
				throw new ArgumentNullException("safetyNetStruct");
			}
			if (dbSessionWrapper == null)
			{
				throw new ArgumentNullException("dbSessionWrapper");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_RemoveSafetyNetConfig", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("ThrottleScope", DbType.Int32, safetyNetStruct.ThrottleScope, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("ThrottleType", DbType.Int32, safetyNetStruct.ThrottleType, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("ProxyId", DbType.Guid, safetyNetStruct.ProxyId, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
		}

		// Token: 0x06021800 RID: 137216 RVA: 0x00BAC554 File Offset: 0x00BAA754
		private SafetyNetStruct GetStruct(IDataReader reader)
		{
			int num = (int)reader["ThrottleScope"];
			int num2 = (int)reader["ThrottleType"];
			int num3 = (int)reader["Max"];
			int num4 = (int)reader["Default"];
			bool flag = (bool)reader["Enabled"];
			Guid guid = (Guid)reader["ProxyId"];
			return new SafetyNetStruct((ThrottleScope)num, (ThrottleType)num2, num3, num4, flag, guid);
		}

		// Token: 0x0401B040 RID: 110656
		private static SafetyNetAccessor value;

		// Token: 0x0401B041 RID: 110657
		private static object syncRoot = new object();
	}
}
