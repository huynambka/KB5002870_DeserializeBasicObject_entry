using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Access.Services.Design;

public class NameFixupHelper
{
	private const string LookBehindForOpeningBracket = "(?<=\\[\\s*)";

	private const string LookBehindForNoWordCharactersAfterNonWord = "(?<!\\W*\\w+\\s*)";

	private const string LookBehindForNoWordCharacterOrBracketAfterNonWord = "(?<!\\W*[\\[\\w]+\\s*)";

	private const string LookAheadForClosingBracketAndDot = "(?=\\s*\\]\\s*\\.)";

	private const string LookAheadForDot = "\\b(?=(\\s*\\.))";

	private const string LookAheadForClosingBracketAndNoDot = "(?=\\s*\\](?!(\\s*\\.)))";

	private const string LookAheadForNoWordCharacterOrDot = "\\b(?!(\\s*[\\w\\.]))";

	private const string LookAheadForNoWordBracketOrDot = "\\b(?!\\s*[\\w\\]\\.])";

	private readonly string m_oldName;

	private readonly string m_newName;

	public NameFixupHelper(string oldName, string newName)
	{
		m_oldName = oldName;
		m_newName = newName;
	}

	public string FixupTable(string originalValue)
	{
		if (m_oldName.StartsWith("?", StringComparison.Ordinal))
		{
			return LegacyReplaceForNameStartingWithQuestionMark(originalValue, m_oldName, m_newName);
		}
		return ValueWithTableNameReplaced(ValueWithTableNameInBracketsReplaced(originalValue));
	}

	public string FixupTableWithBrackets(string originalValue)
	{
		if (m_oldName.StartsWith("?", StringComparison.Ordinal))
		{
			return LegacyReplaceForNameStartingWithQuestionMark(originalValue, m_oldName, StringUtilities.Bracket(m_newName));
		}
		return ValueWithTableNameReplaced(ValueWithUnbracketedTableNameReplaced(ValueWithTableNameInBracketsReplaced(originalValue)));
	}

	public string FixupColumn(string originalValue)
	{
		if (m_oldName.StartsWith("?", StringComparison.Ordinal))
		{
			return LegacyReplaceForNameStartingWithQuestionMark(originalValue, m_oldName, m_newName);
		}
		return ValueWithColumnNameReplaced(ValueWithColumnNameInBracketsReplaced(originalValue));
	}

	public string FixupColumnWithBrackets(string originalValue)
	{
		if (m_oldName.StartsWith("?", StringComparison.Ordinal))
		{
			return LegacyReplaceForNameStartingWithQuestionMark(originalValue, m_oldName, StringUtilities.Bracket(m_newName));
		}
		return ValueWithColumnNameReplaced(ValueWithUnbracketedColumnNameReplaced(ValueWithColumnNameInBracketsReplaced(originalValue)));
	}

	private string ValueWithUnbracketedColumnNameReplaced(string originalValue)
	{
		return Regex.Replace(originalValue, "(?<!\\W*[\\[\\w]+\\s*)" + m_oldName + "\\b(?!\\s*[\\w\\]\\.])", StringUtilities.Bracket(m_newName));
	}

	private string ValueWithColumnNameReplaced(string originalValue)
	{
		return Regex.Replace(originalValue, "(?<!\\W*[\\[\\w]+\\s*)" + m_oldName + "\\b(?!(\\s*[\\w\\.]))", m_newName);
	}

	private string ValueWithUnbracketedTableNameReplaced(string value)
	{
		return Regex.Replace(value, "(?<!\\W*[\\[\\w]+\\s*)" + m_oldName + "\\b(?=(\\s*\\.))", StringUtilities.Bracket(m_newName));
	}

	private string ValueWithTableNameReplaced(string originalValue)
	{
		return Regex.Replace(originalValue, "(?<!\\W*\\w+\\s*)" + m_oldName + "\\b(?=(\\s*\\.))", m_newName);
	}

	private string ValueWithTableNameInBracketsReplaced(string originalValue)
	{
		return Regex.Replace(originalValue, "(?<=\\[\\s*)" + m_oldName + "(?=\\s*\\]\\s*\\.)", m_newName);
	}

	private string ValueWithColumnNameInBracketsReplaced(string originalValue)
	{
		return Regex.Replace(originalValue, "(?<=\\[\\s*)" + m_oldName + "(?=\\s*\\](?!(\\s*\\.)))", m_newName);
	}

	private static string LegacyReplaceForNameStartingWithQuestionMark(string originalValue, string oldName, string bracketedNewName)
	{
		return Regex.Replace(originalValue, string.Format(CultureInfo.InvariantCulture, "\\?{0}\\b", new object[1] { oldName }), bracketedNewName);
	}
}
