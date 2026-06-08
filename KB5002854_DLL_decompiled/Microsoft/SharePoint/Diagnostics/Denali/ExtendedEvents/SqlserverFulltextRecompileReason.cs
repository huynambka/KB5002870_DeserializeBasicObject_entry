namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverFulltextRecompileReason
{
	StopListChanged = 1,
	ThesaurusChanged,
	CatalogPropertyChanged,
	LanguageComponentWordbreakerFilterChanged,
	TemporaryPlan,
	SearchPropertyListChanged,
	AdditionalBuffersRequired,
	FewerBuffersRequired,
	TransformNoiseWordsSettingChanged
}
