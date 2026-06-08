using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200098F RID: 2447
	[Guid("81090D44-D59E-4969-92CF-B16D8087C502")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPPatchInfo
	{
		// Token: 0x06006545 RID: 25925 RVA: 0x002FBA2C File Offset: 0x002F9C2C
		internal SPPatchInfo(SPPatchableUnitInfo parent, string patch)
		{
			this.m_parent = parent;
			this.m_patch = patch;
		}

		// Token: 0x17001CB3 RID: 7347
		// (get) Token: 0x06006546 RID: 25926 RVA: 0x002FBA58 File Offset: 0x002F9C58
		public string PatchName
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_displayName))
				{
					return this.m_displayName;
				}
				if (!string.IsNullOrEmpty(this.m_customData))
				{
					SPProductCustomData spproductCustomData = SPProductCustomData.FromString(this.m_customData);
					this.m_displayName = spproductCustomData.PatchDisplayName;
				}
				if (string.IsNullOrEmpty(this.m_displayName))
				{
					this.m_displayName = this.m_patch;
				}
				return this.m_displayName;
			}
		}

		// Token: 0x17001CB4 RID: 7348
		// (get) Token: 0x06006547 RID: 25927 RVA: 0x002FBABD File Offset: 0x002F9CBD
		public Guid PatchGuid
		{
			get
			{
				return this.m_patchGuid;
			}
		}

		// Token: 0x17001CB5 RID: 7349
		// (get) Token: 0x06006548 RID: 25928 RVA: 0x002FBAC5 File Offset: 0x002F9CC5
		public Version Version
		{
			get
			{
				return this.m_version;
			}
		}

		// Token: 0x17001CB6 RID: 7350
		// (get) Token: 0x06006549 RID: 25929 RVA: 0x002FBACD File Offset: 0x002F9CCD
		public Uri Link
		{
			get
			{
				return this.m_link;
			}
		}

		// Token: 0x17001CB7 RID: 7351
		// (get) Token: 0x0600654A RID: 25930 RVA: 0x002FBAD5 File Offset: 0x002F9CD5
		internal SPPatchableUnitInfo Parent
		{
			get
			{
				return this.m_parent;
			}
		}

		// Token: 0x17001CB8 RID: 7352
		// (get) Token: 0x0600654B RID: 25931 RVA: 0x002FBAE0 File Offset: 0x002F9CE0
		internal string UniqueId
		{
			get
			{
				if (Guid.Empty != this.m_patchGuid)
				{
					return this.m_patchGuid.ToString();
				}
				string text = "Unit=" + this.m_parent.Id;
				text = text + ",Version=" + this.Version.ToString();
				if (!string.IsNullOrEmpty(this.PatchName))
				{
					text = text + ",Name=" + this.PatchName;
				}
				if (null != this.Link)
				{
					text = text + ",Link=" + this.Link.ToString();
				}
				return text;
			}
		}

		// Token: 0x17001CB9 RID: 7353
		// (get) Token: 0x0600654C RID: 25932 RVA: 0x002FBB83 File Offset: 0x002F9D83
		internal bool SupersededOnAnyServer
		{
			get
			{
				return this.m_supersededAnywhere;
			}
		}

		// Token: 0x0600654D RID: 25933 RVA: 0x002FBB8B File Offset: 0x002F9D8B
		internal bool SupersededByBaseVersion(Guid serverId)
		{
			return this.Version <= this.Parent.BaseVersionOnServer(serverId);
		}

		// Token: 0x0600654E RID: 25934 RVA: 0x002FBBA4 File Offset: 0x002F9DA4
		internal bool InstalledOnServer(Guid serverId)
		{
			return this.m_whereIAm.ContainsKey(serverId.ToString());
		}

		// Token: 0x0600654F RID: 25935 RVA: 0x002FBBBE File Offset: 0x002F9DBE
		internal int GetFlags(Guid serverId)
		{
			return this.m_flags[serverId.ToString()];
		}

		// Token: 0x06006550 RID: 25936 RVA: 0x002FBBD8 File Offset: 0x002F9DD8
		internal void SetFlags(Guid serverId, int newFlags)
		{
			this.m_flags[serverId.ToString()] = newFlags;
		}

		// Token: 0x06006551 RID: 25937 RVA: 0x002FBBF4 File Offset: 0x002F9DF4
		private int PatchOnlyFlags(int allFlags)
		{
			int num = 6;
			return allFlags & ~num;
		}

		// Token: 0x06006552 RID: 25938 RVA: 0x002FBC08 File Offset: 0x002F9E08
		internal void RegisterVersion(SPProductVersionRow row)
		{
			string text = row.ServerId.ToString();
			int num = this.PatchOnlyFlags(row.Flags);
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
			if ((num & 16) != 0)
			{
				this.m_supersededAnywhere = true;
			}
			if (!string.IsNullOrEmpty(row.PatchUrl))
			{
				this.m_link = new Uri(row.PatchUrl);
			}
			this.m_version = row.Version;
			this.m_customData = row.CustomData;
			try
			{
				this.m_patchGuid = new Guid(row.PatchName);
			}
			catch (FormatException)
			{
				this.m_patchGuid = Guid.Empty;
			}
			SPProductVersions root = this.m_parent.Root;
			if (root != null && !this.InstalledOnServer(row.ServerId))
			{
				SPServerProductInfo serverProductInfo = root.GetServerProductInfo(row.ServerId);
				this.m_whereIAm.Add(row.ServerId.ToString(), serverProductInfo);
			}
		}

		// Token: 0x06006553 RID: 25939 RVA: 0x002FBD2C File Offset: 0x002F9F2C
		internal string GenerateDatabaseQuery(Guid serverGuid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SPPatchableUnitInfo parent = this.m_parent;
			foreach (SPProduct spproduct in parent.Parents)
			{
				string text = ((null == this.Link) ? "" : this.Link.ToString());
				int num;
				int num2;
				if (this.InstalledOnServer(serverGuid))
				{
					num = parent.GetFlags(serverGuid) | this.GetFlags(serverGuid);
					num2 = spproduct.GetFlags(serverGuid);
				}
				else
				{
					num = parent.GetFlags(Guid.Empty) | this.GetFlags(Guid.Empty);
					num2 = spproduct.GetFlags(Guid.Empty);
				}
				if ((num2 & 4) != 0)
				{
					num |= 4;
				}
				if ((num2 & 2) != 0)
				{
					num |= 2;
				}
				stringBuilder.Append("exec proc_RegisterProductVersion N'");
				stringBuilder.Append(serverGuid.ToString());
				stringBuilder.Append("', N'");
				stringBuilder.Append(SqlSession.QuoteString(spproduct.ProductName));
				stringBuilder.Append("', N'");
				stringBuilder.Append(this.Version.ToString());
				stringBuilder.Append("', N'");
				stringBuilder.Append(SqlSession.QuoteString(parent.Id));
				stringBuilder.Append("', N'");
				stringBuilder.Append(SqlSession.QuoteString(parent.DisplayName));
				stringBuilder.Append("', N'");
				stringBuilder.Append(SqlSession.QuoteString(this.m_patch));
				stringBuilder.Append("', N'");
				stringBuilder.Append(SqlSession.QuoteString(text));
				stringBuilder.Append("', ");
				stringBuilder.Append(num.ToString(NumberFormatInfo.InvariantInfo));
				if (!string.IsNullOrEmpty(this.m_customData))
				{
					stringBuilder.Append(", N'");
					stringBuilder.Append(SqlSession.QuoteString(this.m_customData));
					stringBuilder.Append("'");
				}
				stringBuilder.Append("\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17001CBA RID: 7354
		// (get) Token: 0x06006554 RID: 25940 RVA: 0x002FBF54 File Offset: 0x002FA154
		public List<SPServerProductInfo> ServersMissingThis
		{
			get
			{
				List<SPServerProductInfo> list = null;
				SPProductVersions root = this.m_parent.Root;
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

		// Token: 0x06006555 RID: 25941 RVA: 0x002FBFD0 File Offset: 0x002FA1D0
		internal static SPPatchInfo LatestPatch(SPPatchInfo p1, SPPatchInfo p2)
		{
			if (p1 == null)
			{
				return p2;
			}
			if (p2 == null)
			{
				return p1;
			}
			if (p1.Version < p2.Version)
			{
				return p2;
			}
			if (p2.Version < p1.Version)
			{
				return p1;
			}
			bool flag = !string.IsNullOrEmpty(p1.PatchName);
			bool flag2 = null != p1.Link;
			bool flag3 = !string.IsNullOrEmpty(p2.PatchName);
			bool flag4 = null != p2.Link;
			if (flag)
			{
				if (!flag2 && flag3 && flag4)
				{
					return p2;
				}
				return p1;
			}
			else
			{
				if (flag3)
				{
					return p2;
				}
				if (!flag2 && flag4)
				{
					return p2;
				}
				return p1;
			}
		}

		// Token: 0x04003C5F RID: 15455
		private SPPatchableUnitInfo m_parent;

		// Token: 0x04003C60 RID: 15456
		private string m_patch;

		// Token: 0x04003C61 RID: 15457
		private string m_displayName;

		// Token: 0x04003C62 RID: 15458
		private Guid m_patchGuid;

		// Token: 0x04003C63 RID: 15459
		private Uri m_link;

		// Token: 0x04003C64 RID: 15460
		private Version m_version;

		// Token: 0x04003C65 RID: 15461
		private bool m_supersededAnywhere;

		// Token: 0x04003C66 RID: 15462
		private string m_customData;

		// Token: 0x04003C67 RID: 15463
		private Dictionary<string, SPServerProductInfo> m_whereIAm = new Dictionary<string, SPServerProductInfo>();

		// Token: 0x04003C68 RID: 15464
		private Dictionary<string, int> m_flags = new Dictionary<string, int>();
	}
}
