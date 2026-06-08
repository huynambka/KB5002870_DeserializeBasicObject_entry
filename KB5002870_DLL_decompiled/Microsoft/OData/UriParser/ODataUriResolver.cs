using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public class ODataUriResolver
{
	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	private static readonly ODataUriResolver Default = new ODataUriResolver();

	private TypeFacetsPromotionRules typeFacetsPromotionRules = new TypeFacetsPromotionRules();

	public virtual bool EnableCaseInsensitive { get; set; }

	public TypeFacetsPromotionRules TypeFacetsPromotionRules
	{
		get
		{
			return typeFacetsPromotionRules;
		}
		set
		{
			typeFacetsPromotionRules = value;
		}
	}

	public virtual void PromoteBinaryOperandTypes(BinaryOperatorKind binaryOperatorKind, ref SingleValueNode leftNode, ref SingleValueNode rightNode, out IEdmTypeReference typeReference)
	{
		typeReference = null;
		BinaryOperatorBinder.PromoteOperandTypes(binaryOperatorKind, ref leftNode, ref rightNode, typeFacetsPromotionRules);
	}

	public virtual IEdmNavigationSource ResolveNavigationSource(IEdmModel model, string identifier)
	{
		if (EnableCaseInsensitive)
		{
			IEdmEntityContainer entityContainer = model.EntityContainer;
			if (entityContainer == null)
			{
				return null;
			}
			List<IEdmNavigationSource> list = (from source in entityContainer.Elements.OfType<IEdmNavigationSource>()
				where string.Equals(identifier, ((IEdmNamedElement)source).Name, StringComparison.OrdinalIgnoreCase)
				select source).ToList();
			if (list.Count == 1)
			{
				return list.Single();
			}
			if (list.Count > 1)
			{
				throw new ODataException(Strings.UriParserMetadata_MultipleMatchingNavigationSourcesFound(identifier));
			}
		}
		return ExtensionMethods.FindDeclaredNavigationSource(model, identifier);
	}

	public virtual IEdmProperty ResolveProperty(IEdmStructuredType type, string propertyName)
	{
		if (EnableCaseInsensitive)
		{
			List<IEdmProperty> list = (from _ in ExtensionMethods.Properties(type)
				where string.Equals(propertyName, ((IEdmNamedElement)_).Name, StringComparison.OrdinalIgnoreCase)
				select _).ToList();
			if (list.Count == 1)
			{
				return list.Single();
			}
			if (list.Count > 1)
			{
				throw new ODataException(Strings.UriParserMetadata_MultipleMatchingPropertiesFound(propertyName, ExtensionMethods.FullTypeName((IEdmType)(object)type)));
			}
		}
		return type.FindProperty(propertyName);
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "IEdmModel.FindType is allowed here and all other places should call this method to get to the type.")]
	public virtual IEdmSchemaType ResolveType(IEdmModel model, string typeName)
	{
		if (EnableCaseInsensitive)
		{
			List<IEdmSchemaType> list = (from _ in model.SchemaElements.OfType<IEdmSchemaType>()
				where string.Equals(typeName, ExtensionMethods.FullName((IEdmSchemaElement)(object)_), StringComparison.OrdinalIgnoreCase)
				select _).ToList();
			if (list.Count == 1)
			{
				return list.Single();
			}
			if (list.Count > 1)
			{
				throw new ODataException(Strings.UriParserMetadata_MultipleMatchingTypesFound(typeName));
			}
		}
		return ExtensionMethods.FindType(model, typeName);
	}

	public virtual IEnumerable<IEdmOperation> ResolveBoundOperations(IEdmModel model, string identifier, IEdmType bindingType)
	{
		if (EnableCaseInsensitive)
		{
			return from operation in model.SchemaElements.OfType<IEdmOperation>()
				where string.Equals(identifier, ExtensionMethods.FullName((IEdmSchemaElement)(object)operation), StringComparison.OrdinalIgnoreCase) && operation.IsBound && operation.Parameters.Any() && ExtensionMethods.HasEquivalentBindingType(operation, bindingType)
				select operation;
		}
		return ExtensionMethods.FindBoundOperations(model, identifier, bindingType);
	}

	public virtual IEnumerable<IEdmOperation> ResolveUnboundOperations(IEdmModel model, string identifier)
	{
		if (EnableCaseInsensitive)
		{
			return from operation in model.SchemaElements.OfType<IEdmOperation>()
				where string.Equals(identifier, ExtensionMethods.FullName((IEdmSchemaElement)(object)operation), StringComparison.OrdinalIgnoreCase) && !operation.IsBound
				select operation;
		}
		return ExtensionMethods.FindOperations(model, identifier);
	}

	public virtual IEnumerable<IEdmOperationImport> ResolveOperationImports(IEdmModel model, string identifier)
	{
		if (EnableCaseInsensitive)
		{
			IEdmEntityContainer entityContainer = model.EntityContainer;
			if (entityContainer == null)
			{
				return null;
			}
			return from source in entityContainer.Elements.OfType<IEdmOperationImport>()
				where string.Equals(identifier, ((IEdmNamedElement)source).Name, StringComparison.OrdinalIgnoreCase)
				select source;
		}
		return ExtensionMethods.FindDeclaredOperationImports(model, identifier);
	}

	public virtual IDictionary<IEdmOperationParameter, SingleValueNode> ResolveOperationParameters(IEdmOperation operation, IDictionary<string, SingleValueNode> input)
	{
		Dictionary<IEdmOperationParameter, SingleValueNode> dictionary = new Dictionary<IEdmOperationParameter, SingleValueNode>(EqualityComparer<IEdmOperationParameter>.Default);
		foreach (KeyValuePair<string, SingleValueNode> item in input)
		{
			IEdmOperationParameter val = null;
			val = ((!EnableCaseInsensitive) ? operation.FindParameter(item.Key) : ResolveOpearationParameterNameCaseInsensitive(operation, item.Key));
			if (val == null)
			{
				throw new ODataException(Strings.ODataParameterWriterCore_ParameterNameNotFoundInOperation(item.Key, ((IEdmNamedElement)operation).Name));
			}
			dictionary.Add(val, item.Value);
		}
		return dictionary;
	}

	public virtual IEnumerable<KeyValuePair<string, object>> ResolveKeys(IEdmEntityType type, IList<string> positionalValues, Func<IEdmTypeReference, string, object> convertFunc)
	{
		List<IEdmStructuralProperty> list = ExtensionMethods.Key(type).ToList();
		List<KeyValuePair<string, object>> list2 = new List<KeyValuePair<string, object>>(positionalValues.Count);
		for (int i = 0; i < list.Count; i++)
		{
			string arg = positionalValues[i];
			IEdmProperty val = (IEdmProperty)(object)list[i];
			object obj = convertFunc(val.Type, arg);
			if (obj == null)
			{
				throw ExceptionUtil.CreateSyntaxError();
			}
			list2.Add(new KeyValuePair<string, object>(((IEdmNamedElement)val).Name, obj));
		}
		return list2;
	}

	public virtual IEnumerable<KeyValuePair<string, object>> ResolveKeys(IEdmEntityType type, IDictionary<string, string> namedValues, Func<IEdmTypeReference, string, object> convertFunc)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
		List<IEdmStructuralProperty> list = ExtensionMethods.Key(type).ToList();
		foreach (IEdmStructuralProperty property in list)
		{
			string value;
			if (EnableCaseInsensitive)
			{
				List<string> list2 = namedValues.Keys.Where((string key) => string.Equals(((IEdmNamedElement)property).Name, key, StringComparison.OrdinalIgnoreCase)).ToList();
				if (list2.Count > 1)
				{
					throw new ODataException(Strings.UriParserMetadata_MultipleMatchingKeysFound(((IEdmNamedElement)property).Name));
				}
				if (list2.Count == 0)
				{
					throw ExceptionUtil.CreateSyntaxError();
				}
				value = namedValues[list2.Single()];
			}
			else if (!namedValues.TryGetValue(((IEdmNamedElement)property).Name, out value))
			{
				throw ExceptionUtil.CreateSyntaxError();
			}
			object obj = convertFunc(((IEdmProperty)property).Type, value);
			if (obj == null)
			{
				throw ExceptionUtil.CreateSyntaxError();
			}
			dictionary[((IEdmNamedElement)property).Name] = obj;
		}
		return dictionary;
	}

	internal static IEdmOperationParameter ResolveOpearationParameterNameCaseInsensitive(IEdmOperation operation, string identifier)
	{
		List<IEdmOperationParameter> list = operation.Parameters.Where((IEdmOperationParameter parameter) => string.Equals(identifier, ((IEdmNamedElement)parameter).Name, StringComparison.OrdinalIgnoreCase)).ToList();
		if (list.Count > 1)
		{
			throw new ODataException(Strings.UriParserMetadata_MultipleMatchingParametersFound(identifier));
		}
		if (list.Count == 1)
		{
			return list.Single();
		}
		return null;
	}

	internal static ODataUriResolver GetUriResolver(IServiceProvider container)
	{
		if (container == null)
		{
			return Default;
		}
		return container.GetRequiredService<ODataUriResolver>();
	}
}
