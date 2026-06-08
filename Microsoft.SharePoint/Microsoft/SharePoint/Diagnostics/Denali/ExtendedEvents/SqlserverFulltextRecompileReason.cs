using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200278C RID: 10124
	internal enum SqlserverFulltextRecompileReason
	{
		// Token: 0x0400F94F RID: 63823
		StopListChanged = 1,
		// Token: 0x0400F950 RID: 63824
		ThesaurusChanged,
		// Token: 0x0400F951 RID: 63825
		CatalogPropertyChanged,
		// Token: 0x0400F952 RID: 63826
		LanguageComponentWordbreakerFilterChanged,
		// Token: 0x0400F953 RID: 63827
		TemporaryPlan,
		// Token: 0x0400F954 RID: 63828
		SearchPropertyListChanged,
		// Token: 0x0400F955 RID: 63829
		AdditionalBuffersRequired,
		// Token: 0x0400F956 RID: 63830
		FewerBuffersRequired,
		// Token: 0x0400F957 RID: 63831
		TransformNoiseWordsSettingChanged
	}
}
