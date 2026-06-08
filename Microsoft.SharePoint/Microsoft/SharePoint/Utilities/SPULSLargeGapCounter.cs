using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020EF RID: 8431
	internal sealed class SPULSLargeGapCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
	{
		// Token: 0x170062FA RID: 25338
		// (get) Token: 0x06014ACE RID: 84686 RVA: 0x007FE0CF File Offset: 0x007FC2CF
		// (set) Token: 0x06014ACF RID: 84687 RVA: 0x007FE0D7 File Offset: 0x007FC2D7
		public string LargestGapStartTag
		{
			get
			{
				return this.m_LargestGapStartTag;
			}
			set
			{
				this.m_LargestGapStartTag = value;
			}
		}

		// Token: 0x170062FB RID: 25339
		// (get) Token: 0x06014AD0 RID: 84688 RVA: 0x007FE0E0 File Offset: 0x007FC2E0
		// (set) Token: 0x06014AD1 RID: 84689 RVA: 0x007FE0E8 File Offset: 0x007FC2E8
		public string LargestGapEndTag
		{
			get
			{
				return this.m_LargestGapEndTag;
			}
			set
			{
				this.m_LargestGapEndTag = value;
			}
		}

		// Token: 0x170062FC RID: 25340
		// (get) Token: 0x06014AD2 RID: 84690 RVA: 0x007FE0F1 File Offset: 0x007FC2F1
		// (set) Token: 0x06014AD3 RID: 84691 RVA: 0x007FE0F9 File Offset: 0x007FC2F9
		public long LargestGapTime
		{
			get
			{
				return this.m_LargestGapTimeinMS;
			}
			set
			{
				this.m_LargestGapTimeinMS = value;
			}
		}

		// Token: 0x06014AD4 RID: 84692 RVA: 0x007FE102 File Offset: 0x007FC302
		void IDisposable.Dispose()
		{
		}

		// Token: 0x170062FD RID: 25341
		// (get) Token: 0x06014AD5 RID: 84693 RVA: 0x007FE104 File Offset: 0x007FC304
		string ISPPerformanceMonitor.Name
		{
			get
			{
				return "ULS Large Gap";
			}
		}

		// Token: 0x170062FE RID: 25342
		// (get) Token: 0x06014AD6 RID: 84694 RVA: 0x007FE10B File Offset: 0x007FC30B
		string ISPPerformanceMonitor.Description
		{
			get
			{
				return "ULS Large Gap Counters";
			}
		}

		// Token: 0x170062FF RID: 25343
		// (get) Token: 0x06014AD7 RID: 84695 RVA: 0x007FE112 File Offset: 0x007FC312
		object ISPPerformanceMonitor.Value
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17006300 RID: 25344
		// (get) Token: 0x06014AD8 RID: 84696 RVA: 0x007FE115 File Offset: 0x007FC315
		bool ISPPerformanceMonitor.ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014AD9 RID: 84697 RVA: 0x007FE118 File Offset: 0x007FC318
		string ISPPerformanceMonitor.RenderValueForWeb()
		{
			return "";
		}

		// Token: 0x06014ADA RID: 84698 RVA: 0x007FE120 File Offset: 0x007FC320
		public void UpdateFromContext()
		{
			Tuple<uint, uint, long> longestGapFromContext = ULS.GetLongestGapFromContext();
			if (longestGapFromContext.Item1 != 0U)
			{
				this.m_LargestGapStartTag = TaggingUtilities.GetTagFromiTag(longestGapFromContext.Item1);
			}
			if (longestGapFromContext.Item2 != 0U)
			{
				this.m_LargestGapEndTag = TaggingUtilities.GetTagFromiTag(longestGapFromContext.Item2);
			}
			this.m_LargestGapTimeinMS = longestGapFromContext.Item3;
		}

		// Token: 0x0400D789 RID: 55177
		private string m_LargestGapStartTag;

		// Token: 0x0400D78A RID: 55178
		private string m_LargestGapEndTag;

		// Token: 0x0400D78B RID: 55179
		private long m_LargestGapTimeinMS;
	}
}
