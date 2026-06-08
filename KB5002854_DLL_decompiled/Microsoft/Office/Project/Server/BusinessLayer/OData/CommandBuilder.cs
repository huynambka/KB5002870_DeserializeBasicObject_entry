using System;
using System.Collections.Generic;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class CommandBuilder : ICommandBuilder, ICommandData
{
	private readonly IODataContext context;

	private bool allColumnsAreSelected = true;

	private Stack<SqlConditionPart> filterParts = new Stack<SqlConditionPart>();

	private SqlConditionPart[] filterFromParentEntity;

	private Dictionary<string, SqlColumnReferenceBase> selectedColumns;

	private List<KeyValuePair<string, SqlColumnReferenceBase>> sortColumns = new List<KeyValuePair<string, SqlColumnReferenceBase>>();

	private List<SqlJoinReference> joinReferences = new List<SqlJoinReference>();

	private EntityStorageInfo entityStorageInfoObject;

	private int validParameterIndex;

	private int maxRowsToBeReturned = -1;

	private int rowsCountToBeSkipped = -1;

	private ResourceType entityType;

	public ResourceType EntityType
	{
		get
		{
			return entityType;
		}
		set
		{
			entityType = value;
			entityStorageInfoObject = null;
		}
	}

	public SqlConditionPart CurrentFilterPart
	{
		get
		{
			if (filterParts.Count != 0)
			{
				return filterParts.Peek();
			}
			return null;
		}
	}

	public bool IsCountRequest { get; set; }

	public EntityStorageInfo EntityStorageInfoObject
	{
		get
		{
			if (EntityType == null)
			{
				throw new InvalidOperationException("You cannot call this method before EntityType is set");
			}
			if (entityStorageInfoObject == null)
			{
				entityStorageInfoObject = EntityStorageInfo.GetInstance(context, EntityType);
			}
			return entityStorageInfoObject;
		}
	}

	string ICommandData.FromTableName => EntityStorageInfoObject.MainSqlTable.GetSqlString();

	IEnumerable<KeyValuePair<string, SqlColumnReferenceBase>> ICommandData.SelectedColumns => selectedColumns;

	IEnumerable<SqlJoinReference> ICommandData.JoinExpressions => joinReferences;

	IEnumerable<SqlConditionPart> ICommandData.WhereConditions => filterParts;

	IEnumerable<KeyValuePair<string, SqlColumnReferenceBase>> ICommandData.OrderByColumns => sortColumns;

	bool ICommandData.HasMultiValueProperty
	{
		get
		{
			IEnumerable<string> allMultiValueProperties = EntityStorageInfoObject.GetAllMultiValueProperties();
			if (allMultiValueProperties == null || allMultiValueProperties.Count() == 0)
			{
				return false;
			}
			if (allColumnsAreSelected)
			{
				return true;
			}
			if (selectedColumns == null || selectedColumns.Count == 0)
			{
				return true;
			}
			return selectedColumns.Keys.Intersect(allMultiValueProperties).Any();
		}
	}

	private CommandBuilder(IODataContext context)
	{
		this.context = context;
	}

	internal static CommandBuilder GetInstance(IODataContext context)
	{
		return new CommandBuilder(context);
	}

	public void SetMaxRowsToBeReturned(int maxRowsCount)
	{
		maxRowsToBeReturned = maxRowsCount;
	}

	public void SetRowsCountToBeSkipped(int skipRowsCount)
	{
		rowsCountToBeSkipped = skipRowsCount;
	}

	public void AddNewFilterPart()
	{
		filterParts.Push(SqlConditionPart.GetInstance());
	}

	public void AddSortByProperty(string propertyName, SqlColumnReferenceBase columnRef, bool sortAscending)
	{
		if (sortColumns.Where((KeyValuePair<string, SqlColumnReferenceBase> kvp) => kvp.Key.Equals(propertyName, StringComparison.Ordinal)).Any())
		{
			context.Error.SendTraceTag(307781u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Property '{0}' ignored for position {1} in ORDER BY expression. The property is already present", propertyName, sortColumns.Count);
		}
		else
		{
			columnRef.SortAscending = sortAscending;
			sortColumns.Add(new KeyValuePair<string, SqlColumnReferenceBase>(propertyName, columnRef));
		}
	}

	public void AddSelectProperty(string propertyName)
	{
		if (selectedColumns == null)
		{
			selectedColumns = new Dictionary<string, SqlColumnReferenceBase>();
			allColumnsAreSelected = false;
		}
		if (!selectedColumns.ContainsKey(propertyName))
		{
			SqlColumnReferenceBase value = ResolveColumnReference(propertyName);
			selectedColumns.Add(propertyName, value);
		}
	}

	public SqlColumnReferenceBase ResolveColumnReference(string propertyName)
	{
		if (string.IsNullOrWhiteSpace(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		if (!EntityStorageInfoObject.TryGetColumnRef(propertyName, out var sqlColumnRef))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "entityPropertyName={0} is invalid", new object[1] { propertyName }));
		}
		if (sqlColumnRef == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The column reference for '{0}' entity property name was NULL in the dictionary", new object[1] { propertyName }));
		}
		return sqlColumnRef;
	}

	public void ProcessNavigationalProperty(ResourceProperty property)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		string name = EntityType.Name;
		if ((int)property.Kind == 8 || (int)property.Kind == 16)
		{
			context.Error.SendTraceTag(82590u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Navigational property of type '{0}' encountered: {1} (target: {2})", ((int)property.Kind == 8) ? "single item" : "collection", property.Name, property.ResourceType.Name);
			joinReferences.Clear();
			IEnumerable<SqlJoinReference> joinReferencePathForNavigationalProperty = EntityStorageInfoObject.GetJoinReferencePathForNavigationalProperty(property);
			AddJoinsToCache(joinReferencePathForNavigationalProperty);
			SqlTableReference mainSqlTable = EntityStorageInfoObject.MainSqlTable;
			EntityType = property.ResourceType;
			if (filterParts.Count == 0)
			{
				context.Error.SendTraceTag(307782u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "There were no filters from the parent entity when following a navigational property from '{0}' to '{1}'", name, EntityType.Name);
			}
			else
			{
				filterFromParentEntity = filterParts.ToArray();
				SqlConditionPart[] array = filterFromParentEntity;
				foreach (SqlConditionPart sqlConditionPart in array)
				{
					sqlConditionPart.UpdateTableReferences(mainSqlTable, joinReferencePathForNavigationalProperty.Last().ToTable);
				}
				filterParts.Clear();
			}
			context.Error.SendTraceTag(82591u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Entity successfully switched from '{0}' to '{1}'", name, EntityType.Name);
			return;
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unrecognized Property Kind: {0}", new object[1] { property.Kind }));
	}

	public void AddParameterToCurrentFilterPart(object parameterValue)
	{
		CurrentFilterPart.AddParameter(BuildUniqueParameterName(), parameterValue ?? DBNull.Value);
	}

	public OdataSqlCommand GetBuiltSqlCommand()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Building SQL query string after parsing the user entered OData query. Context ID:" + context.TrackingId.ToString(string.Empty, CultureInfo.InvariantCulture));
		try
		{
			EnsureListOfSelectedColumnsAndNecessaryJoinsForThem();
			foreach (SqlConditionPart filterPart in filterParts)
			{
				AddJoinsNeededByPart(filterPart);
			}
			if (filterFromParentEntity != null && filterFromParentEntity.Length > 0)
			{
				SqlConditionPart[] array = filterFromParentEntity;
				foreach (SqlConditionPart item in array)
				{
					filterParts.Push(item);
				}
			}
			EnsureAllKeyPropertiesArePresentInOrderByAndNecessaryJoinsForThem();
			SelectTextBuilder instance = SelectTextBuilder.GetInstance(context, IsCountRequest, rowsCountToBeSkipped, maxRowsToBeReturned, this);
			OdataSqlCommand instance2 = OdataSqlCommand.GetInstance();
			SetCommandParameters(instance2);
			instance2.CommandTextString = instance.Build();
			context.Error.SendTraceTag(82624u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "successfully created the SQL command: {0}", instance2.CommandTextString);
			return instance2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void AddSqmInformation()
	{
		if (!(EntityType is EntityTypeBase entityTypeBase))
		{
			throw new InvalidOperationException("Resource is not an EntityType");
		}
		if (CurrentFilterPart != null)
		{
			AddSqmPointValue(entityTypeBase.SqmDpFilter);
		}
		if (!allColumnsAreSelected)
		{
			AddSqmPointValue(entityTypeBase.SqmDpSelect);
		}
		else
		{
			AddSqmPointValue(entityTypeBase.SqmDpCount);
		}
	}

	private void AddSqmPointValue(SQMDP? point)
	{
		if (point.HasValue)
		{
			SQM.DpIncrementOne(point.Value);
		}
	}

	bool ICommandData.IsPropertySelected(string propertyName)
	{
		if (string.IsNullOrWhiteSpace(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		if (allColumnsAreSelected)
		{
			return true;
		}
		if (selectedColumns == null || selectedColumns.Count == 0)
		{
			return false;
		}
		return selectedColumns.ContainsKey(propertyName);
	}

	private void EnsureListOfSelectedColumnsAndNecessaryJoinsForThem()
	{
		if (allColumnsAreSelected)
		{
			if (selectedColumns == null)
			{
				selectedColumns = new Dictionary<string, SqlColumnReferenceBase>();
			}
			else
			{
				selectedColumns.Clear();
			}
			context.Error.SendTraceTag(106781u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "All columns where selected");
			EntityStorageInfoObject.ExecuteForEachProperty(delegate(string propName, SqlColumnReferenceBase colRef)
			{
				selectedColumns.Add(propName, colRef);
				AddJoinsNeededByPart(colRef);
			});
			return;
		}
		context.Error.SendTraceTag(106782u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Only {0} columns where selected ", selectedColumns.Count);
		foreach (KeyValuePair<string, SqlColumnReferenceBase> selectedColumn in selectedColumns)
		{
			AddJoinsNeededByPart(selectedColumn.Value);
		}
	}

	private void EnsureAllKeyPropertiesArePresentInOrderByAndNecessaryJoinsForThem()
	{
		HashSet<string> hashSet = new HashSet<string>(sortColumns.Select(delegate(KeyValuePair<string, SqlColumnReferenceBase> scInfo)
		{
			AddJoinsNeededByPart(scInfo.Value);
			return scInfo.Key;
		}));
		for (int num = 0; num < EntityStorageInfoObject.KeyPropertyNames.Length; num++)
		{
			string text = EntityStorageInfoObject.KeyPropertyNames[num];
			if (!hashSet.Contains(text))
			{
				sortColumns.Add(new KeyValuePair<string, SqlColumnReferenceBase>(text, EntityStorageInfoObject.KeyColumnReferences[num]));
			}
		}
	}

	private void SetCommandParameters(OdataSqlCommand result)
	{
		foreach (SqlConditionPart filterPart in filterParts)
		{
			result.AddParameterValuesFromSqlPart(filterPart);
		}
	}

	private void AddJoinsToCache(IEnumerable<SqlJoinReference> refsToAdd)
	{
		if (refsToAdd == null)
		{
			return;
		}
		IEnumerable<SqlJoinReference> collection = refsToAdd.Where((SqlJoinReference joinRefToAdd) => !joinReferences.Any((SqlJoinReference existingJoinRef) => existingJoinRef.ToTable.TableAlias.Equals(joinRefToAdd.ToTable.TableAlias, StringComparison.Ordinal)));
		joinReferences.AddRange(collection);
	}

	private void AddJoinsNeededByPart(IContainerSqlPart sqlPart)
	{
		IEnumerable<SqlJoinReference> refsToAdd = sqlPart.GetAllReferencedTables().SelectMany((SqlTableReference tr) => EntityStorageInfoObject.GetJoinReferencePathForTable(tr));
		AddJoinsToCache(refsToAdd);
	}

	private string BuildUniqueParameterName()
	{
		return string.Format(CultureInfo.InvariantCulture, "p_{0}", new object[1] { validParameterIndex++ });
	}
}
