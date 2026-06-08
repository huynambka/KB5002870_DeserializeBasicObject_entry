using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class BdcNotificationException : BdcException
{
	private string message;

	public override string Message => message;

	internal BdcNotificationErrorCode ErrorCode { get; private set; }

	protected BdcNotificationException(SerializationInfo si, StreamingContext ctxt)
		: base(si, ctxt)
	{
	}

	internal BdcNotificationException(BdcNotificationErrorCode errorCode, Exception innerException)
		: base(string.Empty, innerException)
	{
		ErrorCode = errorCode;
		message = SPResource.GetString(GetErrorMessageResourceId());
	}

	internal BdcNotificationException(BdcNotificationErrorCode errorCode)
		: this(errorCode, null)
	{
	}

	internal BdcNotificationException(BdcNotificationErrorCode errorCode, string message, Exception innerException)
		: base(message, innerException)
	{
		ErrorCode = errorCode;
		this.message = message;
	}

	internal static BdcNotificationException GetException(NotificationProcessorResult errorCode)
	{
		return new BdcNotificationException(GetErrorCode(errorCode));
	}

	internal string GetErrorMessageResourceId()
	{
		string result = string.Empty;
		switch (ErrorCode)
		{
		case BdcNotificationErrorCode.SubscriptionIdNotFound:
			result = "BusinessData_SubscriptionId_NotFound";
			break;
		case BdcNotificationErrorCode.InvalidCallbackType:
			result = "BusinessData_Exception_InvalidCallbackType";
			break;
		case BdcNotificationErrorCode.SubscriptionIdTampered:
			result = "BusinessData_Exception_SubscriptionIdTampered";
			break;
		case BdcNotificationErrorCode.CallbackTypesXmlNotLoaded:
			result = "BusinessData_CallbackTypesXml_NotLoaded";
			break;
		case BdcNotificationErrorCode.DynamicEntityNotSupported:
			result = "BusinessData_DynamicEntitySubscribeNotSupported";
			break;
		case BdcNotificationErrorCode.ExternalSubscriptionListNotFound:
			result = "BusinessData_ExtSubsListNotFound";
			break;
		case BdcNotificationErrorCode.NotificationContextTooLong:
			result = "BusinessData_Exception_SubscriptionMetadataTooLong";
			break;
		case BdcNotificationErrorCode.CallbackUriTooLong:
			result = "BusinessData_Exception_SubscriptionUriTooLong";
			break;
		case BdcNotificationErrorCode.NotificationProcessorNotFound:
			result = "ExternalNotificationProcessorNotFound";
			break;
		case BdcNotificationErrorCode.SubscriptionIdNotReturned:
			result = "BusinessData_SubscriptionId_NotReturned";
			break;
		}
		return result;
	}

	private static BdcNotificationErrorCode GetErrorCode(NotificationProcessorResult result)
	{
		BdcNotificationErrorCode result2 = BdcNotificationErrorCode.InvalidOperation;
		if (result == NotificationProcessorResult.SubscriptionNotRequired)
		{
			result2 = BdcNotificationErrorCode.SubscriptionIdNotFound;
		}
		return result2;
	}
}
