using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001228 RID: 4648
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSolutionResourceUsageRecord
	{
		// Token: 0x0600B855 RID: 47189 RVA: 0x004ACD20 File Offset: 0x004AAF20
		public SPSolutionResourceUsageRecord()
		{
			this.m_SiteId = Guid.Empty;
			this.m_SolutionId = Guid.Empty;
			this.m_ResourceId = Guid.Empty;
			this.m_StartTime = new DateTime(0L);
			this.m_EndTime = new DateTime(0L);
		}

		// Token: 0x0600B856 RID: 47190 RVA: 0x004ACD70 File Offset: 0x004AAF70
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SiteId = ");
			stringBuilder.Append(this.SiteId);
			stringBuilder.Append(", SolutionId = ");
			stringBuilder.Append(this.SolutionId);
			stringBuilder.Append(", ResourceId = ");
			stringBuilder.Append(this.ResourceId);
			SPUserCodeService local = SPUserCodeService.Local;
			if (local != null && local.ResourceMeasures != null)
			{
				SPResourceMeasure spresourceMeasure = local.ResourceMeasures[this.ResourceId];
				if (spresourceMeasure != null)
				{
					stringBuilder.Append(" (");
					stringBuilder.Append(spresourceMeasure.Name);
					stringBuilder.Append(")");
				}
			}
			stringBuilder.Append(", StartTime = ");
			stringBuilder.Append(this.StartTime);
			stringBuilder.Append(", EndTime = ");
			stringBuilder.Append(this.EndTime);
			stringBuilder.Append(", SampleCount = ");
			stringBuilder.Append(this.SampleCount);
			stringBuilder.Append(", ResourceUsage = ");
			stringBuilder.Append(this.ResourceUsage);
			return stringBuilder.ToString();
		}

		// Token: 0x17003734 RID: 14132
		// (get) Token: 0x0600B857 RID: 47191 RVA: 0x004ACEA8 File Offset: 0x004AB0A8
		// (set) Token: 0x0600B858 RID: 47192 RVA: 0x004ACEB0 File Offset: 0x004AB0B0
		public Guid SiteId
		{
			get
			{
				return this.m_SiteId;
			}
			set
			{
				this.m_SiteId = value;
			}
		}

		// Token: 0x17003735 RID: 14133
		// (get) Token: 0x0600B859 RID: 47193 RVA: 0x004ACEB9 File Offset: 0x004AB0B9
		// (set) Token: 0x0600B85A RID: 47194 RVA: 0x004ACEC1 File Offset: 0x004AB0C1
		public Guid SolutionId
		{
			get
			{
				return this.m_SolutionId;
			}
			set
			{
				this.m_SolutionId = value;
			}
		}

		// Token: 0x17003736 RID: 14134
		// (get) Token: 0x0600B85B RID: 47195 RVA: 0x004ACECA File Offset: 0x004AB0CA
		// (set) Token: 0x0600B85C RID: 47196 RVA: 0x004ACED2 File Offset: 0x004AB0D2
		public Guid ResourceId
		{
			get
			{
				return this.m_ResourceId;
			}
			set
			{
				this.m_ResourceId = value;
			}
		}

		// Token: 0x17003737 RID: 14135
		// (get) Token: 0x0600B85D RID: 47197 RVA: 0x004ACEDB File Offset: 0x004AB0DB
		// (set) Token: 0x0600B85E RID: 47198 RVA: 0x004ACEE3 File Offset: 0x004AB0E3
		public DateTime StartTime
		{
			get
			{
				return this.m_StartTime;
			}
			set
			{
				this.m_StartTime = value;
			}
		}

		// Token: 0x17003738 RID: 14136
		// (get) Token: 0x0600B85F RID: 47199 RVA: 0x004ACEEC File Offset: 0x004AB0EC
		// (set) Token: 0x0600B860 RID: 47200 RVA: 0x004ACEF4 File Offset: 0x004AB0F4
		public DateTime EndTime
		{
			get
			{
				return this.m_EndTime;
			}
			set
			{
				this.m_EndTime = value;
			}
		}

		// Token: 0x17003739 RID: 14137
		// (get) Token: 0x0600B861 RID: 47201 RVA: 0x004ACEFD File Offset: 0x004AB0FD
		// (set) Token: 0x0600B862 RID: 47202 RVA: 0x004ACF05 File Offset: 0x004AB105
		public int SampleCount
		{
			get
			{
				return this.m_SampleCount;
			}
			set
			{
				this.m_SampleCount = value;
			}
		}

		// Token: 0x1700373A RID: 14138
		// (get) Token: 0x0600B863 RID: 47203 RVA: 0x004ACF0E File Offset: 0x004AB10E
		// (set) Token: 0x0600B864 RID: 47204 RVA: 0x004ACF16 File Offset: 0x004AB116
		public double ResourceUsage
		{
			get
			{
				return this.m_ResourceUsage;
			}
			set
			{
				this.m_ResourceUsage = value;
			}
		}

		// Token: 0x04006D02 RID: 27906
		private Guid m_SiteId;

		// Token: 0x04006D03 RID: 27907
		private Guid m_SolutionId;

		// Token: 0x04006D04 RID: 27908
		private Guid m_ResourceId;

		// Token: 0x04006D05 RID: 27909
		private DateTime m_StartTime;

		// Token: 0x04006D06 RID: 27910
		private DateTime m_EndTime;

		// Token: 0x04006D07 RID: 27911
		private int m_SampleCount;

		// Token: 0x04006D08 RID: 27912
		private double m_ResourceUsage;
	}
}
