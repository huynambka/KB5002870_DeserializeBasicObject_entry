using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard
{
	// Token: 0x020011E0 RID: 4576
	[ClientCallableType(ServerTypeId = "{2E1E19AD-03EC-4F62-9603-73ECBB94EB59}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
	internal class MessageCard
	{
		// Token: 0x17003701 RID: 14081
		// (get) Token: 0x0600B6A8 RID: 46760 RVA: 0x004957A8 File Offset: 0x004939A8
		[ClientCallableProperty(Name = "context")]
		[JsonProperty(PropertyName = "@context")]
		public string Context
		{
			get
			{
				return "http://schema.org/extensions";
			}
		}

		// Token: 0x17003702 RID: 14082
		// (get) Token: 0x0600B6A9 RID: 46761 RVA: 0x004957AF File Offset: 0x004939AF
		[ClientCallableProperty(Name = "type")]
		[JsonProperty(PropertyName = "@type")]
		public string Type
		{
			get
			{
				return "MessageCard";
			}
		}

		// Token: 0x17003703 RID: 14083
		// (get) Token: 0x0600B6AA RID: 46762 RVA: 0x004957B6 File Offset: 0x004939B6
		[ClientCallableProperty(Name = "hideOriginalBody")]
		[JsonProperty(PropertyName = "hideOriginalBody")]
		public string HideoriginalBody
		{
			get
			{
				return "true";
			}
		}

		// Token: 0x17003704 RID: 14084
		// (get) Token: 0x0600B6AB RID: 46763 RVA: 0x004957BD File Offset: 0x004939BD
		[JsonProperty(PropertyName = "originator")]
		[ClientCallableProperty(Name = "originator")]
		public string Originator
		{
			get
			{
				return "4c4cf981-1009-49bd-99f8-c206944a1513";
			}
		}

		// Token: 0x17003705 RID: 14085
		// (get) Token: 0x0600B6AC RID: 46764 RVA: 0x004957C4 File Offset: 0x004939C4
		[ClientCallableProperty(Name = "themeColor")]
		[JsonProperty(PropertyName = "themeColor")]
		public string ThemeColor
		{
			get
			{
				return "";
			}
		}

		// Token: 0x17003706 RID: 14086
		// (get) Token: 0x0600B6AD RID: 46765 RVA: 0x004957CB File Offset: 0x004939CB
		// (set) Token: 0x0600B6AE RID: 46766 RVA: 0x004957D3 File Offset: 0x004939D3
		[ClientCallableProperty(Name = "title")]
		[JsonProperty(PropertyName = "title")]
		public string Title { get; set; }

		// Token: 0x17003707 RID: 14087
		// (get) Token: 0x0600B6AF RID: 46767 RVA: 0x004957DC File Offset: 0x004939DC
		// (set) Token: 0x0600B6B0 RID: 46768 RVA: 0x004957E4 File Offset: 0x004939E4
		[JsonProperty(PropertyName = "text")]
		[ClientCallableProperty(Name = "text")]
		public string Text { get; set; }

		// Token: 0x17003708 RID: 14088
		// (get) Token: 0x0600B6B1 RID: 46769 RVA: 0x004957ED File Offset: 0x004939ED
		// (set) Token: 0x0600B6B2 RID: 46770 RVA: 0x004957F5 File Offset: 0x004939F5
		[JsonProperty(PropertyName = "potentialAction")]
		[ClientCallableProperty(Name = "potentialAction")]
		public List<MessageCardAction> PotentialAction { get; set; }

		// Token: 0x17003709 RID: 14089
		// (get) Token: 0x0600B6B3 RID: 46771 RVA: 0x004957FE File Offset: 0x004939FE
		// (set) Token: 0x0600B6B4 RID: 46772 RVA: 0x00495806 File Offset: 0x00493A06
		[ClientCallableProperty(Name = "sections")]
		[JsonProperty(PropertyName = "sections")]
		public List<Section> Sections { get; set; }

		// Token: 0x0600B6B5 RID: 46773 RVA: 0x0049580F File Offset: 0x00493A0F
		internal void SetMessageCardProps(MessageCard.MessageCardType cardType, string title, string text)
		{
			this.CardType = cardType;
			this.Title = title;
			this.Text = text;
		}

		// Token: 0x0600B6B6 RID: 46774 RVA: 0x00495828 File Offset: 0x00493A28
		internal void SetMessageCardActions(string name, string target, string body)
		{
			MessageCardAction messageCardAction = new MessageCardAction();
			messageCardAction.Name = name;
			messageCardAction.Target = target;
			messageCardAction.Body = body;
			this.PotentialAction.Add(messageCardAction);
		}

		// Token: 0x04006B4F RID: 27471
		internal const string exchangeConnectorsAppId = "48af08dc-f6d2-435f-b2a7-069abd99c086";

		// Token: 0x04006B50 RID: 27472
		internal const string sharepointAppId = "4c4cf981-1009-49bd-99f8-c206944a1513";

		// Token: 0x04006B51 RID: 27473
		internal MessageCard.MessageCardType CardType;

		// Token: 0x020011E1 RID: 4577
		internal enum MessageCardType
		{
			// Token: 0x04006B57 RID: 27479
			ActionCard,
			// Token: 0x04006B58 RID: 27480
			RefreshCard
		}
	}
}
