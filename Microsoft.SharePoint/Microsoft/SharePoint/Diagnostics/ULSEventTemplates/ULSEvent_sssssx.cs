using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C7A RID: 11386
	internal sealed class ULSEvent_sssssx : ULSEvent
	{
		// Token: 0x0601BA68 RID: 113256 RVA: 0x0096BFB4 File Offset: 0x0096A1B4
		public ULSEvent_sssssx(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA69 RID: 113257 RVA: 0x0096BFC0 File Offset: 0x0096A1C0
		public void Send(string string0, string string1, string string2, string string3, string string4, int int5)
		{
			base.Send(new object[] { string0, string1, string2, string3, string4, int5 });
		}
	}
}
