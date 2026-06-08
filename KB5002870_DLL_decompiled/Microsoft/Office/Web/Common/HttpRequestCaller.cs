using System.ComponentModel;

namespace Microsoft.Office.Web.Common;

[DefaultValue(HttpRequestCaller.Unknown)]
public enum HttpRequestCaller
{
	Unknown,
	Fshi,
	MruService,
	RedirectFollower,
	RTCClient,
	TemplateService,
	Wopi,
	Wshi,
	S2SAuth,
	Skype,
	MarketingEmailService,
	BingApi,
	DropboxCreateNew,
	CollabInternalRequestHandler,
	OneNoteS2S,
	EditorService,
	AvailabilityManagerClient,
	ImageFetcher,
	WordDSS,
	GetFromTokenizedUrl,
	OutlookRestApi,
	SwayPreview,
	SwayPublish,
	SafeLinks,
	OneNoteAshx,
	CheckSwayLicense,
	WordOcsConvertToDictionaryAndBlobs,
	WordOcsConvertToOoxml
}
