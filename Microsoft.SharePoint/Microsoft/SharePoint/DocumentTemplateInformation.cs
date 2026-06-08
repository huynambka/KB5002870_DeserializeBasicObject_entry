using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020014D3 RID: 5331
	internal struct DocumentTemplateInformation
	{
		// Token: 0x0600D816 RID: 55318 RVA: 0x00552062 File Offset: 0x00550262
		public DocumentTemplateInformation(SPDocumentTemplateType type, string extension, string filePath, SPWOPIAction action = SPWOPIAction.EditNew)
		{
			this.type = type;
			this.extension = extension;
			this.filePath = filePath;
			this.action = action;
		}

		// Token: 0x04008857 RID: 34903
		public SPDocumentTemplateType type;

		// Token: 0x04008858 RID: 34904
		public string extension;

		// Token: 0x04008859 RID: 34905
		public string filePath;

		// Token: 0x0400885A RID: 34906
		public SPWOPIAction action;
	}
}
