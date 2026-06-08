using System;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.SharePoint.Administration.CrossFarm;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BF3 RID: 7155
	[DataContract]
	internal class SPTrackedItemMessage
	{
		// Token: 0x170056D4 RID: 22228
		// (get) Token: 0x06011C7B RID: 72827 RVA: 0x006E0EA5 File Offset: 0x006DF0A5
		// (set) Token: 0x06011C7C RID: 72828 RVA: 0x006E0EAD File Offset: 0x006DF0AD
		[DataMember]
		internal int Version { get; set; }

		// Token: 0x170056D5 RID: 22229
		// (get) Token: 0x06011C7D RID: 72829 RVA: 0x006E0EB6 File Offset: 0x006DF0B6
		// (set) Token: 0x06011C7E RID: 72830 RVA: 0x006E0EBE File Offset: 0x006DF0BE
		[DataMember]
		internal Guid RecipientTenantId { get; set; }

		// Token: 0x170056D6 RID: 22230
		// (get) Token: 0x06011C7F RID: 72831 RVA: 0x006E0EC7 File Offset: 0x006DF0C7
		// (set) Token: 0x06011C80 RID: 72832 RVA: 0x006E0ECF File Offset: 0x006DF0CF
		[DataMember]
		internal string RecipientLoginName { get; set; }

		// Token: 0x170056D7 RID: 22231
		// (get) Token: 0x06011C81 RID: 72833 RVA: 0x006E0ED8 File Offset: 0x006DF0D8
		// (set) Token: 0x06011C82 RID: 72834 RVA: 0x006E0EE0 File Offset: 0x006DF0E0
		[DataMember]
		internal UserObjectTypeEnum RecipientType { get; set; }

		// Token: 0x170056D8 RID: 22232
		// (get) Token: 0x06011C83 RID: 72835 RVA: 0x006E0EE9 File Offset: 0x006DF0E9
		// (set) Token: 0x06011C84 RID: 72836 RVA: 0x006E0EF1 File Offset: 0x006DF0F1
		[DataMember]
		internal string RecipientValue { get; set; }

		// Token: 0x170056D9 RID: 22233
		// (get) Token: 0x06011C85 RID: 72837 RVA: 0x006E0EFA File Offset: 0x006DF0FA
		// (set) Token: 0x06011C86 RID: 72838 RVA: 0x006E0F02 File Offset: 0x006DF102
		[DataMember]
		internal SPTrackedItemMessage.MessageAction Action { get; set; }

		// Token: 0x170056DA RID: 22234
		// (get) Token: 0x06011C87 RID: 72839 RVA: 0x006E0F0B File Offset: 0x006DF10B
		// (set) Token: 0x06011C88 RID: 72840 RVA: 0x006E0F13 File Offset: 0x006DF113
		[DataMember]
		internal IRReference Reference { get; set; }

		// Token: 0x170056DB RID: 22235
		// (get) Token: 0x06011C89 RID: 72841 RVA: 0x006E0F1C File Offset: 0x006DF11C
		// (set) Token: 0x06011C8A RID: 72842 RVA: 0x006E0F24 File Offset: 0x006DF124
		[DataMember]
		internal Guid MessageId { get; set; }

		// Token: 0x170056DC RID: 22236
		// (get) Token: 0x06011C8B RID: 72843 RVA: 0x006E0F2D File Offset: 0x006DF12D
		internal SPSiteSubscriptionIdentifier TargetSiteSubscriptionId
		{
			get
			{
				return new SPSiteSubscriptionIdentifier(this.RecipientTenantId);
			}
		}

		// Token: 0x06011C8C RID: 72844 RVA: 0x006E0F3A File Offset: 0x006DF13A
		internal SPTrackedItemMessage()
		{
		}

		// Token: 0x06011C8D RID: 72845 RVA: 0x006E0F42 File Offset: 0x006DF142
		internal SPTrackedItemMessage(string recipientLoginName, SPTrackedItemMessage.MessageAction action, IRReference reference)
		{
			this.RecipientLoginName = recipientLoginName;
			this.Reference = reference;
			this.Action = action;
			this.MessageId = Guid.NewGuid();
		}

		// Token: 0x06011C8E RID: 72846 RVA: 0x006E0F6A File Offset: 0x006DF16A
		internal SPTrackedItemMessage(string recipientValue, SPTrackedItemMessage.MessageAction action, IRReference reference, UserObjectTypeEnum userObjectType)
		{
			this.RecipientType = userObjectType;
			this.RecipientValue = recipientValue;
			this.RecipientLoginName = recipientValue;
			this.Reference = reference;
			this.Action = action;
			this.MessageId = Guid.NewGuid();
		}

		// Token: 0x06011C8F RID: 72847 RVA: 0x006E0FA4 File Offset: 0x006DF1A4
		internal byte[] ToBytes()
		{
			return Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(this, new JsonConverter[] { SPTrackedItemMessage.TrackedItemJsonConverter.Instance }));
		}

		// Token: 0x06011C90 RID: 72848 RVA: 0x006E0FD1 File Offset: 0x006DF1D1
		internal static SPTrackedItemMessage FromBytes(byte[] bytes)
		{
			return JsonConvert.DeserializeObject<SPTrackedItemMessage>(Encoding.UTF8.GetString(bytes));
		}

		// Token: 0x02001BF4 RID: 7156
		internal enum MessageAction
		{
			// Token: 0x0400BA55 RID: 47701
			Share,
			// Token: 0x0400BA56 RID: 47702
			UpdateMetadata,
			// Token: 0x0400BA57 RID: 47703
			Unshare
		}

		// Token: 0x02001BF5 RID: 7157
		private class TrackedItemJsonConverter : JsonConverter
		{
			// Token: 0x06011C91 RID: 72849 RVA: 0x006E0FE4 File Offset: 0x006DF1E4
			public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
			{
				JToken jtoken = JToken.FromObject(((IRReference)value).GetAsDictionary());
				jtoken.WriteTo(writer, new JsonConverter[0]);
			}

			// Token: 0x06011C92 RID: 72850 RVA: 0x006E100F File Offset: 0x006DF20F
			public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
			{
				throw new InvalidOperationException("SPTrackedItemMessage.CustomJsonConverter is only for serialization.");
			}

			// Token: 0x170056DD RID: 22237
			// (get) Token: 0x06011C93 RID: 72851 RVA: 0x006E101B File Offset: 0x006DF21B
			public override bool CanRead
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06011C94 RID: 72852 RVA: 0x006E101E File Offset: 0x006DF21E
			public override bool CanConvert(Type objectType)
			{
				return objectType == typeof(IRReference);
			}

			// Token: 0x0400BA58 RID: 47704
			internal static SPTrackedItemMessage.TrackedItemJsonConverter Instance = new SPTrackedItemMessage.TrackedItemJsonConverter();
		}
	}
}
