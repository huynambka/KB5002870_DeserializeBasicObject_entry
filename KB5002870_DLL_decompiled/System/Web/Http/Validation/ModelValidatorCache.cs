using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation;

internal class ModelValidatorCache : IModelValidatorCache
{
	private ConcurrentDictionary<EfficientTypePropertyKey<Type, string>, ModelValidator[]> _validatorCache = new ConcurrentDictionary<EfficientTypePropertyKey<Type, string>, ModelValidator[]>();

	private Lazy<IEnumerable<ModelValidatorProvider>> _validatorProviders;

	public ModelValidatorCache(Lazy<IEnumerable<ModelValidatorProvider>> validatorProviders)
	{
		_validatorProviders = validatorProviders;
	}

	public ModelValidator[] GetValidators(ModelMetadata metadata)
	{
		if (!_validatorCache.TryGetValue(metadata.CacheKey, out var value))
		{
			value = metadata.GetValidators(_validatorProviders.Value).ToArray();
			_validatorCache.TryAdd(metadata.CacheKey, value);
		}
		return value;
	}
}
