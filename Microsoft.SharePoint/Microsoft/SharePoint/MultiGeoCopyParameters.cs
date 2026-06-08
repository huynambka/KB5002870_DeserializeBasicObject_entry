using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200165B RID: 5723
	[SubsetCallableType]
	[ClientCallableType(ServerTypeId = "{b9902d98-ef0e-4212-bfaa-0274917287d3}", ValueObject = true, Name = "MultiGeoCopyParameters")]
	[DataContract]
	public class MultiGeoCopyParameters
	{
		// Token: 0x170046F4 RID: 18164
		// (get) Token: 0x0600E876 RID: 59510 RVA: 0x005B1B42 File Offset: 0x005AFD42
		// (set) Token: 0x0600E877 RID: 59511 RVA: 0x005B1B4A File Offset: 0x005AFD4A
		[ClientCallable]
		[DataMember(Name = "jobId")]
		public Guid jobId { get; set; }

		// Token: 0x170046F5 RID: 18165
		// (get) Token: 0x0600E878 RID: 59512 RVA: 0x005B1B53 File Offset: 0x005AFD53
		// (set) Token: 0x0600E879 RID: 59513 RVA: 0x005B1B5B File Offset: 0x005AFD5B
		[DataMember(Name = "userId")]
		[ClientCallable]
		public int userId { get; set; }

		// Token: 0x170046F6 RID: 18166
		// (get) Token: 0x0600E87A RID: 59514 RVA: 0x005B1B64 File Offset: 0x005AFD64
		// (set) Token: 0x0600E87B RID: 59515 RVA: 0x005B1B6C File Offset: 0x005AFD6C
		[ClientCallable]
		[DataMember(Name = "binaryPayload")]
		public byte[] binaryPayload { get; set; }

		// Token: 0x0600E87C RID: 59516 RVA: 0x005B1B75 File Offset: 0x005AFD75
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		public MultiGeoCopyParameters()
		{
		}

		// Token: 0x0600E87D RID: 59517 RVA: 0x005B1B7D File Offset: 0x005AFD7D
		[ClientCallable]
		public MultiGeoCopyParameters(Guid jobId, byte[] binaryPayload, int userId)
		{
			this.jobId = jobId;
			this.binaryPayload = binaryPayload;
			this.userId = userId;
		}
	}
}
