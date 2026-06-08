using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.CrossFarm
{
	// Token: 0x020006B5 RID: 1717
	[Guid("ABB88AF8-857C-4452-A278-C705791B7A92")]
	[DataContract]
	internal class AddCrossFarmMessageRequest
	{
		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x06004364 RID: 17252 RVA: 0x00215F7C File Offset: 0x0021417C
		// (set) Token: 0x06004365 RID: 17253 RVA: 0x00215F84 File Offset: 0x00214184
		[DataMember(EmitDefaultValue = false, Name = "messagePayloadBase64")]
		public string MessagePayloadBase64 { get; set; }
	}
}
