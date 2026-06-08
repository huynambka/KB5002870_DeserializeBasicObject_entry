using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Vocabularies;
using Microsoft.OData.Edm.Vocabularies.Community.V1;
using Microsoft.OData.Edm.Vocabularies.V1;

namespace Microsoft.OData.Edm;

public abstract class EdmModelBase : EdmElement, IEdmModel, IEdmElement
{
	private readonly List<IEdmModel> referencedEdmModels;

	private readonly IEdmDirectValueAnnotationsManager annotationsManager;

	private readonly Dictionary<string, IEdmEntityContainer> containersDictionary = new Dictionary<string, IEdmEntityContainer>();

	private readonly Dictionary<string, IEdmSchemaType> schemaTypeDictionary = new Dictionary<string, IEdmSchemaType>();

	private readonly Dictionary<string, IEdmTerm> termDictionary = new Dictionary<string, IEdmTerm>();

	private readonly Dictionary<string, IList<IEdmOperation>> functionDictionary = new Dictionary<string, IList<IEdmOperation>>();

	public abstract IEnumerable<IEdmSchemaElement> SchemaElements { get; }

	public abstract IEnumerable<string> DeclaredNamespaces { get; }

	public virtual IEnumerable<IEdmVocabularyAnnotation> VocabularyAnnotations => Enumerable.Empty<IEdmVocabularyAnnotation>();

	public IEnumerable<IEdmModel> ReferencedModels => referencedEdmModels;

	public IEdmDirectValueAnnotationsManager DirectValueAnnotationsManager => annotationsManager;

	public IEdmEntityContainer EntityContainer => containersDictionary.Values.FirstOrDefault();

	protected EdmModelBase(IEnumerable<IEdmModel> referencedModels, IEdmDirectValueAnnotationsManager annotationsManager)
	{
		EdmUtil.CheckArgumentNull(referencedModels, "referencedModels");
		EdmUtil.CheckArgumentNull(annotationsManager, "annotationsManager");
		referencedEdmModels = new List<IEdmModel>(referencedModels);
		referencedEdmModels.Add(EdmCoreModel.Instance);
		if (CoreVocabularyModel.Instance != null)
		{
			referencedEdmModels.Add(CoreVocabularyModel.Instance);
		}
		if (!CoreVocabularyModel.IsInitializing && CapabilitiesVocabularyModel.Instance != null)
		{
			referencedEdmModels.Add(CapabilitiesVocabularyModel.Instance);
		}
		if (AlternateKeysVocabularyModel.Instance != null)
		{
			referencedEdmModels.Add(AlternateKeysVocabularyModel.Instance);
		}
		this.annotationsManager = annotationsManager;
	}

	public IEdmSchemaType FindDeclaredType(string qualifiedName)
	{
		schemaTypeDictionary.TryGetValue(qualifiedName, out var value);
		return value;
	}

	public IEdmTerm FindDeclaredTerm(string qualifiedName)
	{
		termDictionary.TryGetValue(qualifiedName, out var value);
		return value;
	}

	public IEnumerable<IEdmOperation> FindDeclaredOperations(string qualifiedName)
	{
		if (functionDictionary.TryGetValue(qualifiedName, out var value))
		{
			return value;
		}
		return Enumerable.Empty<IEdmOperation>();
	}

	public virtual IEnumerable<IEdmOperation> FindDeclaredBoundOperations(IEdmType bindingType)
	{
		foreach (IList<IEdmOperation> operations in functionDictionary.Values.Distinct())
		{
			foreach (IEdmOperation item in operations.Where((IEdmOperation o) => o.IsBound && o.Parameters.Any() && o.HasEquivalentBindingType(bindingType)))
			{
				yield return item;
			}
		}
	}

	public virtual IEnumerable<IEdmOperation> FindDeclaredBoundOperations(string qualifiedName, IEdmType bindingType)
	{
		return from o in FindDeclaredOperations(qualifiedName)
			where o.IsBound && o.Parameters.Any() && o.HasEquivalentBindingType(bindingType)
			select o;
	}

	public virtual IEnumerable<IEdmVocabularyAnnotation> FindDeclaredVocabularyAnnotations(IEdmVocabularyAnnotatable element)
	{
		return Enumerable.Empty<IEdmVocabularyAnnotation>();
	}

	public abstract IEnumerable<IEdmStructuredType> FindDirectlyDerivedTypes(IEdmStructuredType baseType);

	protected void RegisterElement(IEdmSchemaElement element)
	{
		EdmUtil.CheckArgumentNull(element, "element");
		RegistrationHelper.RegisterSchemaElement(element, schemaTypeDictionary, termDictionary, functionDictionary, containersDictionary);
	}

	protected void AddReferencedModel(IEdmModel model)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		referencedEdmModels.Add(model);
	}
}
