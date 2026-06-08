using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000241 RID: 577
	internal sealed class SPActivityClient : ActivityForStore
	{
		// Token: 0x06001E02 RID: 7682 RVA: 0x001CC636 File Offset: 0x001CA836
		internal SPActivityClient(bool storeFlag)
		{
			this.StoreFlag = storeFlag;
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x001CC645 File Offset: 0x001CA845
		internal SPActivityClient(object activityValue, SPActivityType activityType)
			: this(true)
		{
			this.ActivityValue = activityValue;
			this.ActivityType = activityType;
			this.IsExternal = false;
		}

		// Token: 0x06001E04 RID: 7684 RVA: 0x001CC664 File Offset: 0x001CA864
		internal void SetExternalActivityProps(Guid deliveryId, string contentId, string externalTime, string navigationId)
		{
			base.DeliveryId = new Guid?(deliveryId);
			this.ContentId = contentId;
			this.NavigationId = navigationId;
			DateTimeOffset dateTimeOffset = DateTimeOffset.Parse(externalTime);
			if (dateTimeOffset.Offset.Equals(TimeSpan.Zero))
			{
				this.ExternalTime = new DateTime?(dateTimeOffset.UtcDateTime);
			}
			else if (dateTimeOffset.Offset.Equals(TimeZoneInfo.Local.GetUtcOffset(dateTimeOffset.DateTime)))
			{
				this.ExternalTime = new DateTime?(DateTime.SpecifyKind(dateTimeOffset.DateTime, DateTimeKind.Local));
			}
			else
			{
				this.ExternalTime = new DateTime?(dateTimeOffset.DateTime);
			}
			this.IsExternal = true;
		}

		// Token: 0x06001E05 RID: 7685 RVA: 0x001CC712 File Offset: 0x001CA912
		internal void SetExternalActivityProps(Guid deliveryId, string contentId, string navigationId, DateTime? externalTime)
		{
			base.DeliveryId = new Guid?(deliveryId);
			this.ContentId = contentId;
			this.NavigationId = navigationId;
			this.ExternalTime = externalTime;
			this.IsExternal = true;
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x001CC73D File Offset: 0x001CA93D
		// (set) Token: 0x06001E07 RID: 7687 RVA: 0x001CC745 File Offset: 0x001CA945
		internal string ContentId { get; set; }

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001E08 RID: 7688 RVA: 0x001CC74E File Offset: 0x001CA94E
		// (set) Token: 0x06001E09 RID: 7689 RVA: 0x001CC756 File Offset: 0x001CA956
		internal string NavigationId { get; set; }

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001E0A RID: 7690 RVA: 0x001CC75F File Offset: 0x001CA95F
		// (set) Token: 0x06001E0B RID: 7691 RVA: 0x001CC767 File Offset: 0x001CA967
		internal string ContentOrigin { get; set; }

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x001CC770 File Offset: 0x001CA970
		internal string SubType
		{
			get
			{
				return "None";
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001E0D RID: 7693 RVA: 0x001CC777 File Offset: 0x001CA977
		// (set) Token: 0x06001E0E RID: 7694 RVA: 0x001CC77F File Offset: 0x001CA97F
		internal DateTime? ExternalTime { get; set; }

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001E0F RID: 7695 RVA: 0x001CC788 File Offset: 0x001CA988
		// (set) Token: 0x06001E10 RID: 7696 RVA: 0x001CC790 File Offset: 0x001CA990
		internal bool StoreFlag { get; set; }

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001E11 RID: 7697 RVA: 0x001CC799 File Offset: 0x001CA999
		// (set) Token: 0x06001E12 RID: 7698 RVA: 0x001CC7A1 File Offset: 0x001CA9A1
		internal bool IsExternal { get; set; }

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001E13 RID: 7699 RVA: 0x001CC7AA File Offset: 0x001CA9AA
		// (set) Token: 0x06001E14 RID: 7700 RVA: 0x001CC7B2 File Offset: 0x001CA9B2
		internal SPActivityType ActivityType { get; set; }

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001E15 RID: 7701 RVA: 0x001CC7BB File Offset: 0x001CA9BB
		// (set) Token: 0x06001E16 RID: 7702 RVA: 0x001CC7C3 File Offset: 0x001CA9C3
		internal List<SPActivityType> ActivityTypes { get; set; }

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001E17 RID: 7703 RVA: 0x001CC7CC File Offset: 0x001CA9CC
		// (set) Token: 0x06001E18 RID: 7704 RVA: 0x001CC7D4 File Offset: 0x001CA9D4
		internal object ActivityValue { get; set; }

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001E19 RID: 7705 RVA: 0x001CC7DD File Offset: 0x001CA9DD
		// (set) Token: 0x06001E1A RID: 7706 RVA: 0x001CC7E5 File Offset: 0x001CA9E5
		internal int Int0 { get; set; }

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x001CC7EE File Offset: 0x001CA9EE
		// (set) Token: 0x06001E1C RID: 7708 RVA: 0x001CC7F6 File Offset: 0x001CA9F6
		internal string Text0 { get; set; }

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001E1D RID: 7709 RVA: 0x001CC7FF File Offset: 0x001CA9FF
		// (set) Token: 0x06001E1E RID: 7710 RVA: 0x001CC807 File Offset: 0x001CAA07
		internal string People { get; set; }

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001E1F RID: 7711 RVA: 0x001CC810 File Offset: 0x001CAA10
		// (set) Token: 0x06001E20 RID: 7712 RVA: 0x001CC818 File Offset: 0x001CAA18
		internal List<SPActivityUser> Audience { get; set; }

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001E21 RID: 7713 RVA: 0x001CC821 File Offset: 0x001CAA21
		// (set) Token: 0x06001E22 RID: 7714 RVA: 0x001CC829 File Offset: 0x001CAA29
		internal int? CommentId { get; set; }
	}
}
