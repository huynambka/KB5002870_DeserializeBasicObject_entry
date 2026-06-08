using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FA6 RID: 4006
	internal class InsertWebPartPagesRegisterDirectiveCompatRecord : InsertTagCompatRecord
	{
		// Token: 0x0600A2FD RID: 41725 RVA: 0x0041E2D5 File Offset: 0x0041C4D5
		internal InsertWebPartPagesRegisterDirectiveCompatRecord(int startPos)
			: base(startPos, true)
		{
		}

		// Token: 0x0600A2FE RID: 41726 RVA: 0x0041E2DF File Offset: 0x0041C4DF
		internal override string GetText(CompatibilityParser compatParser)
		{
			return "<%@ Register Tagprefix=\"WebPartPages\" Namespace=\"Microsoft.SharePoint.WebPartPages\" Assembly=\"" + compatParser._WSS12AssemblyNameString + "\" %>";
		}

		// Token: 0x0600A2FF RID: 41727 RVA: 0x0041E2F8 File Offset: 0x0041C4F8
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			bool flag = false;
			if (compatParser._pageContainsWebPartPagesNamespace && compatParser.GetRegisterTagData("WebPartPages") == null)
			{
				flag = true;
			}
			return flag;
		}
	}
}
