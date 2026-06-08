using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Web.UI;

namespace Microsoft.SharePoint.WebPartPages;

internal class CloneableHashTable : Hashtable
{
	public void CreateHashTable(string hashKey)
	{
		if (string.IsNullOrEmpty(hashKey))
		{
			return;
		}
		string[] array = hashKey.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length / 3; i++)
		{
			string key = array[i * 3];
			if (DateTime.TryParse(array[i * 3 + 1], CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			{
				Pair value = new Pair(result, Convert.ToByte(array[i * 3 + 2], CultureInfo.InvariantCulture));
				Add(key, value);
			}
		}
	}

	public override object Clone()
	{
		CloneableHashTable cloneableHashTable = new CloneableHashTable();
		IDictionaryEnumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			Pair pair = (Pair)enumerator.Value;
			DateTime dateTime = (DateTime)pair.First;
			DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second, dateTime.Millisecond, dateTime.Kind);
			cloneableHashTable[enumerator.Key] = new Pair(dateTime2, (byte)pair.Second);
		}
		return cloneableHashTable;
	}

	public string GetHashKey()
	{
		StringBuilder stringBuilder = new StringBuilder();
		DataFormWebPart.fileHashLock.AcquireReaderLock(-1);
		try
		{
			IDictionaryEnumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				string value = (string)enumerator.Key;
				Pair pair = (Pair)enumerator.Value;
				string empty = string.Empty;
				empty = ((!(pair.First is DateTime)) ? ((string)pair.First) : ((DateTime)pair.First).ToString(CultureInfo.InvariantCulture));
				byte b = (byte)pair.Second;
				stringBuilder.Append(value);
				stringBuilder.Append(";#");
				stringBuilder.Append(empty);
				stringBuilder.Append(";#");
				stringBuilder.Append(b.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(";#");
			}
		}
		finally
		{
			DataFormWebPart.fileHashLock.ReleaseReaderLock();
		}
		return stringBuilder.ToString();
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
