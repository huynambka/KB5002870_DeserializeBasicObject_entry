using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;

namespace System.Web.Http.Validation;

public sealed class ModelValidationNode
{
	private IEnumerable<ModelValidator> _validators;

	private readonly List<ModelValidationNode> _childNodes;

	public ICollection<ModelValidationNode> ChildNodes => _childNodes;

	public ModelMetadata ModelMetadata { get; private set; }

	public string ModelStateKey { get; private set; }

	public bool ValidateAllProperties { get; set; }

	public bool SuppressValidation { get; set; }

	public event EventHandler<ModelValidatedEventArgs> Validated;

	public event EventHandler<ModelValidatingEventArgs> Validating;

	public ModelValidationNode(ModelMetadata modelMetadata, string modelStateKey)
		: this(modelMetadata, modelStateKey, null)
	{
	}

	public ModelValidationNode(ModelMetadata modelMetadata, string modelStateKey, IEnumerable<ModelValidationNode> childNodes)
	{
		if (modelMetadata == null)
		{
			throw Error.ArgumentNull("modelMetadata");
		}
		if (modelStateKey == null)
		{
			throw Error.ArgumentNull("modelStateKey");
		}
		ModelMetadata = modelMetadata;
		ModelStateKey = modelStateKey;
		_childNodes = ((childNodes != null) ? childNodes.ToList() : new List<ModelValidationNode>());
	}

	public void CombineWith(ModelValidationNode otherNode)
	{
		if (otherNode != null && !otherNode.SuppressValidation)
		{
			Validated += otherNode.Validated;
			Validating += otherNode.Validating;
			List<ModelValidationNode> childNodes = otherNode._childNodes;
			for (int i = 0; i < childNodes.Count; i++)
			{
				ModelValidationNode item = childNodes[i];
				_childNodes.Add(item);
			}
		}
	}

	private void OnValidated(ModelValidatedEventArgs e)
	{
		this.Validated?.Invoke(this, e);
	}

	private void OnValidating(ModelValidatingEventArgs e)
	{
		this.Validating?.Invoke(this, e);
	}

	private object TryConvertContainerToMetadataType(ModelValidationNode parentNode)
	{
		if (parentNode != null)
		{
			object model = parentNode.ModelMetadata.Model;
			if (model != null)
			{
				Type containerType = ModelMetadata.ContainerType;
				if (containerType != null && containerType.IsInstanceOfType(model))
				{
					return model;
				}
			}
		}
		return null;
	}

	public void Validate(HttpActionContext actionContext)
	{
		Validate(actionContext, null);
	}

	public void Validate(HttpActionContext actionContext, ModelValidationNode parentNode)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		if (!SuppressValidation)
		{
			ModelValidatingEventArgs e = new ModelValidatingEventArgs(actionContext, parentNode);
			OnValidating(e);
			if (!e.Cancel)
			{
				ValidateChildren(actionContext);
				ValidateThis(actionContext, parentNode);
				ModelValidatedEventArgs e2 = new ModelValidatedEventArgs(actionContext, parentNode);
				OnValidated(e2);
			}
		}
	}

	private void ValidateChildren(HttpActionContext actionContext)
	{
		for (int i = 0; i < _childNodes.Count; i++)
		{
			ModelValidationNode modelValidationNode = _childNodes[i];
			modelValidationNode.Validate(actionContext, this);
		}
		if (ValidateAllProperties)
		{
			ValidateProperties(actionContext);
		}
	}

	private void ValidateProperties(HttpActionContext actionContext)
	{
		ModelStateDictionary modelState = actionContext.ModelState;
		object model = ModelMetadata.Model;
		ModelMetadata metadataForType = actionContext.GetMetadataProvider().GetMetadataForType(() => model, ModelMetadata.ModelType);
		foreach (ModelMetadata property in metadataForType.Properties)
		{
			string text = ModelBindingHelper.CreatePropertyModelName(ModelStateKey, property.PropertyName);
			if (!modelState.IsValidField(text))
			{
				continue;
			}
			foreach (ModelValidator validator in actionContext.GetValidators(property))
			{
				foreach (ModelValidationResult item in validator.Validate(property, model))
				{
					string key = ModelBindingHelper.CreatePropertyModelName(text, item.MemberName);
					modelState.AddModelError(key, item.Message);
				}
			}
		}
	}

	private void ValidateThis(HttpActionContext actionContext, ModelValidationNode parentNode)
	{
		ModelStateDictionary modelState = actionContext.ModelState;
		if (!modelState.IsValidField(ModelStateKey))
		{
			return;
		}
		if (parentNode == null && ModelMetadata.Model == null)
		{
			string key = ModelBindingHelper.CreatePropertyModelName(ModelStateKey, ModelMetadata.GetDisplayName());
			modelState.AddModelError(key, SRResources.Validation_ValueNotFound);
			return;
		}
		_validators = actionContext.GetValidators(ModelMetadata);
		object container = TryConvertContainerToMetadataType(parentNode);
		ModelValidator[] array = _validators.AsArray();
		foreach (ModelValidator modelValidator in array)
		{
			foreach (ModelValidationResult item in modelValidator.Validate(ModelMetadata, container))
			{
				string key2 = ModelBindingHelper.CreatePropertyModelName(ModelStateKey, item.MemberName);
				modelState.AddModelError(key2, item.Message);
			}
		}
	}
}
