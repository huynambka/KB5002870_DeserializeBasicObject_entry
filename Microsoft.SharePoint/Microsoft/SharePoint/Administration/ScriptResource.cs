using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009A8 RID: 2472
	internal sealed class ScriptResource
	{
		// Token: 0x17001CF9 RID: 7417
		// (get) Token: 0x06006627 RID: 26151 RVA: 0x0030360B File Offset: 0x0030180B
		// (set) Token: 0x06006628 RID: 26152 RVA: 0x00303613 File Offset: 0x00301813
		public string Name { get; set; }

		// Token: 0x17001CFA RID: 7418
		// (get) Token: 0x06006629 RID: 26153 RVA: 0x0030361C File Offset: 0x0030181C
		// (set) Token: 0x0600662A RID: 26154 RVA: 0x00303624 File Offset: 0x00301824
		public string Path { get; set; }

		// Token: 0x17001CFB RID: 7419
		// (get) Token: 0x0600662B RID: 26155 RVA: 0x0030362D File Offset: 0x0030182D
		// (set) Token: 0x0600662C RID: 26156 RVA: 0x00303635 File Offset: 0x00301835
		public bool Localized { get; set; }

		// Token: 0x17001CFC RID: 7420
		// (get) Token: 0x0600662D RID: 26157 RVA: 0x0030363E File Offset: 0x0030183E
		// (set) Token: 0x0600662E RID: 26158 RVA: 0x00303646 File Offset: 0x00301846
		public string Hash { get; set; }

		// Token: 0x17001CFD RID: 7421
		// (get) Token: 0x0600662F RID: 26159 RVA: 0x0030364F File Offset: 0x0030184F
		// (set) Token: 0x06006630 RID: 26160 RVA: 0x00303657 File Offset: 0x00301857
		public IDictionary<string, string> LocalizedHashes { get; set; }

		// Token: 0x06006631 RID: 26161 RVA: 0x00303660 File Offset: 0x00301860
		internal string GetScriptPath(string culture)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			string hash = this.Hash;
			if (this.Localized && !string.IsNullOrEmpty(culture))
			{
				stringBuilder.Append(culture);
				stringBuilder.Append("/");
				if (this.LocalizedHashes != null)
				{
					this.LocalizedHashes.TryGetValue(culture, out hash);
				}
			}
			if (!string.IsNullOrEmpty(hash))
			{
				stringBuilder.Append(this.Name);
				stringBuilder.Append("-");
				stringBuilder.Append(hash);
				stringBuilder.Append(".js");
			}
			else
			{
				stringBuilder.Append(this.Path);
			}
			return stringBuilder.ToString().ToLowerInvariant();
		}
	}
}
