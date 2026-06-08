using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Turtle;

public class AnnotationCollection<TParent> : NamedObjectCollection<TParent, Annotation>, IAnnotationCollection, INamedObjectCollection<Annotation>, IObjectCollection<Annotation>, IList<Annotation>, ICollection<Annotation>, IEnumerable<Annotation>, IEnumerable where TParent : MetadataObject
{
	protected AnnotationCollection(TParent parent)
		: base(parent)
	{
	}

	public string GetText(string name)
	{
		return Find(name)?.Value;
	}

	public void SetText(string name, string value)
	{
		Annotation annotation = Find(name);
		if (value != null)
		{
			if (annotation == null)
			{
				Add(new Annotation
				{
					Name = name,
					Value = value
				});
			}
			else
			{
				annotation.Value = value;
			}
		}
		else if (annotation != null)
		{
			Remove(annotation);
		}
	}
}
