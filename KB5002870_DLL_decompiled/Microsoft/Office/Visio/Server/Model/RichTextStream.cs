using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class RichTextStream
{
	private readonly List<RichTextToken> tokens;

	private bool textEmpty;

	private float textWidth;

	private float textHeight;

	private bool textWidthCached;

	private bool textHeightCached;

	public bool Empty => tokens.Count == 0;

	public bool TextEmpty => textEmpty;

	public float TextWidth
	{
		get
		{
			return textWidth;
		}
		set
		{
			textWidth = value;
		}
	}

	public float TextHeight
	{
		get
		{
			return textHeight;
		}
		set
		{
			textHeight = value;
		}
	}

	public bool TextWidthCached
	{
		get
		{
			return textWidthCached;
		}
		set
		{
			textWidthCached = value;
		}
	}

	public bool TextHeightCached
	{
		get
		{
			return textHeightCached;
		}
		set
		{
			textHeightCached = value;
		}
	}

	public RichTextStream()
	{
		tokens = new List<RichTextToken>();
		textEmpty = true;
	}

	private RichTextStream(RichTextStream source)
	{
		tokens = source.tokens;
		textEmpty = source.textEmpty;
		textWidth = source.textWidth;
		textHeight = source.textHeight;
	}

	public void Append(RichTextToken token)
	{
		tokens.Add(token);
		RichTextToken.TypeCode typeCode = token.GetTypeCode();
		if (textEmpty && (typeCode == RichTextToken.TypeCode.PlainText || typeCode == RichTextToken.TypeCode.TextField))
		{
			textEmpty = false;
		}
	}

	public void Iterate(RTTokenAction action)
	{
		for (int i = 0; i < tokens.Count; i = checked(i + 1))
		{
			action(tokens[i]);
		}
	}

	public string GetPlainText(VObject context)
	{
		StringBuilder builder = new StringBuilder();
		RTTokenAction action = delegate(RichTextToken token)
		{
			switch (token.GetTypeCode())
			{
			case RichTextToken.TypeCode.PlainText:
				builder.Append(((PlainTextToken)token).Text);
				break;
			case RichTextToken.TypeCode.TextField:
				if (context != null)
				{
					builder.Append(((TextFieldToken)token).GetText(context, Helper.GetPage(context).ID));
				}
				break;
			}
		};
		Iterate(action);
		return builder.ToString();
	}

	public string GetCollapsedText(Shape shape, long renderingPageID, out List<int> digCharCounts, out List<int> paraCharCounts, out List<int> tabRowCharCounts, out List<string> fieldTexts, out List<int> fieldObjectKinds)
	{
		digCharCounts = new List<int>();
		paraCharCounts = new List<int>();
		tabRowCharCounts = new List<int>();
		fieldTexts = new List<string>();
		fieldObjectKinds = new List<int>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = shape.Tabs.Count > 0;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = -1;
		checked
		{
			foreach (RichTextToken token in tokens)
			{
				switch (token.GetTypeCode())
				{
				case RichTextToken.TypeCode.CharacterFormat:
					if (!flag2)
					{
						flag2 = true;
					}
					else if (num > 0)
					{
						digCharCounts.Add(num);
						num = 0;
					}
					break;
				case RichTextToken.TypeCode.ParagraphFormat:
					if (!flag3)
					{
						flag3 = true;
						num4 = stringBuilder.Length;
						break;
					}
					if ((stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] != '\n') || stringBuilder.Length == num4)
					{
						stringBuilder.Append('\n');
						num++;
						num2++;
					}
					if (num2 > 0)
					{
						paraCharCounts.Add(num2);
						num4 = stringBuilder.Length;
						num2 = 0;
					}
					break;
				case RichTextToken.TypeCode.TabFormat:
					if (flag)
					{
						if (!flag4)
						{
							flag4 = true;
						}
						else if (num3 > 0)
						{
							tabRowCharCounts.Add(num3);
							num3 = 0;
						}
					}
					break;
				case RichTextToken.TypeCode.TextField:
				{
					stringBuilder.Append('￼');
					TextFieldToken textFieldToken = (TextFieldToken)token;
					fieldTexts.Add(textFieldToken.GetText(shape, renderingPageID));
					fieldObjectKinds.Add(textFieldToken.GetTextField(shape).ObjectKind);
					num++;
					num2++;
					if (flag)
					{
						num3++;
					}
					break;
				}
				case RichTextToken.TypeCode.PlainText:
				{
					string text = ((PlainTextToken)token).Text;
					stringBuilder.Append(text);
					num += text.Length;
					num2 += text.Length;
					if (flag)
					{
						num3 += text.Length;
					}
					break;
				}
				default:
					throw new InvalidOperationException(null);
				}
			}
			if ((stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] != '\n') || stringBuilder.Length == num4)
			{
				stringBuilder.Append('\n');
				num++;
				num2++;
			}
			if (stringBuilder.Length > 0)
			{
				if (flag4)
				{
					num3++;
				}
				if (num > 0)
				{
					digCharCounts.Add(num);
				}
				if (num2 > 0)
				{
					paraCharCounts.Add(num2);
				}
				if (num3 > 0)
				{
					tabRowCharCounts.Add(num3);
				}
				return stringBuilder.ToString();
			}
			return string.Empty;
		}
	}

	internal RichTextStream Clone()
	{
		return new RichTextStream(this);
	}
}
