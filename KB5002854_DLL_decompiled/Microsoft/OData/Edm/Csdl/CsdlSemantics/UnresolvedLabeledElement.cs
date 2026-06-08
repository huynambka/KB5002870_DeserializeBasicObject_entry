using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedLabeledElement : BadLabeledExpression, IUnresolvedElement
{
	public UnresolvedLabeledElement(string label, EdmLocation location)
		: base(label, new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.BadUnresolvedLabeledElement, Strings.Bad_UnresolvedLabeledElement(label))
		})
	{
	}
}
