using System;
using System.Globalization;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AB0 RID: 6832
	internal class SPAssignedFlight
	{
		// Token: 0x170053C4 RID: 21444
		// (get) Token: 0x0601110A RID: 69898 RVA: 0x0069BE0A File Offset: 0x0069A00A
		// (set) Token: 0x0601110B RID: 69899 RVA: 0x0069BE12 File Offset: 0x0069A012
		public string NumberLine { get; set; }

		// Token: 0x170053C5 RID: 21445
		// (get) Token: 0x0601110C RID: 69900 RVA: 0x0069BE1B File Offset: 0x0069A01B
		// (set) Token: 0x0601110D RID: 69901 RVA: 0x0069BE23 File Offset: 0x0069A023
		public string Name { get; set; }

		// Token: 0x170053C6 RID: 21446
		// (get) Token: 0x0601110E RID: 69902 RVA: 0x0069BE2C File Offset: 0x0069A02C
		// (set) Token: 0x0601110F RID: 69903 RVA: 0x0069BE34 File Offset: 0x0069A034
		public FlightStatus Status { get; set; }

		// Token: 0x06011110 RID: 69904 RVA: 0x0069BE3D File Offset: 0x0069A03D
		public SPAssignedFlight(string numberLine, string name, FlightStatus status)
		{
			this.NumberLine = numberLine;
			this.Name = name;
			this.Status = status;
		}

		// Token: 0x06011111 RID: 69905 RVA: 0x0069BE5C File Offset: 0x0069A05C
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Flight {0}: {1}:{2}", new object[]
			{
				this.Status.ToString(),
				this.NumberLine,
				this.Name
			});
		}
	}
}
