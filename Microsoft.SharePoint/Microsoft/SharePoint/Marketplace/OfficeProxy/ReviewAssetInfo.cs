using System;
using System.Globalization;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CC7 RID: 7367
	internal class ReviewAssetInfo : AssetInfo
	{
		// Token: 0x170058C5 RID: 22725
		// (get) Token: 0x0601241A RID: 74778 RVA: 0x00702D98 File Offset: 0x00700F98
		// (set) Token: 0x0601241B RID: 74779 RVA: 0x00702DA0 File Offset: 0x00700FA0
		public Guid ReviewId { get; set; }

		// Token: 0x170058C6 RID: 22726
		// (get) Token: 0x0601241C RID: 74780 RVA: 0x00702DA9 File Offset: 0x00700FA9
		// (set) Token: 0x0601241D RID: 74781 RVA: 0x00702DB1 File Offset: 0x00700FB1
		public int Rating { get; set; }

		// Token: 0x170058C7 RID: 22727
		// (get) Token: 0x0601241E RID: 74782 RVA: 0x00702DBA File Offset: 0x00700FBA
		// (set) Token: 0x0601241F RID: 74783 RVA: 0x00702DC2 File Offset: 0x00700FC2
		public int HelpfulVotes { get; set; }

		// Token: 0x170058C8 RID: 22728
		// (get) Token: 0x06012420 RID: 74784 RVA: 0x00702DCB File Offset: 0x00700FCB
		// (set) Token: 0x06012421 RID: 74785 RVA: 0x00702DD3 File Offset: 0x00700FD3
		public int UnhelpfulVotes { get; set; }

		// Token: 0x170058C9 RID: 22729
		// (get) Token: 0x06012422 RID: 74786 RVA: 0x00702DDC File Offset: 0x00700FDC
		// (set) Token: 0x06012423 RID: 74787 RVA: 0x00702DE4 File Offset: 0x00700FE4
		public string Body { get; set; }

		// Token: 0x170058CA RID: 22730
		// (get) Token: 0x06012424 RID: 74788 RVA: 0x00702DED File Offset: 0x00700FED
		// (set) Token: 0x06012425 RID: 74789 RVA: 0x00702DF5 File Offset: 0x00700FF5
		public DateTime ReviewDate { get; set; }

		// Token: 0x170058CB RID: 22731
		// (get) Token: 0x06012426 RID: 74790 RVA: 0x00702DFE File Offset: 0x00700FFE
		// (set) Token: 0x06012427 RID: 74791 RVA: 0x00702E06 File Offset: 0x00701006
		public string Reviewer { get; set; }

		// Token: 0x06012428 RID: 74792 RVA: 0x00702E0F File Offset: 0x0070100F
		public ReviewAssetInfo()
		{
		}

		// Token: 0x06012429 RID: 74793 RVA: 0x00702E18 File Offset: 0x00701018
		public ReviewAssetInfo(XElement element)
			: base(element)
		{
			int num = 0;
			DateTime minValue = DateTime.MinValue;
			Guid empty = Guid.Empty;
			string text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "id");
			this.ReviewId = (Guid.TryParse(text, out empty) ? empty : Guid.Empty);
			text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "rating");
			this.Rating = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num) ? num : 0);
			text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "votesh");
			this.HelpfulVotes = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num) ? num : 0);
			text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "votesu");
			this.UnhelpfulVotes = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num) ? num : 0);
			text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "date");
			this.ReviewDate = (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out minValue) ? minValue : DateTime.MinValue);
			this.Body = (string)element.Attribute(OfficeProxy.OfficeNamespace + "body");
			this.Reviewer = (string)element.Attribute(OfficeProxy.OfficeNamespace + "name");
		}
	}
}
