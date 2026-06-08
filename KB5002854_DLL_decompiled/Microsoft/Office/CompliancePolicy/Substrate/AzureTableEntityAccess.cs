using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.Azure.CosmosDB;
using Microsoft.Azure.CosmosDB.Table;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.RetryPolicies;

namespace Microsoft.Office.CompliancePolicy.Substrate;

public class AzureTableEntityAccess<T> where T : ITableEntity, new()
{
	public const int BatchSizeLimit = 100;

	private static Dictionary<FetchComparison, string> queryOperator = new Dictionary<FetchComparison, string>
	{
		{
			FetchComparison.Equal,
			"eq"
		},
		{
			FetchComparison.GreaterThan,
			"gt"
		},
		{
			FetchComparison.GreaterThanOrEqual,
			"ge"
		},
		{
			FetchComparison.LessThan,
			"lt"
		},
		{
			FetchComparison.LessThanOrEqual,
			"le"
		},
		{
			FetchComparison.NotEqual,
			"ne"
		}
	};

	private int customBatchsize;

	private CloudTable cloudTable;

	public int Batchsize
	{
		get
		{
			return customBatchsize;
		}
		set
		{
			if (value > 100)
			{
				customBatchsize = 100;
			}
		}
	}

	public AzureTableEntityAccess(string storageAccountString, string tableName, int batchSize = 100, LocationMode locationMode = (LocationMode)0, IRetryPolicy retryPolicy = null, bool createIfNotExists = true)
	{
		if (string.IsNullOrEmpty(storageAccountString))
		{
			throw new ArgumentException("AzureTableEntityAccess : storageAccountString can't be null");
		}
		customBatchsize = batchSize;
		CloudStorageAccount val = CloudStorageAccount.Parse(storageAccountString);
		CloudTableClient val2 = CloudStorageAccountExtensions.CreateCloudTableClient(val, (TableConnectionPolicy)null, (ConsistencyLevel?)null);
		cloudTable = val2.GetTableReference(tableName);
		if (createIfNotExists && !cloudTable.Exists((TableRequestOptions)null, (OperationContext)null))
		{
			cloudTable.CreateIfNotExists((TableRequestOptions)null, (OperationContext)null, (string)null, (int?)null);
		}
	}

	public static List<TableBatchOperation> GetEntityTableOperationBatches(ICollection<T> entityList, int batchSize, bool delete = false)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		List<TableBatchOperation> result = null;
		if (entityList == null || entityList.Count == 0)
		{
			return result;
		}
		result = new List<TableBatchOperation>();
		Dictionary<string, TableBatchOperation> dictionary = new Dictionary<string, TableBatchOperation>();
		int num = 0;
		foreach (T entity in entityList)
		{
			if (!dictionary.TryGetValue(((ITableEntity)entity).PartitionKey, out var value))
			{
				value = new TableBatchOperation();
				dictionary[((ITableEntity)entity).PartitionKey] = value;
				num = 0;
			}
			else
			{
				num = value.Count;
			}
			if (delete)
			{
				value.Add(TableOperation.Delete((ITableEntity)(object)entity));
			}
			else
			{
				value.Add(TableOperation.InsertOrReplace((ITableEntity)(object)entity));
			}
			num++;
			if (num == batchSize)
			{
				result.Add(value);
				dictionary.Remove(((ITableEntity)entity).PartitionKey);
			}
		}
		foreach (KeyValuePair<string, TableBatchOperation> item in dictionary)
		{
			result.Add(dictionary[item.Key]);
		}
		return result;
	}

	public static List<List<T>> GetEntityTableOperationBatches(ICollection<T> entityList, int batchSize)
	{
		List<List<T>> result = null;
		if (entityList == null || entityList.Count == 0)
		{
			return result;
		}
		result = new List<List<T>>();
		Dictionary<string, List<T>> dictionary = new Dictionary<string, List<T>>();
		int num = 0;
		foreach (T entity in entityList)
		{
			if (!dictionary.TryGetValue(((ITableEntity)entity).PartitionKey, out var value))
			{
				value = new List<T>();
				dictionary[((ITableEntity)entity).PartitionKey] = value;
				num = 0;
			}
			else
			{
				num = value.Count;
			}
			value.Add(entity);
			num++;
			if (num == batchSize)
			{
				result.Add(value);
				dictionary.Remove(((ITableEntity)entity).PartitionKey);
			}
		}
		foreach (KeyValuePair<string, List<T>> item in dictionary)
		{
			result.Add(dictionary[item.Key]);
		}
		return result;
	}

	public virtual void EntityInsertOrReplace(T entity, bool ignoreEtag = false)
	{
		TableOperation val = TableOperation.InsertOrReplace((ITableEntity)(object)entity);
		cloudTable.Execute(val, (TableRequestOptions)null, (OperationContext)null);
	}

	public virtual void EntityDelete(T entity)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		DynamicTableEntity val = new DynamicTableEntity(((ITableEntity)entity).PartitionKey, ((ITableEntity)entity).RowKey);
		val.ETag = ((ITableEntity)entity).ETag;
		TableOperation val2 = TableOperation.Delete((ITableEntity)(object)val);
		cloudTable.Execute(val2, (TableRequestOptions)null, (OperationContext)null);
	}

	public virtual List<AzureTableAccessInfo<T>> EntityBatchInsertOrReplace(List<T> entityList)
	{
		return EntityBatchOperations(entityList);
	}

	public virtual List<AzureTableAccessInfo<T>> EntityBatchDelete(List<T> entityList, bool ignoreEtag = false)
	{
		return EntityBatchOperations(entityList, delete: true, ignoreEtag);
	}

	public IEnumerable<T> FindEntity(string partitionKey, string rowKey)
	{
		TableQuery<T> val = new TableQuery<T>().Where(TableQuery.CombineFilters(TableQuery.GenerateFilterCondition("PartitionKey", "eq", partitionKey), "and", TableQuery.GenerateFilterCondition("RowKey", "eq", rowKey)));
		return cloudTable.ExecuteQuery<T>(val, (TableRequestOptions)null, (OperationContext)null);
	}

	public List<T> FindPage(string partitionKey, ref string pageContext, string extraFilter = "")
	{
		TableContinuationToken val = DeserializeToken(pageContext);
		string text = TableQuery.GenerateFilterCondition("PartitionKey", queryOperator[FetchComparison.Equal], partitionKey);
		if (!string.IsNullOrEmpty(extraFilter))
		{
			text = TableQuery.CombineFilters(text, "and", extraFilter);
		}
		TableQuery<T> val2 = new TableQuery<T>().Where(text);
		TableQuerySegment<T> val3 = cloudTable.ExecuteQuerySegmented<T>(val2, val, (TableRequestOptions)null, (OperationContext)null);
		List<T> results = val3.Results;
		int num = 0;
		while (val3.ContinuationToken != null && results.Count == 0)
		{
			val3 = cloudTable.ExecuteQuerySegmented<T>(val2, val, (TableRequestOptions)null, (OperationContext)null);
			results = val3.Results;
			num++;
		}
		pageContext = SerializeToken(val3.ContinuationToken);
		return results;
	}

	public List<T> FindPageInPartitions(List<string> partitionKeys, ref string pageContext, string extraFilter = "")
	{
		if (partitionKeys == null || partitionKeys.Count == 0)
		{
			throw new ArgumentException("FindPageInPartitions partitionKeys input was emtpy.");
		}
		if (partitionKeys.Count > 100)
		{
			throw new ArgumentException("FindPageInPartitions partitionKeys must <= 100 count.");
		}
		TableContinuationToken val = DeserializeToken(pageContext);
		int num = 0;
		string text = string.Empty;
		foreach (string partitionKey in partitionKeys)
		{
			if (num == 0)
			{
				num++;
				text = TableQuery.GenerateFilterCondition("PartitionKey", "eq", partitionKey);
			}
			else
			{
				text = TableQuery.CombineFilters(text, "or", TableQuery.GenerateFilterCondition("PartitionKey", "eq", partitionKey));
			}
		}
		if (!string.IsNullOrEmpty(extraFilter))
		{
			text = TableQuery.CombineFilters(text, "and", extraFilter);
		}
		TableQuery<T> val2 = new TableQuery<T>().Where(text);
		TableQuerySegment<T> val3 = cloudTable.ExecuteQuerySegmented<T>(val2, val, (TableRequestOptions)null, (OperationContext)null);
		List<T> results = val3.Results;
		int num2 = 0;
		while (val3.ContinuationToken != null && results.Count == 0)
		{
			val3 = cloudTable.ExecuteQuerySegmented<T>(val2, val, (TableRequestOptions)null, (OperationContext)null);
			results = val3.Results;
			num2++;
		}
		pageContext = SerializeToken(val3.ContinuationToken);
		return results;
	}

	protected List<AzureTableAccessInfo<T>> EntityBatchOperations(List<T> entityList, bool delete = false, bool ignoreEtagVal = false)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (entityList == null || entityList.Count == 0)
		{
			return null;
		}
		List<AzureTableAccessInfo<T>> list = new List<AzureTableAccessInfo<T>>();
		List<List<T>> entityTableOperationBatches = GetEntityTableOperationBatches(entityList, Batchsize);
		foreach (List<T> item in entityTableOperationBatches)
		{
			Exception ex = null;
			try
			{
				ex = null;
				TableBatchOperation val = new TableBatchOperation();
				foreach (T item2 in item)
				{
					T current2 = item2;
					if (delete)
					{
						if (ignoreEtagVal)
						{
							((ITableEntity)current2).ETag = "*";
						}
						val.Add(TableOperation.Delete((ITableEntity)(object)current2));
					}
					else
					{
						val.Add(TableOperation.InsertOrReplace((ITableEntity)(object)current2));
					}
				}
				cloudTable.ExecuteBatch(val, (TableRequestOptions)null, (OperationContext)null);
			}
			catch (Exception ex2)
			{
				ex = ex2;
				if (CommonUtility.IsSystemFatal(ex2))
				{
					throw;
				}
			}
			if (ex == null)
			{
				continue;
			}
			foreach (T item3 in item)
			{
				try
				{
					if (delete)
					{
						cloudTable.Execute(TableOperation.Delete((ITableEntity)(object)item3), (TableRequestOptions)null, (OperationContext)null);
					}
					else
					{
						cloudTable.Execute(TableOperation.InsertOrReplace((ITableEntity)(object)item3), (TableRequestOptions)null, (OperationContext)null);
					}
				}
				catch (Exception ex3)
				{
					if (CommonUtility.IsSystemFatal(ex3))
					{
						throw;
					}
					AzureTableAccessInfo<T> azureTableAccessInfo = new AzureTableAccessInfo<T>();
					azureTableAccessInfo.ExceptionObj = ex3;
					List<T> list2 = new List<T>();
					list2.Add(item3);
					azureTableAccessInfo.EntityList = list2;
					list.Add(azureTableAccessInfo);
				}
			}
		}
		return list;
	}

	private static string SerializeToken(TableContinuationToken token)
	{
		string result = null;
		if (token != null)
		{
			using StringWriter stringWriter = new StringWriter();
			using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings
			{
				OmitXmlDeclaration = true
			}))
			{
				token.WriteXml(xmlWriter);
			}
			result = stringWriter.ToString();
		}
		return result;
	}

	private static TableContinuationToken DeserializeToken(string token)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		TableContinuationToken val = null;
		if (!string.IsNullOrEmpty(token))
		{
			using StringReader input = new StringReader(token);
			val = new TableContinuationToken();
			using XmlReader xmlReader = XmlReader.Create(input);
			val.ReadXml(xmlReader);
		}
		return val;
	}
}
