using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C63 RID: 11363
	internal sealed class ULSEvent_ssssiii : ULSEvent
	{
		// Token: 0x0601BA3A RID: 113210 RVA: 0x0096B813 File Offset: 0x00969A13
		public ULSEvent_ssssiii(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA3B RID: 113211 RVA: 0x0096B81C File Offset: 0x00969A1C
		public void Send(string string0, string string1, string string2, string string3, int int4, int int5, int int6)
		{
			base.Send(new object[] { string0, string1, string2, string3, int4, int5, int6 });
		}
	}
}
