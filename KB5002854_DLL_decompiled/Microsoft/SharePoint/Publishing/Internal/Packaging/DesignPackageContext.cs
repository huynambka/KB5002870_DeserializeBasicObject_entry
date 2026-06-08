using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class DesignPackageContext
{
	internal SPSite Site { get; private set; }

	internal DesignPackageInfo PackageInfo { get; private set; }

	internal string AppliedThemeFolderWebRelativeUrl { get; set; }

	internal string[] LibrariesToExport { get; set; }

	internal string[] LibraryFoldersNotToExport { get; set; }

	internal string[] ListsToExport { get; set; }

	internal string[] FieldTypesNotToExport { get; set; }

	internal List<RootElementProcessor> ManifestRootElements { get; private set; }

	internal string SolutionFolder => Path.GetDirectoryName(SolutionFilePath);

	internal string SolutionFilePath { get; set; }

	internal string CurrentFeatureFolder => Path.GetDirectoryName(CurrentFeatureFilePath);

	internal string CurrentFeatureFilePath { get; set; }

	internal string CurrentModuleUrl { get; set; }

	internal string CurrentModulePath { get; set; }

	internal string CurrentElementManifestFilePath { get; set; }

	internal string CurrentListInstanceUrl { get; set; }

	internal string CurrentPropertyBagUrl { get; set; }

	internal ManifestElementProcessorBase CurrentModuleProcessor { get; set; }

	internal ManifestElementProcessorBase CurrentListInstanceProcessor { get; set; }

	internal ManifestElementProcessorBase CurrentContentTypeProcessor { get; set; }

	internal Dictionary<string, Dictionary<string, List<ManifestElementRepresentingSPElementProcessor>>> SPElementDependencies { get; set; }

	internal Dictionary<string, GhostedFileState> GhostedFileStates { get; set; }

	internal DesignPackageContext(SPSite site, DesignPackageInfo packageInfo)
	{
		Site = site;
		PackageInfo = packageInfo;
		ManifestRootElements = new List<RootElementProcessor>();
		SPElementDependencies = new Dictionary<string, Dictionary<string, List<ManifestElementRepresentingSPElementProcessor>>>();
		GhostedFileStates = new Dictionary<string, GhostedFileState>();
	}
}
