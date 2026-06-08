using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003851 RID: 14417
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal class BdcNotificationException : BdcException
	{
		// Token: 0x06021449 RID: 136265 RVA: 0x00B89465 File Offset: 0x00B87665
		protected BdcNotificationException(SerializationInfo si, StreamingContext ctxt)
			: base(si, ctxt)
		{
		}

		// Token: 0x0602144A RID: 136266 RVA: 0x00B8946F File Offset: 0x00B8766F
		internal BdcNotificationException(BdcNotificationErrorCode errorCode, Exception innerException)
			: base(string.Empty, innerException)
		{
			this.ErrorCode = errorCode;
			this.message = SPResource.GetString(this.GetErrorMessageResourceId(), new object[0]);
		}

		// Token: 0x0602144B RID: 136267 RVA: 0x00B8949B File Offset: 0x00B8769B
		internal BdcNotificationException(BdcNotificationErrorCode errorCode)
			: this(errorCode, null)
		{
		}

		// Token: 0x0602144C RID: 136268 RVA: 0x00B894A5 File Offset: 0x00B876A5
		internal BdcNotificationException(BdcNotificationErrorCode errorCode, string message, Exception innerException)
			: base(message, innerException)
		{
			this.ErrorCode = errorCode;
			this.message = message;
		}

		// Token: 0x0602144D RID: 136269 RVA: 0x00B894BD File Offset: 0x00B876BD
		internal static BdcNotificationException GetException(NotificationProcessorResult errorCode)
		{
			return new BdcNotificationException(BdcNotificationException.GetErrorCode(errorCode));
		}

		// Token: 0x1700A84B RID: 43083
		// (get) Token: 0x0602144E RID: 136270 RVA: 0x00B894CA File Offset: 0x00B876CA
		public override string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x1700A84C RID: 43084
		// (get) Token: 0x0602144F RID: 136271 RVA: 0x00B894D2 File Offset: 0x00B876D2
		// (set) Token: 0x06021450 RID: 136272 RVA: 0x00B894DA File Offset: 0x00B876DA
		internal BdcNotificationErrorCode ErrorCode { get; private set; }

		// Token: 0x06021451 RID: 136273 RVA: 0x00B894E4 File Offset: 0x00B876E4
		internal string GetErrorMessageResourceId()
		{
			string text = string.Empty;
			switch (this.ErrorCode)
			{
			case BdcNotificationErrorCode.NotificationContextTooLong:
				text = "BusinessData_Exception_SubscriptionMetadataTooLong";
				break;
			case BdcNotificationErrorCode.CallbackUriTooLong:
				text = "BusinessData_Exception_SubscriptionUriTooLong";
				break;
			case BdcNotificationErrorCode.InvalidCallbackType:
				text = "BusinessData_Exception_InvalidCallbackType";
				break;
			case BdcNotificationErrorCode.DynamicEntityNotSupported:
				text = "BusinessData_DynamicEntitySubscribeNotSupported";
				break;
			case BdcNotificationErrorCode.SubscriptionIdNotReturned:
				text = "BusinessData_SubscriptionId_NotReturned";
				break;
			case BdcNotificationErrorCode.SubscriptionIdNotFound:
				text = "BusinessData_SubscriptionId_NotFound";
				break;
			case BdcNotificationErrorCode.SubscriptionIdTampered:
				text = "BusinessData_Exception_SubscriptionIdTampered";
				break;
			case BdcNotificationErrorCode.CallbackTypesXmlNotLoaded:
				text = "BusinessData_CallbackTypesXml_NotLoaded";
				break;
			case BdcNotificationErrorCode.ExternalSubscriptionListNotFound:
				text = "BusinessData_ExtSubsListNotFound";
				break;
			case BdcNotificationErrorCode.NotificationProcessorNotFound:
				text = "ExternalNotificationProcessorNotFound";
				break;
			}
			return text;
		}

		// Token: 0x06021452 RID: 136274 RVA: 0x00B89584 File Offset: 0x00B87784
		private static BdcNotificationErrorCode GetErrorCode(NotificationProcessorResult result)
		{
			BdcNotificationErrorCode bdcNotificationErrorCode = BdcNotificationErrorCode.InvalidOperation;
			if (result == NotificationProcessorResult.SubscriptionNotRequired)
			{
				bdcNotificationErrorCode = BdcNotificationErrorCode.SubscriptionIdNotFound;
			}
			return bdcNotificationErrorCode;
		}

		// Token: 0x0401AF7D RID: 110461
		private string message;
	}
}
