using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C70 RID: 11376
	internal sealed class ULSEvent_sssssssssssss : ULSEvent
	{
		// Token: 0x0601BA54 RID: 113236 RVA: 0x0096BC90 File Offset: 0x00969E90
		public ULSEvent_sssssssssssss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA55 RID: 113237 RVA: 0x0096BC9C File Offset: 0x00969E9C
		public void Send(string string0, string string1, string string2, string string3, string string4, string string5, string string6, string string7, string string8, string string9, string string10, string string11, string string12)
		{
			base.Send(new object[]
			{
				string0, string1, string2, string3, string4, string5, string6, string7, string8, string9,
				string10, string11, string12
			});
		}
	}
}
