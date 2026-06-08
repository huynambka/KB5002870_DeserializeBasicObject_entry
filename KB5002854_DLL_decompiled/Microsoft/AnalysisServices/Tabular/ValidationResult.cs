using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.AnalysisServices.Tabular;

public class ValidationResult
{
	private List<ValidationError> errors;

	private ReadOnlyCollection<ValidationError> errorsReadOnly;

	public bool ContainsErrors => errors.Count > 0;

	public ReadOnlyCollection<ValidationError> Errors => errorsReadOnly;

	internal ValidationResult()
	{
		errors = new List<ValidationError>();
		errorsReadOnly = errors.AsReadOnly();
	}

	internal void AddError(ValidationError error)
	{
		errors.Add(error);
	}
}
