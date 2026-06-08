using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019FF RID: 6655
	[DataContract]
	internal class SupportedTypes
	{
		// Token: 0x17005303 RID: 21251
		// (get) Token: 0x06010C33 RID: 68659 RVA: 0x0067C854 File Offset: 0x0067AA54
		// (set) Token: 0x06010C34 RID: 68660 RVA: 0x0067C85C File Offset: 0x0067AA5C
		[DataMember]
		public IList<DocumentType> DocumentTypes { get; set; }
	}
}
