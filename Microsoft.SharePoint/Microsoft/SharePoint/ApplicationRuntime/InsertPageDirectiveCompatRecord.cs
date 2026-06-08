using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FA5 RID: 4005
	internal class InsertPageDirectiveCompatRecord : InsertTagCompatRecord
	{
		// Token: 0x0600A2FA RID: 41722 RVA: 0x0041E2A9 File Offset: 0x0041C4A9
		internal InsertPageDirectiveCompatRecord(int startPos)
			: base(startPos, true)
		{
		}

		// Token: 0x0600A2FB RID: 41723 RVA: 0x0041E2B3 File Offset: 0x0041C4B3
		internal override string GetText(CompatibilityParser compatParser)
		{
			return "<%@ Page Inherits=\"" + compatParser._WSS12WebPartPageTypeAssemblyQualifiedName + "\" %>";
		}

		// Token: 0x0600A2FC RID: 41724 RVA: 0x0041E2CA File Offset: 0x0041C4CA
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			return !compatParser._havePageDirective;
		}
	}
}
