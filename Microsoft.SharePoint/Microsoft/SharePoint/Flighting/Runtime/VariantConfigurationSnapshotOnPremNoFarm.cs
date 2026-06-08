using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AC2 RID: 6850
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class VariantConfigurationSnapshotOnPremNoFarm : VariantConfigurationSnapshot
	{
		// Token: 0x060111C1 RID: 70081 RVA: 0x006A0AC8 File Offset: 0x0069ECC8
		internal VariantConfigurationSnapshotOnPremNoFarm()
		{
			ULS.SendTraceTag(18692001U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "Creating onprem nofarm snapshot");
			this.AssignedFlights = new Dictionary<string, SPAssignedFlight>(StringComparer.OrdinalIgnoreCase);
			base.GenerateClientSnippet();
		}

		// Token: 0x170053EC RID: 21484
		// (get) Token: 0x060111C2 RID: 70082 RVA: 0x006A0AFC File Offset: 0x0069ECFC
		internal override string SnippetForJavaScript
		{
			get
			{
				return this._snippetForJavaScript ?? string.Empty;
			}
		}

		// Token: 0x170053ED RID: 21485
		// (get) Token: 0x060111C3 RID: 70083 RVA: 0x006A0B0D File Offset: 0x0069ED0D
		internal override string ClientSnippet
		{
			get
			{
				return this._clientSnippet ?? string.Empty;
			}
		}

		// Token: 0x170053EE RID: 21486
		// (get) Token: 0x060111C4 RID: 70084 RVA: 0x006A0B1E File Offset: 0x0069ED1E
		internal override int[] ClientVector
		{
			get
			{
				return this._vector;
			}
		}

		// Token: 0x060111C5 RID: 70085 RVA: 0x006A0B26 File Offset: 0x0069ED26
		public override void AssignAllFlights()
		{
			ULS.SendTraceTag(18692002U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "OnPremNoFarm: AssignAllFlights");
		}

		// Token: 0x060111C6 RID: 70086 RVA: 0x006A0B40 File Offset: 0x0069ED40
		public override T GetExpFeature<T>(ExpFeatureId id, params KeyValuePair<string, string>[] extraContext)
		{
			string flightRingFromRegistry = FlightHelper.GetFlightRingFromRegistry();
			ULS.SendTraceTag(18692003U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Evaluating flight for ring {1}", new object[]
			{
				FlightHelper.GetCurrentAppDomain(),
				flightRingFromRegistry
			});
			bool flag = ExpFeaturesOnPrem.IsExpFeatureEnabled(id, flightRingFromRegistry);
			object obj = new SPExpFeatureOnPrem(id.FastToString(), flag);
			return obj as T;
		}
	}
}
