using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C86 RID: 11398
	internal sealed class ULSEvent_sxss : ULSEvent
	{
		// Token: 0x0601BA80 RID: 113280 RVA: 0x0096C2AC File Offset: 0x0096A4AC
		public ULSEvent_sxss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA81 RID: 113281 RVA: 0x0096C2B8 File Offset: 0x0096A4B8
		public void Send(string string0, int int1, string string2, string string3)
		{
			base.Send(new object[] { string0, int1, string2, string3 });
		}
	}
}
