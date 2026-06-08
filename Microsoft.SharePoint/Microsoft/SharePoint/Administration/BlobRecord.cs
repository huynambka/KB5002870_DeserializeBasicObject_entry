using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000704 RID: 1796
	internal class BlobRecord
	{
		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x060045E9 RID: 17897 RVA: 0x0022B190 File Offset: 0x00229390
		// (set) Token: 0x060045EA RID: 17898 RVA: 0x0022B198 File Offset: 0x00229398
		public Guid SiteId { get; private set; }

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x060045EB RID: 17899 RVA: 0x0022B1A1 File Offset: 0x002293A1
		// (set) Token: 0x060045EC RID: 17900 RVA: 0x0022B1A9 File Offset: 0x002293A9
		public Guid AbsId { get; private set; }

		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x060045ED RID: 17901 RVA: 0x0022B1B2 File Offset: 0x002293B2
		// (set) Token: 0x060045EE RID: 17902 RVA: 0x0022B1BA File Offset: 0x002293BA
		public string AbsLocatorId { get; private set; }

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x060045EF RID: 17903 RVA: 0x0022B1C3 File Offset: 0x002293C3
		// (set) Token: 0x060045F0 RID: 17904 RVA: 0x0022B1CB File Offset: 0x002293CB
		public int Size { get; private set; }

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x060045F1 RID: 17905 RVA: 0x0022B1D4 File Offset: 0x002293D4
		// (set) Token: 0x060045F2 RID: 17906 RVA: 0x0022B1DC File Offset: 0x002293DC
		public byte Partition { get; private set; }

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x060045F3 RID: 17907 RVA: 0x0022B1E5 File Offset: 0x002293E5
		// (set) Token: 0x060045F4 RID: 17908 RVA: 0x0022B1ED File Offset: 0x002293ED
		public DateTime RowCreatedDateUtc { get; private set; }

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x060045F5 RID: 17909 RVA: 0x0022B1F6 File Offset: 0x002293F6
		// (set) Token: 0x060045F6 RID: 17910 RVA: 0x0022B1FE File Offset: 0x002293FE
		public byte EvalProcessedState { get; private set; }

		// Token: 0x060045F7 RID: 17911 RVA: 0x0022B207 File Offset: 0x00229407
		public BlobRecord(Guid siteId, Guid absId, string absLocatorId, int size, byte partition, DateTime rowCreatedDateUtc, byte evalProcessedState)
		{
			this.SiteId = siteId;
			this.AbsId = absId;
			this.AbsLocatorId = absLocatorId;
			this.Size = size;
			this.Partition = partition;
			this.RowCreatedDateUtc = rowCreatedDateUtc;
			this.EvalProcessedState = evalProcessedState;
		}

		// Token: 0x060045F8 RID: 17912 RVA: 0x0022B244 File Offset: 0x00229444
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "[Blob, SiteId={0}, AbsId={1}, AbsLocatorId={2}, Size={3}, Partition={4}, RowCreatedDateUtc={5}, EvalProcessState={6}]", new object[] { this.SiteId, this.AbsId, this.AbsLocatorId, this.Size, this.Partition, this.RowCreatedDateUtc, this.EvalProcessedState });
		}
	}
}
