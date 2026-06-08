using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "CompatibilityRange", ServerTypeId = "{3a64e199-fbe8-4277-960b-9067471cf64b}")]
[SubsetCallableType]
public class SPCompatibilityRange
{
	private const char separator = ',';

	private int m_maxCompatibilityLevel;

	private int m_minCompatibilityLevel;

	public static SPCompatibilityRange DefaultCompatibilityRange => NewVersion;

	public static SPCompatibilityRange OldVersions => new SPCompatibilityRange(14, 14);

	public static SPCompatibilityRange NewVersion => new SPCompatibilityRange(15, 15);

	public static SPCompatibilityRange AllVersions => new SPCompatibilityRange(14, 15);

	public int MaxCompatibilityLevel
	{
		get
		{
			return m_maxCompatibilityLevel;
		}
		set
		{
			m_maxCompatibilityLevel = value;
		}
	}

	public int MinCompatibilityLevel
	{
		get
		{
			return m_minCompatibilityLevel;
		}
		set
		{
			m_minCompatibilityLevel = value;
		}
	}

	public int DefaultCompatibilityLevel => Math.Min(15, MaxCompatibilityLevel);

	public bool Singular => Length == 1;

	internal int Length => 1 + (MaxCompatibilityLevel - MinCompatibilityLevel);

	internal int[] CompatibilityLevels
	{
		get
		{
			int[] array = new int[Length];
			for (int i = MinCompatibilityLevel; i <= MaxCompatibilityLevel; i++)
			{
				array[i - MinCompatibilityLevel] = i;
			}
			return array;
		}
	}

	public SPCompatibilityRange(int minCompat, int maxCompat)
	{
		Initialize(minCompat, maxCompat);
	}

	public SPCompatibilityRange(string serialization)
	{
		string[] array = serialization.Split(',');
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		if (array.Length == 2 && int.TryParse(array[0], out result) && int.TryParse(array[1], out result2))
		{
			Initialize(result, result2);
			return;
		}
		if (array.Length == 1)
		{
			string text = array[0].Trim().ToLower();
			if (int.TryParse(text, out result3))
			{
				Initialize(result3, result3);
				return;
			}
			switch (text)
			{
			case "allversions":
			case "all":
				Initialize(AllVersions.MinCompatibilityLevel, AllVersions.MaxCompatibilityLevel);
				break;
			case "oldversions":
			case "old":
				Initialize(OldVersions.MinCompatibilityLevel, OldVersions.MaxCompatibilityLevel);
				break;
			case "newversion":
			case "new":
				Initialize(NewVersion.MinCompatibilityLevel, NewVersion.MaxCompatibilityLevel);
				break;
			default:
				throw new SPException("Invalid Compatibility Range serialization");
			}
			return;
		}
		throw new SPException("Invalid Compatibility Range serialization");
	}

	private void Initialize(int minCompat, int maxCompat)
	{
		if (minCompat > maxCompat || minCompat < 0 || maxCompat < 0)
		{
			throw new SPException("Invalid Compatibility Range. 0 <= Min <= Max");
		}
		m_minCompatibilityLevel = minCompat;
		m_maxCompatibilityLevel = maxCompat;
	}

	public string Serialize()
	{
		return MinCompatibilityLevel + ','.ToString() + MaxCompatibilityLevel;
	}

	public bool Equals(SPCompatibilityRange otherRange)
	{
		if (otherRange == null)
		{
			return false;
		}
		if (MinCompatibilityLevel == otherRange.MinCompatibilityLevel)
		{
			return MaxCompatibilityLevel == otherRange.MaxCompatibilityLevel;
		}
		return false;
	}

	public bool IsValid(int CompatibilityLevel)
	{
		if (MinCompatibilityLevel <= CompatibilityLevel)
		{
			return CompatibilityLevel <= MaxCompatibilityLevel;
		}
		return false;
	}

	internal void Validate(int CompatibilityLevel)
	{
		if (!IsValid(CompatibilityLevel))
		{
			throw new SPException("Compatibility Level " + CompatibilityLevel + " out of CompatibilityRange " + Serialize());
		}
	}

	public SPCompatibilityRange ConstrainByRange(SPCompatibilityRange CompatibilityRange)
	{
		return CompatibilityRange.ImposeOnRange(this);
	}

	public SPCompatibilityRange ImposeOnRange(SPCompatibilityRange CompatibilityRange)
	{
		return new SPCompatibilityRange(ImposeOnLevel(CompatibilityRange.MinCompatibilityLevel), ImposeOnLevel(CompatibilityRange.MaxCompatibilityLevel));
	}

	public int ImposeOnLevel(int CompatibilityLevel)
	{
		int val = Math.Min(CompatibilityLevel, MaxCompatibilityLevel);
		return Math.Max(val, MinCompatibilityLevel);
	}
}
