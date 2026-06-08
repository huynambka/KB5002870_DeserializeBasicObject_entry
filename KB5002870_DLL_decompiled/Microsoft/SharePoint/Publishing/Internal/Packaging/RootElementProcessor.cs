using System.IO;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class RootElementProcessor : ManifestElementProcessorBase
{
	internal string FilePath { get; set; }

	internal RootElementProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.Context.ManifestRootElements.Add(this);
	}

	internal void SaveToFileIfNotDeleted()
	{
		if (File.Exists(FilePath))
		{
			DesignPackageUtilities.SaveXElementToFile(FilePath, base.Element);
		}
	}
}
