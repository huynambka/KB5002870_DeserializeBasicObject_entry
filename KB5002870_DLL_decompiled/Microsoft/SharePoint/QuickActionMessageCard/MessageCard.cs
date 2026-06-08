using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard;

[ClientCallableType(ServerTypeId = "{2E1E19AD-03EC-4F62-9603-73ECBB94EB59}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
internal class MessageCard
{
	internal enum MessageCardType
	{
		ActionCard,
		RefreshCard
	}

	internal const string exchangeConnectorsAppId = "48af08dc-f6d2-435f-b2a7-069abd99c086";

	internal const string sharepointAppId = "4c4cf981-1009-49bd-99f8-c206944a1513";

	internal MessageCardType CardType;

	[ClientCallableProperty(Name = "context")]
	[JsonProperty(PropertyName = "@context")]
	public string Context => "http://schema.org/extensions";

	[ClientCallableProperty(Name = "type")]
	[JsonProperty(PropertyName = "@type")]
	public string Type => "MessageCard";

	[ClientCallableProperty(Name = "hideOriginalBody")]
	[JsonProperty(PropertyName = "hideOriginalBody")]
	public string HideoriginalBody => "true";

	[ClientCallableProperty(Name = "originator")]
	[JsonProperty(PropertyName = "originator")]
	public string Originator => "4c4cf981-1009-49bd-99f8-c206944a1513";

	[ClientCallableProperty(Name = "themeColor")]
	[JsonProperty(PropertyName = "themeColor")]
	public string ThemeColor => "";

	[ClientCallableProperty(Name = "title")]
	[JsonProperty(PropertyName = "title")]
	public string Title { get; set; }

	[ClientCallableProperty(Name = "text")]
	[JsonProperty(PropertyName = "text")]
	public string Text { get; set; }

	[ClientCallableProperty(Name = "potentialAction")]
	[JsonProperty(PropertyName = "potentialAction")]
	public List<MessageCardAction> PotentialAction { get; set; }

	[ClientCallableProperty(Name = "sections")]
	[JsonProperty(PropertyName = "sections")]
	public List<Section> Sections { get; set; }

	internal void SetMessageCardProps(MessageCardType cardType, string title, string text)
	{
		CardType = cardType;
		Title = title;
		Text = text;
	}

	internal void SetMessageCardActions(string name, string target, string body)
	{
		MessageCardAction messageCardAction = new MessageCardAction();
		messageCardAction.Name = name;
		messageCardAction.Target = target;
		messageCardAction.Body = body;
		PotentialAction.Add(messageCardAction);
	}
}
