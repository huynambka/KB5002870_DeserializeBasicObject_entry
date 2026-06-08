using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;
using System.Web.Http.Validation.Validators;

namespace System.Web.Http.Validation.Providers;

public class InvalidModelValidatorProvider : AssociatedValidatorProvider
{
	protected override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders, IEnumerable<Attribute> attributes)
	{
		if (metadata.ContainerType == null || string.IsNullOrEmpty(metadata.PropertyName))
		{
			Type type = metadata.ModelType;
			PropertyInfo[] nonPublicProperties = type.GetProperties(BindingFlags.Instance | BindingFlags.NonPublic);
			try
			{
				PropertyInfo[] array = nonPublicProperties;
				foreach (PropertyInfo nonPublicProperty in array)
				{
					if (nonPublicProperty.GetCustomAttributes(typeof(ValidationAttribute), inherit: true).Length > 0)
					{
						yield return new ErrorModelValidator(validatorProviders, Error.Format(SRResources.ValidationAttributeOnNonPublicProperty, nonPublicProperty.Name, type));
					}
				}
			}
			finally
			{
			}
			FieldInfo[] allFields = metadata.ModelType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			try
			{
				FieldInfo[] array2 = allFields;
				foreach (FieldInfo field in array2)
				{
					if (field.GetCustomAttributes(typeof(ValidationAttribute), inherit: true).Length > 0)
					{
						yield return new ErrorModelValidator(validatorProviders, Error.Format(SRResources.ValidationAttributeOnField, field.Name, type));
					}
				}
				yield break;
			}
			finally
			{
			}
		}
		if (metadata.ModelType.IsValueType && attributes.Any((Attribute attribute) => attribute is RequiredAttribute) && !DataMemberModelValidatorProvider.IsRequiredDataMember(metadata.ContainerType, attributes))
		{
			yield return new ErrorModelValidator(validatorProviders, Error.Format(SRResources.MissingDataMemberIsRequired, metadata.PropertyName, metadata.ContainerType));
		}
	}
}
