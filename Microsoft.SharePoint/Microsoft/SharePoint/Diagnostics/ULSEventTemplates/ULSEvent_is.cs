using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C77 RID: 11383
	internal sealed class ULSEvent_is : ULSEvent
	{
		// Token: 0x0601BA62 RID: 113250 RVA: 0x0096BEFD File Offset: 0x0096A0FD
		public ULSEvent_is(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA63 RID: 113251 RVA: 0x0096BF08 File Offset: 0x0096A108
		public void Send(int int0, string string1)
		{
			base.Send(new object[] { int0, string1 });
		}
	}
}
