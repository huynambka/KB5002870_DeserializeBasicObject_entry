using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200098D RID: 2445
	[Guid("D9CD6C55-D937-4103-9E2F-0A5A794FD356")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProduct
	{
		// Token: 0x0600651A RID: 25882 RVA: 0x002FA810 File Offset: 0x002F8A10
		internal SPProduct(SPProductVersions parent, string product)
		{
			this.m_parent = parent;
			this.m_product = product;
		}

		// Token: 0x17001CA3 RID: 7331
		// (get) Token: 0x0600651B RID: 25883 RVA: 0x002FA85D File Offset: 0x002F8A5D
		public string ProductName
		{
			get
			{
				return this.m_product;
			}
		}

		// Token: 0x0600651C RID: 25884 RVA: 0x002FA865 File Offset: 0x002F8A65
		internal int GetFlags(Guid serverId)
		{
			return this.m_flags[serverId.ToString()];
		}

		// Token: 0x0600651D RID: 25885 RVA: 0x002FA87F File Offset: 0x002F8A7F
		internal void SetFlags(Guid serverId, int newFlags)
		{
			this.m_flags[serverId.ToString()] = newFlags;
		}

		// Token: 0x17001CA4 RID: 7332
		// (get) Token: 0x0600651E RID: 25886 RVA: 0x002FA89C File Offset: 0x002F8A9C
		public bool RequiredOnAllServers
		{
			get
			{
				using (Dictionary<string, int>.ValueCollection.Enumerator enumerator = this.m_flags.Values.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						int num = enumerator.Current;
						return 0 != (num & 1);
					}
				}
				return false;
			}
		}

		// Token: 0x17001CA5 RID: 7333
		// (get) Token: 0x0600651F RID: 25887 RVA: 0x002FA8FC File Offset: 0x002F8AFC
		public List<SPServerProductInfo> Servers
		{
			get
			{
				if (this.m_serverList != null)
				{
					return this.m_serverList;
				}
				this.m_serverList = new List<SPServerProductInfo>();
				foreach (SPServerProductInfo spserverProductInfo in this.m_whereIAm.Values)
				{
					this.m_serverList.Add(spserverProductInfo);
				}
				return this.m_serverList;
			}
		}

		// Token: 0x17001CA6 RID: 7334
		// (get) Token: 0x06006520 RID: 25888 RVA: 0x002FA97C File Offset: 0x002F8B7C
		public List<SPServerProductInfo> ServersMissingThis
		{
			get
			{
				List<SPServerProductInfo> list = null;
				SPProductVersions parent = this.Parent;
				foreach (SPServerProductInfo spserverProductInfo in parent.ServerInformation)
				{
					if (!this.InstalledOnServer(spserverProductInfo.ServerId))
					{
						if (list == null)
						{
							list = new List<SPServerProductInfo>();
						}
						list.Add(spserverProductInfo);
					}
				}
				return list;
			}
		}

		// Token: 0x06006521 RID: 25889 RVA: 0x002FA9F0 File Offset: 0x002F8BF0
		internal bool InstalledOnServer(Guid serverId)
		{
			return this.m_whereIAm.ContainsKey(serverId.ToString());
		}

		// Token: 0x06006522 RID: 25890 RVA: 0x002FAA0C File Offset: 0x002F8C0C
		public SPServerProductInfo.StatusType GetStatus(string serverName)
		{
			List<SPPatchableUnitInfo> requiredButMissingPatchableUnits = this.GetRequiredButMissingPatchableUnits(serverName);
			if (requiredButMissingPatchableUnits == null)
			{
				throw new InvalidOperationException(SPResource.GetString("ServerNotFound", new object[] { serverName }));
			}
			if (requiredButMissingPatchableUnits.Count != 0)
			{
				return SPServerProductInfo.StatusType.InstallRequired;
			}
			SPServerProductInfo.StatusType statusType = SPServerProductInfo.StatusType.Unknown;
			foreach (SPPatchableUnitInfo sppatchableUnitInfo in this.m_patchableUnits.Values)
			{
				SPServerProductInfo.StatusType status = sppatchableUnitInfo.GetStatus(serverName);
				if (status < statusType)
				{
					statusType = status;
				}
			}
			if (statusType != SPServerProductInfo.StatusType.InstallRequired)
			{
				SPServerProductInfo serverProductInfoByName = this.Parent.GetServerProductInfoByName(serverName);
				int flags = this.GetFlags(serverProductInfoByName.ServerId);
				SPServerProductInfo.StatusType statusType2 = SPServerProductInfo.StatusType.Unknown;
				if ((flags & 4) != 0)
				{
					statusType2 = SPServerProductInfo.StatusType.UpgradeRequired;
				}
				else if ((flags & 2) != 0)
				{
					foreach (SPServerProductInfo spserverProductInfo in this.Parent.ServerInformation)
					{
						if (!(spserverProductInfo.ServerId == serverProductInfoByName.ServerId))
						{
							if (spserverProductInfo.InstallStatus == SPServerProductInfo.StatusType.InstallRequired)
							{
								statusType2 = SPServerProductInfo.StatusType.UpgradeBlocked;
								break;
							}
							if (this.InstalledOnServer(spserverProductInfo.ServerId))
							{
								int flags2 = this.GetFlags(spserverProductInfo.ServerId);
								if ((flags2 & 4) == 0 && (flags2 & 2) == 0)
								{
									statusType2 = SPServerProductInfo.StatusType.UpgradeRequired;
									break;
								}
							}
						}
					}
					if (SPServerProductInfo.StatusType.Unknown == statusType2)
					{
						statusType2 = SPServerProductInfo.StatusType.UpgradeAvailable;
					}
				}
				if (statusType2 < statusType)
				{
					statusType = statusType2;
				}
			}
			return statusType;
		}

		// Token: 0x17001CA7 RID: 7335
		// (get) Token: 0x06006523 RID: 25891 RVA: 0x002FAB84 File Offset: 0x002F8D84
		public List<string> PatchableUnitDisplayNames
		{
			get
			{
				if (this.m_displayNameList != null)
				{
					return this.m_displayNameList;
				}
				this.m_displayNameList = new List<string>();
				foreach (string text in this.m_patchableUnitNames.Keys)
				{
					this.m_displayNameList.Add(text);
				}
				return this.m_displayNameList;
			}
		}

		// Token: 0x06006524 RID: 25892 RVA: 0x002FAC04 File Offset: 0x002F8E04
		private List<SPPatchableUnitInfo> GetMissingPatchableUnitsHelper(string serverName, bool getRequired)
		{
			SPProductVersions parent = this.Parent;
			SPServerProductInfo serverProductInfoByName = parent.GetServerProductInfoByName(serverName);
			if (serverProductInfoByName == null)
			{
				throw new InvalidOperationException(SPResource.GetString("ServerNotFound", new object[] { serverName }));
			}
			List<SPPatchableUnitInfo> list = new List<SPPatchableUnitInfo>();
			foreach (SPPatchableUnitInfo sppatchableUnitInfo in this.m_patchableUnits.Values)
			{
				if (sppatchableUnitInfo.RequiredOnAllServers == getRequired && !sppatchableUnitInfo.InstalledOnServer(serverProductInfoByName.ServerId))
				{
					list.Add(sppatchableUnitInfo);
				}
			}
			return list;
		}

		// Token: 0x06006525 RID: 25893 RVA: 0x002FACAC File Offset: 0x002F8EAC
		public List<SPPatchableUnitInfo> GetRequiredButMissingPatchableUnits(string serverName)
		{
			return this.GetMissingPatchableUnitsHelper(serverName, true);
		}

		// Token: 0x06006526 RID: 25894 RVA: 0x002FACB6 File Offset: 0x002F8EB6
		public List<SPPatchableUnitInfo> GetOptionalMissingPatchableUnits(string serverName)
		{
			return this.GetMissingPatchableUnitsHelper(serverName, false);
		}

		// Token: 0x06006527 RID: 25895 RVA: 0x002FACC0 File Offset: 0x002F8EC0
		public List<SPPatchInfo> GetRequiredButMissingPatches(SPServerProductInfo serverInfo)
		{
			List<SPPatchInfo> list = new List<SPPatchInfo>();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (SPPatchableUnitInfo sppatchableUnitInfo in this.m_patchableUnits.Values)
			{
				if (sppatchableUnitInfo.RequiredOnAllServers || sppatchableUnitInfo.InstalledOnServer(serverInfo.ServerId))
				{
					List<SPPatchInfo> missingPatches = sppatchableUnitInfo.GetMissingPatches(serverInfo.ServerName);
					if (missingPatches != null && missingPatches.Count != 0)
					{
						foreach (SPPatchInfo sppatchInfo in missingPatches)
						{
							string uniqueId = sppatchInfo.UniqueId;
							if (!dictionary.ContainsKey(uniqueId))
							{
								dictionary[uniqueId] = 1;
								list.Add(sppatchInfo);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06006528 RID: 25896 RVA: 0x002FADB0 File Offset: 0x002F8FB0
		public SPPatchableUnitInfo GetPatchableUnitInfo(string unit)
		{
			if (!this.m_patchableUnits.ContainsKey(unit))
			{
				return null;
			}
			return this.m_patchableUnits[unit];
		}

		// Token: 0x06006529 RID: 25897 RVA: 0x002FADCE File Offset: 0x002F8FCE
		public List<SPPatchableUnitInfo> GetPatchableUnitInfoByDisplayName(string displayName)
		{
			if (!this.m_patchableUnitNames.ContainsKey(displayName))
			{
				return null;
			}
			return this.m_patchableUnitNames[displayName];
		}

		// Token: 0x0600652A RID: 25898 RVA: 0x002FADEC File Offset: 0x002F8FEC
		private int ProductOnlyFlags(int allFlags)
		{
			int num = 24;
			return allFlags & ~num;
		}

		// Token: 0x0600652B RID: 25899 RVA: 0x002FAE00 File Offset: 0x002F9000
		internal void RegisterVersion(SPProductVersionRow row)
		{
			string text = row.ServerId.ToString();
			int num = this.ProductOnlyFlags(row.Flags);
			if (!this.m_flags.ContainsKey(text))
			{
				this.m_flags[text] = num;
			}
			else
			{
				Dictionary<string, int> flags;
				string text2;
				(flags = this.m_flags)[text2 = text] = flags[text2] | num;
			}
			SPProductVersions parent = this.Parent;
			if (parent != null)
			{
				parent.ProductRegistration(this);
				if (!this.InstalledOnServer(row.ServerId))
				{
					SPServerProductInfo serverProductInfo = parent.GetServerProductInfo(row.ServerId);
					this.m_whereIAm.Add(text, serverProductInfo);
				}
			}
			SPPatchableUnitInfo sppatchableUnitInfo = this.GetPatchableUnitInfo(row.PatchableUnit);
			if (sppatchableUnitInfo == null && parent != null)
			{
				foreach (SPProduct spproduct in parent.Products.Values)
				{
					if (this != spproduct)
					{
						sppatchableUnitInfo = spproduct.GetPatchableUnitInfo(row.PatchableUnit);
						if (sppatchableUnitInfo != null)
						{
							this.RegisterUnitWithProduct(row, sppatchableUnitInfo);
							break;
						}
					}
				}
			}
			if (sppatchableUnitInfo == null)
			{
				sppatchableUnitInfo = new SPPatchableUnitInfo(this, row.PatchableUnit);
				this.RegisterUnitWithProduct(row, sppatchableUnitInfo);
			}
			sppatchableUnitInfo.RegisterVersion(row);
		}

		// Token: 0x0600652C RID: 25900 RVA: 0x002FAF40 File Offset: 0x002F9140
		private void RegisterUnitWithProduct(SPProductVersionRow row, SPPatchableUnitInfo unit)
		{
			this.m_patchableUnits[row.PatchableUnit] = unit;
			List<SPPatchableUnitInfo> list = this.GetPatchableUnitInfoByDisplayName(row.PatchableUnitName);
			if (list == null)
			{
				list = new List<SPPatchableUnitInfo>();
				this.m_patchableUnitNames[row.PatchableUnitName] = list;
			}
			list.Add(unit);
		}

		// Token: 0x0600652D RID: 25901 RVA: 0x002FAF90 File Offset: 0x002F9190
		internal bool CheckProductInstallState(out List<SPServerProductInfo> badServers, out List<SPPatchableUnitInfo> missingButRequiredUnits, out List<SPPatchInfo> missingPatches)
		{
			badServers = null;
			missingButRequiredUnits = null;
			missingPatches = null;
			bool flag = true;
			Dictionary<string, SPPatchableUnitInfo> dictionary = new Dictionary<string, SPPatchableUnitInfo>();
			Dictionary<string, SPPatchInfo> dictionary2 = new Dictionary<string, SPPatchInfo>();
			foreach (SPServerProductInfo spserverProductInfo in this.Parent.ServerInformation)
			{
				List<SPPatchableUnitInfo> requiredButMissingPatchableUnits = this.GetRequiredButMissingPatchableUnits(spserverProductInfo.ServerName);
				foreach (SPPatchableUnitInfo sppatchableUnitInfo in requiredButMissingPatchableUnits)
				{
					dictionary[sppatchableUnitInfo.Id] = sppatchableUnitInfo;
				}
				if (!this.InstalledOnServer(spserverProductInfo.ServerId) && requiredButMissingPatchableUnits.Count != 0)
				{
					if (badServers == null)
					{
						badServers = new List<SPServerProductInfo>();
					}
					badServers.Add(spserverProductInfo);
					flag = false;
				}
				else
				{
					List<SPPatchInfo> requiredButMissingPatches = this.GetRequiredButMissingPatches(spserverProductInfo);
					foreach (SPPatchInfo sppatchInfo in requiredButMissingPatches)
					{
						dictionary2[sppatchInfo.UniqueId] = sppatchInfo;
					}
				}
			}
			foreach (SPPatchableUnitInfo sppatchableUnitInfo2 in dictionary.Values)
			{
				if (missingButRequiredUnits == null)
				{
					missingButRequiredUnits = new List<SPPatchableUnitInfo>();
				}
				missingButRequiredUnits.Add(sppatchableUnitInfo2);
			}
			foreach (SPPatchInfo sppatchInfo2 in dictionary2.Values)
			{
				if (missingPatches == null)
				{
					missingPatches = new List<SPPatchInfo>();
				}
				missingPatches.Add(sppatchInfo2);
			}
			return flag;
		}

		// Token: 0x17001CA8 RID: 7336
		// (get) Token: 0x0600652E RID: 25902 RVA: 0x002FB178 File Offset: 0x002F9378
		internal SPProductVersions Parent
		{
			get
			{
				return this.m_parent;
			}
		}

		// Token: 0x0600652F RID: 25903 RVA: 0x002FB180 File Offset: 0x002F9380
		internal string GenerateDatabaseQuery(Guid serverGuid)
		{
			string text = "";
			foreach (SPPatchableUnitInfo sppatchableUnitInfo in this.m_patchableUnits.Values)
			{
				text += sppatchableUnitInfo.GenerateDatabaseQuery(serverGuid);
			}
			return text;
		}

		// Token: 0x04003C4D RID: 15437
		private SPProductVersions m_parent;

		// Token: 0x04003C4E RID: 15438
		private string m_product;

		// Token: 0x04003C4F RID: 15439
		private Dictionary<string, SPServerProductInfo> m_whereIAm = new Dictionary<string, SPServerProductInfo>();

		// Token: 0x04003C50 RID: 15440
		private Dictionary<string, int> m_flags = new Dictionary<string, int>();

		// Token: 0x04003C51 RID: 15441
		private Dictionary<string, SPPatchableUnitInfo> m_patchableUnits = new Dictionary<string, SPPatchableUnitInfo>();

		// Token: 0x04003C52 RID: 15442
		private Dictionary<string, List<SPPatchableUnitInfo>> m_patchableUnitNames = new Dictionary<string, List<SPPatchableUnitInfo>>();

		// Token: 0x04003C53 RID: 15443
		private List<string> m_displayNameList;

		// Token: 0x04003C54 RID: 15444
		private List<SPServerProductInfo> m_serverList;
	}
}
