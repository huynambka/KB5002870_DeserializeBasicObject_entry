using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000988 RID: 2440
	[Guid("DB75E992-D20B-4457-B1A9-7F3E2A3F422F")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProductVersions
	{
		// Token: 0x060064EB RID: 25835 RVA: 0x002F861C File Offset: 0x002F681C
		internal SPProductVersions()
		{
		}

		// Token: 0x060064EC RID: 25836 RVA: 0x002F863A File Offset: 0x002F683A
		public static SPProductVersions GetProductVersions()
		{
			return SPProductVersions.GetProductVersions(SPConfigurationDatabase.Local.SqlSession);
		}

		// Token: 0x060064ED RID: 25837 RVA: 0x002F864C File Offset: 0x002F684C
		public static SPProductVersions GetProductVersions(SPFarm farm)
		{
			if (null == farm)
			{
				farm = SPFarm.Local;
			}
			SPConfigurationDatabase spconfigurationDatabase = (SPConfigurationDatabase)farm.PersistedStoreProvider;
			SPProductVersions productVersions = SPProductVersions.GetProductVersions(spconfigurationDatabase.SqlSession);
			productVersions.m_farm = farm;
			return productVersions;
		}

		// Token: 0x060064EE RID: 25838 RVA: 0x002F868C File Offset: 0x002F688C
		internal static SPProductVersions GetProductVersions(SqlSession sqlSession)
		{
			SPProductVersions spproductVersions = new SPProductVersions();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_GetProductVersions())
			{
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						SPProductVersionRow spproductVersionRow = new SPProductVersionRow(sqlDataReader);
						SPServerProductInfo spserverProductInfo = spproductVersions.GetServerProductInfo(spproductVersionRow.ServerId);
						if (spserverProductInfo == null)
						{
							spserverProductInfo = new SPServerProductInfo(spproductVersions, spproductVersionRow.ServerId);
						}
						spserverProductInfo.RegisterVersion(spproductVersionRow);
					}
				}
			}
			return spproductVersions;
		}

		// Token: 0x060064EF RID: 25839 RVA: 0x002F8724 File Offset: 0x002F6924
		public SPServerProductInfo GetServerProductInfo(Guid serverIdGuid)
		{
			string text = serverIdGuid.ToString();
			if (!this.m_serverProducts.ContainsKey(text))
			{
				return null;
			}
			return this.m_serverProducts[text];
		}

		// Token: 0x060064F0 RID: 25840 RVA: 0x002F875C File Offset: 0x002F695C
		internal SPServerProductInfo GetServerProductInfoByName(string serverName)
		{
			foreach (SPServerProductInfo spserverProductInfo in this.m_serverProducts.Values)
			{
				if (SPUtility.StsCompareStrings(spserverProductInfo.ServerName, serverName))
				{
					return spserverProductInfo;
				}
			}
			return null;
		}

		// Token: 0x060064F1 RID: 25841 RVA: 0x002F87C4 File Offset: 0x002F69C4
		public SPProduct GetProduct(string productName)
		{
			if (!this.m_products.ContainsKey(productName))
			{
				return null;
			}
			return this.m_products[productName];
		}

		// Token: 0x060064F2 RID: 25842 RVA: 0x002F87E4 File Offset: 0x002F69E4
		private List<string> FindProductRequirements(bool getRequired)
		{
			List<string> list = new List<string>();
			foreach (SPProduct spproduct in this.m_products.Values)
			{
				if (spproduct.RequiredOnAllServers == getRequired)
				{
					list.Add(spproduct.ProductName);
				}
			}
			return list;
		}

		// Token: 0x17001C95 RID: 7317
		// (get) Token: 0x060064F3 RID: 25843 RVA: 0x002F8854 File Offset: 0x002F6A54
		public List<string> RequiredProducts
		{
			get
			{
				if (this.m_requiredProductsList != null)
				{
					return this.m_requiredProductsList;
				}
				this.m_requiredProductsList = this.FindProductRequirements(true);
				return this.m_requiredProductsList;
			}
		}

		// Token: 0x17001C96 RID: 7318
		// (get) Token: 0x060064F4 RID: 25844 RVA: 0x002F8878 File Offset: 0x002F6A78
		public List<string> OptionalProducts
		{
			get
			{
				if (this.m_optionalProductsList != null)
				{
					return this.m_optionalProductsList;
				}
				this.m_optionalProductsList = this.FindProductRequirements(false);
				return this.m_optionalProductsList;
			}
		}

		// Token: 0x17001C97 RID: 7319
		// (get) Token: 0x060064F5 RID: 25845 RVA: 0x002F889C File Offset: 0x002F6A9C
		public List<SPServerProductInfo> ServerInformation
		{
			get
			{
				if (this.m_serverInfoList != null)
				{
					return this.m_serverInfoList;
				}
				this.m_serverInfoList = new List<SPServerProductInfo>();
				foreach (SPServerProductInfo spserverProductInfo in this.m_serverProducts.Values)
				{
					this.m_serverInfoList.Add(spserverProductInfo);
				}
				return this.m_serverInfoList;
			}
		}

		// Token: 0x17001C98 RID: 7320
		// (get) Token: 0x060064F6 RID: 25846 RVA: 0x002F891C File Offset: 0x002F6B1C
		internal Dictionary<string, SPProduct> Products
		{
			get
			{
				return this.m_products;
			}
		}

		// Token: 0x17001C99 RID: 7321
		// (get) Token: 0x060064F7 RID: 25847 RVA: 0x002F8924 File Offset: 0x002F6B24
		internal SPFarm Farm
		{
			get
			{
				if (null == this.m_farm)
				{
					this.m_farm = SPFarm.Local;
				}
				return this.m_farm;
			}
		}

		// Token: 0x060064F8 RID: 25848 RVA: 0x002F8948 File Offset: 0x002F6B48
		internal void ServerInfoRegistration(SPServerProductInfo info)
		{
			string text = info.ServerId.ToString();
			if (!this.m_serverProducts.ContainsKey(text))
			{
				this.m_serverProducts[text] = info;
			}
		}

		// Token: 0x060064F9 RID: 25849 RVA: 0x002F8988 File Offset: 0x002F6B88
		internal void ProductRegistration(SPProduct prodInfo)
		{
			string productName = prodInfo.ProductName;
			if (!this.m_products.ContainsKey(productName))
			{
				this.m_products[productName] = prodInfo;
			}
		}

		// Token: 0x060064FA RID: 25850 RVA: 0x002F89B8 File Offset: 0x002F6BB8
		internal static void SortServersByName(SPFarm farm, out Dictionary<string, SPServer> displayNameToServerMap, out List<string> sortedServerNames)
		{
			displayNameToServerMap = new Dictionary<string, SPServer>();
			sortedServerNames = new List<string>();
			foreach (SPServer spserver in farm.Servers)
			{
				bool flag = false;
				foreach (SPServiceInstance spserviceInstance in spserver.ServiceInstances)
				{
					if (spserviceInstance is SPWebServiceInstance)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					string text = spserver.DisplayName.ToUpperInvariant();
					displayNameToServerMap[text] = spserver;
					sortedServerNames.Add(text);
				}
			}
			sortedServerNames.Sort();
		}

		// Token: 0x060064FB RID: 25851 RVA: 0x002F8A80 File Offset: 0x002F6C80
		internal static bool ValidateJoinedServerInstalls(SPFarm farm)
		{
			if (farm != null)
			{
				SPProductVersions productVersions = SPProductVersions.GetProductVersions(farm);
				foreach (SPServer spserver in farm.Servers)
				{
					SPServerProductInfo serverProductInfo = productVersions.GetServerProductInfo(spserver.Id);
					if (serverProductInfo != null && serverProductInfo.InstallStatus == SPServerProductInfo.StatusType.InstallRequired)
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x060064FC RID: 25852 RVA: 0x002F8AFC File Offset: 0x002F6CFC
		internal void ThrowErrorOnInstallMismatch(SPFarm farm)
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPServerProductInfo spserverProductInfo in this.ServerInformation)
			{
				string text = SPServerProductInfo.ServerNameFromId(farm, spserverProductInfo.ServerId);
				if (spserverProductInfo.InstallStatus != SPServerProductInfo.StatusType.InstallRequired)
				{
					ULS.SendTraceTag(1647932001U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "No missing installs found on {0}", new object[] { text });
				}
				else
				{
					ULS.SendTraceTag(1647932002U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Missing install detected on {0}", new object[] { text });
					flag = true;
					StringBuilder stringBuilder2 = new StringBuilder("");
					bool flag2 = false;
					foreach (string text2 in spserverProductInfo.RequiredButMissingProducts)
					{
						stringBuilder2.Append("\n");
						stringBuilder2.Append(text2);
						flag2 = true;
					}
					if (!flag2)
					{
						foreach (SPPatchableUnitInfo sppatchableUnitInfo in spserverProductInfo.RequiredButMissingPatchableUnits)
						{
							stringBuilder2.Append("\n");
							stringBuilder2.Append(sppatchableUnitInfo.DisplayName);
						}
					}
					foreach (SPPatchInfo sppatchInfo in spserverProductInfo.RequiredButMissingPatches)
					{
						stringBuilder2.Append("\n");
						stringBuilder2.Append(sppatchInfo.PatchName);
					}
					string text3 = stringBuilder2.ToString();
					if (!string.IsNullOrEmpty(text3))
					{
						if (stringBuilder.Length != 0)
						{
							stringBuilder.Append("\n\n");
						}
						stringBuilder.Append(SPResource.GetString("MissingInstallsOnServer", new object[] { text, text3 }));
					}
				}
			}
			if (flag)
			{
				throw new SPException(stringBuilder.ToString());
			}
		}

		// Token: 0x04003C20 RID: 15392
		private Dictionary<string, SPServerProductInfo> m_serverProducts = new Dictionary<string, SPServerProductInfo>();

		// Token: 0x04003C21 RID: 15393
		private Dictionary<string, SPProduct> m_products = new Dictionary<string, SPProduct>();

		// Token: 0x04003C22 RID: 15394
		private List<string> m_requiredProductsList;

		// Token: 0x04003C23 RID: 15395
		private List<string> m_optionalProductsList;

		// Token: 0x04003C24 RID: 15396
		private List<SPServerProductInfo> m_serverInfoList;

		// Token: 0x04003C25 RID: 15397
		private SPFarm m_farm;

		// Token: 0x02000989 RID: 2441
		public enum ProductProperty
		{
			// Token: 0x04003C27 RID: 15399
			RequiredOnAllServers = 1,
			// Token: 0x04003C28 RID: 15400
			UpgradeAvailable,
			// Token: 0x04003C29 RID: 15401
			UpgradeRequired = 4,
			// Token: 0x04003C2A RID: 15402
			IsPatch = 8,
			// Token: 0x04003C2B RID: 15403
			PatchSuperseded = 16
		}
	}
}
