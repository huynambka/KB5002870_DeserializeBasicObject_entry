using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal abstract class CsdlSemanticsNavigationSource : CsdlSemanticsElement, IEdmNavigationSource, IEdmNamedElement, IEdmElement
{
	[SuppressMessage("StyleCop.CSharp.NamingRules", "SA1304:NonPrivateReadonlyFieldsMustBeginWithUpperCaseLetter", Justification = "protected field in internal class.")]
	protected readonly CsdlAbstractNavigationSource navigationSource;

	[SuppressMessage("StyleCop.CSharp.NamingRules", "SA1304:NonPrivateReadonlyFieldsMustBeginWithUpperCaseLetter", Justification = "protected field in internal class.")]
	protected readonly CsdlSemanticsEntityContainer container;

	[SuppressMessage("StyleCop.CSharp.NamingRules", "SA1304:NonPrivateReadonlyFieldsMustBeginWithUpperCaseLetter", Justification = "protected field in internal class.")]
	protected readonly IEdmPathExpression path;

	[SuppressMessage("StyleCop.CSharp.NamingRules", "SA1304:NonPrivateReadonlyFieldsMustBeginWithUpperCaseLetter", Justification = "protected field in internal class.")]
	protected readonly Cache<CsdlSemanticsNavigationSource, IEdmEntityType> typeCache = new Cache<CsdlSemanticsNavigationSource, IEdmEntityType>();

	protected static readonly Func<CsdlSemanticsNavigationSource, IEdmEntityType> ComputeElementTypeFunc = (CsdlSemanticsNavigationSource me) => me.ComputeElementType();

	private readonly Cache<CsdlSemanticsNavigationSource, IEnumerable<IEdmNavigationPropertyBinding>> navigationTargetsCache = new Cache<CsdlSemanticsNavigationSource, IEnumerable<IEdmNavigationPropertyBinding>>();

	private static readonly Func<CsdlSemanticsNavigationSource, IEnumerable<IEdmNavigationPropertyBinding>> ComputeNavigationTargetsFunc = (CsdlSemanticsNavigationSource me) => me.ComputeNavigationTargets();

	private readonly Dictionary<IEdmNavigationProperty, IEdmContainedEntitySet> containedNavigationPropertyCache = new Dictionary<IEdmNavigationProperty, IEdmContainedEntitySet>();

	private readonly Dictionary<IEdmNavigationProperty, IEdmUnknownEntitySet> unknownNavigationPropertyCache = new Dictionary<IEdmNavigationProperty, IEdmUnknownEntitySet>();

	public override CsdlSemanticsModel Model => container.Model;

	public IEdmEntityContainer Container => container;

	public override CsdlElement Element => navigationSource;

	public string Name => navigationSource.Name;

	public IEdmPathExpression Path => path;

	public abstract IEdmType Type { get; }

	public abstract EdmContainerElementKind ContainerElementKind { get; }

	public IEnumerable<IEdmNavigationPropertyBinding> NavigationPropertyBindings => navigationTargetsCache.GetValue(this, ComputeNavigationTargetsFunc, null);

	public CsdlSemanticsNavigationSource(CsdlSemanticsEntityContainer container, CsdlAbstractNavigationSource navigationSource)
		: base(navigationSource)
	{
		this.container = container;
		this.navigationSource = navigationSource;
		path = new EdmPathExpression(this.navigationSource.Name);
	}

	public IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty property, IEdmPathExpression bindingPath)
	{
		EdmUtil.CheckArgumentNull(property, "property");
		if (!property.ContainsTarget && bindingPath != null)
		{
			foreach (IEdmNavigationPropertyBinding navigationPropertyBinding in NavigationPropertyBindings)
			{
				if (navigationPropertyBinding.NavigationProperty == property && navigationPropertyBinding.Path.Path == bindingPath.Path)
				{
					return navigationPropertyBinding.Target;
				}
			}
		}
		else if (property.ContainsTarget)
		{
			return EdmUtil.DictionaryGetOrUpdate(containedNavigationPropertyCache, property, (IEdmNavigationProperty navProperty) => new EdmContainedEntitySet(this, navProperty));
		}
		return EdmUtil.DictionaryGetOrUpdate(unknownNavigationPropertyCache, property, (IEdmNavigationProperty navProperty) => new EdmUnknownEntitySet(this, navProperty));
	}

	public IEdmNavigationSource FindNavigationTarget(IEdmNavigationProperty navigationProperty)
	{
		IEdmPathExpression bindingPath = ((!Type.AsElementType().IsOrInheritsFrom(navigationProperty.DeclaringType)) ? new EdmPathExpression(navigationProperty.DeclaringType.FullTypeName(), navigationProperty.Name) : new EdmPathExpression(navigationProperty.Name));
		return FindNavigationTarget(navigationProperty, bindingPath);
	}

	public IEnumerable<IEdmNavigationPropertyBinding> FindNavigationPropertyBindings(IEdmNavigationProperty navigationProperty)
	{
		if (!navigationProperty.ContainsTarget)
		{
			return NavigationPropertyBindings.Where((IEdmNavigationPropertyBinding targetMapping) => targetMapping.NavigationProperty == navigationProperty).ToList();
		}
		return null;
	}

	protected override IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, container.Context);
	}

	protected abstract IEdmEntityType ComputeElementType();

	private IEnumerable<IEdmNavigationPropertyBinding> ComputeNavigationTargets()
	{
		return navigationSource.NavigationPropertyBindings.Select(CreateSemanticMappingForBinding).ToList();
	}

	private IEdmNavigationPropertyBinding CreateSemanticMappingForBinding(CsdlNavigationPropertyBinding binding)
	{
		IEdmNavigationProperty navigationProperty = ResolveNavigationPropertyPathForBinding(binding);
		IEdmNavigationSource edmNavigationSource = Container.FindEntitySetExtended(binding.Target);
		if (edmNavigationSource == null)
		{
			edmNavigationSource = Container.FindSingletonExtended(binding.Target);
			if (edmNavigationSource == null)
			{
				edmNavigationSource = new UnresolvedEntitySet(binding.Target, Container, binding.Location);
			}
		}
		return new EdmNavigationPropertyBinding(navigationProperty, edmNavigationSource, new EdmPathExpression(binding.Path));
	}

	private IEdmNavigationProperty ResolveNavigationPropertyPathForBinding(CsdlNavigationPropertyBinding binding)
	{
		string[] array = binding.Path.Split('/');
		IEdmStructuredType edmStructuredType = typeCache.GetValue(this, ComputeElementTypeFunc, null);
		for (int i = 0; i < array.Length - 1; i++)
		{
			string text = array[i];
			if (text.IndexOf('.') < 0)
			{
				IEdmProperty edmProperty = edmStructuredType.FindProperty(text);
				if (edmProperty == null)
				{
					return new UnresolvedNavigationPropertyPath(edmStructuredType, binding.Path, binding.Location);
				}
				if (edmProperty is IEdmNavigationProperty { ContainsTarget: false })
				{
					return new UnresolvedNavigationPropertyPath(edmStructuredType, binding.Path, binding.Location);
				}
				edmStructuredType = edmProperty.Type.Definition.AsElementType() as IEdmStructuredType;
				if (edmStructuredType == null)
				{
					return new UnresolvedNavigationPropertyPath(edmStructuredType, binding.Path, binding.Location);
				}
			}
			else
			{
				if (!(container.Context.FindType(text) is IEdmStructuredType edmStructuredType2) || !edmStructuredType2.IsOrInheritsFrom(edmStructuredType))
				{
					return new UnresolvedNavigationPropertyPath(edmStructuredType, binding.Path, binding.Location);
				}
				edmStructuredType = edmStructuredType2;
			}
		}
		return (edmStructuredType.FindProperty(array.Last()) as IEdmNavigationProperty) ?? new UnresolvedNavigationPropertyPath(edmStructuredType, binding.Path, binding.Location);
	}
}
