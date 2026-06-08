using System.Web.Http.Metadata;

namespace System.Web.Http.Validation;

internal interface IModelValidatorCache
{
	ModelValidator[] GetValidators(ModelMetadata metadata);
}
