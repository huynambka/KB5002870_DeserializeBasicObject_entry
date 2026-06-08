using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class Tokenizer : ITokenizer
{
	public string[] Tokenize(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		List<string> list = new List<string>();
		int i = 0;
		while (i < name.Length)
		{
			for (; i < name.Length && char.IsWhiteSpace(name[i]); i++)
			{
			}
			if (i >= name.Length)
			{
				break;
			}
			char ch = name[i];
			CharClass charClass = GetCharClass(ch);
			if (charClass != CharClass.LowerCaseLetter && charClass != CharClass.UpperCaseLetter && charClass != CharClass.Digit)
			{
				i++;
				continue;
			}
			int num = 0;
			CharClass charClass2 = charClass;
			for (int j = i + 1; j < name.Length; j++)
			{
				ch = name[j];
				charClass = GetCharClass(ch);
				if (charClass2 == charClass)
				{
					if (charClass == CharClass.UpperCaseLetter && j < name.Length - 1 && GetCharClass(name[j + 1]) == CharClass.LowerCaseLetter)
					{
						num = j;
						break;
					}
				}
				else if (charClass2 != CharClass.UpperCaseLetter || charClass != CharClass.LowerCaseLetter)
				{
					num = j;
					break;
				}
				charClass2 = charClass;
			}
			if (num == 0)
			{
				num = name.Length;
			}
			string item = name.Substring(i, num - i);
			list.Add(item);
			i = num;
		}
		return list.ToArray();
	}

	private static CharClass GetCharClass(char ch)
	{
		if (char.IsLetter(ch))
		{
			if (!char.IsUpper(ch))
			{
				return CharClass.LowerCaseLetter;
			}
			return CharClass.UpperCaseLetter;
		}
		if (char.IsDigit(ch))
		{
			return CharClass.Digit;
		}
		if (char.IsPunctuation(ch))
		{
			return CharClass.Punctuation;
		}
		if (char.IsSymbol(ch))
		{
			return CharClass.Symbol;
		}
		if (char.IsWhiteSpace(ch))
		{
			return CharClass.Whitespace;
		}
		if (char.IsSeparator(ch))
		{
			return CharClass.Separator;
		}
		return CharClass.Unknown;
	}
}
