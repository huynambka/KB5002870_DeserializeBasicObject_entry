using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;
using System.Web.Http.Validation.Validators;

namespace System.Web.Http.Validation.Providers;

public class DataAnnotationsModelValidatorProvider : AssociatedValidatorProvider
{
	internal DataAnnotationsModelValidationFactory DefaultAttributeFactory = (IEnumerable<ModelValidatorProvider> validationProviders, ValidationAttribute attribute) => new DataAnnotationsModelValidator(validationProviders, attribute);

	internal Dictionary<Type, DataAnnotationsModelValidationFactory> AttributeFactories = new Dictionary<Type, DataAnnotationsModelValidationFactory>();

	internal DataAnnotationsValidatableObjectAdapterFactory DefaultValidatableFactory = (IEnumerable<ModelValidatorProvider> validationProviders) => new ValidatableObjectAdapter(validationProviders);

	internal Dictionary<Type, DataAnnotationsValidatableObjectAdapterFactory> ValidatableFactories = new Dictionary<Type, DataAnnotationsValidatableObjectAdapterFactory>();

	protected override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders, IEnumerable<Attribute> attributes)
	{
		List<ModelValidator> list = new List<ModelValidator>();
		foreach (ValidationAttribute item in attributes.OfType<ValidationAttribute>())
		{
			if (!AttributeFactories.TryGetValue(item.GetType(), out var value))
			{
				value = DefaultAttributeFactory;
			}
			list.Add(value(validatorProviders, item));
		}
		if (typeof(IValidatableObject).IsAssignableFrom(metadata.ModelType))
		{
			if (!ValidatableFactories.TryGetValue(metadata.ModelType, out var value2))
			{
				value2 = DefaultValidatableFactory;
			}
			list.Add(value2(validatorProviders));
		}
		return list;
	}

	public void RegisterAdapter(Type attributeType, Type adapterType)
	{
		ValidateAttributeType(attributeType);
		ValidateAttributeAdapterType(adapterType);
		ConstructorInfo constructor = GetAttributeAdapterConstructor(attributeType, adapterType);
		AttributeFactories[attributeType] = (IEnumerable<ModelValidatorProvider> context, ValidationAttribute attribute) => (ModelValidator)constructor.Invoke(new object[2] { context, attribute });
	}

	public void RegisterAdapterFactory(Type attributeType, DataAnnotationsModelValidationFactory factory)
	{
		ValidateAttributeType(attributeType);
		ValidateAttributeFactory(factory);
		AttributeFactories[attributeType] = factory;
	}

	public void RegisterDefaultAdapter(Type adapterType)
	{
		ValidateAttributeAdapterType(adapterType);
		ConstructorInfo constructor = GetAttributeAdapterConstructor(typeof(ValidationAttribute), adapterType);
		DefaultAttributeFactory = (IEnumerable<ModelValidatorProvider> context, ValidationAttribute attribute) => (ModelValidator)constructor.Invoke(new object[2] { context, attribute });
	}

	public void RegisterDefaultAdapterFactory(DataAnnotationsModelValidationFactory factory)
	{
		ValidateAttributeFactory(factory);
		DefaultAttributeFactory = factory;
	}

	private static ConstructorInfo GetAttributeAdapterConstructor(Type attributeType, Type adapterType)
	{
		ConstructorInfo constructor = adapterType.GetConstructor(new Type[2]
		{
			typeof(IEnumerable<ModelValidatorProvider>),
			attributeType
		});
		if (constructor == null)
		{
			throw Error.Argument("adapterType", SRResources.DataAnnotationsModelValidatorProvider_ConstructorRequirements, adapterType.Name, typeof(ModelMetadata).Name, "IEnumerable<" + typeof(ModelValidatorProvider).Name + ">", attributeType.Name);
		}
		return constructor;
	}

	private static void ValidateAttributeAdapterType(Type adapterType)
	{
		if (adapterType == null)
		{
			throw Error.ArgumentNull("adapterType");
		}
		if (!typeof(ModelValidator).IsAssignableFrom(adapterType))
		{
			throw Error.Argument("adapterType", SRResources.Common_TypeMustDriveFromType, adapterType.Name, typeof(ModelValidator).Name);
		}
	}

	private static void ValidateAttributeType(Type attributeType)
	{
		if (attributeType == null)
		{
			throw Error.ArgumentNull("attributeType");
		}
		if (!typeof(ValidationAttribute).IsAssignableFrom(attributeType))
		{
			throw Error.Argument("attributeType", SRResources.Common_TypeMustDriveFromType, attributeType.Name, typeof(ValidationAttribute).Name);
		}
	}

	private static void ValidateAttributeFactory(DataAnnotationsModelValidationFactory factory)
	{
		if (factory == null)
		{
			throw Error.ArgumentNull("factory");
		}
	}

	public void RegisterValidatableObjectAdapter(Type modelType, Type adapterType)
	{
		ValidateValidatableModelType(modelType);
		ValidateValidatableAdapterType(adapterType);
		ConstructorInfo constructor = GetValidatableAdapterConstructor(adapterType);
		ValidatableFactories[modelType] = (IEnumerable<ModelValidatorProvider> context) => (ModelValidator)constructor.Invoke(new object[1] { context });
	}

	public void RegisterValidatableObjectAdapterFactory(Type modelType, DataAnnotationsValidatableObjectAdapterFactory factory)
	{
		ValidateValidatableModelType(modelType);
		ValidateValidatableFactory(factory);
		ValidatableFactories[modelType] = factory;
	}

	public void RegisterDefaultValidatableObjectAdapter(Type adapterType)
	{
		ValidateValidatableAdapterType(adapterType);
		ConstructorInfo constructor = GetValidatableAdapterConstructor(adapterType);
		DefaultValidatableFactory = (IEnumerable<ModelValidatorProvider> context) => (ModelValidator)constructor.Invoke(new object[1] { context });
	}

	public void RegisterDefaultValidatableObjectAdapterFactory(DataAnnotationsValidatableObjectAdapterFactory factory)
	{
		ValidateValidatableFactory(factory);
		DefaultValidatableFactory = factory;
	}

	private static ConstructorInfo GetValidatableAdapterConstructor(Type adapterType)
	{
		ConstructorInfo constructor = adapterType.GetConstructor(new Type[1] { typeof(IEnumerable<ModelValidatorProvider>) });
		if (constructor == null)
		{
			throw Error.Argument("adapterType", SRResources.DataAnnotationsModelValidatorProvider_ValidatableConstructorRequirements, adapterType.Name, typeof(ModelMetadata).Name, "IEnumerable<" + typeof(ModelValidatorProvider).Name + ">");
		}
		return constructor;
	}

	private static void ValidateValidatableAdapterType(Type adapterType)
	{
		if (adapterType == null)
		{
			throw Error.ArgumentNull("adapterType");
		}
		if (!typeof(ModelValidator).IsAssignableFrom(adapterType))
		{
			throw Error.Argument("adapterType", SRResources.Common_TypeMustDriveFromType, adapterType.Name, typeof(ModelValidator).Name);
		}
	}

	private static void ValidateValidatableModelType(Type modelType)
	{
		if (modelType == null)
		{
			throw Error.ArgumentNull("modelType");
		}
		if (!typeof(IValidatableObject).IsAssignableFrom(modelType))
		{
			throw Error.Argument("modelType", SRResources.Common_TypeMustDriveFromType, modelType.Name, typeof(IValidatableObject).Name);
		}
	}

	private static void ValidateValidatableFactory(DataAnnotationsValidatableObjectAdapterFactory factory)
	{
		if (factory == null)
		{
			throw Error.ArgumentNull("factory");
		}
	}
}
