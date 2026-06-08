using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C6A RID: 11370
	internal sealed class ULSEvent_Dssssiiisis : ULSEvent
	{
		// Token: 0x0601BA48 RID: 113224 RVA: 0x0096BACF File Offset: 0x00969CCF
		public ULSEvent_Dssssiiisis(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA49 RID: 113225 RVA: 0x0096BAD8 File Offset: 0x00969CD8
		public void Send(DateTime DateTime0, string string1, string string2, string string3, string string4, int int5, int int6, int int7, string string8, int int9, string string10)
		{
			base.Send(new object[]
			{
				DateTime0, string1, string2, string3, string4, int5, int6, int7, string8, int9,
				string10
			});
		}
	}
}
