using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("B10116C1-2ADE-4950-B120-A9C4B020A658")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServerProductInfo
{
	public enum StatusType
	{
		InstallRequired,
		UpgradeInProgress,
		UpgradeBlocked,
		UpgradeRequired,
		UpgradeAvailable,
		NoActionRequired,
		Unknown
	}

	private SPProductVersions m_parent;

	private Guid m_serverId;

	private string m_serverName;

	private Dictionary<string, SPProduct> m_products = new Dictionary<string, SPProduct>();

	private List<string> m_productNames;

	private List<string> m_requiredButMissingProducts;

	private List<string> m_optionalMissingProducts;

	private List<SPPatchableUnitInfo> m_requiredButMissingPatchableUnits;

	private List<SPPatchInfo> m_requiredButMissingPatches;

	private StatusType m_installStatus = StatusType.Unknown;

	private StatusType m_upgradeStatus = StatusType.Unknown;

	private static readonly string InstalledProductsKey = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS\\InstalledProducts";

	private static readonly string UninstalledProductsKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall";

	private static readonly string UrlRegName = "MoreInfoUrl";

	private static readonly string RequiredRegName = "RequiredOnAllServers";

	private static readonly string VersionRegName = "Version";

	public Guid ServerId => m_serverId;

	public string ServerName
	{
		get
		{
			if (m_serverName != null)
			{
				return m_serverName;
			}
			m_serverName = ServerNameFromId(Parent.Farm, ServerId);
			return m_serverName;
		}
	}

	public List<string> Products
	{
		get
		{
			if (m_productNames != null)
			{
				return m_productNames;
			}
			m_productNames = new List<string>();
			foreach (string key in m_products.Keys)
			{
				m_productNames.Add(key);
			}
			return m_productNames;
		}
	}

	public List<string> RequiredButMissingProducts
	{
		get
		{
			if (m_requiredButMissingProducts != null)
			{
				return m_requiredButMissingProducts;
			}
			m_requiredButMissingProducts = new List<string>();
			List<string> products = Products;
			foreach (string requiredProduct in m_parent.RequiredProducts)
			{
				if (!products.Contains(requiredProduct))
				{
					SPProduct product = Parent.GetProduct(requiredProduct);
					List<SPPatchableUnitInfo> requiredButMissingPatchableUnits = product.GetRequiredButMissingPatchableUnits(ServerName);
					if (requiredButMissingPatchableUnits.Count != 0)
					{
						m_requiredButMissingProducts.Add(requiredProduct);
					}
				}
			}
			return m_requiredButMissingProducts;
		}
	}

	public List<string> OptionalMissingProducts
	{
		get
		{
			if (m_optionalMissingProducts != null)
			{
				return m_optionalMissingProducts;
			}
			m_optionalMissingProducts = new List<string>();
			foreach (SPProduct value in m_parent.Products.Values)
			{
				if (value.InstalledOnServer(ServerId))
				{
					continue;
				}
				if (!value.RequiredOnAllServers)
				{
					m_optionalMissingProducts.Add(value.ProductName);
					continue;
				}
				List<SPPatchableUnitInfo> optionalMissingPatchableUnits = value.GetOptionalMissingPatchableUnits(ServerName);
				List<SPPatchableUnitInfo> requiredButMissingPatchableUnits = value.GetRequiredButMissingPatchableUnits(ServerName);
				if (optionalMissingPatchableUnits.Count != 0 && requiredButMissingPatchableUnits.Count == 0)
				{
					m_optionalMissingProducts.Add(value.ProductName);
				}
			}
			return m_optionalMissingProducts;
		}
	}

	public List<SPPatchableUnitInfo> RequiredButMissingPatchableUnits
	{
		get
		{
			if (m_requiredButMissingPatchableUnits != null)
			{
				return m_requiredButMissingPatchableUnits;
			}
			m_requiredButMissingPatchableUnits = new List<SPPatchableUnitInfo>();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (SPProduct value in m_products.Values)
			{
				List<SPPatchableUnitInfo> requiredButMissingPatchableUnits = value.GetRequiredButMissingPatchableUnits(ServerName);
				foreach (SPPatchableUnitInfo item in requiredButMissingPatchableUnits)
				{
					string id = item.Id;
					if (!dictionary.ContainsKey(id))
					{
						dictionary[id] = 1;
						m_requiredButMissingPatchableUnits.Add(item);
					}
				}
			}
			return m_requiredButMissingPatchableUnits;
		}
	}

	public List<SPPatchInfo> RequiredButMissingPatches
	{
		get
		{
			if (m_requiredButMissingPatches != null)
			{
				return m_requiredButMissingPatches;
			}
			m_requiredButMissingPatches = new List<SPPatchInfo>();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (SPProduct value in m_products.Values)
			{
				List<SPPatchInfo> requiredButMissingPatches = value.GetRequiredButMissingPatches(this);
				foreach (SPPatchInfo item in requiredButMissingPatches)
				{
					string uniqueId = item.UniqueId;
					if (!dictionary.ContainsKey(uniqueId))
					{
						dictionary[uniqueId] = 1;
						m_requiredButMissingPatches.Add(item);
					}
				}
			}
			return m_requiredButMissingPatches;
		}
	}

	public StatusType InstallStatus
	{
		get
		{
			if (StatusType.Unknown != m_installStatus)
			{
				return m_installStatus;
			}
			m_installStatus = StatusType.NoActionRequired;
			if (RequiredButMissingProducts.Count != 0)
			{
				m_installStatus = StatusType.InstallRequired;
				return m_installStatus;
			}
			foreach (SPProduct value in m_products.Values)
			{
				StatusType status = value.GetStatus(ServerName);
				if (status < m_installStatus)
				{
					m_installStatus = status;
				}
			}
			return m_installStatus;
		}
	}

	internal SPProductVersions Parent => m_parent;

	internal SPServerProductInfo(SPProductVersions parent, Guid serverId)
	{
		Init(parent, serverId);
	}

	internal void Init(SPProductVersions parent, Guid serverId)
	{
		m_parent = parent;
		m_serverId = serverId;
	}

	internal static string ServerNameFromId(SPFarm farm, Guid serverId)
	{
		if (serverId == Guid.Empty)
		{
			return Environment.MachineName.ToUpperInvariant();
		}
		if (null == farm)
		{
			return null;
		}
		SPServer sPServer = farm.GetObject(serverId) as SPServer;
		if (null == sPServer)
		{
			return null;
		}
		return sPServer.DisplayName.ToUpperInvariant();
	}

	public StatusType GetUpgradeStatus(SPFarm farm, SPServer server)
	{
		if (StatusType.Unknown != m_upgradeStatus)
		{
			return m_upgradeStatus;
		}
		m_upgradeStatus = StatusType.NoActionRequired;
		List<string> list = new List<string>();
		SPUpgradeSessionCollection sPUpgradeSessionCollection = new SPUpgradeSessionCollection(farm);
		foreach (SPUpgradeSession item in sPUpgradeSessionCollection)
		{
			if (item.Status == SPObjectStatus.Online)
			{
				list.Add(item.Server.ToUpperInvariant());
			}
		}
		if (list.Contains(server.DisplayName.ToUpperInvariant()))
		{
			m_upgradeStatus = StatusType.UpgradeInProgress;
			return m_upgradeStatus;
		}
		StatusType statusType = StatusType.NoActionRequired;
		bool flag = false;
		foreach (SPProduct value in m_products.Values)
		{
			statusType = value.GetStatus(ServerName);
			if (StatusType.UpgradeRequired == statusType || StatusType.UpgradeAvailable == statusType)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			SPProductVersions productVersions = SPProductVersions.GetProductVersions(farm);
			List<SPServerProductInfo> serverInformation = productVersions.ServerInformation;
			foreach (SPServerProductInfo item2 in serverInformation)
			{
				if (!(item2.ServerId == ServerId) && item2.InstallStatus == StatusType.InstallRequired)
				{
					statusType = StatusType.UpgradeBlocked;
				}
			}
		}
		m_upgradeStatus = statusType;
		return m_upgradeStatus;
	}

	public SPProduct GetSingleProductInfo(string name)
	{
		if (!m_products.ContainsKey(name))
		{
			return null;
		}
		return m_products[name];
	}

	internal void RegisterVersion(SPProductVersionRow row)
	{
		if (Parent != null)
		{
			Parent.ServerInfoRegistration(this);
		}
		SPProduct sPProduct = GetSingleProductInfo(row.Product);
		if (sPProduct == null)
		{
			if (Parent != null)
			{
				sPProduct = Parent.GetProduct(row.Product);
			}
			if (sPProduct == null)
			{
				sPProduct = new SPProduct(Parent, row.Product);
			}
			m_products[row.Product] = sPProduct;
		}
		sPProduct.RegisterVersion(row);
	}

	internal static SPServerProductInfo DetectLocalProductVersions()
	{
		return DetectLocalProductVersions(null);
	}

	internal static SPServerProductInfo DetectLocalProductVersions(SPProductVersions prodVer)
	{
		SPServerProductInfo prodInfo = new SPServerProductInfo(prodVer, Guid.Empty);
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(InstalledProductsKey))
		{
			if (registryKey == null)
			{
				ULS.SendTraceTag(960051554u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error opening reg key " + InstalledProductsKey);
				return prodInfo;
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			string[] array = subKeyNames;
			foreach (string text in array)
			{
				string text2 = InstalledProductsKey + "\\" + text;
				ULS.SendTraceTag(960051555u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found product at " + text2);
				try
				{
					using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(text2);
					string text3 = (string)registryKey.GetValue("DisplayName");
					if (string.IsNullOrEmpty(text3))
					{
						text3 = text;
					}
					bool requiredOverride = false;
					object value = registryKey2.GetValue(RequiredRegName);
					if (value != null)
					{
						string text4 = value.ToString();
						ULS.SendTraceTag(1630561651u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, RequiredRegName + " is set to " + text4 + " at " + registryKey2.Name);
						if ("1" == text4)
						{
							ULS.SendTraceTag(1630561652u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Marking " + text3 + " as required.");
							requiredOverride = true;
						}
					}
					if (GetMsiData(ref prodInfo, registryKey2, "ProductCodes", text3, requiredOverride))
					{
						continue;
					}
					value = registryKey2.GetValue("ProductCodesLocation");
					if (value != null)
					{
						string text5 = value.ToString();
						ULS.SendTraceTag(960051556u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found reference to product code registry name: " + text5);
						value = registryKey2.GetValue(null);
						if (value != null)
						{
							string text6 = value.ToString();
							using RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey(text6);
							if (registryKey3 == null)
							{
								ULS.SendTraceTag(960051557u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open product code reference key: " + text6);
								goto end_IL_01d3;
							}
							ULS.SendTraceTag(960051558u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Opened reference to product code registry path: " + text6);
							if (GetMsiData(ref prodInfo, registryKey3, text5, text3, requiredOverride))
							{
								continue;
							}
							end_IL_01d3:;
						}
					}
					GetNonMsiData(ref prodInfo, registryKey2, text3);
				}
				catch (Exception ex)
				{
					string message = ex.Message;
					ULS.SendTraceTag(960051559u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error processing " + text2 + ". Exception: " + message);
				}
			}
		}
		foreach (SPProduct value2 in prodInfo.m_products.Values)
		{
			int num = 6;
			int flags = value2.GetFlags(prodInfo.ServerId);
			value2.SetFlags(prodInfo.ServerId, flags & ~num);
		}
		StatusType statusType = DetectLocalUpgradeStatus();
		if (StatusType.UpgradeRequired == statusType)
		{
			foreach (SPProduct value3 in prodInfo.m_products.Values)
			{
				int flags2 = value3.GetFlags(prodInfo.ServerId);
				value3.SetFlags(prodInfo.ServerId, flags2 | 4);
			}
		}
		else if (StatusType.UpgradeAvailable == statusType)
		{
			foreach (SPProduct value4 in prodInfo.m_products.Values)
			{
				int flags3 = value4.GetFlags(prodInfo.ServerId);
				value4.SetFlags(prodInfo.ServerId, flags3 | 2);
			}
		}
		return prodInfo;
	}

	internal static StatusType DetectLocalUpgradeStatus()
	{
		SPServer local = SPServer.Local;
		if (null == local)
		{
			return StatusType.Unknown;
		}
		SPFarm local2 = SPFarm.Local;
		if (null == local2)
		{
			return StatusType.Unknown;
		}
		StatusType result = StatusType.NoActionRequired;
		TriState triState = SPManager.Instance.IsBackwardsCompatible(local2, bRecurse: true);
		if (!local.NeedsUpgradeIncludeChildren)
		{
			result = StatusType.NoActionRequired;
		}
		else
		{
			switch (triState)
			{
			case TriState.False:
				result = StatusType.UpgradeRequired;
				break;
			case TriState.True:
				result = StatusType.UpgradeAvailable;
				break;
			case TriState.NA:
				result = StatusType.InstallRequired;
				break;
			}
		}
		return result;
	}

	private static bool GetMsiData(ref SPServerProductInfo prodInfo, RegistryKey regKey, string regName, string fallbackSkuName, bool requiredOverride)
	{
		object value = regKey.GetValue(regName);
		if (value == null)
		{
			return false;
		}
		string[] array = (string[])value;
		if (array == null)
		{
			ULS.SendTraceTag(960051560u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected value found for ProductCodes: " + array.ToString());
			return false;
		}
		ULS.SendTraceTag(960051561u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering GetMsiData with server");
		string text = (string)regKey.GetValue("DisplayName");
		if (string.IsNullOrEmpty(text))
		{
			text = fallbackSkuName;
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		uint capacity = 1024u;
		StringBuilder stringBuilder2 = new StringBuilder((int)capacity);
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			int num = 0;
			bool flag = requiredOverride;
			capacity = 1024u;
			StringBuilder stringBuilder3 = new StringBuilder((int)capacity);
			int num2 = SPMsi.MsiGetProductInfo(text2, "ProductName", stringBuilder3, ref capacity);
			string text3;
			if (num2 == 0)
			{
				text3 = stringBuilder3.ToString();
			}
			else
			{
				ULS.SendTraceTag(20206026u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "MsiGetProductInfo of {0} on {1} failed with {2}", "ProductName", text2, num2);
				text3 = GetProductPropertyFromRegistryOrMsi(text2, "DisplayName", "ProductName");
			}
			string propertyValue;
			if (text3 != null && text3.Contains("Microsoft SharePoint Foundation 2019 Core"))
			{
				propertyValue = GetProductPropertyFromRegistryOrMsi(text2, "DisplayVersion", "ProductVersion");
				flag = true;
			}
			else
			{
				SPMsi.GetPropertyUsingProductCode(text2, "ProductVersion", out propertyValue);
				if (!flag)
				{
					SPMsi.GetPropertyUsingProductCode(text2, "RequiredOnAllServers", out var propertyValue2);
					if ("1" == propertyValue2)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				num |= 1;
			}
			SPProductVersionRow sPProductVersionRow = new SPProductVersionRow();
			sPProductVersionRow.Product = text;
			sPProductVersionRow.Version = new Version(propertyValue);
			sPProductVersionRow.PatchableUnit = text2;
			sPProductVersionRow.PatchableUnitName = text3;
			sPProductVersionRow.Flags = num;
			prodInfo.RegisterVersion(sPProductVersionRow);
			uint num3 = 0u;
			uint num4;
			while (true)
			{
				num4 = SPMsi.MsiEnumPatchesEx(text2, null, 4u, 7u, num3, stringBuilder, null, out var _, null, out capacity);
				if (num4 != 0 && 234 != num4)
				{
					break;
				}
				string text4 = stringBuilder.ToString();
				uint dwContext = 4u;
				capacity = 1024u;
				num4 = SPMsi.MsiGetPatchInfoEx(text4, text2, null, dwContext, "MoreInfoURL", stringBuilder2, out capacity);
				string text5 = "";
				if (num4 != 0)
				{
					ULS.SendTraceTag(960051563u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num4.ToString(NumberFormatInfo.InvariantInfo) + " getting MoreInfoURL for patch " + text4);
				}
				else
				{
					text5 = stringBuilder2.ToString();
					if (!string.IsNullOrEmpty(text5))
					{
						bool flag2 = false;
						try
						{
							Uri uri = new Uri(text5);
							if (!uri.IsAbsoluteUri)
							{
								flag2 = true;
							}
						}
						catch (UriFormatException)
						{
							flag2 = true;
						}
						if (flag2)
						{
							ULS.SendTraceTag(960051564u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Bad URL " + text5 + " found for patch " + text4);
							text5 = "";
						}
					}
				}
				capacity = 1024u;
				num4 = SPMsi.MsiGetPatchInfoEx(text4, text2, null, dwContext, "DisplayName", stringBuilder2, out capacity);
				string patchDisplayName = "";
				if (num4 != 0)
				{
					ULS.SendTraceTag(960051565u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num4.ToString(NumberFormatInfo.InvariantInfo) + " getting DisplayName for patch " + text4);
				}
				else
				{
					patchDisplayName = stringBuilder2.ToString();
				}
				capacity = 1024u;
				num4 = SPMsi.MsiGetPatchInfoEx(text4, text2, null, dwContext, "State", stringBuilder2, out capacity);
				if (num4 != 0)
				{
					ULS.SendTraceTag(1681275245u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num4.ToString(NumberFormatInfo.InvariantInfo) + " getting State for patch " + text4);
				}
				else
				{
					bool flag3 = stringBuilder2.ToString() != "1";
					capacity = 1024u;
					num4 = SPMsi.MsiGetPatchInfoEx(text4, text2, null, dwContext, "LocalPackage", stringBuilder2, out capacity);
					if (num4 != 0)
					{
						ULS.SendTraceTag(960051566u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num4.ToString(NumberFormatInfo.InvariantInfo) + " getting LocalPackage for patch " + text4);
					}
					else
					{
						num4 = SPMsi.MsiOpenDatabase(stringBuilder2.ToString(), (IntPtr)32, out var hDatabase);
						if (num4 != 0)
						{
							ULS.SendTraceTag(960051567u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num4.ToString(NumberFormatInfo.InvariantInfo) + " opening patch database " + stringBuilder2.ToString());
						}
						else
						{
							using (hDatabase)
							{
								if (SPMsi.MsiDatabaseQuery(hDatabase, "SELECT Sequence FROM MsiPatchSequence WHERE PatchFamily='patchca'", out var result) == 0 && !string.IsNullOrEmpty(result))
								{
									goto IL_04f9;
								}
								ULS.SendTraceTag(960051568u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "patchca not found. Falling back");
								num4 = SPMsi.MsiDatabaseQuery(hDatabase, "SELECT Sequence FROM MsiPatchSequence", out result);
								if (num4 == 0)
								{
									result = result.Split(' ')[0];
									goto IL_04f9;
								}
								ULS.SendTraceTag(960051569u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num4.ToString(NumberFormatInfo.InvariantInfo) + " reading Sequence from patch " + text4);
								goto end_IL_0464;
								IL_04f9:
								sPProductVersionRow.Version = new Version(result);
								sPProductVersionRow.PatchName = text4;
								sPProductVersionRow.PatchUrl = text5;
								sPProductVersionRow.Flags = 8;
								if (flag3)
								{
									sPProductVersionRow.Flags |= 16;
								}
								SPProductCustomData sPProductCustomData = new SPProductCustomData();
								sPProductCustomData.PatchDisplayName = patchDisplayName;
								sPProductVersionRow.CustomData = sPProductCustomData.GetStateXml().InnerXml;
								prodInfo.RegisterVersion(sPProductVersionRow);
								end_IL_0464:;
							}
						}
					}
				}
				num3++;
			}
			if (259 != num4)
			{
				ULS.SendTraceTag(960051562u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num4.ToString(NumberFormatInfo.InvariantInfo) + " enumerating patches for " + text2);
			}
		}
		ULS.SendTraceTag(960051570u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Leaving GetMsiData");
		return true;
	}

	private static void GetNonMsiData(ref SPServerProductInfo prodInfo, RegistryKey regKeyProduct, string product)
	{
		int num = 0;
		object value = regKeyProduct.GetValue(RequiredRegName);
		if (value != null)
		{
			string text = value.ToString();
			ULS.SendTraceTag(960051571u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, RequiredRegName + " is set to " + text + " at " + regKeyProduct.Name);
			if ("1" == text)
			{
				ULS.SendTraceTag(960051572u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Marking " + product + " as required.");
				num |= 1;
			}
		}
		value = regKeyProduct.GetValue(VersionRegName);
		if (value != null)
		{
			string text2 = value.ToString();
			ULS.SendTraceTag(960051573u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Version " + text2 + " found at " + regKeyProduct.Name + ". Treating it as patchable unit.");
			GetExternalPatchableUnitData(ref prodInfo, product, new Version(text2), "", num, regKeyProduct);
			return;
		}
		string[] subKeyNames = regKeyProduct.GetSubKeyNames();
		string[] array = subKeyNames;
		foreach (string text3 in array)
		{
			string text4 = regKeyProduct.Name + "\\" + text3;
			string text5 = "HKEY_LOCAL_MACHINE\\";
			if (text4.StartsWith(text5, StringComparison.OrdinalIgnoreCase))
			{
				text4 = text4.Substring(text5.Length);
			}
			ULS.SendTraceTag(960051574u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found patchable unit at " + text4);
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text4);
			value = registryKey.GetValue(VersionRegName);
			if (value == null)
			{
				ULS.SendTraceTag(960051575u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Patchable unit missing version at " + text4);
				continue;
			}
			Version ver = new Version(value.ToString());
			GetExternalPatchableUnitData(ref prodInfo, product, ver, text3, num, registryKey);
		}
	}

	internal static void GetExternalPatchableUnitData(ref SPServerProductInfo prodInfo, string product, Version ver, string patchableUnit, int flags, RegistryKey regKeyPatchableUnit)
	{
		SPProductVersionRow sPProductVersionRow = new SPProductVersionRow();
		sPProductVersionRow.Product = product;
		sPProductVersionRow.Version = ver;
		sPProductVersionRow.PatchableUnit = patchableUnit;
		sPProductVersionRow.PatchableUnitName = patchableUnit;
		sPProductVersionRow.Flags = flags;
		prodInfo.RegisterVersion(sPProductVersionRow);
		sPProductVersionRow.Flags |= 8;
		string[] subKeyNames = regKeyPatchableUnit.GetSubKeyNames();
		string[] array = subKeyNames;
		foreach (string text in array)
		{
			string text2 = regKeyPatchableUnit.Name + "\\" + text;
			string text3 = "HKEY_LOCAL_MACHINE\\";
			if (text2.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
			{
				text2 = text2.Substring(text3.Length);
			}
			ULS.SendTraceTag(960051576u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found patch at " + text2);
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text2);
			object value = registryKey.GetValue(VersionRegName);
			if (value == null)
			{
				ULS.SendTraceTag(960051577u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Patch missing version at " + text2);
				continue;
			}
			Version version = new Version(value.ToString());
			value = registryKey.GetValue(UrlRegName);
			string patchUrl = ((value == null) ? "" : value.ToString());
			sPProductVersionRow.Version = version;
			sPProductVersionRow.PatchName = text;
			sPProductVersionRow.PatchUrl = patchUrl;
			prodInfo.RegisterVersion(sPProductVersionRow);
		}
		SPProduct singleProductInfo = prodInfo.GetSingleProductInfo(product);
		SPPatchableUnitInfo patchableUnitInfo = singleProductInfo.GetPatchableUnitInfo(patchableUnit);
		List<SPPatchInfo> patches = patchableUnitInfo.Patches;
		SPPatchInfo latestPatch = patchableUnitInfo.LatestPatch;
		foreach (SPPatchInfo item in patches)
		{
			if (!(latestPatch.Version == item.Version))
			{
				int flags2 = item.GetFlags(prodInfo.ServerId);
				if ((flags2 & 0x10) == 0)
				{
					item.SetFlags(prodInfo.ServerId, flags2 | 0x10);
				}
			}
		}
	}

	internal static SPServerProductInfo UpdateProductInfoInDatabase(Guid serverGuid)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPServer local = SPServer.Local;
			SPAutomaticUpdates val = (SPAutomaticUpdates)new SPAutomaticUpdatesClass();
			bool flag = (int)((IAutomaticUpdates2)val).Settings.NotificationLevel != 1 && (int)((IAutomaticUpdates2)val).Settings.NotificationLevel != 0;
			if (flag != local.AutoUpdateEnabled)
			{
				local.AutoUpdateEnabled = flag;
				ULS.SendTraceTag(1647539556u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updating local spserver.AutoUpdateEnabled = [{0}], notification level = [{1}] ", local.AutoUpdateEnabled, ((IAutomaticUpdates2)val).Settings.NotificationLevel);
				local.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1647539557u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Fail to update the auto update settings in local SPServer object. {0}", ex);
		}
		SPServerProductInfo sPServerProductInfo = DetectLocalProductVersions();
		string text = sPServerProductInfo.GenerateDatabaseQuery(serverGuid);
		ULS.SendTraceTag(964065653u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "UpdateProductInfoInDatabase, regProductsQuery = " + text);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		using SqlCommand sqlCommand = new SqlCommand("exec proc_ClearProductVersions '" + serverGuid.ToString() + "'\n" + text);
		sqlCommand.CommandType = CommandType.Text;
		SPConfigurationDatabase local2 = SPConfigurationDatabase.Local;
		local2.SqlSession.ExecuteNonQuery(sqlCommand);
		return sPServerProductInfo;
	}

	internal static string GetProductPropertyFromRegistryOrMsi(string productCode, string propertyNameInRegistry, string propertyNameInMsi)
	{
		string propertyValue = null;
		if (propertyNameInRegistry != null)
		{
			propertyValue = GetProductPropertyFromRegistry(productCode, propertyNameInRegistry);
		}
		if (propertyValue == null && propertyNameInMsi != null)
		{
			SPMsi.GetPropertyUsingProductCode(productCode, propertyNameInMsi, out propertyValue);
		}
		return propertyValue;
	}

	internal static string GetProductPropertyFromRegistry(string productCode, string propertyName)
	{
		string result = null;
		try
		{
			string text = UninstalledProductsKey + "\\" + productCode;
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text);
			if (registryKey != null)
			{
				result = (string)registryKey.GetValue(propertyName);
			}
			else
			{
				ULS.SendTraceTag(20206027u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open registry key: " + text);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20206028u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error while getting property {0} of product with product code {1}: {2}", propertyName, productCode, ex.Message);
		}
		return result;
	}

	internal static void RemoveProductInfoInDatabase(Guid serverGuid)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_ClearProductVersions(serverGuid);
		SPConfigurationDatabase local = SPConfigurationDatabase.Local;
		local.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	private string GenerateDatabaseQuery(Guid serverGuid)
	{
		m_serverId = serverGuid;
		string text = "";
		foreach (SPProduct value in m_products.Values)
		{
			text += value.GenerateDatabaseQuery(serverGuid);
		}
		return text;
	}
}
