using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000205 RID: 517
	[ClientCallableType(ServerTypeId = "4B113A1C-620E-491A-8DFB-882B22516AC1", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[DataContract]
	internal sealed class ActivityClientIdentity
	{
		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06001C57 RID: 7255 RVA: 0x001C575E File Offset: 0x001C395E
		// (set) Token: 0x06001C58 RID: 7256 RVA: 0x001C5766 File Offset: 0x001C3966
		[DataMember]
		[ClientCallableProperty(Name = "email")]
		public string Email { get; set; }

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06001C59 RID: 7257 RVA: 0x001C576F File Offset: 0x001C396F
		// (set) Token: 0x06001C5A RID: 7258 RVA: 0x001C5777 File Offset: 0x001C3977
		[DataMember]
		[ClientCallableProperty(Name = "name")]
		public string Name { get; set; }

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06001C5B RID: 7259 RVA: 0x001C5780 File Offset: 0x001C3980
		// (set) Token: 0x06001C5C RID: 7260 RVA: 0x001C5788 File Offset: 0x001C3988
		[DataMember]
		[ClientCallableProperty(Name = "provider")]
		public string Provider { get; set; }

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06001C5D RID: 7261 RVA: 0x001C5791 File Offset: 0x001C3991
		// (set) Token: 0x06001C5E RID: 7262 RVA: 0x001C5799 File Offset: 0x001C3999
		[ClientCallableProperty(Name = "id")]
		[DataMember]
		public string ObjectId { get; set; }
	}
}
