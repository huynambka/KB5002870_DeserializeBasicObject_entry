using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020C1 RID: 8385
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPRequestThrottleClassifier : SPAutoSerializingObject
	{
		// Token: 0x1700628B RID: 25227
		// (get) Token: 0x06014957 RID: 84311
		public abstract SPRequestThrottleLevel ThrottleLevel { get; }

		// Token: 0x06014958 RID: 84312
		public abstract bool Match(HttpRequest request);
	}
}
