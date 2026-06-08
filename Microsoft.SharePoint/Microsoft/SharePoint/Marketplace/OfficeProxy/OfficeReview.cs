using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CDC RID: 7388
	internal class OfficeReview : SPStorefrontData
	{
		// Token: 0x170058ED RID: 22765
		// (get) Token: 0x060124B5 RID: 74933 RVA: 0x00706A9B File Offset: 0x00704C9B
		// (set) Token: 0x060124B6 RID: 74934 RVA: 0x00706AAD File Offset: 0x00704CAD
		public string Title
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Title"));
			}
			set
			{
				base.SetPropertyValue("Title", value);
			}
		}

		// Token: 0x170058EE RID: 22766
		// (get) Token: 0x060124B7 RID: 74935 RVA: 0x00706ABB File Offset: 0x00704CBB
		// (set) Token: 0x060124B8 RID: 74936 RVA: 0x00706ACD File Offset: 0x00704CCD
		public int Rating
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNull(base.GetPropertyValue("Rating"));
			}
			set
			{
				base.SetPropertyValue("Rating", value);
			}
		}

		// Token: 0x170058EF RID: 22767
		// (get) Token: 0x060124B9 RID: 74937 RVA: 0x00706AE0 File Offset: 0x00704CE0
		// (set) Token: 0x060124BA RID: 74938 RVA: 0x00706AF2 File Offset: 0x00704CF2
		public string Body
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Body"));
			}
			set
			{
				base.SetPropertyValue("Body", value);
			}
		}

		// Token: 0x170058F0 RID: 22768
		// (get) Token: 0x060124BB RID: 74939 RVA: 0x00706B00 File Offset: 0x00704D00
		// (set) Token: 0x060124BC RID: 74940 RVA: 0x00706B12 File Offset: 0x00704D12
		public string Date
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Date"));
			}
			set
			{
				base.SetPropertyValue("Date", value);
			}
		}

		// Token: 0x170058F1 RID: 22769
		// (get) Token: 0x060124BD RID: 74941 RVA: 0x00706B20 File Offset: 0x00704D20
		// (set) Token: 0x060124BE RID: 74942 RVA: 0x00706B32 File Offset: 0x00704D32
		public string Reviewer
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Reviewer"));
			}
			set
			{
				base.SetPropertyValue("Reviewer", value);
			}
		}

		// Token: 0x060124BF RID: 74943 RVA: 0x00706B40 File Offset: 0x00704D40
		public OfficeReview(Dictionary<string, object> appProperties)
			: base(appProperties)
		{
		}

		// Token: 0x060124C0 RID: 74944 RVA: 0x00706B49 File Offset: 0x00704D49
		public OfficeReview()
		{
		}

		// Token: 0x060124C1 RID: 74945 RVA: 0x00706B54 File Offset: 0x00704D54
		public static OfficeReview Create(ReviewAssetInfo asset)
		{
			return new OfficeReview(new Dictionary<string, object>())
			{
				Title = asset.Title,
				Body = asset.Body,
				Rating = asset.Rating,
				Reviewer = asset.Reviewer,
				Date = SPUtility.FormatDate(SPContext.Current.Web, asset.ReviewDate, SPDateFormat.DateOnly)
			};
		}
	}
}
