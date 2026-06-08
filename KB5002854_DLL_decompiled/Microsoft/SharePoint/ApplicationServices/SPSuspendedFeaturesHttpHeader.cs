using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationServices;

internal sealed class SPSuspendedFeaturesHttpHeader
{
	internal sealed class FeatureItem
	{
		private string _featureAlias;

		private Func<bool> _shouldShowPredicate;

		public Func<bool> ShouldShowPredictate
		{
			get
			{
				return _shouldShowPredicate;
			}
			set
			{
				_shouldShowPredicate = value;
			}
		}

		public string FeatureAlias
		{
			get
			{
				return _featureAlias;
			}
			set
			{
				_featureAlias = value;
			}
		}
	}

	public const string HeaderName = "x-ms-suspended-features";

	private List<FeatureItem> _features = new List<FeatureItem>();

	private static SPSuspendedFeaturesHttpHeader _single = CreateSingle();

	public static SPSuspendedFeaturesHttpHeader Single
	{
		get
		{
			return _single;
		}
		private set
		{
			_single = value;
		}
	}

	private List<FeatureItem> Features
	{
		get
		{
			return _features;
		}
		set
		{
			_features = value;
		}
	}

	private SPSuspendedFeaturesHttpHeader()
	{
	}

	private static SPSuspendedFeaturesHttpHeader CreateSingle()
	{
		SPSuspendedFeaturesHttpHeader sPSuspendedFeaturesHttpHeader = new SPSuspendedFeaturesHttpHeader();
		sPSuspendedFeaturesHttpHeader.InitializeFeatures();
		return sPSuspendedFeaturesHttpHeader;
	}

	private void InitializeFeatures()
	{
		Features.Add(new FeatureItem
		{
			FeatureAlias = "717838089",
			ShouldShowPredictate = () => !SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenAcceptUserImpersonationScope, SPConfigUtility.FlightEnvironment.OnPremAndSPO)
		});
	}

	private List<FeatureItem> LookUpSiteSubscriptionSettings()
	{
		List<FeatureItem> list = new List<FeatureItem>(Features);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOfficeClientADAL))
		{
			bool isOfficeClientADALDisabled = SPApplicationFeatureManager.IsOfficeClientADALDisabled();
			if (isOfficeClientADALDisabled)
			{
				ULS.SendTraceTag(7680460u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Adding 'OfficeClientADALDisabled' in SuspendedFeaturesHttpHeader");
				list.Add(new FeatureItem
				{
					FeatureAlias = "730110709",
					ShouldShowPredictate = () => isOfficeClientADALDisabled
				});
			}
		}
		return list;
	}

	private string ComputeHeaderValue()
	{
		List<string> list = new List<string>();
		foreach (FeatureItem feature in Features)
		{
			if (feature.ShouldShowPredictate != null && feature.ShouldShowPredictate())
			{
				list.Add(feature.FeatureAlias);
			}
		}
		string text = string.Empty;
		if (list.Count > 0)
		{
			text = list.Aggregate((string item1, string item2) => item1 + ", " + item2);
		}
		return string.Format(CultureInfo.InvariantCulture, "features=\"{0}\"", new object[1] { text });
	}

	private static string ComputeHeaderValue(List<FeatureItem> features)
	{
		List<string> list = new List<string>();
		foreach (FeatureItem feature in features)
		{
			if (feature.ShouldShowPredictate != null && feature.ShouldShowPredictate())
			{
				list.Add(feature.FeatureAlias);
			}
		}
		string text = string.Empty;
		if (list.Count > 0)
		{
			text = list.Aggregate((string item1, string item2) => item1 + ", " + item2);
		}
		return string.Format(CultureInfo.InvariantCulture, "features=\"{0}\"", new object[1] { text });
	}

	public static void SetHeader(HttpResponse httpResponse)
	{
		if (httpResponse == null)
		{
			throw new ArgumentNullException("httpResponse");
		}
		string text = null;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOfficeClientADAL))
		{
			List<FeatureItem> features = Single.LookUpSiteSubscriptionSettings();
			text = ComputeHeaderValue(features);
		}
		else
		{
			text = Single.ToString();
		}
		ULS.SendTraceTag(6148443u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSuspendedFeaturesHttpHeader: Setting {0} header to:{1}", "x-ms-suspended-features", text);
		httpResponse.Headers["x-ms-suspended-features"] = text;
	}

	public override string ToString()
	{
		return ComputeHeaderValue();
	}
}
