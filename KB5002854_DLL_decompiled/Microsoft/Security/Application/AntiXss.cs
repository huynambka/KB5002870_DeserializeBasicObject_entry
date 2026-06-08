using System.Drawing;
using System.Text;
using System.Web;

namespace Microsoft.Security.Application;

public class AntiXss
{
	private const string EmptyStringVBS = "\"\"";

	private const string EmptyStringJavaScript = "''";

	private static char[][] WhitelistCodes = InitWhitelistCodes();

	private static char[][] InitWhitelistCodes()
	{
		char[][] array = new char[65536][];
		for (int i = 0; i < array.Length; i++)
		{
			if ((i >= 97 && i <= 122) || (i >= 65 && i <= 90) || (i >= 48 && i <= 57) || i == 32 || i == 46 || i == 44 || i == 45 || i == 95 || (i >= 256 && i <= 591) || (i >= 880 && i <= 2047) || (i >= 2304 && i <= 6319) || (i >= 6400 && i <= 6687) || (i >= 6912 && i <= 7039) || (i >= 7680 && i <= 8191) || (i >= 11264 && i <= 11743) || (i >= 12352 && i <= 12591) || (i >= 12688 && i <= 12735) || (i >= 12784 && i <= 12799) || (i >= 40960 && i <= 42191) || (i >= 42784 && i <= 43055) || (i >= 43072 && i <= 43135) || (i >= 44032 && i <= 55215) || (i >= 19968 && i <= 40899))
			{
				array[i] = null;
				continue;
			}
			string text = i.ToString();
			int length = text.Length;
			char[] array2 = new char[length];
			for (int j = 0; j < length; j++)
			{
				array2[j] = text[j];
			}
			array[i] = array2;
		}
		return array;
	}

	public static string HtmlEncode(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		int length = 0;
		int length2 = input.Length;
		char[] array = new char[length2 * 8];
		for (int i = 0; i < length2; i++)
		{
			int num = input[i];
			if (WhitelistCodes[num] != null)
			{
				char[] array2 = WhitelistCodes[num];
				array[length++] = '&';
				array[length++] = '#';
				for (int j = 0; j < array2.Length; j++)
				{
					array[length++] = array2[j];
				}
				array[length++] = ';';
			}
			else
			{
				array[length++] = input[i];
			}
		}
		return new string(array, 0, length);
	}

	public static string HtmlEncode(string input, KnownColor clr)
	{
		if (HttpContext.Current.Request.QueryString["MarkAntiXssOutput"] != null)
		{
			return "<span name='#markantixssoutput' style ='background-color : " + Color.FromKnownColor(clr).Name + "'>" + HtmlEncode(input) + "</span>";
		}
		return HtmlEncode(input);
	}

	public static string HtmlAttributeEncode(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		int length = 0;
		int length2 = input.Length;
		char[] array = new char[length2 * 8];
		for (int i = 0; i < length2; i++)
		{
			int num = input[i];
			if (WhitelistCodes[num] != null || num == 32)
			{
				char[] array2 = WhitelistCodes[num];
				array[length++] = '&';
				array[length++] = '#';
				if (num == 32)
				{
					array[length++] = '3';
					array[length++] = '2';
				}
				else
				{
					for (int j = 0; j < array2.Length; j++)
					{
						array[length++] = array2[j];
					}
				}
				array[length++] = ';';
			}
			else
			{
				array[length++] = input[i];
			}
		}
		return new string(array, 0, length);
	}

	public static string HtmlAttributeEncode(string input, int codepage)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		int length = 0;
		int length2 = input.Length;
		Encoding encoding = null;
		char[] array = new char[length2 * 24];
		for (int i = 0; i < length2; i++)
		{
			int num = input[i];
			string s = input[i].ToString();
			if (WhitelistCodes[num] != null || num == 32)
			{
				encoding = Encoding.GetEncoding(codepage);
				byte[] bytes = encoding.GetBytes(s);
				int num2 = bytes.Length;
				for (int j = 0; j < num2; j++)
				{
					char c = (char)bytes[j];
					if (c <= 'Ā')
					{
						array[length++] = '&';
						array[length++] = '#';
						array[length++] = 'x';
						int num3 = c;
						string text = num3.ToString("x").PadLeft(2, '0');
						array[length++] = text[0];
						array[length++] = text[1];
						array[length++] = ';';
					}
				}
			}
			else
			{
				array[length++] = input[i];
			}
		}
		return new string(array, 0, length);
	}

	public static string UrlEncode(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		int length = 0;
		int length2 = input.Length;
		Encoding encoding = null;
		char[] array = new char[length2 * 24];
		for (int i = 0; i < length2; i++)
		{
			int num = input[i];
			string s = input[i].ToString();
			if (WhitelistCodes[num] != null || num == 32 || num == 44)
			{
				encoding = Encoding.UTF8;
				byte[] bytes = encoding.GetBytes(s);
				int num2 = bytes.Length;
				for (int j = 0; j < num2; j++)
				{
					char c = (char)bytes[j];
					if (c <= 'Ā')
					{
						array[length++] = '%';
						int num3 = c;
						string text = num3.ToString("x").PadLeft(2, '0');
						array[length++] = text[0];
						array[length++] = text[1];
					}
				}
			}
			else
			{
				array[length++] = input[i];
			}
		}
		return new string(array, 0, length);
	}

	public static string UrlEncode(string input, int codepage)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		int length = 0;
		int length2 = input.Length;
		Encoding encoding = null;
		char[] array = new char[length2 * 24];
		for (int i = 0; i < length2; i++)
		{
			int num = input[i];
			string s = input[i].ToString();
			if (WhitelistCodes[num] != null || num == 32 || num == 44)
			{
				encoding = Encoding.GetEncoding(codepage);
				byte[] bytes = encoding.GetBytes(s);
				int num2 = bytes.Length;
				for (int j = 0; j < num2; j++)
				{
					char c = (char)bytes[j];
					if (c <= 'Ā')
					{
						array[length++] = '%';
						int num3 = c;
						string text = num3.ToString("x").PadLeft(2, '0');
						array[length++] = text[0];
						array[length++] = text[1];
					}
				}
			}
			else
			{
				array[length++] = input[i];
			}
		}
		return new string(array, 0, length);
	}

	public static string XmlEncode(string input)
	{
		return HtmlEncode(input);
	}

	public static string XmlAttributeEncode(string input)
	{
		return HtmlAttributeEncode(input);
	}

	public static string JavaScriptEncode(string input)
	{
		return JavaScriptEncode(input, flagforQuote: true);
	}

	public static string JavaScriptEncode(string input, bool flagforQuote)
	{
		if (string.IsNullOrEmpty(input))
		{
			if (flagforQuote)
			{
				return "''";
			}
			return "";
		}
		int length = 0;
		int length2 = input.Length;
		char[] array = new char[length2 * 8];
		if (flagforQuote)
		{
			array[length++] = '\'';
		}
		for (int i = 0; i < length2; i++)
		{
			int num = input[i];
			char c = input[i];
			if (WhitelistCodes[num] != null)
			{
				_ = WhitelistCodes[num];
				if (num > 127)
				{
					array[length++] = '\\';
					array[length++] = 'u';
					int num2 = c;
					string text = num2.ToString("x").PadLeft(4, '0');
					array[length++] = text[0];
					array[length++] = text[1];
					array[length++] = text[2];
					array[length++] = text[3];
				}
				else
				{
					array[length++] = '\\';
					array[length++] = 'x';
					int num3 = c;
					string text2 = num3.ToString("x").PadLeft(2, '0');
					array[length++] = text2[0];
					array[length++] = text2[1];
				}
			}
			else
			{
				array[length++] = input[i];
			}
		}
		if (flagforQuote)
		{
			array[length++] = '\'';
		}
		return new string(array, 0, length);
	}

	public static string VisualBasicScriptEncode(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return "\"\"";
		}
		int num = 0;
		int length = input.Length;
		char[] array = new char[length * 12];
		bool flag = false;
		for (int i = 0; i < length; i++)
		{
			int num2 = input[i];
			char c = input[i];
			if (WhitelistCodes[num2] != null)
			{
				if (flag)
				{
					array[num++] = '"';
					flag = false;
				}
				uint num3 = c;
				string text = "&chrw(" + num3 + ")";
				string text2 = text;
				foreach (char c2 in text2)
				{
					array[num++] = c2;
				}
			}
			else
			{
				if (!flag)
				{
					array[num++] = '&';
					array[num++] = '"';
					flag = true;
				}
				array[num++] = input[i];
			}
		}
		if (flag)
		{
			array[num++] = '"';
		}
		if (array.Length > 0 && array[0] == '&')
		{
			return new string(array, 1, num - 1);
		}
		return new string(array, 0, num);
	}
}
