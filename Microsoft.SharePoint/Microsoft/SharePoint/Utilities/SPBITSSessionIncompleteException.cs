using System;
using System.Runtime.Serialization;
using System.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002012 RID: 8210
	[Serializable]
	internal class SPBITSSessionIncompleteException : SPException
	{
		// Token: 0x060143F7 RID: 82935 RVA: 0x007D5000 File Offset: 0x007D3200
		public SPBITSSessionIncompleteException()
			: base(SPResource.GetString("SPBITSSessionIncompleteExceptionMessage", new object[0]), -2130575135)
		{
		}

		// Token: 0x060143F8 RID: 82936 RVA: 0x007D501D File Offset: 0x007D321D
		protected SPBITSSessionIncompleteException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x060143F9 RID: 82937 RVA: 0x007D5027 File Offset: 0x007D3227
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
		}
	}
}
