using System;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200230E RID: 8974
	internal class SerializableLinkData
	{
		// Token: 0x17006915 RID: 26901
		// (get) Token: 0x0601606B RID: 90219 RVA: 0x0086C358 File Offset: 0x0086A558
		// (set) Token: 0x0601606C RID: 90220 RVA: 0x0086C360 File Offset: 0x0086A560
		public string Id { get; private set; }

		// Token: 0x17006916 RID: 26902
		// (get) Token: 0x0601606D RID: 90221 RVA: 0x0086C369 File Offset: 0x0086A569
		// (set) Token: 0x0601606E RID: 90222 RVA: 0x0086C371 File Offset: 0x0086A571
		public string Text { get; private set; }

		// Token: 0x17006917 RID: 26903
		// (get) Token: 0x0601606F RID: 90223 RVA: 0x0086C37A File Offset: 0x0086A57A
		// (set) Token: 0x06016070 RID: 90224 RVA: 0x0086C382 File Offset: 0x0086A582
		public string Url { get; private set; }

		// Token: 0x06016071 RID: 90225 RVA: 0x0086C38B File Offset: 0x0086A58B
		public SerializableLinkData(string id, string text, string url)
		{
			this.Id = id;
			this.Text = text;
			this.Url = url;
		}
	}
}
