using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AppPackageValidationException : SPException
{
	public ValidationErrorContext ErrorContext { get; set; }

	public AppPackageValidationException()
	{
		ErrorContext = null;
	}

	public AppPackageValidationException(string message)
		: base(message)
	{
		ErrorContext = null;
	}

	public AppPackageValidationException(string message, Exception innerException)
		: base(message, innerException)
	{
		ErrorContext = null;
	}

	public AppPackageValidationException(string message, Exception innerException, ValidationErrorContext errorContext)
		: base(message, innerException)
	{
		ErrorContext = errorContext;
	}

	private AppPackageValidationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		ErrorContext = (ValidationErrorContext)info.GetValue("ErrorContext", typeof(ValidationErrorContext));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("ErrorContext", ErrorContext);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("There were errors when validating the App package: {0}\n", Message);
		if (ErrorContext != null)
		{
			stringBuilder.AppendLine("Other warnings / errors associated with this exception:");
			foreach (string errorMessage in ErrorContext.ErrorMessages)
			{
				stringBuilder.AppendLine(errorMessage);
			}
			stringBuilder.AppendLine();
		}
		stringBuilder.AppendFormat("\nStack Trace: {0}\n", StackTrace);
		int num = 0;
		Exception innerException = base.InnerException;
		while (innerException != null && num < 30)
		{
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\nInner Exception {0}:", new object[1] { num++ }));
			stringBuilder.AppendLine(innerException.ToString());
			innerException = innerException.InnerException;
		}
		return stringBuilder.ToString();
	}
}
