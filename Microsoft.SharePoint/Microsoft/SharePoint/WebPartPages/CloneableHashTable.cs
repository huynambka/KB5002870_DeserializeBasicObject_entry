using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Web.UI;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DBC RID: 11708
	internal class CloneableHashTable : Hashtable
	{
		// Token: 0x0601C65D RID: 116317 RVA: 0x009B0268 File Offset: 0x009AE468
		public void CreateHashTable(string hashKey)
		{
			if (string.IsNullOrEmpty(hashKey))
			{
				return;
			}
			string[] array = hashKey.Split(new string[] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length / 3; i++)
			{
				string text = array[i * 3];
				DateTime dateTime;
				if (DateTime.TryParse(array[i * 3 + 1], CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
				{
					Pair pair = new Pair(dateTime, Convert.ToByte(array[i * 3 + 2], CultureInfo.InvariantCulture));
					this.Add(text, pair);
				}
			}
		}

		// Token: 0x0601C65E RID: 116318 RVA: 0x009B02F4 File Offset: 0x009AE4F4
		public override object Clone()
		{
			CloneableHashTable cloneableHashTable = new CloneableHashTable();
			IDictionaryEnumerator enumerator = this.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Pair pair = (Pair)enumerator.Value;
				DateTime dateTime = (DateTime)pair.First;
				DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second, dateTime.Millisecond, dateTime.Kind);
				cloneableHashTable[enumerator.Key] = new Pair(dateTime2, (byte)pair.Second);
			}
			return cloneableHashTable;
		}

		// Token: 0x0601C65F RID: 116319 RVA: 0x009B039C File Offset: 0x009AE59C
		public string GetHashKey()
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataFormWebPart.fileHashLock.AcquireReaderLock(-1);
			try
			{
				IDictionaryEnumerator enumerator = this.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text = (string)enumerator.Key;
					Pair pair = (Pair)enumerator.Value;
					string text2 = string.Empty;
					if (pair.First is DateTime)
					{
						text2 = ((DateTime)pair.First).ToString(CultureInfo.InvariantCulture);
					}
					else
					{
						text2 = (string)pair.First;
					}
					byte b = (byte)pair.Second;
					stringBuilder.Append(text);
					stringBuilder.Append(";#");
					stringBuilder.Append(text2);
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

		// Token: 0x0601C660 RID: 116320 RVA: 0x009B04A0 File Offset: 0x009AE6A0
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
