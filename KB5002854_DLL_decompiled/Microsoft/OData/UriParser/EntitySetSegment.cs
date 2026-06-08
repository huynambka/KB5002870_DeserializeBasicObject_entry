using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class EntitySetSegment : ODataPathSegment
{
	private readonly IEdmEntitySet entitySet;

	private readonly IEdmType type;

	public IEdmEntitySet EntitySet => entitySet;

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Rule only applies to ODataLib Serialization code.")]
	public override IEdmType EdmType => type;

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Rule only applies to ODataLib Serialization code.")]
	public EntitySetSegment(IEdmEntitySet entitySet)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		ExceptionUtils.CheckArgumentNotNull<IEdmEntitySet>(entitySet, "entitySet");
		this.entitySet = entitySet;
		type = (IEdmType)new EdmCollectionType((IEdmTypeReference)new EdmEntityTypeReference(ExtensionMethods.EntityType((IEdmNavigationSource)(object)this.entitySet), false));
		base.TargetEdmNavigationSource = (IEdmNavigationSource)(object)entitySet;
		base.TargetEdmType = (IEdmType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)entitySet);
		base.TargetKind = RequestTargetKind.Resource;
		base.SingleResult = false;
	}

	public override T TranslateWith<T>(PathSegmentTranslator<T> translator)
	{
		ExceptionUtils.CheckArgumentNotNull(translator, "translator");
		return translator.Translate(this);
	}

	public override void HandleWith(PathSegmentHandler handler)
	{
		ExceptionUtils.CheckArgumentNotNull(handler, "handler");
		handler.Handle(this);
	}

	internal override bool Equals(ODataPathSegment other)
	{
		ExceptionUtils.CheckArgumentNotNull(other, "other");
		if (other is EntitySetSegment entitySetSegment)
		{
			return entitySetSegment.EntitySet == EntitySet;
		}
		return false;
	}
}
