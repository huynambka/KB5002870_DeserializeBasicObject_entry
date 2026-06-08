using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class ODataPathSegmentTemplateTranslator : PathSegmentTranslator<ODataPathSegmentTemplate>
{
	public override ODataPathSegmentTemplate Translate(TypeSegment segment)
	{
		return new TypeSegmentTemplate(segment);
	}

	public override ODataPathSegmentTemplate Translate(NavigationPropertySegment segment)
	{
		return new NavigationPropertySegmentTemplate(segment);
	}

	public override ODataPathSegmentTemplate Translate(EntitySetSegment segment)
	{
		return new EntitySetSegmentTemplate(segment);
	}

	public override ODataPathSegmentTemplate Translate(SingletonSegment segment)
	{
		return new SingletonSegmentTemplate(segment);
	}

	public override ODataPathSegmentTemplate Translate(KeySegment segment)
	{
		return new KeySegmentTemplate(segment);
	}

	public override ODataPathSegmentTemplate Translate(PropertySegment segment)
	{
		return new PropertySegmentTemplate(segment);
	}

	public override ODataPathSegmentTemplate Translate(PathTemplateSegment segment)
	{
		return new PathTemplateSegmentTemplate(segment);
	}

	public override ODataPathSegmentTemplate Translate(OperationImportSegment segment)
	{
		return new OperationImportSegmentTemplate(segment);
	}

	public override ODataPathSegmentTemplate Translate(OperationSegment segment)
	{
		return new OperationSegmentTemplate(segment);
	}

	public override ODataPathSegmentTemplate Translate(DynamicPathSegment segment)
	{
		return new DynamicSegmentTemplate(segment);
	}

	public override ODataPathSegmentTemplate Translate(NavigationPropertyLinkSegment segment)
	{
		return new NavigationPropertyLinkSegmentTemplate(segment);
	}

	public override ODataPathSegmentTemplate Translate(CountSegment segment)
	{
		return new ODataPathSegmentTemplate<CountSegment>();
	}

	public override ODataPathSegmentTemplate Translate(ValueSegment segment)
	{
		return new ODataPathSegmentTemplate<ValueSegment>();
	}

	public override ODataPathSegmentTemplate Translate(BatchSegment segment)
	{
		return new ODataPathSegmentTemplate<BatchSegment>();
	}

	public override ODataPathSegmentTemplate Translate(MetadataSegment segment)
	{
		return new ODataPathSegmentTemplate<MetadataSegment>();
	}

	public override ODataPathSegmentTemplate Translate(BatchReferenceSegment segment)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		throw new ODataException(Error.Format(SRResources.TargetKindNotImplemented, "ODataPathSegment", "BatchReferenceSegment"));
	}
}
