using System;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal static class HubConstants
{
	internal const string FieldNameStoreId = "StoreId";

	internal const string FieldNameStoreName = "StoreName";

	internal const string FieldNamePackageType = "PackageType";

	internal const string FieldNamePackageId = "PackageId";

	internal const string FieldNameUnpublished = "Unpublished";

	internal const string FieldNameSubscriberSiteUrl = "SiteUrl";

	internal const string ChangeTokenProperty = "MetadataHubPreviousToken";

	internal const string CabListUrl = "PackageList";

	internal const string ApplicationLogListUrl = "ContentTypeAppLog";

	internal static Guid FieldIdStoreId = new Guid("CDDF5807-11F8-400e-A7B7-4805F15AC365");

	internal static Guid FieldIdStoreName = new Guid("2B3E852F-024F-4cc5-90D3-2D2A04D52E74");

	internal static Guid FieldIdPackageType = new Guid("6E30AA0F-F7AB-4fe2-924F-940DB6902091");

	internal static Guid FieldIdPackageId = new Guid("760174EC-25DE-4115-A633-D0CE6D9665B8");

	internal static Guid FieldIdUnpublished = new Guid("C8EA4A6F-AB6A-4746-9AF2-D620933764CB");

	internal static Guid FieldIdSubscriberSiteUrl = new Guid("BAC7B9DC-98CC-48da-989E-92038C0540D3");

	internal static Guid TypeIdContentType = new Guid("{B4AD3A44-D934-4c91-8D1F-463ACEADE443}");

	internal static Guid TypeIdField = new Guid("{F9E4BB5F-ABD1-4904-B36B-3E951EE2ED73}");

	[SuppressPoundPercentUnsafeRef(new string[] { "B0209F74-6C0F-431E-B048-99F2DFF33DB0" })]
	internal static SPList GetPackageList(SPWeb rootWeb)
	{
		string listSiteRelativeUrl = SyndicationUtility.GetListSiteRelativeUrl(rootWeb, "PackageList");
		return SyndicationUtility.GetListIfExists(rootWeb, listSiteRelativeUrl);
	}

	internal static SPList GetLogList(SPWeb rootWeb)
	{
		return SyndicationUtility.GetLogList(rootWeb, isApplicationLog: true);
	}
}
