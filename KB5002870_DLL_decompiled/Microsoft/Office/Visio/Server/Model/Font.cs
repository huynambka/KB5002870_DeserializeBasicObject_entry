using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Font
{
	private const int UnicodeRangesSize = 4;

	private const int CharSetsSize = 2;

	private const int PanoseSize = 10;

	private const char ArraySeperator = ' ';

	private readonly string name;

	private uint[] unicodeRanges;

	private uint[] charSets;

	private byte[] panose;

	private uint flags;

	public string Name => name;

	public uint[] UnicodeRanges
	{
		get
		{
			return unicodeRanges;
		}
		set
		{
			if (value.Length != 4)
			{
				throw new ArgumentException(null, "value");
			}
			unicodeRanges = value;
		}
	}

	public uint[] CharSets
	{
		get
		{
			return charSets;
		}
		set
		{
			if (value.Length != 2)
			{
				throw new ArgumentException(null, "value");
			}
			charSets = value;
		}
	}

	public byte[] Panose
	{
		get
		{
			return panose;
		}
		set
		{
			if (value.Length != 10)
			{
				throw new ArgumentException(null, "value");
			}
			panose = value;
		}
	}

	public uint Flags
	{
		get
		{
			return flags;
		}
		set
		{
			flags = value;
		}
	}

	public Font(string name)
	{
		this.name = name;
	}

	public Font(string name, uint[] unicodeRanges, uint[] charSets, byte[] panose, uint flags)
	{
		this.name = name;
		this.unicodeRanges = unicodeRanges;
		this.charSets = charSets;
		this.panose = panose;
		this.flags = flags;
	}

	public static uint[] ParseUnicodeRanges(string unicodeRanges)
	{
		return ParseUintArray(unicodeRanges, 4);
	}

	public static uint[] ParseCharSets(string charSets)
	{
		return ParseUintArray(charSets, 2);
	}

	public static byte[] ParsePanose(string panose)
	{
		string[] array = panose.Split(' ');
		if (array.Length != 10)
		{
			throw new ArgumentException(null, "panose");
		}
		byte[] array2 = new byte[10];
		for (int i = 0; i < 10; i = checked(i + 1))
		{
			if (!byte.TryParse(array[i], out array2[i]))
			{
				throw new ArgumentException(null, "panose");
			}
		}
		return array2;
	}

	private static uint[] ParseUintArray(string uintArrayString, int arraySize)
	{
		string[] array = uintArrayString.Split(' ');
		if (array.Length != arraySize)
		{
			throw new ArgumentException(null, "uintArrayString");
		}
		uint[] array2 = new uint[arraySize];
		for (int i = 0; i < arraySize; i = checked(i + 1))
		{
			if (!int.TryParse(array[i], out var result))
			{
				throw new ArgumentException(null, "uintArrayString");
			}
			array2[i] = (uint)result;
		}
		return array2;
	}
}
