using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "linkFeatures", RequiredRight = ResourceRight.None, ServerTypeId = "CA8BD265-673B-4669-89E2-E3ABA7EBA62F", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class SharingLinkFeature
{
	internal static class Features
	{
		public static readonly SharingLinkFeature PWProtect = new SharingLinkFeature("pwprotect", true, "wac", "mwac");

		public static readonly SharingLinkFeature TimeOfAccessAttestation = new SharingLinkFeature("toaa", true, "wac", "mwac");

		public static readonly SharingLinkFeature ReAttestation = new SharingLinkFeature("reattestation", true, "wac", "mwac");

		public static readonly SharingLinkFeature DeepLink = new SharingLinkFeature("deeplink", false, "wac");

		public static readonly SharingLinkFeature RedeemLegacyExternalGuestUser = new SharingLinkFeature("redeemLegacyExternalGuestUser", true, "wac", "mwac");

		public static readonly SharingLinkFeature XGeoRedirection = new SharingLinkFeature("xGeoRedirection", true, "wac", "mwac");

		public static readonly SharingLinkFeature ConditionalAccess = new SharingLinkFeature("conditionalAccess", true, "wac", "mwac");

		public static readonly SharingLinkFeature PreviousVersion = new SharingLinkFeature("previousVersion", true, "wac", "mwac");
	}

	internal static class SupportedPlatforms
	{
		internal const string Wac = "wac";

		internal const string MWac = "mwac";
	}

	internal const string AnnotationNamespace = "onedrive";

	internal const string AnnotationName = "linkFeatures";

	[ClientCallable(Name = "name", RequiredRight = ResourceRight.None)]
	public string Name { get; set; }

	[ClientCallable(Name = "mayPreventOpen", RequiredRight = ResourceRight.None)]
	public bool MayPreventOpen { get; set; }

	[ClientCallable(Name = "supportedBy", RequiredRight = ResourceRight.None)]
	public string[] SupportedBy { get; set; }

	public SharingLinkFeature(string name, bool mayPreventOpen, params string[] supportedBy)
	{
		Name = name;
		MayPreventOpen = mayPreventOpen;
		SupportedBy = supportedBy;
	}

	internal static List<SharingLinkFeature> DetermineLinkFeatures_Killswitch(SharingLinkData linkData, SPWeb currentWeb)
	{
		List<SharingLinkFeature> list = new List<SharingLinkFeature>();
		if (linkData.RequiresPassword)
		{
			list.Add(Features.PWProtect);
		}
		return list;
	}

	internal static void AddLinkFeaturesFromLinkData(List<SharingLinkFeature> linkFeatures, SharingLinkData linkData, SPWeb currentWeb)
	{
		if (linkData.RequiresPassword)
		{
			linkFeatures.Add(Features.PWProtect);
		}
	}

	internal static ErrorInstanceAnnotation CreateLinkFeaturesAnnotation(List<SharingLinkFeature> features)
	{
		if (features == null)
		{
			return null;
		}
		return new ErrorInstanceAnnotation("onedrive", "linkFeatures", features.ToArray());
	}
}
