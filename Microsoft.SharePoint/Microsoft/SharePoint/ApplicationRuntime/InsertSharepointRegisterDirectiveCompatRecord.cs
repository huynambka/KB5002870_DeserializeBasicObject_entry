using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FA7 RID: 4007
	internal class InsertSharepointRegisterDirectiveCompatRecord : InsertTagCompatRecord
	{
		// Token: 0x0600A300 RID: 41728 RVA: 0x0041E31F File Offset: 0x0041C51F
		internal InsertSharepointRegisterDirectiveCompatRecord(int startPos)
			: base(startPos, true)
		{
		}

		// Token: 0x0600A301 RID: 41729 RVA: 0x0041E329 File Offset: 0x0041C529
		internal override string GetText(CompatibilityParser compatParser)
		{
			return "<%@ Register Tagprefix=\"SharePoint\" Namespace=\"Microsoft.SharePoint.WebControls\" Assembly=\"" + compatParser._WSS12AssemblyNameString + "\" %>";
		}

		// Token: 0x0600A302 RID: 41730 RVA: 0x0041E340 File Offset: 0x0041C540
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			return compatParser._pageContainsSharepointNamespace && null == compatParser.GetRegisterTagData("SharePoint");
		}
	}
}
