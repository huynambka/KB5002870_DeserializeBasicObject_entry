using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class Email
{
	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string UniqueId { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string InternetMessageId { get; set; }

	[DataMember]
	public DateTimeOffset Timestamp { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string[] RecipientsTo { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string[] RecipientsCc { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string[] RecipientsBcc { get; set; }

	[DataMember]
	public string[] RecipientsImageUriTo { get; set; }

	[DataMember]
	public string[] RecipientsImageUriCc { get; set; }

	[DataMember]
	public string[] RecipientsImageUriBcc { get; set; }

	[DataMember]
	public string Subject { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string Body { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string BodyType { get; set; }

	[DataMember]
	public bool HasAttachment { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string[] AttachmentIds { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string ItemClass { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string Importance { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string[] Hashtags { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string ItemId { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string FromName { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string FromEmail { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string ConversationId { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string Preview { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string DisplayTo { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string DisplayCc { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string ChangeKey { get; set; }
}
