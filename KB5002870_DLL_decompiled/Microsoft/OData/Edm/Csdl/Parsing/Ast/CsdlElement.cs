using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal abstract class CsdlElement
{
	protected List<object> annotations;

	protected EdmLocation location;

	public virtual bool HasDirectValueAnnotations => HasAnnotations<CsdlDirectValueAnnotation>();

	public bool HasVocabularyAnnotations => HasAnnotations<CsdlAnnotation>();

	public IEnumerable<CsdlDirectValueAnnotation> ImmediateValueAnnotations => GetAnnotations<CsdlDirectValueAnnotation>();

	public IEnumerable<CsdlAnnotation> VocabularyAnnotations => GetAnnotations<CsdlAnnotation>();

	public EdmLocation Location => location;

	public CsdlElement(CsdlLocation location)
	{
		this.location = location;
	}

	public void AddAnnotation(CsdlDirectValueAnnotation annotation)
	{
		AddUntypedAnnotation(annotation);
	}

	public void AddAnnotation(CsdlAnnotation annotation)
	{
		AddUntypedAnnotation(annotation);
	}

	private IEnumerable<T> GetAnnotations<T>() where T : class
	{
		if (annotations == null)
		{
			return Enumerable.Empty<T>();
		}
		return annotations.OfType<T>();
	}

	private void AddUntypedAnnotation(object annotation)
	{
		if (annotations == null)
		{
			annotations = new List<object>();
		}
		annotations.Add(annotation);
	}

	private bool HasAnnotations<T>()
	{
		if (annotations == null)
		{
			return false;
		}
		foreach (object annotation in annotations)
		{
			if (annotation is T)
			{
				return true;
			}
		}
		return false;
	}
}
