using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033C0 RID: 13248
	[Serializable]
	internal class ScopeDoesNotExistException : SyncException
	{
		// Token: 0x0601F021 RID: 127009 RVA: 0x00AAD194 File Offset: 0x00AAB394
		internal ScopeDoesNotExistException()
			: base(4023)
		{
		}

		// Token: 0x0601F022 RID: 127010 RVA: 0x00AAD1A1 File Offset: 0x00AAB3A1
		protected ScopeDoesNotExistException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
