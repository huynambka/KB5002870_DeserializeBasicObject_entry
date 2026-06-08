using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E70 RID: 7792
	[DataContract]
	[Guid("cc9ff245-4acd-4d6f-ba7b-df698d8d6327")]
	internal class ValidateSameUserEmailsResponse
	{
		// Token: 0x17005D2B RID: 23851
		// (get) Token: 0x060133C4 RID: 78788 RVA: 0x0076378A File Offset: 0x0076198A
		// (set) Token: 0x060133C5 RID: 78789 RVA: 0x00763792 File Offset: 0x00761992
		[DataMember(Name = "value")]
		public bool Result { get; set; }
	}
}
