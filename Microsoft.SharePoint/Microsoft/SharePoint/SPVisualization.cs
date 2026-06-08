using System;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020016F8 RID: 5880
	[ClientCallableType(ServerTypeId = "E19FE976-FCF7-4E2B-A738-AE521F941767", ValueObject = true, IsBeta = true, Name = "Visualization")]
	internal class SPVisualization
	{
		// Token: 0x1700499F RID: 18847
		// (get) Token: 0x0600F03A RID: 61498 RVA: 0x005E215E File Offset: 0x005E035E
		// (set) Token: 0x0600F03B RID: 61499 RVA: 0x005E2166 File Offset: 0x005E0366
		[ClientCallable]
		public SPVisualizationType VisualizationType { get; set; }

		// Token: 0x170049A0 RID: 18848
		// (get) Token: 0x0600F03C RID: 61500 RVA: 0x005E216F File Offset: 0x005E036F
		// (set) Token: 0x0600F03D RID: 61501 RVA: 0x005E2177 File Offset: 0x005E0377
		[ClientCallable]
		public SPVisualizationAppInfo VisualizationAppInfo { get; set; }

		// Token: 0x170049A1 RID: 18849
		// (get) Token: 0x0600F03E RID: 61502 RVA: 0x005E2180 File Offset: 0x005E0380
		// (set) Token: 0x0600F03F RID: 61503 RVA: 0x005E2188 File Offset: 0x005E0388
		[ClientCallable]
		public SPVisualizationStyleSet SmallScreen { get; set; }

		// Token: 0x170049A2 RID: 18850
		// (get) Token: 0x0600F040 RID: 61504 RVA: 0x005E2191 File Offset: 0x005E0391
		// (set) Token: 0x0600F041 RID: 61505 RVA: 0x005E2199 File Offset: 0x005E0399
		[ClientCallable]
		public SPVisualizationStyleSet MediumScreen { get; set; }

		// Token: 0x170049A3 RID: 18851
		// (get) Token: 0x0600F042 RID: 61506 RVA: 0x005E21A2 File Offset: 0x005E03A2
		// (set) Token: 0x0600F043 RID: 61507 RVA: 0x005E21AA File Offset: 0x005E03AA
		[ClientCallable]
		public SPVisualizationStyleSet DefaultScreen { get; set; }

		// Token: 0x170049A4 RID: 18852
		// (get) Token: 0x0600F044 RID: 61508 RVA: 0x005E21B3 File Offset: 0x005E03B3
		// (set) Token: 0x0600F045 RID: 61509 RVA: 0x005E21BB File Offset: 0x005E03BB
		[ClientCallable]
		public SPVisualizationStyleSet DetailView { get; set; }

		// Token: 0x0600F046 RID: 61510 RVA: 0x005E21C4 File Offset: 0x005E03C4
		public override string ToString()
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Serialize(this);
		}

		// Token: 0x0600F047 RID: 61511 RVA: 0x005E21E0 File Offset: 0x005E03E0
		internal static SPVisualization FromString(string serialized)
		{
			if (serialized == null)
			{
				return null;
			}
			try
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				return javaScriptSerializer.Deserialize<SPVisualization>(serialized);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(17642240U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPVisualization.FromString: Invalid JSON. Should be serialized SPVisualization Instance: {0}", new object[] { ex.ToString() });
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(17642241U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPVisualization.FromString: Invalid metadata: {0}", new object[] { ex2.ToString() });
			}
			return null;
		}
	}
}
