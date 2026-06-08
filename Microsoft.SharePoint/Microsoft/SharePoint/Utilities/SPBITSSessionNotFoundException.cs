using System;
using System.Runtime.Serialization;
using System.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002010 RID: 8208
	[Serializable]
	internal class SPBITSSessionNotFoundException : SPException
	{
		// Token: 0x060143F1 RID: 82929 RVA: 0x007D4FB3 File Offset: 0x007D31B3
		public SPBITSSessionNotFoundException()
		{
		}

		// Token: 0x060143F2 RID: 82930 RVA: 0x007D4FBB File Offset: 0x007D31BB
		protected SPBITSSessionNotFoundException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x060143F3 RID: 82931 RVA: 0x007D4FC5 File Offset: 0x007D31C5
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
		}
	}
}
