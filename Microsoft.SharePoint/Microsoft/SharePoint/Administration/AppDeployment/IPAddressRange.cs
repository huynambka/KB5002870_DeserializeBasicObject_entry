using System;
using System.Net;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D17 RID: 3351
	public class IPAddressRange
	{
		// Token: 0x06008F2D RID: 36653 RVA: 0x003E3390 File Offset: 0x003E1590
		public IPAddressRange(IPAddress startAddress, IPAddress endAddress)
		{
			this.StartIPAddress = startAddress;
			this.EndIPAddress = endAddress;
		}

		// Token: 0x17002ADC RID: 10972
		// (get) Token: 0x06008F2E RID: 36654 RVA: 0x003E33A6 File Offset: 0x003E15A6
		// (set) Token: 0x06008F2F RID: 36655 RVA: 0x003E33AE File Offset: 0x003E15AE
		public IPAddress StartIPAddress { get; set; }

		// Token: 0x17002ADD RID: 10973
		// (get) Token: 0x06008F30 RID: 36656 RVA: 0x003E33B7 File Offset: 0x003E15B7
		// (set) Token: 0x06008F31 RID: 36657 RVA: 0x003E33BF File Offset: 0x003E15BF
		public IPAddress EndIPAddress { get; set; }
	}
}
