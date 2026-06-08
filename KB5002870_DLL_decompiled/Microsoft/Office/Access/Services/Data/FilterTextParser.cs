using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Data;

internal static class FilterTextParser
{
	private class FilterTerm
	{
		private string m_term;

		private DateTime? m_termAsDateTime;

		private FieldInfo m_field;

		private bool m_literal;

		private CultureInfo m_culture;

		public FilterTerm(string term, FieldInfo field, bool literal, CultureInfo culture)
		{
			m_term = term;
			m_field = field;
			m_literal = literal;
			m_culture = culture;
			if (DateTime.TryParse(term, culture, DateTimeStyles.NoCurrentDateDefault, out var result))
			{
				m_termAsDateTime = result;
				m_literal = true;
			}
		}

		public SqlString GenerateCondition(IEnumerable<FieldInfo> fields, bool useFullTextSearch)
		{
			if (m_field != null)
			{
				List<FieldInfo> list = new List<FieldInfo>();
				list.Add(m_field);
				fields = list;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1861008u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "Getting conditions for term {0} with culture '{1}'. Fields='{2}', useFullTextSearch='{3}'.", m_term, m_culture.Name, string.Join(";", fields), useFullTextSearch.ToString());
			}
			IEnumerable<SqlString> enumeratedConditions = GetEnumeratedConditions(fields, useFullTextSearch);
			if (enumeratedConditions.Any())
			{
				return SqlScript.EncloseInParens(enumeratedConditions.SeparateBy(" OR "));
			}
			return SqlString.Constant("(0 <> 0)");
		}

		private IEnumerable<SqlString> GetEnumeratedConditions(IEnumerable<FieldInfo> fields, bool useFullTextSearch)
		{
			foreach (SqlString item in ConditionsForTextFields(fields, useFullTextSearch))
			{
				yield return item;
			}
			if (int.TryParse(m_term, NumberStyles.Integer | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowCurrencySymbol, m_culture, out var termAsInt))
			{
				ULS.SendTraceTag(1861009u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "Term {0} is an integer in culture {1}. Value='{2}'.", m_term, m_culture.Name, termAsInt.ToString(CultureInfo.InvariantCulture));
				foreach (SqlString item2 in ConditionsForIntFields(fields, termAsInt))
				{
					yield return item2;
				}
			}
			if (TryParseDoubleAllowPercent(m_term, NumberStyles.Float | NumberStyles.AllowThousands | NumberStyles.AllowCurrencySymbol, m_culture, out var termAsDouble, out var isPercent))
			{
				ULS.SendTraceTag(1861010u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "Term {0} is a double in culture {1}. Value='{2}', isPercent='{3}'.", m_term, m_culture.Name, termAsDouble.ToString(CultureInfo.InvariantCulture), isPercent.ToString());
				foreach (SqlString item3 in ConditionsForFloatFields(fields, termAsDouble, isPercent))
				{
					yield return item3;
				}
			}
			if (!m_termAsDateTime.HasValue)
			{
				yield break;
			}
			ULS.SendTraceTag(1861011u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "Term {0} is a date/time in culture {1}. Value='{2}'.", m_term, m_culture.Name, m_termAsDateTime.ToString());
			if (m_termAsDateTime.Value.Date.Ticks != 0)
			{
				foreach (SqlString item4 in ConditionsForDateTimeFields(fields, m_termAsDateTime.Value))
				{
					yield return item4;
				}
				if (m_termAsDateTime.Value.TimeOfDay.Ticks != 0)
				{
					yield break;
				}
				{
					foreach (SqlString item5 in ConditionsForDateFields(fields, m_termAsDateTime.Value))
					{
						yield return item5;
					}
					yield break;
				}
			}
			foreach (SqlString item6 in ConditionsForTimeFields(fields, m_termAsDateTime.Value))
			{
				yield return item6;
			}
		}

		private static bool TryParseDoubleAllowPercent(string s, NumberStyles styles, CultureInfo culture, out double result, out bool isPercent)
		{
			int num = s.IndexOf(culture.NumberFormat.PercentSymbol, StringComparison.Ordinal);
			isPercent = num != -1;
			string s2 = ((!isPercent) ? s : s.Remove(num, 1).Trim());
			bool flag = double.TryParse(s2, styles, culture, out result);
			if (flag && isPercent)
			{
				result /= 100.0;
			}
			return flag;
		}

		private IEnumerable<SqlString> ConditionsForTextFields(IEnumerable<FieldInfo> fields, bool useFullTextSearch)
		{
			fields = fields.Where((FieldInfo fieldInfo) => fieldInfo.FieldType == SqlDbType.NVarChar);
			IEnumerable<FieldInfo> fieldsToFullTextSearch = fields.Where((FieldInfo fieldInfo) => useFullTextSearch && fieldInfo.FullTextSearchEligible);
			foreach (IGrouping<string, FieldInfo> fieldGroup in from fieldInfo in fieldsToFullTextSearch
				group fieldInfo by (!fieldInfo.IsLookupDisplayField) ? fieldInfo.CurrentTableName : fieldInfo.JoinedTableIdentifier)
			{
				SqlString containsClause = fieldGroup.Select((FieldInfo fieldInfo) => fieldInfo.GetFullyQualifiedDisplayField(aliasLookups: false)).SeparateBy(", ");
				if (fieldGroup.Count() > 1)
				{
					containsClause = SqlScript.EncloseInParens(containsClause);
				}
				string termSanitizedForFts = new string(m_term.Select((char c) => (!char.IsPunctuation(c) || c == '\'' || c == '_') ? c : ' ').ToArray());
				string wildcard = (m_literal ? string.Empty : "*");
				string searchTerm = termSanitizedForFts + wildcard;
				if (!m_literal || searchTerm.Contains(' '))
				{
					searchTerm = '"' + searchTerm + '"';
				}
				containsClause += SqlString.Constant(", ") + SqlString.Value(searchTerm);
				yield return SqlString.Constant("CONTAINS ") + SqlScript.EncloseInParens(containsClause);
			}
			SqlString escapeClause = SqlString.Empty;
			Regex troubleCharacters = new Regex("([\\[\\]%_\\\\])");
			string termSanitizedForLike = troubleCharacters.Replace(m_term, (Match match) => "\\" + match.Value);
			if (termSanitizedForLike != m_term)
			{
				escapeClause = SqlString.Constant(" ESCAPE N'\\'");
			}
			SqlString likeStatement = SqlString.Constant(" LIKE ") + SqlString.Value('%' + termSanitizedForLike + '%') + escapeClause;
			foreach (FieldInfo field in fields.Except(fieldsToFullTextSearch))
			{
				yield return field.GetFullyQualifiedDisplayField(aliasLookups: false) + likeStatement;
			}
		}

		private IEnumerable<SqlString> ConditionsForIntFields(IEnumerable<FieldInfo> fields, int termAsInt)
		{
			foreach (FieldInfo field in fields)
			{
				if (field.FieldType == SqlDbType.Int)
				{
					yield return field.GetFullyQualifiedDisplayField(aliasLookups: false) + SqlString.Constant(" = ") + SqlString.ValueAsConstant(termAsInt);
				}
			}
		}

		private IEnumerable<SqlString> ConditionsForFloatFields(IEnumerable<FieldInfo> fields, double termAsDouble, bool isPercent)
		{
			GetBoundsForFloatField(m_term, m_culture, termAsDouble, isPercent, out var lowerBound, out var upperBound);
			if (lowerBound == upperBound)
			{
				GetBoundsForFloatField(lowerBound.ToString(), CultureInfo.InvariantCulture, termAsDouble, isPercent, out lowerBound, out upperBound);
			}
			SqlString lowerBoundComparison = ((termAsDouble > 0.0) ? SqlString.Constant(" >= ") : SqlString.Constant(" > "));
			SqlString upperBoundComparison = ((termAsDouble < 0.0) ? SqlString.Constant(" <= ") : SqlString.Constant(" < "));
			foreach (FieldInfo field in fields)
			{
				if (field.FieldType == SqlDbType.Float || field.FieldType == SqlDbType.Decimal)
				{
					SqlString fullyQualifiedDisplayField = field.GetFullyQualifiedDisplayField(aliasLookups: false);
					if (lowerBound != upperBound)
					{
						yield return SqlScript.EncloseInParens(fullyQualifiedDisplayField + lowerBoundComparison + lowerBound + SqlString.Constant(" AND ") + fullyQualifiedDisplayField + upperBoundComparison + upperBound);
					}
					else
					{
						yield return fullyQualifiedDisplayField + SqlString.Constant(" = ") + SqlString.ValueAsConstant(termAsDouble);
					}
				}
			}
		}

		private static void GetBoundsForFloatField(string termAsString, CultureInfo culture, double termAsDouble, bool isPercent, out SqlString lowerBound, out SqlString upperBound)
		{
			int num = 0;
			int num2 = 0;
			int num3 = termAsString.IndexOf("E", 0, termAsString.Length - 1, StringComparison.OrdinalIgnoreCase);
			if (num3 != -1)
			{
				num = int.Parse(termAsString.Substring(num3 + 1), culture);
			}
			int num4 = termAsString.IndexOf(culture.NumberFormat.NumberDecimalSeparator, StringComparison.Ordinal);
			if (num4 != -1)
			{
				num2 = termAsString.Substring(num4 + 1).TakeWhile(char.IsDigit).Count();
			}
			if (isPercent)
			{
				num2 += 2;
			}
			double num5 = Math.Pow(10.0, num - num2);
			if (termAsDouble >= 0.0)
			{
				lowerBound = SqlString.ValueAsConstant(termAsDouble - num5 / 2.0);
				upperBound = SqlString.ValueAsConstant(termAsDouble + num5);
			}
			else
			{
				lowerBound = SqlString.ValueAsConstant(termAsDouble - num5);
				upperBound = SqlString.ValueAsConstant(termAsDouble + num5 / 2.0);
			}
			ULS.SendTraceTag(1861012u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "Float field bounds calculated for term {0}. precision='{1}', lowerBound='{2}', upperBound='{3}'.", termAsString, num5.ToString(CultureInfo.InvariantCulture), lowerBound.ToString(), upperBound.ToString());
		}

		private IEnumerable<SqlString> ConditionsForDateTimeFields(IEnumerable<FieldInfo> fields, DateTime termAsDateTime)
		{
			SqlString lowerBound = SqlString.ValueAsConstant(termAsDateTime, SqlDateTimeFormat.DateTime);
			SqlString upperBound = ((termAsDateTime.TimeOfDay.Ticks == 0) ? SqlString.ValueAsConstant(termAsDateTime.AddDays(1.0), SqlDateTimeFormat.DateTime) : ((termAsDateTime.Second == 0 && termAsDateTime.Millisecond == 0) ? SqlString.ValueAsConstant(termAsDateTime.AddMinutes(1.0), SqlDateTimeFormat.DateTime) : SqlString.ValueAsConstant(termAsDateTime.AddSeconds(1.0), SqlDateTimeFormat.DateTime)));
			ULS.SendTraceTag(1861013u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "Date/Time field bounds calculated for term {0}. lowerBound='{1}', upperBound='{2}'.", m_term, lowerBound.ToString(), upperBound.ToString());
			foreach (FieldInfo field in fields)
			{
				if (field.FieldType == SqlDbType.DateTime2)
				{
					SqlString fullyQualifiedDisplayField = field.GetFullyQualifiedDisplayField(aliasLookups: false);
					yield return SqlScript.EncloseInParens(fullyQualifiedDisplayField + SqlString.Constant(" >= ") + lowerBound + SqlString.Constant(" AND ") + fullyQualifiedDisplayField + SqlString.Constant(" < ") + upperBound);
				}
			}
		}

		private IEnumerable<SqlString> ConditionsForDateFields(IEnumerable<FieldInfo> fields, DateTime termAsDateTime)
		{
			SqlString date = SqlString.ValueAsConstant(termAsDateTime, SqlDateTimeFormat.Date);
			foreach (FieldInfo field in fields)
			{
				if (field.FieldType == SqlDbType.Date)
				{
					yield return field.GetFullyQualifiedDisplayField(aliasLookups: false) + SqlString.Constant(" = ") + date;
				}
			}
		}

		private IEnumerable<SqlString> ConditionsForTimeFields(IEnumerable<FieldInfo> fields, DateTime termAsDateTime)
		{
			SqlString lowerBound = SqlString.ValueAsConstant(termAsDateTime, SqlDateTimeFormat.Time);
			DateTime upperBoundTime = ((termAsDateTime.Second == 0 && termAsDateTime.Millisecond == 0) ? termAsDateTime.AddMinutes(1.0) : termAsDateTime.AddSeconds(1.0));
			SqlString upperBound = null;
			if (upperBoundTime.Date.Ticks == 0)
			{
				upperBound = SqlString.ValueAsConstant(upperBoundTime, SqlDateTimeFormat.Time);
			}
			ULS.SendTraceTag(1861014u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "Time field bounds calculated for term {0}. lowerBound='{1}', upperBound='{2}'.", m_term, (lowerBound == null) ? "null" : lowerBound.ToString(), (upperBound == null) ? "null" : upperBound.ToString());
			foreach (FieldInfo field in fields)
			{
				if (field.FieldType == SqlDbType.Time)
				{
					SqlString fullyQualifiedDisplayField = field.GetFullyQualifiedDisplayField(aliasLookups: false);
					if (upperBound != null)
					{
						yield return SqlScript.EncloseInParens(fullyQualifiedDisplayField + SqlString.Constant(" >= ") + lowerBound + SqlString.Constant(" AND ") + fullyQualifiedDisplayField + SqlString.Constant(" < ") + upperBound);
					}
					else
					{
						yield return fullyQualifiedDisplayField + SqlString.Constant(" >= ") + lowerBound;
					}
				}
			}
		}
	}

	public static SqlString SqlFromFilterText(FilterInfoEx filter, bool useFullTextSearch)
	{
		if (filter == null || filter.Text == null || filter.Fields == null)
		{
			return null;
		}
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(filter.Culture);
		IEnumerable<FilterTerm> source = ParseFilterTerms(filter, cultureInfo);
		if (filter.Fields.List == null || !filter.Fields.List.Any() || !source.Any())
		{
			return null;
		}
		return source.Select((FilterTerm term) => term.GenerateCondition(filter.FieldsInfo, useFullTextSearch)).SeparateBy(" AND ");
	}

	private static IEnumerable<FilterTerm> ParseFilterTerms(FilterInfoEx filter, CultureInfo culture)
	{
		int currentCharIndex = 0;
		while (currentCharIndex < filter.Text.Length)
		{
			if (filter.Text[currentCharIndex] == ' ')
			{
				currentCharIndex++;
				continue;
			}
			FieldInfo field = null;
			if (currentCharIndex + 1 < filter.Text.Length && filter.Text[currentCharIndex] == '"')
			{
				int num = filter.Text.IndexOf('"', currentCharIndex + 1);
				if (num >= 0 && num + 2 < filter.Text.Length && filter.Text[num + 1] == ':')
				{
					string fieldname = filter.Text.Substring(currentCharIndex + 1, num - currentCharIndex - 1);
					field = filter.FieldsInfo.FirstOrDefault((FieldInfo f) => (!f.IsLookupDisplayField) ? (string.Compare(fieldname, f.FieldName, ignoreCase: true, culture) == 0) : (string.Compare(fieldname, f.ForeignKeyField, ignoreCase: true, culture) == 0));
					if (field != null)
					{
						currentCharIndex = num + 2;
					}
				}
			}
			else
			{
				int num2 = filter.Text.IndexOfAny(new char[2] { ':', ' ' }, currentCharIndex);
				if (num2 >= 0 && num2 + 1 < filter.Text.Length && filter.Text[num2] == ':')
				{
					string fieldname2 = filter.Text.Substring(currentCharIndex, num2 - currentCharIndex);
					field = filter.FieldsInfo.FirstOrDefault((FieldInfo f) => (!f.IsLookupDisplayField) ? (string.Compare(fieldname2, f.FieldName, ignoreCase: true, culture) == 0) : (string.Compare(fieldname2, f.ForeignKeyField, ignoreCase: true, culture) == 0));
					if (field != null)
					{
						currentCharIndex = num2 + 1;
					}
				}
			}
			bool literal = false;
			_ = string.Empty;
			string word;
			if (currentCharIndex + 1 < filter.Text.Length && filter.Text[currentCharIndex] == '"')
			{
				literal = true;
				int num3 = filter.Text.IndexOf('"', currentCharIndex + 1);
				if (num3 >= 0)
				{
					word = filter.Text.Substring(currentCharIndex + 1, num3 - currentCharIndex - 1);
					currentCharIndex = num3 + 1;
				}
				else
				{
					word = filter.Text.Substring(currentCharIndex + 1);
					currentCharIndex = filter.Text.Length;
				}
			}
			else
			{
				int num4 = filter.Text.IndexOf(' ', currentCharIndex);
				if (num4 >= 0)
				{
					word = filter.Text.Substring(currentCharIndex, num4 - currentCharIndex);
					currentCharIndex = num4 + 1;
				}
				else
				{
					word = filter.Text.Substring(currentCharIndex);
					currentCharIndex = filter.Text.Length;
				}
			}
			if (!word.All((char c) => char.IsPunctuation(c) || char.IsSymbol(c) || char.IsWhiteSpace(c)))
			{
				ULS.SendTraceTag(1861015u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "Parsed filter term. Term='{0}', Field='{1}', Literal='{2}'.", word, (field == null) ? "null" : field.FieldName, literal.ToString());
				yield return new FilterTerm(word, field, literal, culture);
			}
		}
	}
}
