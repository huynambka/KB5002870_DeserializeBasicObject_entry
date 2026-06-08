using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Runtime.CompilerServices;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Validation;

public class DefaultBodyModelValidator : IBodyModelValidator
{
	private interface IKeyBuilder
	{
		string AppendTo(string prefix);
	}

	private class PropertyScope : IKeyBuilder
	{
		public string PropertyName { get; set; }

		public string AppendTo(string prefix)
		{
			return ModelBindingHelper.CreatePropertyModelName(prefix, PropertyName);
		}
	}

	private class ElementScope : IKeyBuilder
	{
		public int Index { get; set; }

		public string AppendTo(string prefix)
		{
			return ModelBindingHelper.CreateIndexModelName(prefix, Index);
		}
	}

	private class ValidationContext
	{
		public ModelMetadataProvider MetadataProvider { get; set; }

		public HttpActionContext ActionContext { get; set; }

		public IModelValidatorCache ValidatorCache { get; set; }

		public ModelStateDictionary ModelState { get; set; }

		public HashSet<object> Visited { get; set; }

		public Stack<IKeyBuilder> KeyBuilders { get; set; }

		public string RootPrefix { get; set; }
	}

	public bool Validate(object model, Type type, ModelMetadataProvider metadataProvider, HttpActionContext actionContext, string keyPrefix)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (metadataProvider == null)
		{
			throw Error.ArgumentNull("metadataProvider");
		}
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		if (model != null && !ShouldValidateType(model.GetType()))
		{
			return true;
		}
		ModelValidatorProvider[] array = actionContext.GetValidatorProviders().ToArray();
		if (array == null || array.Length == 0)
		{
			return true;
		}
		ModelMetadata metadataForType = metadataProvider.GetMetadataForType(() => model, type);
		ValidationContext validationContext = new ValidationContext();
		validationContext.MetadataProvider = metadataProvider;
		validationContext.ActionContext = actionContext;
		validationContext.ValidatorCache = actionContext.GetValidatorCache();
		validationContext.ModelState = actionContext.ModelState;
		validationContext.Visited = new HashSet<object>(ReferenceEqualityComparer.Instance);
		validationContext.KeyBuilders = new Stack<IKeyBuilder>();
		validationContext.RootPrefix = keyPrefix;
		ValidationContext validationContext2 = validationContext;
		return ValidateNodeAndChildren(metadataForType, validationContext2, null, null);
	}

	public virtual bool ShouldValidateType(Type type)
	{
		return !MediaTypeFormatterCollection.IsTypeExcludedFromValidation(type);
	}

	private bool ValidateNodeAndChildren(ModelMetadata metadata, ValidationContext validationContext, object container, IEnumerable<ModelValidator> validators)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		object obj = null;
		try
		{
			obj = metadata.Model;
		}
		catch
		{
			return true;
		}
		bool flag = true;
		if (validators == null)
		{
			validators = validationContext.ActionContext.GetValidators(metadata, validationContext.ValidatorCache);
		}
		if (obj == null)
		{
			return ShallowValidate(metadata, validationContext, container, validators);
		}
		Type type = obj.GetType();
		if (TypeHelper.IsSimpleType(type) || !ShouldValidateType(type))
		{
			return ShallowValidate(metadata, validationContext, container, validators);
		}
		if (validationContext.Visited.Contains(obj))
		{
			return true;
		}
		validationContext.Visited.Add(obj);
		flag = ((obj is IEnumerable model) ? ValidateElements(model, validationContext) : ValidateProperties(metadata, validationContext));
		if (flag)
		{
			flag = ShallowValidate(metadata, validationContext, container, validators);
		}
		validationContext.Visited.Remove(obj);
		return flag;
	}

	private bool ValidateProperties(ModelMetadata metadata, ValidationContext validationContext)
	{
		bool result = true;
		PropertyScope propertyScope = new PropertyScope();
		validationContext.KeyBuilders.Push(propertyScope);
		foreach (ModelMetadata metadataForProperty in validationContext.MetadataProvider.GetMetadataForProperties(metadata.Model, metadata.RealModelType))
		{
			propertyScope.PropertyName = metadataForProperty.PropertyName;
			if (!ValidateNodeAndChildren(metadataForProperty, validationContext, metadata.Model, null))
			{
				result = false;
			}
		}
		validationContext.KeyBuilders.Pop();
		return result;
	}

	private bool ValidateElements(IEnumerable model, ValidationContext validationContext)
	{
		bool result = true;
		Type elementType = GetElementType(model.GetType());
		ModelMetadata metadataForType = validationContext.MetadataProvider.GetMetadataForType(null, elementType);
		ElementScope elementScope = new ElementScope();
		elementScope.Index = 0;
		ElementScope elementScope2 = elementScope;
		validationContext.KeyBuilders.Push(elementScope2);
		IEnumerable<ModelValidator> validators = validationContext.ActionContext.GetValidators(metadataForType, validationContext.ValidatorCache);
		bool flag = validators.Any();
		foreach (object item in model)
		{
			if (item != null || flag)
			{
				metadataForType.Model = item;
				if (!ValidateNodeAndChildren(metadataForType, validationContext, model, validators))
				{
					result = false;
				}
			}
			elementScope2.Index++;
		}
		validationContext.KeyBuilders.Pop();
		return result;
	}

	private static bool ShallowValidate(ModelMetadata metadata, ValidationContext validationContext, object container, IEnumerable<ModelValidator> validators)
	{
		bool result = true;
		string text = null;
		if (validators is ICollection { Count: 0 })
		{
			return result;
		}
		foreach (ModelValidator validator in validators)
		{
			foreach (ModelValidationResult item in validator.Validate(metadata, container))
			{
				if (text == null)
				{
					text = validationContext.RootPrefix;
					foreach (IKeyBuilder item2 in validationContext.KeyBuilders.Reverse())
					{
						text = item2.AppendTo(text);
					}
				}
				string key = ModelBindingHelper.CreatePropertyModelName(text, item.MemberName);
				validationContext.ModelState.AddModelError(key, item.Message);
				result = false;
			}
		}
		return result;
	}

	private static Type GetElementType(Type type)
	{
		if (type.IsArray)
		{
			return type.GetElementType();
		}
		Type[] interfaces = type.GetInterfaces();
		foreach (Type type2 in interfaces)
		{
			if (type2.IsGenericType && type2.GetGenericTypeDefinition() == typeof(IEnumerable<>))
			{
				return type2.GetGenericArguments()[0];
			}
		}
		return typeof(object);
	}
}
