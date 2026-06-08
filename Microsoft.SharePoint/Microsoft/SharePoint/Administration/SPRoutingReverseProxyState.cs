using System;
using System.Diagnostics;
using System.Net;
using System.Web;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B10 RID: 2832
	internal class SPRoutingReverseProxyState
	{
		// Token: 0x17002376 RID: 9078
		// (get) Token: 0x060079B6 RID: 31158 RVA: 0x003832D5 File Offset: 0x003814D5
		// (set) Token: 0x060079B7 RID: 31159 RVA: 0x003832DD File Offset: 0x003814DD
		public SPRequestManagementSettings Settings { get; set; }

		// Token: 0x17002377 RID: 9079
		// (get) Token: 0x060079B8 RID: 31160 RVA: 0x003832E6 File Offset: 0x003814E6
		// (set) Token: 0x060079B9 RID: 31161 RVA: 0x003832EE File Offset: 0x003814EE
		public SPRoutingMachineInfo Machine { get; set; }

		// Token: 0x17002378 RID: 9080
		// (get) Token: 0x060079BA RID: 31162 RVA: 0x003832F7 File Offset: 0x003814F7
		// (set) Token: 0x060079BB RID: 31163 RVA: 0x003832FF File Offset: 0x003814FF
		public HttpContext Context { get; set; }

		// Token: 0x17002379 RID: 9081
		// (get) Token: 0x060079BC RID: 31164 RVA: 0x00383308 File Offset: 0x00381508
		// (set) Token: 0x060079BD RID: 31165 RVA: 0x00383310 File Offset: 0x00381510
		public string ConnectionId { get; set; }

		// Token: 0x1700237A RID: 9082
		// (get) Token: 0x060079BE RID: 31166 RVA: 0x00383319 File Offset: 0x00381519
		// (set) Token: 0x060079BF RID: 31167 RVA: 0x00383321 File Offset: 0x00381521
		public Stopwatch ProxyResponseDuration { get; set; }

		// Token: 0x1700237B RID: 9083
		// (get) Token: 0x060079C0 RID: 31168 RVA: 0x0038332A File Offset: 0x0038152A
		// (set) Token: 0x060079C1 RID: 31169 RVA: 0x00383332 File Offset: 0x00381532
		public Stopwatch ProxyUploadDuration { get; set; }

		// Token: 0x1700237C RID: 9084
		// (get) Token: 0x060079C2 RID: 31170 RVA: 0x0038333B File Offset: 0x0038153B
		// (set) Token: 0x060079C3 RID: 31171 RVA: 0x00383343 File Offset: 0x00381543
		public Stopwatch ProxyDownloadDuration { get; set; }

		// Token: 0x1700237D RID: 9085
		// (get) Token: 0x060079C4 RID: 31172 RVA: 0x0038334C File Offset: 0x0038154C
		// (set) Token: 0x060079C5 RID: 31173 RVA: 0x00383354 File Offset: 0x00381554
		public HttpWebRequest ProxyRequest { get; set; }

		// Token: 0x1700237E RID: 9086
		// (get) Token: 0x060079C6 RID: 31174 RVA: 0x0038335D File Offset: 0x0038155D
		// (set) Token: 0x060079C7 RID: 31175 RVA: 0x00383365 File Offset: 0x00381565
		public HttpWebResponse ProxyResponse { get; set; }

		// Token: 0x1700237F RID: 9087
		// (get) Token: 0x060079C8 RID: 31176 RVA: 0x0038336E File Offset: 0x0038156E
		// (set) Token: 0x060079C9 RID: 31177 RVA: 0x00383376 File Offset: 0x00381576
		public HttpWorkerRequest HttpWorkerRequest { get; set; }
	}
}
