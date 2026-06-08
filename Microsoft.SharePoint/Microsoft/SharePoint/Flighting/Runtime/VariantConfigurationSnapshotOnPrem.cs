using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AC1 RID: 6849
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class VariantConfigurationSnapshotOnPrem : VariantConfigurationSnapshot
	{
		// Token: 0x060111BB RID: 70075 RVA: 0x006A09D8 File Offset: 0x0069EBD8
		internal VariantConfigurationSnapshotOnPrem()
		{
			ULS.SendTraceTag(6836514U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "Creating onprem snapshot");
			this.AssignedFlights = new Dictionary<string, SPAssignedFlight>(StringComparer.OrdinalIgnoreCase);
			base.GenerateClientSnippet();
		}

		// Token: 0x170053E9 RID: 21481
		// (get) Token: 0x060111BC RID: 70076 RVA: 0x006A0A0C File Offset: 0x0069EC0C
		internal override string SnippetForJavaScript
		{
			get
			{
				return this._snippetForJavaScript ?? string.Empty;
			}
		}

		// Token: 0x170053EA RID: 21482
		// (get) Token: 0x060111BD RID: 70077 RVA: 0x006A0A1D File Offset: 0x0069EC1D
		internal override string ClientSnippet
		{
			get
			{
				return this._clientSnippet ?? string.Empty;
			}
		}

		// Token: 0x170053EB RID: 21483
		// (get) Token: 0x060111BE RID: 70078 RVA: 0x006A0A2E File Offset: 0x0069EC2E
		internal override int[] ClientVector
		{
			get
			{
				return this._vector;
			}
		}

		// Token: 0x060111BF RID: 70079 RVA: 0x006A0A36 File Offset: 0x0069EC36
		public override void AssignAllFlights()
		{
			ULS.SendTraceTag(6836515U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "OnPrem: AssignAllFlights");
		}

		// Token: 0x060111C0 RID: 70080 RVA: 0x006A0A50 File Offset: 0x0069EC50
		public override T GetExpFeature<T>(ExpFeatureId id, params KeyValuePair<string, string>[] extraContext)
		{
			SPFlightRing local = SPFlightRing.Local;
			string text = ((local == null) ? string.Empty : local.FlightingRing);
			ULS.SendTraceTag(18692000U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Evaluating flight for ring {1}", new object[]
			{
				FlightHelper.GetCurrentAppDomain(),
				text
			});
			bool flag = ExpFeaturesOnPrem.IsExpFeatureEnabled(id, text);
			object obj = new SPExpFeatureOnPrem(id.FastToString(), flag);
			return obj as T;
		}
	}
}
