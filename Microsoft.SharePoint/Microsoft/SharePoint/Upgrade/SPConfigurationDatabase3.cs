using System;
using System.Data.SqlClient;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200336C RID: 13164
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPConfigurationDatabase3
	{
		// Token: 0x17009FAC RID: 40876
		// (get) Token: 0x0601EE0B RID: 126475 RVA: 0x00AA46CA File Offset: 0x00AA28CA
		internal static string RegistryConnectionString
		{
			get
			{
				return SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEV3ConfigDb, SPConstants.ConfigDbDsnValueName);
			}
		}

		// Token: 0x17009FAD RID: 40877
		// (get) Token: 0x0601EE0C RID: 126476 RVA: 0x00AA46DC File Offset: 0x00AA28DC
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

		// Token: 0x0601EE0D RID: 126477 RVA: 0x00AA4708 File Offset: 0x00AA2908
		internal string GetLocalFarmAccountName()
		{
			SPFarm farm = this.m_configdb.Farm;
			SPTimerService value = farm.Services.GetValue<SPTimerService>(SPConstants.TimerServiceNamePreviousVersion);
			return value.ProcessIdentity.Username;
		}

		// Token: 0x0601EE0E RID: 126478 RVA: 0x00AA4744 File Offset: 0x00AA2944
		public SPConfigurationDatabase3(SqlConnectionStringBuilder scsb)
		{
			this.m_configdb = new SPConfigurationDatabase();
			this.m_configdb.Id = SPConfigurationDatabase3.RegistryId;
			this.m_configdb.AutoResolveMissingTypes = true;
			this.m_configdb.NoUpdate = true;
			this.m_configdb.Initialize(scsb, false, false);
			this.m_configdb.SqlSession.BindRequestGuid = false;
		}

		// Token: 0x17009FAE RID: 40878
		// (get) Token: 0x0601EE0F RID: 126479 RVA: 0x00AA47A9 File Offset: 0x00AA29A9
		internal SqlSession SqlSession
		{
			get
			{
				return this.m_configdb.SqlSession;
			}
		}

		// Token: 0x17009FAF RID: 40879
		// (get) Token: 0x0601EE10 RID: 126480 RVA: 0x00AA47B6 File Offset: 0x00AA29B6
		internal SPFarm Farm
		{
			get
			{
				return this.m_configdb.Farm;
			}
		}

		// Token: 0x17009FB0 RID: 40880
		// (get) Token: 0x0601EE11 RID: 126481 RVA: 0x00AA47C3 File Offset: 0x00AA29C3
		internal Version BuildVersion
		{
			get
			{
				return this.m_configdb.Farm.Versions[SPConstant.BuildVersionId];
			}
		}

		// Token: 0x0601EE12 RID: 126482 RVA: 0x00AA47DF File Offset: 0x00AA29DF
		internal SPPersistedObject GetObject(Guid id)
		{
			return this.m_configdb.GetObject(id, false, false);
		}

		// Token: 0x0601EE13 RID: 126483 RVA: 0x00AA47EF File Offset: 0x00AA29EF
		internal SPPersistedObject GetObject(string name, Guid parentId, Type type)
		{
			return this.m_configdb.GetObject(name, parentId, type);
		}

		// Token: 0x04019618 RID: 103960
		private SPConfigurationDatabase m_configdb;
	}
}
