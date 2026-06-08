using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200103F RID: 4159
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPExternalApplicationRegistrationException : SPException
	{
		// Token: 0x0600A8CA RID: 43210 RVA: 0x00444880 File Offset: 0x00442A80
		public SPExternalApplicationRegistrationException(string message)
			: base(message)
		{
		}

		// Token: 0x0600A8CB RID: 43211 RVA: 0x00444889 File Offset: 0x00442A89
		private SPExternalApplicationRegistrationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
