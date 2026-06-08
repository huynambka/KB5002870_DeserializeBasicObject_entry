using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class DataProcessor : ManifestElementProcessorBase
{
	internal DataProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
	}

	protected override bool HasAnyValidRequiredChildren()
	{
		return true;
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		ManifestElementProcessorBase manifestElementProcessorBase = ListInstanceDataProcessor.Create(context, element);
		if (manifestElementProcessorBase == null)
		{
			manifestElementProcessorBase = new DataProcessor(context, element);
		}
		return manifestElementProcessorBase;
	}
}
