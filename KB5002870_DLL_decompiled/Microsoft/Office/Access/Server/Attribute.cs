using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Access.Server;

internal class Attribute
{
	private static readonly string[] s_numericProps = new string[4] { "border-width", "padding", "font-size", "line-height" };

	private string m_value;

	private string m_rawValue;

	internal string Name { get; set; }

	internal string Value
	{
		get
		{
			if (MultiValue)
			{
				if (IsNumeric)
				{
					return string.Format(CultureInfo.InvariantCulture, "{0}px {1}px {2}px {3}px", TopNumber, RightNumber, BottomNumber, LeftNumber);
				}
				return string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} {3}", Top, Right, Bottom, Left);
			}
			return m_value;
		}
	}

	internal bool MultiValue { get; set; }

	internal string RawValue
	{
		get
		{
			return m_rawValue;
		}
		set
		{
			m_rawValue = value.ToLowerInvariant();
			Regex regex = new Regex("\\s*(?<left>[+-]?[#\\w\\.]+)\\s*,\\s*(?<top>[+-]?[#\\w\\.]+)\\s*,\\s*(?<right>[+-]?[#\\w\\.]+)\\s*,\\s*(?<bottom>[+-]?[#\\w\\.]+)\\s*");
			Match match = regex.Match(m_rawValue);
			if (match != Match.Empty)
			{
				Left = match.Groups["left"].Value;
				Top = match.Groups["top"].Value;
				Right = match.Groups["right"].Value;
				Bottom = match.Groups["bottom"].Value;
				if (IsNumeric)
				{
					LeftNumber = int.Parse(Left.Trim(), CultureInfo.InvariantCulture);
					TopNumber = int.Parse(Top.Trim(), CultureInfo.InvariantCulture);
					RightNumber = int.Parse(Right.Trim(), CultureInfo.InvariantCulture);
					BottomNumber = int.Parse(Bottom.Trim(), CultureInfo.InvariantCulture);
				}
				MultiValue = true;
			}
			else
			{
				m_value = m_rawValue;
				if (IsNumeric)
				{
					m_value += "px";
					int num = (BottomNumber = int.Parse(m_rawValue.Trim(), CultureInfo.InvariantCulture));
					int num3 = (RightNumber = num);
					int leftNumber = (TopNumber = num3);
					LeftNumber = leftNumber;
				}
			}
		}
	}

	internal string Left { get; set; }

	internal string Right { get; set; }

	internal string Top { get; set; }

	internal string Bottom { get; set; }

	internal int LeftNumber { get; set; }

	internal int RightNumber { get; set; }

	internal int TopNumber { get; set; }

	internal int BottomNumber { get; set; }

	internal string ThemedColor { get; set; }

	internal string ThemedTint { get; set; }

	internal string ThemedShade { get; set; }

	internal string ThemedFont { get; set; }

	private bool IsNumeric
	{
		get
		{
			if (Array.IndexOf(s_numericProps, Name) >= 0)
			{
				return true;
			}
			return false;
		}
	}

	internal Attribute Clone()
	{
		return (Attribute)MemberwiseClone();
	}
}
