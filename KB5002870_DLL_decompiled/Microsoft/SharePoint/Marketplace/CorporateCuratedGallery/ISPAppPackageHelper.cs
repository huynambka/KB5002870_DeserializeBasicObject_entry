using System;
using System.Collections.ObjectModel;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal interface ISPAppPackageHelper
{
	Guid ProductID { get; }

	Version Version { get; }

	string Title { get; }

	string Prerequisites { get; }

	string AppPermissionRequests { get; }

	SPAppSubtype AppSubtype { get; }

	SPAppTitleInfo TitleInfo { get; }

	ReadOnlyCollection<int> SupportedLocaleIds { get; }

	void LoadPackage(Stream packageStream);
}
