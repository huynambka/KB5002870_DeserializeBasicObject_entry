using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020014EE RID: 5358
	internal class SPListBloomFilterGenerator
	{
		// Token: 0x170042EA RID: 17130
		// (get) Token: 0x0600D987 RID: 55687 RVA: 0x00553240 File Offset: 0x00551440
		public SPListBloomFilter BloomFilter
		{
			get
			{
				return this._bloomFilter;
			}
		}

		// Token: 0x0600D988 RID: 55688 RVA: 0x00553248 File Offset: 0x00551448
		internal SPListBloomFilterGenerator(SPList list)
		{
			this._list = list;
			this._bloomFilter = new SPListBloomFilter();
			this._bloomFilter.MaxItemCount = this.GetFarmProperty<int>("BloomMaxItemCount", 2000);
		}

		// Token: 0x0600D989 RID: 55689 RVA: 0x0055329E File Offset: 0x0055149E
		internal SPListBloomFilterGenerator(SPList list, List<string> customFieldList)
			: this(list)
		{
			if (customFieldList == null)
			{
				throw new ArgumentNullException("fields");
			}
			if (customFieldList.Count == 0)
			{
				throw new ArgumentException("fields");
			}
			this._customFields = customFieldList;
		}

		// Token: 0x0600D98A RID: 55690 RVA: 0x005532D0 File Offset: 0x005514D0
		internal void GenerateBloomFilter(int listItemStartingID)
		{
			if (listItemStartingID < 0)
			{
				throw new ArgumentException("listItemStartingID");
			}
			if (this._list == null)
			{
				throw new ArgumentNullException("_list");
			}
			this._bloomFilter.IndexMap = new List<int>();
			this._bloomFilter.HashedValueSet = new List<string>();
			SPQuery spquery = new SPQuery();
			spquery.Query = "\r\n<Where>\r\n    <Geq>\r\n        <FieldRef Name='ID' /><Value Type='Counter'>{0}</Value>\r\n    </Geq>\r\n</Where>\r\n    <OrderBy><FieldRef Name='ID' Ascending='True' />\r\n</OrderBy>\r\n";
			spquery.Query = string.Format(spquery.Query, listItemStartingID);
			spquery.RowLimit = 200U;
			spquery.DatesInUtc = true;
			spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
			if (this._customFields == null || this._customFields.Count == 0)
			{
				spquery.ViewFields = string.Concat(new string[] { "<FieldRef Name='FileLeafRef' />", "<FieldRef Name='Created' />", "<FieldRef Name='Modified' />", "<FieldRef Name='Author' />", "<FieldRef Name='Editor' />" });
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in this._customFields)
				{
					stringBuilder.AppendFormat("<FieldRef Name='{0}' />", text);
				}
			}
			spquery.ViewFieldsOnly = true;
			this._bloomFilter.ItemProcessedCount = 0;
			do
			{
				SPListItemCollection items = this._list.GetItems(spquery);
				foreach (object obj in items)
				{
					SPListItem splistItem = (SPListItem)obj;
					foreach (int num in this.ComputeBloomIndexesForItem(splistItem))
					{
						if (!this._bloomFilter.IndexMap.Contains(num))
						{
							this._bloomFilter.IndexMap.Add(num);
						}
					}
					this._bloomFilter.ItemProcessedCount++;
					this._bloomFilter.LastListItemIdProcessed = splistItem.ID;
				}
				spquery.ListItemCollectionPosition = items.ListItemCollectionPosition;
			}
			while (spquery.ListItemCollectionPosition != null && this._bloomFilter.ItemProcessedCount < this._bloomFilter.MaxItemCount);
			this._bloomFilter.FalsePositiveRate = Math.Pow(1.0 - Math.Pow(2.718281828459045, (double)(-1 * this._bloomFilter.K * this._bloomFilter.ItemProcessedCount / this._bloomFilter.BloomFilterSize)), (double)this._bloomFilter.K);
		}

		// Token: 0x0600D98B RID: 55691 RVA: 0x00553590 File Offset: 0x00551790
		private List<int> ComputeBloomIndexesForItem(SPListItem item)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this._customFields != null)
			{
				using (List<string>.Enumerator enumerator = this._customFields.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						if ("FileLeafRef".Equals(text, StringComparison.InvariantCultureIgnoreCase))
						{
							stringBuilder.Append((string)item["FileLeafRef"]);
						}
						else
						{
							SPField spfield = item.Fields[text];
							if (spfield == null)
							{
								throw new SPException("field", new NullReferenceException("field"));
							}
							object obj = item[spfield.Id];
							if (spfield.Type == SPFieldType.Integer)
							{
								stringBuilder.Append(((int)obj).ToString(CultureInfo.InvariantCulture));
							}
							else if (spfield.Type == SPFieldType.DateTime)
							{
								stringBuilder.Append(((DateTime)obj).ToUniversalTime().ToString("u", CultureInfo.InvariantCulture));
							}
							else if (spfield.Type == SPFieldType.Number)
							{
								stringBuilder.Append(((double)obj).ToString(CultureInfo.InvariantCulture));
							}
							else if (spfield.Type == SPFieldType.Currency)
							{
								stringBuilder.Append(((double)obj).ToString(CultureInfo.InvariantCulture));
							}
							else
							{
								stringBuilder.Append(obj.ToString());
							}
						}
					}
					goto IL_0286;
				}
			}
			stringBuilder.Append(item.Name);
			stringBuilder.Append(((DateTime)item["Created"]).ToUniversalTime().ToString("u", CultureInfo.InvariantCulture));
			stringBuilder.Append(((DateTime)item["Modified"]).ToUniversalTime().ToString("u", CultureInfo.InvariantCulture));
			string[] array = ((string)item["Created By"]).Split(new char[] { '#' }, 2);
			string text2 = ((array.Length == 1) ? array[0] : array[1]);
			stringBuilder.Append(text2);
			array = ((string)item["Modified By"]).Split(new char[] { '#' }, 2);
			string text3 = ((array.Length == 1) ? array[0] : array[1]);
			stringBuilder.Append(text3);
			if (200 > this._bloomFilter.HashedValueSet.Count<string>())
			{
				this._bloomFilter.HashedValueSet.Add(stringBuilder.ToString());
			}
			IL_0286:
			List<int> list = new List<int>();
			byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
			int num = BitConverter.ToInt32(this._hash1.ComputeHash(bytes), 0);
			int num2 = BitConverter.ToInt32(this._hash2.ComputeHash(bytes), 0);
			for (int i = 0; i < this._bloomFilter.K; i++)
			{
				int num3 = ((num + i * num2 + i) ^ 2) % this._bloomFilter.BloomFilterSize;
				num3 = Math.Abs(num3);
				list.Add(num3);
			}
			return list;
		}

		// Token: 0x0600D98C RID: 55692 RVA: 0x005538CC File Offset: 0x00551ACC
		private T GetFarmProperty<T>(string propertyName, T defaultValue)
		{
			T t = defaultValue;
			Hashtable properties = SPFarm.Local.Properties;
			if (properties.Contains(propertyName))
			{
				try
				{
					t = (T)((object)Convert.ChangeType(properties[propertyName], typeof(T)));
				}
				catch (Exception ex)
				{
					t = defaultValue;
					ULS.SendTraceTag(24168468U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Using default value {0} for property {1}, due to exception: {2}", new object[] { defaultValue, propertyName, ex.Message });
				}
			}
			return t;
		}

		// Token: 0x040089E2 RID: 35298
		private const int QueryBatchSize = 200;

		// Token: 0x040089E3 RID: 35299
		private const int DefaultBloomMaxItemCount = 2000;

		// Token: 0x040089E4 RID: 35300
		private const int MaxValue = 200;

		// Token: 0x040089E5 RID: 35301
		private SPListBloomFilter _bloomFilter;

		// Token: 0x040089E6 RID: 35302
		private SPList _list;

		// Token: 0x040089E7 RID: 35303
		private readonly HashAlgorithm _hash1 = new SHA1CryptoServiceProvider();

		// Token: 0x040089E8 RID: 35304
		private readonly HashAlgorithm _hash2 = new SHA256CryptoServiceProvider();

		// Token: 0x040089E9 RID: 35305
		private readonly List<string> _customFields;
	}
}
