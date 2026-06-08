using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Util;

public interface ILogSanitizationSettings
{
	bool IsEnabledInDebug { get; }

	HashSet<uint> RedactTheseTagsCompletelyList { get; }

	HashSet<uint> PermanentTagExclusionList { get; }

	HashSet<uint> TagExclusionList { get; }

	bool IsDebugRedactionEnabled { get; }

	bool IsAccessTokenSanitizerEnabled { get; }

	bool IsWopiSrcSanitizerEnabled { get; }

	bool IsUrlSha256HashingEnabled { get; }

	bool IsOptimizedUrlSearcherEnabled { get; }

	string SearcherUrlRegexPattern { get; }

	string SearcherFilenameInvalidNameCharacters { get; }

	bool IsExchangePiiProcessingDllAvailable { get; }

	event EventHandler<EventArgs> SanitizationRulesSettingsChanged;

	event EventHandler<EventArgs> SearcherUrlRegexPatternChanged;

	event EventHandler<EventArgs> SearcherFilenameInvalidNameCharactersChanged;
}
