using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024FC RID: 9468
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPWorkflowFilter
	{
		// Token: 0x060172FD RID: 94973 RVA: 0x008D8785 File Offset: 0x008D6985
		public SPWorkflowFilter()
		{
		}

		// Token: 0x060172FE RID: 94974 RVA: 0x008D8798 File Offset: 0x008D6998
		public SPWorkflowFilter(SPWorkflowAssignedToFilter filterAssignedTo)
		{
			this.m_filterAssignedTo = filterAssignedTo;
		}

		// Token: 0x060172FF RID: 94975 RVA: 0x008D87B2 File Offset: 0x008D69B2
		public SPWorkflowFilter(SPWorkflowState inclusiveFilterStates, SPWorkflowState exclusiveFilterStates)
		{
			this.m_inclusiveFilterStates = inclusiveFilterStates;
			this.m_exclusiveFilterStates = exclusiveFilterStates;
		}

		// Token: 0x06017300 RID: 94976 RVA: 0x008D87D3 File Offset: 0x008D69D3
		public SPWorkflowFilter(SPWorkflowState inclusiveFilterStates, SPWorkflowState exclusiveFilterStates, SPWorkflowAssignedToFilter filterAssignedTo)
		{
			this.m_filterAssignedTo = filterAssignedTo;
			this.m_inclusiveFilterStates = inclusiveFilterStates;
			this.m_exclusiveFilterStates = exclusiveFilterStates;
		}

		// Token: 0x17006EEE RID: 28398
		// (get) Token: 0x06017301 RID: 94977 RVA: 0x008D87FB File Offset: 0x008D69FB
		// (set) Token: 0x06017302 RID: 94978 RVA: 0x008D8803 File Offset: 0x008D6A03
		public SPWorkflowAssignedToFilter AssignedTo
		{
			get
			{
				return this.m_filterAssignedTo;
			}
			set
			{
				this.m_filterAssignedTo = value;
			}
		}

		// Token: 0x17006EEF RID: 28399
		// (get) Token: 0x06017303 RID: 94979 RVA: 0x008D880C File Offset: 0x008D6A0C
		// (set) Token: 0x06017304 RID: 94980 RVA: 0x008D8814 File Offset: 0x008D6A14
		public SPWorkflowState InclusiveFilterStates
		{
			get
			{
				return this.m_inclusiveFilterStates;
			}
			set
			{
				this.m_inclusiveFilterStates = value;
			}
		}

		// Token: 0x17006EF0 RID: 28400
		// (get) Token: 0x06017305 RID: 94981 RVA: 0x008D881D File Offset: 0x008D6A1D
		// (set) Token: 0x06017306 RID: 94982 RVA: 0x008D8825 File Offset: 0x008D6A25
		public SPWorkflowState ExclusiveFilterStates
		{
			get
			{
				return this.m_exclusiveFilterStates;
			}
			set
			{
				this.m_exclusiveFilterStates = value;
			}
		}

		// Token: 0x0400F046 RID: 61510
		private SPWorkflowAssignedToFilter m_filterAssignedTo;

		// Token: 0x0400F047 RID: 61511
		private SPWorkflowState m_inclusiveFilterStates = SPWorkflowState.All;

		// Token: 0x0400F048 RID: 61512
		private SPWorkflowState m_exclusiveFilterStates;
	}
}
