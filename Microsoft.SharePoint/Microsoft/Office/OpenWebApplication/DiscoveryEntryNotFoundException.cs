using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication
{
	// Token: 0x0200217C RID: 8572
	[Serializable]
	internal class DiscoveryEntryNotFoundException : Exception
	{
		// Token: 0x06014FE4 RID: 85988 RVA: 0x00816C2C File Offset: 0x00814E2C
		public DiscoveryEntryNotFoundException(string message)
			: base(message)
		{
		}

		// Token: 0x06014FE5 RID: 85989 RVA: 0x00816C35 File Offset: 0x00814E35
		protected DiscoveryEntryNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
