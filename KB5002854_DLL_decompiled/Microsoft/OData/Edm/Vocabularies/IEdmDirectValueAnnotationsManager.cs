using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmDirectValueAnnotationsManager
{
	IEnumerable<IEdmDirectValueAnnotation> GetDirectValueAnnotations(IEdmElement element);

	void SetAnnotationValue(IEdmElement element, string namespaceName, string localName, object value);

	void SetAnnotationValues(IEnumerable<IEdmDirectValueAnnotationBinding> annotations);

	object GetAnnotationValue(IEdmElement element, string namespaceName, string localName);

	object[] GetAnnotationValues(IEnumerable<IEdmDirectValueAnnotationBinding> annotations);
}
