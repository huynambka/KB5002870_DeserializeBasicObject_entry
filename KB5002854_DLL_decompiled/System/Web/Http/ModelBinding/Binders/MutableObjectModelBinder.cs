using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;
using System.Web.Http.Validation;

namespace System.Web.Http.ModelBinding.Binders;

public class MutableObjectModelBinder : IModelBinder
{
	internal ModelMetadataProvider MetadataProvider { private get; set; }

	internal static bool CanBindType(Type modelType)
	{
		if (TypeHelper.HasStringConverter(modelType))
		{
			return false;
		}
		if (modelType == typeof(ComplexModelDto))
		{
			return false;
		}
		return true;
	}

	public virtual bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		ModelBindingHelper.ValidateBindingContext(bindingContext);
		if (!bindingContext.ValueProvider.ContainsPrefix(bindingContext.ModelName))
		{
			return false;
		}
		if (!CanBindType(bindingContext.ModelType))
		{
			return false;
		}
		EnsureModel(actionContext, bindingContext);
		IEnumerable<ModelMetadata> metadataForProperties = GetMetadataForProperties(actionContext, bindingContext);
		ComplexModelDto dto = CreateAndPopulateDto(actionContext, bindingContext, metadataForProperties);
		ProcessDto(actionContext, bindingContext, dto);
		bindingContext.ValidationNode.ValidateAllProperties = true;
		return true;
	}

	protected virtual bool CanUpdateProperty(ModelMetadata propertyMetadata)
	{
		return CanUpdatePropertyInternal(propertyMetadata);
	}

	internal static bool CanUpdatePropertyInternal(ModelMetadata propertyMetadata)
	{
		if (propertyMetadata.IsReadOnly)
		{
			return CanUpdateReadOnlyProperty(propertyMetadata.ModelType);
		}
		return true;
	}

	private static bool CanUpdateReadOnlyProperty(Type propertyType)
	{
		if (propertyType.IsValueType)
		{
			return false;
		}
		if (propertyType.IsArray)
		{
			return false;
		}
		if (propertyType == typeof(string))
		{
			return false;
		}
		return true;
	}

	private ComplexModelDto CreateAndPopulateDto(HttpActionContext actionContext, ModelBindingContext bindingContext, IEnumerable<ModelMetadata> propertyMetadatas)
	{
		ModelMetadataProvider modelMetadataProvider = MetadataProvider ?? actionContext.GetMetadataProvider();
		ComplexModelDto originalDto = new ComplexModelDto(bindingContext.ModelMetadata, propertyMetadatas);
		ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext);
		modelBindingContext.ModelMetadata = modelMetadataProvider.GetMetadataForType(() => originalDto, typeof(ComplexModelDto));
		modelBindingContext.ModelName = bindingContext.ModelName;
		ModelBindingContext modelBindingContext2 = modelBindingContext;
		actionContext.Bind(modelBindingContext2);
		return (ComplexModelDto)modelBindingContext2.Model;
	}

	protected virtual object CreateModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		return Activator.CreateInstance(bindingContext.ModelType);
	}

	internal static EventHandler<ModelValidatedEventArgs> CreateNullCheckFailedHandler(ModelMetadata modelMetadata, object incomingValue)
	{
		return delegate(object sender, ModelValidatedEventArgs e)
		{
			ModelValidationNode modelValidationNode = (ModelValidationNode)sender;
			ModelStateDictionary modelState = e.ActionContext.ModelState;
			if (modelState.IsValidField(modelValidationNode.ModelStateKey))
			{
				string text = ModelBinderConfig.ValueRequiredErrorMessageProvider(e.ActionContext, modelMetadata, incomingValue);
				if (text != null)
				{
					modelState.AddModelError(modelValidationNode.ModelStateKey, text);
				}
			}
		};
	}

	protected virtual void EnsureModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		if (bindingContext.Model == null)
		{
			bindingContext.ModelMetadata.Model = CreateModel(actionContext, bindingContext);
		}
	}

	protected virtual IEnumerable<ModelMetadata> GetMetadataForProperties(HttpActionContext actionContext, ModelBindingContext bindingContext)
	{
		GetRequiredPropertiesCollection(actionContext, bindingContext, out var requiredProperties, out var _, out var skipProperties);
		return from propertyMetadata in bindingContext.ModelMetadata.Properties
			let propertyName = propertyMetadata.PropertyName
			let shouldUpdateProperty = requiredProperties.Contains(propertyName) || !skipProperties.Contains(propertyName)
			where shouldUpdateProperty && CanUpdateProperty(propertyMetadata)
			select propertyMetadata;
	}

	private static object GetPropertyDefaultValue(PropertyDescriptor propertyDescriptor)
	{
		return propertyDescriptor.Attributes.OfType<DefaultValueAttribute>().FirstOrDefault()?.Value;
	}

	internal static void GetRequiredPropertiesCollection(HttpActionContext actionContext, ModelBindingContext bindingContext, out HashSet<string> requiredProperties, out Dictionary<string, ModelValidator> requiredValidators, out HashSet<string> skipProperties)
	{
		requiredProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		requiredValidators = new Dictionary<string, ModelValidator>(StringComparer.OrdinalIgnoreCase);
		skipProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		ICustomTypeDescriptor customTypeDescriptor = TypeDescriptorHelper.Get(bindingContext.ModelType);
		PropertyDescriptorCollection properties = customTypeDescriptor.GetProperties();
		HttpBindingBehaviorAttribute httpBindingBehaviorAttribute = customTypeDescriptor.GetAttributes().OfType<HttpBindingBehaviorAttribute>().SingleOrDefault();
		foreach (PropertyDescriptor item in properties)
		{
			string name = item.Name;
			ModelMetadata metadata = bindingContext.PropertyMetadata[name];
			ModelValidator modelValidator = (from v in actionContext.GetValidators(metadata)
				where v.IsRequired
				select v).FirstOrDefault();
			requiredValidators[name] = modelValidator;
			HttpBindingBehaviorAttribute httpBindingBehaviorAttribute2 = item.Attributes.OfType<HttpBindingBehaviorAttribute>().SingleOrDefault();
			HttpBindingBehaviorAttribute httpBindingBehaviorAttribute3 = httpBindingBehaviorAttribute2 ?? httpBindingBehaviorAttribute;
			if (httpBindingBehaviorAttribute3 != null)
			{
				switch (httpBindingBehaviorAttribute3.Behavior)
				{
				case HttpBindingBehavior.Required:
					requiredProperties.Add(name);
					break;
				case HttpBindingBehavior.Never:
					skipProperties.Add(name);
					break;
				}
			}
			else if (modelValidator != null)
			{
				requiredProperties.Add(name);
			}
		}
	}

	internal void ProcessDto(HttpActionContext actionContext, ModelBindingContext bindingContext, ComplexModelDto dto)
	{
		GetRequiredPropertiesCollection(actionContext, bindingContext, out var requiredProperties, out var requiredValidators, out var _);
		requiredProperties.ExceptWith(dto.Results.Select((KeyValuePair<ModelMetadata, ComplexModelDtoResult> r) => r.Key.PropertyName));
		foreach (string item in requiredProperties)
		{
			string text = ModelBindingHelper.CreatePropertyModelName(bindingContext.ValidationNode.ModelStateKey, item);
			ModelMetadata modelMetadata = bindingContext.PropertyMetadata[item];
			modelMetadata.Model = null;
			ModelValidator validator = requiredValidators[item];
			if (!RunValidator(validator, bindingContext, modelMetadata, text))
			{
				bindingContext.ModelState.AddModelError(text, Error.Format(SRResources.MissingRequiredMember, item));
			}
		}
		foreach (KeyValuePair<ModelMetadata, ComplexModelDtoResult> result in dto.Results)
		{
			ModelMetadata key = result.Key;
			ComplexModelDtoResult value = result.Value;
			if (value != null)
			{
				SetProperty(actionContext, bindingContext, key, value, requiredValidators[key.PropertyName]);
				bindingContext.ValidationNode.ChildNodes.Add(value.ValidationNode);
			}
		}
	}

	protected virtual void SetProperty(HttpActionContext actionContext, ModelBindingContext bindingContext, ModelMetadata propertyMetadata, ComplexModelDtoResult dtoResult, ModelValidator requiredValidator)
	{
		PropertyDescriptor propertyDescriptor = TypeDescriptorHelper.Get(bindingContext.ModelType).GetProperties().Find(propertyMetadata.PropertyName, ignoreCase: true);
		if (propertyDescriptor == null || propertyDescriptor.IsReadOnly)
		{
			return;
		}
		object obj = (propertyMetadata.Model = dtoResult.Model ?? GetPropertyDefaultValue(propertyDescriptor));
		if (obj == null)
		{
			string modelStateKey = dtoResult.ValidationNode.ModelStateKey;
			if (bindingContext.ModelState.IsValidField(modelStateKey))
			{
				RunValidator(requiredValidator, bindingContext, propertyMetadata, modelStateKey);
			}
		}
		if (obj != null || TypeHelper.TypeAllowsNullValue(propertyDescriptor.PropertyType))
		{
			try
			{
				propertyDescriptor.SetValue(bindingContext.Model, obj);
				return;
			}
			catch (Exception exception)
			{
				string modelStateKey2 = dtoResult.ValidationNode.ModelStateKey;
				if (bindingContext.ModelState.IsValidField(modelStateKey2))
				{
					bindingContext.ModelState.AddModelError(modelStateKey2, exception);
				}
				return;
			}
		}
		string modelStateKey3 = dtoResult.ValidationNode.ModelStateKey;
		if (bindingContext.ModelState.IsValidField(modelStateKey3))
		{
			dtoResult.ValidationNode.Validated += CreateNullCheckFailedHandler(propertyMetadata, obj);
		}
	}

	private static bool RunValidator(ModelValidator validator, ModelBindingContext bindingContext, ModelMetadata propertyMetadata, string modelStateKey)
	{
		bool result = false;
		if (validator != null)
		{
			foreach (ModelValidationResult item in validator.Validate(propertyMetadata, bindingContext.Model))
			{
				bindingContext.ModelState.AddModelError(modelStateKey, item.Message);
				result = true;
			}
		}
		return result;
	}
}
