namespace System.Web.Http.ModelBinding.Binders;

public sealed class ComplexModelDtoModelBinderProvider : ModelBinderProvider
{
	private static readonly SimpleModelBinderProvider _underlyingProvider = GetUnderlyingProvider();

	public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
	{
		return _underlyingProvider.GetBinder(configuration, modelType);
	}

	private static SimpleModelBinderProvider GetUnderlyingProvider()
	{
		SimpleModelBinderProvider simpleModelBinderProvider = new SimpleModelBinderProvider(typeof(ComplexModelDto), new ComplexModelDtoModelBinder());
		simpleModelBinderProvider.SuppressPrefixCheck = true;
		return simpleModelBinderProvider;
	}
}
