using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ValidationErrorContext
{
	private List<string> errors = new List<string>(4);

	public IEnumerable<string> ErrorMessages => errors.ToArray();

	public int ErrorMessageCount => errors.Count;

	internal void AddErrorMessage(string errorMessage)
	{
		errors.Add(errorMessage);
	}

	internal void AddErrorMessages(IEnumerable<string> errorMessages)
	{
		foreach (string errorMessage in errorMessages)
		{
			errors.Add(errorMessage);
		}
	}
}
