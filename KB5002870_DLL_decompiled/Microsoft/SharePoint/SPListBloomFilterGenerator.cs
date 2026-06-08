using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPListBloomFilterGenerator
{
	private const int QueryBatchSize = 200;

	private const int DefaultBloomMaxItemCount = 2000;

	private const int MaxValue = 200;

	private SPListBloomFilter _bloomFilter;

	private SPList _list;

	private readonly HashAlgorithm _hash1 = new SHA1CryptoServiceProvider();

	private readonly HashAlgorithm _hash2 = new SHA256CryptoServiceProvider();

	private readonly List<string> _customFields;

	public SPListBloomFilter BloomFilter => _bloomFilter;

	internal SPListBloomFilterGenerator(SPList list)
	{
		_list = list;
		_bloomFilter = new SPListBloomFilter();
		_bloomFilter.MaxItemCount = GetFarmProperty("BloomMaxItemCount", 2000);
	}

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
		_customFields = customFieldList;
	}

	internal void GenerateBloomFilter(int listItemStartingID)
	{
		if (listItemStartingID < 0)
		{
			throw new ArgumentException("listItemStartingID");
		}
		if (_list == null)
		{
			throw new ArgumentNullException("_list");
		}
		_bloomFilter.IndexMap = new List<int>();
		_bloomFilter.HashedValueSet = new List<string>();
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "\r\n<Where>\r\n    <Geq>\r\n        <FieldRef Name='ID' /><Value Type='Counter'>{0}</Value>\r\n    </Geq>\r\n</Where>\r\n    <OrderBy><FieldRef Name='ID' Ascending='True' />\r\n</OrderBy>\r\n";
		sPQuery.Query = string.Format(sPQuery.Query, listItemStartingID);
		sPQuery.RowLimit = 200u;
		sPQuery.DatesInUtc = true;
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
		if (_customFields == null || _customFields.Count == 0)
		{
			sPQuery.ViewFields = "<FieldRef Name='FileLeafRef' />" + "<FieldRef Name='Created' />" + "<FieldRef Name='Modified' />" + "<FieldRef Name='Author' />" + "<FieldRef Name='Editor' />";
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string customField in _customFields)
			{
				stringBuilder.AppendFormat("<FieldRef Name='{0}' />", customField);
			}
		}
		sPQuery.ViewFieldsOnly = true;
		_bloomFilter.ItemProcessedCount = 0;
		do
		{
			SPListItemCollection items = _list.GetItems(sPQuery);
			foreach (SPListItem item in items)
			{
				foreach (int item2 in ComputeBloomIndexesForItem(item))
				{
					if (!_bloomFilter.IndexMap.Contains(item2))
					{
						_bloomFilter.IndexMap.Add(item2);
					}
				}
				_bloomFilter.ItemProcessedCount++;
				_bloomFilter.LastListItemIdProcessed = item.ID;
			}
			sPQuery.ListItemCollectionPosition = items.ListItemCollectionPosition;
		}
		while (sPQuery.ListItemCollectionPosition != null && _bloomFilter.ItemProcessedCount < _bloomFilter.MaxItemCount);
		_bloomFilter.FalsePositiveRate = Math.Pow(1.0 - Math.Pow(Math.E, -1 * _bloomFilter.K * _bloomFilter.ItemProcessedCount / _bloomFilter.BloomFilterSize), _bloomFilter.K);
	}

	private List<int> ComputeBloomIndexesForItem(SPListItem item)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_customFields != null)
		{
			foreach (string customField in _customFields)
			{
				if ("FileLeafRef".Equals(customField, StringComparison.InvariantCultureIgnoreCase))
				{
					stringBuilder.Append((string)item["FileLeafRef"]);
					continue;
				}
				SPField sPField = item.Fields[customField];
				if (sPField == null)
				{
					throw new SPException("field", new NullReferenceException("field"));
				}
				object obj = item[sPField.Id];
				if (sPField.Type == SPFieldType.Integer)
				{
					stringBuilder.Append(((int)obj).ToString(CultureInfo.InvariantCulture));
				}
				else if (sPField.Type == SPFieldType.DateTime)
				{
					stringBuilder.Append(((DateTime)obj).ToUniversalTime().ToString("u", CultureInfo.InvariantCulture));
				}
				else if (sPField.Type == SPFieldType.Number)
				{
					stringBuilder.Append(((double)obj).ToString(CultureInfo.InvariantCulture));
				}
				else if (sPField.Type == SPFieldType.Currency)
				{
					stringBuilder.Append(((double)obj).ToString(CultureInfo.InvariantCulture));
				}
				else
				{
					stringBuilder.Append(obj.ToString());
				}
			}
		}
		else
		{
			stringBuilder.Append(item.Name);
			stringBuilder.Append(((DateTime)item["Created"]).ToUniversalTime().ToString("u", CultureInfo.InvariantCulture));
			stringBuilder.Append(((DateTime)item["Modified"]).ToUniversalTime().ToString("u", CultureInfo.InvariantCulture));
			string[] array = ((string)item["Created By"]).Split(new char[1] { '#' }, 2);
			string value = ((array.Length == 1) ? array[0] : array[1]);
			stringBuilder.Append(value);
			array = ((string)item["Modified By"]).Split(new char[1] { '#' }, 2);
			string value2 = ((array.Length == 1) ? array[0] : array[1]);
			stringBuilder.Append(value2);
			if (200 > _bloomFilter.HashedValueSet.Count())
			{
				_bloomFilter.HashedValueSet.Add(stringBuilder.ToString());
			}
		}
		List<int> list = new List<int>();
		byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
		int num = BitConverter.ToInt32(_hash1.ComputeHash(bytes), 0);
		int num2 = BitConverter.ToInt32(_hash2.ComputeHash(bytes), 0);
		for (int i = 0; i < _bloomFilter.K; i++)
		{
			int value3 = ((num + i * num2 + i) ^ 2) % _bloomFilter.BloomFilterSize;
			value3 = Math.Abs(value3);
			list.Add(value3);
		}
		return list;
	}

	private T GetFarmProperty<T>(string propertyName, T defaultValue)
	{
		T result = defaultValue;
		Hashtable properties = SPFarm.Local.Properties;
		if (properties.Contains(propertyName))
		{
			try
			{
				result = (T)Convert.ChangeType(properties[propertyName], typeof(T));
			}
			catch (Exception ex)
			{
				result = defaultValue;
				ULS.SendTraceTag(24168468u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Using default value {0} for property {1}, due to exception: {2}", defaultValue, propertyName, ex.Message);
			}
		}
		return result;
	}
}
