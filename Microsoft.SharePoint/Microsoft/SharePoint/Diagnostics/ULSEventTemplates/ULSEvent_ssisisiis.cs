using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C7F RID: 11391
	internal sealed class ULSEvent_ssisisiis : ULSEvent
	{
		// Token: 0x0601BA72 RID: 113266 RVA: 0x0096C0D0 File Offset: 0x0096A2D0
		public ULSEvent_ssisisiis(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA73 RID: 113267 RVA: 0x0096C0DC File Offset: 0x0096A2DC
		public void Send(string string0, string string1, int int2, string string3, int int4, string string5, int int6, int int7, string string8)
		{
			base.Send(new object[] { string0, string1, int2, string3, int4, string5, int6, int7, string8 });
		}
	}
}
