using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200098E RID: 2446
	[Guid("C30699BA-D633-4C0b-B515-B0FB4F43990F")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPPatchableUnitInfo
	{
		// Token: 0x06006530 RID: 25904 RVA: 0x002FB1E8 File Offset: 0x002F93E8
		internal SPPatchableUnitInfo(SPProduct parent, string unitId)
		{
			this.m_parents[parent.ProductName] = parent;
			if (parent.Parent != null)
			{
				this.m_root = parent.Parent;
			}
			this.m_unitId = unitId;
		}

		// Token: 0x17001CA9 RID: 7337
		// (get) Token: 0x06006531 RID: 25905 RVA: 0x002FB254 File Offset: 0x002F9454
		public string Id
		{
			get
			{
				return this.m_unitId;
			}
		}

		// Token: 0x17001CAA RID: 7338
		// (get) Token: 0x06006532 RID: 25906 RVA: 0x002FB25C File Offset: 0x002F945C
		public string DisplayName
		{
			get
			{
				return this.m_unitName;
			}
		}

		// Token: 0x06006533 RID: 25907 RVA: 0x002FB264 File Offset: 0x002F9464
		internal int GetFlags(Guid serverId)
		{
			return this.m_flags[serverId.ToString()];
		}

		// Token: 0x17001CAB RID: 7339
		// (get) Token: 0x06006534 RID: 25908 RVA: 0x002FB280 File Offset: 0x002F9480
		internal bool RequiredOnAllServers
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

		// Token: 0x17001CAC RID: 7340
		// (get) Token: 0x06006535 RID: 25909 RVA: 0x002FB2E0 File Offset: 0x002F94E0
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

		// Token: 0x17001CAD RID: 7341
		// (get) Token: 0x06006536 RID: 25910 RVA: 0x002FB360 File Offset: 0x002F9560
		public List<SPServerProductInfo> ServersMissingThis
		{
			get
			{
				List<SPServerProductInfo> list = null;
				SPProductVersions root = this.m_root;
				foreach (SPServerProductInfo spserverProductInfo in root.ServerInformation)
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

		// Token: 0x06006537 RID: 25911 RVA: 0x002FB3D4 File Offset: 0x002F95D4
		internal bool InstalledOnServer(Guid serverId)
		{
			return this.m_whereIAm.ContainsKey(serverId.ToString());
		}

		// Token: 0x17001CAE RID: 7342
		// (get) Token: 0x06006538 RID: 25912 RVA: 0x002FB3EE File Offset: 0x002F95EE
		public SPPatchInfo LatestPatch
		{
			get
			{
				return this.m_latestPatch;
			}
		}

		// Token: 0x06006539 RID: 25913 RVA: 0x002FB3F8 File Offset: 0x002F95F8
		public SPPatchInfo LatestPatchOnServer(Guid serverId)
		{
			SPPatchInfo sppatchInfo = null;
			foreach (SPPatchInfo sppatchInfo2 in this.m_patches.Values)
			{
				if (sppatchInfo2.InstalledOnServer(serverId))
				{
					sppatchInfo = SPPatchInfo.LatestPatch(sppatchInfo, sppatchInfo2);
				}
			}
			return sppatchInfo;
		}

		// Token: 0x0600653A RID: 25914 RVA: 0x002FB460 File Offset: 0x002F9660
		public Version BaseVersionOnServer(Guid serverId)
		{
			foreach (SPPatchInfo sppatchInfo in this.m_patches.Values)
			{
				if (sppatchInfo.InstalledOnServer(serverId))
				{
					int flags = sppatchInfo.GetFlags(serverId);
					if ((flags & 8) == 0)
					{
						return sppatchInfo.Version;
					}
				}
			}
			return null;
		}

		// Token: 0x0600653B RID: 25915 RVA: 0x002FB4D4 File Offset: 0x002F96D4
		public SPServerProductInfo.StatusType GetStatus(string serverName)
		{
			List<SPPatchInfo> missingPatches = this.GetMissingPatches(serverName);
			if (missingPatches == null || missingPatches.Count == 0)
			{
				return SPServerProductInfo.StatusType.NoActionRequired;
			}
			return SPServerProductInfo.StatusType.InstallRequired;
		}

		// Token: 0x0600653C RID: 25916 RVA: 0x002FB4F8 File Offset: 0x002F96F8
		public List<SPPatchInfo> GetMissingPatches(string serverName)
		{
			SPProductVersions root = this.m_root;
			SPServerProductInfo serverProductInfoByName = root.GetServerProductInfoByName(serverName);
			if (serverProductInfoByName == null)
			{
				throw new InvalidOperationException(SPResource.GetString("ServerNotFound", new object[] { serverName }));
			}
			List<SPPatchInfo> list = new List<SPPatchInfo>();
			foreach (SPPatchInfo sppatchInfo in this.m_patches.Values)
			{
				if (!sppatchInfo.SupersededOnAnyServer && !sppatchInfo.InstalledOnServer(serverProductInfoByName.ServerId) && !sppatchInfo.SupersededByBaseVersion(serverProductInfoByName.ServerId))
				{
					list.Add(sppatchInfo);
				}
			}
			return list;
		}

		// Token: 0x17001CAF RID: 7343
		// (get) Token: 0x0600653D RID: 25917 RVA: 0x002FB5B0 File Offset: 0x002F97B0
		public List<SPPatchInfo> Patches
		{
			get
			{
				List<SPPatchInfo> list = new List<SPPatchInfo>();
				foreach (SPPatchInfo sppatchInfo in this.m_patches.Values)
				{
					list.Add(sppatchInfo);
				}
				return list;
			}
		}

		// Token: 0x17001CB0 RID: 7344
		// (get) Token: 0x0600653E RID: 25918 RVA: 0x002FB610 File Offset: 0x002F9810
		public List<SPPatchInfo> PatchesByVersion
		{
			get
			{
				if (this.m_patchesByVersion != null)
				{
					return this.m_patchesByVersion;
				}
				this.m_patchesByVersion = new List<SPPatchInfo>();
				int num = 4;
				char[] array = new char[] { '.' };
				foreach (SPPatchInfo sppatchInfo in this.m_patches.Values)
				{
					string text = sppatchInfo.Version.ToString();
					string[] array2 = text.Split(array);
					foreach (string text2 in array2)
					{
						int length = text2.Length;
						if (length > num)
						{
							num = length;
						}
					}
				}
				num++;
				Dictionary<string, SPPatchInfo> dictionary = new Dictionary<string, SPPatchInfo>();
				List<string> list = new List<string>();
				foreach (SPPatchInfo sppatchInfo2 in this.m_patches.Values)
				{
					string text3 = sppatchInfo2.Version.ToString();
					string[] array4 = text3.Split(array);
					string text4 = "";
					foreach (string text5 in array4)
					{
						text4 += text5.PadLeft(num, '0');
					}
					while (dictionary.ContainsKey(text4))
					{
						text4 += "x";
					}
					list.Add(text4);
					dictionary.Add(text4, sppatchInfo2);
				}
				list.Sort();
				foreach (string text6 in list)
				{
					this.m_patchesByVersion.Add(dictionary[text6]);
				}
				return this.m_patchesByVersion;
			}
		}

		// Token: 0x0600653F RID: 25919 RVA: 0x002FB808 File Offset: 0x002F9A08
		public SPPatchInfo GetPatchInfo(string patch)
		{
			if (!this.m_patches.ContainsKey(patch))
			{
				return null;
			}
			return this.m_patches[patch];
		}

		// Token: 0x06006540 RID: 25920 RVA: 0x002FB828 File Offset: 0x002F9A28
		private int PatchableUnitOnlyFlags(int allFlags)
		{
			int num = 30;
			return allFlags & ~num;
		}

		// Token: 0x06006541 RID: 25921 RVA: 0x002FB83C File Offset: 0x002F9A3C
		internal void RegisterVersion(SPProductVersionRow row)
		{
			string text = row.ServerId.ToString();
			int num = this.PatchableUnitOnlyFlags(row.Flags);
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
			SPProductVersions root = this.m_root;
			if (root != null && !this.InstalledOnServer(row.ServerId))
			{
				SPServerProductInfo serverProductInfo = root.GetServerProductInfo(row.ServerId);
				this.m_whereIAm.Add(text, serverProductInfo);
			}
			if (string.IsNullOrEmpty(this.m_unitName))
			{
				this.m_unitName = row.PatchableUnitName;
			}
			string text3 = row.PatchName;
			if (string.IsNullOrEmpty(text3))
			{
				text3 = this.Id + row.Version.ToString();
			}
			SPPatchInfo sppatchInfo = this.GetPatchInfo(text3);
			if (sppatchInfo == null)
			{
				sppatchInfo = new SPPatchInfo(this, row.PatchName);
				this.m_patches[text3] = sppatchInfo;
			}
			sppatchInfo.RegisterVersion(row);
			this.m_latestPatch = SPPatchInfo.LatestPatch(this.m_latestPatch, sppatchInfo);
		}

		// Token: 0x17001CB1 RID: 7345
		// (get) Token: 0x06006542 RID: 25922 RVA: 0x002FB95C File Offset: 0x002F9B5C
		internal List<SPProduct> Parents
		{
			get
			{
				List<SPProduct> list = new List<SPProduct>();
				foreach (SPProduct spproduct in this.m_parents.Values)
				{
					list.Add(spproduct);
				}
				return list;
			}
		}

		// Token: 0x17001CB2 RID: 7346
		// (get) Token: 0x06006543 RID: 25923 RVA: 0x002FB9BC File Offset: 0x002F9BBC
		internal SPProductVersions Root
		{
			get
			{
				return this.m_root;
			}
		}

		// Token: 0x06006544 RID: 25924 RVA: 0x002FB9C4 File Offset: 0x002F9BC4
		internal string GenerateDatabaseQuery(Guid serverGuid)
		{
			string text = "";
			foreach (SPPatchInfo sppatchInfo in this.m_patches.Values)
			{
				text += sppatchInfo.GenerateDatabaseQuery(serverGuid);
			}
			return text;
		}

		// Token: 0x04003C55 RID: 15445
		private Dictionary<string, SPProduct> m_parents = new Dictionary<string, SPProduct>();

		// Token: 0x04003C56 RID: 15446
		private SPProductVersions m_root;

		// Token: 0x04003C57 RID: 15447
		private string m_unitId;

		// Token: 0x04003C58 RID: 15448
		private string m_unitName;

		// Token: 0x04003C59 RID: 15449
		private Dictionary<string, SPServerProductInfo> m_whereIAm = new Dictionary<string, SPServerProductInfo>();

		// Token: 0x04003C5A RID: 15450
		private Dictionary<string, int> m_flags = new Dictionary<string, int>();

		// Token: 0x04003C5B RID: 15451
		private SPPatchInfo m_latestPatch;

		// Token: 0x04003C5C RID: 15452
		private Dictionary<string, SPPatchInfo> m_patches = new Dictionary<string, SPPatchInfo>();

		// Token: 0x04003C5D RID: 15453
		private List<SPPatchInfo> m_patchesByVersion;

		// Token: 0x04003C5E RID: 15454
		private List<SPServerProductInfo> m_serverList;
	}
}
