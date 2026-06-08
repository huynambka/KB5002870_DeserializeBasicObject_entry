namespace System.Web.Http.ModelBinding.Binders;

public sealed class ArrayModelBinderProvider : ModelBinderProvider
{
	public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
	{
		if (modelType == null)
		{
			throw Error.ArgumentNull("modelType");
		}
		if (!modelType.IsArray)
		{
			return null;
		}
		Type elementType = modelType.GetElementType();
		return (IModelBinder)Activator.CreateInstance(typeof(ArrayModelBinder<>).MakeGenericType(elementType));
	}
}
