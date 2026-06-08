using System;
using System.Collections.Generic;

namespace Microsoft.OData.Edm.Validation;

public sealed class ValidationContext
{
	private readonly List<EdmError> errors = new List<EdmError>();

	private readonly IEdmModel model;

	private readonly Func<object, bool> isBad;

	public IEdmModel Model => model;

	internal IEnumerable<EdmError> Errors => errors;

	internal ValidationContext(IEdmModel model, Func<object, bool> isBad)
	{
		this.model = model;
		this.isBad = isBad;
	}

	public bool IsBad(IEdmElement element)
	{
		return isBad(element);
	}

	public void AddError(EdmLocation location, EdmErrorCode errorCode, string errorMessage)
	{
		AddError(new EdmError(location, errorCode, errorMessage));
	}

	public void AddError(EdmError error)
	{
		errors.Add(error);
	}
}
