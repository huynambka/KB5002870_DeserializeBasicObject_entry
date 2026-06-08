using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200309F RID: 12447
	internal class SPSiteLockAndQuota
	{
		// Token: 0x17009AD1 RID: 39633
		// (get) Token: 0x0601E200 RID: 123392 RVA: 0x00A6A268 File Offset: 0x00A68468
		// (set) Token: 0x0601E201 RID: 123393 RVA: 0x00A6A270 File Offset: 0x00A68470
		internal Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
			set
			{
				this.m_siteId = value;
			}
		}

		// Token: 0x17009AD2 RID: 39634
		// (get) Token: 0x0601E202 RID: 123394 RVA: 0x00A6A279 File Offset: 0x00A68479
		// (set) Token: 0x0601E203 RID: 123395 RVA: 0x00A6A281 File Offset: 0x00A68481
		internal long DiskQuota
		{
			get
			{
				return this.m_diskQuota;
			}
			set
			{
				this.m_diskQuota = value;
			}
		}

		// Token: 0x17009AD3 RID: 39635
		// (get) Token: 0x0601E204 RID: 123396 RVA: 0x00A6A28A File Offset: 0x00A6848A
		// (set) Token: 0x0601E205 RID: 123397 RVA: 0x00A6A292 File Offset: 0x00A68492
		internal int UserQuota
		{
			get
			{
				return this.m_userQuota;
			}
			set
			{
				this.m_userQuota = value;
			}
		}

		// Token: 0x17009AD4 RID: 39636
		// (get) Token: 0x0601E206 RID: 123398 RVA: 0x00A6A29B File Offset: 0x00A6849B
		// (set) Token: 0x0601E207 RID: 123399 RVA: 0x00A6A2A3 File Offset: 0x00A684A3
		internal int LockFlags
		{
			get
			{
				return this.m_lockFlags;
			}
			set
			{
				this.m_lockFlags = value;
			}
		}

		// Token: 0x0601E208 RID: 123400 RVA: 0x00A6A2AC File Offset: 0x00A684AC
		internal SPSiteLockAndQuota(Guid siteId, long diskQuota, int userQuota, int lockFlags)
		{
			this.m_siteId = siteId;
			this.m_diskQuota = diskQuota;
			this.m_userQuota = userQuota;
			this.m_lockFlags = lockFlags;
		}

		// Token: 0x0601E209 RID: 123401 RVA: 0x00A6A2D4 File Offset: 0x00A684D4
		internal static void SetLock(SqlSession sqlsession, Guid siteId, int lockFlags, SPLog log)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetSiteLockFlag(new Guid?(siteId), new int?(lockFlags & SPSiteLockAndQuota.s_SiteLockFlagMaskOn)))
			{
				log.DebugTag(2457759U, string.Format(CultureInfo.InvariantCulture, "Setting site [{0}] locks to [{1}]", new object[]
				{
					siteId,
					lockFlags,
					lockFlags & SPSiteLockAndQuota.s_SiteLockFlagMaskOn
				}));
				sqlsession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0601E20A RID: 123402 RVA: 0x00A6A368 File Offset: 0x00A68568
		internal static int GetLock(SqlSession sqlsession, Guid siteId, SPLog log)
		{
			int num = 0;
			SqlParameter sqlParameter;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteLockFlagOutput(new Guid?(siteId), out sqlParameter))
			{
				sqlsession.ExecuteNonQuery(spsqlCommand);
				if (sqlParameter.Value != DBNull.Value)
				{
					num = (int)sqlParameter.Value;
				}
			}
			log.DebugTag(2457760U, string.Format(CultureInfo.InvariantCulture, "Querying site [{0}] locks: [{1}]", new object[]
			{
				siteId,
				num & SPSiteLockAndQuota.s_SiteLockFlagMaskOn
			}));
			return num & SPSiteLockAndQuota.s_SiteLockFlagMaskOn;
		}

		// Token: 0x0601E20B RID: 123403 RVA: 0x00A6A408 File Offset: 0x00A68608
		internal static int ModifyLock(SqlSession sqlsession, Guid siteId, SiteLockModifier modifier, SPLog log)
		{
			int @lock = SPSiteLockAndQuota.GetLock(sqlsession, siteId, log);
			int num = 0;
			if (modifier == SiteLockModifier.NoAccess)
			{
				num = SPSiteLockAndQuota.s_SiteLockFlagNoAccess;
			}
			else if (modifier == SiteLockModifier.ReadOnly)
			{
				num = SPSiteLockAndQuota.s_SiteLockFlagReadOnly;
			}
			else if (modifier == SiteLockModifier.NoChange)
			{
				num = @lock;
			}
			if (num != @lock)
			{
				SPSiteLockAndQuota.SetLock(sqlsession, siteId, num, log);
			}
			return @lock;
		}

		// Token: 0x0601E20C RID: 123404 RVA: 0x00A6A44B File Offset: 0x00A6864B
		internal static SiteLockModifier HigherLockType(SiteLockModifier sourceSiteLockType, int lockFlags)
		{
			if ((lockFlags & SPSiteLockAndQuota.s_SiteLockFlagNoAccess) != 0 || sourceSiteLockType == SiteLockModifier.NoAccess)
			{
				return SiteLockModifier.NoAccess;
			}
			if ((lockFlags & SPSiteLockAndQuota.s_SiteLockFlagReadOnly) != 0)
			{
				return SiteLockModifier.ReadOnly;
			}
			return sourceSiteLockType;
		}

		// Token: 0x0601E20D RID: 123405 RVA: 0x00A6A468 File Offset: 0x00A68668
		internal static ArrayList Disable(SqlSession sqlsession, Guid siteId, SPLog log)
		{
			ArrayList arrayList = new ArrayList();
			log.DebugTag(2457761U, string.Format(CultureInfo.InvariantCulture, "Saving lock and quota...", new object[0]));
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteLockAndQuota(new Guid?(siteId)))
			{
				using (SqlDataReader sqlDataReader = sqlsession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						long @int = sqlDataReader.GetInt64(1);
						int int2 = sqlDataReader.GetInt32(2);
						int num = sqlDataReader.GetInt32(3) & SPSiteLockAndQuota.s_SiteLockFlagMaskOn;
						arrayList.Add(new SPSiteLockAndQuota(guid, @int, int2, num));
					}
					sqlDataReader.Close();
				}
			}
			log.DebugTag(2457762U, string.Format(CultureInfo.InvariantCulture, "{0} sites properties saved.", new object[] { arrayList.Count }));
			log.DebugTag(2457763U, string.Format(CultureInfo.InvariantCulture, "Turning off lock and quota...", new object[0]));
			using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_TurnOffSiteLockAndQuota(new Guid?(siteId)))
			{
				sqlsession.ExecuteNonQuery(spsqlCommand2);
			}
			return arrayList;
		}

		// Token: 0x0601E20E RID: 123406 RVA: 0x00A6A5C0 File Offset: 0x00A687C0
		internal static void Restore(SqlSession sqlsession, ArrayList list, SPLog log)
		{
			int num = 500;
			if (list != null)
			{
				log.DebugTag(2457792U, string.Format(CultureInfo.InvariantCulture, "Restoring site quota and locks in {0} sites.", new object[] { list.Count }));
				for (int i = 0; i < list.Count; i += num)
				{
					using (SqlCommand sqlCommand = new SqlCommand(""))
					{
						StringBuilder stringBuilder = new StringBuilder();
						for (int j = i; j < Math.Min(list.Count, i + num); j++)
						{
							SPSiteLockAndQuota spsiteLockAndQuota = (SPSiteLockAndQuota)list[j];
							stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " EXEC proc_SetSiteLockAndQuota '{0}', {1}, {2}, {3} ", new object[]
							{
								spsiteLockAndQuota.SiteId,
								spsiteLockAndQuota.DiskQuota,
								spsiteLockAndQuota.UserQuota,
								spsiteLockAndQuota.LockFlags & SPSiteLockAndQuota.s_SiteLockFlagMaskOn
							}));
						}
						log.DebugTag(2457793U, string.Format(CultureInfo.InvariantCulture, "Executing sql script to restore site quota and locks.", new object[0]));
						sqlCommand.CommandText = stringBuilder.ToString();
						sqlsession.ExecuteNonQuery(sqlCommand);
					}
				}
				log.DebugTag(2457794U, string.Format(CultureInfo.InvariantCulture, "Restored site quota and locks in {0} sites.", new object[] { list.Count }));
			}
		}

		// Token: 0x0401921B RID: 102939
		private Guid m_siteId;

		// Token: 0x0401921C RID: 102940
		private long m_diskQuota;

		// Token: 0x0401921D RID: 102941
		private int m_userQuota;

		// Token: 0x0401921E RID: 102942
		private int m_lockFlags;

		// Token: 0x0401921F RID: 102943
		private static int s_SiteLockFlagMaskOn = 131075;

		// Token: 0x04019220 RID: 102944
		internal static int s_SiteLockFlagNoAccess = 3;

		// Token: 0x04019221 RID: 102945
		internal static int s_SiteLockFlagReadOnly = 131072;
	}
}
