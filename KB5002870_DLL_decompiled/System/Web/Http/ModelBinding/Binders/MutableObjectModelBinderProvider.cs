namespace System.Web.Http.ModelBinding.Binders;

public sealed class MutableObjectModelBinderProvider : ModelBinderProvider
{
	public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
	{
		if (!MutableObjectModelBinder.CanBindType(modelType))
		{
			return null;
		}
		return new MutableObjectModelBinder();
	}
}
