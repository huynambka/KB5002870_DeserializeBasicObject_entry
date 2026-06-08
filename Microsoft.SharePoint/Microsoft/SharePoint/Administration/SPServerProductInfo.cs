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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200098B RID: 2443
	[Guid("B10116C1-2ADE-4950-B120-A9C4B020A658")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServerProductInfo
	{
		// Token: 0x060064FF RID: 25855 RVA: 0x002F8E9D File Offset: 0x002F709D
		internal SPServerProductInfo(SPProductVersions parent, Guid serverId)
		{
			this.Init(parent, serverId);
		}

		// Token: 0x06006500 RID: 25856 RVA: 0x002F8EC6 File Offset: 0x002F70C6
		internal void Init(SPProductVersions parent, Guid serverId)
		{
			this.m_parent = parent;
			this.m_serverId = serverId;
		}

		// Token: 0x17001C9A RID: 7322
		// (get) Token: 0x06006501 RID: 25857 RVA: 0x002F8ED6 File Offset: 0x002F70D6
		public Guid ServerId
		{
			get
			{
				return this.m_serverId;
			}
		}

		// Token: 0x17001C9B RID: 7323
		// (get) Token: 0x06006502 RID: 25858 RVA: 0x002F8EDE File Offset: 0x002F70DE
		public string ServerName
		{
			get
			{
				if (this.m_serverName != null)
				{
					return this.m_serverName;
				}
				this.m_serverName = SPServerProductInfo.ServerNameFromId(this.Parent.Farm, this.ServerId);
				return this.m_serverName;
			}
		}

		// Token: 0x06006503 RID: 25859 RVA: 0x002F8F14 File Offset: 0x002F7114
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
			SPServer spserver = farm.GetObject(serverId) as SPServer;
			if (null == spserver)
			{
				return null;
			}
			return spserver.DisplayName.ToUpperInvariant();
		}

		// Token: 0x17001C9C RID: 7324
		// (get) Token: 0x06006504 RID: 25860 RVA: 0x002F8F68 File Offset: 0x002F7168
		public List<string> Products
		{
			get
			{
				if (this.m_productNames != null)
				{
					return this.m_productNames;
				}
				this.m_productNames = new List<string>();
				foreach (string text in this.m_products.Keys)
				{
					this.m_productNames.Add(text);
				}
				return this.m_productNames;
			}
		}

		// Token: 0x17001C9D RID: 7325
		// (get) Token: 0x06006505 RID: 25861 RVA: 0x002F8FE8 File Offset: 0x002F71E8
		public List<string> RequiredButMissingProducts
		{
			get
			{
				if (this.m_requiredButMissingProducts != null)
				{
					return this.m_requiredButMissingProducts;
				}
				this.m_requiredButMissingProducts = new List<string>();
				List<string> products = this.Products;
				foreach (string text in this.m_parent.RequiredProducts)
				{
					if (!products.Contains(text))
					{
						SPProduct product = this.Parent.GetProduct(text);
						List<SPPatchableUnitInfo> requiredButMissingPatchableUnits = product.GetRequiredButMissingPatchableUnits(this.ServerName);
						if (requiredButMissingPatchableUnits.Count != 0)
						{
							this.m_requiredButMissingProducts.Add(text);
						}
					}
				}
				return this.m_requiredButMissingProducts;
			}
		}

		// Token: 0x17001C9E RID: 7326
		// (get) Token: 0x06006506 RID: 25862 RVA: 0x002F9098 File Offset: 0x002F7298
		public List<string> OptionalMissingProducts
		{
			get
			{
				if (this.m_optionalMissingProducts != null)
				{
					return this.m_optionalMissingProducts;
				}
				this.m_optionalMissingProducts = new List<string>();
				foreach (SPProduct spproduct in this.m_parent.Products.Values)
				{
					if (!spproduct.InstalledOnServer(this.ServerId))
					{
						if (!spproduct.RequiredOnAllServers)
						{
							this.m_optionalMissingProducts.Add(spproduct.ProductName);
						}
						else
						{
							List<SPPatchableUnitInfo> optionalMissingPatchableUnits = spproduct.GetOptionalMissingPatchableUnits(this.ServerName);
							List<SPPatchableUnitInfo> requiredButMissingPatchableUnits = spproduct.GetRequiredButMissingPatchableUnits(this.ServerName);
							if (optionalMissingPatchableUnits.Count != 0 && requiredButMissingPatchableUnits.Count == 0)
							{
								this.m_optionalMissingProducts.Add(spproduct.ProductName);
							}
						}
					}
				}
				return this.m_optionalMissingProducts;
			}
		}

		// Token: 0x17001C9F RID: 7327
		// (get) Token: 0x06006507 RID: 25863 RVA: 0x002F9174 File Offset: 0x002F7374
		public List<SPPatchableUnitInfo> RequiredButMissingPatchableUnits
		{
			get
			{
				if (this.m_requiredButMissingPatchableUnits != null)
				{
					return this.m_requiredButMissingPatchableUnits;
				}
				this.m_requiredButMissingPatchableUnits = new List<SPPatchableUnitInfo>();
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				foreach (SPProduct spproduct in this.m_products.Values)
				{
					List<SPPatchableUnitInfo> requiredButMissingPatchableUnits = spproduct.GetRequiredButMissingPatchableUnits(this.ServerName);
					foreach (SPPatchableUnitInfo sppatchableUnitInfo in requiredButMissingPatchableUnits)
					{
						string id = sppatchableUnitInfo.Id;
						if (!dictionary.ContainsKey(id))
						{
							dictionary[id] = 1;
							this.m_requiredButMissingPatchableUnits.Add(sppatchableUnitInfo);
						}
					}
				}
				return this.m_requiredButMissingPatchableUnits;
			}
		}

		// Token: 0x17001CA0 RID: 7328
		// (get) Token: 0x06006508 RID: 25864 RVA: 0x002F9258 File Offset: 0x002F7458
		public List<SPPatchInfo> RequiredButMissingPatches
		{
			get
			{
				if (this.m_requiredButMissingPatches != null)
				{
					return this.m_requiredButMissingPatches;
				}
				this.m_requiredButMissingPatches = new List<SPPatchInfo>();
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				foreach (SPProduct spproduct in this.m_products.Values)
				{
					List<SPPatchInfo> requiredButMissingPatches = spproduct.GetRequiredButMissingPatches(this);
					foreach (SPPatchInfo sppatchInfo in requiredButMissingPatches)
					{
						string uniqueId = sppatchInfo.UniqueId;
						if (!dictionary.ContainsKey(uniqueId))
						{
							dictionary[uniqueId] = 1;
							this.m_requiredButMissingPatches.Add(sppatchInfo);
						}
					}
				}
				return this.m_requiredButMissingPatches;
			}
		}

		// Token: 0x17001CA1 RID: 7329
		// (get) Token: 0x06006509 RID: 25865 RVA: 0x002F9338 File Offset: 0x002F7538
		public SPServerProductInfo.StatusType InstallStatus
		{
			get
			{
				if (SPServerProductInfo.StatusType.Unknown != this.m_installStatus)
				{
					return this.m_installStatus;
				}
				this.m_installStatus = SPServerProductInfo.StatusType.NoActionRequired;
				if (this.RequiredButMissingProducts.Count != 0)
				{
					this.m_installStatus = SPServerProductInfo.StatusType.InstallRequired;
					return this.m_installStatus;
				}
				foreach (SPProduct spproduct in this.m_products.Values)
				{
					SPServerProductInfo.StatusType status = spproduct.GetStatus(this.ServerName);
					if (status < this.m_installStatus)
					{
						this.m_installStatus = status;
					}
				}
				return this.m_installStatus;
			}
		}

		// Token: 0x0600650A RID: 25866 RVA: 0x002F93E0 File Offset: 0x002F75E0
		public SPServerProductInfo.StatusType GetUpgradeStatus(SPFarm farm, SPServer server)
		{
			if (SPServerProductInfo.StatusType.Unknown != this.m_upgradeStatus)
			{
				return this.m_upgradeStatus;
			}
			this.m_upgradeStatus = SPServerProductInfo.StatusType.NoActionRequired;
			List<string> list = new List<string>();
			SPUpgradeSessionCollection spupgradeSessionCollection = new SPUpgradeSessionCollection(farm);
			foreach (SPUpgradeSession spupgradeSession in spupgradeSessionCollection)
			{
				if (spupgradeSession.Status == SPObjectStatus.Online)
				{
					list.Add(spupgradeSession.Server.ToUpperInvariant());
				}
			}
			if (list.Contains(server.DisplayName.ToUpperInvariant()))
			{
				this.m_upgradeStatus = SPServerProductInfo.StatusType.UpgradeInProgress;
				return this.m_upgradeStatus;
			}
			SPServerProductInfo.StatusType statusType = SPServerProductInfo.StatusType.NoActionRequired;
			bool flag = false;
			foreach (SPProduct spproduct in this.m_products.Values)
			{
				statusType = spproduct.GetStatus(this.ServerName);
				if (SPServerProductInfo.StatusType.UpgradeRequired == statusType || SPServerProductInfo.StatusType.UpgradeAvailable == statusType)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				SPProductVersions productVersions = SPProductVersions.GetProductVersions(farm);
				List<SPServerProductInfo> serverInformation = productVersions.ServerInformation;
				foreach (SPServerProductInfo spserverProductInfo in serverInformation)
				{
					if (!(spserverProductInfo.ServerId == this.ServerId) && spserverProductInfo.InstallStatus == SPServerProductInfo.StatusType.InstallRequired)
					{
						statusType = SPServerProductInfo.StatusType.UpgradeBlocked;
					}
				}
			}
			this.m_upgradeStatus = statusType;
			return this.m_upgradeStatus;
		}

		// Token: 0x0600650B RID: 25867 RVA: 0x002F9560 File Offset: 0x002F7760
		public SPProduct GetSingleProductInfo(string name)
		{
			if (!this.m_products.ContainsKey(name))
			{
				return null;
			}
			return this.m_products[name];
		}

		// Token: 0x0600650C RID: 25868 RVA: 0x002F9580 File Offset: 0x002F7780
		internal void RegisterVersion(SPProductVersionRow row)
		{
			if (this.Parent != null)
			{
				this.Parent.ServerInfoRegistration(this);
			}
			SPProduct spproduct = this.GetSingleProductInfo(row.Product);
			if (spproduct == null)
			{
				if (this.Parent != null)
				{
					spproduct = this.Parent.GetProduct(row.Product);
				}
				if (spproduct == null)
				{
					spproduct = new SPProduct(this.Parent, row.Product);
				}
				this.m_products[row.Product] = spproduct;
			}
			spproduct.RegisterVersion(row);
		}

		// Token: 0x17001CA2 RID: 7330
		// (get) Token: 0x0600650D RID: 25869 RVA: 0x002F95F9 File Offset: 0x002F77F9
		internal SPProductVersions Parent
		{
			get
			{
				return this.m_parent;
			}
		}

		// Token: 0x0600650E RID: 25870 RVA: 0x002F9601 File Offset: 0x002F7801
		internal static SPServerProductInfo DetectLocalProductVersions()
		{
			return SPServerProductInfo.DetectLocalProductVersions(null);
		}

		// Token: 0x0600650F RID: 25871 RVA: 0x002F960C File Offset: 0x002F780C
		internal static SPServerProductInfo DetectLocalProductVersions(SPProductVersions prodVer)
		{
			SPServerProductInfo spserverProductInfo = new SPServerProductInfo(prodVer, Guid.Empty);
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPServerProductInfo.InstalledProductsKey))
			{
				if (registryKey == null)
				{
					ULS.SendTraceTag(960051554U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error opening reg key " + SPServerProductInfo.InstalledProductsKey);
					return spserverProductInfo;
				}
				string[] subKeyNames = registryKey.GetSubKeyNames();
				foreach (string text in subKeyNames)
				{
					string text2 = SPServerProductInfo.InstalledProductsKey + "\\" + text;
					ULS.SendTraceTag(960051555U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found product at " + text2);
					try
					{
						using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(text2))
						{
							string text3 = (string)registryKey.GetValue("DisplayName");
							if (string.IsNullOrEmpty(text3))
							{
								text3 = text;
							}
							bool flag = false;
							object obj = registryKey2.GetValue(SPServerProductInfo.RequiredRegName);
							if (obj != null)
							{
								string text4 = obj.ToString();
								ULS.SendTraceTag(1630561651U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Concat(new string[]
								{
									SPServerProductInfo.RequiredRegName,
									" is set to ",
									text4,
									" at ",
									registryKey2.Name
								}));
								if ("1" == text4)
								{
									ULS.SendTraceTag(1630561652U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Marking " + text3 + " as required.");
									flag = true;
								}
							}
							if (!SPServerProductInfo.GetMsiData(ref spserverProductInfo, registryKey2, "ProductCodes", text3, flag))
							{
								obj = registryKey2.GetValue("ProductCodesLocation");
								if (obj != null)
								{
									string text5 = obj.ToString();
									ULS.SendTraceTag(960051556U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found reference to product code registry name: " + text5);
									obj = registryKey2.GetValue(null);
									if (obj != null)
									{
										string text6 = obj.ToString();
										using (RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey(text6))
										{
											if (registryKey3 == null)
											{
												ULS.SendTraceTag(960051557U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open product code reference key: " + text6);
											}
											else
											{
												ULS.SendTraceTag(960051558U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Opened reference to product code registry path: " + text6);
												if (SPServerProductInfo.GetMsiData(ref spserverProductInfo, registryKey3, text5, text3, flag))
												{
													goto IL_0280;
												}
											}
										}
									}
								}
								SPServerProductInfo.GetNonMsiData(ref spserverProductInfo, registryKey2, text3);
							}
						}
					}
					catch (Exception ex)
					{
						string message = ex.Message;
						ULS.SendTraceTag(960051559U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error processing " + text2 + ". Exception: " + message);
					}
					IL_0280:;
				}
			}
			foreach (SPProduct spproduct in spserverProductInfo.m_products.Values)
			{
				int num = 6;
				int flags = spproduct.GetFlags(spserverProductInfo.ServerId);
				spproduct.SetFlags(spserverProductInfo.ServerId, flags & ~num);
			}
			SPServerProductInfo.StatusType statusType = SPServerProductInfo.DetectLocalUpgradeStatus();
			if (SPServerProductInfo.StatusType.UpgradeRequired == statusType)
			{
				using (Dictionary<string, SPProduct>.ValueCollection.Enumerator enumerator2 = spserverProductInfo.m_products.Values.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						SPProduct spproduct2 = enumerator2.Current;
						int flags2 = spproduct2.GetFlags(spserverProductInfo.ServerId);
						spproduct2.SetFlags(spserverProductInfo.ServerId, flags2 | 4);
					}
					return spserverProductInfo;
				}
			}
			if (SPServerProductInfo.StatusType.UpgradeAvailable == statusType)
			{
				foreach (SPProduct spproduct3 in spserverProductInfo.m_products.Values)
				{
					int flags3 = spproduct3.GetFlags(spserverProductInfo.ServerId);
					spproduct3.SetFlags(spserverProductInfo.ServerId, flags3 | 2);
				}
			}
			return spserverProductInfo;
		}

		// Token: 0x06006510 RID: 25872 RVA: 0x002F9A80 File Offset: 0x002F7C80
		internal static SPServerProductInfo.StatusType DetectLocalUpgradeStatus()
		{
			SPServer local = SPServer.Local;
			if (null == local)
			{
				return SPServerProductInfo.StatusType.Unknown;
			}
			SPFarm local2 = SPFarm.Local;
			if (null == local2)
			{
				return SPServerProductInfo.StatusType.Unknown;
			}
			SPServerProductInfo.StatusType statusType = SPServerProductInfo.StatusType.NoActionRequired;
			TriState triState = SPManager.Instance.IsBackwardsCompatible(local2, true);
			if (!local.NeedsUpgradeIncludeChildren)
			{
				statusType = SPServerProductInfo.StatusType.NoActionRequired;
			}
			else if (triState == TriState.False)
			{
				statusType = SPServerProductInfo.StatusType.UpgradeRequired;
			}
			else if (triState == TriState.True)
			{
				statusType = SPServerProductInfo.StatusType.UpgradeAvailable;
			}
			else if (triState == TriState.NA)
			{
				statusType = SPServerProductInfo.StatusType.InstallRequired;
			}
			return statusType;
		}

		// Token: 0x06006511 RID: 25873 RVA: 0x002F9AE0 File Offset: 0x002F7CE0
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
				ULS.SendTraceTag(960051560U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected value found for ProductCodes: " + array.ToString());
				return false;
			}
			ULS.SendTraceTag(960051561U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering GetMsiData with server");
			string text = (string)regKey.GetValue("DisplayName");
			if (string.IsNullOrEmpty(text))
			{
				text = fallbackSkuName;
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			uint num = 1024U;
			StringBuilder stringBuilder2 = new StringBuilder((int)num);
			foreach (string text2 in array)
			{
				int num2 = 0;
				bool flag = requiredOverride;
				num = 1024U;
				StringBuilder stringBuilder3 = new StringBuilder((int)num);
				int num3 = SPMsi.MsiGetProductInfo(text2, "ProductName", stringBuilder3, ref num);
				string text3;
				if (num3 == 0)
				{
					text3 = stringBuilder3.ToString();
				}
				else
				{
					ULS.SendTraceTag(20206026U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "MsiGetProductInfo of {0} on {1} failed with {2}", new object[] { "ProductName", text2, num3 });
					text3 = SPServerProductInfo.GetProductPropertyFromRegistryOrMsi(text2, "DisplayName", "ProductName");
				}
				string productPropertyFromRegistryOrMsi;
				if (text3 != null && text3.Contains("Microsoft SharePoint Foundation 2019 Core"))
				{
					productPropertyFromRegistryOrMsi = SPServerProductInfo.GetProductPropertyFromRegistryOrMsi(text2, "DisplayVersion", "ProductVersion");
					flag = true;
				}
				else
				{
					SPMsi.GetPropertyUsingProductCode(text2, "ProductVersion", out productPropertyFromRegistryOrMsi);
					if (!flag)
					{
						string text4;
						SPMsi.GetPropertyUsingProductCode(text2, "RequiredOnAllServers", out text4);
						if ("1" == text4)
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					num2 |= 1;
				}
				SPProductVersionRow spproductVersionRow = new SPProductVersionRow();
				spproductVersionRow.Product = text;
				spproductVersionRow.Version = new Version(productPropertyFromRegistryOrMsi);
				spproductVersionRow.PatchableUnit = text2;
				spproductVersionRow.PatchableUnitName = text3;
				spproductVersionRow.Flags = num2;
				prodInfo.RegisterVersion(spproductVersionRow);
				uint num4 = 0U;
				uint num5;
				for (;;)
				{
					uint num6;
					num5 = SPMsi.MsiEnumPatchesEx(text2, null, 4U, 7U, num4, stringBuilder, null, out num6, null, out num);
					if (num5 != 0U && 234U != num5)
					{
						break;
					}
					string text5 = stringBuilder.ToString();
					uint num7 = 4U;
					num = 1024U;
					num5 = SPMsi.MsiGetPatchInfoEx(text5, text2, null, num7, "MoreInfoURL", stringBuilder2, out num);
					string text6 = "";
					if (num5 != 0U)
					{
						ULS.SendTraceTag(960051563U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num5.ToString(NumberFormatInfo.InvariantInfo) + " getting MoreInfoURL for patch " + text5);
					}
					else
					{
						text6 = stringBuilder2.ToString();
						if (!string.IsNullOrEmpty(text6))
						{
							bool flag2 = false;
							try
							{
								Uri uri = new Uri(text6);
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
								ULS.SendTraceTag(960051564U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Bad URL " + text6 + " found for patch " + text5);
								text6 = "";
							}
						}
					}
					num = 1024U;
					num5 = SPMsi.MsiGetPatchInfoEx(text5, text2, null, num7, "DisplayName", stringBuilder2, out num);
					string text7 = "";
					if (num5 != 0U)
					{
						ULS.SendTraceTag(960051565U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num5.ToString(NumberFormatInfo.InvariantInfo) + " getting DisplayName for patch " + text5);
					}
					else
					{
						text7 = stringBuilder2.ToString();
					}
					num = 1024U;
					num5 = SPMsi.MsiGetPatchInfoEx(text5, text2, null, num7, "State", stringBuilder2, out num);
					if (num5 != 0U)
					{
						ULS.SendTraceTag(1681275245U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num5.ToString(NumberFormatInfo.InvariantInfo) + " getting State for patch " + text5);
					}
					else
					{
						bool flag3 = stringBuilder2.ToString() != "1";
						num = 1024U;
						num5 = SPMsi.MsiGetPatchInfoEx(text5, text2, null, num7, "LocalPackage", stringBuilder2, out num);
						if (num5 != 0U)
						{
							ULS.SendTraceTag(960051566U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num5.ToString(NumberFormatInfo.InvariantInfo) + " getting LocalPackage for patch " + text5);
						}
						else
						{
							SPMsi.SPMsiSafeHandle spmsiSafeHandle;
							num5 = SPMsi.MsiOpenDatabase(stringBuilder2.ToString(), (IntPtr)32, out spmsiSafeHandle);
							if (num5 != 0U)
							{
								ULS.SendTraceTag(960051567U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num5.ToString(NumberFormatInfo.InvariantInfo) + " opening patch database " + stringBuilder2.ToString());
							}
							else
							{
								using (spmsiSafeHandle)
								{
									string text8;
									if (SPMsi.MsiDatabaseQuery(spmsiSafeHandle, "SELECT Sequence FROM MsiPatchSequence WHERE PatchFamily='patchca'", out text8) != 0U || string.IsNullOrEmpty(text8))
									{
										ULS.SendTraceTag(960051568U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "patchca not found. Falling back");
										num5 = SPMsi.MsiDatabaseQuery(spmsiSafeHandle, "SELECT Sequence FROM MsiPatchSequence", out text8);
										if (num5 != 0U)
										{
											ULS.SendTraceTag(960051569U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num5.ToString(NumberFormatInfo.InvariantInfo) + " reading Sequence from patch " + text5);
											goto IL_056F;
										}
										text8 = text8.Split(new char[] { ' ' })[0];
									}
									spproductVersionRow.Version = new Version(text8);
									spproductVersionRow.PatchName = text5;
									spproductVersionRow.PatchUrl = text6;
									spproductVersionRow.Flags = 8;
									if (flag3)
									{
										spproductVersionRow.Flags |= 16;
									}
									spproductVersionRow.CustomData = new SPProductCustomData
									{
										PatchDisplayName = text7
									}.GetStateXml().InnerXml;
									prodInfo.RegisterVersion(spproductVersionRow);
								}
							}
						}
					}
					IL_056F:
					num4 += 1U;
				}
				if (259U != num5)
				{
					ULS.SendTraceTag(960051562U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error " + num5.ToString(NumberFormatInfo.InvariantInfo) + " enumerating patches for " + text2);
				}
			}
			ULS.SendTraceTag(960051570U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Leaving GetMsiData");
			return true;
		}

		// Token: 0x06006512 RID: 25874 RVA: 0x002FA0AC File Offset: 0x002F82AC
		private static void GetNonMsiData(ref SPServerProductInfo prodInfo, RegistryKey regKeyProduct, string product)
		{
			int num = 0;
			object obj = regKeyProduct.GetValue(SPServerProductInfo.RequiredRegName);
			if (obj != null)
			{
				string text = obj.ToString();
				ULS.SendTraceTag(960051571U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Concat(new string[]
				{
					SPServerProductInfo.RequiredRegName,
					" is set to ",
					text,
					" at ",
					regKeyProduct.Name
				}));
				if ("1" == text)
				{
					ULS.SendTraceTag(960051572U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Marking " + product + " as required.");
					num |= 1;
				}
			}
			obj = regKeyProduct.GetValue(SPServerProductInfo.VersionRegName);
			if (obj != null)
			{
				string text2 = obj.ToString();
				ULS.SendTraceTag(960051573U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Concat(new string[] { "Version ", text2, " found at ", regKeyProduct.Name, ". Treating it as patchable unit." }));
				SPServerProductInfo.GetExternalPatchableUnitData(ref prodInfo, product, new Version(text2), "", num, regKeyProduct);
				return;
			}
			string[] subKeyNames = regKeyProduct.GetSubKeyNames();
			foreach (string text3 in subKeyNames)
			{
				string text4 = regKeyProduct.Name + "\\" + text3;
				string text5 = "HKEY_LOCAL_MACHINE\\";
				if (text4.StartsWith(text5, StringComparison.OrdinalIgnoreCase))
				{
					text4 = text4.Substring(text5.Length);
				}
				ULS.SendTraceTag(960051574U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found patchable unit at " + text4);
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text4))
				{
					obj = registryKey.GetValue(SPServerProductInfo.VersionRegName);
					if (obj == null)
					{
						ULS.SendTraceTag(960051575U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Patchable unit missing version at " + text4);
					}
					else
					{
						Version version = new Version(obj.ToString());
						SPServerProductInfo.GetExternalPatchableUnitData(ref prodInfo, product, version, text3, num, registryKey);
					}
				}
			}
		}

		// Token: 0x06006513 RID: 25875 RVA: 0x002FA2BC File Offset: 0x002F84BC
		internal static void GetExternalPatchableUnitData(ref SPServerProductInfo prodInfo, string product, Version ver, string patchableUnit, int flags, RegistryKey regKeyPatchableUnit)
		{
			SPProductVersionRow spproductVersionRow = new SPProductVersionRow();
			spproductVersionRow.Product = product;
			spproductVersionRow.Version = ver;
			spproductVersionRow.PatchableUnit = patchableUnit;
			spproductVersionRow.PatchableUnitName = patchableUnit;
			spproductVersionRow.Flags = flags;
			prodInfo.RegisterVersion(spproductVersionRow);
			spproductVersionRow.Flags |= 8;
			string[] subKeyNames = regKeyPatchableUnit.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				string text2 = regKeyPatchableUnit.Name + "\\" + text;
				string text3 = "HKEY_LOCAL_MACHINE\\";
				if (text2.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
				{
					text2 = text2.Substring(text3.Length);
				}
				ULS.SendTraceTag(960051576U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Found patch at " + text2);
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text2))
				{
					object obj = registryKey.GetValue(SPServerProductInfo.VersionRegName);
					if (obj == null)
					{
						ULS.SendTraceTag(960051577U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Patch missing version at " + text2);
					}
					else
					{
						Version version = new Version(obj.ToString());
						obj = registryKey.GetValue(SPServerProductInfo.UrlRegName);
						string text4 = ((obj == null) ? "" : obj.ToString());
						spproductVersionRow.Version = version;
						spproductVersionRow.PatchName = text;
						spproductVersionRow.PatchUrl = text4;
						prodInfo.RegisterVersion(spproductVersionRow);
					}
				}
			}
			SPProduct singleProductInfo = prodInfo.GetSingleProductInfo(product);
			SPPatchableUnitInfo patchableUnitInfo = singleProductInfo.GetPatchableUnitInfo(patchableUnit);
			List<SPPatchInfo> patches = patchableUnitInfo.Patches;
			SPPatchInfo latestPatch = patchableUnitInfo.LatestPatch;
			foreach (SPPatchInfo sppatchInfo in patches)
			{
				if (!(latestPatch.Version == sppatchInfo.Version))
				{
					int flags2 = sppatchInfo.GetFlags(prodInfo.ServerId);
					if ((flags2 & 16) == 0)
					{
						sppatchInfo.SetFlags(prodInfo.ServerId, flags2 | 16);
					}
				}
			}
		}

		// Token: 0x06006514 RID: 25876 RVA: 0x002FA4CC File Offset: 0x002F86CC
		internal static SPServerProductInfo UpdateProductInfoInDatabase(Guid serverGuid)
		{
			try
			{
				SPServer local = SPServer.Local;
				SPAutomaticUpdates spautomaticUpdates = new SPAutomaticUpdatesClass();
				bool flag = spautomaticUpdates.Settings.NotificationLevel != AutomaticUpdatesNotificationLevel.aunlDisabled && spautomaticUpdates.Settings.NotificationLevel != AutomaticUpdatesNotificationLevel.aunlNotConfigured;
				if (flag != local.AutoUpdateEnabled)
				{
					local.AutoUpdateEnabled = flag;
					ULS.SendTraceTag(1647539556U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updating local spserver.AutoUpdateEnabled = [{0}], notification level = [{1}] ", new object[]
					{
						local.AutoUpdateEnabled,
						spautomaticUpdates.Settings.NotificationLevel
					});
					local.Update();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1647539557U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Fail to update the auto update settings in local SPServer object. {0}", new object[] { ex });
			}
			SPServerProductInfo spserverProductInfo = SPServerProductInfo.DetectLocalProductVersions();
			string text = spserverProductInfo.GenerateDatabaseQuery(serverGuid);
			ULS.SendTraceTag(964065653U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "UpdateProductInfoInDatabase, regProductsQuery = " + text);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			using (SqlCommand sqlCommand = new SqlCommand("exec proc_ClearProductVersions '" + serverGuid.ToString() + "'\n" + text))
			{
				sqlCommand.CommandType = CommandType.Text;
				SPConfigurationDatabase local2 = SPConfigurationDatabase.Local;
				local2.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			return spserverProductInfo;
		}

		// Token: 0x06006515 RID: 25877 RVA: 0x002FA634 File Offset: 0x002F8834
		internal static string GetProductPropertyFromRegistryOrMsi(string productCode, string propertyNameInRegistry, string propertyNameInMsi)
		{
			string text = null;
			if (propertyNameInRegistry != null)
			{
				text = SPServerProductInfo.GetProductPropertyFromRegistry(productCode, propertyNameInRegistry);
			}
			if (text == null && propertyNameInMsi != null)
			{
				SPMsi.GetPropertyUsingProductCode(productCode, propertyNameInMsi, out text);
			}
			return text;
		}

		// Token: 0x06006516 RID: 25878 RVA: 0x002FA660 File Offset: 0x002F8860
		internal static string GetProductPropertyFromRegistry(string productCode, string propertyName)
		{
			string text = null;
			try
			{
				string text2 = SPServerProductInfo.UninstalledProductsKey + "\\" + productCode;
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text2))
				{
					if (registryKey != null)
					{
						text = (string)registryKey.GetValue(propertyName);
					}
					else
					{
						ULS.SendTraceTag(20206027U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open registry key: " + text2);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20206028U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error while getting property {0} of product with product code {1}: {2}", new object[] { propertyName, productCode, ex.Message });
			}
			return text;
		}

		// Token: 0x06006517 RID: 25879 RVA: 0x002FA71C File Offset: 0x002F891C
		internal static void RemoveProductInfoInDatabase(Guid serverGuid)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_ClearProductVersions(new Guid?(serverGuid)))
			{
				SPConfigurationDatabase local = SPConfigurationDatabase.Local;
				local.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06006518 RID: 25880 RVA: 0x002FA76C File Offset: 0x002F896C
		private string GenerateDatabaseQuery(Guid serverGuid)
		{
			this.m_serverId = serverGuid;
			string text = "";
			foreach (SPProduct spproduct in this.m_products.Values)
			{
				text += spproduct.GenerateDatabaseQuery(serverGuid);
			}
			return text;
		}

		// Token: 0x04003C35 RID: 15413
		private SPProductVersions m_parent;

		// Token: 0x04003C36 RID: 15414
		private Guid m_serverId;

		// Token: 0x04003C37 RID: 15415
		private string m_serverName;

		// Token: 0x04003C38 RID: 15416
		private Dictionary<string, SPProduct> m_products = new Dictionary<string, SPProduct>();

		// Token: 0x04003C39 RID: 15417
		private List<string> m_productNames;

		// Token: 0x04003C3A RID: 15418
		private List<string> m_requiredButMissingProducts;

		// Token: 0x04003C3B RID: 15419
		private List<string> m_optionalMissingProducts;

		// Token: 0x04003C3C RID: 15420
		private List<SPPatchableUnitInfo> m_requiredButMissingPatchableUnits;

		// Token: 0x04003C3D RID: 15421
		private List<SPPatchInfo> m_requiredButMissingPatches;

		// Token: 0x04003C3E RID: 15422
		private SPServerProductInfo.StatusType m_installStatus = SPServerProductInfo.StatusType.Unknown;

		// Token: 0x04003C3F RID: 15423
		private SPServerProductInfo.StatusType m_upgradeStatus = SPServerProductInfo.StatusType.Unknown;

		// Token: 0x04003C40 RID: 15424
		private static readonly string InstalledProductsKey = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS\\InstalledProducts";

		// Token: 0x04003C41 RID: 15425
		private static readonly string UninstalledProductsKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall";

		// Token: 0x04003C42 RID: 15426
		private static readonly string UrlRegName = "MoreInfoUrl";

		// Token: 0x04003C43 RID: 15427
		private static readonly string RequiredRegName = "RequiredOnAllServers";

		// Token: 0x04003C44 RID: 15428
		private static readonly string VersionRegName = "Version";

		// Token: 0x0200098C RID: 2444
		public enum StatusType
		{
			// Token: 0x04003C46 RID: 15430
			InstallRequired,
			// Token: 0x04003C47 RID: 15431
			UpgradeInProgress,
			// Token: 0x04003C48 RID: 15432
			UpgradeBlocked,
			// Token: 0x04003C49 RID: 15433
			UpgradeRequired,
			// Token: 0x04003C4A RID: 15434
			UpgradeAvailable,
			// Token: 0x04003C4B RID: 15435
			NoActionRequired,
			// Token: 0x04003C4C RID: 15436
			Unknown
		}
	}
}
