using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001398 RID: 5016
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPDistributionGroupException : SPException
	{
		// Token: 0x0600C8FA RID: 51450 RVA: 0x00506AEF File Offset: 0x00504CEF
		public SPDistributionGroupException()
		{
		}

		// Token: 0x0600C8FB RID: 51451 RVA: 0x00506AF7 File Offset: 0x00504CF7
		public SPDistributionGroupException(string message)
			: base(message)
		{
		}

		// Token: 0x0600C8FC RID: 51452 RVA: 0x00506B00 File Offset: 0x00504D00
		public SPDistributionGroupException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600C8FD RID: 51453 RVA: 0x00506B0A File Offset: 0x00504D0A
		protected SPDistributionGroupException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}
	}
}
