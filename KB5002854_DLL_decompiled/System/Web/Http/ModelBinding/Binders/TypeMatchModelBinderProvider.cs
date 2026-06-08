namespace System.Web.Http.ModelBinding.Binders;

public sealed class TypeMatchModelBinderProvider : ModelBinderProvider
{
	private static readonly TypeMatchModelBinder _binder = new TypeMatchModelBinder();

	public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
	{
		return _binder;
	}
}
