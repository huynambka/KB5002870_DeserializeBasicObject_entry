using System;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.SharePoint.Administration.CrossFarm;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.IR;

[DataContract]
internal class SPTrackedItemMessage
{
	internal enum MessageAction
	{
		Share,
		UpdateMetadata,
		Unshare
	}

	private class TrackedItemJsonConverter : JsonConverter
	{
		internal static TrackedItemJsonConverter Instance = new TrackedItemJsonConverter();

		public override bool CanRead => false;

		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			JToken val = JToken.FromObject((object)((IRReference)value).GetAsDictionary());
			val.WriteTo(writer, (JsonConverter[])(object)new JsonConverter[0]);
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			throw new InvalidOperationException("SPTrackedItemMessage.CustomJsonConverter is only for serialization.");
		}

		public override bool CanConvert(Type objectType)
		{
			return objectType == typeof(IRReference);
		}
	}

	[DataMember]
	internal int Version { get; set; }

	[DataMember]
	internal Guid RecipientTenantId { get; set; }

	[DataMember]
	internal string RecipientLoginName { get; set; }

	[DataMember]
	internal UserObjectTypeEnum RecipientType { get; set; }

	[DataMember]
	internal string RecipientValue { get; set; }

	[DataMember]
	internal MessageAction Action { get; set; }

	[DataMember]
	internal IRReference Reference { get; set; }

	[DataMember]
	internal Guid MessageId { get; set; }

	internal SPSiteSubscriptionIdentifier TargetSiteSubscriptionId => new SPSiteSubscriptionIdentifier(RecipientTenantId);

	internal SPTrackedItemMessage()
	{
	}

	internal SPTrackedItemMessage(string recipientLoginName, MessageAction action, IRReference reference)
	{
		RecipientLoginName = recipientLoginName;
		Reference = reference;
		Action = action;
		MessageId = Guid.NewGuid();
	}

	internal SPTrackedItemMessage(string recipientValue, MessageAction action, IRReference reference, UserObjectTypeEnum userObjectType)
	{
		RecipientType = userObjectType;
		RecipientValue = recipientValue;
		RecipientLoginName = recipientValue;
		Reference = reference;
		Action = action;
		MessageId = Guid.NewGuid();
	}

	internal byte[] ToBytes()
	{
		return Encoding.UTF8.GetBytes(JsonConvert.SerializeObject((object)this, (JsonConverter[])(object)new JsonConverter[1] { TrackedItemJsonConverter.Instance }));
	}

	internal static SPTrackedItemMessage FromBytes(byte[] bytes)
	{
		return JsonConvert.DeserializeObject<SPTrackedItemMessage>(Encoding.UTF8.GetString(bytes));
	}
}
