using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001223 RID: 4643
	[Guid("17C48889-4B9C-4D84-B76E-13019B1814CA")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSolutionResourceUsageAggregatorCount : SPSolutionResourceUsageAggregator
	{
		// Token: 0x0600B843 RID: 47171 RVA: 0x004AC984 File Offset: 0x004AAB84
		public SPSolutionResourceUsageAggregatorCount()
		{
			this.m_AggregatedRecord = new SPSolutionResourceUsageRecord();
		}

		// Token: 0x17003732 RID: 14130
		// (get) Token: 0x0600B844 RID: 47172 RVA: 0x004AC997 File Offset: 0x004AAB97
		public int RecordCount
		{
			get
			{
				return this.m_RecordCount;
			}
		}

		// Token: 0x17003733 RID: 14131
		// (get) Token: 0x0600B845 RID: 47173 RVA: 0x004AC99F File Offset: 0x004AAB9F
		// (set) Token: 0x0600B846 RID: 47174 RVA: 0x004AC9A7 File Offset: 0x004AABA7
		protected SPSolutionResourceUsageRecord AggregatedRecord
		{
			get
			{
				return this.m_AggregatedRecord;
			}
			set
			{
				this.m_AggregatedRecord = value;
			}
		}

		// Token: 0x0600B847 RID: 47175 RVA: 0x004AC9B0 File Offset: 0x004AABB0
		public override void AggregateRecord(SPSolutionResourceUsageRecord record)
		{
			if (record == null)
			{
				throw new ArgumentNullException("record");
			}
			if (this.m_RecordCount == 0)
			{
				this.AggregatedRecord = record;
			}
			else
			{
				this.AggregatedRecord.SampleCount = this.AggregatedRecord.SampleCount + record.SampleCount;
			}
			this.m_RecordCount++;
		}

		// Token: 0x0600B848 RID: 47176 RVA: 0x004ACA07 File Offset: 0x004AAC07
		public override SPSolutionResourceUsageRecord GetAggregatedRecord()
		{
			return this.AggregatedRecord;
		}

		// Token: 0x04006CFF RID: 27903
		private SPSolutionResourceUsageRecord m_AggregatedRecord;

		// Token: 0x04006D00 RID: 27904
		private int m_RecordCount;
	}
}
