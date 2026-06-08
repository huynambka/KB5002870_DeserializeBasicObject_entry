using System.Collections.Generic;

namespace Microsoft.OData.Edm;

public interface IEdmReferentialConstraint
{
	IEnumerable<EdmReferentialConstraintPropertyPair> PropertyPairs { get; }
}
