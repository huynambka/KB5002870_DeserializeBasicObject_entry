using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.CrossFarm
{
	// Token: 0x020006B6 RID: 1718
	[Guid("9F3B3B6A-9043-4F97-B7C9-E557567B8D5F")]
	[DataContract]
	internal class AddCrossFarmMessageResponse
	{
		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x06004367 RID: 17255 RVA: 0x00215F95 File Offset: 0x00214195
		// (set) Token: 0x06004368 RID: 17256 RVA: 0x00215F9D File Offset: 0x0021419D
		[DataMember(Name = "value")]
		public bool Result { get; set; }
	}
}
