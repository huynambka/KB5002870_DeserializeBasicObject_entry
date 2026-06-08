using System;
using System.Globalization;

namespace AbsBlobStore;

public class AbsLocator
{
	internal const string LocatorFailedToPopulateOld = "FailedToPopulate";

	internal const string LocatorFailedToPopulateSuffix = "F";

	private static string[] s_absLocatorIdSeparators = new string[1] { ";" };

	public string SiteKeyLocator { get; private set; }

	public string StorageAccountPoolLocator1 { get; private set; }

	public string StorageAccountPoolLocator2 { get; private set; }

	public string LocatorPart1 { get; private set; }

	public string LocatorPart2 { get; private set; }

	public string ContainerName1 { get; private set; }

	public string ContainerName2 { get; private set; }

	public string StorageAccountName1 { get; private set; }

	public string StorageAccountName2 { get; private set; }

	public int? StorageAccountIndex { get; private set; }

	public bool FailedToPopulate { get; private set; }

	public bool FailedToPopulateOld { get; private set; }

	public bool Populated { get; private set; }

	public AbsLocator(string absLocatorId)
	{
		string[] array = null;
		string[] array2 = null;
		Populated = false;
		FailedToPopulate = false;
		FailedToPopulateOld = false;
		if (string.IsNullOrEmpty(absLocatorId))
		{
			return;
		}
		Populated = true;
		string[] array3 = absLocatorId.Split(s_absLocatorIdSeparators, StringSplitOptions.RemoveEmptyEntries);
		if (array3.Length > 0)
		{
			if (array3[0].Equals("F", StringComparison.OrdinalIgnoreCase))
			{
				FailedToPopulate = true;
			}
			else if (array3[0].Equals("FailedToPopulate", StringComparison.OrdinalIgnoreCase))
			{
				FailedToPopulateOld = true;
			}
			else
			{
				SiteKeyLocator = array3[0];
			}
		}
		if (array3.Length > 1)
		{
			LocatorPart1 = array3[1];
			array = array3[1].Split(':');
			if (array != null && array.Length == 2)
			{
				ContainerName1 = string.Format(CultureInfo.InvariantCulture, "bf{0}", new object[1] { array[1] });
				StorageAccountPoolLocator1 = array[0];
			}
		}
		if (array3.Length > 2)
		{
			LocatorPart2 = array3[2];
			array2 = array3[2].Split(':');
			if (array2 != null && array2.Length == 2)
			{
				ContainerName2 = string.Format(CultureInfo.InvariantCulture, "bf{0}", new object[1] { array2[1] });
				StorageAccountPoolLocator2 = array2[0];
			}
		}
		if (array3.Length > 3 && int.TryParse(array3[3], out var result))
		{
			StorageAccountIndex = checked(result - 1);
			if (array != null && array.Length == 2)
			{
				StorageAccountName1 = string.Format(CultureInfo.InvariantCulture, "spo{0}{1}{2}", new object[3]
				{
					array[0].Substring(0, 7),
					AbsInfo.GetAccountIndexLocator(StorageAccountIndex.Value),
					array[0].Substring(7)
				});
			}
			if (array2 != null && array2.Length == 2)
			{
				StorageAccountName2 = string.Format(CultureInfo.InvariantCulture, "spo{0}{1}{2}", new object[3]
				{
					array2[0].Substring(0, 7),
					AbsInfo.GetAccountIndexLocator(StorageAccountIndex.Value),
					array2[0].Substring(7)
				});
			}
		}
		if (array3.Length > 4)
		{
			if (array3[4].Equals("F", StringComparison.OrdinalIgnoreCase))
			{
				FailedToPopulate = true;
			}
			else if (array3[4].Equals("FailedToPopulate", StringComparison.OrdinalIgnoreCase))
			{
				FailedToPopulateOld = true;
			}
		}
	}

	public bool IsInSamePool(AbsLocator otherLocator)
	{
		if (otherLocator == null)
		{
			throw new ArgumentNullException("otherLocator");
		}
		if (LocatorPart1.Equals(otherLocator.LocatorPart1, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (LocatorPart2.Equals(otherLocator.LocatorPart2, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}
}
