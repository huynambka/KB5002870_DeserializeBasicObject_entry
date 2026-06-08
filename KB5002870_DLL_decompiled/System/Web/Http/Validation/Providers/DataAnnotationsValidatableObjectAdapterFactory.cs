using System.Collections.Generic;

namespace System.Web.Http.Validation.Providers;

public delegate ModelValidator DataAnnotationsValidatableObjectAdapterFactory(IEnumerable<ModelValidatorProvider> validatorProviders);
