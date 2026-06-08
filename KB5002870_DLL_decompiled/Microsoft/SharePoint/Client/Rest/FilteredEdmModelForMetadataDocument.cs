using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Annotations;

namespace Microsoft.SharePoint.Client.Rest;

internal class FilteredEdmModelForMetadataDocument : IEdmModel, IEdmElement
{
	private IEdmModel m_model;

	private ISet<string> m_excludedTypeFullNames;

	private ProxyContext m_proxyContext;

	private Dictionary<string, FilteredEdmEntityContainer> m_filteredEdmEntityContainer;

	public IEdmDirectValueAnnotationsManager DirectValueAnnotationsManager => m_model.DirectValueAnnotationsManager;

	public IEnumerable<IEdmModel> ReferencedModels => m_model.ReferencedModels;

	public IEnumerable<IEdmSchemaElement> SchemaElements
	{
		get
		{
			IEnumerable<IEdmSchemaElement> elements = m_model.SchemaElements;
			if (elements == null)
			{
				yield break;
			}
			foreach (IEdmSchemaElement element in elements)
			{
				IEdmEntityContainer container = (IEdmEntityContainer)(object)((element is IEdmEntityContainer) ? element : null);
				if (container != null)
				{
					yield return (IEdmSchemaElement)(object)GetFilteredEdmEntityContainer(container);
				}
				else if (!IsEdmSchemaElementExcluded(element))
				{
					yield return element;
				}
			}
		}
	}

	public IEnumerable<IEdmVocabularyAnnotation> VocabularyAnnotations
	{
		get
		{
			IEnumerable<IEdmVocabularyAnnotation> vocabularyAnnotations = m_model.VocabularyAnnotations;
			if (vocabularyAnnotations == null)
			{
				return vocabularyAnnotations;
			}
			return vocabularyAnnotations.Where((IEdmVocabularyAnnotation annotation) => annotation.Target != null && !IsEdmVocabularyAnnotatableExcluded(annotation.Target));
		}
	}

	public FilteredEdmModelForMetadataDocument(IEdmModel model, ISet<string> excludedTypeFullNames, ProxyContext proxyContext)
	{
		if (model == null)
		{
			throw new ArgumentNullException("model");
		}
		if (excludedTypeFullNames == null)
		{
			throw new ArgumentNullException("excludedTypeFullNames");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		m_model = model;
		m_excludedTypeFullNames = excludedTypeFullNames;
		m_proxyContext = proxyContext;
		m_filteredEdmEntityContainer = new Dictionary<string, FilteredEdmEntityContainer>();
	}

	public IEdmEntityContainer FindDeclaredEntityContainer(string name)
	{
		IEdmEntityContainer val = m_model.FindDeclaredEntityContainer(name);
		if (val == null)
		{
			return val;
		}
		return (IEdmEntityContainer)(object)GetFilteredEdmEntityContainer(val);
	}

	public IEnumerable<IEdmFunction> FindDeclaredFunctions(string qualifiedName)
	{
		IEnumerable<IEdmFunction> enumerable = m_model.FindDeclaredFunctions(qualifiedName);
		if (enumerable == null)
		{
			return enumerable;
		}
		return enumerable.Where((IEdmFunction func) => !IsEdmFunctionExcluded(func));
	}

	public IEdmSchemaType FindDeclaredType(string qualifiedName)
	{
		IEdmSchemaType val = m_model.FindDeclaredType(qualifiedName);
		if (IsEdmSchemaElementExcluded((IEdmSchemaElement)(object)val))
		{
			return null;
		}
		return val;
	}

	public IEdmValueTerm FindDeclaredValueTerm(string qualifiedName)
	{
		return m_model.FindDeclaredValueTerm(qualifiedName);
	}

	public IEnumerable<IEdmVocabularyAnnotation> FindDeclaredVocabularyAnnotations(IEdmVocabularyAnnotatable element)
	{
		return m_model.FindDeclaredVocabularyAnnotations(element);
	}

	public IEnumerable<IEdmStructuredType> FindDirectlyDerivedTypes(IEdmStructuredType baseType)
	{
		IEnumerable<IEdmStructuredType> enumerable = m_model.FindDirectlyDerivedTypes(baseType);
		if (enumerable == null)
		{
			return enumerable;
		}
		return enumerable.Where((IEdmStructuredType type) => !IsEdmStructuredTypeExcluded(type));
	}

	private FilteredEdmEntityContainer GetFilteredEdmEntityContainer(IEdmEntityContainer container)
	{
		if (m_filteredEdmEntityContainer.TryGetValue(ExtensionMethods.FullName((IEdmSchemaElement)(object)container), out var value))
		{
			return value;
		}
		value = new FilteredEdmEntityContainer(container, this);
		m_filteredEdmEntityContainer[ExtensionMethods.FullName((IEdmSchemaElement)(object)container)] = value;
		return value;
	}

	private bool IsEdmComplexTypeExcluded(IEdmComplexType type)
	{
		if (m_excludedTypeFullNames.Contains(ExtensionMethods.FullName((IEdmSchemaElement)(object)type)))
		{
			m_proxyContext.ServiceHost.SendTraceTag(6625375u, TraceLevel.Verbose, "ComplexType {0} is excluded", ExtensionMethods.FullName((IEdmSchemaElement)(object)type));
			return true;
		}
		return false;
	}

	private bool IsEdmEntityTypeExcluded(IEdmEntityType type)
	{
		if (m_excludedTypeFullNames.Contains(ExtensionMethods.FullName((IEdmSchemaElement)(object)type)))
		{
			m_proxyContext.ServiceHost.SendTraceTag(6625376u, TraceLevel.Verbose, "EntityType {0} is excluded", ExtensionMethods.FullName((IEdmSchemaElement)(object)type));
			return true;
		}
		return false;
	}

	private bool IsTypeDefinitionExcluded(IEdmSchemaElement elem)
	{
		if (m_excludedTypeFullNames.Contains(ExtensionMethods.FullName(elem)))
		{
			m_proxyContext.ServiceHost.SendTraceTag(6625377u, TraceLevel.Verbose, "Type {0} is excluded", ExtensionMethods.FullName(elem));
			return true;
		}
		return false;
	}

	private bool IsEdmSchemaElementExcluded(IEdmSchemaElement elem)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if ((int)elem.SchemaElementKind == 1)
		{
			return IsTypeDefinitionExcluded(elem);
		}
		if ((int)elem.SchemaElementKind == 2)
		{
			IEdmFunction val = (IEdmFunction)(object)((elem is IEdmFunction) ? elem : null);
			if (val != null)
			{
				return IsEdmFunctionExcluded(val);
			}
		}
		return false;
	}

	private bool IsEdmFunctionExcluded(IEdmFunction func)
	{
		if (((IEdmFunctionBase)func).ReturnType != null && IsEdmTypeReferenceExcluded(((IEdmFunctionBase)func).ReturnType))
		{
			m_proxyContext.ServiceHost.SendTraceTag(6625412u, TraceLevel.Verbose, "Func {0} is excluded", ExtensionMethods.FullName((IEdmSchemaElement)(object)func));
			return true;
		}
		foreach (IEdmFunctionParameter parameter in ((IEdmFunctionBase)func).Parameters)
		{
			if (IsEdmTypeReferenceExcluded(parameter.Type))
			{
				m_proxyContext.ServiceHost.SendTraceTag(6625413u, TraceLevel.Verbose, "Func {0} is excluded", ExtensionMethods.FullName((IEdmSchemaElement)(object)func));
				return true;
			}
		}
		return false;
	}

	private bool IsEdmVocabularyAnnotatableExcluded(IEdmVocabularyAnnotatable annotatable)
	{
		IEdmSchemaElement val = (IEdmSchemaElement)(object)((annotatable is IEdmSchemaElement) ? annotatable : null);
		if (val != null)
		{
			return IsEdmSchemaElementExcluded(val);
		}
		IEdmFunction val2 = (IEdmFunction)(object)((annotatable is IEdmFunction) ? annotatable : null);
		if (val2 != null)
		{
			return IsEdmFunctionExcluded(val2);
		}
		return false;
	}

	private bool IsEdmStructuredTypeExcluded(IEdmStructuredType type)
	{
		IEdmComplexType val = (IEdmComplexType)(object)((type is IEdmComplexType) ? type : null);
		if (val != null)
		{
			return IsEdmComplexTypeExcluded(val);
		}
		IEdmEntityType val2 = (IEdmEntityType)(object)((type is IEdmEntityType) ? type : null);
		if (val2 != null)
		{
			return IsEdmEntityTypeExcluded(val2);
		}
		return false;
	}

	private bool IsEdmTypeReferenceExcluded(IEdmTypeReference typeRef)
	{
		IEdmCollectionTypeReference val = (IEdmCollectionTypeReference)(object)((typeRef is IEdmCollectionTypeReference) ? typeRef : null);
		if (val != null)
		{
			return IsEdmTypeReferenceExcluded(ExtensionMethods.ElementType(val));
		}
		return m_excludedTypeFullNames.Contains(ExtensionMethods.FullName(typeRef));
	}

	internal bool IsEdmEntityContainerElementExcluded(IEdmEntityContainerElement element)
	{
		IEdmEntitySet val = (IEdmEntitySet)(object)((element is IEdmEntitySet) ? element : null);
		if (val != null)
		{
			return IsEdmEntitySetExcluded(val);
		}
		IEdmFunctionImport val2 = (IEdmFunctionImport)(object)((element is IEdmFunctionImport) ? element : null);
		if (val2 != null)
		{
			return IsEdmFunctionImportExcluded(val2);
		}
		return false;
	}

	internal bool IsEdmEntitySetExcluded(IEdmEntitySet set)
	{
		return IsEdmEntityTypeExcluded(set.ElementType);
	}

	internal bool IsEdmFunctionImportExcluded(IEdmFunctionImport func)
	{
		if (((IEdmFunctionBase)func).ReturnType != null && IsEdmTypeReferenceExcluded(((IEdmFunctionBase)func).ReturnType))
		{
			m_proxyContext.ServiceHost.SendTraceTag(6625414u, TraceLevel.Verbose, "FuncImport {0} is excluded", ((IEdmNamedElement)func).Name);
			return true;
		}
		if (((IEdmFunctionBase)func).Parameters != null)
		{
			foreach (IEdmFunctionParameter parameter in ((IEdmFunctionBase)func).Parameters)
			{
				if (IsEdmTypeReferenceExcluded(parameter.Type))
				{
					m_proxyContext.ServiceHost.SendTraceTag(6625415u, TraceLevel.Verbose, "FuncImport {0} is excluded", ((IEdmNamedElement)func).Name);
					return true;
				}
			}
		}
		string namespaceFromGlobalFunctionImportName = ODataUtility.GetNamespaceFromGlobalFunctionImportName(((IEdmNamedElement)func).Name);
		if (m_excludedTypeFullNames.Contains(namespaceFromGlobalFunctionImportName))
		{
			m_proxyContext.ServiceHost.SendTraceTag(6625416u, TraceLevel.Verbose, "FuncImport {0} is excluded", ((IEdmNamedElement)func).Name);
			return true;
		}
		return false;
	}
}
