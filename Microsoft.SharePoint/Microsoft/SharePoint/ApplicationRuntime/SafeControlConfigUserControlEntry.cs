using System;
using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FB8 RID: 4024
	internal class SafeControlConfigUserControlEntry : SafeControlConfigEntry
	{
		// Token: 0x0600A379 RID: 41849 RVA: 0x00420238 File Offset: 0x0041E438
		internal SafeControlConfigUserControlEntry(string srcPath, bool includeSubFolders, bool isSafe, bool SafeForAppWeb, bool includeSubFoldersAttributeSet, bool allowRemoteDesigner, bool safeAgainstScript, bool allowPropertiesTraversal = false)
			: base(isSafe, SafeForAppWeb, allowRemoteDesigner, safeAgainstScript, allowPropertiesTraversal)
		{
			this._srcPath = srcPath;
			this._includeSubFolders = includeSubFolders;
			this._includeSubFoldersAttributeSet = includeSubFoldersAttributeSet;
		}

		// Token: 0x0600A37A RID: 41850 RVA: 0x0042025F File Offset: 0x0041E45F
		internal override SafeControlConfigEntry Clone()
		{
			return new SafeControlConfigUserControlEntry(this.SrcPath, this.IncludeSubFolders, base.IsSafe, base.SafeForAppWeb, this.IncludeSubFoldersAttributeSet, base.AllowRemoteDesigner, base.SafeAgainstScript, base.AllowPropertiesTraversal);
		}

		// Token: 0x170031C5 RID: 12741
		// (get) Token: 0x0600A37B RID: 41851 RVA: 0x00420296 File Offset: 0x0041E496
		internal string SrcPath
		{
			get
			{
				return this._srcPath;
			}
		}

		// Token: 0x170031C6 RID: 12742
		// (get) Token: 0x0600A37C RID: 41852 RVA: 0x0042029E File Offset: 0x0041E49E
		internal bool IncludeSubFolders
		{
			get
			{
				return this._includeSubFolders;
			}
		}

		// Token: 0x170031C7 RID: 12743
		// (get) Token: 0x0600A37D RID: 41853 RVA: 0x004202A6 File Offset: 0x0041E4A6
		internal bool IncludeSubFoldersAttributeSet
		{
			get
			{
				return this._includeSubFoldersAttributeSet;
			}
		}

		// Token: 0x0600A37E RID: 41854 RVA: 0x004202B0 File Offset: 0x0041E4B0
		internal override void AppendConfigEntryHash(StringBuilder sb)
		{
			base.AppendBaseEntryHash(sb);
			sb.Append("s");
			sb.Append(this._srcPath);
			sb.Append("i");
			sb.Append(this._includeSubFolders ? "1" : "0");
		}

		// Token: 0x0600A37F RID: 41855 RVA: 0x00420304 File Offset: 0x0041E504
		internal static object MergeEntries(SafeControlConfigUserControlEntry entry1, SafeControlConfigUserControlEntry entry2)
		{
			SafeControlConfigUserControlEntry safeControlConfigUserControlEntry = null;
			if (entry1 != null && entry2 != null && entry1.IncludeSubFolders == entry2.IncludeSubFolders && entry1.AllowRemoteDesigner == entry2.AllowRemoteDesigner && entry1.IsSafe == entry2.IsSafe && entry1.SafeForAppWeb == entry2.SafeForAppWeb && entry1.SafeAgainstScript == entry2.SafeAgainstScript && entry1.AllowPropertiesTraversal == entry2.AllowPropertiesTraversal)
			{
				safeControlConfigUserControlEntry = entry1;
			}
			return safeControlConfigUserControlEntry;
		}

		// Token: 0x04005DD9 RID: 24025
		internal const string SrcPathAttributeName = "Src";

		// Token: 0x04005DDA RID: 24026
		internal const string IncludeSubFoldersAttributeName = "IncludeSubFolders";

		// Token: 0x04005DDB RID: 24027
		private string _srcPath;

		// Token: 0x04005DDC RID: 24028
		private bool _includeSubFolders;

		// Token: 0x04005DDD RID: 24029
		private bool _includeSubFoldersAttributeSet;
	}
}
