using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.BusinessData.SystemSpecific;

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class SafetyNetAccessor
{
	private static SafetyNetAccessor value;

	private static object syncRoot = new object();

	public static SafetyNetAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new SafetyNetAccessor();
					}
				}
			}
			return value;
		}
	}

	protected SafetyNetAccessor()
	{
	}

	public SafetyNetStruct[] GetSafetyNetStructs(DbSessionWrapper dbSessionWrapper)
	{
		if (dbSessionWrapper == null)
		{
			throw new ArgumentNullException("dbSessionWrapper");
		}
		IDbCommand command = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSafetyNetConfigs", dbSessionWrapper);
		List<SafetyNetStruct> list = new List<SafetyNetStruct>();
		using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(command))
		{
			bool flag = dataReader.Read();
			while (flag)
			{
				list.Add(GetStruct(dataReader));
				flag = dataReader.Read();
			}
		}
		return list.ToArray();
	}

	public void SetSafetyNetStruct(SafetyNetStruct safetyNetStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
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

	public void RemoveSafetyNetStruct(SafetyNetStruct safetyNetStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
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

	private SafetyNetStruct GetStruct(IDataReader reader)
	{
		int num = (int)reader["ThrottleScope"];
		int num2 = (int)reader["ThrottleType"];
		int maxLimit = (int)reader["Max"];
		int defaultLimit = (int)reader["Default"];
		bool enabled = (bool)reader["Enabled"];
		Guid proxyId = (Guid)reader["ProxyId"];
		return new SafetyNetStruct((ThrottleScope)num, (ThrottleType)num2, maxLimit, defaultLimit, enabled, proxyId);
	}
}
