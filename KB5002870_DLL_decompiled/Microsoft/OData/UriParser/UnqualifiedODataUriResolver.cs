using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public class UnqualifiedODataUriResolver : ODataUriResolver
{
	public override IEnumerable<IEdmOperation> ResolveUnboundOperations(IEdmModel model, string identifier)
	{
		if (identifier.Contains("."))
		{
			return base.ResolveUnboundOperations(model, identifier);
		}
		return from operation in model.SchemaElements.OfType<IEdmOperation>()
			where string.Equals(identifier, ((IEdmNamedElement)operation).Name, EnableCaseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) && !operation.IsBound
			select operation;
	}

	public override IEnumerable<IEdmOperation> ResolveBoundOperations(IEdmModel model, string identifier, IEdmType bindingType)
	{
		if (identifier.Contains("."))
		{
			return base.ResolveBoundOperations(model, identifier, bindingType);
		}
		return from operation in model.SchemaElements.OfType<IEdmOperation>()
			where string.Equals(identifier, ((IEdmNamedElement)operation).Name, EnableCaseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) && operation.IsBound && operation.Parameters.Any() && ExtensionMethods.HasEquivalentBindingType(operation, bindingType)
			select operation;
	}
}
