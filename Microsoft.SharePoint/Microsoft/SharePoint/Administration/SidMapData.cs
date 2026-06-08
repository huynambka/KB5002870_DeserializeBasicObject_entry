using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DCC RID: 7628
	internal class SidMapData
	{
		// Token: 0x06012DB4 RID: 77236 RVA: 0x00740424 File Offset: 0x0073E624
		public SidMapData(SecurityIdentifier source, Guid target, Guid subscriptionId)
		{
			if (null == source)
			{
				ULS.SendTraceTag(20754561U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected null in source SecurityIdentifier.");
				throw new ArgumentNullException("source");
			}
			if (Guid.Empty == target)
			{
				ULS.SendTraceTag(20754562U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected empty target.");
				throw new ArgumentException(null, "target");
			}
			if (Guid.Empty == subscriptionId)
			{
				ULS.SendTraceTag(20754563U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected empty subscription ID.");
				throw new ArgumentException(null, "subscriptionId");
			}
			this.m_source = source;
			this.m_target = target;
			this.m_subscriptionId = subscriptionId;
		}

		// Token: 0x06012DB5 RID: 77237 RVA: 0x007404D4 File Offset: 0x0073E6D4
		public SidMapData(SecurityIdentifier source, SecurityIdentifier targetSID, Guid target, Guid subscriptionId)
			: this(source, target, subscriptionId)
		{
			if (null == targetSID)
			{
				ULS.SendTraceTag(20754564U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected null in targetSID SecurityIdentifier.");
				throw new ArgumentNullException("targetSID");
			}
			this.m_targetSID = targetSID;
		}

		// Token: 0x17005B03 RID: 23299
		// (get) Token: 0x06012DB6 RID: 77238 RVA: 0x00740511 File Offset: 0x0073E711
		public SecurityIdentifier source
		{
			get
			{
				return this.m_source;
			}
		}

		// Token: 0x17005B04 RID: 23300
		// (get) Token: 0x06012DB7 RID: 77239 RVA: 0x00740519 File Offset: 0x0073E719
		public SecurityIdentifier targetSID
		{
			get
			{
				return this.m_targetSID;
			}
		}

		// Token: 0x17005B05 RID: 23301
		// (get) Token: 0x06012DB8 RID: 77240 RVA: 0x00740521 File Offset: 0x0073E721
		public Guid target
		{
			get
			{
				return this.m_target;
			}
		}

		// Token: 0x17005B06 RID: 23302
		// (get) Token: 0x06012DB9 RID: 77241 RVA: 0x00740529 File Offset: 0x0073E729
		public Guid subscriptionId
		{
			get
			{
				return this.m_subscriptionId;
			}
		}

		// Token: 0x0400C5E9 RID: 50665
		private SecurityIdentifier m_source;

		// Token: 0x0400C5EA RID: 50666
		private SecurityIdentifier m_targetSID;

		// Token: 0x0400C5EB RID: 50667
		private Guid m_target;

		// Token: 0x0400C5EC RID: 50668
		private Guid m_subscriptionId;
	}
}
