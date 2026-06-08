using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033C1 RID: 13249
	[Serializable]
	internal class ServiceUnavailableException : SyncException
	{
		// Token: 0x0601F023 RID: 127011 RVA: 0x00AAD1AB File Offset: 0x00AAB3AB
		internal ServiceUnavailableException()
			: base(503)
		{
		}

		// Token: 0x0601F024 RID: 127012 RVA: 0x00AAD1B8 File Offset: 0x00AAB3B8
		protected ServiceUnavailableException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
