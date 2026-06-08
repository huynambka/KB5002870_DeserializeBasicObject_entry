using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001018 RID: 4120
	internal sealed class SPSuspendedFeaturesHttpHeader
	{
		// Token: 0x170032A5 RID: 12965
		// (get) Token: 0x0600A6C9 RID: 42697 RVA: 0x0043AA18 File Offset: 0x00438C18
		// (set) Token: 0x0600A6CA RID: 42698 RVA: 0x0043AA1F File Offset: 0x00438C1F
		public static SPSuspendedFeaturesHttpHeader Single
		{
			get
			{
				return SPSuspendedFeaturesHttpHeader._single;
			}
			private set
			{
				SPSuspendedFeaturesHttpHeader._single = value;
			}
		}

		// Token: 0x170032A6 RID: 12966
		// (get) Token: 0x0600A6CB RID: 42699 RVA: 0x0043AA27 File Offset: 0x00438C27
		// (set) Token: 0x0600A6CC RID: 42700 RVA: 0x0043AA2F File Offset: 0x00438C2F
		private List<SPSuspendedFeaturesHttpHeader.FeatureItem> Features
		{
			get
			{
				return this._features;
			}
			set
			{
				this._features = value;
			}
		}

		// Token: 0x0600A6CD RID: 42701 RVA: 0x0043AA38 File Offset: 0x00438C38
		private SPSuspendedFeaturesHttpHeader()
		{
		}

		// Token: 0x0600A6CE RID: 42702 RVA: 0x0043AA4C File Offset: 0x00438C4C
		private static SPSuspendedFeaturesHttpHeader CreateSingle()
		{
			SPSuspendedFeaturesHttpHeader spsuspendedFeaturesHttpHeader = new SPSuspendedFeaturesHttpHeader();
			spsuspendedFeaturesHttpHeader.InitializeFeatures();
			return spsuspendedFeaturesHttpHeader;
		}

		// Token: 0x0600A6CF RID: 42703 RVA: 0x0043AA78 File Offset: 0x00438C78
		private void InitializeFeatures()
		{
			List<SPSuspendedFeaturesHttpHeader.FeatureItem> features = this.Features;
			SPSuspendedFeaturesHttpHeader.FeatureItem featureItem = new SPSuspendedFeaturesHttpHeader.FeatureItem();
			featureItem.FeatureAlias = "717838089";
			featureItem.ShouldShowPredictate = () => !SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenAcceptUserImpersonationScope, SPConfigUtility.FlightEnvironment.OnPremAndSPO);
			features.Add(featureItem);
		}

		// Token: 0x0600A6D0 RID: 42704 RVA: 0x0043AAD8 File Offset: 0x00438CD8
		private List<SPSuspendedFeaturesHttpHeader.FeatureItem> LookUpSiteSubscriptionSettings()
		{
			List<SPSuspendedFeaturesHttpHeader.FeatureItem> list = new List<SPSuspendedFeaturesHttpHeader.FeatureItem>(this.Features);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOfficeClientADAL))
			{
				bool isOfficeClientADALDisabled = SPApplicationFeatureManager.IsOfficeClientADALDisabled();
				if (isOfficeClientADALDisabled)
				{
					ULS.SendTraceTag(7680460U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Adding 'OfficeClientADALDisabled' in SuspendedFeaturesHttpHeader");
					List<SPSuspendedFeaturesHttpHeader.FeatureItem> list2 = list;
					SPSuspendedFeaturesHttpHeader.FeatureItem featureItem = new SPSuspendedFeaturesHttpHeader.FeatureItem();
					featureItem.FeatureAlias = "730110709";
					featureItem.ShouldShowPredictate = () => isOfficeClientADALDisabled;
					list2.Add(featureItem);
				}
			}
			return list;
		}

		// Token: 0x0600A6D1 RID: 42705 RVA: 0x0043AB6C File Offset: 0x00438D6C
		private string ComputeHeaderValue()
		{
			List<string> list = new List<string>();
			foreach (SPSuspendedFeaturesHttpHeader.FeatureItem featureItem in this.Features)
			{
				if (featureItem.ShouldShowPredictate != null && featureItem.ShouldShowPredictate())
				{
					list.Add(featureItem.FeatureAlias);
				}
			}
			string text = string.Empty;
			if (list.Count > 0)
			{
				text = list.Aggregate<string>((string item1, string item2) => item1 + ", " + item2);
			}
			return string.Format(CultureInfo.InvariantCulture, "features=\"{0}\"", new object[] { text });
		}

		// Token: 0x0600A6D2 RID: 42706 RVA: 0x0043AC44 File Offset: 0x00438E44
		private static string ComputeHeaderValue(List<SPSuspendedFeaturesHttpHeader.FeatureItem> features)
		{
			List<string> list = new List<string>();
			foreach (SPSuspendedFeaturesHttpHeader.FeatureItem featureItem in features)
			{
				if (featureItem.ShouldShowPredictate != null && featureItem.ShouldShowPredictate())
				{
					list.Add(featureItem.FeatureAlias);
				}
			}
			string text = string.Empty;
			if (list.Count > 0)
			{
				text = list.Aggregate<string>((string item1, string item2) => item1 + ", " + item2);
			}
			return string.Format(CultureInfo.InvariantCulture, "features=\"{0}\"", new object[] { text });
		}

		// Token: 0x0600A6D3 RID: 42707 RVA: 0x0043AD08 File Offset: 0x00438F08
		public static void SetHeader(HttpResponse httpResponse)
		{
			if (httpResponse == null)
			{
				throw new ArgumentNullException("httpResponse");
			}
			string text;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOfficeClientADAL))
			{
				List<SPSuspendedFeaturesHttpHeader.FeatureItem> list = SPSuspendedFeaturesHttpHeader.Single.LookUpSiteSubscriptionSettings();
				text = SPSuspendedFeaturesHttpHeader.ComputeHeaderValue(list);
			}
			else
			{
				text = SPSuspendedFeaturesHttpHeader.Single.ToString();
			}
			ULS.SendTraceTag(6148443U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSuspendedFeaturesHttpHeader: Setting {0} header to:{1}", new object[] { "x-ms-suspended-features", text });
			httpResponse.Headers["x-ms-suspended-features"] = text;
		}

		// Token: 0x0600A6D4 RID: 42708 RVA: 0x0043AD8B File Offset: 0x00438F8B
		public override string ToString()
		{
			return this.ComputeHeaderValue();
		}

		// Token: 0x0400605F RID: 24671
		public const string HeaderName = "x-ms-suspended-features";

		// Token: 0x04006060 RID: 24672
		private List<SPSuspendedFeaturesHttpHeader.FeatureItem> _features = new List<SPSuspendedFeaturesHttpHeader.FeatureItem>();

		// Token: 0x04006061 RID: 24673
		private static SPSuspendedFeaturesHttpHeader _single = SPSuspendedFeaturesHttpHeader.CreateSingle();

		// Token: 0x02001019 RID: 4121
		internal sealed class FeatureItem
		{
			// Token: 0x170032A7 RID: 12967
			// (get) Token: 0x0600A6D9 RID: 42713 RVA: 0x0043AD9F File Offset: 0x00438F9F
			// (set) Token: 0x0600A6DA RID: 42714 RVA: 0x0043ADA7 File Offset: 0x00438FA7
			public Func<bool> ShouldShowPredictate
			{
				get
				{
					return this._shouldShowPredicate;
				}
				set
				{
					this._shouldShowPredicate = value;
				}
			}

			// Token: 0x170032A8 RID: 12968
			// (get) Token: 0x0600A6DB RID: 42715 RVA: 0x0043ADB0 File Offset: 0x00438FB0
			// (set) Token: 0x0600A6DC RID: 42716 RVA: 0x0043ADB8 File Offset: 0x00438FB8
			public string FeatureAlias
			{
				get
				{
					return this._featureAlias;
				}
				set
				{
					this._featureAlias = value;
				}
			}

			// Token: 0x04006065 RID: 24677
			private string _featureAlias;

			// Token: 0x04006066 RID: 24678
			private Func<bool> _shouldShowPredicate;
		}
	}
}
