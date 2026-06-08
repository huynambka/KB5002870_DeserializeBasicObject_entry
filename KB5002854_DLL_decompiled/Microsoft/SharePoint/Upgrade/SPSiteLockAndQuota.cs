using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal class SPSiteLockAndQuota
{
	private Guid m_siteId;

	private long m_diskQuota;

	private int m_userQuota;

	private int m_lockFlags;

	private static int s_SiteLockFlagMaskOn = 131075;

	internal static int s_SiteLockFlagNoAccess = 3;

	internal static int s_SiteLockFlagReadOnly = 131072;

	internal Guid SiteId
	{
		get
		{
			return m_siteId;
		}
		set
		{
			m_siteId = value;
		}
	}

	internal long DiskQuota
	{
		get
		{
			return m_diskQuota;
		}
		set
		{
			m_diskQuota = value;
		}
	}

	internal int UserQuota
	{
		get
		{
			return m_userQuota;
		}
		set
		{
			m_userQuota = value;
		}
	}

	internal int LockFlags
	{
		get
		{
			return m_lockFlags;
		}
		set
		{
			m_lockFlags = value;
		}
	}

	internal SPSiteLockAndQuota(Guid siteId, long diskQuota, int userQuota, int lockFlags)
	{
		m_siteId = siteId;
		m_diskQuota = diskQuota;
		m_userQuota = userQuota;
		m_lockFlags = lockFlags;
	}

	internal static void SetLock(SqlSession sqlsession, Guid siteId, int lockFlags, SPLog log)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetSiteLockFlag(siteId, lockFlags & s_SiteLockFlagMaskOn);
		log.DebugTag(2457759u, string.Format(CultureInfo.InvariantCulture, "Setting site [{0}] locks to [{1}]", new object[3]
		{
			siteId,
			lockFlags,
			lockFlags & s_SiteLockFlagMaskOn
		}));
		sqlsession.ExecuteNonQuery(sPSqlCommand);
	}

	internal static int GetLock(SqlSession sqlsession, Guid siteId, SPLog log)
	{
		int num = 0;
		SqlParameter Flag;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteLockFlagOutput(siteId, out Flag))
		{
			sqlsession.ExecuteNonQuery(sPSqlCommand);
			if (Flag.Value != DBNull.Value)
			{
				num = (int)Flag.Value;
			}
		}
		log.DebugTag(2457760u, string.Format(CultureInfo.InvariantCulture, "Querying site [{0}] locks: [{1}]", new object[2]
		{
			siteId,
			num & s_SiteLockFlagMaskOn
		}));
		return num & s_SiteLockFlagMaskOn;
	}

	internal static int ModifyLock(SqlSession sqlsession, Guid siteId, SiteLockModifier modifier, SPLog log)
	{
		int num = GetLock(sqlsession, siteId, log);
		int num2 = 0;
		switch (modifier)
		{
		case SiteLockModifier.NoAccess:
			num2 = s_SiteLockFlagNoAccess;
			break;
		case SiteLockModifier.ReadOnly:
			num2 = s_SiteLockFlagReadOnly;
			break;
		case SiteLockModifier.NoChange:
			num2 = num;
			break;
		}
		if (num2 != num)
		{
			SetLock(sqlsession, siteId, num2, log);
		}
		return num;
	}

	internal static SiteLockModifier HigherLockType(SiteLockModifier sourceSiteLockType, int lockFlags)
	{
		if ((lockFlags & s_SiteLockFlagNoAccess) != 0 || sourceSiteLockType == SiteLockModifier.NoAccess)
		{
			return SiteLockModifier.NoAccess;
		}
		if ((lockFlags & s_SiteLockFlagReadOnly) != 0)
		{
			return SiteLockModifier.ReadOnly;
		}
		return sourceSiteLockType;
	}

	internal static ArrayList Disable(SqlSession sqlsession, Guid siteId, SPLog log)
	{
		ArrayList arrayList = new ArrayList();
		log.DebugTag(2457761u, string.Format(CultureInfo.InvariantCulture, "Saving lock and quota..."));
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteLockAndQuota(siteId))
		{
			using SqlDataReader sqlDataReader = sqlsession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader.Read())
			{
				Guid guid = sqlDataReader.GetGuid(0);
				long @int = sqlDataReader.GetInt64(1);
				int int2 = sqlDataReader.GetInt32(2);
				int lockFlags = sqlDataReader.GetInt32(3) & s_SiteLockFlagMaskOn;
				arrayList.Add(new SPSiteLockAndQuota(guid, @int, int2, lockFlags));
			}
			sqlDataReader.Close();
		}
		log.DebugTag(2457762u, string.Format(CultureInfo.InvariantCulture, "{0} sites properties saved.", new object[1] { arrayList.Count }));
		log.DebugTag(2457763u, string.Format(CultureInfo.InvariantCulture, "Turning off lock and quota..."));
		using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_TurnOffSiteLockAndQuota(siteId);
		sqlsession.ExecuteNonQuery(sPSqlCommand2);
		return arrayList;
	}

	internal static void Restore(SqlSession sqlsession, ArrayList list, SPLog log)
	{
		int num = 500;
		if (list == null)
		{
			return;
		}
		log.DebugTag(2457792u, string.Format(CultureInfo.InvariantCulture, "Restoring site quota and locks in {0} sites.", new object[1] { list.Count }));
		for (int i = 0; i < list.Count; i += num)
		{
			using SqlCommand sqlCommand = new SqlCommand("");
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = i; j < Math.Min(list.Count, i + num); j++)
			{
				SPSiteLockAndQuota sPSiteLockAndQuota = (SPSiteLockAndQuota)list[j];
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " EXEC proc_SetSiteLockAndQuota '{0}', {1}, {2}, {3} ", sPSiteLockAndQuota.SiteId, sPSiteLockAndQuota.DiskQuota, sPSiteLockAndQuota.UserQuota, sPSiteLockAndQuota.LockFlags & s_SiteLockFlagMaskOn));
			}
			log.DebugTag(2457793u, string.Format(CultureInfo.InvariantCulture, "Executing sql script to restore site quota and locks."));
			sqlCommand.CommandText = stringBuilder.ToString();
			sqlsession.ExecuteNonQuery(sqlCommand);
		}
		log.DebugTag(2457794u, string.Format(CultureInfo.InvariantCulture, "Restored site quota and locks in {0} sites.", new object[1] { list.Count }));
	}
}
