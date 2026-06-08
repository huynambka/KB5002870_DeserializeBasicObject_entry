using System;
using System.Globalization;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008C9 RID: 2249
	internal class SPDocumentChangeProcessingWorkItemPayload
	{
		// Token: 0x17001A14 RID: 6676
		// (get) Token: 0x06005D36 RID: 23862 RVA: 0x002C994C File Offset: 0x002C7B4C
		// (set) Token: 0x06005D37 RID: 23863 RVA: 0x002C9954 File Offset: 0x002C7B54
		internal bool IsFolder { get; set; }

		// Token: 0x17001A15 RID: 6677
		// (get) Token: 0x06005D38 RID: 23864 RVA: 0x002C995D File Offset: 0x002C7B5D
		// (set) Token: 0x06005D39 RID: 23865 RVA: 0x002C9965 File Offset: 0x002C7B65
		internal byte FileLevel { get; set; }

		// Token: 0x17001A16 RID: 6678
		// (get) Token: 0x06005D3A RID: 23866 RVA: 0x002C996E File Offset: 0x002C7B6E
		// (set) Token: 0x06005D3B RID: 23867 RVA: 0x002C9976 File Offset: 0x002C7B76
		internal XElement EnumerationStateNode { get; set; }

		// Token: 0x17001A17 RID: 6679
		// (get) Token: 0x06005D3C RID: 23868 RVA: 0x002C997F File Offset: 0x002C7B7F
		// (set) Token: 0x06005D3D RID: 23869 RVA: 0x002C9987 File Offset: 0x002C7B87
		internal long NextBsn { get; set; }

		// Token: 0x17001A18 RID: 6680
		// (get) Token: 0x06005D3E RID: 23870 RVA: 0x002C9990 File Offset: 0x002C7B90
		// (set) Token: 0x06005D3F RID: 23871 RVA: 0x002C9998 File Offset: 0x002C7B98
		internal Guid WorkItemId { get; set; }

		// Token: 0x17001A19 RID: 6681
		// (get) Token: 0x06005D40 RID: 23872 RVA: 0x002C99A1 File Offset: 0x002C7BA1
		// (set) Token: 0x06005D41 RID: 23873 RVA: 0x002C99A9 File Offset: 0x002C7BA9
		internal SPFilePostProcessorWorkItemSourceAction SourceAction { get; set; }

		// Token: 0x06005D42 RID: 23874 RVA: 0x002C99B4 File Offset: 0x002C7BB4
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "[IsFolder={0}][FileLevel={1}][StateNodeIsEmpty={2}][NextBSN={3}][WorkItemId={4}][Source={5}]", new object[]
			{
				this.IsFolder,
				this.FileLevel,
				this.EnumerationStateNode == null,
				this.NextBsn,
				this.WorkItemId,
				this.SourceAction
			});
		}
	}
}
