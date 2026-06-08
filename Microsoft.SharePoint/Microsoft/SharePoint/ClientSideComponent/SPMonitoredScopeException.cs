using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001083 RID: 4227
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal class SPMonitoredScopeException : SPException
	{
		// Token: 0x170033DE RID: 13278
		// (get) Token: 0x0600AAF0 RID: 43760 RVA: 0x0044C27F File Offset: 0x0044A47F
		// (set) Token: 0x0600AAF1 RID: 43761 RVA: 0x0044C287 File Offset: 0x0044A487
		public bool IsExpectedFailure { get; private set; }

		// Token: 0x0600AAF2 RID: 43762 RVA: 0x0044C290 File Offset: 0x0044A490
		public SPMonitoredScopeException(bool isExpectedFailure, string exceptionData, int errorCode)
			: base(exceptionData, errorCode)
		{
			this.IsExpectedFailure = isExpectedFailure;
		}

		// Token: 0x0600AAF3 RID: 43763 RVA: 0x0044C2A1 File Offset: 0x0044A4A1
		public SPMonitoredScopeException(bool isExpectedFailure, string exceptionData, Exception innerEx)
			: base(exceptionData, innerEx)
		{
			this.IsExpectedFailure = this.IsExpectedFailure;
		}

		// Token: 0x0600AAF4 RID: 43764 RVA: 0x0044C2B7 File Offset: 0x0044A4B7
		public SPMonitoredScopeException(bool isExpectedFailure, string exceptionData)
			: base(exceptionData)
		{
			this.IsExpectedFailure = isExpectedFailure;
		}

		// Token: 0x0600AAF5 RID: 43765 RVA: 0x0044C2C7 File Offset: 0x0044A4C7
		protected SPMonitoredScopeException(SerializationInfo si, StreamingContext sctx)
			: base(si, sctx)
		{
		}
	}
}
