using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Turtle;

public interface IAnnotationCollection : INamedObjectCollection<Annotation>, IObjectCollection<Annotation>, IList<Annotation>, ICollection<Annotation>, IEnumerable<Annotation>, IEnumerable
{
	string GetText(string name);

	void SetText(string name, string value);
}
