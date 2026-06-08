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

namespace Microsoft.SharePoint.Administration;

[Guid("DB75E992-D20B-4457-B1A9-7F3E2A3F422F")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPProductVersions
{
	public enum ProductProperty
	{
		RequiredOnAllServers = 1,
		UpgradeAvailable = 2,
		UpgradeRequired = 4,
		IsPatch = 8,
		PatchSuperseded = 0x10
	}

	private Dictionary<string, SPServerProductInfo> m_serverProducts = new Dictionary<string, SPServerProductInfo>();

	private Dictionary<string, SPProduct> m_products = new Dictionary<string, SPProduct>();

	private List<string> m_requiredProductsList;

	private List<string> m_optionalProductsList;

	private List<SPServerProductInfo> m_serverInfoList;

	private SPFarm m_farm;

	public List<string> RequiredProducts
	{
		get
		{
			if (m_requiredProductsList != null)
			{
				return m_requiredProductsList;
			}
			m_requiredProductsList = FindProductRequirements(getRequired: true);
			return m_requiredProductsList;
		}
	}

	public List<string> OptionalProducts
	{
		get
		{
			if (m_optionalProductsList != null)
			{
				return m_optionalProductsList;
			}
			m_optionalProductsList = FindProductRequirements(getRequired: false);
			return m_optionalProductsList;
		}
	}

	public List<SPServerProductInfo> ServerInformation
	{
		get
		{
			if (m_serverInfoList != null)
			{
				return m_serverInfoList;
			}
			m_serverInfoList = new List<SPServerProductInfo>();
			foreach (SPServerProductInfo value in m_serverProducts.Values)
			{
				m_serverInfoList.Add(value);
			}
			return m_serverInfoList;
		}
	}

	internal Dictionary<string, SPProduct> Products => m_products;

	internal SPFarm Farm
	{
		get
		{
			if (null == m_farm)
			{
				m_farm = SPFarm.Local;
			}
			return m_farm;
		}
	}

	internal SPProductVersions()
	{
	}

	public static SPProductVersions GetProductVersions()
	{
		return GetProductVersions(SPConfigurationDatabase.Local.SqlSession);
	}

	public static SPProductVersions GetProductVersions(SPFarm farm)
	{
		if (null == farm)
		{
			farm = SPFarm.Local;
		}
		SPConfigurationDatabase sPConfigurationDatabase = (SPConfigurationDatabase)farm.PersistedStoreProvider;
		SPProductVersions productVersions = GetProductVersions(sPConfigurationDatabase.SqlSession);
		productVersions.m_farm = farm;
		return productVersions;
	}

	internal static SPProductVersions GetProductVersions(SqlSession sqlSession)
	{
		SPProductVersions sPProductVersions = new SPProductVersions();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_GetProductVersions();
		using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection);
		while (sqlDataReader.Read())
		{
			SPProductVersionRow sPProductVersionRow = new SPProductVersionRow(sqlDataReader);
			SPServerProductInfo sPServerProductInfo = sPProductVersions.GetServerProductInfo(sPProductVersionRow.ServerId);
			if (sPServerProductInfo == null)
			{
				sPServerProductInfo = new SPServerProductInfo(sPProductVersions, sPProductVersionRow.ServerId);
			}
			sPServerProductInfo.RegisterVersion(sPProductVersionRow);
		}
		return sPProductVersions;
	}

	public SPServerProductInfo GetServerProductInfo(Guid serverIdGuid)
	{
		string key = serverIdGuid.ToString();
		if (!m_serverProducts.ContainsKey(key))
		{
			return null;
		}
		return m_serverProducts[key];
	}

	internal SPServerProductInfo GetServerProductInfoByName(string serverName)
	{
		foreach (SPServerProductInfo value in m_serverProducts.Values)
		{
			if (SPUtility.StsCompareStrings(value.ServerName, serverName))
			{
				return value;
			}
		}
		return null;
	}

	public SPProduct GetProduct(string productName)
	{
		if (!m_products.ContainsKey(productName))
		{
			return null;
		}
		return m_products[productName];
	}

	private List<string> FindProductRequirements(bool getRequired)
	{
		List<string> list = new List<string>();
		foreach (SPProduct value in m_products.Values)
		{
			if (value.RequiredOnAllServers == getRequired)
			{
				list.Add(value.ProductName);
			}
		}
		return list;
	}

	internal void ServerInfoRegistration(SPServerProductInfo info)
	{
		string key = info.ServerId.ToString();
		if (!m_serverProducts.ContainsKey(key))
		{
			m_serverProducts[key] = info;
		}
	}

	internal void ProductRegistration(SPProduct prodInfo)
	{
		string productName = prodInfo.ProductName;
		if (!m_products.ContainsKey(productName))
		{
			m_products[productName] = prodInfo;
		}
	}

	internal static void SortServersByName(SPFarm farm, out Dictionary<string, SPServer> displayNameToServerMap, out List<string> sortedServerNames)
	{
		displayNameToServerMap = new Dictionary<string, SPServer>();
		sortedServerNames = new List<string>();
		foreach (SPServer server in farm.Servers)
		{
			bool flag = false;
			foreach (SPServiceInstance serviceInstance in server.ServiceInstances)
			{
				if (serviceInstance is SPWebServiceInstance)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				string text = server.DisplayName.ToUpperInvariant();
				displayNameToServerMap[text] = server;
				sortedServerNames.Add(text);
			}
		}
		sortedServerNames.Sort();
	}

	internal static bool ValidateJoinedServerInstalls(SPFarm farm)
	{
		if (farm != null)
		{
			SPProductVersions productVersions = GetProductVersions(farm);
			foreach (SPServer server in farm.Servers)
			{
				SPServerProductInfo serverProductInfo = productVersions.GetServerProductInfo(server.Id);
				if (serverProductInfo != null && serverProductInfo.InstallStatus == SPServerProductInfo.StatusType.InstallRequired)
				{
					return false;
				}
			}
		}
		return true;
	}

	internal void ThrowErrorOnInstallMismatch(SPFarm farm)
	{
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPServerProductInfo item in ServerInformation)
		{
			string text = SPServerProductInfo.ServerNameFromId(farm, item.ServerId);
			if (item.InstallStatus != SPServerProductInfo.StatusType.InstallRequired)
			{
				ULS.SendTraceTag(1647932001u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "No missing installs found on {0}", text);
				continue;
			}
			ULS.SendTraceTag(1647932002u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Missing install detected on {0}", text);
			flag = true;
			StringBuilder stringBuilder2 = new StringBuilder("");
			bool flag2 = false;
			foreach (string requiredButMissingProduct in item.RequiredButMissingProducts)
			{
				stringBuilder2.Append("\n");
				stringBuilder2.Append(requiredButMissingProduct);
				flag2 = true;
			}
			if (!flag2)
			{
				foreach (SPPatchableUnitInfo requiredButMissingPatchableUnit in item.RequiredButMissingPatchableUnits)
				{
					stringBuilder2.Append("\n");
					stringBuilder2.Append(requiredButMissingPatchableUnit.DisplayName);
				}
			}
			foreach (SPPatchInfo requiredButMissingPatch in item.RequiredButMissingPatches)
			{
				stringBuilder2.Append("\n");
				stringBuilder2.Append(requiredButMissingPatch.PatchName);
			}
			string text2 = stringBuilder2.ToString();
			if (!string.IsNullOrEmpty(text2))
			{
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append("\n\n");
				}
				stringBuilder.Append(SPResource.GetString("MissingInstallsOnServer", text, text2));
			}
		}
		if (flag)
		{
			throw new SPException(stringBuilder.ToString());
		}
	}
}
