using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Microsoft.FileServices;

public class FriendlyRegex
{
	private string rawValue;

	protected Regex InternalRegex { get; set; }

	public virtual string RawValue
	{
		get
		{
			return rawValue;
		}
		set
		{
			InternalRegex = new Regex(value, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
			rawValue = value;
		}
	}

	public static implicit operator FriendlyRegex(string value)
	{
		return FromString(value);
	}

	public static FriendlyRegex FromString(string value)
	{
		FriendlyRegex friendlyRegex = new FriendlyRegex();
		friendlyRegex.RawValue = value;
		return friendlyRegex;
	}

	public bool IsMatch(string input)
	{
		return InternalRegex.IsMatch(input);
	}

	public Dictionary<string, string> Match(string input)
	{
		Match match = InternalRegex.Match(input);
		if (match.Success)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			string[] groupNames = InternalRegex.GetGroupNames();
			string[] array = groupNames;
			foreach (string text in array)
			{
				if (int.TryParse(text, out var _))
				{
					continue;
				}
				string value = null;
				Group obj = match.Groups[text];
				if (obj != null && obj.Success)
				{
					foreach (Capture capture in obj.Captures)
					{
						value = capture.Value;
						if (!string.IsNullOrEmpty(value))
						{
							break;
						}
					}
				}
				dictionary[text] = value;
			}
			return dictionary;
		}
		return null;
	}
}
