using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Microsoft.SharePoint.Publishing.Design;

internal class DesignReader : StreamReader
{
	private struct ProcessState
	{
		internal string characterDataTag;

		internal bool selfClosingTag;

		internal bool inAttributes;

		internal bool inDisplayTemplateCode;

		internal bool inAttribute;

		internal char attributeSurroundChar;
	}

	private const string AttributeEquals = "=";

	private const string Quote = "\"";

	private const string SingleQuote = "'";

	private const string TagOpen = "<";

	private const string TagClose = ">";

	private const string TagClosing = "/";

	private const string ScriptTag = "script";

	private const string StyleTag = "style";

	private const string ImageTag = "img";

	private const string LinkTag = "link";

	private const string InputTag = "input";

	private const string MetaTag = "meta";

	private const string HrTag = "hr";

	private const string BrTag = "br";

	private const string Comment = "//";

	private const string NewLine = "\n";

	private const string EncodedNewLine = "&#10;";

	internal const string StartCData = "<![CDATA[";

	internal const string EndCData = "]]>";

	private const string CommentStartCData = "//<![CDATA[";

	private const string CommentEndCData = "//]]>";

	private char[] lineProcessed;

	private int linePosition;

	private int lineProcessedLength;

	private static readonly Regex htmlStartTags = new Regex("<(?'IsClosingTag'(|/))(?'TagName'[\\w:]+)", RegexOptions.Compiled);

	private static readonly Regex htmlAttribute = new Regex("(?'WhiteSpace'^| )(?'AttributeName'[^\\s=>]+)(=((?'AttributeQuote'\")(?'AttributeValue'[^\"]*)(?'AttributeEndQuote'\"?)|(?'AttributeQuote'')(?'AttributeValue'[^']*)(?'AttributeEndQuote''?)|(?'AttributeQuote')(?'AttributeValue'[^\"'][^\\s>]*)))", RegexOptions.Compiled);

	private static readonly Regex htmlEndTags = new Regex("\\s*(?'IsSelfClosing'(|/))>", RegexOptions.Compiled);

	private ProcessState currentState;

	public DesignReader(Stream input)
		: base(input)
	{
		currentState = default(ProcessState);
		currentState.inAttributes = false;
		currentState.characterDataTag = null;
		currentState.selfClosingTag = false;
	}

	private static void EncodeAmps(StringBuilder sb, string line)
	{
		int num = 0;
		checked
		{
			for (int num2 = line.IndexOf("&", num, StringComparison.OrdinalIgnoreCase); num2 != -1; num2 = line.IndexOf("&", num, StringComparison.OrdinalIgnoreCase))
			{
				sb.Append(line.Substring(num, num2 - num));
				char[] array = null;
				int num3 = line.IndexOf(";", num2, StringComparison.OrdinalIgnoreCase);
				if (num3 == -1)
				{
					array = new char[1] { '&' };
				}
				else
				{
					string text = line.Substring(num2, num3 - num2 + 1);
					string text2 = HttpUtility.HtmlDecode(text);
					array = ((!(text != text2)) ? new char[1] { '&' } : text2.ToCharArray());
				}
				char[] array2 = array;
				foreach (char value in array2)
				{
					sb.Append("&#");
					sb.Append(Convert.ToInt64(value));
					sb.Append(";");
				}
				num = ((num3 == -1) ? (num2 + 1) : (num3 + 1));
			}
			sb.Append(line.Substring(num));
		}
	}

	private static void EncodeAttributeValue(StringBuilder sb, string line)
	{
		line = line.Replace("\n", "&#10;");
		EncodeAmps(sb, line);
	}

	private void ProcessTextBeforeMatch(StringBuilder sb, Match match, string line, int positionInLine)
	{
		if (match.Index > positionInLine)
		{
			ProcessText(sb, line.Substring(positionInLine, checked(match.Index - positionInLine)));
		}
	}

	private int ProcessStartTag(StringBuilder sb, Match htmlStartTag, string line, int positionInLine)
	{
		ProcessTextBeforeMatch(sb, htmlStartTag, line, positionInLine);
		Group obj = htmlStartTag.Groups["TagName"];
		string value = obj.Value;
		checked
		{
			if (currentState.characterDataTag != null && currentState.characterDataTag != value)
			{
				sb.Append("<");
				return htmlStartTag.Index + 1;
			}
			Group obj2 = htmlStartTag.Groups["IsClosingTag"];
			bool flag = obj2.Value == "/";
			currentState.selfClosingTag = false;
			currentState.characterDataTag = null;
			bool flag2 = false;
			if (string.Compare(value, "script", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value, "style", StringComparison.OrdinalIgnoreCase) == 0)
			{
				flag2 = true;
				currentState.characterDataTag = value;
			}
			else if (string.Compare(value, "img", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value, "input", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value, "meta", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value, "hr", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value, "link", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value, "br", StringComparison.OrdinalIgnoreCase) == 0)
			{
				currentState.selfClosingTag = true;
				if (flag)
				{
					return htmlStartTag.Index + htmlStartTag.Length;
				}
			}
			if (flag2 && flag)
			{
				sb.Append("//");
				sb.Append("]]>");
				currentState.characterDataTag = null;
			}
			sb.Append("<");
			if (flag)
			{
				sb.Append("/");
			}
			sb.Append(value);
			currentState.inAttributes = true;
			return htmlStartTag.Index + htmlStartTag.Length;
		}
	}

	private int ProcessAttribute(StringBuilder sb, Match attribute, string line, int positionInLine)
	{
		checked
		{
			if (currentState.inAttribute)
			{
				int num = line.IndexOf(currentState.attributeSurroundChar);
				if (num == -1)
				{
					EncodeAttributeValue(sb, line);
					return line.Length;
				}
				string line2 = line.Substring(0, num);
				currentState.inAttribute = false;
				EncodeAttributeValue(sb, line2);
				sb.Append(currentState.attributeSurroundChar);
				return num + 1;
			}
			ProcessTextBeforeMatch(sb, attribute, line, positionInLine);
			Group obj = attribute.Groups["WhiteSpace"];
			Group obj2 = attribute.Groups["AttributeName"];
			Group obj3 = attribute.Groups["AttributeQuote"];
			Group obj4 = attribute.Groups["AttributeValue"];
			Group obj5 = attribute.Groups["AttributeEndQuote"];
			string value = obj.Value;
			string value2 = obj2.Value;
			string text = obj3.Value;
			string text2 = obj4.Value;
			string value3 = obj5.Value;
			if (string.IsNullOrEmpty(text))
			{
				text = "\"";
				text2 = text2.Replace("\"", "&quot;");
			}
			else if (string.IsNullOrEmpty(value3))
			{
				currentState.inAttribute = true;
				currentState.attributeSurroundChar = text[0];
			}
			sb.Append(value);
			sb.Append(value2);
			sb.Append("=");
			sb.Append(text);
			EncodeAttributeValue(sb, text2);
			if (!currentState.inAttribute)
			{
				sb.Append(text);
			}
			return attribute.Index + attribute.Length;
		}
	}

	private int ProcessEndTag(StringBuilder sb, Match endTag, string line, int positionInLine)
	{
		ProcessTextBeforeMatch(sb, endTag, line, positionInLine);
		Group obj = endTag.Groups["IsSelfClosing"];
		bool flag = obj.Value == "/" || currentState.selfClosingTag;
		if (flag)
		{
			sb.Append("/");
		}
		sb.Append(">");
		if (currentState.characterDataTag != null)
		{
			if (!flag)
			{
				sb.Append("//");
				sb.Append("<![CDATA[");
			}
			else
			{
				currentState.characterDataTag = null;
			}
		}
		currentState.inAttributes = false;
		return checked(endTag.Index + endTag.Length);
	}

	private void ProcessLine()
	{
		string text = ReadLine() + "\n";
		if (text == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int length = text.Length;
		int num = 0;
		checked
		{
			while (num < length)
			{
				if (!currentState.inAttributes)
				{
					Match match = htmlStartTags.Match(text, num);
					if (!match.Success)
					{
						ProcessText(stringBuilder, text.Substring(num, length - num));
						num = length;
					}
					else
					{
						num = ProcessStartTag(stringBuilder, match, text, num);
					}
				}
				else if (!currentState.inAttribute)
				{
					Match match2 = htmlEndTags.Match(text, num);
					Match match3 = htmlAttribute.Match(text, num);
					if (match3.Success && (!match2.Success || match3.Index < match2.Index))
					{
						num = ProcessAttribute(stringBuilder, match3, text, num);
						continue;
					}
					if (match2.Success)
					{
						num = ProcessEndTag(stringBuilder, match2, text, num);
						continue;
					}
					ProcessText(stringBuilder, text.Substring(num, length - num));
					num = length;
				}
				else
				{
					num = ProcessAttribute(stringBuilder, null, text, num);
				}
			}
			lineProcessed = stringBuilder.ToString().ToCharArray();
			linePosition = 0;
			lineProcessedLength = lineProcessed.Length;
			if (lineProcessedLength == 0)
			{
				ProcessLine();
			}
		}
	}

	private void ProcessText(StringBuilder sb, string line)
	{
		if (currentState.characterDataTag != null)
		{
			line = line.Replace("//<![CDATA[", "");
			line = line.Replace("//]]>", "");
			line = line.Replace("<![CDATA[", "");
			line = line.Replace("]]>", "");
			if (!string.IsNullOrEmpty(line))
			{
				sb.Append(line);
			}
		}
		else if (!ProcessTextForDisplayTemplateTokens(sb, line))
		{
			line = line.Replace("xn--", "xn&#045;&#045;");
			EncodeAmps(sb, line);
		}
	}

	private bool ProcessTextForDisplayTemplateTokens(StringBuilder sb, string line)
	{
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		if (!currentState.inDisplayTemplateCode)
		{
			num = line.IndexOf(DisplayTemplateTokenSyntax.TokenLogicCodeBegin, StringComparison.OrdinalIgnoreCase);
			num2 = line.IndexOf(DisplayTemplateTokenSyntax.TokenLogicCodeEnd, StringComparison.OrdinalIgnoreCase);
			num3 = line.IndexOf(DisplayTemplateTokenSyntax.TokenRenderExpressionBegin, StringComparison.OrdinalIgnoreCase);
		}
		bool flag = currentState.inDisplayTemplateCode || num != -1 || num2 != -1 || num3 != -1;
		if (flag)
		{
			if (currentState.inDisplayTemplateCode)
			{
				num = line.IndexOf(DisplayTemplateTokenSyntax.TokenLogicCodeBegin, StringComparison.OrdinalIgnoreCase);
				num2 = line.IndexOf(DisplayTemplateTokenSyntax.TokenLogicCodeEnd, StringComparison.OrdinalIgnoreCase);
				ProcessTextForDisplayTemplateCodeBlock(sb, line, num, num2);
			}
			else
			{
				int renderEndIndex = line.IndexOf(DisplayTemplateTokenSyntax.TokenRenderExpressionEnd, StringComparison.OrdinalIgnoreCase);
				if (num3 != -1 && (num == -1 || num3 < num))
				{
					ProcessTextForDisplayTemplateRenderExpression(sb, line, num3, renderEndIndex);
				}
				else
				{
					ProcessTextForDisplayTemplateCodeBlock(sb, line, num, num2);
				}
			}
		}
		return flag;
	}

	private void ProcessTextForDisplayTemplateRenderExpression(StringBuilder sb, string line, int renderBeginIndex, int renderEndIndex)
	{
		if (renderBeginIndex > 0)
		{
			ProcessText(sb, line.Substring(0, renderBeginIndex));
		}
		checked
		{
			if (renderEndIndex > 0)
			{
				int startIndex = renderEndIndex + DisplayTemplateTokenSyntax.TokenRenderExpressionEnd.Length;
				int num = renderBeginIndex + DisplayTemplateTokenSyntax.TokenRenderExpressionBegin.Length;
				string text = line.Substring(num, renderEndIndex - num);
				sb.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", DisplayTemplateTokenSyntax.TokenRenderExpressionBegin, "<![CDATA[", text, "]]>", DisplayTemplateTokenSyntax.TokenRenderExpressionEnd);
				ProcessText(sb, line.Substring(startIndex));
			}
			else if (renderBeginIndex > 0)
			{
				ProcessText(sb, line.Substring(renderBeginIndex));
			}
		}
	}

	private void ProcessTextForDisplayTemplateCodeBlock(StringBuilder sb, string line, int codeBeginIndex, int codeEndIndex)
	{
		if (codeBeginIndex == -1)
		{
			codeBeginIndex = 0;
		}
		checked
		{
			if (codeEndIndex != -1)
			{
				int num = codeEndIndex + DisplayTemplateTokenSyntax.TokenLogicCodeEnd.Length;
				sb.Append(line.Substring(codeBeginIndex, num - codeBeginIndex));
				currentState.inDisplayTemplateCode = false;
				ProcessText(sb, line.Substring(num));
			}
			else
			{
				currentState.inDisplayTemplateCode = true;
				sb.Append(line.Substring(codeBeginIndex));
			}
		}
	}

	public override int Read(char[] buffer, int index, int count)
	{
		checked
		{
			int num = lineProcessedLength - linePosition;
			if (base.EndOfStream && num == 0)
			{
				return 0;
			}
			if (num == 0)
			{
				ProcessLine();
				num = lineProcessedLength - linePosition;
			}
			int num2 = count;
			if (num2 > num)
			{
				num2 = num;
			}
			Array.Copy(lineProcessed, linePosition, buffer, index, num2);
			linePosition += num2;
			return num2;
		}
	}
}
