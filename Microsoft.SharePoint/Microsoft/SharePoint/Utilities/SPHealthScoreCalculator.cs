using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002052 RID: 8274
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPHealthScoreCalculator : SPAutoSerializingObject
	{
		// Token: 0x060145B8 RID: 83384
		public abstract int CalculateScore(double value);
	}
}
