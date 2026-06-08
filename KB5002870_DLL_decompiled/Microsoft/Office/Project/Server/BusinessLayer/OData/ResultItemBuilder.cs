using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class ResultItemBuilder : IResultItemBuilder
{
	protected OdataResultItem builtElement;

	protected ResourceType entityType;

	protected readonly IODataContext context;

	private Dictionary<string, int> propertyMapping;

	private HashSet<string> multiValueProperties;

	private string[] keyProperties;

	private MemberInitExpression newCustomItemExpression;

	private ParameterExpression odataResultItemParameterExpression;

	private Delegate newCustomItemMethod;

	private bool shouldLogODataVerboseEx;

	private bool shouldLogODataVerbose;

	public Type ResultItemType
	{
		get
		{
			if (newCustomItemExpression != null)
			{
				return newCustomItemExpression.Type;
			}
			return typeof(OdataResultItem);
		}
	}

	public object ResultItem
	{
		get
		{
			if ((object)newCustomItemMethod != null)
			{
				return newCustomItemMethod.DynamicInvoke(builtElement);
			}
			return builtElement;
		}
	}

	public ParameterExpression CurrentOdataResultItemParameter
	{
		get
		{
			if (odataResultItemParameterExpression == null)
			{
				throw new InvalidOperationException("You need to notify the IResultItemBuilder that a reference to OdataResultItem parameter was encountered by calling CurrentOdataResultItemParameterReferenceEncountered() before you can access the parameter expression");
			}
			return odataResultItemParameterExpression;
		}
	}

	protected ResultItemBuilder(IODataContext context)
	{
		this.context = context;
		shouldLogODataVerboseEx = ULS.ShouldTrace(ULSCat.msoulscat_PS_OData, ULSTraceLevel.VerboseEx);
		shouldLogODataVerbose = ULS.ShouldTrace(ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose);
	}

	public static ResultItemBuilder GetInstance(IODataContext context)
	{
		return new ResultItemBuilder(context);
	}

	public bool IsSameItem(IDataReader dataRecord)
	{
		if (keyProperties == null || keyProperties.Length == 0)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Entity '{0}' seems NOT to have a key defined. Failed to check if new entity has been reached", new object[1] { entityType.Name });
			ULS.SendTraceTag(1061645u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, text);
			throw new InvalidOperationException(text);
		}
		try
		{
			if (shouldLogODataVerbose)
			{
				ULS.SendTraceTag(1061646u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Checking if the key is matching for '{0}' with the current row read fom the DB", entityType.Name);
			}
			bool flag = true;
			string[] array = keyProperties;
			foreach (string text2 in array)
			{
				int i2 = propertyMapping[text2];
				object obj = (dataRecord.IsDBNull(i2) ? null : dataRecord.GetValue(i2));
				object obj2 = builtElement[text2];
				if (obj == null || obj2 == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Entity '{0}' has key property '{1}' NULL", new object[2] { entityType.Name, text2 }));
				}
				if (!obj2.Equals(obj))
				{
					flag = false;
					break;
				}
			}
			if (shouldLogODataVerbose)
			{
				ULS.SendTraceTag(1061647u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully detected that the the key is {0}matching for '{1}' with the current row read fom the DB", flag ? string.Empty : "not ", entityType.Name);
			}
			return flag;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1061648u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "Failed to detect if the the key is matching for '{0}' with exception: {1}", entityType.Name, ex);
			throw;
		}
	}

	public virtual void InitializeResultItem(IDataReader dataRecord)
	{
		EnsureBuildingContextIsSet(dataRecord);
		if (shouldLogODataVerbose)
		{
			ULS.SendTraceTag(1061650u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Creating new instance of '{0}'", entityType.Name);
		}
		builtElement = new OdataResultItem(entityType);
		foreach (KeyValuePair<string, int> item in propertyMapping)
		{
			string key = item.Key;
			int value = item.Value;
			if (dataRecord.IsDBNull(value))
			{
				builtElement[key] = null;
				if (shouldLogODataVerboseEx)
				{
					ULS.SendTraceTag(1061651u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.VerboseEx, "Setting {0}.{1} = NULL", entityType.Name, key);
				}
				continue;
			}
			object value2 = dataRecord.GetValue(value);
			if (IsMultiValueProperty(key))
			{
				builtElement[key] = System.Convert.ToString(value2);
				builtElement.MultiValuedPropertyValues.Add(key, new HashSet<string> { System.Convert.ToString(value2, CultureInfo.InvariantCulture) });
			}
			else
			{
				builtElement[key] = value2;
			}
			if (shouldLogODataVerboseEx)
			{
				ULS.SendTraceTag(1061652u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.VerboseEx, "Setting {0}.{1} = {2}", entityType.Name, key, builtElement[key]);
			}
		}
		if (shouldLogODataVerbose)
		{
			ULS.SendTraceTag(1061653u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully created instance of '{0}'. Multi-value sets may follow...", entityType.Name);
		}
	}

	public virtual void AppendToResultItem(IDataReader dataRecord)
	{
		if (shouldLogODataVerboseEx)
		{
			ULS.SendTraceTag(1061654u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.VerboseEx, "Appending multi-values property values to '{0}'", entityType.Name);
		}
		if (multiValueProperties == null)
		{
			ULS.SendTraceTag(8458531u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "The OdataResultItem for entity {0} should not have returned multiple rows for this item!", entityType.Name);
			throw new InvalidOperationException("The OdataResultItem does not have any multi-value properties. Check the select statement, it should not have returned multiple rows for this item!");
		}
		string strValue;
		foreach (string multiValueProperty in multiValueProperties)
		{
			if (!TryGetColumnIndex(multiValueProperty, out var columnIndex) || dataRecord.IsDBNull(columnIndex))
			{
				continue;
			}
			strValue = System.Convert.ToString(dataRecord.GetValue(columnIndex), CultureInfo.InvariantCulture);
			ISet<string> value;
			if (string.IsNullOrEmpty(strValue))
			{
				ULS.SendTraceTag(6607836u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.High, "Multivalued custom field value is null or empty. Detected on entity type '{0}'", entityType.Name);
			}
			else if (builtElement.MultiValuedPropertyValues.TryGetValue(multiValueProperty, out value))
			{
				if (!value.Any((string cf) => string.Compare(cf, strValue, StringComparison.Ordinal) == 0))
				{
					builtElement[multiValueProperty] = string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[2]
					{
						builtElement[multiValueProperty],
						strValue
					});
					value.Add(strValue);
				}
			}
			else
			{
				ULS.SendTraceTag(6607837u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.High, "Multivalued custom field value with null property detected on entity type '{0}'", entityType.Name);
				builtElement[multiValueProperty] = System.Convert.ToString(strValue);
				builtElement.MultiValuedPropertyValues.Add(multiValueProperty, new HashSet<string> { strValue });
			}
		}
		if (shouldLogODataVerboseEx)
		{
			ULS.SendTraceTag(1061655u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.VerboseEx, "Successfully added multi-values property values to '{0}'", entityType.Name);
		}
	}

	public virtual void Setup(ICommandBuilder commandBuilder)
	{
		if (newCustomItemExpression != null)
		{
			if (odataResultItemParameterExpression == null)
			{
				throw new InvalidOperationException("The newCustomItemExpression values does not reference the parameter. This is unexpected and it may mean there was a bug in one of the ExpressionVisitors");
			}
			newCustomItemMethod = Expression.Lambda(newCustomItemExpression, odataResultItemParameterExpression).Compile();
		}
		entityType = commandBuilder.EntityType;
		IEnumerable<string> allMultiValueProperties = commandBuilder.EntityStorageInfoObject.GetAllMultiValueProperties();
		multiValueProperties = ((allMultiValueProperties == null) ? null : new HashSet<string>(allMultiValueProperties));
	}

	public void SetCustomItemBuilderExpression(MemberInitExpression newCustomItem)
	{
		newCustomItemExpression = newCustomItem;
	}

	public void CurrentOdataResultItemParameterReferenceEncountered()
	{
		if (odataResultItemParameterExpression == null)
		{
			odataResultItemParameterExpression = Expression.Parameter(typeof(OdataResultItem), "currentOdataResultItem");
		}
	}

	protected void EnsureBuildingContextIsSet(IDataReader dataRecord)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		if (propertyMapping != null && keyProperties != null)
		{
			return;
		}
		if (shouldLogODataVerbose)
		{
			ULS.SendTraceTag(1061656u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Initializing building context (list of key properties for '{0}', and the column - property mapping)", entityType.Name);
		}
		List<string> list = new List<string>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		try
		{
			IEnumerable<ResourceProperty> enumerable = entityType.Properties.Where((ResourceProperty p) => (int)p.Kind != 8 && (int)p.Kind != 16);
			foreach (ResourceProperty item in enumerable)
			{
				bool flag = (item.Kind & 2) == 2;
				try
				{
					int ordinal = dataRecord.GetOrdinal(item.Name);
					dictionary.Add(item.Name, ordinal);
					if (flag)
					{
						list.Add(item.Name);
						if (shouldLogODataVerbose)
						{
							ULS.SendTraceTag(1061657u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Key property found for '{0}'", entityType.Name);
						}
					}
				}
				catch (IndexOutOfRangeException)
				{
					if (flag)
					{
						ULS.SendTraceTag(1061658u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "The KEY property '{0}', was not present in the result set returned from the database", item.Name);
						throw;
					}
					if (shouldLogODataVerbose)
					{
						ULS.SendTraceTag(1061659u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "The property '{0}', was not present in the result set returned from the database. This may be due to the use of $select parameter...", item.Name);
					}
				}
			}
			keyProperties = list.ToArray();
			propertyMapping = dictionary;
			if (shouldLogODataVerbose)
			{
				ULS.SendTraceTag(1061660u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully initialized the building context for '{0}'", entityType.Name);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1061661u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "Failed to initialize the building context for '{0}' with exception: {1}", entityType.Name, ex2);
			throw;
		}
	}

	protected bool TryGetColumnIndex(string propertyName, out int columnIndex)
	{
		if (propertyMapping == null)
		{
			columnIndex = -1;
			return false;
		}
		return propertyMapping.TryGetValue(propertyName, out columnIndex);
	}

	protected bool IsMultiValueProperty(string propertyName)
	{
		if (multiValueProperties != null)
		{
			return multiValueProperties.Contains(propertyName);
		}
		return false;
	}
}
