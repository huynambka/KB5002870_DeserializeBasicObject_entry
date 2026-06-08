using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C68 RID: 11368
	internal sealed class ULSEvent_sssiiisis : ULSEvent
	{
		// Token: 0x0601BA44 RID: 113220 RVA: 0x0096B9EB File Offset: 0x00969BEB
		public ULSEvent_sssiiisis(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA45 RID: 113221 RVA: 0x0096B9F4 File Offset: 0x00969BF4
		public void Send(string string0, string string1, string string2, int int3, int int4, int int5, string string6, int int7, string string8)
		{
			base.Send(new object[] { string0, string1, string2, int3, int4, int5, string6, int7, string8 });
		}
	}
}
