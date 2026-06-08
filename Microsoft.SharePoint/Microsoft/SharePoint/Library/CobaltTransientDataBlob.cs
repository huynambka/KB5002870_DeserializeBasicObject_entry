using System;
using System.IO;

namespace Microsoft.SharePoint.Library
{
	// Token: 0x020010DD RID: 4317
	internal abstract class CobaltTransientDataBlob
	{
		// Token: 0x0600ADB7 RID: 44471
		internal abstract void SerializeBlob(Stream serializeTo);

		// Token: 0x0600ADB8 RID: 44472
		internal abstract void DeserializeBlob(Stream serializeFrom);

		// Token: 0x0600ADB9 RID: 44473 RVA: 0x0045D424 File Offset: 0x0045B624
		internal virtual void OnWriteBlob()
		{
		}

		// Token: 0x17003488 RID: 13448
		// (get) Token: 0x0600ADBA RID: 44474
		internal abstract Guid PartitionId { get; }
	}
}
