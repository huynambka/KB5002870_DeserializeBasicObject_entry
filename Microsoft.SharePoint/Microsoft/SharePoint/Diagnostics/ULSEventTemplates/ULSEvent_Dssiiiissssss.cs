using System;

namespace Microsoft.SharePoint.Diagnostics.ULSEventTemplates
{
	// Token: 0x02002C69 RID: 11369
	internal sealed class ULSEvent_Dssiiiissssss : ULSEvent
	{
		// Token: 0x0601BA46 RID: 113222 RVA: 0x0096BA4E File Offset: 0x00969C4E
		public ULSEvent_Dssiiiissssss(uint value)
			: base(value)
		{
		}

		// Token: 0x0601BA47 RID: 113223 RVA: 0x0096BA58 File Offset: 0x00969C58
		public void Send(DateTime DateTime0, string string1, string string2, int int3, int int4, int int5, int int6, string string7, string string8, string string9, string string10, string string11, string string12)
		{
			base.Send(new object[]
			{
				DateTime0, string1, string2, int3, int4, int5, int6, string7, string8, string9,
				string10, string11, string12
			});
		}
	}
}
