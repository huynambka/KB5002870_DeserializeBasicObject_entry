using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.OData.Edm.Csdl.CsdlSemantics;
using Microsoft.OData.Edm.Csdl.Parsing;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl;

public static class SchemaReader
{
	public static bool TryParse(IEnumerable<XmlReader> readers, out IEdmModel model, out IEnumerable<EdmError> errors)
	{
		return TryParse(readers, Enumerable.Empty<IEdmModel>(), out model, out errors);
	}

	public static bool TryParse(IEnumerable<XmlReader> readers, IEdmModel reference, out IEdmModel model, out IEnumerable<EdmError> errors)
	{
		return TryParse(readers, new IEdmModel[1] { reference }, out model, out errors);
	}

	public static bool TryParse(IEnumerable<XmlReader> readers, IEnumerable<IEdmModel> references, out IEdmModel model, out IEnumerable<EdmError> errors)
	{
		if (CsdlParser.TryParse(readers, out var entityModel, out errors))
		{
			model = new CsdlSemanticsModel(entityModel, new CsdlSemanticsDirectValueAnnotationsManager(), references);
			return true;
		}
		model = null;
		return false;
	}
}
