using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing;

public class DefaultODataPathValidator : PathSegmentHandler
{
	private readonly IEdmModel _edmModel;

	public DefaultODataPathValidator(IEdmModel model)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		_edmModel = model;
	}

	public override void Handle(EntitySetSegment segment)
	{
	}

	public override void Handle(KeySegment segment)
	{
	}

	public override void Handle(NavigationPropertyLinkSegment segment)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (EdmLibHelpers.IsNotNavigable((IEdmProperty)(object)segment.NavigationProperty, _edmModel))
		{
			throw new ODataException(Error.Format(SRResources.NotNavigablePropertyUsedInNavigation, ((IEdmNamedElement)segment.NavigationProperty).Name));
		}
	}

	public override void Handle(NavigationPropertySegment segment)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (EdmLibHelpers.IsNotNavigable((IEdmProperty)(object)segment.NavigationProperty, _edmModel))
		{
			throw new ODataException(Error.Format(SRResources.NotNavigablePropertyUsedInNavigation, ((IEdmNamedElement)segment.NavigationProperty).Name));
		}
	}

	public override void Handle(DynamicPathSegment segment)
	{
	}

	public override void Handle(OperationImportSegment segment)
	{
	}

	public override void Handle(OperationSegment segment)
	{
	}

	public override void Handle(PathTemplateSegment segment)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		string text;
		if ((text = segment.TranslatePathTemplateSegment(out var _)) == null || !(text == "dynamicproperty"))
		{
			throw new ODataException(Error.Format(SRResources.InvalidAttributeRoutingTemplateSegment, segment.LiteralText));
		}
	}

	public override void Handle(PropertySegment segment)
	{
	}

	public override void Handle(SingletonSegment segment)
	{
	}

	public override void Handle(TypeSegment segment)
	{
	}

	public override void Handle(ValueSegment segment)
	{
	}

	public override void Handle(CountSegment segment)
	{
	}

	public override void Handle(BatchSegment segment)
	{
	}

	public override void Handle(MetadataSegment segment)
	{
	}

	public virtual void Handle(UnresolvedPathSegment segment)
	{
	}
}
