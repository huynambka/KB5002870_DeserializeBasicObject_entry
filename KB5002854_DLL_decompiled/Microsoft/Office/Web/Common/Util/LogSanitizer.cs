using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Web.Common.Util;

public class LogSanitizer : ILogSanitizer
{
	private ISanitizationRule[] _sanitizationRulesForPermanentlyExcludedTags;

	private ISanitizationRule[] _sanitizationRulesForExcludedTags;

	private ISanitizationRule[] _sanitizationRulesForRegularTags;

	private static readonly Lazy<ILogSanitizer> _instance = new Lazy<ILogSanitizer>(() => new LogSanitizer(SanitizationRuleFactory.Instance, LogSanitizationSettings.Instance));

	private readonly ISanitizationRuleFactory _sanitizationRuleFactory;

	private readonly ILogSanitizationSettings _settings;

	internal static readonly string MessageForCompletelyRedactedLogStatement = string.Format("Log message has been identified to contain PII and has been completely REDACTED! See {0} setting in wac.xml for more details.", "LogSanitizationRedactTheseTagsCompletelyList");

	public static ILogSanitizer Instance => _instance.Value;

	public LogSanitizer(ISanitizationRuleFactory sanitizationRuleFactory, ILogSanitizationSettings settings)
	{
		_settings = settings;
		_sanitizationRuleFactory = sanitizationRuleFactory;
		_settings.SanitizationRulesSettingsChanged += delegate
		{
			OnSettingsChanged();
		};
		OnSettingsChanged();
	}

	private void OnSettingsChanged()
	{
		List<ISanitizationRule> list = new List<ISanitizationRule>();
		list.Add(_sanitizationRuleFactory.GetSanitizationRule(PiiSearcherType.Url));
		list.Add(_sanitizationRuleFactory.GetSanitizationRule(PiiSearcherType.Filename));
		list.Add(_sanitizationRuleFactory.GetSanitizationRule(PiiSearcherType.Smtp));
		if (_settings.IsWopiSrcSanitizerEnabled)
		{
			list.Add(_sanitizationRuleFactory.GetSanitizationRule(PiiSearcherType.WopiSrc));
		}
		if (_settings.IsAccessTokenSanitizerEnabled)
		{
			list.Add(_sanitizationRuleFactory.GetSanitizationRule(PiiSearcherType.AccessToken));
		}
		_sanitizationRulesForRegularTags = list.ToArray();
		_sanitizationRulesForExcludedTags = new ISanitizationRule[4]
		{
			_sanitizationRuleFactory.GetSanitizationRule(PiiSearcherType.AccessToken),
			_sanitizationRuleFactory.GetSanitizationRule(PiiSearcherType.WopiSrc),
			_sanitizationRuleFactory.GetSanitizationRule(PiiSearcherType.Smtp),
			_sanitizationRuleFactory.GetSanitizationRule(PiiSearcherType.ProofToken)
		};
		_sanitizationRulesForPermanentlyExcludedTags = new ISanitizationRule[1] { _sanitizationRuleFactory.GetSanitizationRule(PiiSearcherType.AccessToken) };
	}

	public bool SanitizeLogStatement(uint tag, ref string message)
	{
		if (tag == 20988617)
		{
			return false;
		}
		if (_settings.RedactTheseTagsCompletelyList.Contains(tag))
		{
			message = MessageForCompletelyRedactedLogStatement;
			return true;
		}
		if (_settings.PermanentTagExclusionList.Contains(tag))
		{
			return ApplySanitizationRules(_sanitizationRulesForPermanentlyExcludedTags, ref message);
		}
		if (_settings.TagExclusionList.Contains(tag))
		{
			return ApplySanitizationRules(_sanitizationRulesForExcludedTags, ref message);
		}
		return ApplySanitizationRules(_sanitizationRulesForRegularTags, ref message);
	}

	internal static bool ApplySanitizationRules(ISanitizationRule[] rules, ref string message)
	{
		bool result = false;
		if (string.IsNullOrEmpty(message))
		{
			return false;
		}
		checked
		{
			foreach (ISanitizationRule sanitizationRule in rules)
			{
				List<GenericPiiMatch> list = sanitizationRule.Searcher(message);
				if (list.Count == 0)
				{
					continue;
				}
				result = true;
				List<string> list2 = new List<string>(list.Count);
				int num = 0;
				int num2 = 0;
				foreach (GenericPiiMatch item in list)
				{
					string text = sanitizationRule.Sanitizer(message, item);
					list2.Add(text);
					num += item.End - item.Start;
					num2 += text.Length;
				}
				StringBuilder stringBuilder = new StringBuilder(message.Length - num + num2);
				IEnumerator<string> enumerator2 = list2.GetEnumerator();
				enumerator2.MoveNext();
				int num3 = 0;
				foreach (GenericPiiMatch item2 in list)
				{
					string current3 = enumerator2.Current;
					stringBuilder.Append(message, num3, item2.Start - num3);
					stringBuilder.Append(current3);
					num3 = item2.End;
					enumerator2.MoveNext();
				}
				stringBuilder.Append(message, num3, message.Length - num3);
				message = stringBuilder.ToString();
			}
			return result;
		}
	}
}
