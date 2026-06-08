using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal abstract class CsdlSemanticsElement : IEdmElement, IEdmLocatable
{
	private readonly Cache<CsdlSemanticsElement, IEnumerable<IEdmVocabularyAnnotation>> inlineVocabularyAnnotationsCache;

	private static readonly Func<CsdlSemanticsElement, IEnumerable<IEdmVocabularyAnnotation>> ComputeInlineVocabularyAnnotationsFunc = (CsdlSemanticsElement me) => me.ComputeInlineVocabularyAnnotations();

	private readonly Cache<CsdlSemanticsElement, IEnumerable<IEdmDirectValueAnnotation>> directValueAnnotationsCache;

	private static readonly Func<CsdlSemanticsElement, IEnumerable<IEdmDirectValueAnnotation>> ComputeDirectValueAnnotationsFunc = (CsdlSemanticsElement me) => me.ComputeDirectValueAnnotations();

	private static readonly IEnumerable<IEdmVocabularyAnnotation> emptyVocabularyAnnotations = Enumerable.Empty<IEdmVocabularyAnnotation>();

	public abstract CsdlSemanticsModel Model { get; }

	public abstract CsdlElement Element { get; }

	public IEnumerable<IEdmVocabularyAnnotation> InlineVocabularyAnnotations
	{
		get
		{
			if (inlineVocabularyAnnotationsCache == null)
			{
				return emptyVocabularyAnnotations;
			}
			return inlineVocabularyAnnotationsCache.GetValue(this, ComputeInlineVocabularyAnnotationsFunc, null);
		}
	}

	public EdmLocation Location
	{
		get
		{
			if (Element == null || Element.Location == null)
			{
				return new ObjectLocation(this);
			}
			return Element.Location;
		}
	}

	public IEnumerable<IEdmDirectValueAnnotation> DirectValueAnnotations
	{
		get
		{
			if (directValueAnnotationsCache == null)
			{
				return null;
			}
			return directValueAnnotationsCache.GetValue(this, ComputeDirectValueAnnotationsFunc, null);
		}
	}

	protected CsdlSemanticsElement(CsdlElement element)
	{
		if (element != null)
		{
			if (element.HasDirectValueAnnotations)
			{
				directValueAnnotationsCache = new Cache<CsdlSemanticsElement, IEnumerable<IEdmDirectValueAnnotation>>();
			}
			if (element.HasVocabularyAnnotations)
			{
				inlineVocabularyAnnotationsCache = new Cache<CsdlSemanticsElement, IEnumerable<IEdmVocabularyAnnotation>>();
			}
		}
	}

	protected static List<T> AllocateAndAdd<T>(List<T> list, T item)
	{
		if (list == null)
		{
			list = new List<T>();
		}
		list.Add(item);
		return list;
	}

	protected static List<T> AllocateAndAdd<T>(List<T> list, IEnumerable<T> items)
	{
		if (list == null)
		{
			list = new List<T>();
		}
		list.AddRange(items);
		return list;
	}

	protected virtual IEnumerable<IEdmVocabularyAnnotation> ComputeInlineVocabularyAnnotations()
	{
		return Model.WrapInlineVocabularyAnnotations(this, null);
	}

	protected IEnumerable<IEdmDirectValueAnnotation> ComputeDirectValueAnnotations()
	{
		if (Element == null)
		{
			return null;
		}
		List<CsdlDirectValueAnnotation> list = Element.ImmediateValueAnnotations.ToList();
		CsdlDocumentation csdlDocumentation = ((Element is CsdlElementWithDocumentation csdlElementWithDocumentation) ? csdlElementWithDocumentation.Documentation : null);
		if (csdlDocumentation != null || list.FirstOrDefault() != null)
		{
			List<IEdmDirectValueAnnotation> list2 = new List<IEdmDirectValueAnnotation>();
			foreach (CsdlDirectValueAnnotation item in list)
			{
				list2.Add(new CsdlSemanticsDirectValueAnnotation(item, Model));
			}
			if (csdlDocumentation != null)
			{
				list2.Add(new CsdlSemanticsDocumentation(csdlDocumentation, Model));
			}
			return list2;
		}
		return null;
	}
}
