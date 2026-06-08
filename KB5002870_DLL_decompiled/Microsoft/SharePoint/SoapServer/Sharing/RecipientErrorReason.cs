using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "RecipientErrorReason", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public enum RecipientErrorReason
{
	[EnumMember]
	UnsupportedRecipientType,
	[EnumMember]
	InvalidRecipientId,
	[EnumMember]
	RecipientUnknown,
	[EnumMember]
	InternalServerError,
	[EnumMember]
	DailySendMailQuotaExceeded,
	[EnumMember]
	HipChallengeRequired,
	[EnumMember]
	BadNetworkState,
	[EnumMember]
	NotInAddressBook
}
