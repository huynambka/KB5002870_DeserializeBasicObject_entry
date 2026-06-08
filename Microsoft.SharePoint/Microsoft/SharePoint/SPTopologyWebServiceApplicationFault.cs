using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B83 RID: 2947
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTopologyWebServiceApplicationFault
	{
		// Token: 0x06007D38 RID: 32056 RVA: 0x00395048 File Offset: 0x00393248
		public SPTopologyWebServiceApplicationFault(string reason)
		{
			this.m_FaultReason = reason;
		}

		// Token: 0x17002472 RID: 9330
		// (get) Token: 0x06007D39 RID: 32057 RVA: 0x00395057 File Offset: 0x00393257
		// (set) Token: 0x06007D3A RID: 32058 RVA: 0x0039505F File Offset: 0x0039325F
		[DataMember]
		public string FaultReason
		{
			get
			{
				return this.m_FaultReason;
			}
			set
			{
				this.m_FaultReason = value;
			}
		}

		// Token: 0x04004669 RID: 18025
		private string m_FaultReason;
	}
}
