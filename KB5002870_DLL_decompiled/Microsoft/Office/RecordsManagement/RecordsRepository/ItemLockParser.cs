using System;
using System.Text;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal static class ItemLockParser
{
	private const char LockDelimiter = ';';

	internal static string AddLock(string newLock, string existingLocks)
	{
		if (!string.IsNullOrEmpty(existingLocks))
		{
			string[] array = existingLocks.Split(';');
			bool flag = false;
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.Equals(newLock, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return existingLocks + ';' + newLock;
			}
			return existingLocks;
		}
		return newLock;
	}

	internal static string RemoveLock(string lockToRemove, string existingLocks)
	{
		string[] array = existingLocks.Split(';');
		StringBuilder stringBuilder = new StringBuilder(string.Empty);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!text.Equals(lockToRemove, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(text);
				stringBuilder.Append(';'.ToString());
			}
		}
		return stringBuilder.ToString();
	}

	internal static int LockCount(string existingLocks)
	{
		if (!string.IsNullOrEmpty(existingLocks))
		{
			return existingLocks.Split(';').Length;
		}
		return 0;
	}

	internal static string GetExistingLocks(SPListItem item, string propName)
	{
		object obj = item.Properties[propName];
		if (obj == null)
		{
			return string.Empty;
		}
		return obj.ToString();
	}

	internal static bool HasLock(SPListItem item, string lockName, string propName)
	{
		string[] array = GetExistingLocks(item, propName).Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Equals(lockName, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
