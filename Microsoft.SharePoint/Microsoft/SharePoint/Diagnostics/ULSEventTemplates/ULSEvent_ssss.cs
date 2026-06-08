using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C61 RID: 11361
	internal sealed class ULSEvent_ssss : ULSEvent
	{
		// Token: 0x0601BA36 RID: 113206 RVA: 0x0096B686 File Offset: 0x00969886
		public ULSEvent_ssss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA37 RID: 113207 RVA: 0x0096B690 File Offset: 0x00969890
		public void Send(string string0, string string1, string string2, string string3)
		{
			base.Send(new object[] { string0, string1, string2, string3 });
		}
	}
}
