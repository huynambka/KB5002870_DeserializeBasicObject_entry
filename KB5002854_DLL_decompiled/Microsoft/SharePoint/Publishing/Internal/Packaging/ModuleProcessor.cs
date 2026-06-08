using System.Linq;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ModuleProcessor : ManifestElementRepresentingSPElementProcessor
{
	private string moduleUrl;

	internal bool IsGhostedModule;

	internal ModuleProcessor(DesignPackageContext context, XElement element)
		: base(context, element, checkEveryManifestElement: false)
	{
		base.Context.CurrentModulePath = CommonUtilities.ConcatFileSystemPaths(base.Context.CurrentFeatureFolder, DesignPackageUtilities.GetAttributeValue(base.Element, "Path"));
		base.ExpectedChildren = new string[1] { "File" };
		moduleUrl = DesignPackageUtilities.GetAttributeValue(base.Element, "Url");
		base.Context.CurrentModuleUrl = moduleUrl;
		base.Context.CurrentModuleProcessor = this;
		AddUrlBasedDependency(moduleUrl);
		AddUrlBasedDependencyForAncestorFolders();
		IsGhostedModule = base.Element.Attribute("SetupPath") != null;
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new ModuleProcessor(context, element);
	}

	internal override bool ShouldNodeBeExported()
	{
		if (IsGhostedModule)
		{
			return false;
		}
		bool result = false;
		string libraryUrl = DesignPackageUtilities.GetLibraryUrl(base.Context, moduleUrl);
		if (libraryUrl != null)
		{
			bool flag = base.Context.LibraryFoldersNotToExport.Where((string folderName) => DesignPackageUtilities.IsUrlInVirtualDirectory(moduleUrl, CommonUtilities.ConcatUrls(libraryUrl, folderName))).Any();
			result = !flag;
		}
		return result;
	}

	protected override void UpdateNodeForExport()
	{
		if (base.Context.Site.IsSmallBusinessWebsite())
		{
			string attributeValue = DesignPackageUtilities.GetAttributeValue(base.Element, "Url");
			if (!DesignPackageUtilities.IsAssetPartOfInstalledDesigns(attributeValue))
			{
				string value = DesignPackageUtilities.UpdateNodeForSmallBusinessWebsiteExport(attributeValue, base.Context.PackageInfo, base.Context);
				DesignPackageUtilities.SetAttributeValue(base.Element, "Url", value);
			}
		}
	}

	internal void AddUrlBasedDependencyForAncestorFolders()
	{
		string[] array = moduleUrl.Split('/');
		string text = null;
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			text = ((i != 0) ? CommonUtilities.ConcatUrls(text, array[i]) : array[i]);
			AddUrlBasedDependency(text);
		}
	}
}
