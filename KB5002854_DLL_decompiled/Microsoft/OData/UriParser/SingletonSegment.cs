using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class SingletonSegment : ODataPathSegment
{
	private readonly IEdmSingleton singleton;

	public IEdmSingleton Singleton => singleton;

	public override IEdmType EdmType => (IEdmType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)singleton);

	public SingletonSegment(IEdmSingleton singleton)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmSingleton>(singleton, "singleton");
		this.singleton = singleton;
		base.TargetEdmNavigationSource = (IEdmNavigationSource)(object)singleton;
		base.TargetEdmType = (IEdmType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)singleton);
		base.TargetKind = RequestTargetKind.Resource;
		base.SingleResult = true;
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
		if (other is SingletonSegment singletonSegment)
		{
			return singletonSegment.singleton == Singleton;
		}
		return false;
	}
}
