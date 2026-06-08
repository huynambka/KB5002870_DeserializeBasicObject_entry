using System;
using System.Data.SqlClient;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPConfigurationDatabase3
{
	private SPConfigurationDatabase m_configdb;

	internal static string RegistryConnectionString => SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEV3ConfigDb, SPConstants.ConfigDbDsnValueName);

	internal static Guid RegistryId
	{
		get
		{
			string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEV3ConfigDb, SPConstants.ConfigDbIdValueName);
			if (localMachineRegistryValue != null)
			{
				return new Guid(localMachineRegistryValue);
			}
			return Guid.Empty;
		}
	}

	internal SqlSession SqlSession => m_configdb.SqlSession;

	internal SPFarm Farm => m_configdb.Farm;

	internal Version BuildVersion => m_configdb.Farm.Versions[SPConstant.BuildVersionId];

	internal string GetLocalFarmAccountName()
	{
		string text = null;
		SPFarm farm = m_configdb.Farm;
		SPTimerService value = farm.Services.GetValue<SPTimerService>(SPConstants.TimerServiceNamePreviousVersion);
		return value.ProcessIdentity.Username;
	}

	public SPConfigurationDatabase3(SqlConnectionStringBuilder scsb)
	{
		m_configdb = new SPConfigurationDatabase();
		m_configdb.Id = RegistryId;
		m_configdb.AutoResolveMissingTypes = true;
		m_configdb.NoUpdate = true;
		m_configdb.Initialize(scsb, enableCaching: false, checkCompatibility: false);
		m_configdb.SqlSession.BindRequestGuid = false;
	}

	internal SPPersistedObject GetObject(Guid id)
	{
		return m_configdb.GetObject(id, checkInMemoryCache: false, checkFileSystemCache: false);
	}

	internal SPPersistedObject GetObject(string name, Guid parentId, Type type)
	{
		return m_configdb.GetObject(name, parentId, type);
	}
}
