using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query;

internal class QueryTemplateHelper
{
	private class TemplateParameter
	{
		private string _StringValue;

		private List<string> _CollectionValue;

		private int _CurrentPosition;

		public string Name { get; set; }

		public bool IsMultiValued { get; set; }

		public bool IsUndefined { get; set; }

		public bool IsRequired { get; set; }

		public bool EncodeValue { get; set; }

		public TemplateParameter()
		{
			IsUndefined = true;
		}

		public void SetValue(object value)
		{
			if (value == null)
			{
				return;
			}
			IsUndefined = false;
			IEnumerable<object> enumerable = value as IEnumerable<object>;
			IEnumerable enumerable2 = value as IEnumerable;
			if (value is string)
			{
				string text = (string)value;
				_StringValue = (EncodeValue ? SPHttpUtility.UrlKeyValueEncode(text) : text);
				IsUndefined = string.IsNullOrEmpty(_StringValue);
				return;
			}
			if (enumerable != null)
			{
				IsMultiValued = true;
				_CollectionValue = new List<string>(enumerable.Select((object item) => ConvertToStringValue(item)));
				return;
			}
			if (enumerable2 != null)
			{
				IsMultiValued = true;
				_CollectionValue = new List<string>();
				{
					foreach (object item in enumerable2)
					{
						_CollectionValue.Add(ConvertToStringValue(item));
					}
					return;
				}
			}
			_StringValue = ConvertToStringValue(value);
			IsUndefined = string.IsNullOrEmpty(_StringValue);
		}

		private string ConvertToStringValue(object value)
		{
			string text = null;
			if (value is string text2)
			{
				return EncodeValue ? SPHttpUtility.UrlKeyValueEncode(text2) : text2;
			}
			if (value is Guid guid)
			{
				return guid.ToString("B");
			}
			return EncodeValue ? SPHttpUtility.UrlKeyValueEncode(value.ToString()) : value.ToString();
		}

		public string GetValue()
		{
			if (!IsMultiValued)
			{
				return _StringValue;
			}
			if (_CollectionValue != null && _CollectionValue.Count > 0)
			{
				_CurrentPosition = 0;
				return _CollectionValue.ElementAt(_CurrentPosition);
			}
			return null;
		}

		public string GetNextValue()
		{
			if (!IsMultiValued)
			{
				return GetValue();
			}
			if (_CollectionValue != null && _CollectionValue.Count > 0 && _CurrentPosition < _CollectionValue.Count)
			{
				return _CollectionValue.ElementAt(_CurrentPosition++);
			}
			return null;
		}

		public bool IsLastValue()
		{
			if (IsMultiValued && _CollectionValue != null)
			{
				return _CurrentPosition >= _CollectionValue.Count;
			}
			return true;
		}

		public void ResetPosition()
		{
			_CurrentPosition = 0;
		}
	}

	private static readonly Guid CategoriesUsedTemplateParametersKillSwitch;

	private static string _TemplatePattern;

	private static RegexStringValidator _RegexValidator;

	private static Regex _TemplatePatternRegex;

	private static readonly Dictionary<string, Func<string, IReadOnlyPropertyCollection, string>> _BuiltInParameterGetters;

	private static readonly HashSet<string> _ParametersToRemoveIfUnresolved;

	static QueryTemplateHelper()
	{
		CategoriesUsedTemplateParametersKillSwitch = new Guid("A1DC209C-D875-4061-AE17-A2E3E7DB60FC");
		_TemplatePattern = "^[^{}]*(((?'Open'{)[^{}]*)+((?'Close-Open'})[^{}]*)+)*(?(Open)(?!))$";
		_RegexValidator = new RegexStringValidator(_TemplatePattern);
		_TemplatePatternRegex = new Regex(_TemplatePattern, RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled);
		_BuiltInParameterGetters = new Dictionary<string, Func<string, IReadOnlyPropertyCollection, string>>(StringComparer.OrdinalIgnoreCase);
		_ParametersToRemoveIfUnresolved = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		PopulateBuiltInParameterGetters();
	}

	private static void PopulateBuiltInParameterGetters()
	{
		_BuiltInParameterGetters.Add("searchTerms", GetSearchTermsValue);
		_BuiltInParameterGetters.Add("searchboxquery", GetSearchBoxQueryValue);
		_BuiltInParameterGetters.Add("startIndex", GetStartIndexValue);
		_BuiltInParameterGetters.Add("startItem", GetStartIndexValue);
		_BuiltInParameterGetters.Add("startPage", GetStartPageValue);
		_BuiltInParameterGetters.Add("itemsPerPage", GetItemsPerPageValue);
		_BuiltInParameterGetters.Add("count", GetItemsPerPageValue);
		_BuiltInParameterGetters.Add("language", GetLanguageValue);
		_BuiltInParameterGetters.Add("inputEncoding", GetEncodingValue);
		_BuiltInParameterGetters.Add("outputEncoding", GetEncodingValue);
		_BuiltInParameterGetters.Add("TODAY", GetTodayValue);
		_ParametersToRemoveIfUnresolved.Add("searchboxquery");
		_ParametersToRemoveIfUnresolved.Add("searchterms");
		_ParametersToRemoveIfUnresolved.Add("actionterms");
		_ParametersToRemoveIfUnresolved.Add("subjectterms");
	}

	internal static bool IsBuiltInParameter(string parameterName)
	{
		return _BuiltInParameterGetters.ContainsKey(parameterName);
	}

	internal static Dictionary<string, bool> GetTemplateParameters(string template, List<string> templateParametersToIgnore = null)
	{
		Dictionary<string, TemplateParameter> templateParameters = GetTemplateParameters(MatchTemplate(template), isParameterNameOnly: true, templateParametersToIgnore, encodeVariables: false, StringComparer.OrdinalIgnoreCase);
		return templateParameters.ToDictionary((KeyValuePair<string, TemplateParameter> paramKey) => paramKey.Key, (KeyValuePair<string, TemplateParameter> paramValue) => paramValue.Value.IsRequired);
	}

	internal static string ReplaceParametersInTemplate(string template, Dictionary<string, object> queryRuleVariables, IReadOnlyPropertyCollection queryProperties, bool encodeVariables, List<string> templateParametersToIgnore = null, Guid? sourceId = null)
	{
		if (string.IsNullOrEmpty(template))
		{
			return template;
		}
		bool flag = queryProperties != null && queryProperties.ContainsKey("EnableFQL") && (bool)queryProperties["EnableFQL"];
		if (sourceId.HasValue && sourceId.Value == Source.LocalSharePointSourceId && flag)
		{
			template = "{?andnot({searchTerms},filter(contentclass:\"urn:content-class:SPSPeople*\"))}";
			ULS.SendTraceTag(4321410u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryTemplateHelper: Illegal result source used for FQL: '{0}'. Rewrite template.", sourceId);
		}
		string text = template;
		try
		{
			_RegexValidator.Validate(template);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1888788u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryTemplateHelper: Invalid syntax in template. {0}", Logs.ExceptionInfo((Exception)ex));
			return null;
		}
		Match match = MatchTemplate(template);
		if (match == null || !match.Success)
		{
			ULS.SendTraceTag(2483916u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryTemplateHelper: Query template transformed to query text. {0}", (!sourceId.HasValue) ? "" : ("Source Id: " + sourceId.Value));
			return text;
		}
		Dictionary<string, TemplateParameter> templateParameters = GetTemplateParameters(match, isParameterNameOnly: false, templateParametersToIgnore, encodeVariables);
		PopulateParameterValues(templateParameters, queryRuleVariables, queryProperties, encodeVariables);
		CategoriesUsedTemplateParameters(templateParameters);
		HashSet<string> hashSet = new HashSet<string>(from param in templateParameters
			where param.Value.IsUndefined
			select param.Key);
		List<string> optionalGroupsToRemove = GetOptionalGroupsToRemove(match, hashSet);
		for (int num = optionalGroupsToRemove.Count - 1; num >= 0; num--)
		{
			text = text.Replace("{" + optionalGroupsToRemove[num] + "}", "");
		}
		text = ExpandGroupsForMultiValuedParameters(text, templateParameters, flag);
		foreach (KeyValuePair<string, TemplateParameter> item in templateParameters)
		{
			if (!item.Value.IsUndefined || _ParametersToRemoveIfUnresolved.Contains(item.Key))
			{
				string value = item.Value.GetValue();
				text = text.Replace("{" + item.Key + "}", (!string.IsNullOrEmpty(value)) ? value.Trim() : "");
				text = text.Replace("{" + item.Key + "?}", (!string.IsNullOrEmpty(value)) ? value.Trim() : "");
			}
		}
		text = RemoveOptionalGroupSyntax(text);
		foreach (string item2 in hashSet)
		{
			if (text.Contains("{" + item2 + "}"))
			{
				ULS.SendTraceTag(1888789u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryTemplateHelper: Cannot replace parameters in template. The value for parameter is missing in the template.");
			}
		}
		if (text != null)
		{
			text = text.Trim();
		}
		text = DanglingRemover.TrimDangling(text, "QueryTemplate");
		ULS.SendTraceTag(2483917u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryTemplateHelper: Query template transformed query text. {0}", (!sourceId.HasValue) ? "" : ("Source Id: " + sourceId.Value));
		return text;
	}

	private static void CategoriesUsedTemplateParameters(Dictionary<string, TemplateParameter> parameters)
	{
		if (SPKillSwitch.IsActivated(CategoriesUsedTemplateParametersKillSwitch, "11/16/2017", "CategoriesUsedTemplateParametersKillSwitch") || parameters == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		foreach (KeyValuePair<string, TemplateParameter> parameter in parameters)
		{
			if (parameter.Key != null)
			{
				if (MatchPrefix(parameter.Key, "SiteCollection.", "RootWeb.", "RootSite."))
				{
					num++;
				}
				else if (MatchPrefix(parameter.Key, "Site.", "Web."))
				{
					num2++;
				}
				else if (MatchPrefix(parameter.Key, "List."))
				{
					num3++;
				}
				else if (MatchPrefix(parameter.Key, "Page.", "Item.", "ListItem."))
				{
					num4++;
				}
				else if (MatchPrefix(parameter.Key, "Term.", "Topic."))
				{
					num5++;
				}
				else if (MatchPrefix(parameter.Key, "TermSet."))
				{
					num6++;
				}
				else if (MatchPrefix(parameter.Key, "User."))
				{
					num7++;
				}
				else if (MatchPrefix(parameter.Key, "UrlToken.", "QueryString.", "Request.", "CurrentDisplayLanguage.", "CurrentDisplayLCID.", "Today.", "TodayLocal."))
				{
					num8++;
				}
				else if (MatchPrefix(parameter.Key, "Index"))
				{
					num9++;
				}
				else
				{
					num10++;
				}
			}
		}
		ULS.SendTraceTag(25825314u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "s:{0},w:{1},l:{2},li:{3},t:{4},ts:{5},u:{6},q:{7},i:{8},o:{9}", num, num2, num3, num4, num5, num6, num7, num8, num9, num10);
	}

	private static bool MatchPrefix(string key, params string[] prefixes)
	{
		bool flag = false;
		if (prefixes != null)
		{
			foreach (string value in prefixes)
			{
				flag |= key.StartsWith(value, StringComparison.OrdinalIgnoreCase);
			}
		}
		return flag;
	}

	private static Match MatchTemplate(string template)
	{
		Match result = null;
		if (!string.IsNullOrEmpty(template))
		{
			result = _TemplatePatternRegex.Match(template);
		}
		return result;
	}

	private static bool IsGuid(string expression)
	{
		Guid result;
		if (!string.IsNullOrEmpty(expression))
		{
			return Guid.TryParse(expression, out result);
		}
		return false;
	}

	private static Dictionary<string, TemplateParameter> GetTemplateParameters(Match match, bool isParameterNameOnly, List<string> templateParametersToIgnore, bool encodeVariables, StringComparer stringComparer = null)
	{
		Dictionary<string, TemplateParameter> dictionary = new Dictionary<string, TemplateParameter>(stringComparer);
		if (match == null || !match.Success)
		{
			return dictionary;
		}
		for (int i = 1; i < match.Groups.Count; i++)
		{
			Group obj = match.Groups[i];
			if (obj.Captures == null || obj.Captures.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < obj.Captures.Count; j++)
			{
				Capture capture = obj.Captures[j];
				if (capture != null && !string.IsNullOrEmpty(capture.Value) && !IsGuid(capture.Value) && !capture.Value.StartsWith("?", StringComparison.OrdinalIgnoreCase) && !capture.Value.StartsWith("|", StringComparison.OrdinalIgnoreCase))
				{
					string text = capture.Value;
					bool isRequired = true;
					if (text.EndsWith("?", StringComparison.OrdinalIgnoreCase))
					{
						isRequired = false;
						text = text.Remove(text.Length - 1, 1);
					}
					string text2 = text;
					if (isParameterNameOnly)
					{
						text2 = GetParameterNameFromToken(text);
					}
					if (dictionary.ContainsKey(text2))
					{
						TemplateParameter templateParameter = dictionary[text2];
						templateParameter.IsRequired = isRequired;
						continue;
					}
					TemplateParameter templateParameter2 = new TemplateParameter();
					templateParameter2.Name = text2;
					templateParameter2.IsRequired = isRequired;
					templateParameter2.EncodeValue = encodeVariables;
					TemplateParameter value = templateParameter2;
					dictionary.Add(text2, value);
				}
			}
		}
		if (templateParametersToIgnore != null)
		{
			foreach (string item in templateParametersToIgnore)
			{
				if (dictionary.ContainsKey(item))
				{
					dictionary.Remove(item);
				}
			}
		}
		return dictionary;
	}

	private static string GetParameterNameFromToken(string token)
	{
		string result = token;
		if (token.StartsWith("TODAY+", StringComparison.OrdinalIgnoreCase) || token.StartsWith("TODAY-", StringComparison.OrdinalIgnoreCase))
		{
			result = "TODAY";
		}
		return result;
	}

	private static void PopulateParameterValues(Dictionary<string, TemplateParameter> parameters, Dictionary<string, object> queryRuleVariables, IReadOnlyPropertyCollection queryProperties, bool encodeVariables)
	{
		foreach (KeyValuePair<string, TemplateParameter> parameter in parameters)
		{
			TemplateParameter value = parameter.Value;
			GetValueFromQueryRuleVariables(value, queryRuleVariables);
			if (value.IsUndefined)
			{
				GetValueFromQueryProperties(value, queryProperties);
			}
			if (value.IsUndefined)
			{
				GetBuiltInParameterValue(value, queryProperties);
			}
		}
	}

	private static void GetValueFromQueryProperties(TemplateParameter param, IReadOnlyPropertyCollection queryProperties)
	{
		if (queryProperties != null && queryProperties.ContainsKey(param.Name))
		{
			param.SetValue(queryProperties[param.Name]);
		}
	}

	private static void GetValueFromQueryRuleVariables(TemplateParameter param, Dictionary<string, object> boundVariables)
	{
		if (boundVariables != null && boundVariables.ContainsKey(param.Name))
		{
			param.SetValue(boundVariables[param.Name]);
		}
	}

	private static void GetBuiltInParameterValue(TemplateParameter param, IReadOnlyPropertyCollection queryProperties)
	{
		if (queryProperties == null)
		{
			return;
		}
		string parameterNameFromToken = GetParameterNameFromToken(param.Name);
		if (_BuiltInParameterGetters.ContainsKey(parameterNameFromToken))
		{
			Func<string, IReadOnlyPropertyCollection, string> func = _BuiltInParameterGetters[parameterNameFromToken];
			if (func != null)
			{
				param.SetValue(func(param.Name, queryProperties));
			}
		}
	}

	private static List<string> GetOptionalGroupsToRemove(Match match, HashSet<string> undefinedParameters)
	{
		List<string> list = new List<string>();
		List<Tuple<Capture, bool>> list2 = new List<Tuple<Capture, bool>>();
		List<Capture> list3 = new List<Capture>();
		for (int i = 1; i < match.Groups.Count; i++)
		{
			Group obj = match.Groups[i];
			if (string.IsNullOrEmpty(obj.Value))
			{
				continue;
			}
			foreach (Capture capture in obj.Captures)
			{
				if (string.IsNullOrEmpty(capture.Value))
				{
					continue;
				}
				if (capture.Value.StartsWith("?", StringComparison.OrdinalIgnoreCase))
				{
					List<Capture> list4 = new List<Capture>();
					list4.AddRange(from tuple in list2
						where tuple.Item1.Index > capture.Index && tuple.Item1.Index + tuple.Item1.Length < capture.Index + capture.Length && !tuple.Item2
						select tuple.Item1);
					if (list4.Count <= 0)
					{
						continue;
					}
					foreach (Capture item in list4)
					{
						Predicate<Tuple<Capture, bool>> match2 = (Tuple<Capture, bool> tuple) => tuple.Item1 == item;
						int num = list2.FindIndex(match2);
						if (num >= 0)
						{
							list2.RemoveAt(num);
						}
					}
					List<Capture> list5 = new List<Capture>();
					list5.AddRange(list3.Where((Capture param) => param.Index > capture.Index && param.Index + param.Length < capture.Index + capture.Length));
					if (list5.Count > 0)
					{
						foreach (Capture item3 in list5)
						{
							list3.Remove(item3);
						}
					}
					list3.Add(capture);
				}
				else
				{
					bool flag = capture.Value.EndsWith("?", StringComparison.OrdinalIgnoreCase);
					string item2 = (flag ? capture.Value.Remove(capture.Value.Length - 1, 1) : capture.Value);
					if (undefinedParameters.Contains(item2))
					{
						list2.Add(new Tuple<Capture, bool>(capture, flag));
					}
				}
			}
		}
		list.AddRange(from selectTuple in list2
			where selectTuple.Item2
			select selectTuple.Item1.Value);
		list.AddRange(list3.Select((Capture param) => param.Value));
		return list;
	}

	private static string ExpandGroupsForMultiValuedParameters(string inputString, Dictionary<string, TemplateParameter> parameters, bool isFQL)
	{
		string text = inputString;
		while (text.Contains("{|"))
		{
			Match match = _TemplatePatternRegex.Match(text);
			if (!match.Success)
			{
				return text;
			}
			for (int i = 1; i < match.Groups.Count; i++)
			{
				Group obj = match.Groups[i];
				if (string.IsNullOrEmpty(obj.Value))
				{
					continue;
				}
				foreach (Capture capture in obj.Captures)
				{
					if (!string.IsNullOrEmpty(capture.Value) && capture.Value.StartsWith("|", StringComparison.OrdinalIgnoreCase))
					{
						string inputString2 = capture.Value.Substring(1);
						string expandedGroup = GetExpandedGroup(inputString2, parameters, isFQL);
						text = text.Replace("{" + capture.Value + "}", (!string.IsNullOrEmpty(expandedGroup)) ? expandedGroup.Trim() : "");
						break;
					}
				}
			}
		}
		return text;
	}

	private static string GetExpandedGroup(string inputString, Dictionary<string, TemplateParameter> parameters, bool isFQL)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Match match = _TemplatePatternRegex.Match(inputString);
		Dictionary<string, TemplateParameter> templateParameters = GetTemplateParameters(match, isParameterNameOnly: false, null, encodeVariables: false);
		IEnumerable<TemplateParameter> enumerable = from inputStringParam in templateParameters
			join param in parameters on inputStringParam.Key equals param.Key
			select param.Value;
		bool flag = false;
		IEnumerable<TemplateParameter> source = enumerable.Where((TemplateParameter param) => param.IsMultiValued && !param.IsUndefined);
		bool flag2 = source.Count() > 0;
		while (!flag)
		{
			string text = inputString;
			foreach (TemplateParameter item in enumerable)
			{
				if (item != null && !item.IsUndefined)
				{
					string nextValue = item.GetNextValue();
					text = text.Replace("{" + item.Name + "}", (!string.IsNullOrEmpty(nextValue)) ? nextValue.Trim() : "");
					text = text.Replace("{" + item.Name + "?}", (!string.IsNullOrEmpty(nextValue)) ? nextValue.Trim() : "");
					if (item.IsMultiValued && item.IsLastValue())
					{
						flag = true;
					}
				}
			}
			if (!flag2)
			{
				stringBuilder.Append(text);
				flag = true;
			}
			else if (stringBuilder.Length == 0)
			{
				if (isFQL)
				{
					stringBuilder.AppendFormat("OR({0}", text);
				}
				else
				{
					stringBuilder.AppendFormat("(({0})", text);
				}
			}
			else if (isFQL)
			{
				stringBuilder.AppendFormat(",{0}", text);
			}
			else
			{
				stringBuilder.AppendFormat(" OR ({0})", text);
			}
		}
		if (stringBuilder.Length > 0 && flag2)
		{
			stringBuilder.Append(")");
		}
		foreach (TemplateParameter item2 in enumerable)
		{
			item2.ResetPosition();
		}
		return stringBuilder.ToString();
	}

	private static string RemoveOptionalGroupSyntax(string inputString)
	{
		string text = inputString;
		while (text.Contains("{?"))
		{
			Match match = _TemplatePatternRegex.Match(text);
			if (!match.Success)
			{
				return text;
			}
			for (int i = 1; i < match.Groups.Count; i++)
			{
				Group obj = match.Groups[i];
				if (string.IsNullOrEmpty(obj.Value))
				{
					continue;
				}
				foreach (Capture capture in obj.Captures)
				{
					if (!string.IsNullOrEmpty(capture.Value) && capture.Value.StartsWith("?", StringComparison.OrdinalIgnoreCase))
					{
						text = text.Replace("{" + capture.Value + "}", (capture.Value.Length > 1) ? capture.Value.Substring(1) : string.Empty);
					}
				}
			}
		}
		return text;
	}

	private static string GetSearchTermsValue(string token, IReadOnlyPropertyCollection queryProperties)
	{
		if (queryProperties != null && queryProperties.ContainsKey("QueryText"))
		{
			return (string)queryProperties["QueryText"];
		}
		return null;
	}

	private static string GetSearchBoxQueryValue(string token, IReadOnlyPropertyCollection queryProperties)
	{
		if (queryProperties != null && queryProperties.ContainsKey("OriginalQueryText"))
		{
			return (string)queryProperties["OriginalQueryText"];
		}
		return null;
	}

	private static string GetStartIndexValue(string token, IReadOnlyPropertyCollection queryProperties)
	{
		if (queryProperties != null && queryProperties.ContainsKey("StartRow") && queryProperties["StartRow"] != null)
		{
			return queryProperties[""].ToString();
		}
		return null;
	}

	private static string GetStartPageValue(string token, IReadOnlyPropertyCollection queryProperties)
	{
		if (queryProperties != null && queryProperties.ContainsKey("RowsPerPage") && queryProperties["RowsPerPage"] != null)
		{
			return (((int)queryProperties["RowsPerPage"] != 0) ? ((int)queryProperties["StartRow"] / (int)queryProperties["RowsPerPage"]) : 0).ToString();
		}
		return null;
	}

	private static string GetItemsPerPageValue(string token, IReadOnlyPropertyCollection queryProperties)
	{
		if (queryProperties != null && queryProperties.ContainsKey("RowsPerPage") && queryProperties["RowsPerPage"] != null)
		{
			return queryProperties["RowsPerPage"].ToString();
		}
		return null;
	}

	private static string GetLanguageValue(string token, IReadOnlyPropertyCollection queryProperties)
	{
		if (queryProperties != null && queryProperties.ContainsKey("Culture") && queryProperties["Culture"] != null)
		{
			CultureInfo cultureInfo = (CultureInfo)queryProperties["Culture"];
			return cultureInfo.IetfLanguageTag;
		}
		return null;
	}

	private static string GetEncodingValue(string token, IReadOnlyPropertyCollection queryProperties)
	{
		return "utf-8";
	}

	private static string GetTodayValue(string token, IReadOnlyPropertyCollection queryProperties)
	{
		string parameterNameFromToken = GetParameterNameFromToken(token);
		DateTime dateTime = DateTime.Now;
		if (queryProperties != null && queryProperties.ContainsKey(parameterNameFromToken))
		{
			object obj = queryProperties[parameterNameFromToken];
			if (obj is DateTime)
			{
				dateTime = (DateTime)obj;
			}
			else if (obj is string)
			{
				dateTime = DateTime.Parse((string)obj, CultureInfo.InvariantCulture);
			}
		}
		char[] trimChars = new char[4] { '[', ']', '{', '}' };
		token = token.Trim(trimChars).Trim();
		string s = token.Substring(5);
		int result = 0;
		if (int.TryParse(s, out result))
		{
			return dateTime.AddDays(result).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
		}
		return dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
	}
}
