using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001084 RID: 4228
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SPClientSideFrameworkException : SPMonitoredScopeException
	{
		// Token: 0x0600AAF6 RID: 43766 RVA: 0x0044C2D1 File Offset: 0x0044A4D1
		public SPClientSideFrameworkException(string exceptionData, SPClientSideFrameworkExceptionType exceptionType, bool isExpectedFailure = false)
			: base(isExpectedFailure, exceptionData, (int)exceptionType)
		{
		}

		// Token: 0x0600AAF7 RID: 43767 RVA: 0x0044C2DC File Offset: 0x0044A4DC
		public SPClientSideFrameworkException(string exceptionData, Exception innerEx, bool isExpectedFailure = false)
			: base(isExpectedFailure, exceptionData, innerEx)
		{
		}
	}
}
