using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C60 RID: 11360
	internal sealed class ULSEvent_ssssss : ULSEvent
	{
		// Token: 0x0601BA34 RID: 113204 RVA: 0x0096B645 File Offset: 0x00969845
		public ULSEvent_ssssss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA35 RID: 113205 RVA: 0x0096B650 File Offset: 0x00969850
		public void Send(string string0, string string1, string string2, string string3, string string4, string string5)
		{
			base.Send(new object[] { string0, string1, string2, string3, string4, string5 });
		}
	}
}
