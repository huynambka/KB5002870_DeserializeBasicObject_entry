using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace System.Web.Http.Validation.Providers;

public delegate ModelValidator DataAnnotationsModelValidationFactory(IEnumerable<ModelValidatorProvider> validatorProviders, ValidationAttribute attribute);
