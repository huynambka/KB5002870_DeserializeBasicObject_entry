using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001ABF RID: 6847
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class VariantConfigurationSnapshot
	{
		// Token: 0x170053E3 RID: 21475
		// (get) Token: 0x060111A0 RID: 70048
		internal abstract string SnippetForJavaScript { get; }

		// Token: 0x170053E4 RID: 21476
		// (get) Token: 0x060111A1 RID: 70049
		internal abstract string ClientSnippet { get; }

		// Token: 0x170053E5 RID: 21477
		// (get) Token: 0x060111A2 RID: 70050
		internal abstract int[] ClientVector { get; }

		// Token: 0x060111A3 RID: 70051
		public abstract T GetExpFeature<T>(ExpFeatureId id, params KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature;

		// Token: 0x060111A4 RID: 70052
		public abstract void AssignAllFlights();

		// Token: 0x060111A5 RID: 70053 RVA: 0x0069F94C File Offset: 0x0069DB4C
		protected void GenerateClientSnippet()
		{
			TraceSeverity traceSeverity = ((!SPKillSwitch.IsActivated(VariantConfigurationSnapshot.s_clientFeaturesKillSwitch, "7/20/2017", "bump monitored scope severity")) ? TraceSeverity.High : TraceSeverity.Verbose);
			using (new SPMonitoredScope("Flighting: Processing client features", traceSeverity, new ISPScopedPerformanceMonitor[0]))
			{
				int num = ExpFeaturesLoader.MaxClientFeatureId + 1;
				BitArray bitArray = new BitArray(num);
				bool flag = false;
				for (int i = 0; i < ExpFeaturesLoader.ExpFeatureClientNames.Count; i++)
				{
					int value = ExpFeaturesLoader.ExpFeatureClientNames[i].Value;
					IExpFeatureClient expFeature = this.GetExpFeature<IExpFeatureClient>((ExpFeatureId)value, new KeyValuePair<string, string>[0]);
					if (expFeature != null && expFeature.Enabled)
					{
						flag = true;
						bitArray[value] = true;
					}
				}
				if (flag)
				{
					this._vector = new int[(num + 31) / 32];
					bitArray.CopyTo(this._vector, 0);
					JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
					this._clientSnippet = javaScriptSerializer.Serialize(this._vector);
					if (!string.IsNullOrEmpty(this._clientSnippet))
					{
						this._snippetForJavaScript = string.Format(CultureInfo.InvariantCulture, "Flighting.ExpFeatures = {0};", new object[] { this._clientSnippet });
					}
				}
				ULS.SendTraceTag(6403284U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Client Snippet is: {0}", new object[] { this._clientSnippet });
			}
		}

		// Token: 0x0400AF2F RID: 44847
		internal IDictionary<string, SPAssignedFlight> AssignedFlights;

		// Token: 0x0400AF30 RID: 44848
		protected string _snippetForJavaScript;

		// Token: 0x0400AF31 RID: 44849
		protected string _clientSnippet;

		// Token: 0x0400AF32 RID: 44850
		protected int[] _vector;

		// Token: 0x0400AF33 RID: 44851
		private static readonly Guid s_clientFeaturesKillSwitch = new Guid("5DB619C6-4699-4E5D-BED8-123EFA5A2D2F");
	}
}
