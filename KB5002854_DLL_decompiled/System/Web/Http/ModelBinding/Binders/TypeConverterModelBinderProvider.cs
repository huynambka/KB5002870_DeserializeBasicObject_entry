using System.Web.Http.Internal;

namespace System.Web.Http.ModelBinding.Binders;

public sealed class TypeConverterModelBinderProvider : ModelBinderProvider
{
	public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
	{
		if (modelType == null)
		{
			throw Error.ArgumentNull("modelType");
		}
		if (!TypeHelper.HasStringConverter(modelType))
		{
			return null;
		}
		return new TypeConverterModelBinder();
	}
}
