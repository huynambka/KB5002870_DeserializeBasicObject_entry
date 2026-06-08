namespace System.Web.Http.ModelBinding;

public abstract class ModelBinderProvider
{
	public abstract IModelBinder GetBinder(HttpConfiguration configuration, Type modelType);
}
