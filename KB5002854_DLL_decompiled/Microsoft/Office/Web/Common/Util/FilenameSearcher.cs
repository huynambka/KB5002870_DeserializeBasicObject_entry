using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Microsoft.Office.Web.Common.Util;

public class FilenameSearcher : IPiiSearcher
{
	public static IReadOnlyCollection<string> SupportedExtensions = new ReadOnlyCollection<string>(new string[26]
	{
		".doc", ".dot", ".dotx", ".docx", ".docm", ".odt", ".xls", ".xlsx", ".xlsm", ".xlsb",
		".ods", ".pot", ".potm", ".potx", ".pps", ".ppsm", ".ppt", ".pptm", ".pptx", ".ppsx",
		".odp", ".one", ".onepkg", ".onetoc2", ".txt", ".pdf"
	});

	public const string InvalidNameCharactersDefaultValue = "\\/:*?<>| '\"[]";

	private string _invalidNameCharacters;

	private readonly ILogSanitizationSettings _settings;

	public FilenameSearcher(ILogSanitizationSettings settings)
	{
		_settings = settings;
		_settings.SearcherFilenameInvalidNameCharactersChanged += delegate
		{
			OnSettingsChanged();
		};
		OnSettingsChanged();
	}

	private void OnSettingsChanged()
	{
		_invalidNameCharacters = _settings.SearcherFilenameInvalidNameCharacters;
	}

	private bool IsValidFilenameCharacter(char c)
	{
		return !_invalidNameCharacters.Contains(c);
	}

	public List<GenericPiiMatch> GetMatches(string input)
	{
		int start = 0;
		int num = 0;
		int matchStart = 0;
		int matchEnd = 0;
		List<GenericPiiMatch> list = new List<GenericPiiMatch>();
		num = input.Length;
		while (FindNextFilenameMatch(input, start, num, out matchStart, out matchEnd))
		{
			list.Add(new GenericPiiMatch(matchStart, matchEnd));
			start = matchEnd;
		}
		return list;
	}

	internal bool FindNextFilenameMatch(string input, int start, int end, out int matchStart, out int matchEnd)
	{
		matchStart = -1;
		matchEnd = -1;
		checked
		{
			int extStart;
			int extEnd;
			while (start < end && FindSupportedExtension(input, start, end, out extStart, out extEnd))
			{
				int num = extStart;
				while (--num >= start && IsValidFilenameCharacter(input[num]))
				{
				}
				if (num == extStart - 1)
				{
					start = extEnd;
					continue;
				}
				matchStart = num + 1;
				matchEnd = extEnd;
				return true;
			}
			return false;
		}
	}

	internal static bool FindSupportedExtension(string input, int start, int end, out int extStart, out int extEnd)
	{
		extStart = -1;
		extEnd = -1;
		int num = start;
		checked
		{
			while (end - num >= 4 && (num = input.IndexOf('.', num)) != -1)
			{
				int num2 = end - num - 1;
				if (num2 < 3)
				{
					return false;
				}
				int num3 = num + 1;
				bool flag = false;
				switch (char.ToLower(input[num3]))
				{
				case 'd':
				{
					num3++;
					char c = char.ToLowerInvariant(input[num3]);
					if (c != 'o')
					{
						break;
					}
					num3++;
					switch (char.ToLowerInvariant(input[num3]))
					{
					case 'c':
						num3++;
						if (num2 > 3)
						{
							char c3 = char.ToLowerInvariant(input[num3]);
							if (c3 == 'x' || c3 == 'm')
							{
								num3++;
								flag = true;
							}
						}
						else
						{
							flag = true;
						}
						break;
					case 't':
						num3++;
						if (num2 > 3)
						{
							char c3 = char.ToLowerInvariant(input[num3]);
							if (c3 == 'x')
							{
								num3++;
								flag = true;
							}
						}
						else
						{
							flag = true;
						}
						break;
					}
					break;
				}
				case 'x':
				{
					num3++;
					char c = char.ToLowerInvariant(input[num3]);
					if (c != 'l')
					{
						break;
					}
					num3++;
					char c2 = char.ToLowerInvariant(input[num3]);
					if (c2 != 's')
					{
						break;
					}
					num3++;
					if (num2 > 3)
					{
						char c3 = char.ToLowerInvariant(input[num3]);
						if (c3 == 'x' || c3 == 'm' || c3 == 'b')
						{
							num3++;
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
					break;
				}
				case 'p':
					num3++;
					switch (char.ToLowerInvariant(input[num3]))
					{
					case 'p':
						num3++;
						switch (char.ToLowerInvariant(input[num3]))
						{
						case 't':
							num3++;
							if (num2 > 3)
							{
								char c3 = char.ToLowerInvariant(input[num3]);
								if (c3 == 'x' || c3 == 'm')
								{
									num3++;
									flag = true;
								}
							}
							else
							{
								flag = true;
							}
							break;
						case 's':
							num3++;
							if (num2 > 3)
							{
								char c3 = char.ToLowerInvariant(input[num3]);
								if (c3 == 'm' || c3 == 'x')
								{
									num3++;
									flag = true;
								}
							}
							else
							{
								flag = true;
							}
							break;
						}
						break;
					case 'o':
					{
						num3++;
						char c2 = char.ToLowerInvariant(input[num3]);
						if (c2 != 't')
						{
							break;
						}
						num3++;
						if (num2 > 3)
						{
							char c3 = char.ToLowerInvariant(input[num3]);
							if (c3 == 'm' || c3 == 'x')
							{
								num3++;
								flag = true;
							}
						}
						else
						{
							flag = true;
						}
						break;
					}
					case 'd':
					{
						num3++;
						char c2 = char.ToLowerInvariant(input[num3]);
						if (c2 == 'f')
						{
							num3++;
							flag = true;
						}
						break;
					}
					}
					break;
				case 'o':
					num3++;
					switch (char.ToLowerInvariant(input[num3]))
					{
					case 'd':
					{
						num3++;
						char c2 = char.ToLowerInvariant(input[num3]);
						if (c2 == 't' || c2 == 's' || c2 == 'p')
						{
							num3++;
							flag = true;
						}
						break;
					}
					case 'n':
					{
						num3++;
						char c2 = char.ToLowerInvariant(input[num3]);
						if (c2 != 'e')
						{
							break;
						}
						num3++;
						if (num2 >= 6)
						{
							switch (char.ToLowerInvariant(input[num3]))
							{
							case 'p':
								num3++;
								if (char.ToLowerInvariant(input[num3]) == 'k')
								{
									num3++;
									if (char.ToLowerInvariant(input[num3]) == 'g')
									{
										num3++;
										flag = true;
									}
								}
								break;
							case 't':
								num3++;
								if (char.ToLowerInvariant(input[num3]) != 'o')
								{
									break;
								}
								num3++;
								if (char.ToLowerInvariant(input[num3]) == 'c')
								{
									num3++;
									if (num2 >= 7 && char.ToLowerInvariant(input[num3]) == '2')
									{
										num3++;
										flag = true;
									}
								}
								break;
							default:
								flag = true;
								break;
							}
						}
						else
						{
							flag = true;
						}
						break;
					}
					}
					break;
				case 't':
				{
					num3++;
					char c = char.ToLowerInvariant(input[num3]);
					if (c == 'x')
					{
						num3++;
						char c2 = char.ToLowerInvariant(input[num3]);
						if (c2 == 't')
						{
							num3++;
							flag = true;
						}
					}
					break;
				}
				}
				if (flag && (num3 >= end || IsValidFilenameBoundaryCharacters(input[num3])))
				{
					extStart = num;
					extEnd = num3;
					return true;
				}
				num = num3;
			}
			return false;
		}
	}

	private static bool IsValidFilenameBoundaryCharacters(char c)
	{
		if ((c < 'A' || c > 'Z') && (c < 'a' || c > 'z'))
		{
			if (c >= '0')
			{
				return c > '9';
			}
			return true;
		}
		return false;
	}
}
