using System;
using System.Globalization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstDateTimeNode : AstNode
{
	private const string DatePattern = "yyyy-MM-dd";

	private const string DateTimePattern = "yyyy-MM-ddTHH:mm:ss";

	private const string DateTimeOneDigitFractionPattern = "yyyy-MM-ddTHH:mm:ss.f";

	private const string DateTimeTwoDigitsFractionPattern = "yyyy-MM-ddTHH:mm:ss.ff";

	private const string DateTimeThreeDigitsFractionPattern = "yyyy-MM-ddTHH:mm:ss.fff";

	private const string DateTimeFourDigitsFractionPattern = "yyyy-MM-ddTHH:mm:ss.ffff";

	private const string DateTimeFiveDigitsFractionPattern = "yyyy-MM-ddTHH:mm:ss.fffff";

	private const string DateTimeSixDigitsFractionPattern = "yyyy-MM-ddTHH:mm:ss.ffffff";

	private const string DateTimeSevenDigitsFractionPattern = "yyyy-MM-ddTHH:mm:ss.fffffff";

	private static string[] datePatterns = new string[28]
	{
		null, null, null, null, null, null, null, null, null, null,
		"yyyy-MM-dd", null, null, null, null, null, null, null, null, "yyyy-MM-ddTHH:mm:ss",
		null, "yyyy-MM-ddTHH:mm:ss.f", "yyyy-MM-ddTHH:mm:ss.ff", "yyyy-MM-ddTHH:mm:ss.fff", "yyyy-MM-ddTHH:mm:ss.ffff", "yyyy-MM-ddTHH:mm:ss.fffff", "yyyy-MM-ddTHH:mm:ss.ffffff", "yyyy-MM-ddTHH:mm:ss.fffffff"
	};

	public long Value { get; private set; }

	public bool IsTimeSpecified { get; private set; }

	public AstDateTimeNode(int pos, AstStringNode strNode)
		: this(pos, strNode.TextValue, strNode.Position)
	{
	}

	public AstDateTimeNode(int pos, string text)
		: this(pos, text, pos)
	{
	}

	public AstDateTimeNode(int pos, string text, int textPos)
		: base(pos, text)
	{
		if (text == null)
		{
			return;
		}
		if (text.Equals("min", StringComparison.OrdinalIgnoreCase))
		{
			Value = new DateTime(DateTime.MinValue.Ticks, DateTimeKind.Utc).Ticks;
			IsTimeSpecified = true;
			return;
		}
		if (text.Equals("max", StringComparison.OrdinalIgnoreCase))
		{
			Value = new DateTime(DateTime.MaxValue.Ticks, DateTimeKind.Utc).Ticks;
			IsTimeSpecified = true;
			return;
		}
		int num = text.Length;
		string s;
		if (text[num - 1] == 'Z')
		{
			num--;
			s = text.Substring(0, num);
		}
		else
		{
			s = text;
		}
		if (num > datePatterns.Length - 1)
		{
			throw new ParseException(textPos, "illegal datetime format: " + text);
		}
		string text2 = datePatterns[num];
		if (text2 == null)
		{
			throw new ParseException(textPos, "illegal datetime format: " + text);
		}
		DateTime dateTime;
		try
		{
			dateTime = DateTime.ParseExact(s, text2, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
		}
		catch (FormatException ex)
		{
			throw new ParseException(textPos, "unable to parse value " + text + " as a datetime: " + ex.Message);
		}
		IsTimeSpecified = num != "yyyy-MM-dd".Length;
		Value = dateTime.Ticks;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}
}
