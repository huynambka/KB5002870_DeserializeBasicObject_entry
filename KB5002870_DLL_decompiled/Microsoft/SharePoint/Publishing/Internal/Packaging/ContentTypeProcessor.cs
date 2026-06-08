using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ContentTypeProcessor : ManifestElementProcessorBase
{
	internal ContentTypeProcessor(DesignPackageContext context, XElement element)
		: base(context, element)
	{
		base.Context.CurrentContentTypeProcessor = this;
	}

	protected override bool HasAnyValidRequiredChildren()
	{
		return true;
	}

	internal override bool ShouldNodeBeExported()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (base.Context.Site.IsSmallBusinessWebsite())
		{
			return false;
		}
		string attributeValue = DesignPackageUtilities.GetAttributeValue(base.Element, "ID");
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(attributeValue);
		return ((SPContentTypeId)(ref val)).IsChildOf(ContentTypeId.Page);
	}

	internal new static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new ContentTypeProcessor(context, element);
	}
}
