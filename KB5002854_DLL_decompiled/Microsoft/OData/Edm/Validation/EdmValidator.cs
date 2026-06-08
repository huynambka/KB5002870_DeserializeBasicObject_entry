using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm.Validation;

public static class EdmValidator
{
	public static bool Validate(this IEdmModel root, out IEnumerable<EdmError> errors)
	{
		return root.Validate(root.GetEdmVersion() ?? EdmConstants.EdmVersionLatest, out errors);
	}

	public static bool Validate(this IEdmModel root, Version version, out IEnumerable<EdmError> errors)
	{
		return root.Validate(ValidationRuleSet.GetEdmModelRuleSet(version), out errors);
	}

	public static bool Validate(this IEdmModel root, ValidationRuleSet ruleSet, out IEnumerable<EdmError> errors)
	{
		EdmUtil.CheckArgumentNull(root, "root");
		EdmUtil.CheckArgumentNull(ruleSet, "ruleSet");
		errors = InterfaceValidator.ValidateModelStructureAndSemantics(root, ruleSet);
		return errors.FirstOrDefault() == null;
	}
}
