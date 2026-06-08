using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C64 RID: 11364
	internal sealed class ULSEvent_Dssiiiisssss : ULSEvent
	{
		// Token: 0x0601BA3C RID: 113212 RVA: 0x0096B866 File Offset: 0x00969A66
		public ULSEvent_Dssiiiisssss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA3D RID: 113213 RVA: 0x0096B870 File Offset: 0x00969A70
		public void Send(DateTime DateTime0, string string1, string string2, int int3, int int4, int int5, int int6, string string7, string string8, string string9, string string10, string string11)
		{
			base.Send(new object[]
			{
				DateTime0, string1, string2, int3, int4, int5, int6, string7, string8, string9,
				string10, string11
			});
		}
	}
}
