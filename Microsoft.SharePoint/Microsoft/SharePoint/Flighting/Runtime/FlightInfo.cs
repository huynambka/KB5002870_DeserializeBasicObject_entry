using System;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AA9 RID: 6825
	internal class FlightInfo
	{
		// Token: 0x170053C0 RID: 21440
		// (get) Token: 0x060110C1 RID: 69825 RVA: 0x006997DC File Offset: 0x006979DC
		// (set) Token: 0x060110C2 RID: 69826 RVA: 0x006997E4 File Offset: 0x006979E4
		public string Name { get; private set; }

		// Token: 0x170053C1 RID: 21441
		// (get) Token: 0x060110C3 RID: 69827 RVA: 0x006997ED File Offset: 0x006979ED
		// (set) Token: 0x060110C4 RID: 69828 RVA: 0x006997F5 File Offset: 0x006979F5
		public string NumberLine { get; private set; }

		// Token: 0x170053C2 RID: 21442
		// (get) Token: 0x060110C5 RID: 69829 RVA: 0x006997FE File Offset: 0x006979FE
		// (set) Token: 0x060110C6 RID: 69830 RVA: 0x00699806 File Offset: 0x00697A06
		public FlightStatus Status { get; private set; }

		// Token: 0x060110C7 RID: 69831 RVA: 0x0069980F File Offset: 0x00697A0F
		public FlightInfo(string name, string numberLine, FlightStatus status)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new ArgumentException("name is null or white space");
			}
			this.Name = name;
			this.NumberLine = numberLine;
			this.Status = status;
		}
	}
}
