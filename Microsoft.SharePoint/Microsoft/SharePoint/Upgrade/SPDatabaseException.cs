using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003077 RID: 12407
	[Serializable]
	internal class SPDatabaseException : SPUpgradeException
	{
		// Token: 0x0601E022 RID: 122914 RVA: 0x00A5FC2D File Offset: 0x00A5DE2D
		public SPDatabaseException()
		{
		}

		// Token: 0x0601E023 RID: 122915 RVA: 0x00A5FC35 File Offset: 0x00A5DE35
		public SPDatabaseException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0601E024 RID: 122916 RVA: 0x00A5FC3E File Offset: 0x00A5DE3E
		public SPDatabaseException(string msg, Exception rootCause)
			: base(msg, rootCause)
		{
		}

		// Token: 0x0601E025 RID: 122917 RVA: 0x00A5FC48 File Offset: 0x00A5DE48
		protected SPDatabaseException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
