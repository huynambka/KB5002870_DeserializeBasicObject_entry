using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A00 RID: 6656
	[DataContract]
	internal class DocumentType
	{
		// Token: 0x17005304 RID: 21252
		// (get) Token: 0x06010C36 RID: 68662 RVA: 0x0067C86D File Offset: 0x0067AA6D
		// (set) Token: 0x06010C37 RID: 68663 RVA: 0x0067C875 File Offset: 0x0067AA75
		[DataMember]
		public string FileExtension { get; set; }

		// Token: 0x17005305 RID: 21253
		// (get) Token: 0x06010C38 RID: 68664 RVA: 0x0067C87E File Offset: 0x0067AA7E
		// (set) Token: 0x06010C39 RID: 68665 RVA: 0x0067C886 File Offset: 0x0067AA86
		[DataMember]
		public bool Always { get; set; }

		// Token: 0x17005306 RID: 21254
		// (get) Token: 0x06010C3A RID: 68666 RVA: 0x0067C88F File Offset: 0x0067AA8F
		// (set) Token: 0x06010C3B RID: 68667 RVA: 0x0067C897 File Offset: 0x0067AA97
		[DataMember]
		public bool MultiPreview { get; set; }
	}
}
