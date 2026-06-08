using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003069 RID: 12393
	public sealed class SPTestResultLocation
	{
		// Token: 0x17009A48 RID: 39496
		// (get) Token: 0x0601DF99 RID: 122777 RVA: 0x00A597A3 File Offset: 0x00A579A3
		// (set) Token: 0x0601DF9A RID: 122778 RVA: 0x00A597AB File Offset: 0x00A579AB
		public string Path { get; internal set; }

		// Token: 0x17009A49 RID: 39497
		// (get) Token: 0x0601DF9B RID: 122779 RVA: 0x00A597B4 File Offset: 0x00A579B4
		// (set) Token: 0x0601DF9C RID: 122780 RVA: 0x00A597BC File Offset: 0x00A579BC
		public Guid SiteId { get; internal set; }

		// Token: 0x17009A4A RID: 39498
		// (get) Token: 0x0601DF9D RID: 122781 RVA: 0x00A597C5 File Offset: 0x00A579C5
		// (set) Token: 0x0601DF9E RID: 122782 RVA: 0x00A597CD File Offset: 0x00A579CD
		public Guid WebId { get; internal set; }

		// Token: 0x0601DF9F RID: 122783 RVA: 0x00A597D6 File Offset: 0x00A579D6
		internal SPTestResultLocation(Guid siteId, Guid webId, string path)
		{
			this.SiteId = siteId;
			this.WebId = webId;
			this.Path = path;
		}
	}
}
