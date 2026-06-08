using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003078 RID: 12408
	[Serializable]
	internal class SPDuplicateSchemaVersionException : SPUpgradeException
	{
		// Token: 0x0601E026 RID: 122918 RVA: 0x00A5FC52 File Offset: 0x00A5DE52
		public SPDuplicateSchemaVersionException()
		{
		}

		// Token: 0x0601E027 RID: 122919 RVA: 0x00A5FC5A File Offset: 0x00A5DE5A
		public SPDuplicateSchemaVersionException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0601E028 RID: 122920 RVA: 0x00A5FC63 File Offset: 0x00A5DE63
		public SPDuplicateSchemaVersionException(string msg, Exception rootCause)
			: base(msg, rootCause)
		{
		}

		// Token: 0x0601E029 RID: 122921 RVA: 0x00A5FC6D File Offset: 0x00A5DE6D
		protected SPDuplicateSchemaVersionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
