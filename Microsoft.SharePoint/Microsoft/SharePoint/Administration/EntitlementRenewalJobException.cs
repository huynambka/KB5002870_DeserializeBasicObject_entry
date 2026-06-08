using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200092B RID: 2347
	[Serializable]
	internal class EntitlementRenewalJobException : SPException
	{
		// Token: 0x0600619F RID: 24991 RVA: 0x002E1978 File Offset: 0x002DFB78
		internal EntitlementRenewalJobException(string strMessage)
			: base(strMessage)
		{
		}

		// Token: 0x060061A0 RID: 24992 RVA: 0x002E1981 File Offset: 0x002DFB81
		internal EntitlementRenewalJobException(string strMessage, int errorCode)
			: base(strMessage, errorCode)
		{
		}

		// Token: 0x060061A1 RID: 24993 RVA: 0x002E198B File Offset: 0x002DFB8B
		protected EntitlementRenewalJobException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
