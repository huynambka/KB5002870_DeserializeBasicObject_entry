using System;

namespace Microsoft.SharePoint.Sharing.Internal
{
	// Token: 0x02001ECB RID: 7883
	internal class SPSharingLinkObjectParam : IEquatable<SPSharingLinkObjectParam>
	{
		// Token: 0x0601383D RID: 79933 RVA: 0x0078BE4C File Offset: 0x0078A04C
		internal SPSharingLinkObjectParam(SPSharedObjectType type, Guid uniqueId)
		{
			this.Type = type;
			this.UniqueId = uniqueId;
		}

		// Token: 0x17005E9A RID: 24218
		// (get) Token: 0x0601383E RID: 79934 RVA: 0x0078BE62 File Offset: 0x0078A062
		internal bool IsFolder
		{
			get
			{
				return this.Type == SPSharedObjectType.Folder;
			}
		}

		// Token: 0x17005E9B RID: 24219
		// (get) Token: 0x0601383F RID: 79935 RVA: 0x0078BE6D File Offset: 0x0078A06D
		// (set) Token: 0x06013840 RID: 79936 RVA: 0x0078BE75 File Offset: 0x0078A075
		internal Guid UniqueId { get; set; }

		// Token: 0x17005E9C RID: 24220
		// (get) Token: 0x06013841 RID: 79937 RVA: 0x0078BE7E File Offset: 0x0078A07E
		// (set) Token: 0x06013842 RID: 79938 RVA: 0x0078BE86 File Offset: 0x0078A086
		internal SPSharedObjectType Type { get; set; }

		// Token: 0x06013843 RID: 79939 RVA: 0x0078BE8F File Offset: 0x0078A08F
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SPSharingLinkObjectParam);
		}

		// Token: 0x06013844 RID: 79940 RVA: 0x0078BEA0 File Offset: 0x0078A0A0
		public override int GetHashCode()
		{
			return this.UniqueId.GetHashCode() ^ this.Type.GetHashCode();
		}

		// Token: 0x06013845 RID: 79941 RVA: 0x0078BED2 File Offset: 0x0078A0D2
		public bool Equals(SPSharingLinkObjectParam other)
		{
			return other != null && this.UniqueId == other.UniqueId && this.Type == other.Type;
		}
	}
}
