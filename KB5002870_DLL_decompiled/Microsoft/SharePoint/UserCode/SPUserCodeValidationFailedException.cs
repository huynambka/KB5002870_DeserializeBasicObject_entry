using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeValidationFailedException : SPException
{
	private const string SerializationKeyValidationErrorMessage = "ValidationErrorMessage";

	private const string SerializationKeyValidationErrorUrl = "ValidationErrorUrl";

	private string validationErrorMessage;

	private string validationErrorUrl;

	public string ValidationErrorMessage => validationErrorMessage;

	public string ValidationErrorUrl => validationErrorUrl;

	private SPUserCodeValidationFailedException()
	{
	}

	public SPUserCodeValidationFailedException(string validationErrorMessage)
		: base(validationErrorMessage)
	{
		this.validationErrorMessage = validationErrorMessage;
	}

	public SPUserCodeValidationFailedException(string validationErrorMessage, string validationErrorUrl)
		: base(SPResource.GetString("SolutionValidationFailedException"))
	{
		this.validationErrorMessage = validationErrorMessage;
		this.validationErrorUrl = validationErrorUrl;
	}

	private SPUserCodeValidationFailedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		validationErrorMessage = info.GetString("ValidationErrorMessage");
		validationErrorUrl = info.GetString("ValidationErrorUrl");
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("ValidationErrorMessage", ValidationErrorMessage);
		info.AddValue("ValidationErrorUrl", ValidationErrorUrl);
	}
}
