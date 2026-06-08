using System;
using System.Collections.Generic;

namespace Microsoft.OData.Edm;

public abstract class EdmStructuredType : EdmType, IEdmStructuredType, IEdmType, IEdmElement
{
	private readonly IEdmStructuredType baseStructuredType;

	private readonly List<IEdmProperty> declaredProperties = new List<IEdmProperty>();

	private readonly bool isAbstract;

	private readonly bool isOpen;

	private readonly Cache<EdmStructuredType, IDictionary<string, IEdmProperty>> propertiesDictionary = new Cache<EdmStructuredType, IDictionary<string, IEdmProperty>>();

	private static readonly Func<EdmStructuredType, IDictionary<string, IEdmProperty>> ComputePropertiesDictionaryFunc = (EdmStructuredType me) => me.ComputePropertiesDictionary();

	public bool IsAbstract => isAbstract;

	public bool IsOpen => isOpen;

	public virtual IEnumerable<IEdmProperty> DeclaredProperties => declaredProperties;

	public IEdmStructuredType BaseType => baseStructuredType;

	protected IDictionary<string, IEdmProperty> PropertiesDictionary => propertiesDictionary.GetValue(this, ComputePropertiesDictionaryFunc, null);

	protected EdmStructuredType(bool isAbstract, bool isOpen, IEdmStructuredType baseStructuredType)
	{
		this.isAbstract = isAbstract;
		this.isOpen = isOpen;
		this.baseStructuredType = baseStructuredType;
	}

	public void AddProperty(IEdmProperty property)
	{
		EdmUtil.CheckArgumentNull(property, "property");
		if (!object.ReferenceEquals(this, property.DeclaringType))
		{
			throw new InvalidOperationException(Strings.EdmModel_Validator_Semantic_DeclaringTypeMustBeCorrect(property.Name));
		}
		declaredProperties.Add(property);
		propertiesDictionary.Clear(null);
	}

	public EdmStructuralProperty AddStructuralProperty(string name, EdmPrimitiveTypeKind type)
	{
		EdmStructuralProperty edmStructuralProperty = new EdmStructuralProperty(this, name, EdmCoreModel.Instance.GetPrimitive(type, isNullable: true));
		AddProperty(edmStructuralProperty);
		return edmStructuralProperty;
	}

	public EdmStructuralProperty AddStructuralProperty(string name, EdmPrimitiveTypeKind type, bool isNullable)
	{
		EdmStructuralProperty edmStructuralProperty = new EdmStructuralProperty(this, name, EdmCoreModel.Instance.GetPrimitive(type, isNullable));
		AddProperty(edmStructuralProperty);
		return edmStructuralProperty;
	}

	public EdmStructuralProperty AddStructuralProperty(string name, IEdmTypeReference type)
	{
		EdmStructuralProperty edmStructuralProperty = new EdmStructuralProperty(this, name, type);
		AddProperty(edmStructuralProperty);
		return edmStructuralProperty;
	}

	public EdmStructuralProperty AddStructuralProperty(string name, IEdmTypeReference type, string defaultValue)
	{
		EdmStructuralProperty edmStructuralProperty = new EdmStructuralProperty(this, name, type, defaultValue);
		AddProperty(edmStructuralProperty);
		return edmStructuralProperty;
	}

	public EdmNavigationProperty AddUnidirectionalNavigation(EdmNavigationPropertyInfo propertyInfo)
	{
		EdmUtil.CheckArgumentNull(propertyInfo, "propertyInfo");
		EdmNavigationProperty edmNavigationProperty = EdmNavigationProperty.CreateNavigationProperty(this, propertyInfo);
		AddProperty(edmNavigationProperty);
		return edmNavigationProperty;
	}

	public IEdmProperty FindProperty(string name)
	{
		if (!PropertiesDictionary.TryGetValue(name, out var value))
		{
			return null;
		}
		return value;
	}

	private IDictionary<string, IEdmProperty> ComputePropertiesDictionary()
	{
		Dictionary<string, IEdmProperty> dictionary = new Dictionary<string, IEdmProperty>();
		foreach (IEdmProperty item in this.Properties())
		{
			RegistrationHelper.RegisterProperty(item, item.Name, dictionary);
		}
		return dictionary;
	}
}
