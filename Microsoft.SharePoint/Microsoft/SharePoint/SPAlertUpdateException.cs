using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001256 RID: 4694
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPAlertUpdateException : Exception
	{
		// Token: 0x0600BA29 RID: 47657 RVA: 0x004B9E89 File Offset: 0x004B8089
		public SPAlertUpdateException()
		{
		}

		// Token: 0x0600BA2A RID: 47658 RVA: 0x004B9E91 File Offset: 0x004B8091
		public SPAlertUpdateException(string strMessage)
			: base(strMessage)
		{
		}

		// Token: 0x0600BA2B RID: 47659 RVA: 0x004B9E9A File Offset: 0x004B809A
		public SPAlertUpdateException(string strMessage, Exception innerEx)
			: base(strMessage, innerEx)
		{
		}

		// Token: 0x0600BA2C RID: 47660 RVA: 0x004B9EA4 File Offset: 0x004B80A4
		private SPAlertUpdateException(SerializationInfo si, StreamingContext sc)
			: base(si, sc)
		{
		}
	}
}
