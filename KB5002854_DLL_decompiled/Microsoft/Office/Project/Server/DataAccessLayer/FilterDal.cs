using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Cil;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.GlobalEnums;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Library.Slapi;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class FilterDal : DAL.SubDal
{
	private abstract class FieldOperator
	{
		private int _argCount;

		public int ArgCount => _argCount;

		protected FieldOperator(Filter.FieldOperationType operation, int argCount, bool multiValMultiQuery)
		{
			_argCount = argCount;
		}

		public abstract string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args);

		protected static bool HasDefaultBooleanValue(Filter.FieldBase field, out int defaultBitValue)
		{
			switch (field.FieldName)
			{
			case "ASSN_UPDATE_NEEDED":
			case "TASK_IS_SUMMARY":
				defaultBitValue = 0;
				return true;
			default:
				defaultBitValue = 0;
				return false;
			}
		}
	}

	private class FieldNotContainOperatorInfo : FieldOperator
	{
		public FieldNotContainOperatorInfo()
			: base(Filter.FieldOperationType.NotContain, 2, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			if (filterFieldDataType == typeof(string))
			{
				if (string.IsNullOrEmpty(args[0].ToString()))
				{
					return string.Format(CultureInfo.InvariantCulture, "{0} <> ''", new object[1] { fieldName });
				}
				return string.Format(CultureInfo.InvariantCulture, "NOT (ISNULL({0}, '') LIKE ('%' + {1} + '%'))", new object[2]
				{
					fieldName,
					filterState.CreateParameter(args[0])
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "(NOT ({0} = {1})) OR ({0} IS NULL)", new object[2]
			{
				fieldName,
				filterState.CreateParameter(args[0])
			});
		}
	}

	private class FieldContainOperator : FieldOperator
	{
		public FieldContainOperator()
			: base(Filter.FieldOperationType.Contain, 2, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			if (filterFieldDataType == typeof(string))
			{
				if (string.IsNullOrEmpty(args[0].ToString()))
				{
					return string.Format(CultureInfo.InvariantCulture, "ISNULL({0}, '') = ''", new object[1] { fieldName });
				}
				return string.Format(CultureInfo.InvariantCulture, "ISNULL({0}, '') LIKE ('%' + {1} + '%')", new object[2]
				{
					fieldName,
					filterState.CreateParameter(args[0])
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} = {1}", new object[2]
			{
				fieldName,
				filterState.CreateParameter(args[0])
			});
		}
	}

	private class FieldIsNotNullOperator : FieldOperator
	{
		public FieldIsNotNullOperator()
			: base(Filter.FieldOperationType.IsNotNull, 1, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} IS NOT NULL", new object[1] { fieldName });
		}
	}

	private class FieldIsNullOperator : FieldOperator
	{
		public FieldIsNullOperator()
			: base(Filter.FieldOperationType.IsNull, 1, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} IS NULL", new object[1] { fieldName });
		}
	}

	private class FieldNotWithinOperator : FieldOperator
	{
		public FieldNotWithinOperator()
			: base(Filter.FieldOperationType.NotWithin, 3, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			if (filterFieldDataType == typeof(DateTime))
			{
				return string.Format(CultureInfo.InvariantCulture, "NOT( DATEDIFF({3}, {1}, {0}) >= 0 AND DATEDIFF({3}, {0}, {2}) >= 0) OR ({0} IS NULL)", fieldName, filterState.CreateParameter(args[0]), filterState.CreateParameter(args[1]), filterState.DateDiffPrecision);
			}
			return string.Format(CultureInfo.InvariantCulture, "NOT ({1} <= {0} AND {0} <= {2}) OR ({0} IS NULL)", new object[3]
			{
				fieldName,
				filterState.CreateParameter(args[0]),
				filterState.CreateParameter(args[1])
			});
		}
	}

	private class FieldWithinOperator : FieldOperator
	{
		public FieldWithinOperator()
			: base(Filter.FieldOperationType.Within, 3, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			if (filterFieldDataType == typeof(DateTime))
			{
				return string.Format(CultureInfo.InvariantCulture, "DATEDIFF({3}, {1}, {0}) >= 0 AND DATEDIFF({3}, {0}, {2}) >= 0", fieldName, filterState.CreateParameter(args[0]), filterState.CreateParameter(args[1]), filterState.DateDiffPrecision);
			}
			return string.Format(CultureInfo.InvariantCulture, "{1} <= {0} AND {0} <= {2}", new object[3]
			{
				fieldName,
				filterState.CreateParameter(args[0]),
				filterState.CreateParameter(args[1])
			});
		}
	}

	private class FieldNotLikeOperator : FieldOperator
	{
		public FieldNotLikeOperator()
			: base(Filter.FieldOperationType.NotLike, 2, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			if (filterFieldDataType == typeof(string))
			{
				return string.Format(CultureInfo.InvariantCulture, "NOT (ISNULL({0}, '') LIKE {1})", new object[2]
				{
					fieldName,
					filterState.CreateParameter(args[0])
				});
			}
			throw new InvalidOperationException();
		}
	}

	private class FieldLikeOperator : FieldOperator
	{
		public FieldLikeOperator()
			: base(Filter.FieldOperationType.Like, 2, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			if (filterFieldDataType == typeof(string))
			{
				return string.Format(CultureInfo.InvariantCulture, "ISNULL({0}, '') LIKE {1}", new object[2]
				{
					fieldName,
					filterState.CreateParameter(args[0])
				});
			}
			throw new InvalidOperationException();
		}
	}

	private class FieldLessThanEqualOperator : FieldOperator
	{
		public FieldLessThanEqualOperator()
			: base(Filter.FieldOperationType.LessThanEqual, 2, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			if (filterFieldDataType == typeof(string))
			{
				return string.Format(CultureInfo.InvariantCulture, "ISNULL({0}, '') <= {1}", new object[2]
				{
					fieldName,
					filterState.CreateParameter(args[0])
				});
			}
			if (filterFieldDataType == typeof(DateTime))
			{
				return string.Format(CultureInfo.InvariantCulture, "DATEDIFF({2}, {0}, {1}) >= 0", new object[3]
				{
					fieldName,
					filterState.CreateParameter(args[0]),
					filterState.DateDiffPrecision
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} <= {1}", new object[2]
			{
				fieldName,
				filterState.CreateParameter(args[0])
			});
		}
	}

	private class FieldGreaterThanEqualOperator : FieldOperator
	{
		public FieldGreaterThanEqualOperator()
			: base(Filter.FieldOperationType.GreaterThanEqual, 2, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			if (filterFieldDataType == typeof(string))
			{
				return string.Format(CultureInfo.InvariantCulture, "ISNULL({0}, '') >= {1}", new object[2]
				{
					fieldName,
					filterState.CreateParameter(args[0])
				});
			}
			if (filterFieldDataType == typeof(DateTime))
			{
				return string.Format(CultureInfo.InvariantCulture, "DATEDIFF({2}, {0}, {1}) <= 0", new object[3]
				{
					fieldName,
					filterState.CreateParameter(args[0]),
					filterState.DateDiffPrecision
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} >= {1}", new object[2]
			{
				fieldName,
				filterState.CreateParameter(args[0])
			});
		}
	}

	private class FieldLessThanOperator : FieldOperator
	{
		public FieldLessThanOperator()
			: base(Filter.FieldOperationType.LessThan, 2, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			if (filterFieldDataType == typeof(string))
			{
				return string.Format(CultureInfo.InvariantCulture, "ISNULL({0}, '') < {1}", new object[2]
				{
					fieldName,
					filterState.CreateParameter(args[0])
				});
			}
			if (filterFieldDataType == typeof(DateTime))
			{
				return string.Format(CultureInfo.InvariantCulture, "DATEDIFF({2}, {0}, {1}) > 0", new object[3]
				{
					fieldName,
					filterState.CreateParameter(args[0]),
					filterState.DateDiffPrecision
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} < {1}", new object[2]
			{
				fieldName,
				filterState.CreateParameter(args[0])
			});
		}
	}

	private class FieldGreaterThanOperator : FieldOperator
	{
		public FieldGreaterThanOperator()
			: base(Filter.FieldOperationType.GreaterThan, 2, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			if (filterFieldDataType == typeof(string))
			{
				return string.Format(CultureInfo.InvariantCulture, "ISNULL({0}, '') > {1}", new object[2]
				{
					fieldName,
					filterState.CreateParameter(args[0])
				});
			}
			if (filterFieldDataType == typeof(DateTime))
			{
				return string.Format(CultureInfo.InvariantCulture, "DATEDIFF({2}, {0}, {1}) < 0", new object[3]
				{
					fieldName,
					filterState.CreateParameter(args[0]),
					filterState.DateDiffPrecision
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} > {1}", new object[2]
			{
				fieldName,
				filterState.CreateParameter(args[0])
			});
		}
	}

	private class FieldEqualOperator : FieldOperator
	{
		public FieldEqualOperator()
			: base(Filter.FieldOperationType.Equal, 2, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			if (args[0] is DBNull)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0} IS NULL", new object[1] { fieldName });
			}
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			int defaultBitValue = 0;
			if (filterFieldDataType == typeof(string))
			{
				return string.Format(CultureInfo.InvariantCulture, "ISNULL({0}, '') = {1}", new object[2]
				{
					fieldName,
					filterState.CreateParameter(args[0])
				});
			}
			if (filterFieldDataType == typeof(DateTime))
			{
				return string.Format(CultureInfo.InvariantCulture, "DATEDIFF({2}, {0}, {1}) = 0", new object[3]
				{
					fieldName,
					filterState.CreateParameter(args[0]),
					filterState.DateDiffPrecision
				});
			}
			if (filterFieldDataType == typeof(int) && FieldOperator.HasDefaultBooleanValue(fieldOp.Field, out defaultBitValue))
			{
				return string.Format(CultureInfo.InvariantCulture, "ISNULL({0}, {1}) = {2}", new object[3]
				{
					fieldName,
					defaultBitValue,
					filterState.CreateParameter(args[0])
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} = {1}", new object[2]
			{
				fieldName,
				filterState.CreateParameter(args[0])
			});
		}
	}

	private class FieldNotEqualOperator : FieldOperator
	{
		public FieldNotEqualOperator()
			: base(Filter.FieldOperationType.NotEqual, 2, multiValMultiQuery: true)
		{
		}

		public override string CreateFilter(QueryState filterState, Filter.FieldOperator fieldOp, string fieldName, params object[] args)
		{
			if (args[0] is DBNull)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0} IS NOT NULL", new object[1] { fieldName });
			}
			Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldOp.Field);
			int defaultBitValue = 0;
			if (filterFieldDataType == typeof(string))
			{
				return string.Format(CultureInfo.InvariantCulture, "ISNULL({0},'') <> {1}", new object[2]
				{
					fieldName,
					filterState.CreateParameter(args[0])
				});
			}
			if (filterFieldDataType == typeof(DateTime))
			{
				return string.Format(CultureInfo.InvariantCulture, "(DATEDIFF({2},{0},{1}) <> 0) OR ({0} IS NULL)", new object[3]
				{
					fieldName,
					filterState.CreateParameter(args[0]),
					filterState.DateDiffPrecision
				});
			}
			if (filterFieldDataType == typeof(int) && FieldOperator.HasDefaultBooleanValue(fieldOp.Field, out defaultBitValue))
			{
				return string.Format(CultureInfo.InvariantCulture, "ISNULL({0},{1}) <> {2}", new object[3]
				{
					fieldName,
					defaultBitValue,
					filterState.CreateParameter(args[0])
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "({0} <> {1}) OR ({0} IS NULL)", new object[2]
			{
				fieldName,
				filterState.CreateParameter(args[0])
			});
		}
	}

	public sealed class QueryState : IDisposable
	{
		private const string ERROR_NULL_PARAMETER = "Parameter cannot be null.";

		internal static string InstrumentationTableName = "Instrumentation";

		private string _primaryTablePhysicalName;

		private string _primaryTableLogicalName;

		private string _primaryCustomFieldTablePhysicalName;

		private string _primaryCustomFieldTableLogicalName;

		private string _keysTableQueryName;

		private static List<string> _resourceTableList = InitResourceTableList();

		private static List<string> _projectTableList = InitProjectTableList();

		private bool _usesResourceTables;

		private bool _usesProjectTables;

		private Filter _filter;

		private ISet<string> _encodedClaims;

		private Guid _resUid;

		private Guid? _permUid;

		private string _entityUids;

		private DataSet _dataSet;

		private JoinClause[] _joins;

		private string[] _primaryTableKeyColumnNames;

		private string[] _primaryTableJoinsUsedColumnNames;

		private Dictionary<string, List<string>> _selectedColumnsPerQueryTableSet;

		private Dictionary<string, List<Filter.FieldBase>> _orderByColumnsPerQueryTableSet;

		private List<string> _returnedLogicalTableNames;

		private List<Guid> _usedCustomFieldList;

		private Dictionary<string, string> _tableNamesMap;

		private List<string> _filteredFields;

		private bool _enforceTypedDataSetConstraints = true;

		private bool _filterByRBS;

		private int _paramNum;

		private int _tableNum;

		private int _tableAliasNum;

		private SqlCommand _sqlCommand;

		private QueryFactory _queryFactory;

		private ISqlBatchRequest _sqlBatchReq;

		private bool _useHighPrecisionDates;

		private bool _instrumentQuery;

		private DataStoreEnum? _underlyingStore;

		private Dictionary<Guid, string> _usedFilterCriteriaCustomFieldTableNames = new Dictionary<Guid, string>();

		private bool _disposed;

		private string _disposedMessage;

		public bool EnforceTypedDataSetConstraints
		{
			get
			{
				return _enforceTypedDataSetConstraints;
			}
			set
			{
				_enforceTypedDataSetConstraints = value;
			}
		}

		public bool FilterByRBS
		{
			get
			{
				return _filterByRBS;
			}
			set
			{
				_filterByRBS = value;
			}
		}

		public Func<string, string, Type> FnGetTypeForField { get; set; }

		public string DateDiffPrecision
		{
			get
			{
				if (!_useHighPrecisionDates)
				{
					return "d";
				}
				return DateDiffHighPrecision;
			}
		}

		internal bool InstrumentQuery => _instrumentQuery;

		public BatchResultForQuery<DataSet> BatchResults { get; set; }

		public DataSet DataSet
		{
			get
			{
				if (BatchRequest != null && !BatchRequest.IsBatchPending)
				{
					_dataSet = BatchResults.DataSet;
				}
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _dataSet;
			}
		}

		public Filter Filter
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _filter;
			}
		}

		public Dictionary<string, List<string>> SelectedColumnsPerQueryTableSet
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _selectedColumnsPerQueryTableSet;
			}
		}

		public List<Guid> UsedCustomFieldList
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _usedCustomFieldList;
			}
		}

		public Dictionary<Guid, string> UsedFilterCriteriaCustomFieldTableNames
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _usedFilterCriteriaCustomFieldTableNames;
			}
		}

		public Dictionary<string, List<Filter.FieldBase>> OrderByColumnsPerQueryTableSet
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _orderByColumnsPerQueryTableSet;
			}
		}

		public ISet<string> EncodedClaims
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _encodedClaims;
			}
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				_encodedClaims = value;
			}
		}

		public Guid ResUid
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _resUid;
			}
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				_resUid = value;
			}
		}

		public Guid? PermUid
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _permUid;
			}
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				_permUid = value;
			}
		}

		public string EntityUids
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _entityUids;
			}
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				_entityUids = value?.Trim();
			}
		}

		public bool UseEntityUids
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _entityUids != null;
			}
		}

		public string[] PrimaryTableKeyColumnNames
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _primaryTableKeyColumnNames;
			}
		}

		public string[] PrimaryTableJoinsUsedColumnNames
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _primaryTableJoinsUsedColumnNames;
			}
		}

		public SqlCommand Command
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _sqlCommand;
			}
		}

		internal ISqlBatchRequest BatchRequest
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _sqlBatchReq;
			}
		}

		public QueryFactory Factory
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _queryFactory;
			}
		}

		public string PrimaryTablePhysicalName
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _primaryTablePhysicalName;
			}
		}

		public string PrimaryTableLogicalName
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _primaryTableLogicalName;
			}
		}

		public string PrimaryCustomFieldTablePhysicalName
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _primaryCustomFieldTablePhysicalName;
			}
		}

		public string PrimaryCustomFieldLogicalTableName
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _primaryCustomFieldTableLogicalName;
			}
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				_primaryCustomFieldTableLogicalName = value;
				_primaryCustomFieldTablePhysicalName = GetPhysicalTableName(value);
			}
		}

		public string[] ReturnedLogicalTableNames
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _returnedLogicalTableNames.ToArray();
			}
		}

		public string KeysTableName
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _keysTableQueryName;
			}
		}

		public JoinClause[] Joins
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _joins;
			}
		}

		public DataStoreEnum? UnderlyingStore
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _underlyingStore;
			}
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				_underlyingStore = value;
			}
		}

		public bool UsesResourceTables
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _usesResourceTables;
			}
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				_usesResourceTables = value;
			}
		}

		public bool UsesProjectTables
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				return _usesProjectTables;
			}
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
				_usesProjectTables = value;
			}
		}

		public bool GenerateTimeStampsInKeysQuery
		{
			get
			{
				if (InstrumentQuery)
				{
					return PermUid.HasValue;
				}
				return false;
			}
		}

		public QueryState(DataStoreEnum store, DataSet typedDataSet, Filter filter, string primaryCustomFieldTableLogicalName, Dictionary<string, string> tableNamesMap, JoinClause[] joins, ISet<string> encodedClaims, Guid resUid, IProjectServerSqlSessionProvider sessionProvider, bool filterByRBS = false, string keysTableName = "", ISqlBatchRequest batchReq = null, bool useHighPrecisionDates = true, bool instrumentQuery = false)
		{
			if (typedDataSet == null)
			{
				throw new ArgumentException("Parameter cannot be null.", "typedDataSet");
			}
			if (filter == null)
			{
				throw new ArgumentException("Parameter cannot be null.", "filter");
			}
			_dataSet = typedDataSet;
			_tableNamesMap = tableNamesMap;
			_filter = filter.Clone();
			_primaryTableLogicalName = filter.FilterTableName;
			_primaryTablePhysicalName = GetPhysicalTableName(filter.FilterTableName);
			_primaryCustomFieldTableLogicalName = primaryCustomFieldTableLogicalName;
			_primaryCustomFieldTablePhysicalName = GetPhysicalTableName(primaryCustomFieldTableLogicalName);
			_encodedClaims = encodedClaims;
			_resUid = resUid;
			_joins = joins;
			_filterByRBS = filterByRBS;
			_keysTableQueryName = keysTableName;
			_sqlCommand = new SqlCommand();
			_queryFactory = QueryFactory.GetInstance(store, sessionProvider, this);
			InitializeAndValidateState();
			_sqlBatchReq = batchReq;
			_useHighPrecisionDates = useHighPrecisionDates;
			_instrumentQuery = instrumentQuery;
			if (InstrumentQuery)
			{
				_returnedLogicalTableNames.Add(InstrumentationTableName);
			}
			if (UsesProjectTables && UsesResourceTables)
			{
				throw new ArgumentException("FilterTableName cannot be both Project and Resource table.", "filter");
			}
		}

		private static List<string> InitResourceTableList()
		{
			List<string> list = new List<string>();
			list.Add("Resources");
			list.Add("ResourceCustomFields");
			list.Add("MSP_RESOURCES");
			list.Add("MSP_RES_CUSTOM_FIELD_VALUES");
			return list;
		}

		private static List<string> InitProjectTableList()
		{
			List<string> list = new List<string>();
			list = new List<string>();
			list.Add("ProjectSummaries");
			list.Add("ProjectSummaryCustomFields");
			list.Add("Task");
			list.Add("TaskCustomFields");
			list.Add("Assignment");
			list.Add("AssignmentCustomFields");
			list.Add("ProjectResource");
			list.Add("ProjectResourceCustomFields");
			list.Add("ProjectSummaryKeys");
			list.Add("PlanResources");
			list.Add("PlanAssignmentCustomFields");
			list.Add("MSP_PROJECTS");
			list.Add("MSP_PROJ_CUSTOM_FIELD_VALUES");
			list.Add("MSP_PROJECT_RESOURCES");
			list.Add("MSP_ASSIGNMENTS");
			list.Add("MSP_TASKS");
			return list;
		}

		public void AddUsedFilterCriteriaCustomFieldTableName(Guid key, string tableName)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
			_usedFilterCriteriaCustomFieldTableNames[key] = tableName;
		}

		public bool GetUsedFilterCriteriaCustomFieldTableName(Guid key, out string tableName)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
			return _usedFilterCriteriaCustomFieldTableNames.TryGetValue(key, out tableName);
		}

		public static bool IsTableSecuredByResource(string physicalTableName)
		{
			return _resourceTableList.Contains(physicalTableName);
		}

		public static bool IsTableSecuredByProject(string physicalTableName)
		{
			return _projectTableList.Contains(physicalTableName);
		}

		internal string GetTableVariableName()
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
			return string.Format(CultureInfo.InvariantCulture, "@T{0}", new object[1] { _tableNum++ });
		}

		internal string GetLocalTempTableName()
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
			return string.Format(CultureInfo.InvariantCulture, "#T{0}", new object[1] { _tableNum++ });
		}

		public string GetTableNameAlias()
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
			return string.Format(CultureInfo.InvariantCulture, "TABLEALIAS_{0}", new object[1] { _tableAliasNum++ });
		}

		public string GetParamName()
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
			return string.Format(CultureInfo.InvariantCulture, "@P{0}", new object[1] { _paramNum++ });
		}

		public string CreateUniqueGuidArrayParameter(ISet<Guid> values, string typeSchemaName)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
			string tableVariableName = GetTableVariableName();
			IEnumerable<SqlDataRecord> parameterValue = DAL.SubDal.IEnumerableToSqlDataRecords(values, new SqlMetaData("Item", SqlDbType.UniqueIdentifier));
			_sqlCommand.Parameters.Add(PSDatabaseUtility.CreateSqlTableParameter(tableVariableName, parameterValue, typeSchemaName + ".UniqueGuidArray"));
			return tableVariableName;
		}

		public string CreateParameter(object value)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
			string paramName = GetParamName();
			_sqlCommand.Parameters.Add(new SqlParameter(paramName, value));
			return paramName;
		}

		public void SetNamedParameterValue(string name, object value)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
			int num = _sqlCommand.Parameters.IndexOf(name);
			if (num < 0)
			{
				_sqlCommand.Parameters.Add(new SqlParameter(name, value));
			}
			else
			{
				_sqlCommand.Parameters[num].Value = value;
			}
		}

		private void InitializeAndValidateState()
		{
			if (_primaryTableLogicalName == null)
			{
				throw new ArgumentException("Parameter cannot be null.", "_primaryTableLogicalName");
			}
			if (_filter.Fields == null || _filter.Fields.Count < 1)
			{
				throw new ArgumentException("Filter must have at least one requested column.");
			}
			_selectedColumnsPerQueryTableSet = new Dictionary<string, List<string>>();
			_orderByColumnsPerQueryTableSet = new Dictionary<string, List<Filter.FieldBase>>();
			_returnedLogicalTableNames = new List<string>();
			_filteredFields = new List<string>();
			_usedCustomFieldList = new List<Guid>();
			_usesProjectTables = false;
			_usesResourceTables = false;
			HashSet<string> fieldHashes = new HashSet<string>();
			foreach (Filter.FieldBase field in _filter.Fields)
			{
				DetermineLogicalAndPhysicalTableNamesForField(field, out var logicalTableName, out var physicalTableName);
				DetermineKnownTablesUsage(physicalTableName);
				if (field is Filter.Field)
				{
					InitializeAndValidateFilterField((Filter.Field)field, logicalTableName, physicalTableName);
				}
				else if (field is Filter.CustomField)
				{
					InitializeAndValidateFilterCustomField((Filter.CustomField)field, logicalTableName, physicalTableName);
				}
				CheckForDuplicateFields(fieldHashes, field);
			}
			ValidateFilterFields(_filter.Criteria);
			InitializeKeyAndJoinColumns();
			InitializeOrderByColumns();
		}

		private void DetermineLogicalAndPhysicalTableNamesForField(Filter.FieldBase field, out string logicalTableName, out string physicalTableName)
		{
			logicalTableName = string.Empty;
			physicalTableName = string.Empty;
			if (!string.IsNullOrEmpty(field.TableName))
			{
				logicalTableName = field.TableName;
			}
			else if (field is Filter.Field)
			{
				logicalTableName = _primaryTableLogicalName;
			}
			else if (field is Filter.CustomField)
			{
				logicalTableName = _primaryCustomFieldTablePhysicalName;
			}
			physicalTableName = GetPhysicalTableName(logicalTableName);
		}

		private void DetermineKnownTablesUsage(string physicalTableName)
		{
			if (!_usesResourceTables && IsTableSecuredByResource(physicalTableName))
			{
				_usesResourceTables = true;
			}
			if (!_usesProjectTables && IsTableSecuredByProject(physicalTableName))
			{
				_usesProjectTables = true;
			}
		}

		private static void CheckForDuplicateFields(HashSet<string> fieldHashes, Filter.FieldBase field)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { field.TableName, field.FieldName });
			if (fieldHashes.Contains(text))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Duplicate filter field: {0}.", new object[1] { text }));
			}
			fieldHashes.Add(text);
		}

		private void InitializeAndValidateFilterField(Filter.Field field, string logicalTableName, string physicalTableName)
		{
			if (!_dataSet.Tables.Contains(logicalTableName))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The {0} table does not exist in the DataSet.", new object[1] { logicalTableName }));
			}
			DataTable dataTable = _dataSet.Tables[logicalTableName];
			if (!dataTable.Columns.Contains(field.FieldName))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The {0} field does not exist in the {1} table.", new object[2] { field.FieldName, logicalTableName }));
			}
			DataColumn dataColumn = dataTable.Columns[field.FieldName];
			List<string> value = null;
			if (!_selectedColumnsPerQueryTableSet.TryGetValue(physicalTableName, out value))
			{
				value = new List<string>();
				for (int i = 0; i < dataTable.PrimaryKey.Length; i++)
				{
					DataColumn dataColumn2 = dataTable.PrimaryKey[i];
					value.Add(dataColumn2.ColumnName);
				}
				for (int j = 0; j < dataTable.ParentRelations.Count; j++)
				{
					for (int k = 0; k < dataTable.ParentRelations[j].ParentKeyConstraint.Columns.Length; k++)
					{
						DataColumn dataColumn3 = dataTable.ParentRelations[j].ParentKeyConstraint.Columns[k];
						if (!value.Contains(dataColumn3.ColumnName))
						{
							value.Add(dataColumn3.ColumnName);
						}
					}
					for (int k = 0; k < dataTable.ParentRelations[j].ChildKeyConstraint.Columns.Length; k++)
					{
						DataColumn dataColumn4 = dataTable.ParentRelations[j].ChildKeyConstraint.Columns[k];
						if (!value.Contains(dataColumn4.ColumnName))
						{
							value.Add(dataColumn4.ColumnName);
						}
					}
				}
				for (int l = 0; l < dataTable.ChildRelations.Count; l++)
				{
					for (int m = 0; m < dataTable.ChildRelations[l].ParentKeyConstraint.Columns.Length; m++)
					{
						DataColumn dataColumn5 = dataTable.ChildRelations[l].ParentKeyConstraint.Columns[m];
						if (!value.Contains(dataColumn5.ColumnName))
						{
							value.Add(dataColumn5.ColumnName);
						}
					}
					for (int m = 0; m < dataTable.ChildRelations[l].ChildKeyConstraint.Columns.Length; m++)
					{
						DataColumn dataColumn6 = dataTable.ChildRelations[l].ChildKeyConstraint.Columns[m];
						if (!value.Contains(dataColumn6.ColumnName))
						{
							value.Add(dataColumn6.ColumnName);
						}
					}
				}
				if (!value.Contains(dataColumn.ColumnName))
				{
					value.Add(dataColumn.ColumnName);
				}
				_returnedLogicalTableNames.Add(logicalTableName);
				_selectedColumnsPerQueryTableSet.Add(physicalTableName, value);
			}
			else if (!value.Contains(dataColumn.ColumnName))
			{
				value.Add(dataColumn.ColumnName);
			}
			field.TableName = logicalTableName;
		}

		private void InitializeAndValidateFilterCustomField(Filter.CustomField customField, string logicalTableName, string physicalTableName)
		{
			if (!_selectedColumnsPerQueryTableSet.ContainsKey(physicalTableName))
			{
				List<string> list = new List<string>();
				foreach (DataColumn column in _dataSet.Tables[logicalTableName].Columns)
				{
					list.Add(column.ColumnName);
				}
				_returnedLogicalTableNames.Add(logicalTableName);
				_selectedColumnsPerQueryTableSet.Add(physicalTableName, list);
			}
			Guid item = new Guid(customField.FieldName);
			if (!_usedCustomFieldList.Contains(item))
			{
				_usedCustomFieldList.Add(item);
			}
			customField.TableName = physicalTableName;
		}

		private void ValidateFilterFields(Filter.IOperator op)
		{
			if (op is Filter.FieldOperator fieldop)
			{
				ValidateFilterFields(fieldop);
			}
			else if (op is Filter.LogicalOperator logop)
			{
				ValidateFilterFields(logop);
			}
		}

		private void ValidateFilterFields(Filter.LogicalOperator logop)
		{
			foreach (Filter.IOperator operand in logop.Operands)
			{
				ValidateFilterFields(operand);
			}
		}

		private void ValidateFilterFields(Filter.FieldOperator fieldop)
		{
			string empty = string.Empty;
			Filter.FieldBase field = fieldop.Field;
			if (field is Filter.Field)
			{
				empty = _primaryTableLogicalName;
			}
			else
			{
				if (string.IsNullOrEmpty(_primaryCustomFieldTablePhysicalName))
				{
					throw new ArgumentException("Must supply a primary custom field table if supplying custom fields.");
				}
				empty = _primaryCustomFieldTableLogicalName;
			}
			if (!string.IsNullOrEmpty(field.TableName) && field.TableName != empty)
			{
				if (KillSwitch.CSOMWorkflowImprovementsKillSwitch_IsActivated)
				{
					throw new ArgumentException("Filter fields must come from Primary table or primary custom field table.");
				}
				empty = field.TableName;
			}
			string physicalTableName = GetPhysicalTableName(empty);
			DetermineKnownTablesUsage(physicalTableName);
			if (field is Filter.Field)
			{
				if (!_dataSet.Tables.Contains(empty))
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The {0} table does not exist in the DataSet.", new object[1] { field.TableName }));
				}
				DataTable dataTable = _dataSet.Tables[empty];
				if (!dataTable.Columns.Contains(field.FieldName))
				{
					dataTable.Columns.Add(field.FieldName, typeof(object));
				}
				field.TableName = empty;
				if (!_filteredFields.Contains(field.FieldName))
				{
					_filteredFields.Add(field.FieldName);
				}
			}
			else
			{
				field.TableName = empty;
			}
		}

		public Type GetFilterFieldDataType(Filter.FieldBase fieldBase)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
			if (fieldBase == null)
			{
				throw new ArgumentException("Parameter cannot be null.", "fieldBase");
			}
			Filter.CustomField customField = fieldBase as Filter.CustomField;
			Filter.Field field = fieldBase as Filter.Field;
			if (field == null && customField == null)
			{
				throw new ArgumentException($"Field type '{field.GetType().Name}' is unsupported.");
			}
			string empty = string.Empty;
			empty = (string.IsNullOrEmpty(fieldBase.TableName) ? ((customField != null) ? _primaryCustomFieldTablePhysicalName : _primaryTableLogicalName) : fieldBase.TableName);
			if (customField != null)
			{
				DataTable dataTable = _dataSet.Tables[empty];
				DataColumn dataColumn = dataTable.Columns[customField.PropertyColumnName];
				return dataColumn.DataType;
			}
			if (FnGetTypeForField != null)
			{
				Type type = FnGetTypeForField(empty, field.FieldName);
				if (type != null)
				{
					return type;
				}
			}
			DataTable dataTable2 = _dataSet.Tables[empty];
			DataColumn dataColumn2 = dataTable2.Columns[field.FieldName];
			return dataColumn2.DataType;
		}

		public string GetPhysicalTableName(string logicalTableName)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "QueryState", _disposedMessage);
			if (string.IsNullOrEmpty(logicalTableName))
			{
				ULS.SendTraceTag(3551959u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "FilterDal: logical table is Empty, cannot get physical table name");
				return null;
			}
			if (_tableNamesMap == null)
			{
				ULS.SendTraceTag(3551960u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "FilterDal: TableNameMap is null, returning the logical table name as physical table name. Logical table name is: {0}", logicalTableName);
				return logicalTableName;
			}
			string value = null;
			if (!_tableNamesMap.TryGetValue(logicalTableName, out value))
			{
				ULS.SendTraceTag(3551961u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "FilterDal: Cannot find physical table name for logical table name, returning the logical table name as physical table name. Logical table name is: {0}", logicalTableName);
				value = logicalTableName;
			}
			ULS.SendTraceTag(3551962u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "FilterDal: Physical table name found. Logical table name is: {0}, Physical table name is: {1}", logicalTableName, value);
			return value;
		}

		private void InitializeKeyAndJoinColumns()
		{
			List<string> list = new List<string>();
			DataColumn[] primaryKey = _dataSet.Tables[_primaryTableLogicalName].PrimaryKey;
			foreach (DataColumn dataColumn in primaryKey)
			{
				list.Add(dataColumn.ColumnName);
			}
			_primaryTableKeyColumnNames = list.ToArray();
			List<string> list2 = new List<string>();
			if (_joins != null)
			{
				JoinClause[] joins = _joins;
				foreach (JoinClause joinClause in joins)
				{
					JoinFilter[] joinFilters = joinClause.JoinFilters;
					foreach (JoinFilter joinFilter in joinFilters)
					{
						if (joinFilter.Table.ObjectName == _primaryTableLogicalName && !list.Contains(joinFilter.TableColumnName) && !list2.Contains(joinFilter.TableColumnName))
						{
							list2.Add(joinFilter.TableColumnName);
						}
						if (joinFilter.ReferencedTable.ObjectName == _primaryTableLogicalName && !list.Contains(joinFilter.ReferencedTableColumnName) && !list2.Contains(joinFilter.ReferencedTableColumnName))
						{
							list2.Add(joinFilter.ReferencedTableColumnName);
						}
					}
				}
			}
			_primaryTableJoinsUsedColumnNames = list2.ToArray();
		}

		private void InitializeOrderByColumns()
		{
			if (_filter.OrderBy.Count > 0)
			{
				foreach (Filter.FieldBase item in _filter.OrderBy)
				{
					string physicalTableName = GetPhysicalTableName(item.TableName);
					if (!_orderByColumnsPerQueryTableSet.TryGetValue(physicalTableName, out var value))
					{
						value = new List<Filter.FieldBase>();
						_orderByColumnsPerQueryTableSet.Add(physicalTableName, value);
					}
					value.Add(item);
				}
				return;
			}
			if (_filter.DefaultOrderField != null)
			{
				string physicalTableName2 = GetPhysicalTableName(_filter.DefaultOrderField.TableName);
				_orderByColumnsPerQueryTableSet.Add(physicalTableName2, new List<Filter.FieldBase>());
				_orderByColumnsPerQueryTableSet[physicalTableName2].Add(_filter.DefaultOrderField);
			}
		}

		private bool TryGetSqlTypeDeclarationForColumn(DataColumn column, out string sqlType)
		{
			if (column.DataType == typeof(int))
			{
				sqlType = "INT";
				return true;
			}
			if (column.DataType == typeof(Guid))
			{
				sqlType = "UNIQUEIDENTIFIER";
				return true;
			}
			sqlType = string.Empty;
			return false;
		}

		private bool TryGetPrimaryTableColumnSqlType(string columnName, out string sqlType)
		{
			if (!string.IsNullOrEmpty(_primaryTableLogicalName) && _dataSet != null && _dataSet.Tables.Contains(_primaryTableLogicalName))
			{
				DataTable dataTable = _dataSet.Tables[_primaryTableLogicalName];
				if (dataTable.Columns.Contains(columnName))
				{
					DataColumn column = dataTable.Columns[columnName];
					if (TryGetSqlTypeDeclarationForColumn(column, out sqlType))
					{
						return true;
					}
				}
			}
			sqlType = string.Empty;
			return false;
		}

		internal string GetColumnDefinitionsForKeysTempTable(Dictionary<string, QueryColumn> cols)
		{
			string sqlType;
			return string.Join(",", from col in cols.Values.OfType<QueryColumn>()
				select TryGetPrimaryTableColumnSqlType(col.ColumnName, out sqlType) ? string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { col.ColumnName, sqlType }) : string.Format(CultureInfo.InvariantCulture, "{0} UNIQUEIDENTIFIER", new object[1] { col.ColumnName }));
		}

		private void Dispose(bool disposing)
		{
			if (!_disposed)
			{
				if (disposing && _sqlCommand != null)
				{
					_sqlCommand.Dispose();
					_sqlCommand = null;
				}
				_disposed = true;
				_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
				{
					new StackTrace(),
					Thread.CurrentThread.ManagedThreadId
				});
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}

	public class CustomFieldsQueryState
	{
		public DataTable ToPopulate { get; private set; }

		public SelectQuery Query { get; private set; }

		public IEnumerable<Guid> ProjectUids { get; private set; }

		public IEnumerable<Guid> EntityUids { get; private set; }

		public IEnumerable<Guid> MdPropUids { get; private set; }

		public DataStoreEnum Store { get; private set; }

		public string KeyColumnName { get; private set; }

		public string KeyTableName { get; private set; }

		public bool HasProjectUid { get; private set; }

		public bool IsKeyColumnProjectUid => string.Equals(KeyColumnName, "PROJ_UID", StringComparison.OrdinalIgnoreCase);

		public bool CustomFieldFilterWithProjectUids
		{
			get
			{
				if (!IsKeyColumnProjectUid)
				{
					return HasProjectUid;
				}
				return false;
			}
		}

		public CustomFieldsQueryState(DataTable toPopulate, SelectQuery query, IEnumerable<Guid> projectUids, IEnumerable<Guid> entityUids, IEnumerable<Guid> mdPropUids, DataStoreEnum store, string keyColumnName, string keyTableName, bool hasProjectUid)
		{
			ToPopulate = toPopulate;
			Query = query;
			ProjectUids = projectUids.Distinct().ToArray();
			EntityUids = entityUids;
			MdPropUids = mdPropUids;
			Store = store;
			KeyColumnName = keyColumnName;
			KeyTableName = keyTableName;
			HasProjectUid = hasProjectUid;
			if (HasProjectUid && !IsKeyColumnProjectUid && ProjectUids.Count() <= 0)
			{
				throw new InvalidOperationException("ProjectUids shouldn't be empty when hasProjectUid is true and key column is not project uid.");
			}
		}
	}

	public enum JoinType
	{
		Inner,
		LeftOuter,
		RightOuter
	}

	public enum ComparisonType
	{
		LessThan,
		Equals,
		GreaterThan
	}

	public class QueryColumn
	{
		private string _columnName;

		private string _columnExpression;

		private string _columnDefinition;

		private string _columnReference;

		private SqlObjectReference _parent;

		private SqlObjectReference[] _parentDependencies;

		public string ColumnName => _columnName;

		public string ColumnExpression => _columnExpression;

		public string ColumnDefinition => _columnDefinition;

		public string ColumnReference => _columnReference;

		public SqlObjectReference Parent => _parent;

		public SqlObjectReference[] ParentDependencies => _parentDependencies;

		public static QueryColumn MakeMappedJoinedColumn(string columnName, string mappedColumnName, SqlObjectReference table)
		{
			return new QueryColumn(columnName, string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
			{
				table.Alias,
				(mappedColumnName != null) ? mappedColumnName : columnName
			}), table);
		}

		public QueryColumn(string columnName, string columnExpression, params SqlObjectReference[] dependencies)
		{
			if (string.IsNullOrEmpty(columnName))
			{
				throw new ArgumentException("Parameter must be specified.", "columnName");
			}
			if (string.IsNullOrEmpty(columnExpression))
			{
				throw new ArgumentException("Parameter must be specified.", "columnExpression");
			}
			_columnName = columnName;
			_columnExpression = columnExpression;
			_parentDependencies = dependencies;
			Init();
		}

		public QueryColumn(string columnName, SqlObjectReference parent)
		{
			if (string.IsNullOrEmpty(columnName))
			{
				throw new ArgumentException("Parameter must be specified.", "columnName");
			}
			_columnName = columnName;
			_parent = parent;
			Init();
		}

		public QueryColumn(string columnName)
		{
			if (string.IsNullOrEmpty(columnName))
			{
				throw new ArgumentException("Parameter must be specified.", "columnName");
			}
			_columnName = columnName;
			Init();
		}

		public static void AddTo(Dictionary<string, QueryColumn> dictionary, QueryColumn column)
		{
			if (dictionary == null)
			{
				throw new ArgumentException("Parameter cannot be null.", "dictionary");
			}
			if (column == null)
			{
				throw new ArgumentException("Parameter cannot be null.", "column");
			}
			dictionary.Add(column.ColumnName, column);
		}

		public static void Update(Dictionary<string, QueryColumn> dictionary, QueryColumn column)
		{
			if (dictionary == null)
			{
				throw new ArgumentException("Parameter cannot be null.", "dictionary");
			}
			if (column == null)
			{
				throw new ArgumentException("Parameter cannot be null.", "column");
			}
			if (!dictionary.ContainsKey(column.ColumnName))
			{
				throw new ArgumentException("Column not present in Dictionary.", "column");
			}
			dictionary[column.ColumnName] = column;
		}

		private void Init()
		{
			if (_parent != null)
			{
				_columnExpression = string.Empty;
				_columnDefinition = SelectQuery.GenerateReferenceExpressionText(_parent.ReferenceName, _columnName);
				_columnReference = SelectQuery.GenerateReferenceExpressionText(_parent.ReferenceName, _columnName);
				_parentDependencies = new SqlObjectReference[1] { _parent };
			}
			else if (!string.IsNullOrEmpty(_columnExpression))
			{
				_columnDefinition = string.Format(CultureInfo.InvariantCulture, "{0} AS {1}", new object[2] { _columnExpression, _columnName });
				_columnReference = _columnExpression;
				_parent = null;
			}
			else
			{
				_columnExpression = string.Empty;
				_columnDefinition = _columnName;
				_columnReference = _columnName;
				_parent = null;
				_parentDependencies = new SqlObjectReference[0];
			}
		}
	}

	public class OrderByColumn
	{
		public QueryColumn Column { get; private set; }

		public Filter.SortOrderTypeEnum SortOrder { get; private set; }

		public OrderByColumn(QueryColumn column, Filter.SortOrderTypeEnum sortOrder)
		{
			Column = column;
			SortOrder = sortOrder;
		}
	}

	public class JoinClause
	{
		private static Dictionary<JoinType, string> _JoinTypeNames = InitializeJoinTypeNames();

		private JoinType _joinType;

		private string _joinTypeName;

		private SqlObjectReference _table;

		private JoinFilter[] _joinFilters;

		private List<SqlObjectReference> _referencedTables;

		private bool _isRequired;

		public JoinType JoinType => _joinType;

		public string JoinTypeName
		{
			get
			{
				if (string.IsNullOrEmpty(_joinTypeName))
				{
					_joinTypeName = _JoinTypeNames[_joinType];
				}
				return _joinTypeName;
			}
		}

		public SqlObjectReference Table => _table;

		public JoinFilter[] JoinFilters => _joinFilters;

		public IEnumerable<SqlObjectReference> ReferencedTables => _referencedTables;

		public bool IsRequired => _isRequired;

		private static Dictionary<JoinType, string> InitializeJoinTypeNames()
		{
			Dictionary<JoinType, string> dictionary = new Dictionary<JoinType, string>();
			dictionary.Add(JoinType.Inner, "INNER");
			dictionary.Add(JoinType.LeftOuter, "LEFT");
			dictionary.Add(JoinType.RightOuter, "RIGHT");
			return dictionary;
		}

		public JoinClause(JoinType type, SqlObjectReference table, bool isRequired, params JoinFilter[] joinFilters)
		{
			Init(type, table, isRequired, joinFilters);
		}

		public JoinClause(JoinType type, SqlObjectReference table, string columnName, SqlObjectReference referencedTable)
		{
			Init(type, table, isRequired: true, new JoinFilter[1]
			{
				new JoinFilter(table, columnName, referencedTable)
			});
		}

		public JoinClause(JoinType type, SqlObjectReference table, string columnName, SqlObjectReference referencedTable, bool isRequired)
		{
			Init(type, table, isRequired, new JoinFilter[1]
			{
				new JoinFilter(table, columnName, referencedTable)
			});
		}

		public JoinClause(JoinType type, SqlObjectReference table, string joinedTableColumnName, SqlObjectReference referencedTable, string referencedTableColumnName)
		{
			Init(type, table, isRequired: true, new JoinFilter[1]
			{
				new JoinFilter(table, joinedTableColumnName, referencedTable, referencedTableColumnName)
			});
		}

		public JoinClause(JoinType type, SqlObjectReference table, string joinedTableColumnName, SqlObjectReference referencedTable, string referencedTableColumnName, bool isRequired)
		{
			Init(type, table, isRequired, new JoinFilter[1]
			{
				new JoinFilter(table, joinedTableColumnName, referencedTable, referencedTableColumnName)
			});
		}

		public JoinClause(JoinType type, SqlObjectReference table, SqlObjectReference referencedTable, string[] columnNames)
			: this(type, table, referencedTable, columnNames, isRequired: true)
		{
		}

		public JoinClause(JoinType type, SqlObjectReference table, SqlObjectReference referencedTable, string[] columnNames, bool isRequired)
		{
			JoinFilter[] array = new JoinFilter[columnNames.Length];
			for (int i = 0; i < columnNames.Length; i++)
			{
				array[i] = new JoinFilter(table, columnNames[i], referencedTable);
			}
			Init(type, table, isRequired, array);
		}

		private void Init(JoinType type, SqlObjectReference table, bool isRequired, JoinFilter[] joinFilters)
		{
			_joinType = type;
			_table = table;
			_isRequired = isRequired;
			_joinFilters = joinFilters;
			_referencedTables = DetermineReferencedTables(joinFilters);
		}

		public static void AddTo(Dictionary<string, JoinClause> dictionary, JoinClause join)
		{
			if (dictionary == null)
			{
				throw new ArgumentException("Parameter cannot be null.", "dictionary");
			}
			if (join == null)
			{
				throw new ArgumentException("Parameter cannot be null.", "join");
			}
			string key = ((join.Table != null) ? join.Table.ReferenceName : string.Empty);
			dictionary.Add(key, join);
		}

		private static List<SqlObjectReference> DetermineReferencedTables(JoinFilter[] joinFilters)
		{
			List<SqlObjectReference> list = new List<SqlObjectReference>();
			foreach (JoinFilter joinFilter in joinFilters)
			{
				if (joinFilter.ReferencedTable == null)
				{
					continue;
				}
				bool flag = true;
				foreach (SqlObjectReference item in list)
				{
					if (string.Equals(item.ReferenceName, joinFilter.ReferencedTable.ReferenceName))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list.Add(joinFilter.ReferencedTable);
				}
			}
			return list;
		}
	}

	public class JoinFilter
	{
		private SqlObjectReference _table;

		private string _tableColumnName;

		private ComparisonType _comparisonOperator;

		private SqlObjectReference _referencedTable;

		private string _referencedTableColumnName;

		public SqlObjectReference Table => _table;

		public string TableColumnName => _tableColumnName;

		public ComparisonType ComparisonOperator => _comparisonOperator;

		public SqlObjectReference ReferencedTable => _referencedTable;

		public string ReferencedTableColumnName => _referencedTableColumnName;

		public JoinFilter(SqlObjectReference table, string columnName, SqlObjectReference referencedTable)
			: this(table, columnName, ComparisonType.Equals, referencedTable, columnName)
		{
		}

		public JoinFilter(SqlObjectReference table, string tableColumnName, SqlObjectReference referencedTable, string referencedTableColumnName)
			: this(table, tableColumnName, ComparisonType.Equals, referencedTable, referencedTableColumnName)
		{
		}

		public JoinFilter(SqlObjectReference table, string tableColumnName, ComparisonType comparisonOperator, SqlObjectReference referencedTable, string referencedTableColumnName)
		{
			_table = table;
			_tableColumnName = tableColumnName;
			_comparisonOperator = comparisonOperator;
			_referencedTable = referencedTable;
			_referencedTableColumnName = referencedTableColumnName;
		}
	}

	internal class SqlObjectReference
	{
		public DataStoreEnum Store { get; private set; }

		public string ObjectName { get; private set; }

		public string Alias { get; private set; }

		public string ReferenceName { get; private set; }

		public string FullObjectName { get; private set; }

		public static SqlObjectReference GetInstance(DataStoreEnum store, string objectName, IProjectServerSqlSessionProvider sessionProvider, bool useNoLock = false)
		{
			return GetInstance(store, objectName, string.Empty, sessionProvider, useNoLock);
		}

		public static SqlObjectReference GetInstance(DataStoreEnum store, string objectName, string alias, IProjectServerSqlSessionProvider sessionProvider, bool useNoLock = false)
		{
			FilterDalDataStore.AdjustStoreIfNeeded(objectName, ref store, sessionProvider);
			string fullyQualifiedName = SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(store.GetSchemaName(sessionProvider), objectName, useNoLock);
			return GetInstance(store, objectName, fullyQualifiedName, alias, sessionProvider);
		}

		public static string EnsureObjectIsTVF(string objectName, IProjectServerSqlSessionProvider sessionProvider, bool skipSessionValidation = false)
		{
			if (sessionProvider == null && !skipSessionValidation)
			{
				throw new ArgumentNullException("sessionProvider", "IProjectServerSqlSessionProvider cannot be null when skipSessionValidation is set to false");
			}
			if (!skipSessionValidation && !IsPlaceholderTable(objectName))
			{
				objectName = SchemaQualifiedUtilities.ConvertObjectToTVFFormat(objectName);
			}
			return objectName;
		}

		public static SqlObjectReference GetSubQueryInstance(DataStoreEnum store, string subQuerySql, string alias, IProjectServerSqlSessionProvider sessionProvider)
		{
			if (!SchemaQualifiedUtilities.IsSchemaUsedInSql(store.GetSchemaName(sessionProvider), subQuerySql) && !TemporaryDatabaseUtilities.IsTempTable(subQuerySql) && !IsTableVariable(subQuerySql))
			{
				ULS.SendTraceTag(1677398u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Missing Schema: The subquery {0} is missing a schema qualification {1}", subQuerySql, SqlCommandMonitoredScope.GetStackTrace());
				SchemaQualifiedUtilities.OnCommandMissingSchema(subQuerySql);
			}
			return GetInstance(store, subQuerySql, subQuerySql, alias, null, skipSessionValidation: true);
		}

		private static bool IsTableVariable(string subQuerySql)
		{
			return subQuerySql.StartsWith("@");
		}

		private static bool IsPlaceholderTable(string objectName)
		{
			return objectName.EndsWith("placeholder", StringComparison.OrdinalIgnoreCase);
		}

		private static SqlObjectReference GetInstance(DataStoreEnum store, string objectName, string fullyQualifiedName, string alias, IProjectServerSqlSessionProvider sessionProvider, bool skipSessionValidation = false)
		{
			if (sessionProvider == null && !skipSessionValidation)
			{
				throw new ArgumentNullException("sessionProvider", "IProjectServerSqlSessionProvider cannot be null when skipSessionValidation is set to false");
			}
			if (objectName.Equals(fullyQualifiedName, StringComparison.Ordinal))
			{
				objectName = EnsureObjectIsTVF(objectName, sessionProvider, skipSessionValidation);
				fullyQualifiedName = objectName;
			}
			else
			{
				objectName = EnsureObjectIsTVF(objectName, sessionProvider, skipSessionValidation);
				fullyQualifiedName = EnsureObjectIsTVF(fullyQualifiedName, sessionProvider, skipSessionValidation);
			}
			SqlObjectReference sqlObjectReference = new SqlObjectReference(store, objectName, fullyQualifiedName);
			sqlObjectReference.InitializeAliasAndReference(alias);
			return sqlObjectReference;
		}

		private SqlObjectReference(DataStoreEnum store, string objectName, string fullyQualifiedName)
		{
			Store = store;
			ObjectName = objectName;
			FullObjectName = fullyQualifiedName;
		}

		private void InitializeAliasAndReference(string alias)
		{
			if (!string.IsNullOrEmpty(alias) && string.Compare(ObjectName, alias, StringComparison.OrdinalIgnoreCase) != 0)
			{
				Alias = alias;
				ReferenceName = alias;
			}
			else
			{
				Alias = string.Empty;
				ReferenceName = SchemaQualifiedUtilities.TrimEndingTVFFunctionCall(ObjectName);
			}
		}

		private void ReplaceObjectName(string objectName, string fullyQualifiedName)
		{
			ObjectName = objectName;
			FullObjectName = fullyQualifiedName;
			InitializeAliasAndReference(Alias);
		}

		public void ReplaceObjectName(string objectName, IProjectServerSqlSessionProvider sessionProvider)
		{
			ReplaceObjectName(objectName, SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(Store.GetSchemaName(sessionProvider), objectName));
		}

		public void ReplaceSubQuery(string subQuerySql)
		{
			ReplaceObjectName(subQuerySql, subQuerySql);
		}

		public SqlObjectReference Copy()
		{
			SqlObjectReference sqlObjectReference = new SqlObjectReference(Store, ObjectName, FullObjectName);
			sqlObjectReference.InitializeAliasAndReference(Alias);
			return sqlObjectReference;
		}
	}

	public class SelectQuery
	{
		protected string _queryName;

		protected Dictionary<string, QueryColumn> _baseColumns;

		protected Dictionary<string, QueryColumn> _columns;

		protected SqlObjectReference _mainTable;

		protected Dictionary<string, JoinClause> _baseJoins;

		protected Dictionary<string, JoinClause> _customJoins;

		protected StringBuilder _whereClauseBuffer;

		protected List<QueryColumn> _whereClauseReferencedColumns;

		protected List<OrderByColumn> _orderByColumns;

		protected bool _isDistinct;

		protected SelectQuery _unionQuery;

		protected bool _isCustomJoinFirst;

		public string QueryName
		{
			get
			{
				return _queryName;
			}
			set
			{
				_queryName = value;
			}
		}

		public Dictionary<string, QueryColumn> BaseColumns
		{
			get
			{
				return _baseColumns;
			}
			set
			{
				_baseColumns = value;
			}
		}

		public Dictionary<string, QueryColumn> Columns
		{
			get
			{
				return _columns;
			}
			set
			{
				_columns = value;
			}
		}

		public SqlObjectReference MainTable
		{
			get
			{
				return _mainTable;
			}
			set
			{
				_mainTable = value;
			}
		}

		public Dictionary<string, JoinClause> BaseJoins
		{
			get
			{
				return _baseJoins;
			}
			set
			{
				_baseJoins = value;
			}
		}

		public Dictionary<string, JoinClause> CustomJoins
		{
			get
			{
				return _customJoins;
			}
			set
			{
				_customJoins = value;
			}
		}

		public StringBuilder WhereClauseBuffer
		{
			get
			{
				return _whereClauseBuffer;
			}
			set
			{
				_whereClauseBuffer = value;
			}
		}

		public List<QueryColumn> WhereClauseReferencedColumns
		{
			get
			{
				return _whereClauseReferencedColumns;
			}
			set
			{
				_whereClauseReferencedColumns = value;
			}
		}

		public List<OrderByColumn> OrderByColumns
		{
			get
			{
				return _orderByColumns;
			}
			set
			{
				_orderByColumns = value;
			}
		}

		public bool IsDistinct
		{
			get
			{
				return _isDistinct;
			}
			set
			{
				_isDistinct = value;
				if (_unionQuery != null)
				{
					_unionQuery.IsDistinct = value;
				}
			}
		}

		public SelectQuery UnionQuery
		{
			get
			{
				return _unionQuery;
			}
			set
			{
				_unionQuery = value;
			}
		}

		public bool IsCustomJoinFirst
		{
			get
			{
				return _isCustomJoinFirst;
			}
			set
			{
				_isCustomJoinFirst = value;
			}
		}

		public IProjectServerSqlSessionProvider SessionProvider { get; private set; }

		public static SelectQuery GetInstance(DataStoreEnum store, string baseTableName, string baseTableAlias, IProjectServerSqlSessionProvider sessionProvider)
		{
			SelectQuery selectQuery = new SelectQuery(sessionProvider);
			selectQuery.MainTable = SqlObjectReference.GetInstance(store, baseTableName, baseTableAlias, sessionProvider);
			selectQuery._queryName = selectQuery.MainTable.ReferenceName;
			return selectQuery;
		}

		public static SelectQuery GetInstance(SelectQuery queryTemplate, IProjectServerSqlSessionProvider sessionProvider)
		{
			SelectQuery selectQuery = new SelectQuery(sessionProvider);
			selectQuery.InitFromTemplate(queryTemplate);
			return selectQuery;
		}

		public SelectQuery(IProjectServerSqlSessionProvider sessionProvider)
		{
			_baseColumns = new Dictionary<string, QueryColumn>();
			_baseJoins = new Dictionary<string, JoinClause>();
			_columns = new Dictionary<string, QueryColumn>();
			_customJoins = new Dictionary<string, JoinClause>();
			_whereClauseBuffer = new StringBuilder();
			_whereClauseReferencedColumns = new List<QueryColumn>();
			_orderByColumns = new List<OrderByColumn>();
			SessionProvider = sessionProvider;
		}

		protected virtual void InitFromTemplate(SelectQuery queryTemplate)
		{
			_queryName = queryTemplate._queryName;
			_mainTable = queryTemplate._mainTable.Copy();
			_baseColumns = CloneColumnsWithNewDependency(queryTemplate._baseColumns, queryTemplate._mainTable, _mainTable);
			_baseJoins = CloneJoinsWithNewDependency(queryTemplate._baseJoins, queryTemplate._mainTable, _mainTable);
			_whereClauseBuffer = new StringBuilder(queryTemplate._whereClauseBuffer.ToString());
			_whereClauseReferencedColumns = CloneColumnsWithNewDependency(queryTemplate._whereClauseReferencedColumns, queryTemplate._mainTable, _mainTable);
			IsCustomJoinFirst = queryTemplate.IsCustomJoinFirst;
			if (queryTemplate._unionQuery != null)
			{
				_unionQuery = GetInstance(queryTemplate._unionQuery, SessionProvider);
			}
		}

		public void AddBaseColumn(QueryColumn column, bool ignoreIfExists)
		{
			if (!ignoreIfExists || !_baseColumns.ContainsKey(column.ColumnName))
			{
				QueryColumn.AddTo(_baseColumns, column);
				if (_unionQuery != null)
				{
					_unionQuery.AddBaseColumn(column, ignoreIfExists);
				}
			}
		}

		public void AddColumn(string columnName)
		{
			if (!_baseColumns.TryGetValue(columnName, out var value))
			{
				value = new QueryColumn(columnName);
			}
			QueryColumn.AddTo(_columns, value);
			if (_unionQuery != null)
			{
				_unionQuery.AddColumn(columnName);
			}
		}

		public void AddJoin(JoinClause join, bool addToUnion)
		{
			JoinClause.AddTo(_customJoins, join);
			if (addToUnion && _unionQuery != null)
			{
				_unionQuery.AddJoin(join, addToUnion);
			}
		}

		public void AddJoin(JoinClause join)
		{
			AddJoin(join, addToUnion: true);
		}

		public virtual void AddOrderByColumn(string columnName, Filter.SortOrderTypeEnum sortOrder)
		{
			if (!_columns.TryGetValue(columnName, out var value))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Cannot find column '{0}' in current column list.", new object[1] { columnName }));
			}
			_orderByColumns.Add(new OrderByColumn(value, sortOrder));
			if (_unionQuery != null)
			{
				_unionQuery.AddOrderByColumn(columnName, sortOrder);
			}
		}

		public void AddWhereClauseReferencedColumn(QueryColumn column)
		{
			_whereClauseReferencedColumns.Add(column);
			if (_unionQuery != null)
			{
				_unionQuery.AddWhereClauseReferencedColumn(column);
			}
		}

		public void GenerateSelectText(StringBuilder buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentException("Invalid parameter", "buffer");
			}
			buffer.AppendLine("SELECT ");
			GenerateColumnsText(buffer);
			GenerateReferencedTablesText(buffer);
			GenerateWhereClauseText(buffer);
			GenerateOrderByClauseText(buffer);
			if (_unionQuery != null)
			{
				buffer.AppendLine("UNION");
				_unionQuery.GenerateSelectText(buffer);
			}
		}

		public QueryColumn GetColumn(string columnName)
		{
			QueryColumn value = null;
			if (_columns.TryGetValue(columnName, out value))
			{
				return value;
			}
			if (_baseColumns.TryGetValue(columnName, out value))
			{
				return value;
			}
			ULS.SendTraceTag(3551963u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "FilterDal: Cannot locate column {0} within the query", columnName);
			return null;
		}

		public SqlObjectReference GetColumnParent(string columnName)
		{
			QueryColumn column = GetColumn(columnName);
			if (column != null)
			{
				return column.Parent;
			}
			return _mainTable;
		}

		public SqlObjectReference GetSqlReferenceByObjectName(string objectName)
		{
			if (_mainTable.ObjectName == objectName)
			{
				return _mainTable;
			}
			foreach (JoinClause value in _customJoins.Values)
			{
				if (value.Table.ObjectName == objectName)
				{
					return value.Table;
				}
			}
			foreach (JoinClause value2 in _baseJoins.Values)
			{
				if (value2.Table.ObjectName == objectName)
				{
					return value2.Table;
				}
			}
			ULS.SendTraceTag(3551964u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "FilterDal: Cannot find sql object reference {0} by name", objectName);
			return null;
		}

		public SqlObjectReference GetSqlReferenceByReferenceName(string referenceName)
		{
			if (_mainTable.ReferenceName == referenceName)
			{
				return _mainTable;
			}
			if (_customJoins.TryGetValue(referenceName, out var value))
			{
				return value.Table;
			}
			if (_baseJoins.TryGetValue(referenceName, out value))
			{
				return value.Table;
			}
			foreach (QueryColumn value2 in _columns.Values)
			{
				SqlObjectReference[] parentDependencies = value2.ParentDependencies;
				foreach (SqlObjectReference sqlObjectReference in parentDependencies)
				{
					if (sqlObjectReference.ReferenceName == referenceName)
					{
						return sqlObjectReference;
					}
				}
			}
			foreach (QueryColumn value3 in _baseColumns.Values)
			{
				SqlObjectReference[] parentDependencies2 = value3.ParentDependencies;
				foreach (SqlObjectReference sqlObjectReference2 in parentDependencies2)
				{
					if (sqlObjectReference2.ReferenceName == referenceName)
					{
						return sqlObjectReference2;
					}
				}
			}
			ULS.SendTraceTag(3551965u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "FilterDal: Cannot find sql object reference {0} by reference name", referenceName);
			return null;
		}

		private void AddBaseJoins(Dictionary<string, JoinClause> allJoins, Dictionary<string, JoinClause> usedJoins)
		{
			foreach (JoinClause value in _baseJoins.Values)
			{
				JoinClause.AddTo(allJoins, value);
				if (value.IsRequired)
				{
					AppendJoinAndDependencies(value.Table, usedJoins, _baseJoins);
				}
			}
		}

		private void AddCustomJoins(Dictionary<string, JoinClause> allJoins, Dictionary<string, JoinClause> usedJoins)
		{
			foreach (JoinClause value in _customJoins.Values)
			{
				allJoins.Add(value.Table.ReferenceName, value);
				if (value.IsRequired)
				{
					AppendJoinAndDependencies(value.Table, usedJoins, allJoins);
				}
			}
		}

		protected virtual Dictionary<string, JoinClause> DetermineUsedJoins()
		{
			Dictionary<string, JoinClause> dictionary = new Dictionary<string, JoinClause>();
			Dictionary<string, JoinClause> allJoins = new Dictionary<string, JoinClause>();
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.Inner, _mainTable, "placeholder", _mainTable, isRequired: true));
			if (IsCustomJoinFirst)
			{
				AddCustomJoins(allJoins, dictionary);
				AddBaseJoins(allJoins, dictionary);
			}
			else
			{
				AddBaseJoins(allJoins, dictionary);
				AddCustomJoins(allJoins, dictionary);
			}
			foreach (QueryColumn value in _columns.Values)
			{
				if (value.ParentDependencies != null)
				{
					SqlObjectReference[] parentDependencies = value.ParentDependencies;
					foreach (SqlObjectReference obj in parentDependencies)
					{
						AppendJoinAndDependencies(obj, dictionary, allJoins);
					}
				}
			}
			foreach (QueryColumn whereClauseReferencedColumn in _whereClauseReferencedColumns)
			{
				if (whereClauseReferencedColumn.ParentDependencies != null)
				{
					SqlObjectReference[] parentDependencies2 = whereClauseReferencedColumn.ParentDependencies;
					foreach (SqlObjectReference obj2 in parentDependencies2)
					{
						AppendJoinAndDependencies(obj2, dictionary, allJoins);
					}
				}
			}
			dictionary.Remove(_mainTable.ReferenceName);
			return dictionary;
		}

		protected void GenerateColumnsText(StringBuilder buffer)
		{
			bool flag = true;
			foreach (QueryColumn value in _columns.Values)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					buffer.Append(", \r\n");
				}
				buffer.AppendFormat("   {0} ", value.ColumnDefinition);
			}
			buffer.AppendLine();
		}

		protected void GenerateReferencedTablesText(StringBuilder buffer)
		{
			buffer.Append("FROM ");
			GenerateTableNameAndAliasText(buffer, _mainTable);
			buffer.AppendLine(" ");
			Dictionary<string, JoinClause> dictionary = DetermineUsedJoins();
			foreach (JoinClause value in dictionary.Values)
			{
				GenerateJoinText(buffer, value);
			}
		}

		protected void GenerateWhereClauseText(StringBuilder buffer)
		{
			if (_whereClauseBuffer.Length >= 1)
			{
				buffer.Append("WHERE ");
				buffer.Append(_whereClauseBuffer);
				buffer.AppendLine();
			}
		}

		protected virtual void GenerateOrderByClauseText(StringBuilder buffer)
		{
			if (_orderByColumns.Count < 1)
			{
				return;
			}
			buffer.Append("ORDER BY ");
			bool flag = true;
			foreach (OrderByColumn orderByColumn in _orderByColumns)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					buffer.Append(", ");
				}
				buffer.Append(orderByColumn.Column.ColumnReference);
				buffer.Append((orderByColumn.SortOrder == Filter.SortOrderTypeEnum.Desc) ? " DESC" : " ASC");
			}
			buffer.AppendLine();
		}

		private static void GenerateTableNameAndAliasText(StringBuilder buffer, SqlObjectReference table)
		{
			if (string.IsNullOrEmpty(table.Alias))
			{
				buffer.Append(table.FullObjectName);
			}
			else
			{
				buffer.AppendFormat("{0} AS {1}", table.FullObjectName, table.Alias);
			}
		}

		private static void GenerateJoinText(StringBuilder buffer, JoinClause join)
		{
			buffer.AppendFormat("   {0} JOIN ", join.JoinTypeName);
			GenerateTableNameAndAliasText(buffer, join.Table);
			buffer.Append(" ON ");
			GenerateJoinFiltersText(buffer, join.JoinFilters);
			buffer.AppendLine();
		}

		private static void GenerateJoinFiltersText(StringBuilder buffer, JoinFilter[] joinFilters)
		{
			bool flag = true;
			foreach (JoinFilter joinFilter in joinFilters)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					buffer.Append(" AND ");
				}
				buffer.Append(GenerateReferenceExpressionText(joinFilter.Table, joinFilter.TableColumnName));
				buffer.AppendFormat(" {0} ", GetComparisonOperatorText(joinFilter.ComparisonOperator));
				buffer.Append(GenerateReferenceExpressionText(joinFilter.ReferencedTable, joinFilter.ReferencedTableColumnName));
			}
		}

		public static string GenerateReferenceExpressionText(SqlObjectReference parent, string expression)
		{
			if (parent != null)
			{
				return GenerateReferenceExpressionText(parent.ReferenceName, expression);
			}
			return expression;
		}

		public static string GenerateReferenceExpressionText(string parent, string expression)
		{
			if (string.IsNullOrEmpty(parent))
			{
				return expression;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { parent, expression });
		}

		protected static void AppendJoinAndDependencies(SqlObjectReference obj, Dictionary<string, JoinClause> usedJoins, Dictionary<string, JoinClause> allJoins)
		{
			if (usedJoins.ContainsKey(obj.ReferenceName))
			{
				return;
			}
			JoinClause value = null;
			if (!allJoins.TryGetValue(obj.ReferenceName, out value))
			{
				throw new FilterException(string.Format(CultureInfo.InvariantCulture, "Cannot find join with key '{0}' in existing joins.", new object[1] { obj.ReferenceName }));
			}
			if (value.ReferencedTables != null)
			{
				foreach (SqlObjectReference referencedTable in value.ReferencedTables)
				{
					if (obj.ReferenceName != referencedTable.ReferenceName)
					{
						AppendJoinAndDependencies(referencedTable, usedJoins, allJoins);
					}
				}
			}
			JoinClause.AddTo(usedJoins, value);
		}

		private static string GetComparisonOperatorText(ComparisonType comparisonType)
		{
			return comparisonType switch
			{
				ComparisonType.Equals => "=", 
				ComparisonType.LessThan => "<", 
				ComparisonType.GreaterThan => ">", 
				_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported comparison type: {0}", new object[1] { comparisonType })), 
			};
		}

		protected static Dictionary<string, QueryColumn> CloneColumnsWithNewDependency(Dictionary<string, QueryColumn> columns, SqlObjectReference oldReference, SqlObjectReference newReference)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>(columns.Count);
			foreach (QueryColumn value in columns.Values)
			{
				QueryColumn.AddTo(dictionary, CloneColumnWithNewDependency(value, oldReference, newReference));
			}
			return dictionary;
		}

		protected static List<QueryColumn> CloneColumnsWithNewDependency(List<QueryColumn> columns, SqlObjectReference oldReference, SqlObjectReference newReference)
		{
			List<QueryColumn> list = new List<QueryColumn>(columns.Count);
			foreach (QueryColumn column in columns)
			{
				list.Add(CloneColumnWithNewDependency(column, oldReference, newReference));
			}
			return list;
		}

		protected static Dictionary<string, JoinClause> CloneJoinsWithNewDependency(Dictionary<string, JoinClause> joins, SqlObjectReference oldReference, SqlObjectReference newReference)
		{
			Dictionary<string, JoinClause> dictionary = new Dictionary<string, JoinClause>();
			foreach (JoinClause value in joins.Values)
			{
				SqlObjectReference table = ((value.Table == oldReference) ? newReference : value.Table);
				List<JoinFilter> list = new List<JoinFilter>();
				JoinFilter[] joinFilters = value.JoinFilters;
				foreach (JoinFilter joinFilter in joinFilters)
				{
					SqlObjectReference table2 = ((joinFilter.Table == oldReference) ? newReference : joinFilter.Table);
					SqlObjectReference referencedTable = ((joinFilter.ReferencedTable == oldReference) ? newReference : joinFilter.ReferencedTable);
					JoinFilter item = new JoinFilter(table2, joinFilter.TableColumnName, joinFilter.ComparisonOperator, referencedTable, joinFilter.ReferencedTableColumnName);
					list.Add(item);
				}
				JoinClause joinClause = new JoinClause(value.JoinType, table, value.IsRequired, list.ToArray());
				JoinClause.AddTo(dictionary, joinClause);
			}
			return dictionary;
		}

		protected static QueryColumn CloneColumnWithNewDependency(QueryColumn column, SqlObjectReference oldReference, SqlObjectReference newReference)
		{
			QueryColumn queryColumn = null;
			if (column.Parent != null)
			{
				return new QueryColumn(column.ColumnName, (column.Parent == oldReference) ? newReference : column.Parent);
			}
			if (!string.IsNullOrEmpty(column.ColumnExpression))
			{
				List<SqlObjectReference> list = new List<SqlObjectReference>();
				SqlObjectReference[] parentDependencies = column.ParentDependencies;
				foreach (SqlObjectReference sqlObjectReference in parentDependencies)
				{
					list.Add((sqlObjectReference == oldReference) ? newReference : sqlObjectReference);
				}
				return new QueryColumn(column.ColumnName, column.ColumnExpression, list.ToArray());
			}
			return new QueryColumn(column.ColumnName);
		}
	}

	public sealed class SelectKeysQuery : SelectQuery
	{
		private Filter.QueryOptions _queryOptions;

		private SelectKeysQuery(IProjectServerSqlSessionProvider sessionProvider, Filter.QueryOptions queryOptions)
			: base(sessionProvider)
		{
			_queryOptions = queryOptions;
		}

		public static SelectKeysQuery GetInstance(DataStoreEnum store, string baseTableName, string baseTableAlias, IProjectServerSqlSessionProvider sessionProvider, Filter.QueryOptions queryOptions)
		{
			SelectKeysQuery selectKeysQuery = new SelectKeysQuery(sessionProvider, queryOptions);
			selectKeysQuery.MainTable = SqlObjectReference.GetInstance(store, baseTableName, baseTableAlias, sessionProvider);
			selectKeysQuery._queryName = selectKeysQuery.MainTable.ReferenceName;
			selectKeysQuery._isDistinct = false;
			selectKeysQuery._unionQuery = null;
			return selectKeysQuery;
		}

		public static SelectKeysQuery CreateFromTemplate(SelectQuery queryTemplate, IProjectServerSqlSessionProvider sessionProvider, Filter.QueryOptions queryOptions)
		{
			SelectKeysQuery selectKeysQuery = new SelectKeysQuery(sessionProvider, queryOptions);
			selectKeysQuery.InitFromTemplate(queryTemplate);
			return selectKeysQuery;
		}

		public void GenerateQueryFilledKeysTemplTable(StringBuilder buffer, string tempTableName, string columnDefinitions)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (string.IsNullOrEmpty(tempTableName))
			{
				throw new ArgumentNullException("tempTableName");
			}
			bool flag = _queryOptions != null && !_queryOptions.HasDefaultValues();
			if (flag)
			{
				buffer.AppendFormat("DECLARE @TopValue BIGINT = {0}, @SkipValue BIGINT = {1}{2}", (_queryOptions.Top == -1) ? long.MaxValue : _queryOptions.Top, (_queryOptions.Skip == -1) ? 0 : _queryOptions.Skip, Environment.NewLine);
			}
			buffer.AppendFormat("CREATE TABLE {0} ({1})", tempTableName, columnDefinitions);
			buffer.AppendLine();
			GenerateClusteredIndexText(buffer, tempTableName, columnDefinitions);
			buffer.AppendFormat("INSERT INTO {0} {1} SELECT ", tempTableName, Environment.NewLine);
			GenerateColumnsText(buffer);
			if (flag)
			{
				buffer.Append("FROM (SELECT ROW_NUMBER() OVER (");
				GenerateOrderByClauseText(buffer);
				buffer.Append(") as rownum,");
				GenerateColumnsText(buffer);
			}
			GenerateReferencedTablesText(buffer);
			GenerateWhereClauseText(buffer);
			if (flag)
			{
				buffer.AppendFormat(") {0}{1}WHERE rownum BETWEEN @SkipValue + 1 AND @TopValue + @SkipValue{1} ORDER BY rownum", _mainTable.Alias, Environment.NewLine);
			}
			else
			{
				GenerateOrderByClauseText(buffer);
			}
		}

		public override void AddOrderByColumn(string columnName, Filter.SortOrderTypeEnum sortOrder)
		{
			if (_baseColumns.TryGetValue(columnName, out var value) || _columns.TryGetValue(columnName, out value))
			{
				_orderByColumns.Add(new OrderByColumn(value, sortOrder));
			}
			else
			{
				value = new QueryColumn(columnName);
			}
		}

		protected override Dictionary<string, JoinClause> DetermineUsedJoins()
		{
			Dictionary<string, JoinClause> dictionary = base.DetermineUsedJoins();
			if (_queryOptions != null && !_queryOptions.HasDefaultValues())
			{
				JoinClause.AddTo(dictionary, new JoinClause(JoinType.Inner, _mainTable, "placeholder", _mainTable, isRequired: true));
				foreach (OrderByColumn orderByColumn in _orderByColumns)
				{
					if (orderByColumn.Column != null && orderByColumn.Column.ParentDependencies != null)
					{
						SqlObjectReference[] parentDependencies = orderByColumn.Column.ParentDependencies;
						foreach (SqlObjectReference obj in parentDependencies)
						{
							SelectQuery.AppendJoinAndDependencies(obj, dictionary, _baseJoins);
						}
					}
				}
				dictionary.Remove(_mainTable.ReferenceName);
			}
			return dictionary;
		}

		private void GenerateClusteredIndexText(StringBuilder buffer, string tempTableName, string columnDefinitions)
		{
			if (string.IsNullOrEmpty(columnDefinitions))
			{
				return;
			}
			string[] array = columnDefinitions.Split(new char[2] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			string text = string.Empty;
			int num;
			for (num = 0; num < array.Length; num++)
			{
				if (num != 0)
				{
					text += ",";
				}
				text += array[num];
				num++;
			}
			buffer.AppendFormat("CREATE CLUSTERED INDEX IDX_C_{0} ON {1}({2})", tempTableName.Substring(1), tempTableName, text);
		}
	}

	public enum QueryType
	{
		PrimaryTable,
		CustomFieldsTable,
		KeysTable,
		KeysTempTable
	}

	public sealed class QueryFactory
	{
		private Dictionary<string, SelectQuery> _queryTemplates;

		private DataStoreEnum Store { get; set; }

		private IProjectServerSqlSessionProvider SessionProvider { get; set; }

		private QueryState QueryState { get; set; }

		public static QueryFactory GetInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider, QueryState queryState)
		{
			return new QueryFactory(store, sessionProvider, queryState);
		}

		private QueryFactory(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider, QueryState queryState)
		{
			Store = store;
			_queryTemplates = new Dictionary<string, SelectQuery>();
			SessionProvider = sessionProvider;
			QueryState = queryState;
		}

		public void AddQueryTemplate(SelectQuery query)
		{
			_queryTemplates[query.QueryName] = query;
		}

		public SelectQuery CreateQuery(QueryType queryType, SqlObjectReference keysTable = null)
		{
			SelectQuery value;
			switch (queryType)
			{
			case QueryType.PrimaryTable:
			case QueryType.CustomFieldsTable:
			{
				if (keysTable != null)
				{
					throw new ArgumentException("Queries on primary or custom field values tables should not use a keys table.", "keysTable");
				}
				string text = ((queryType == QueryType.PrimaryTable) ? QueryState.PrimaryTablePhysicalName : QueryState.PrimaryCustomFieldTablePhysicalName);
				if (_queryTemplates.TryGetValue(text, out value))
				{
					return SelectQuery.GetInstance(value, SessionProvider);
				}
				return SelectQuery.GetInstance(Store, text, string.Empty, SessionProvider);
			}
			case QueryType.KeysTable:
				if (keysTable == null)
				{
					throw new ArgumentNullException("keysTable", "Queries on additional tables require a reference to the keys table");
				}
				if (_queryTemplates.TryGetValue(keysTable.ObjectName, out value))
				{
					return SelectKeysQuery.CreateFromTemplate(value, SessionProvider, QueryState.Filter.Options);
				}
				return SelectQuery.GetInstance(Store, keysTable.ObjectName, keysTable.Alias, SessionProvider);
			case QueryType.KeysTempTable:
			{
				string text = (string.IsNullOrEmpty(QueryState.KeysTableName) ? QueryState.PrimaryTablePhysicalName : QueryState.KeysTableName);
				if (_queryTemplates.TryGetValue(text, out value))
				{
					return SelectKeysQuery.CreateFromTemplate(value, SessionProvider, QueryState.Filter.Options);
				}
				return SelectKeysQuery.GetInstance(Store, text, "keys", SessionProvider, QueryState.Filter.Options);
			}
			default:
				throw new NotSupportedException("Invalid QueryType in FilterDal.QueryFactory.");
			}
		}
	}

	internal class StoreBasedTableNameProvider
	{
		private IProjectServerSqlSessionProvider _sessionProvider;

		public DataStoreEnum Store { get; private set; }

		public string this[string publishedName] => Store.GetSchemaName(_sessionProvider) + "." + publishedName;

		public StoreBasedTableNameProvider(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			Store = store;
			_sessionProvider = sessionProvider;
		}
	}

	[Serializable]
	public sealed class FilterException : Exception
	{
		internal static string FormatFilterException(SqlCommand filterCommand)
		{
			if (filterCommand == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder("Error during filter query execution. \r\nQuery: \r\n\r\n", filterCommand.CommandText.Length);
			foreach (SqlParameter parameter in filterCommand.Parameters)
			{
				stringBuilder.AppendFormat("declare {0} {1}; set {0} = {2};\r\n", parameter.ParameterName, parameter.SqlDbType.ToString(), parameter.Value);
			}
			if (filterCommand.Parameters.Count > 0)
			{
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendLine(filterCommand.CommandText);
			return stringBuilder.ToString();
		}

		public FilterException(string message)
			: base(message)
		{
		}

		public FilterException(SqlCommand filterCommand, Exception innerException)
			: base(FormatFilterException(filterCommand), innerException)
		{
		}
	}

	public class AssignmentCustomFieldsViewQuery : SelectQuery
	{
		public static string ViewName => "AssignmentCustomFields";

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			return CreateInstance(store, useSavedStore: false, sessionProvider);
		}

		protected AssignmentCustomFieldsViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, bool useSavedStore, IProjectServerSqlSessionProvider sessionProvider)
		{
			AssignmentCustomFieldsViewQuery assignmentCustomFieldsViewQuery = new AssignmentCustomFieldsViewQuery(sessionProvider);
			assignmentCustomFieldsViewQuery.InitFromTemplate(useSavedStore ? assignmentCustomFieldsViewQuery.CreateView(new StoreBasedTableNameProvider(DataStoreEnum.PublishedStore, sessionProvider), useSavedStore: true) : ((store == DataStoreEnum.WorkingStore) ? assignmentCustomFieldsViewQuery.CreateView(new StoreBasedTableNameProvider(DataStoreEnum.WorkingStore, sessionProvider), useSavedStore: false) : assignmentCustomFieldsViewQuery.CreateView(new StoreBasedTableNameProvider(DataStoreEnum.PublishedStore, sessionProvider), useSavedStore: false)));
			return assignmentCustomFieldsViewQuery;
		}

		private SelectQuery CreateView(StoreBasedTableNameProvider tableNames, bool useSavedStore)
		{
			string queryName = "AssignmentCustomFields";
			SqlObjectReference instance = SqlObjectReference.GetInstance(tableNames.Store, useSavedStore ? "MSP_ASSN_CUSTOM_FIELD_VALUES_SAVED" : tableNames["MSP_ASSN_CUSTOM_FIELD_VALUES"], "CFV", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			Dictionary<string, QueryColumn> customFieldTableQueryColumns = GetCustomFieldTableQueryColumns(instance);
			Dictionary<string, JoinClause> baseJoins = new Dictionary<string, JoinClause>();
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("ASSN_UID", instance));
			StringBuilder whereClauseBuffer = new StringBuilder();
			SelectQuery unionQuery = CreateViewUnionTasksCFV_CustomFields(tableNames, useSavedStore);
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = queryName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = customFieldTableQueryColumns;
			selectQuery.BaseJoins = baseJoins;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			selectQuery.UnionQuery = unionQuery;
			return selectQuery;
		}

		private SelectQuery CreateViewUnionTasksCFV_CustomFields(StoreBasedTableNameProvider tableNames, bool useSavedStore)
		{
			string queryName = "ViewUnionTasksCFV_CustomFields";
			SqlObjectReference instance = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_TASK_CUSTOM_FIELD_VALUES"], "CFV", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			Dictionary<string, QueryColumn> customFieldTableQueryColumns = GetCustomFieldTableQueryColumns(instance);
			Dictionary<string, JoinClause> dictionary = new Dictionary<string, JoinClause>();
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(tableNames.Store, "MSP_CUSTOM_FIELDS", "CF", base.SessionProvider);
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_ASSIGNMENTS"], "A", base.SessionProvider);
			JoinFilter joinFilter = new JoinFilter(instance2, "MD_PROP_UID", instance);
			JoinFilter joinFilter2 = new JoinFilter(instance2, "MD_PROP_ROLLDOWN_TO_ASSN", ComparisonType.Equals, null, "1");
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.Inner, instance2, true, joinFilter, joinFilter2));
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.LeftOuter, instance3, instance, new string[2] { "TASK_UID", "PROJ_UID" }, isRequired: true));
			QueryColumn.Update(customFieldTableQueryColumns, new QueryColumn("CUSTOM_FIELD_UID", "NEWID()", instance));
			QueryColumn.Update(customFieldTableQueryColumns, new QueryColumn("MD_PROP_UID", "MD_PROP_UID_SECONDARY", instance2));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("ASSN_UID", instance3));
			StringBuilder whereClauseBuffer = new StringBuilder(string.Format(CultureInfo.InvariantCulture, " A.ASSN_UID NOT IN (\r\n                        SELECT A1.ASSN_UID\r\n                        FROM {1} A1\r\n                        LEFT JOIN [{0}].MSP_TVF_CUSTOM_FIELDS(@siteId) CF ON CF.MD_PROP_UID_SECONDARY = A1.MD_PROP_UID\r\n                        WHERE (CFV.MD_PROP_UID = CF.MD_PROP_UID)) ", new object[2]
			{
				tableNames.Store.GetSchemaName(base.SessionProvider),
				SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(tableNames.Store.GetSchemaName(base.SessionProvider), useSavedStore ? SqlObjectReference.EnsureObjectIsTVF("MSP_ASSN_CUSTOM_FIELD_VALUES_SAVED", base.SessionProvider) : SqlObjectReference.EnsureObjectIsTVF(tableNames["MSP_ASSN_CUSTOM_FIELD_VALUES"], base.SessionProvider))
			}));
			SelectQuery unionQuery = CreateViewUnionTasksCFV_LocalCustomFields(tableNames, useSavedStore);
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = queryName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = customFieldTableQueryColumns;
			selectQuery.BaseJoins = dictionary;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			selectQuery.UnionQuery = unionQuery;
			return selectQuery;
		}

		private SelectQuery CreateViewUnionTasksCFV_LocalCustomFields(StoreBasedTableNameProvider tableNames, bool useSavedStore)
		{
			string queryName = "ViewUnionTasksCFV_LocalCustomFields";
			SqlObjectReference instance = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_TASK_CUSTOM_FIELD_VALUES"], "CFV", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			Dictionary<string, QueryColumn> customFieldTableQueryColumns = GetCustomFieldTableQueryColumns(instance);
			Dictionary<string, JoinClause> dictionary = new Dictionary<string, JoinClause>();
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_PROJECT_CUSTOM_FIELDS"], "PCF", base.SessionProvider);
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_ASSIGNMENTS"], "A", base.SessionProvider);
			JoinFilter joinFilter = new JoinFilter(instance2, "PROJ_UID", instance);
			JoinFilter joinFilter2 = new JoinFilter(instance2, "MD_PROP_UID", instance);
			JoinFilter joinFilter3 = new JoinFilter(instance2, "MD_PROP_ROLLDOWN_TO_ASSN", ComparisonType.Equals, null, "1");
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.Inner, instance2, true, joinFilter, joinFilter2, joinFilter3));
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.LeftOuter, instance3, instance, new string[2] { "TASK_UID", "PROJ_UID" }, isRequired: true));
			QueryColumn.Update(customFieldTableQueryColumns, new QueryColumn("CUSTOM_FIELD_UID", "NEWID()", instance));
			QueryColumn.Update(customFieldTableQueryColumns, new QueryColumn("MD_PROP_UID", "MD_PROP_UID_SECONDARY", instance2));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("ASSN_UID", instance3));
			StringBuilder whereClauseBuffer = new StringBuilder(string.Format(CultureInfo.InvariantCulture, " A.ASSN_UID NOT IN (\r\n                        SELECT A1.ASSN_UID\r\n                        FROM {0} A1\r\n                        INNER JOIN {1} PCF ON PCF.MD_PROP_UID_SECONDARY = A1.MD_PROP_UID AND A1.PROJ_UID = PCF.PROJ_UID\r\n                        WHERE (CFV.MD_PROP_UID = PCF.MD_PROP_UID AND CFV.PROJ_UID = PCF.PROJ_UID)) ", new object[2]
			{
				SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(tableNames.Store.GetSchemaName(base.SessionProvider), useSavedStore ? SqlObjectReference.EnsureObjectIsTVF("MSP_ASSN_CUSTOM_FIELD_VALUES_SAVED", base.SessionProvider) : SqlObjectReference.EnsureObjectIsTVF(tableNames["MSP_ASSN_CUSTOM_FIELD_VALUES"], base.SessionProvider)),
				SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(tableNames.Store.GetSchemaName(base.SessionProvider), SqlObjectReference.EnsureObjectIsTVF(tableNames["MSP_PROJECT_CUSTOM_FIELDS"], base.SessionProvider))
			}));
			SelectQuery unionQuery = CreateViewUnionResourceCFV_CustomFields(tableNames);
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = queryName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = customFieldTableQueryColumns;
			selectQuery.BaseJoins = dictionary;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			selectQuery.UnionQuery = unionQuery;
			return selectQuery;
		}

		private SelectQuery CreateViewUnionResourceCFV_CustomFields(StoreBasedTableNameProvider tableNames)
		{
			string queryName = "ViewUnionResourceCFV_CustomFields";
			SqlObjectReference instance = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_PROJ_RES_CUSTOM_FIELD_VALUES"], "CFV", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			Dictionary<string, QueryColumn> customFieldTableQueryColumns = GetCustomFieldTableQueryColumns(instance);
			Dictionary<string, JoinClause> dictionary = new Dictionary<string, JoinClause>();
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(tableNames.Store, "MSP_CUSTOM_FIELDS", "CF", base.SessionProvider);
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_ASSIGNMENTS"], "A", base.SessionProvider);
			JoinFilter joinFilter = new JoinFilter(instance2, "MD_PROP_UID", instance);
			JoinFilter joinFilter2 = new JoinFilter(instance2, "MD_PROP_ROLLDOWN_TO_ASSN", ComparisonType.Equals, null, "1");
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.Inner, instance2, true, joinFilter, joinFilter2));
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.LeftOuter, instance3, instance, new string[2] { "RES_UID", "PROJ_UID" }, isRequired: true));
			QueryColumn.Update(customFieldTableQueryColumns, new QueryColumn("CUSTOM_FIELD_UID", "NEWID()", instance));
			QueryColumn.Update(customFieldTableQueryColumns, new QueryColumn("MD_PROP_UID", "MD_PROP_UID_SECONDARY", instance2));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("ASSN_UID", instance3));
			StringBuilder whereClauseBuffer = new StringBuilder(string.Format(CultureInfo.InvariantCulture, " A.ASSN_UID NOT IN (\r\n                        SELECT A1.ASSN_UID\r\n                        FROM {0} A1\r\n                        LEFT JOIN {1} CF ON CF.MD_PROP_UID_SECONDARY = A1.MD_PROP_UID\r\n                        WHERE (CFV.MD_PROP_UID = CF.MD_PROP_UID)) ", new object[2]
			{
				SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(tableNames.Store.GetSchemaName(base.SessionProvider), SqlObjectReference.EnsureObjectIsTVF(tableNames["MSP_ASSN_CUSTOM_FIELD_VALUES"], base.SessionProvider)),
				SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(tableNames.Store.GetSchemaName(base.SessionProvider), SqlObjectReference.EnsureObjectIsTVF(tableNames["MSP_CUSTOM_FIELDS"], base.SessionProvider))
			}));
			SelectQuery unionQuery = CreateViewUnionResourceCFV_LocalCustomFields(tableNames);
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = queryName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = customFieldTableQueryColumns;
			selectQuery.BaseJoins = dictionary;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			selectQuery.UnionQuery = unionQuery;
			return selectQuery;
		}

		private SelectQuery CreateViewUnionResourceCFV_LocalCustomFields(StoreBasedTableNameProvider tableNames)
		{
			string queryName = "ViewUnionResourceCFV_LocalCustomFields";
			SqlObjectReference instance = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_PROJ_RES_CUSTOM_FIELD_VALUES"], "CFV", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			Dictionary<string, QueryColumn> customFieldTableQueryColumns = GetCustomFieldTableQueryColumns(instance);
			Dictionary<string, JoinClause> dictionary = new Dictionary<string, JoinClause>();
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_PROJECT_CUSTOM_FIELDS"], "PCF", base.SessionProvider);
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_ASSIGNMENTS"], "A", base.SessionProvider);
			JoinFilter joinFilter = new JoinFilter(instance2, "PROJ_UID", instance);
			JoinFilter joinFilter2 = new JoinFilter(instance2, "MD_PROP_UID", instance);
			JoinFilter joinFilter3 = new JoinFilter(instance2, "MD_PROP_ROLLDOWN_TO_ASSN", ComparisonType.Equals, null, "1");
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.Inner, instance2, true, joinFilter, joinFilter2, joinFilter3));
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.LeftOuter, instance3, instance, new string[2] { "RES_UID", "PROJ_UID" }, isRequired: true));
			QueryColumn.Update(customFieldTableQueryColumns, new QueryColumn("CUSTOM_FIELD_UID", "NEWID()", instance));
			QueryColumn.Update(customFieldTableQueryColumns, new QueryColumn("MD_PROP_UID", "MD_PROP_UID_SECONDARY", instance2));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("ASSN_UID", instance3));
			StringBuilder whereClauseBuffer = new StringBuilder(string.Format(CultureInfo.InvariantCulture, " A.ASSN_UID NOT IN (\r\n                    SELECT A1.ASSN_UID\r\n                    FROM {0} A1\r\n                        INNER JOIN {1} PCF ON PCF.MD_PROP_UID_SECONDARY = A1.MD_PROP_UID AND A1.PROJ_UID = PCF.PROJ_UID\r\n                    WHERE (CFV.MD_PROP_UID = PCF.MD_PROP_UID AND CFV.PROJ_UID = PCF.PROJ_UID))", new object[2]
			{
				SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(tableNames.Store.GetSchemaName(base.SessionProvider), SqlObjectReference.EnsureObjectIsTVF(tableNames["MSP_ASSN_CUSTOM_FIELD_VALUES"], base.SessionProvider)),
				SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(tableNames.Store.GetSchemaName(base.SessionProvider), SqlObjectReference.EnsureObjectIsTVF(tableNames["MSP_PROJECT_CUSTOM_FIELDS"], base.SessionProvider))
			}));
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = queryName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = customFieldTableQueryColumns;
			selectQuery.BaseJoins = dictionary;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			return selectQuery;
		}
	}

	public class AssignmentsViewQuery : SelectQuery
	{
		public static string ViewName => "Assignment";

		protected AssignmentsViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			AssignmentsViewQuery assignmentsViewQuery = new AssignmentsViewQuery(sessionProvider);
			assignmentsViewQuery.InitFromTemplate((store == DataStoreEnum.WorkingStore) ? assignmentsViewQuery.CreateView(new StoreBasedTableNameProvider(DataStoreEnum.WorkingStore, sessionProvider)) : assignmentsViewQuery.CreateView(new StoreBasedTableNameProvider(DataStoreEnum.PublishedStore, sessionProvider)));
			return assignmentsViewQuery;
		}

		private SelectQuery CreateView(StoreBasedTableNameProvider tableNames)
		{
			string queryName = "Assignment";
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_ASSIGNMENTS"], "MA", base.SessionProvider, useNoLock: true);
			SqlObjectReference mainTable = instance;
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_PROJECTS"], "MP", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(tableNames.Store, "MSP_ASSIGNMENTS_SAVED", "MAS", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance4 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_TASKS"], "T", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance5 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_TASKS"], "T2", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance6 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_PROJECT_RESOURCES"], "MPR", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance7 = SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, "MSP_RESOURCES", "MR1", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance8 = SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, "MSP_RESOURCES", "MR2", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance9 = SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, "MSP_RESOURCES", "MR3", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance10 = SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, "MSP_RESOURCES", "MR4", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance11 = SqlObjectReference.GetInstance(tableNames.Store, "MSP_TASK_BASELINES", "TBASE", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance2, "PROJ_UID", instance, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance3, "ASSN_UID", instance, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance4, instance, new string[2] { "PROJ_UID", "TASK_UID" }, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance6, instance, new string[2] { "RES_UID", "PROJ_UID" }, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance7, "RES_UID", instance, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance8, "RES_UID", instance, "RES_UID_OWNER", isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance9, "RES_UID", instance, "WRES_UID_MANAGER", isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance10, "RES_UID", instance6, "RES_DEF_ASSN_OWNER", isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance5, false, new JoinFilter(instance5, "TASK_UID", instance4, "TASK_PARENT_UID"), new JoinFilter(instance5, "TASK_OUTLINE_LEVEL", ComparisonType.GreaterThan, null, "0"), new JoinFilter(instance5, "TASK_IS_SUBPROJ", null, "0")));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance11, false, new JoinFilter(instance11, "TASK_UID", instance4, "TASK_UID"), new JoinFilter(instance11, "TB_BASE_NUM", ComparisonType.Equals, null, "0")));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RESERVED_DATA", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_ENTSUMPROJID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_ACT_FINISH", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_ACT_START", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_ACWP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BCWP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BCWS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_RES_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_IS_OVERALLOCATED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_WORK_CONTOUR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_START_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_FINISH_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_UPDATE_NEEDED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_HAS_LINKED_FIELDS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_IS_CONFIRMED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_RESPONSE_PENDING", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_HAS_NOTES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_TEAM_STATUS_PENDING", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_START_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_FINISH_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_DELAY", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_DELAY_FMT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_LEVELING_DELAY", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_COST_RATE_TABLE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_MATERIAL_RATE_FMT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_UNITS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_ACT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_REG_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_REM_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_ACT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_REM_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_OVT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_ACT_OVT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_REM_OVT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_ACT_OVT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_REM_OVT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_RTF_NOTES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BOOKING_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_PARENT_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_REMOVED_BY_RES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_UID_MANAGER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_LAST_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_COMMENTS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_HISTORY_NOTES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_NOTE_STATUS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_SUMMARY", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_IS_CONFIRMED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_MGR_UPDATED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_LOCKDOWN_BY_MANAGER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_CREATED_BY_RES_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_CURRENT_TRACKING_MODE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_UPDATE_TRACKING_MODE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_SEND_UPDATE_NEEDED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_DELETED_IN_PROJ", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_RESOURCE_UPDATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_REQUEST_UPDATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_UPDATES_ACCEPTED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_ACTUALS_PENDING", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_DELEG_PENDING", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_IS_DELEGATED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_IS_NEW_ASSN", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_UPDATE_STATUS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_LAST_DELEG_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_PCT_WORK_COMPLETE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_SEND_UPDATE_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_SUMMARY_PROGRESS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_TEAM_LEAD_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WNWRK_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WNWORK_ENTRY_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_UID_OWNER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_ASSIGNED_TO_EXISTING", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RESERVED_DATA1", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RESERVED_DATA2", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RESERVED_DATA3", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BINARY_DATA", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_CONTOUR_DATA", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_TD_MOD_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_TD_MOD_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_OVT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_RESUME_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_STOP_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_IS_PUBLISHED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_DEMAND_REQ", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_COST_IS_VALID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_COST_IS_EDITED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_OTHER_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_UPDATE_CONFLICT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DELETED_FLAG", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_CV", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_HYPERLINK_FRIENDLY_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_HYPERLINK_ADDRESS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_HYPERLINK_SUB_ADDRESS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("AssignmentHyperlinkHref", string.Format(CultureInfo.InvariantCulture, "(SELECT HYPERLINK FROM [{0}].MSP_FN_HYPERLINK_HREF(MA.ASSN_HYPERLINK_ADDRESS, MA.ASSN_HYPERLINK_SUB_ADDRESS))", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_NOTES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_VAC", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_SV", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_WORK_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_COST_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BUDGET_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BUDGET_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_TASK_MANAGEMENT_FLAGS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_TRANS_ACTION_ENUM", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("EWS_NEED_SYNC", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("EWS_ID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_WINPROJ_UNIQUE_ID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_TEAM_STATUS_PENDING_SAVED", "(CASE WHEN MAS.ASSN_TEAM_STATUS_PENDING IS NOT NULL THEN MAS.ASSN_TEAM_STATUS_PENDING ELSE MA.ASSN_TEAM_STATUS_PENDING END)", instance, instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_NAME", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_CURRENCY_CODE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_PUBLISH_STATUS", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_MINUTES_PER_DAY", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_MINUTES_PER_WEEK", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_DAYS_PER_MONTH", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_CALC_ACT_COSTS", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("ResourceIsGeneric", string.Format(CultureInfo.InvariantCulture, "(SELECT IS_GENERIC FROM [{0}].MFN_UTILITY_RES_IS_GENERIC(MPR.RES_TYPE))", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) }), instance6));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_BOOKING_TYPE", instance6));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_TYPE", instance6));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_MATERIAL_LABEL", instance6));
			QueryColumn.AddTo(dictionary, new QueryColumn("MATERIAL_LABEL", string.Format(CultureInfo.InvariantCulture, "[{0}].MFN_GET_RES_MAT_LABEL(MPR.RES_TYPE, MPR.RES_MATERIAL_LABEL)", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) }), instance6));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_MILESTONE", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PHY_PCT_COMP", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ACT_DUR", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PCT_COMP", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_CRITICAL", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_PROJECT_SUMMARY", "(CASE WHEN T.TASK_UID=T.TASK_PARENT_UID THEN 1 ELSE 0 END)", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_MANUAL", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_ACTIVE", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_EXTERNAL", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_SUBPROJ", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PARENT_UID", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_START_DATE", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FINISH_DATE", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DUR", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_EARLY_START", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FREE_SLACK", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DEADLINE", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COMMITMENT_TYPE", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ID", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TaskCVP", "CASE WHEN T.TASK_BCWP=0 THEN NULL WHEN (T.TASK_CV/T.TASK_BCWP) > 1 THEN 100 WHEN (T.TASK_CV/T.TASK_BCWP) < -1 THEN -100 ELSE (T.TASK_CV/T.TASK_BCWP)*100 END", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TaskSVP", "CASE WHEN T.TASK_BCWS=0 THEN NULL WHEN (T.TASK_SV/T.TASK_BCWS) > 1 THEN 100 WHEN (T.TASK_SV/T.TASK_BCWS) < -1 THEN -100 ELSE (T.TASK_SV/T.TASK_BCWS)*100 END", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COMMITMENT_START", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COMMITMENT_FINISH", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SCHED_START", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SCHED_FINISH", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_IDENTIFIER", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PUBLISHED_UID", "CASE WHEN T.TASK_UID is NULL THEN MA.TASK_UID ELSE T.TASK_UID END", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_DUR_0", "TBASE.TB_BASE_DUR", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_EST_DUR_0", "TBASE.TB_BASE_DUR", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_COST_0", "TBASE.TB_BASE_COST", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_START_0", "TBASE.TB_BASE_START", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_EST_START_0", "TBASE.TB_BASE_START", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_FINISH_0", "TBASE.TB_BASE_FINISH", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_EST_FINISH_0", "TBASE.TB_BASE_FINISH", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_WORK_0", "TBASE.TB_BASE_WORK", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_COMMITMENT_FINISH_0", "TBASE.TB_BASE_COMMITMENT_FINISH", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_COMMITMENT_START_0", "TBASE.TB_BASE_COMMITMENT_START", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_NAME", "(CASE WHEN MPR.RES_IS_ENTERPRISE_RESOURCE = 1 AND MR1.RES_UID is not NULL THEN MR1.RES_NAME ELSE MPR.RES_NAME END)", instance6, instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_EMAIL", "(CASE WHEN MPR.RES_IS_ENTERPRISE_RESOURCE = 1 AND MR1.RES_UID is not NULL THEN MR1.WRES_EMAIL ELSE MPR.WRES_EMAIL END)", instance6, instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_GROUP", "(CASE WHEN MPR.RES_IS_ENTERPRISE_RESOURCE = 1 AND MR1.RES_UID is not NULL THEN MR1.RES_GROUP ELSE MPR.RES_GROUP END)", instance6, instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_IS_TEAM", "(CASE WHEN MPR.RES_IS_ENTERPRISE_RESOURCE = 1 AND MR1.RES_UID is not NULL THEN MR1.RES_IS_TEAM ELSE MPR.RES_IS_TEAM END)", instance6, instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ID", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_ADDRESS", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_SUB_ADDRESS", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_FRIENDLY_NAME", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_HREF", string.Format(CultureInfo.InvariantCulture, "(SELECT HYPERLINK FROM [{0}].MSP_FN_HYPERLINK_HREF(MR1.RES_HYPERLINK_ADDRESS, MR1.RES_HYPERLINK_SUB_ADDRESS))", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) }), instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_DEF_ASSN_OWNER_NAME", "MR4.RES_NAME", instance10));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_DEF_ASSN_OWNER_EMAIL", "MR4.WRES_EMAIL", instance10));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_OWNER_NAME", "MR2.RES_NAME", instance8));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_OWNER_EMAIL", "MR2.WRES_EMAIL", instance8));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_STATUS_MANAGER_NAME", "MR3.RES_NAME", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_STATUS_MANAGER_EMAIL", "MR3.WRES_EMAIL", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SUMMARY_NAME", "T2.TASK_NAME", instance5));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BASE_COST", "NULL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BASE_COST_PER_USE", "NULL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BASE_FINISH", "NULL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BASE_START", "NULL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BASE_WORK", "NULL", instance));
			for (int i = 0; i <= 10; i++)
			{
				SqlObjectReference instance12 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_ASSIGNMENT_BASELINES"], string.Format(CultureInfo.InvariantCulture, "AB{0}", new object[1] { i }), base.SessionProvider);
				JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance12, false, new JoinFilter(instance12, "PROJ_UID", instance), new JoinFilter(instance12, "ASSN_UID", instance), new JoinFilter(instance12, "AB_BASE_NUM", null, i.ToString(CultureInfo.InvariantCulture))));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "AB_BASE_START_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "AB{0}.AB_BASE_START", new object[1] { i }), instance12));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "AB_BASE_FINISH_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "AB{0}.AB_BASE_FINISH", new object[1] { i }), instance12));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "AB_BASE_WORK_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "AB{0}.AB_BASE_WORK", new object[1] { i }), instance12));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "AB_BASE_COST_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "AB{0}.AB_BASE_COST", new object[1] { i }), instance12));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "AB_BASE_BUDGET_WORK_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "AB{0}.AB_BASE_BUDGET_WORK", new object[1] { i }), instance12));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "AB_BASE_BUDGET_COST_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "AB{0}.AB_BASE_BUDGET_COST", new object[1] { i }), instance12));
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "MA.ASSN_IS_PUBLISHED=1 AND ((SELECT WADMIN_PUBLISH_MANUAL_TASKS FROM [{0}].MSP_TVF_WEB_ADMIN(@siteId))=1 OR T.TASK_IS_MANUAL=0)", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) });
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = queryName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			if (tableNames.Store == DataStoreEnum.PublishedStore)
			{
				selectQuery.WhereClauseBuffer = stringBuilder;
				selectQuery.AddWhereClauseReferencedColumn(new QueryColumn("TASK_IS_MANUAL", instance4));
			}
			selectQuery.IsCustomJoinFirst = true;
			return selectQuery;
		}
	}

	public class EngagementsViewQuery : SelectQuery
	{
		public static string ViewName => "Engagements";

		protected EngagementsViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			EngagementsViewQuery engagementsViewQuery = new EngagementsViewQuery(sessionProvider);
			SelectQuery queryTemplate = engagementsViewQuery.CreateView(store);
			engagementsViewQuery.InitFromTemplate(queryTemplate);
			return engagementsViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			string objectName = "MSP_ENGAGEMENTS_ROLLUP7_VIEW";
			SqlObjectReference instance = SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, objectName, "MRPA", base.SessionProvider);
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, "MSP_PROJECTS", "PROJ1", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			SelectQuery selectQuery = ResourcesViewQuery.CreateInstance(store, base.SessionProvider);
			SqlObjectReference mainTable2 = selectQuery.MainTable;
			if (!KillSwitch.GetProjCalendarPropertiesWithEngagementKillSwitch_IsActivated)
			{
				JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance2, "PROJ_UID", instance, isRequired: true));
			}
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, mainTable2, "RES_UID", instance, isRequired: false));
			foreach (JoinClause value2 in selectQuery.BaseJoins.Values)
			{
				JoinClause.AddTo(dictionary2, value2);
			}
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("EGMT_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("EGMT_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROPOSED_START_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROPOSED_FINISH_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROPOSED_MAX_UNITS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROPOSED_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("COMMITTED_START_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("COMMITTED_FINISH_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("COMMITTED_MAX_UNITS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("COMMITTED_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("EGMT_PROPOSED_CUSTOM_CONTOUR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("EGMT_COMMITTED_CUSTOM_CONTOUR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("STATUS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("SUBMITTED_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("REVIEWED_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("SUBMITTER_RES_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("SUBMITTER_RES_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("REVIEWER_RES_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("REVIEWER_RES_NAME", instance));
			if (!KillSwitch.GetProjCalendarPropertiesWithEngagementKillSwitch_IsActivated)
			{
				QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_NAME", instance));
				QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_MINUTES_PER_DAY", instance2));
				QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_MINUTES_PER_WEEK", instance2));
				QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_DAYS_PER_MONTH", instance2));
			}
			foreach (QueryColumn value3 in selectQuery.BaseColumns.Values)
			{
				if (!dictionary.Keys.Contains(value3.ColumnName))
				{
					QueryColumn.AddTo(dictionary, value3);
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			string value = string.Format(CultureInfo.InvariantCulture, "MRPA.STATUS != {0}", new object[1] { 2 });
			stringBuilder.AppendLine(value);
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "AND {0} IS NOT NULL", new object[1] { "PUBLISHED_PROJ_UID" }));
			SelectQuery selectQuery2 = new SelectQuery(base.SessionProvider);
			selectQuery2.QueryName = ViewName;
			selectQuery2.MainTable = mainTable;
			selectQuery2.BaseColumns = dictionary;
			selectQuery2.BaseJoins = dictionary2;
			selectQuery2.WhereClauseBuffer = stringBuilder;
			return selectQuery2;
		}
	}

	public class MyWorkViewQuery : SelectQuery
	{
		public static string ViewName => "Assignment";

		protected MyWorkViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			MyWorkViewQuery myWorkViewQuery = new MyWorkViewQuery(sessionProvider);
			SelectQuery queryTemplate = myWorkViewQuery.CreateView(store);
			myWorkViewQuery.InitFromTemplate(queryTemplate);
			return myWorkViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(store, "MSP_ASSIGNMENTS_SAVED", "MAS", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(store, "MSP_PROJECTS", "MP", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(store, "MSP_TASKS_SAVED", "T", base.SessionProvider);
			SqlObjectReference instance4 = SqlObjectReference.GetInstance(store, "MSP_PROJECT_RESOURCES", "R", base.SessionProvider);
			SqlObjectReference instance5 = SqlObjectReference.GetInstance(store, "MSP_RESOURCES", "R2", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance6 = SqlObjectReference.GetInstance(store, "MSP_RESOURCES", "R3", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance7 = SqlObjectReference.GetInstance(store, "MSP_RESOURCES", "R4", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance8 = SqlObjectReference.GetInstance(store, "MSP_RESOURCES", "R5", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance9 = SqlObjectReference.GetInstance(store, "MSP_TASK_BASELINES", "TBASE", base.SessionProvider);
			SqlObjectReference instance10 = SqlObjectReference.GetInstance(store, "MSP_ASSIGNMENT_BASELINES", "ABASE", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance2, "PROJ_UID", instance, isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance3, instance, new string[2] { "PROJ_UID", "TASK_UID" }, isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance4, instance, new string[2] { "PROJ_UID", "RES_UID" }, isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance5, "RES_UID", instance4, "RES_UID", isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance6, "RES_UID", instance, "RES_UID_OWNER", isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance7, "RES_UID", instance, "WRES_UID_MANAGER", isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance8, "RES_UID", instance, "RES_UID", isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance9, false, new JoinFilter(instance9, "TASK_UID", instance3, "TASK_PUBLISHED_UID"), new JoinFilter(instance9, "TB_BASE_NUM", ComparisonType.Equals, null, "0")));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance10, false, new JoinFilter(instance10, "PROJ_UID", instance), new JoinFilter(instance10, "ASSN_UID", instance), new JoinFilter(instance10, "AB_BASE_NUM", ComparisonType.Equals, null, "0")));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_UID_OWNER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_UID_MANAGER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_ACWP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BCWP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BCWS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BOOKING_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_COST_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_CV", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_FINISH_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_HYPERLINK_FRIENDLY_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_HYPERLINK_ADDRESS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_HYPERLINK_SUB_ADDRESS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("AssignmentHyperlinkHref", string.Format(CultureInfo.InvariantCulture, "(SELECT HYPERLINK FROM [{0}].MSP_FN_HYPERLINK_HREF(ASSN_HYPERLINK_ADDRESS, ASSN_HYPERLINK_SUB_ADDRESS))", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_IS_OVERALLOCATED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_REM_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_START_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_START_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_FINISH_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_STOP_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_SV", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_VAC", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_WORK_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_DELAY", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_REMOVED_BY_RES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_RESPONSE_PENDING", string.Format(CultureInfo.InvariantCulture, "case when exists ( select * from [{0}].MSP_TVF_ASSIGNMENT_TRANSACTIONS(@siteId) t where {1}.ASSN_UID = t.ASSN_UID and t.ASSN_TRANS_STATE_ENUM = 1) then 1 else 0 end", new object[2]
			{
				store.GetSchemaName(base.SessionProvider),
				instance.Alias
			})));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_MGR_UPDATED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_ACTUALS_PENDING", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_SEND_UPDATE_NEEDED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_PCT_WORK_COMPLETE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_LOCKDOWN_BY_MANAGER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_DELETED_IN_PROJ", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WASSN_COMMENTS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_SUMMARY", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_OWNER_NAME", "R3.RES_NAME", instance6));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_OWNER_EMAIL", "R3.WRES_EMAIL", instance6));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_STATUS_MANAGER_NAME", "R4.RES_NAME", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_STATUS_MANAGER_EMAIL", "R4.WRES_EMAIL", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PUBLISHED_UID", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ACT_DUR", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ACWP", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_BCWP", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_BCWS", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CONSTRAINT_DATE", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CONSTRAINT_TYPE", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CONTACT", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COST_VAR", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CPI", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_CRITICAL", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_PROJECT_SUMMARY", "(CASE WHEN T.TASK_UID=T.TASK_PARENT_UID THEN 1 ELSE 0 END)", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_ACTIVE", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_EXTERNAL", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_SUBPROJ", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CV", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TaskCVP", "CASE WHEN T.TASK_BCWP=0 THEN NULL WHEN (T.TASK_CV/T.TASK_BCWP) > 1 THEN 100 WHEN (T.TASK_CV/T.TASK_BCWP) < -1 THEN -100 ELSE (T.TASK_CV/T.TASK_BCWP)*100 END", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DEADLINE", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DUR", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DUR_VAR", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_EAC", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_EARLY_FINISH", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_EARLY_START", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_EVMETHOD", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FINISH_VAR", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FIXED_COST", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FIXED_COST_ACCRUAL", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FREE_SLACK", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_HYPERLINK_FRIENDLY_NAME", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_HYPERLINK_ADDRESS", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_HYPERLINK_SUB_ADDRESS", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_HYPERLINK_HREF", string.Format(CultureInfo.InvariantCulture, "(SELECT HYPERLINK FROM [{0}].MSP_FN_HYPERLINK_HREF(T.TASK_HYPERLINK_ADDRESS, T.TASK_HYPERLINK_SUB_ADDRESS))", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ID", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_LATE_FINISH", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_LATE_START", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_MARKED", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_MILESTONE", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_MANUAL", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DUR_TXT", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FINISH_TXT", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_START_TXT", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_OVERALLOCATED", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PRIORITY", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_RECURRING", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_REM_COST", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_REM_DUR", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SCHED_DUR", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SPI", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_START_SLACK", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_START_VAR", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_START_DATE", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FINISH_DATE", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SV", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TaskSVP", "CASE WHEN T.TASK_BCWS=0 THEN NULL WHEN (T.TASK_SV/T.TASK_BCWS) > 1 THEN 100 WHEN (T.TASK_SV/T.TASK_BCWS) < -1 THEN -100 ELSE (T.TASK_SV/T.TASK_BCWS)*100 END", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_TCPI", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_TOTAL_SLACK", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_VAC", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_WBS", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_WORK_VAR", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_NOTES", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_OUTLINE_NUM", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PHY_PCT_COMP", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PCT_COMP", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_WINPROJ_UNIQUE_ID", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_HIERARCHY", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_DUR_0", "TBASE.TB_BASE_DUR", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_EST_DUR_0", "TBASE.TB_BASE_DUR", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_COST_0", "TBASE.TB_BASE_COST", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_START_0", "TBASE.TB_BASE_START", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_EST_START_0", "TBASE.TB_BASE_START", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_FINISH_0", "TBASE.TB_BASE_FINISH", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_EST_FINISH_0", "TBASE.TB_BASE_FINISH", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_WORK_0", "TBASE.TB_BASE_WORK", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_COMMITMENT_FINISH_0", "TBASE.TB_BASE_COMMITMENT_FINISH", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("TB_BASE_COMMITMENT_START_0", "TBASE.TB_BASE_COMMITMENT_START", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("AB_BASE_START_0", "ABASE.AB_BASE_START", instance10));
			QueryColumn.AddTo(dictionary, new QueryColumn("AB_BASE_FINISH_0", "ABASE.AB_BASE_FINISH", instance10));
			QueryColumn.AddTo(dictionary, new QueryColumn("AB_BASE_COST_0", "ABASE.AB_BASE_COST", instance10));
			QueryColumn.AddTo(dictionary, new QueryColumn("AB_BASE_WORK_0", "ABASE.AB_BASE_WORK", instance10));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_BOOKING_TYPE", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_FRIENDLY_NAME", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_ADDRESS", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_SUB_ADDRESS", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_HREF", string.Format(CultureInfo.InvariantCulture, "(SELECT HYPERLINK FROM [{0}].MSP_FN_HYPERLINK_HREF(R.RES_HYPERLINK_ADDRESS, R.RES_HYPERLINK_SUB_ADDRESS))", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ID", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_VAC", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_SV", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_REM_COST", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_IS_OVERALLOCATED", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_DEF_ASSN_OWNER_NAME", "R2.RES_NAME", instance5));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_DEF_ASSN_OWNER_EMAIL", "R2.WRES_EMAIL", instance5));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_CV", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_COST_VAR", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_BCWS", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_BCWP", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ACWP", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_NAME", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_EMAIL", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_TYPE", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_MATERIAL_LABEL", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_MINUTES_PER_DAY", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_MINUTES_PER_WEEK", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_DAYS_PER_MONTH", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_CURRENCY_CODE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_DEF_START_TIME", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_DEF_FINISH_TIME", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_IDENTIFIER", instance2));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0}.{1} = 0 ", instance.Alias, "WASSN_LOCKDOWN_BY_MANAGER");
			stringBuilder.AppendFormat("AND {0}.{1} = 1 ", instance3.Alias, "TASK_IS_ACTIVE");
			stringBuilder.AppendFormat("AND {0}.PROJ_IS_VISIBILITY_MODE = 0 ", instance2.Alias);
			stringBuilder.AppendFormat("AND (SELECT IS_GENERIC FROM {0}.MFN_UTILITY_RES_IS_GENERIC({1}.{2}))=0 ", store.GetSchemaName(base.SessionProvider), instance5.Alias, "RES_TYPE");
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = ViewName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			selectQuery.WhereClauseBuffer = stringBuilder;
			selectQuery.IsCustomJoinFirst = true;
			return selectQuery;
		}
	}

	public class ProjectResourceCustomFieldsViewQuery : SelectQuery
	{
		public static string ViewName => "ProjectResourceCustomFields";

		protected ProjectResourceCustomFieldsViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			ProjectResourceCustomFieldsViewQuery projectResourceCustomFieldsViewQuery = new ProjectResourceCustomFieldsViewQuery(sessionProvider);
			projectResourceCustomFieldsViewQuery.InitFromTemplate((store == DataStoreEnum.WorkingStore) ? projectResourceCustomFieldsViewQuery.CreateView(new StoreBasedTableNameProvider(DataStoreEnum.WorkingStore, sessionProvider)) : projectResourceCustomFieldsViewQuery.CreateView(new StoreBasedTableNameProvider(DataStoreEnum.PublishedStore, sessionProvider)));
			return projectResourceCustomFieldsViewQuery;
		}

		private SelectQuery CreateView(StoreBasedTableNameProvider tableNames)
		{
			string queryName = "ProjectResourceCustomFields";
			SqlObjectReference instance = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_PROJ_RES_CUSTOM_FIELD_VALUES"], "TCF", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			Dictionary<string, JoinClause> baseJoins = new Dictionary<string, JoinClause>();
			Dictionary<string, QueryColumn> customFieldTableQueryColumns = GetCustomFieldTableQueryColumns(instance);
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(tableNames.Store, "MSP_CUSTOM_FIELDS", "CF", base.SessionProvider);
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("RES_UID", instance));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("MD_PROP_NAME", instance2));
			StringBuilder whereClauseBuffer = new StringBuilder();
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = queryName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = customFieldTableQueryColumns;
			selectQuery.BaseJoins = baseJoins;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			return selectQuery;
		}
	}

	public class ProjectResourceViewQuery : SelectQuery
	{
		public static string ViewName => "ProjectResource";

		protected ProjectResourceViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			ProjectResourceViewQuery projectResourceViewQuery = new ProjectResourceViewQuery(sessionProvider);
			projectResourceViewQuery.InitFromTemplate((store == DataStoreEnum.WorkingStore) ? projectResourceViewQuery.CreateView(new StoreBasedTableNameProvider(DataStoreEnum.WorkingStore, sessionProvider)) : projectResourceViewQuery.CreateView(new StoreBasedTableNameProvider(DataStoreEnum.PublishedStore, sessionProvider)));
			return projectResourceViewQuery;
		}

		private SelectQuery CreateView(StoreBasedTableNameProvider tableNames)
		{
			string queryName = "ProjectResource";
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_PROJECT_RESOURCES"], "PR", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_PROJECTS"], "MP", base.SessionProvider);
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(tableNames.Store, "MSP_RESOURCES", "MR", base.SessionProvider);
			SqlObjectReference instance4 = SqlObjectReference.GetInstance(tableNames.Store, "MSP_RESOURCES", "MR2", base.SessionProvider);
			SqlObjectReference instance5 = SqlObjectReference.GetInstance(tableNames.Store, "MSP_RESOURCES", "MR3", base.SessionProvider);
			SqlObjectReference instance6 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_PROJECT_CALENDARS"], "PC", base.SessionProvider);
			SqlObjectReference instance7 = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_PROJECT_CALENDARS"], "PC1", base.SessionProvider);
			SqlObjectReference subQueryInstance = SqlObjectReference.GetSubQueryInstance(tableNames.Store, string.Format(CultureInfo.InvariantCulture, "(SELECT\r\nPROJ_UID,\r\nRES_UID,\r\nMAX(CAST(ASSN_RESPONSE_PENDING AS Int)) AS ASSN_RESPONSE_PENDING,            \r\nMAX(CAST(ASSN_UPDATE_NEEDED AS Int)) AS ASSN_UPDATE_NEEDED,\r\nMAX(CAST(ASSN_TEAM_STATUS_PENDING AS Int)) AS ASSN_TEAM_STATUS_PENDING,\r\nMAX(CAST(ASSN_IS_CONFIRMED AS Int)) AS ASSN_IS_CONFIRMED\r\nFROM [{0}].MSP_TVF_ASSIGNMENTS(@siteId)\r\nGROUP BY PROJ_UID, RES_UID)", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) }), "MA", base.SessionProvider);
			SqlObjectReference subQueryInstance2 = SqlObjectReference.GetSubQueryInstance(tableNames.Store, string.Format(CultureInfo.InvariantCulture, "(SELECT\r\nPROJ_UID,\r\nRES_UID,\r\nMAX(CAST(ASSN_TEAM_STATUS_PENDING AS Int)) AS ASSN_TEAM_STATUS_PENDING\r\nFROM [{0}].MSP_TVF_ASSIGNMENTS_SAVED(@siteId)\r\nGROUP BY PROJ_UID, RES_UID)", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) }), "MAS", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance2, "PROJ_UID", instance, isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance3, "RES_UID", instance, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance4, "RES_UID", instance3, "RES_DEF_ASSN_OWNER", isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance5, "RES_UID", instance3, "RES_TIMESHEET_MGR_UID", isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance6, false, new JoinFilter(instance6, "PROJ_UID", instance), new JoinFilter(instance6, "CAL_UID", instance, "RES_UID")));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance7, false, new JoinFilter(instance7, "PROJ_UID", instance), new JoinFilter(instance7, "CAL_UID", instance6, "CAL_BASE_UID")));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, subQueryInstance, instance, new string[2] { "PROJ_UID", "RES_UID" }, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, subQueryInstance2, instance, new string[2] { "PROJ_UID", "RES_UID" }, isRequired: false));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_IS_ENTERPRISE_RESOURCE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RESERVED_DATA", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ACWP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_BCWP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_BCWS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HAS_LINKED_FIELDS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_IS_OVERALLOCATED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HAS_NOTES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_CAN_LEVEL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_STD_RATE_FMT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_OVT_RATE_FMT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ACCRUE_AT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_WORKGROUP_MESSAGING", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_AVAIL_FROM", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_AVAIL_TO", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_STD_RATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_OVT_RATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_MAX_UNITS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ACT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_OVT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_COST_PER_USE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_REM_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_REG_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ACT_OVT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_REM_OVT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_PEAK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ACT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_REM_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_OVT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ACT_OVT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_REM_OVT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_ACCOUNT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_EMAIL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_EMAIL_LANGUAGE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_INITIALS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_PHONETICS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_MATERIAL_LABEL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_RTF_NOTES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_BOOKING_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_AD_GUID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_OPTINDX", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_BINARY_DATA", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_CONTOUR_DATA", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_TD_MOD_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_TD_MOD_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_RATES_TABLE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_AVAILABILITY", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_PCT_WORK_COMPLETE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_IS_NULL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ASSN_START", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ASSN_FINISH", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_COST_IS_VALID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_FRIENDLY_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_ADDRESS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_SUB_ADDRESS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_HREF", string.Format(CultureInfo.InvariantCulture, "(SELECT HYPERLINK FROM [{0}].MSP_FN_HYPERLINK_HREF(PR.RES_HYPERLINK_ADDRESS, PR.RES_HYPERLINK_SUB_ADDRESS))", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_GROUP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_CODE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_DEF_ASSN_OWNER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_COST_CENTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DELETED_FLAG", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_CV", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_SV", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_VAC", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_NOTES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_WORK_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_COST_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_BUDGET_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_BUDGET_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_WINPROJ_UNIQUE_ID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_IS_TEAM", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_WSS_FLAGS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_EXCHANGE_SYNC", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_CAL_OOF_EXCHANGE_SYNC", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_NAME", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_CURRENCY_CODE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_PUBLISH_STATUS", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_MINUTES_PER_DAY", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_MINUTES_PER_WEEK", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_DAYS_PER_MONTH", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_CALC_ACT_COSTS", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("ResourceIsBudget", string.Format(CultureInfo.InvariantCulture, "(SELECT IS_BUDGET FROM [{0}].MFN_UTILITY_RES_IS_BUDGET(PR.RES_TYPE))", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ResourceIsGeneric", string.Format(CultureInfo.InvariantCulture, "(SELECT IS_GENERIC FROM [{0}].MFN_UTILITY_RES_IS_GENERIC(PR.RES_TYPE))", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CORE_RES_TYPE", string.Format(CultureInfo.InvariantCulture, "(SELECT MAPPED_CORE_RES_TYPE FROM [{0}].MFN_UTILITY_MapResourceType(PR.RES_TYPE))", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MATERIAL_LABEL", string.Format(CultureInfo.InvariantCulture, "[{0}].MFN_GET_RES_MAT_LABEL(PR.RES_TYPE, PR.RES_MATERIAL_LABEL)", new object[1] { tableNames.Store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HIRE_DATE", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_TERMINATION_DATE", instance3));
			QueryColumn.AddTo(dictionary, QueryColumn.MakeMappedJoinedColumn("RES_DEF_ASSN_OWNER_NAME", "RES_NAME", instance4));
			QueryColumn.AddTo(dictionary, QueryColumn.MakeMappedJoinedColumn("RES_DEF_ASSN_OWNER_EMAIL", "WRES_EMAIL", instance4));
			QueryColumn.AddTo(dictionary, QueryColumn.MakeMappedJoinedColumn("RES_TIMESHEET_MGR_NAME", "RES_NAME", instance5));
			QueryColumn.AddTo(dictionary, QueryColumn.MakeMappedJoinedColumn("RES_TIMESHEET_MGR_EMAIL", "WRES_EMAIL", instance5));
			QueryColumn.AddTo(dictionary, QueryColumn.MakeMappedJoinedColumn("BASE_CAL_NAME", "CAL_NAME", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_RESPONSE_PENDING", subQueryInstance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_UPDATE_NEEDED", subQueryInstance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_IS_CONFIRMED", subQueryInstance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_TEAM_STATUS_PENDING", "(CASE WHEN MAS.ASSN_TEAM_STATUS_PENDING IS NOT NULL THEN MAS.ASSN_TEAM_STATUS_PENDING ELSE CASE WHEN MA.ASSN_TEAM_STATUS_PENDING IS NULL THEN 0 ELSE MA.ASSN_TEAM_STATUS_PENDING END END)", subQueryInstance, subQueryInstance2));
			for (int i = 0; i <= 10; i++)
			{
				SqlObjectReference instance8 = SqlObjectReference.GetInstance(tableNames.Store, "MSP_PROJECT_RESOURCE_BASELINES", string.Format(CultureInfo.InvariantCulture, "RB{0}", new object[1] { i }), base.SessionProvider);
				JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance8, false, new JoinFilter(instance8, "PROJ_UID", instance), new JoinFilter(instance8, "RES_UID", instance), new JoinFilter(instance8, "RB_BASE_NUM", null, i.ToString(CultureInfo.InvariantCulture))));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "RB_BASE_WORK_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "RB{0}.RB_BASE_WORK", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "RB_BASE_COST_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "RB{0}.RB_BASE_COST", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "RB_BASE_BUDGET_WORK_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "RB{0}.RB_BASE_BUDGET_WORK", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "RB_BASE_BUDGET_COST_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "RB{0}.RB_BASE_BUDGET_COST", new object[1] { i }), instance8));
			}
			StringBuilder whereClauseBuffer = new StringBuilder("PR.RES_TYPE > 0");
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = queryName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			return selectQuery;
		}
	}

	public class ProjectStatusViewQuery : SelectQuery
	{
		public static string ViewName => "ProjectStatus";

		protected ProjectStatusViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider, string entityUidsParamName)
		{
			ProjectStatusViewQuery projectStatusViewQuery = new ProjectStatusViewQuery(sessionProvider);
			SelectQuery queryTemplate = projectStatusViewQuery.CreateView(store, entityUidsParamName);
			projectStatusViewQuery.InitFromTemplate(queryTemplate);
			return projectStatusViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store, string entityUidsParamName)
		{
			Dictionary<string, QueryColumn> columns = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary = new Dictionary<string, JoinClause>();
			SqlObjectReference subQueryInstance = SqlObjectReference.GetSubQueryInstance(DataStoreEnum.PublishedStore, entityUidsParamName, "entityUids", base.SessionProvider);
			SqlObjectReference instance = SqlObjectReference.GetInstance(store, "MSP_PROJECTS", "proj", base.SessionProvider);
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, "MSP_WORKFLOW_INSTANCES", "WI", base.SessionProvider);
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, "MSP_WORKFLOW_STATUS_VIEW", "WS", base.SessionProvider);
			SqlObjectReference instance4 = SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, "MSP_PROJECT_ANALYSES_RESULTS", "R", base.SessionProvider);
			SqlObjectReference instance5 = SqlObjectReference.GetInstance(DataStoreEnum.PublishedStore, "MSP_WEB_SECURITY_PROJECT_OWNERS", "O", base.SessionProvider);
			SqlObjectReference instance6 = SqlObjectReference.GetInstance(store, "MSP_TASKS_PROJECT_SUMMARY_VIEW", "T", base.SessionProvider);
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.Inner, subQueryInstance, "Item", instance, "PROJ_UID", isRequired: true));
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.LeftOuter, instance2, "PROJ_UID", instance, isRequired: false));
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.LeftOuter, instance4, "PROJ_UID", instance, isRequired: false));
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.LeftOuter, instance3, "PROJ_UID", instance, isRequired: true));
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.LeftOuter, instance5, "PROJ_UID", instance, isRequired: false));
			JoinClause.AddTo(dictionary, new JoinClause(JoinType.Inner, instance6, false, new JoinFilter(instance6, "PROJ_UID", instance), new JoinFilter(instance6, "TASK_UID", instance, "PROJ_SUMMARY_TASK_UID")));
			Dictionary<string, SqlObjectReference> viewColumns = new Dictionary<string, SqlObjectReference>
			{
				{ "PROJ_UID", instance },
				{ "PROJ_NAME", instance },
				{ "PROJ_TYPE", instance },
				{ "PROJ_CHECKOUTBY", instance },
				{ "PROJ_CHECKOUTDATE", instance },
				{ "PROJ_SESSION_UID", instance },
				{ "PROJ_SESSION_DESCRIPTION", instance },
				{ "CREATED_DATE", instance },
				{ "PROJ_LAST_SAVED", instance },
				{ "PROJ_WINPROJ_VERSION_NUMBER", instance },
				{ "WPROJ_LAST_PUB", instance },
				{ "PROJ_UTILIZATION_TYPE", instance },
				{ "PROJ_UTILIZATION_DATE", instance },
				{ "PROJ_IDENTIFIER", instance },
				{ "WSTS_SERVER_UID", instance },
				{ "WPROJ_STS_SUBWEB_NAME", instance },
				{ "PROJ_INFO_CURRENT_DATE", instance },
				{ "PROJ_INFO_SCHED_FROM", instance },
				{ "PROJ_INFO_START_DATE", instance },
				{ "PROJ_INFO_STATUS_DATE", instance },
				{ "PROJ_INFO_FINISH_DATE", instance },
				{ "PROJ_NEW_TASKS_ARE_MANUAL", instance },
				{ "PROJ_OPT_CALC_ACT_COSTS", instance },
				{ "PROJ_OPT_CRITICAL_SLACK_LIMIT", instance },
				{ "PROJ_OPT_CURRENCY_CODE", instance },
				{ "PROJ_OPT_CURRENCY_DIGITS", instance },
				{ "PROJ_OPT_CURRENCY_POSITION", instance },
				{ "PROJ_OPT_CURRENCY_SYMBOL", instance },
				{ "PROJ_OPT_DAYS_PER_MONTH", instance },
				{ "PROJ_OPT_DEF_FINISH_TIME", instance },
				{ "PROJ_OPT_DEF_FIX_COST_ACCRUAL", instance },
				{ "PROJ_OPT_DEF_START_TIME", instance },
				{ "PROJ_OPT_DEF_TASK_TYPE", instance },
				{ "PROJ_OPT_FY_START_MONTH", instance },
				{ "PROJ_OPT_FY_USE_START_YR", instance },
				{ "PROJ_OPT_HONOR_CONSTRAINTS", instance },
				{ "PROJ_OPT_MINUTES_PER_DAY", instance },
				{ "PROJ_OPT_MINUTES_PER_WEEK", instance },
				{ "PROJ_OPT_MULT_CRITICAL_PATHS", instance },
				{ "PROJ_OPT_NEW_TASK_EST", instance },
				{ "PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN", instance },
				{ "PROJ_OPT_SHOW_EST_DUR", instance },
				{ "PROJ_OPT_SPLIT_IN_PROGRESS", instance },
				{ "PROJ_OPT_SPREAD_ACT_COSTS", instance },
				{ "PROJ_OPT_SPREAD_PCT_COMP", instance },
				{ "PROJ_OPT_TASK_UPDATES_RES", instance },
				{ "PROJ_OPT_WEEK_START_DAY", instance },
				{ "PROJ_OPT_WORK_ENTRY_FMT", instance },
				{ "PROJ_PROTECTED_ACTUALS_SYNCH", instance },
				{ "WPROJ_DESCRIPTION", instance },
				{ "WPROJ_TRACKING_METHOD", instance },
				{ "ENTERPRISE_PROJECT_TYPE_UID", instance2 },
				{ "PHASE_UID", instance3 },
				{ "STAGE_UID", instance3 },
				{ "PHASE_NAME", instance3 },
				{ "STAGE_NAME", instance3 },
				{ "OPTIMIZER_DECISION", instance4 },
				{ "PLANNER_DECISION", instance4 },
				{ "PLANNER_START_DATE", instance4 },
				{ "PLANNER_END_DATE", instance4 },
				{ "TASK_PCT_COMP", instance6 }
			};
			viewColumns.Keys.Apply(delegate(string k)
			{
				QueryColumn.AddTo(columns, new QueryColumn(k, viewColumns[k]));
			});
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_OPT_MOVE_ACTUAL_IF_LATER", "PROJ_MOVE_ACTUAL_IF_LATER", instance));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_OPT_MOVE_ACTUAL_TO_STATUS", "PROJ_MOVE_ACTUAL_TO_STATUS", instance));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_OPT_MOVE_REMAINING_IF_EARLIER", "PROJ_MOVE_REMAINING_IF_EARLIER", instance));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_OPT_MOVE_REMAINING_TO_STATUS", "PROJ_MOVE_REMAINING_TO_STATUS", instance));
			QueryColumn.AddTo(columns, new QueryColumn("ProjectOwnerID", "RES_UID", instance5));
			QueryColumn.AddTo(columns, new QueryColumn("ProjectOptionDefaultStandardRateFormat", 2.ToInvariantString(), instance));
			QueryColumn.AddTo(columns, new QueryColumn("ProjectOptionDefaultOvertimeRateFormat", 2.ToInvariantString(), instance));
			StringBuilder stringBuilder = new StringBuilder();
			string value = string.Format(CultureInfo.InvariantCulture, "(ISNULL(WS.STAGE_STATUS,{0}) IN ({0}, {1},{2},{3},{4},{5}))", -1, 1, 2, 3, 5, 6);
			stringBuilder.AppendLine(value);
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = ViewName;
			selectQuery.MainTable = instance;
			selectQuery.BaseColumns = columns;
			selectQuery.BaseJoins = dictionary;
			selectQuery.WhereClauseBuffer = stringBuilder;
			selectQuery.IsCustomJoinFirst = true;
			return selectQuery;
		}
	}

	public class ProjectSummariesViewQuery : SelectQuery
	{
		private const int ProjectWithoutWorkflow = -1;

		public static string ViewName => "ProjectSummaries";

		protected ProjectSummariesViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			ProjectSummariesViewQuery projectSummariesViewQuery = new ProjectSummariesViewQuery(sessionProvider);
			SelectQuery queryTemplate = projectSummariesViewQuery.CreateView(store);
			projectSummariesViewQuery.InitFromTemplate(queryTemplate);
			return projectSummariesViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(store, "MSP_PROJECTS", "P", base.SessionProvider, useNoLock: true);
			SqlObjectReference mainTable = instance;
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(store, "MSP_TASKS_PROJECT_SUMMARY_VIEW", "T", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(store, "MSP_RESOURCES", "R", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance4 = SqlObjectReference.GetInstance(store, "MSP_VERSIONS", "MV", base.SessionProvider);
			SqlObjectReference instance5 = SqlObjectReference.GetInstance(DataStoreEnum.WorkingStore, "MSP_PROJECTS", "PWV", base.SessionProvider);
			SqlObjectReference instance6 = SqlObjectReference.GetInstance(store, "MSP_RESOURCES", "RCO", base.SessionProvider, useNoLock: true);
			SqlObjectReference subQueryInstance = SqlObjectReference.GetSubQueryInstance(store, string.Format(CultureInfo.InvariantCulture, "(SELECT  PROJ_UID,  MAX(CAST (ASSN_UPDATE_NEEDED As Int)) AS ASSN_UPDATE_NEEDED,  MAX(CAST (ASSN_IS_CONFIRMED As Int)) AS ASSN_IS_CONFIRMED  FROM [{0}].MSP_TVF_ASSIGNMENTS_#NOLOCK(@siteId) GROUP BY PROJ_UID)", new object[1] { store.GetSchemaName(base.SessionProvider) }), "MA", base.SessionProvider);
			SqlObjectReference instance7 = SqlObjectReference.GetInstance(store, "MSP_WORKFLOW_INSTANCES", "WFI", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance8 = SqlObjectReference.GetInstance(store, "MSP_RESOURCES", "WFO", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance9 = SqlObjectReference.GetInstance(store, "MSP_WORKFLOW_PHASES", "WFP", base.SessionProvider);
			SqlObjectReference instance10 = SqlObjectReference.GetInstance(store, "MSP_WORKFLOW_STAGES", "WFSG", base.SessionProvider);
			SqlObjectReference instance11 = SqlObjectReference.GetInstance(store, "MSP_WORKFLOW_STATUS", "WFSTS", base.SessionProvider, useNoLock: true);
			SqlObjectReference instance12 = SqlObjectReference.GetInstance(store, "MSP_PROJECT_ANALYSES_RESULTS", "PJANLSR", base.SessionProvider);
			SqlObjectReference subQueryInstance2 = SqlObjectReference.GetSubQueryInstance(DataStoreEnum.ReportingStore, string.Format(CultureInfo.InvariantCulture, "\r\n                    (\r\n                        SELECT\r\n                            ProjectUID as [PROJ_UID], \r\n                            COUNT(RiskUniqueID) as [WOBJ_RISK_REF_CNT]\r\n                        FROM\r\n                            {0}.MSP_TVF_WssRisk(@siteId)\r\n                        GROUP BY ProjectUID\r\n                    )\r\n                    ", new object[1] { DataStoreEnum.ReportingStore.GetSchemaName(base.SessionProvider) }), "RISK", base.SessionProvider);
			SqlObjectReference subQueryInstance3 = SqlObjectReference.GetSubQueryInstance(DataStoreEnum.ReportingStore, string.Format(CultureInfo.InvariantCulture, "\r\n                    (\r\n                        SELECT\r\n                            ProjectUID as [PROJ_UID], \r\n                            COUNT(IssueUniqueID) as [WOBJ_ISSUE_REF_CNT]\r\n                        FROM\r\n                            {0}.MSP_TVF_WssIssue(@siteId)\r\n                        GROUP BY ProjectUID\r\n                       )\r\n                    ", new object[1] { DataStoreEnum.ReportingStore.GetSchemaName(base.SessionProvider) }), "ISSUE", base.SessionProvider);
			SqlObjectReference subQueryInstance4 = SqlObjectReference.GetSubQueryInstance(DataStoreEnum.ReportingStore, string.Format(CultureInfo.InvariantCulture, "\r\n                    (\r\n                        SELECT\r\n                            ProjectUID as [PROJ_UID], \r\n                            TotalItemsCount as [WOBJ_DOC_REF_CNT]\r\n                        FROM\r\n                            {0}.MSP_TVF_WssInternalListChangeTokens(@SiteId)\r\n                        WHERE\r\n                            [WssListType] = 101\r\n                    )\r\n                    ", new object[1] { DataStoreEnum.ReportingStore.GetSchemaName(base.SessionProvider) }), "DOCS", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance2, true, new JoinFilter(instance2, "PROJ_UID", instance), new JoinFilter(instance2, "TASK_UID", instance, "PROJ_SUMMARY_TASK_UID")));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance3, "RES_UID", instance, "WRES_UID", isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance4, "VERS_VERSION", instance, "PROJ_VERSION", isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance5, "PROJ_UID", instance2, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance6, "RES_UID", instance5, "PROJ_CHECKOUTBY", isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, subQueryInstance, "PROJ_UID", instance, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance7, "PROJ_UID", instance, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance8, "RES_UID", instance7, "WORKFLOW_OWNER", isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance11, "PROJ_UID", instance, isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance10, "STAGE_UID", instance11, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance9, "PHASE_UID", instance10, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance12, "PROJ_UID", instance, isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, subQueryInstance2, "PROJ_UID", instance, isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, subQueryInstance3, "PROJ_UID", instance, isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, subQueryInstance4, "PROJ_UID", instance, isRequired: true));
			AddTasksTableColumns(store, dictionary, instance2);
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_NAME", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_EMAIL", instance3));
			AddProjectsTableColumns(dictionary, instance);
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_PLAN_EXISTS", string.Format(CultureInfo.InvariantCulture, "[{0}].MFN_UTILITY_ResourcePlanExists(@siteId, T.PROJ_UID)", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("WGANTT_STYLE_TYPE", "(CASE WHEN VERS_WGANTT_STYLE_ID IS NULL THEN 6 ELSE VERS_WGANTT_STYLE_ID END)", instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_CHECKOUTDATE", instance5));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_CHECKOUTBY", "RCO.RES_NAME", instance6));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_CHECKOUTBY_EMAIL", "RCO.WRES_EMAIL", instance6));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_CHECKEDOUT", "(CASE WHEN PWV.PROJ_CHECKOUTBY IS NULL THEN 0 ELSE 1 END)", instance5));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_UPDATE_NEEDED", subQueryInstance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_IS_CONFIRMED", subQueryInstance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ENTERPRISE_PROJECT_TYPE_NAME", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("WORKFLOW_INSTANCE_UID", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("WORKFLOW_CREATED_DATE", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("WORKFLOW_ERROR", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("WORKFLOW_ERROR_RESPONSE_CODE", instance7));
			QueryColumn.AddTo(dictionary, new QueryColumn("WORKFLOW_OWNER", "WFO.RES_NAME", instance8));
			QueryColumn.AddTo(dictionary, new QueryColumn("STAGE_NAME", instance10));
			QueryColumn.AddTo(dictionary, new QueryColumn("PHASE_NAME", instance9));
			QueryColumn.AddTo(dictionary, new QueryColumn("STAGE_INFO", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("STAGE_STATUS", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("STAGE_ORDER", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("SUBMITTED_DATE", instance11));
			QueryColumn.AddTo(dictionary, new QueryColumn("OPTIMIZER_DECISION", instance12));
			QueryColumn.AddTo(dictionary, new QueryColumn("OPTIMIZER_DECISION_DATE", "PJANLSR.OPTIMIZER_MOD_DATE", instance12));
			QueryColumn.AddTo(dictionary, new QueryColumn("PLANNER_DECISION", instance12));
			QueryColumn.AddTo(dictionary, new QueryColumn("PLANNER_DECISION_DATE", "PJANLSR.PLANNER_MOD_DATE", instance12));
			QueryColumn.AddTo(dictionary, new QueryColumn("PLANNER_START_DATE", instance12));
			QueryColumn.AddTo(dictionary, new QueryColumn("PLANNER_END_DATE", instance12));
			QueryColumn.AddTo(dictionary, new QueryColumn("WOBJ_DOC_REF_CNT", subQueryInstance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("WOBJ_RISK_REF_CNT", subQueryInstance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("WOBJ_ISSUE_REF_CNT", subQueryInstance3));
			AddTaskBaselines(store, dictionary, dictionary2, instance2);
			StringBuilder stringBuilder = new StringBuilder();
			string value = string.Format(CultureInfo.InvariantCulture, "(ISNULL(WFSTS.STAGE_STATUS,{0}) IN ({0}, {1},{2},{3},{4},{5}))", -1, 1, 2, 3, 5, 6);
			stringBuilder.AppendLine(value);
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = ViewName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			selectQuery.WhereClauseBuffer = stringBuilder;
			selectQuery.IsCustomJoinFirst = true;
			return selectQuery;
		}

		private void AddTaskBaselines(DataStoreEnum store, Dictionary<string, QueryColumn> columns, Dictionary<string, JoinClause> joins, SqlObjectReference tasksTable)
		{
			for (int i = 0; i <= 10; i++)
			{
				SqlObjectReference instance = SqlObjectReference.GetInstance(store, "MSP_TASK_BASELINES_PROJECT_SUMMARY_VIEW", string.Format(CultureInfo.InvariantCulture, "TB{0}", new object[1] { i }), base.SessionProvider);
				JoinClause.AddTo(joins, new JoinClause(JoinType.LeftOuter, instance, false, new JoinFilter(instance, "PROJ_UID", tasksTable), new JoinFilter(instance, "TASK_UID", tasksTable), new JoinFilter(instance, "TB_BASE_NUM", null, i.ToString(CultureInfo.InvariantCulture))));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_DUR_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_DUR", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_EST_DUR_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_DUR", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_DUR_IS_ESTIMATE_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_VIEW_DURATION_IS_ESTIMATED(TB{1}.TB_BASE_DUR_FMT)", new object[2]
				{
					store.GetSchemaName(base.SessionProvider),
					i
				}), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_START_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_START", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_EST_START_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_START", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_FINISH_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_FINISH", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_EST_FINISH_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_FINISH", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_WORK_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_WORK", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_COST_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_COST", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_BUDGET_WORK_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_BUDGET_WORK", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_BUDGET_COST_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_BUDGET_COST", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_START_TXT_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_START_TXT", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_FINISH_TXT_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_FINISH_TXT", new object[1] { i }), instance));
				QueryColumn.AddTo(columns, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_DUR_TXT_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_DUR_TXT", new object[1] { i }), instance));
			}
		}

		private static void AddProjectsTableColumns(Dictionary<string, QueryColumn> columns, SqlObjectReference projectsTable)
		{
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_UID", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("WRES_UID", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_NAME", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_PROP_AUTHOR", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_PROP_CATEGORY", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_PROP_COMPANY", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_PROP_KEYWORDS", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_PROP_MANAGER", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_PROP_SUBJECT", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_PROP_TITLE", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_VERSION", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_LAST_SAVED", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("WPROJ_LAST_PUB", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("WPROJ_TYPE", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("WSTS_SERVER_UID", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_TOTAL_DOC_COUNT", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_ACTIVE_ISSUE_COUNT", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_ACTIVE_RISK_COUNT", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_OPT_CURRENCY_CODE", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_OPT_MINUTES_PER_DAY", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_OPT_MINUTES_PER_WEEK", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_OPT_DAYS_PER_MONTH", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_TYPE", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("WLOCAL_PATH", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_SUMMARY_TASK_UID", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_IS_VISIBILITY_MODE", projectsTable));
			QueryColumn.AddTo(columns, new QueryColumn("PROJ_IDENTIFIER", projectsTable));
		}

		private void AddTasksTableColumns(DataStoreEnum store, Dictionary<string, QueryColumn> columns, SqlObjectReference tasksTable)
		{
			QueryColumn.AddTo(columns, new QueryColumn("TASK_UID", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_PUBLISHED_UID", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_PARENT_UID", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_ACWP", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_BCWP", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_BCWS", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_DUR_VAR", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_FINISH_VAR", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_OUTLINE_NUM", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_START_VAR", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_OVERALLOCATED", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_OVT_WORK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_VAC", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_REG_WORK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_TOTAL_SLACK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_ID", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_HAS_LINKED_FIELDS", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_MILESTONE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_CRITICAL", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_SUMMARY", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_SUBPROJ", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_MARKED", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IGNORES_RES_CAL", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_ROLLED_UP", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_FROM_FINISH_SUBPROJ", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_BAR_IS_HIDDEN", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_RECURRING", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_RECURRING_SUMMARY", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_EXTERNAL", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_EFFORT_DRIVEN", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_COLLAPSED", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_HAS_NOTES", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_READONLY_SUBPROJ", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_LEVELING_CAN_SPLIT", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_LEVELING_ADJUSTS_ASSN", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_DUR_IS_EST", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_EARLY_FINISH", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_LATE_START", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_STOP_DATE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_RESUME_DATE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_FREE_SLACK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_OUTLINE_LEVEL", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_SCHED_DUR", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_SCHED_DUR_FMT", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_ACT_DUR", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_REM_DUR", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_CONSTRAINT_TYPE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_LEVELING_DELAY", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_LEVELING_DELAY_FMT", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_SCHED_START", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_SCHED_FINISH", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_ACT_START", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_ACT_FINISH", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_CONSTRAINT_DATE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_PRIORITY", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_PCT_COMP", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_PCT_WORK_COMP", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_TYPE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_FIXED_COST_ACCRUAL", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_PRELEVELED_START", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_PRELEVELED_FINISH", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_EARLY_START", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_LATE_FINISH", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_CAL_UID", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_DEADLINE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_WORK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_ACT_WORK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_REM_WORK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_COST", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_FIXED_COST", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_ACT_COST", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_REM_COST", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_ACT_OVT_WORK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_REM_OVT_WORK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_OVT_COST", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_ACT_OVT_COST", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_REM_OVT_COST", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_WBS", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_NAME", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_WBS_RIGHTMOST_LEVEL", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_RTF_NOTES", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_PHY_PCT_COMP", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_EAC", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_EVMETHOD", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_CONTOUR_DATA", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_BINARY_DATA", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_TD_MOD_DATE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_TD_MOD_COUNTER", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_START_OFFSET", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("RESERVED_DATA", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_OPTINDX", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_SUMMARY_PROGRESS_DATE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_NULL", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_DELETED_IN_PROJ", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_COST_IS_VALID", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("DELETED_FLAG", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("WTASK_UPDATE_CONFLICT", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_POSITION_FIELD_MOD_REV_COUNTER", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_ROLLUP_ASSN", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_LOCKDOWN_BY_MANAGER", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_EXT_TASK_UID", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_EXT_PROJ_UID", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_CONTACT", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_CPI", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_CV", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_HYPERLINK_FRIENDLY_NAME", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_HYPERLINK_ADDRESS", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_HYPERLINK_SUB_ADDRESS", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_HYPERLINK_HREF", string.Format(CultureInfo.InvariantCulture, "(SELECT HYPERLINK FROM [{0}].MSP_FN_HYPERLINK_HREF(T.TASK_HYPERLINK_ADDRESS, T.TASK_HYPERLINK_SUB_ADDRESS))", new object[1] { store.GetSchemaName(base.SessionProvider) }), tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_NOTES", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_SPI", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_SV", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_TCPI", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_WORK_VAR", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_COST_VAR", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_FINISH_SLACK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_BUDGET_WORK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_BUDGET_COST", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_WINPROJ_UNIQUE_ID", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_START_SLACK", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_COMMITMENT_TYPE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_COMMITMENT_GUID", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_COMMITMENT_START", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_COMMITMENT_FINISH", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_COMPLETE_THROUGH", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_ACTIVE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_DISPSUMMARY", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_MANUAL", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_IS_PROJECT_SUMMARY", "1", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_DUR", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_DUR_FMT", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_START_DATE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_FINISH_DATE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_DUR_TXT", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_FINISH_TXT", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TASK_START_TXT", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("CREATED_DATE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("MOD_DATE", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("CREATED_REV_COUNTER", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("MOD_REV_COUNTER", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TaskCVP", "CASE WHEN T.TASK_BCWP=0 THEN NULL WHEN (T.TASK_CV/T.TASK_BCWP) > 1 THEN 100 WHEN (T.TASK_CV/T.TASK_BCWP) < -1 THEN -100 ELSE (T.TASK_CV/T.TASK_BCWP)*100 END", tasksTable));
			QueryColumn.AddTo(columns, new QueryColumn("TaskSVP", "CASE WHEN T.TASK_BCWS=0 THEN NULL WHEN (T.TASK_SV/T.TASK_BCWS) > 1 THEN 100 WHEN (T.TASK_SV/T.TASK_BCWS) < -1 THEN -100 ELSE (T.TASK_SV/T.TASK_BCWS)*100 END", tasksTable));
		}
	}

	public class ProjectSummaryCustomFieldsViewQuery : SelectQuery
	{
		public static string ViewName => "ProjectSummaryCustomFields";

		protected ProjectSummaryCustomFieldsViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			ProjectSummaryCustomFieldsViewQuery projectSummaryCustomFieldsViewQuery = new ProjectSummaryCustomFieldsViewQuery(sessionProvider);
			SelectQuery queryTemplate = projectSummaryCustomFieldsViewQuery.CreateView(store);
			projectSummaryCustomFieldsViewQuery.InitFromTemplate(queryTemplate);
			return projectSummaryCustomFieldsViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(store, "MSP_PROJ_CUSTOM_FIELD_VALUES", "CFV", base.SessionProvider, useNoLock: true);
			SqlObjectReference mainTable = instance;
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(store, "MSP_CUSTOM_FIELDS", "CF", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance2, "MD_PROP_UID", instance, isRequired: false));
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(store, "MSP_TASKS_PROJECT_SUMMARY_VIEW", "T", base.SessionProvider, useNoLock: true);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance3, false, new JoinFilter(instance3, "PROJ_UID", instance), new JoinFilter(instance3, "TASK_UID", instance3, "TASK_PARENT_UID")));
			QueryColumn.AddTo(dictionary, new QueryColumn("CUSTOM_FIELD_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_UID", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_ID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("FIELD_TYPE_ENUM", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("FLAG_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DUR_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("NUM_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DUR_FMT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DATE_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CODE_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TEXT_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("INDICATOR_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_NAME", instance2));
			StringBuilder whereClauseBuffer = new StringBuilder();
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = ViewName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			selectQuery.UnionQuery = CreateViewUnion1(store);
			return selectQuery;
		}

		private SelectQuery CreateViewUnion1(DataStoreEnum store)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			StringBuilder whereClauseBuffer = new StringBuilder();
			string queryName = "ProjectCenterCustomFields_Union1";
			SqlObjectReference instance = SqlObjectReference.GetInstance(store, "@EntUids", "ENTITIES", base.SessionProvider);
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(store, "MSP_TASK_CUSTOM_FIELD_VALUES_PROJECT_SUMMARY_VIEW", "CFV", base.SessionProvider, TaskCFProjSummaryNoLockDatabaseUpgrade.IsInstalled(base.SessionProvider));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance2, true, new JoinFilter(instance2, "PROJ_UID", instance, "Item")));
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(store, "MSP_PROJECT_CUSTOM_FIELDS", "PCF", base.SessionProvider, useNoLock: true);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance3, false, new JoinFilter(instance3, "MD_PROP_UID", instance2), new JoinFilter(instance3, "PROJ_UID", instance2)));
			QueryColumn.AddTo(dictionary, new QueryColumn("CUSTOM_FIELD_UID", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_UID", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_UID", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_UID", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_ID", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("FIELD_TYPE_ENUM", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("FLAG_VALUE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("DUR_VALUE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("NUM_VALUE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("DUR_FMT", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("DATE_VALUE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("CODE_VALUE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("TEXT_VALUE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("INDICATOR_VALUE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_DATE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_REV_COUNTER", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_REV_COUNTER", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_NAME", instance3));
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = queryName;
			selectQuery.MainTable = instance;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			return selectQuery;
		}
	}

	public class ProjectSummaryKeysQuery : SelectQuery
	{
		public static string ViewName => "ProjectSummaryKeys";

		protected ProjectSummaryKeysQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			ProjectSummaryKeysQuery projectSummaryKeysQuery = new ProjectSummaryKeysQuery(sessionProvider);
			SelectQuery queryTemplate = projectSummaryKeysQuery.CreateView(store);
			projectSummaryKeysQuery.InitFromTemplate(queryTemplate);
			return projectSummaryKeysQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> baseJoins = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(store, "MSP_PROJECTS", "P", base.SessionProvider, useNoLock: true);
			SqlObjectReference mainTable = instance;
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_NAME", instance));
			StringBuilder whereClauseBuffer = new StringBuilder();
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = ViewName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = baseJoins;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			return selectQuery;
		}
	}

	public class ResourceCustomFieldsViewQuery : SelectQuery
	{
		public static string ViewName => "ResourceCustomFields";

		protected ResourceCustomFieldsViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			ResourceCustomFieldsViewQuery resourceCustomFieldsViewQuery = new ResourceCustomFieldsViewQuery(sessionProvider);
			SelectQuery queryTemplate = resourceCustomFieldsViewQuery.CreateView(store);
			resourceCustomFieldsViewQuery.InitFromTemplate(queryTemplate);
			return resourceCustomFieldsViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(store, "MSP_RES_CUSTOM_FIELD_VALUES", "RCF", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(store, "MSP_CUSTOM_FIELDS", "CF", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance2, "MD_PROP_UID", instance, isRequired: true));
			QueryColumn.AddTo(dictionary, new QueryColumn("CUSTOM_FIELD_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_ID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("FIELD_TYPE_ENUM", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("FLAG_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DUR_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("NUM_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DUR_FMT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DATE_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CODE_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TEXT_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("INDICATOR_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_NAME", instance2));
			StringBuilder whereClauseBuffer = new StringBuilder();
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = ViewName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			return selectQuery;
		}
	}

	public class ResourcePlanAssignmentCustomFieldsViewQuery : SelectQuery
	{
		public static string ViewName => "PlanAssignmentCustomFields";

		protected ResourcePlanAssignmentCustomFieldsViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			ResourcePlanAssignmentCustomFieldsViewQuery resourcePlanAssignmentCustomFieldsViewQuery = new ResourcePlanAssignmentCustomFieldsViewQuery(sessionProvider);
			SelectQuery queryTemplate = resourcePlanAssignmentCustomFieldsViewQuery.CreateView(store);
			resourcePlanAssignmentCustomFieldsViewQuery.InitFromTemplate(queryTemplate);
			return resourcePlanAssignmentCustomFieldsViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(DataStoreEnum.WorkingStore, "MSP_RESOURCE_PLAN_ASSN_CUSTOM_FIELD_VALUES", "CFV", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(DataStoreEnum.WorkingStore, "MSP_RESOURCE_PLAN_ASSIGNMENTS", "PLANASSN", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance2, instance, new string[2] { "ASSN_UID", "PROJ_UID" }));
			QueryColumn.AddTo(dictionary, new QueryColumn("CUSTOM_FIELD_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_ID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("FIELD_TYPE_ENUM", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("FLAG_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DUR_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("NUM_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DUR_FMT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DATE_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CODE_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TEXT_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("INDICATOR_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_UID", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("IS_ROLLED_DOWN", "0"));
			StringBuilder whereClauseBuffer = new StringBuilder();
			SelectQuery unionQuery = CreateViewUnion1(store);
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = ViewName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			selectQuery.UnionQuery = unionQuery;
			return selectQuery;
		}

		private SelectQuery CreateViewUnion1(DataStoreEnum store)
		{
			string queryName = "ResourcePlanAssignmentCustomFields_Union1";
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(store, "MSP_RES_CUSTOM_FIELD_VALUES", "CFV", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(DataStoreEnum.WorkingStore, "MSP_RESOURCE_PLAN_ASSIGNMENTS", "PLANASSN", base.SessionProvider);
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(store, "MSP_CUSTOM_FIELDS", "CF", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance2, "RES_UID", instance, isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance3, "MD_PROP_UID", instance, isRequired: true));
			QueryColumn.AddTo(dictionary, new QueryColumn("CUSTOM_FIELD_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_UID", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_UID", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_UID", "CF.MD_PROP_UID_SECONDARY", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_ID", "CF.MD_PROP_ID_SECONDARY", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("FIELD_TYPE_ENUM", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("FLAG_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DUR_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("NUM_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DUR_FMT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DATE_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CODE_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TEXT_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("INDICATOR_VALUE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_REV_COUNTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("IS_ROLLED_DOWN", "1"));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "CF.MD_PROP_ROLLDOWN_TO_ASSN = '1'\r\n                AND NOT EXISTS \r\n                (SELECT MD_PROP_UID FROM [{0}].MSP_TVF_RESOURCE_PLAN_ASSN_CUSTOM_FIELD_VALUES(@siteId) AS LACF \r\n                    WHERE PLANASSN.ASSN_UID = LACF.ASSN_UID AND PLANASSN.PROJ_UID = LACF.PROJ_UID AND LACF.MD_PROP_UID IN (CF.MD_PROP_UID, CF.MD_PROP_UID_SECONDARY)\r\n                )", new object[1] { DataStoreEnum.WorkingStore.GetSchemaName(base.SessionProvider) });
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = queryName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			selectQuery.WhereClauseBuffer = stringBuilder;
			return selectQuery;
		}
	}

	public class ResourcePlanResourceViewQuery : SelectQuery
	{
		public static string ViewName => "PlanResources";

		protected ResourcePlanResourceViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			ResourcePlanResourceViewQuery resourcePlanResourceViewQuery = new ResourcePlanResourceViewQuery(sessionProvider);
			SelectQuery queryTemplate = resourcePlanResourceViewQuery.CreateView(store);
			resourcePlanResourceViewQuery.InitFromTemplate(queryTemplate);
			return resourcePlanResourceViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(DataStoreEnum.WorkingStore, "MSP_RESOURCE_PLAN_ASSIGNMENTS", "MRPA", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			SelectQuery selectQuery = ResourcesViewQuery.CreateInstance(store, base.SessionProvider);
			SqlObjectReference mainTable2 = selectQuery.MainTable;
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, mainTable2, "RES_UID", instance, isRequired: false));
			foreach (JoinClause value in selectQuery.BaseJoins.Values)
			{
				JoinClause.AddTo(dictionary2, value);
			}
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_BOOKING_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("HAS_RESPLAN_ASSN", "CASE WHEN MRPA.ASSN_WORK > 0 THEN 1 ELSE 0 END", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_START_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_FINISH_DATE", instance));
			foreach (QueryColumn value2 in selectQuery.BaseColumns.Values)
			{
				QueryColumn.AddTo(dictionary, value2);
			}
			StringBuilder whereClauseBuffer = new StringBuilder();
			SelectQuery selectQuery2 = new SelectQuery(base.SessionProvider);
			selectQuery2.QueryName = ViewName;
			selectQuery2.MainTable = mainTable;
			selectQuery2.BaseColumns = dictionary;
			selectQuery2.BaseJoins = dictionary2;
			selectQuery2.WhereClauseBuffer = whereClauseBuffer;
			return selectQuery2;
		}
	}

	public class ResourcesViewQuery : SelectQuery
	{
		public static string ViewName => "Resources";

		protected ResourcesViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			ResourcesViewQuery resourcesViewQuery = new ResourcesViewQuery(sessionProvider);
			SelectQuery queryTemplate = resourcesViewQuery.CreateView(store);
			resourcesViewQuery.InitFromTemplate(queryTemplate);
			return resourcesViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(store, "MSP_RESOURCES", "R", base.SessionProvider, useNoLock: true);
			SqlObjectReference mainTable = instance;
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(store, "MSP_RESOURCES", "DEF_ASSN_OWNER", base.SessionProvider, useNoLock: true);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance2, "RES_UID", instance, "RES_DEF_ASSN_OWNER", isRequired: false));
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(store, "MSP_RESOURCES", "TS_MGR", base.SessionProvider, useNoLock: true);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance3, "RES_UID", instance, "RES_TIMESHEET_MGR_UID", isRequired: false));
			SqlObjectReference instance4 = SqlObjectReference.GetInstance(store, "MSP_CALENDARS", "CAL", base.SessionProvider);
			SqlObjectReference instance5 = SqlObjectReference.GetInstance(store, "MSP_CALENDARS", "BASECAL", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance4, "CAL_UID", instance, "RES_UID", isRequired: false));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance5, "CAL_UID", instance4, "CAL_BASE_UID", isRequired: false));
			SqlObjectReference instance6 = SqlObjectReference.GetInstance(store, "MSP_ASSN_ENTERPRISE", "ASSN_ENT", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance6, false, new JoinFilter(instance6, "RES_UID", instance, "RES_UID"), new JoinFilter(instance6, "PROJ_UID", ComparisonType.Equals, null, "'" + SRADoc.serverSRAProjGuid.ToString("D") + "'")));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_ACCOUNT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_EMAIL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_EMAIL_LANGUAGE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_PHONETICS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_CAN_LEVEL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_ACCRUE_AT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_INITIALS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_MATERIAL_LABEL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_BOOKING_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_FRIENDLY_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_ADDRESS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_SUB_ADDRESS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HYPERLINK_HREF", string.Format(CultureInfo.InvariantCulture, "(SELECT HYPERLINK FROM [{0}].MSP_FN_HYPERLINK_HREF(R.RES_HYPERLINK_ADDRESS, R.RES_HYPERLINK_SUB_ADDRESS))", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_EXTERNAL_ID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_GROUP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_CODE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HIRE_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_TERMINATION_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_COST_CENTER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_IS_TEAM", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_CHECKOUTDATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_DEF_ASSN_OWNER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_COST_PER_USE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_MAX_UNITS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_STD_RATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_OVT_RATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_EXCHANGE_SYNC", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_CAL_OOF_EXCHANGE_SYNC", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CORE_RES_TYPE", string.Format(CultureInfo.InvariantCulture, "(SELECT MAPPED_CORE_RES_TYPE FROM [{0}].MFN_UTILITY_MapResourceType(R.RES_TYPE))", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_IS_ACTIVE", string.Format(CultureInfo.InvariantCulture, "(SELECT IS_ACTIVE FROM [{0}].MFN_UTILITY_RES_IS_ACTIVE(R.RES_TYPE))", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ResourceIsBudget", string.Format(CultureInfo.InvariantCulture, "(SELECT IS_BUDGET FROM [{0}].MFN_UTILITY_RES_IS_BUDGET(R.RES_TYPE))", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WRES_CAN_LOGIN", string.Format(CultureInfo.InvariantCulture, "(SELECT CAN_LONGIN FROM [{0}].MFN_UTILITY_RES_CAN_LOGIN(R.RES_TYPE))", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ResourceIsGeneric", string.Format(CultureInfo.InvariantCulture, "(SELECT IS_GENERIC FROM [{0}].MFN_UTILITY_RES_IS_GENERIC(R.RES_TYPE))", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_HAS_ASSN_IN_PROGRESS", string.Format(CultureInfo.InvariantCulture, "(SELECT IN_PROGRESS FROM [{0}].MFN_UTILITY_RES_HAS_IN_PROGRESS_ASSIGNMENTS(@siteId, R.RES_UID))", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_REQUIRES_ENGAGEMENTS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("RES_CHECKEDOUT", "CASE WHEN R.RES_CHECKOUTBY IS NULL THEN 0 ELSE 1 END", instance));
			QueryColumn.AddTo(dictionary, QueryColumn.MakeMappedJoinedColumn("RES_IS_OVERALLOCATED", "ASSN_IS_OVERALLOCATED", instance6));
			QueryColumn.AddTo(dictionary, QueryColumn.MakeMappedJoinedColumn("RES_DEF_ASSN_OWNER_NAME", "RES_NAME", instance2));
			QueryColumn.AddTo(dictionary, QueryColumn.MakeMappedJoinedColumn("RES_DEF_ASSN_OWNER_EMAIL", "WRES_EMAIL", instance2));
			QueryColumn.AddTo(dictionary, QueryColumn.MakeMappedJoinedColumn("RES_TIMESHEET_MGR_NAME", "RES_NAME", instance3));
			QueryColumn.AddTo(dictionary, QueryColumn.MakeMappedJoinedColumn("RES_TIMESHEET_MGR_EMAIL", "WRES_EMAIL", instance3));
			QueryColumn.AddTo(dictionary, QueryColumn.MakeMappedJoinedColumn("BASE_CAL_NAME", "CAL_NAME", instance5));
			StringBuilder whereClauseBuffer = new StringBuilder();
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = ViewName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			return selectQuery;
		}
	}

	public class TaskCustomFieldsViewQuery : SelectQuery
	{
		public static string ViewName => "TaskCustomFields";

		protected TaskCustomFieldsViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			TaskCustomFieldsViewQuery taskCustomFieldsViewQuery = new TaskCustomFieldsViewQuery(sessionProvider);
			taskCustomFieldsViewQuery.InitFromTemplate((store == DataStoreEnum.WorkingStore) ? taskCustomFieldsViewQuery.CreateView(new StoreBasedTableNameProvider(DataStoreEnum.WorkingStore, sessionProvider)) : taskCustomFieldsViewQuery.CreateView(new StoreBasedTableNameProvider(DataStoreEnum.PublishedStore, sessionProvider)));
			return taskCustomFieldsViewQuery;
		}

		private SelectQuery CreateView(StoreBasedTableNameProvider tableNames)
		{
			string queryName = "TaskCustomFields";
			SqlObjectReference instance = SqlObjectReference.GetInstance(tableNames.Store, tableNames["MSP_TASK_CUSTOM_FIELD_VALUES"], "TCF", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			Dictionary<string, JoinClause> baseJoins = new Dictionary<string, JoinClause>();
			Dictionary<string, QueryColumn> customFieldTableQueryColumns = GetCustomFieldTableQueryColumns(instance);
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(customFieldTableQueryColumns, new QueryColumn("TASK_UID", instance));
			StringBuilder whereClauseBuffer = new StringBuilder();
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = queryName;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = customFieldTableQueryColumns;
			selectQuery.BaseJoins = baseJoins;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			return selectQuery;
		}
	}

	public class TasksBaseViewQuery : SelectQuery
	{
		public static string _ViewName = "Task";

		protected TasksBaseViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateAbstractView(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			TasksBaseViewQuery tasksBaseViewQuery = new TasksBaseViewQuery(sessionProvider);
			SelectQuery queryTemplate = tasksBaseViewQuery.CreateView(store);
			tasksBaseViewQuery.InitFromTemplate(queryTemplate);
			return tasksBaseViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(store, "MSP_TASKS_INVALID", "T", base.SessionProvider);
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(store, "MSP_PROJECTS_INVALID", "P1", base.SessionProvider);
			SqlObjectReference instance3 = SqlObjectReference.GetInstance(store, "MSP_ASSIGNMENTS_INVALID_COMPUTED", "MA", base.SessionProvider);
			SqlObjectReference instance4 = SqlObjectReference.GetInstance(store, "MSP_TASKS_INVALID", "T2", base.SessionProvider);
			SqlObjectReference instance5 = SqlObjectReference.GetInstance(store, "MSP_TASKS_INVALID", "T3", base.SessionProvider);
			SqlObjectReference instance6 = SqlObjectReference.GetInstance(store, "MSP_PROJECT_CALENDARS_INVALID", "PC", base.SessionProvider);
			SqlObjectReference instance7 = SqlObjectReference.GetInstance(store, "MSP_WEB_ADMIN", "WAPV", base.SessionProvider);
			SqlObjectReference subQueryInstance = SqlObjectReference.GetSubQueryInstance(store, string.Format(CultureInfo.InvariantCulture, "(SELECT PROJ_UID,TASK_UID, MAX(CAST (ASSN_TEAM_STATUS_PENDING AS Int)) AS ASSN_TEAM_STATUS_PENDING\r\nFROM [{0}].MSP_TVF_ASSIGNMENTS_SAVED(@siteId)\r\nGROUP BY PROJ_UID,TASK_UID)", new object[1] { store.GetSchemaName(base.SessionProvider) }), "MAS", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance7, false, new JoinFilter(null, "0", null, "0")));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, subQueryInstance, instance, new string[2] { "PROJ_UID", "TASK_UID" }, isRequired: false));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_EXT_PROJ_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_TYPE", "(CASE WHEN T.TASK_EXT_PROJ_UID IS NOT NULL AND T.TASK_IS_SUBPROJ=1 THEN 7 ELSE CASE WHEN T.TASK_OUTLINE_LEVEL=0 AND T.TASK_IS_SUMMARY=1 THEN P1.PROJ_TYPE ELSE NULL END END)", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TaskCVP", "CASE WHEN T.TASK_BCWP=0 THEN NULL WHEN (T.TASK_CV/T.TASK_BCWP) > 1 THEN 100 WHEN (T.TASK_CV/T.TASK_BCWP) < -1 THEN -100 ELSE (T.TASK_CV/T.TASK_BCWP)*100 END", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TaskSVP", "(CASE WHEN T.TASK_BCWS=0 THEN NULL ELSE CASE WHEN (T.TASK_SV/T.TASK_BCWS)*100 > 100 THEN 100 WHEN (T.TASK_SV/T.TASK_BCWS)*100 < -100 THEN -100 ELSE (T.TASK_SV/T.TASK_BCWS)*100 END END)", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DURATION_IS_ELAPSED", "(CASE WHEN (T.TASK_SCHED_DUR_FMT%2) = 0 THEN 1 ELSE 0 END)", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_UPDATE_NEEDED", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_IS_CONFIRMED", "(CASE WHEN MA.ASSN_IS_CONFIRMED is null THEN 1 ELSE MA.ASSN_IS_CONFIRMED END)", instance3));
			QueryColumn.AddTo(dictionary, new QueryColumn("ASSN_TEAM_STATUS_PENDING", "(CASE WHEN MAS.ASSN_TEAM_STATUS_PENDING IS NOT NULL THEN MAS.ASSN_TEAM_STATUS_PENDING ELSE CASE WHEN MA.ASSN_TEAM_STATUS_PENDING IS NULL THEN 0 ELSE MA.ASSN_TEAM_STATUS_PENDING END END)", instance3, subQueryInstance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CAL_NAME", "(CASE WHEN PC.CAL_NAME IS NULL THEN 'None' ELSE PC.CAL_NAME END)", instance6));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PUBLISHED_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PARENT_UID", "(CASE WHEN T2.TASK_EXT_PROJ_UID IS NULL THEN T.TASK_PARENT_UID ELSE T2.TASK_PARENT_UID END)", instance, instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ACWP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_BCWP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_BCWS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DUR_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FINISH_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_OUTLINE_NUM", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_START_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_OVERALLOCATED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_OVT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_START_SLACK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_VAC", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_REG_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_TOTAL_SLACK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ID", "(CASE WHEN T2.TASK_EXT_PROJ_UID IS NULL THEN T.TASK_ID ELSE T2.TASK_ID END)", instance, instance4));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_HAS_LINKED_FIELDS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_MILESTONE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_CRITICAL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_SUMMARY", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_ACTIVE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_SUBPROJ", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_MARKED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IGNORES_RES_CAL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_ROLLED_UP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_FROM_FINISH_SUBPROJ", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_BAR_IS_HIDDEN", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_RECURRING", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_RECURRING_SUMMARY", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_EXTERNAL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_EFFORT_DRIVEN", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_COLLAPSED", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_HAS_NOTES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_READONLY_SUBPROJ", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_LEVELING_CAN_SPLIT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_LEVELING_ADJUSTS_ASSN", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DUR_IS_EST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_EARLY_FINISH", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_LATE_START", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_STOP_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_RESUME_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FREE_SLACK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_OUTLINE_LEVEL", "(CASE WHEN T2.TASK_EXT_TASK_UID IS NULL THEN T.TASK_OUTLINE_LEVEL ELSE T3.TASK_OUTLINE_LEVEL END)", instance, instance4, instance5));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SCHED_DUR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SCHED_DUR_FMT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ACT_DUR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_REM_DUR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CONSTRAINT_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_LEVELING_DELAY", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_LEVELING_DELAY_FMT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SCHED_START", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SCHED_FINISH", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ACT_START", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ACT_FINISH", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CONSTRAINT_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PRIORITY", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PCT_COMP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PCT_WORK_COMP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FIXED_COST_ACCRUAL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PRELEVELED_START", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PRELEVELED_FINISH", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_EARLY_START", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_LATE_FINISH", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CAL_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("WSS_LISTITEM_UID", "(CASE WHEN T.WSS_LISTITEM_UID IS NOT NULL THEN 'TRUE' ELSE 'FALSE' END)", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DEADLINE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ACT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_REM_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FIXED_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ACT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_REM_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ACT_OVT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_REM_OVT_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_OVT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_ACT_OVT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_REM_OVT_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_WBS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_WBS_RIGHTMOST_LEVEL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_RTF_NOTES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_PHY_PCT_COMP", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_EAC", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_EVMETHOD", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_START_OFFSET", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_OPTINDX", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SUMMARY_PROGRESS_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_NULL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DELETED_IN_PROJ", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COST_IS_VALID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("DELETED_FLAG", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_ROLLUP_ASSN", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_EXT_TASK_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CONTACT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CPI", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_CV", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_HYPERLINK_FRIENDLY_NAME", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_HYPERLINK_ADDRESS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_HYPERLINK_SUB_ADDRESS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_HYPERLINK_HREF", string.Format(CultureInfo.InvariantCulture, "(SELECT HYPERLINK FROM [{0}].MSP_FN_HYPERLINK_HREF(T.TASK_HYPERLINK_ADDRESS, T.TASK_HYPERLINK_SUB_ADDRESS))", new object[1] { store.GetSchemaName(base.SessionProvider) }), instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_NOTES", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SPI", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_SV", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_TCPI", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_WORK_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COST_VAR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FINISH_SLACK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_BUDGET_COST", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_BUDGET_WORK", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("MOD_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_MANUAL", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_START_TXT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FINISH_TXT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DUR_TXT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_START_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_FINISH_DATE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DUR", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_DUR_FMT", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_WINPROJ_UNIQUE_ID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COMMITMENT_TYPE", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COMMITMENT_GUID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COMMITMENT_START", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COMMITMENT_FINISH", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_COMPLETE_THROUGH", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_IS_PROJECT_SUMMARY", "(CASE WHEN T.TASK_UID=T.TASK_PARENT_UID THEN 1 ELSE 0 END)", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("TASK_LOCKDOWN_BY_MANAGER", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_NAME", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_PUBLISH_STATUS", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_CURRENCY_CODE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_MINUTES_PER_DAY", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_MINUTES_PER_WEEK", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_DAYS_PER_MONTH", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_OPT_CALC_ACT_COSTS", instance2));
			for (int i = 0; i <= 10; i++)
			{
				SqlObjectReference instance8 = SqlObjectReference.GetInstance(store, "MSP_TASK_BASELINES", string.Format(CultureInfo.InvariantCulture, "TB{0}", new object[1] { i }), base.SessionProvider);
				JoinClause.AddTo(dictionary2, new JoinClause(JoinType.LeftOuter, instance8, false, new JoinFilter(instance8, "TASK_UID", instance), new JoinFilter(instance8, "TB_BASE_NUM", null, i.ToString(CultureInfo.InvariantCulture))));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_DUR_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_DUR", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_DUR_FMT_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_DUR_FMT", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_EST_DUR_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_DUR", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_DUR_TXT_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_DUR_TXT", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_DUR_IS_ESTIMATE_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_VIEW_DURATION_IS_ESTIMATED(TB{1}.TB_BASE_DUR_FMT)", new object[2]
				{
					store.GetSchemaName(base.SessionProvider),
					i
				}), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_START_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_START", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_EST_START_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_START", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_START_TXT_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_START_TXT", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_FINISH_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_FINISH", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_EST_FINISH_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_FINISH", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_FINISH_TXT_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_FINISH_TXT", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_WORK_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_WORK", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_COST_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_COST", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_BUDGET_WORK_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_BUDGET_WORK", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_BUDGET_COST_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_BUDGET_COST", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_COMMITMENT_START_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_COMMITMENT_START", new object[1] { i }), instance8));
				QueryColumn.AddTo(dictionary, new QueryColumn(string.Format(CultureInfo.InvariantCulture, "TB_BASE_COMMITMENT_FINISH_{0}", new object[1] { i }), string.Format(CultureInfo.InvariantCulture, "TB{0}.TB_BASE_COMMITMENT_FINISH", new object[1] { i }), instance8));
			}
			StringBuilder whereClauseBuffer = new StringBuilder("(T.TASK_PARENT_UID IS NOT NULL AND T.TASK_IS_NULL = 0) AND T.TASK_TYPE <> 1000");
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = _ViewName;
			selectQuery.MainTable = instance;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			selectQuery.WhereClauseBuffer = whereClauseBuffer;
			selectQuery.IsCustomJoinFirst = true;
			return selectQuery;
		}

		public static void CompleteStoreSpecificView(SelectQuery view, string tasksTableName, string projectsTableName, string assignmentsSubQuery, string tasks2TableName, string tasks3TableName, string projCalTableName, IProjectServerSqlSessionProvider sessionProvider)
		{
			CompleteStoreSpecificView2(view, tasksTableName, projectsTableName, assignmentsSubQuery, tasks2TableName, tasks3TableName, projCalTableName, null, sessionProvider);
		}

		public static void CompleteStoreSpecificView2(SelectQuery view, string tasksTableName, string projectsTableName, string assignmentsSubQuery, string tasks2TableName, string tasks3TableName, string projCalTableName, string taskBaselineTableName, IProjectServerSqlSessionProvider sessionProvider)
		{
			if (view == null)
			{
				throw new ArgumentException("Parameter cannot be null.", "view");
			}
			SqlObjectReference mainTable = view.MainTable;
			SqlObjectReference sqlReferenceByReferenceName = view.GetSqlReferenceByReferenceName("P1");
			SqlObjectReference sqlReferenceByReferenceName2 = view.GetSqlReferenceByReferenceName("MA");
			SqlObjectReference sqlReferenceByReferenceName3 = view.GetSqlReferenceByReferenceName("T2");
			SqlObjectReference sqlReferenceByReferenceName4 = view.GetSqlReferenceByReferenceName("T3");
			SqlObjectReference sqlReferenceByReferenceName5 = view.GetSqlReferenceByReferenceName("PC");
			mainTable.ReplaceObjectName(tasksTableName, sessionProvider);
			sqlReferenceByReferenceName.ReplaceObjectName(projectsTableName, sessionProvider);
			sqlReferenceByReferenceName2.ReplaceSubQuery(assignmentsSubQuery);
			sqlReferenceByReferenceName3.ReplaceObjectName(tasks2TableName, sessionProvider);
			sqlReferenceByReferenceName4.ReplaceObjectName(tasks3TableName, sessionProvider);
			sqlReferenceByReferenceName5.ReplaceObjectName(projCalTableName, sessionProvider);
			if (!string.IsNullOrEmpty(taskBaselineTableName))
			{
				for (int i = 0; i <= 10; i++)
				{
					view.GetSqlReferenceByReferenceName(string.Format(CultureInfo.InvariantCulture, "TB{0}", new object[1] { i }))?.ReplaceObjectName(taskBaselineTableName, sessionProvider);
				}
			}
			JoinClause joinClause = new JoinClause(JoinType.Inner, sqlReferenceByReferenceName, "PROJ_UID", mainTable, isRequired: true);
			JoinClause joinClause2 = new JoinClause(JoinType.LeftOuter, sqlReferenceByReferenceName2, mainTable, new string[2] { "PROJ_UID", "TASK_UID" }, isRequired: false);
			JoinClause joinClause3 = new JoinClause(JoinType.LeftOuter, sqlReferenceByReferenceName3, false, new JoinFilter(null, "0", mainTable, "TASK_OUTLINE_LEVEL"), new JoinFilter(sqlReferenceByReferenceName3, "TASK_EXT_PROJ_UID", mainTable, "PROJ_UID"), new JoinFilter(sqlReferenceByReferenceName3, "TASK_IS_SUBPROJ", null, "1"));
			JoinClause joinClause4 = new JoinClause(JoinType.LeftOuter, sqlReferenceByReferenceName4, false, new JoinFilter(null, "0", mainTable, "TASK_OUTLINE_LEVEL"), new JoinFilter(sqlReferenceByReferenceName4, "TASK_EXT_TASK_UID", mainTable, "TASK_UID"), new JoinFilter(sqlReferenceByReferenceName4, "TASK_IS_SUBPROJ", null, "1"));
			JoinClause joinClause5 = new JoinClause(JoinType.LeftOuter, sqlReferenceByReferenceName5, false, new JoinFilter(sqlReferenceByReferenceName5, "PROJ_UID", mainTable), new JoinFilter(sqlReferenceByReferenceName5, "CAL_UID", mainTable, "TASK_CAL_UID"));
			JoinClause.AddTo(view.BaseJoins, joinClause);
			JoinClause.AddTo(view.BaseJoins, joinClause2);
			JoinClause.AddTo(view.BaseJoins, joinClause3);
			JoinClause.AddTo(view.BaseJoins, joinClause4);
			JoinClause.AddTo(view.BaseJoins, joinClause5);
		}
	}

	public class TasksPublishedViewQuery : TasksBaseViewQuery
	{
		protected TasksPublishedViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			TasksPublishedViewQuery tasksPublishedViewQuery = new TasksPublishedViewQuery(sessionProvider);
			SelectQuery queryTemplate = tasksPublishedViewQuery.CreateView(store);
			tasksPublishedViewQuery.InitFromTemplate(queryTemplate);
			return tasksPublishedViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			SelectQuery selectQuery = TasksBaseViewQuery.CreateAbstractView(store, base.SessionProvider);
			TasksBaseViewQuery.CompleteStoreSpecificView2(selectQuery, "MSP_TVF_TASKS_#NOLOCK(@siteId)", "MSP_TVF_PROJECTS_#NOLOCK(@siteId)", string.Format(CultureInfo.InvariantCulture, "(SELECT\r\n    PROJ_UID,\r\n    TASK_UID,\r\n    MAX(CAST (ASSN_UPDATE_NEEDED As Int)) AS ASSN_UPDATE_NEEDED,\r\n    MAX(CAST (ASSN_TEAM_STATUS_PENDING As Int)) AS ASSN_TEAM_STATUS_PENDING,\r\n    MAX(CAST (ASSN_IS_CONFIRMED As Int)) As ASSN_IS_CONFIRMED\r\n    FROM [{0}].MSP_TVF_ASSIGNMENTS_#NOLOCK(@siteId)\r\n    GROUP BY PROJ_UID, TASK_UID)", new object[1] { store.GetSchemaName(base.SessionProvider) }), "MSP_TVF_TASKS_#NOLOCK(@siteId)", "MSP_TVF_TASKS_#NOLOCK(@siteId)", "MSP_TVF_PROJECT_CALENDARS_#NOLOCK(@siteId)", "MSP_TVF_TASK_BASELINES_#NOLOCK(@siteId)", base.SessionProvider);
			SqlObjectReference mainTable = selectQuery.MainTable;
			SqlObjectReference sqlReferenceByObjectName = selectQuery.GetSqlReferenceByObjectName("MSP_TVF_WEB_ADMIN(@siteId)");
			if (ReadProjectInfoForSchedulePageWithNoLockDatabaseUpgrade.IsInstalled(base.SessionProvider))
			{
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("RES_NAMES", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimit_NOLOCK(@siteId, T.TASK_UID, '[', 0, 0)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable, sqlReferenceByObjectName));
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("RES_INITIALS", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimit_NOLOCK(@siteId, T.TASK_UID, '[', 0, 1)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable, sqlReferenceByObjectName));
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("WRES_EMAILS", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimit_NOLOCK(@siteId, T.TASK_UID, '[', 0, 2)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable, sqlReferenceByObjectName));
			}
			else if (GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimitDatabaseUpgrade.IsInstalled(base.SessionProvider))
			{
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("RES_NAMES", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimit(@siteId, T.TASK_UID, '[', 0, 0)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable, sqlReferenceByObjectName));
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("RES_INITIALS", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimit(@siteId, T.TASK_UID, '[', 0, 1)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable, sqlReferenceByObjectName));
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("WRES_EMAILS", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimit(@siteId, T.TASK_UID, '[', 0, 2)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable, sqlReferenceByObjectName));
			}
			else
			{
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("RES_NAMES", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmails(@siteId, T.TASK_UID, '[', 0, 0)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable, sqlReferenceByObjectName));
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("RES_INITIALS", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmails(@siteId, T.TASK_UID, '[', 0, 1)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable, sqlReferenceByObjectName));
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("WRES_EMAILS", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmails(@siteId, T.TASK_UID, '[', 0, 2)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable, sqlReferenceByObjectName));
			}
			QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("TASK_STATUS_MANAGER_NAME", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentStatusManagers(@siteId, T.TASK_UID, 0)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable, sqlReferenceByObjectName));
			return selectQuery;
		}
	}

	public class TasksWorkingViewQuery : TasksBaseViewQuery
	{
		protected TasksWorkingViewQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
		{
			TasksWorkingViewQuery tasksWorkingViewQuery = new TasksWorkingViewQuery(sessionProvider);
			SelectQuery queryTemplate = tasksWorkingViewQuery.CreateView(store);
			tasksWorkingViewQuery.InitFromTemplate(queryTemplate);
			return tasksWorkingViewQuery;
		}

		private SelectQuery CreateView(DataStoreEnum store)
		{
			SelectQuery selectQuery = TasksBaseViewQuery.CreateAbstractView(store, base.SessionProvider);
			string schemaName = DataStoreEnum.WorkingStore.GetSchemaName(base.SessionProvider);
			TasksBaseViewQuery.CompleteStoreSpecificView2(selectQuery, schemaName + ".MSP_TVF_TASKS(@siteId)", schemaName + ".MSP_TVF_PROJECTS(@siteId)", string.Format(CultureInfo.InvariantCulture, "(SELECT\r\n                        PROJ_UID,\r\n                        TASK_UID,\r\n                        MAX(CAST (ASSN_UPDATE_NEEDED AS Int)) AS ASSN_UPDATE_NEEDED,\r\n                        MAX(CAST (ASSN_TEAM_STATUS_PENDING As Int)) AS ASSN_TEAM_STATUS_PENDING,\r\n                        MAX(CAST (ASSN_IS_CONFIRMED AS Int)) AS ASSN_IS_CONFIRMED\r\n                        FROM [{0}].MSP_TVF_ASSIGNMENTS(@siteId)\r\n                        GROUP BY PROJ_UID, TASK_UID)", new object[1] { schemaName }), schemaName + ".MSP_TVF_TASKS(@siteId)", schemaName + ".MSP_TVF_TASKS(@siteId)", schemaName + ".MSP_TVF_PROJECT_CALENDARS(@siteId)", schemaName + ".MSP_TVF_TASK_BASELINES(@siteId)", base.SessionProvider);
			SqlObjectReference mainTable = selectQuery.MainTable;
			SqlObjectReference sqlReferenceByObjectName = selectQuery.GetSqlReferenceByObjectName("MSP_TVF_WEB_ADMIN(@siteId)");
			if (GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimitDatabaseUpgrade.IsInstalled(base.SessionProvider))
			{
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("RES_NAMES", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimit(@siteId, T.TASK_UID, '[', 1, 0)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable));
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("RES_INITIALS", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimit(@siteId, T.TASK_UID, '[', 1, 1)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable));
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("WRES_EMAILS", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimit(@siteId, T.TASK_UID, '[', 0, 2)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable));
			}
			else
			{
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("RES_NAMES", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmails(@siteId, T.TASK_UID, '[', 1, 0)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable));
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("RES_INITIALS", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmails(@siteId, T.TASK_UID, '[', 1, 1)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable));
				QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("WRES_EMAILS", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentResNamesOrInitialsOrEmails(@siteId, T.TASK_UID, '[', 0, 2)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable));
			}
			QueryColumn.AddTo(selectQuery.BaseColumns, new QueryColumn("TASK_STATUS_MANAGER_NAME", string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_GetTaskAssignmentStatusManagers(@siteId, T.TASK_UID, 1)", new object[1] { store.GetSchemaName(base.SessionProvider) }), mainTable, sqlReferenceByObjectName));
			return selectQuery;
		}
	}

	public class WorkflowInstancesQuery : SelectQuery
	{
		public static string Name => "WorkflowStatus";

		protected WorkflowInstancesQuery(IProjectServerSqlSessionProvider sessionProvider)
			: base(sessionProvider)
		{
		}

		public static SelectQuery CreateInstance(DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider, string projectUidsParameterName)
		{
			WorkflowInstancesQuery workflowInstancesQuery = new WorkflowInstancesQuery(sessionProvider);
			SelectQuery queryTemplate = workflowInstancesQuery.Init(store, projectUidsParameterName);
			workflowInstancesQuery.InitFromTemplate(queryTemplate);
			return workflowInstancesQuery;
		}

		private SelectQuery Init(DataStoreEnum store, string projUidsParamName)
		{
			Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
			Dictionary<string, JoinClause> dictionary2 = new Dictionary<string, JoinClause>();
			SqlObjectReference instance = SqlObjectReference.GetInstance(store, "MSP_WORKFLOW_STATUS", "WfStatus", base.SessionProvider);
			SqlObjectReference mainTable = instance;
			SqlObjectReference instance2 = SqlObjectReference.GetInstance(store, "MSP_WORKFLOW_INSTANCES", "WfInst", base.SessionProvider);
			SqlObjectReference subQueryInstance = SqlObjectReference.GetSubQueryInstance(DataStoreEnum.PublishedStore, projUidsParamName, "projUids", base.SessionProvider);
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, subQueryInstance, "Item", instance, "PROJ_UID", isRequired: true));
			JoinClause.AddTo(dictionary2, new JoinClause(JoinType.Inner, instance2, true, new JoinFilter(instance2, "PROJ_UID", instance), new JoinFilter(instance2, "WORKFLOW_INSTANCE_UID", instance)));
			QueryColumn.AddTo(dictionary, new QueryColumn("WORKFLOW_INSTANCE_UID", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("WORKFLOW_ENGINE_VERSION", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("ENTERPRISE_PROJECT_TYPE_UID", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("ENTERPRISE_PROJECT_TYPE_NAME", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("WORKFLOW_OWNER", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("WORKFLOW_ERROR", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("WORKFLOW_ERROR_RESPONSE_CODE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("WORKFLOW_CREATED_DATE", instance2));
			QueryColumn.AddTo(dictionary, new QueryColumn("PROJ_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("STAGE_UID", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("STAGE_STATUS", instance));
			QueryColumn.AddTo(dictionary, new QueryColumn("SUBMITTED_DATE", instance));
			int[] values = new int[5] { 1, 2, 3, 5, 6 };
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0}.{1} IS NOT NULL AND {2}.{3} in ({4})", instance2.Alias, "WORKFLOW_INSTANCE_UID", instance.Alias, "STAGE_STATUS", string.Join(", ", values));
			SelectQuery selectQuery = new SelectQuery(base.SessionProvider);
			selectQuery.QueryName = Name;
			selectQuery.MainTable = mainTable;
			selectQuery.BaseColumns = dictionary;
			selectQuery.BaseJoins = dictionary2;
			selectQuery.WhereClauseBuffer = stringBuilder;
			return selectQuery;
		}
	}

	internal sealed class SelectQueryTemplateProvider
	{
		private Func<DataStoreEnum, SelectQuery> TemplateMethod { get; set; }

		public static SelectQueryTemplateProvider GetInstance(Func<DataStoreEnum, SelectQuery> templateMethod)
		{
			return new SelectQueryTemplateProvider(templateMethod);
		}

		private SelectQueryTemplateProvider(Func<DataStoreEnum, SelectQuery> templateMethod)
		{
			TemplateMethod = templateMethod;
		}

		public SelectQuery GetTemplate(DataStoreEnum store)
		{
			return TemplateMethod(store);
		}
	}

	private const char SEPARATOR_CHAR = ',';

	private const string KEYS_ALIAS = "keys";

	private const string CFKEYS_ALIAS = "cfkeys";

	private const string LOOKUP_TABLE_VALUES_FILTER_EXPRESSION_TVF = "(case when {1}.CODE_VALUE is NULL then {1}.{2} else (select LTV1.{3} from [{0}].MSP_TVF_LOOKUP_TABLE_VALUES(@siteId) LTV1 where LTV1.LT_STRUCT_UID = {1}.CODE_VALUE) end)";

	private const string LOOKUP_TABLE_VALUES_FILTER_EXPRESSION_WITH_LCID_TVF = "(case when {1}.CODE_VALUE is NULL then {1}.{2} else (select LTV1.{3} from [{0}].MSP_TVF_LOOKUP_TABLE_VALUES(@siteId) LTV1 where LTV1.LT_STRUCT_UID = {1}.CODE_VALUE and LTV1.LCID = @LCID) end)";

	internal const string DateDiffLowPrecision = "d";

	private const int _lockTimeout = 1000;

	private const string _propertyUidColumnName = "MD_PROP_UID";

	private const string _propertyMdPropUidPrimaryColumnName = "MD_PROP_UID_PRIMARY";

	internal static readonly Guid AssignmentCustomFieldsFilterWithProjUid = new Guid("6121a50a-969a-4526-8042-bf17112f374f");

	private static Dictionary<Filter.FieldOperationType, FieldOperator> _fieldOperatorInfoLookup = InitializeFieldOperatorInfoLookup();

	internal static string DateDiffHighPrecision => "ss";

	public FilterDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	private static Dictionary<Filter.FieldOperationType, FieldOperator> InitializeFieldOperatorInfoLookup()
	{
		Dictionary<Filter.FieldOperationType, FieldOperator> dictionary = new Dictionary<Filter.FieldOperationType, FieldOperator>();
		dictionary.Add(Filter.FieldOperationType.Equal, new FieldEqualOperator());
		dictionary.Add(Filter.FieldOperationType.NotEqual, new FieldNotEqualOperator());
		dictionary.Add(Filter.FieldOperationType.GreaterThan, new FieldGreaterThanOperator());
		dictionary.Add(Filter.FieldOperationType.LessThan, new FieldLessThanOperator());
		dictionary.Add(Filter.FieldOperationType.GreaterThanEqual, new FieldGreaterThanEqualOperator());
		dictionary.Add(Filter.FieldOperationType.LessThanEqual, new FieldLessThanEqualOperator());
		dictionary.Add(Filter.FieldOperationType.Like, new FieldLikeOperator());
		dictionary.Add(Filter.FieldOperationType.NotLike, new FieldNotLikeOperator());
		dictionary.Add(Filter.FieldOperationType.Within, new FieldWithinOperator());
		dictionary.Add(Filter.FieldOperationType.NotWithin, new FieldNotWithinOperator());
		dictionary.Add(Filter.FieldOperationType.IsNull, new FieldIsNullOperator());
		dictionary.Add(Filter.FieldOperationType.IsNotNull, new FieldIsNotNullOperator());
		dictionary.Add(Filter.FieldOperationType.Contain, new FieldContainOperator());
		dictionary.Add(Filter.FieldOperationType.NotContain, new FieldNotContainOperatorInfo());
		return dictionary;
	}

	private void CreateFilter(QueryState queryState, Filter.IOperator op, SelectQuery query)
	{
		if (op is Filter.LogicalOperator logop)
		{
			CreateFilter(queryState, logop, query);
		}
		else if (op is Filter.FieldOperator fieldop)
		{
			CreateFilter(queryState, fieldop, query);
		}
	}

	private void CreateFilter(QueryState queryState, Filter.LogicalOperator logop, SelectQuery query)
	{
		if (logop.Operands.Count == 0)
		{
			return;
		}
		query.WhereClauseBuffer.Append(" ( ");
		for (int i = 0; i < logop.Operands.Count; i++)
		{
			if (i > 0)
			{
				switch (logop.Operation)
				{
				case Filter.LogicalOperationType.And:
					query.WhereClauseBuffer.Append(" AND ");
					break;
				case Filter.LogicalOperationType.Or:
					query.WhereClauseBuffer.Append(" OR ");
					break;
				}
			}
			if (logop.Operation == Filter.LogicalOperationType.Not)
			{
				query.WhereClauseBuffer.Append(" NOT ");
			}
			Filter.IOperator op = logop.Operands[i];
			CreateFilter(queryState, op, query);
		}
		query.WhereClauseBuffer.Append(" ) ");
	}

	private void CreateFilter(QueryState filterState, Filter.FieldOperator fieldop, SelectQuery query)
	{
		if (fieldop.Field is Filter.CustomField)
		{
			if (fieldop.MatchType == Filter.MatchType.MultiValueAll || fieldop.MatchType == Filter.MatchType.MultiValueAny)
			{
				CreateFilterForMultiValueCustomField(filterState, fieldop, query);
			}
			else
			{
				CreateFilterForCustomField(filterState, fieldop, query);
			}
		}
		else
		{
			CreateFilterForField(filterState, fieldop, query);
		}
	}

	private static string AppendCollation(string columnReference, CultureInfo culture)
	{
		string text;
		if ((text = culture.Name.ToLowerInvariant()) != null && text == "tr-tr")
		{
			return columnReference + " COLLATE TURKISH_CI_AS_KS_WS";
		}
		return columnReference;
	}

	private void CreateFilterForField(QueryState filterState, Filter.FieldOperator fieldop, SelectQuery query)
	{
		Filter.FieldBase field = fieldop.Field;
		FieldOperator fieldOperator = _fieldOperatorInfoLookup[fieldop.Operation];
		if (fieldop.Operands.Count != fieldOperator.ArgCount - 1)
		{
			throw new ArgumentException("Incorrect number of arguments supplied for this type of operator.");
		}
		object[] array = new object[fieldop.Operands.Count];
		for (int i = 0; i < fieldop.Operands.Count; i++)
		{
			SqlObjectReference columnParent = query.GetColumnParent(field.FieldName);
			string physicalTableName = ((columnParent != null) ? columnParent.ObjectName : string.Empty);
			array[i] = ConvertParameterValue(physicalTableName, (Filter.Field)field, fieldop.Operands[i]);
		}
		QueryColumn queryColumn = query.GetColumn(field.FieldName);
		if (queryColumn == null)
		{
			string physicalTableName2 = filterState.GetPhysicalTableName(field.TableName);
			SqlObjectReference sqlReferenceByObjectName = query.GetSqlReferenceByObjectName(physicalTableName2);
			queryColumn = new QueryColumn(field.FieldName, sqlReferenceByObjectName);
		}
		string text = queryColumn.ColumnReference;
		Type filterFieldDataType = filterState.GetFilterFieldDataType(fieldop.Field);
		if (filterFieldDataType == typeof(string))
		{
			text = AppendCollation(text, _dal.Context.LocaleCulture);
		}
		query.WhereClauseBuffer.AppendFormat("({0})", fieldOperator.CreateFilter(filterState, fieldop, text, array));
		query.AddWhereClauseReferencedColumn(queryColumn);
	}

	private void CreateFilterForCustomField(QueryState filterState, Filter.FieldOperator fieldop, SelectQuery query)
	{
		Filter.CustomField customField = (Filter.CustomField)fieldop.Field;
		FieldOperator fieldOperator = _fieldOperatorInfoLookup[fieldop.Operation];
		if (fieldop.Operands.Count != fieldOperator.ArgCount - 1)
		{
			throw new ArgumentException("Incorrect number of arguments supplied for this type of operator.");
		}
		object[] array = new object[fieldop.Operands.Count];
		for (int i = 0; i < fieldop.Operands.Count; i++)
		{
			array[i] = ConvertParameterValue(customField, fieldop.Operands[i]);
		}
		Guid key = new Guid(fieldop.Field.FieldName);
		if (!filterState.GetUsedFilterCriteriaCustomFieldTableName(key, out var tableName))
		{
			tableName = filterState.GetTableNameAlias();
			filterState.AddUsedFilterCriteriaCustomFieldTableName(key, tableName);
			SqlObjectReference instance = SqlObjectReference.GetInstance(_store, filterState.PrimaryCustomFieldTablePhysicalName, tableName, _dal);
			JoinFilter[] array2 = new JoinFilter[filterState.PrimaryTableKeyColumnNames.Length + 1];
			for (int j = 0; j < filterState.PrimaryTableKeyColumnNames.Length; j++)
			{
				array2[j] = new JoinFilter(instance, filterState.PrimaryTableKeyColumnNames[j], query.MainTable);
			}
			JoinFilter joinFilter = ((!(customField.TableName == "AssignmentCustomFields") && !(customField.TableName == "ResourceAssignmentCustomFields")) ? new JoinFilter(instance, "MD_PROP_UID", null, filterState.CreateParameter(new Guid(fieldop.Field.FieldName))) : new JoinFilter(instance, "MD_PROP_UID_PRIMARY", null, filterState.CreateParameter(new Guid(fieldop.Field.FieldName))));
			array2[array2.Length - 1] = joinFilter;
			query.AddJoin(new JoinClause(JoinType.LeftOuter, instance, isRequired: true, array2));
		}
		string text = GenerateCustomFieldFilterExpression(filterState, customField, tableName);
		if (customField.PropertyType == Filter.PropertyTypeEnum.TextValue)
		{
			text = AppendCollation(text, _dal.Context.LocaleCulture);
		}
		query.WhereClauseBuffer.AppendFormat("({0})", fieldOperator.CreateFilter(filterState, fieldop, text, array));
	}

	private string GenerateCustomFieldFilterExpression(QueryState filterState, Filter.CustomField customField, string cfTableAlias)
	{
		string format = "(case when {1}.CODE_VALUE is NULL then {1}.{2} else (select LTV1.{3} from [{0}].MSP_TVF_LOOKUP_TABLE_VALUES(@siteId) LTV1 where LTV1.LT_STRUCT_UID = {1}.CODE_VALUE) end)";
		string format2 = "(case when {1}.CODE_VALUE is NULL then {1}.{2} else (select LTV1.{3} from [{0}].MSP_TVF_LOOKUP_TABLE_VALUES(@siteId) LTV1 where LTV1.LT_STRUCT_UID = {1}.CODE_VALUE and LTV1.LCID = @LCID) end)";
		if (customField.PropertyType == Filter.PropertyTypeEnum.TextValue)
		{
			filterState.SetNamedParameterValue("@LCID", _dal.Context.LCID);
			return string.Format(format2, _store.GetSchemaName(_dal), cfTableAlias, "TEXT_VALUE", "LT_VALUE_FULL");
		}
		if (customField.PropertyType == Filter.PropertyTypeEnum.NumValue)
		{
			return string.Format(format, _store.GetSchemaName(_dal), cfTableAlias, "NUM_VALUE", "LT_VALUE_NUM");
		}
		if (customField.PropertyType == Filter.PropertyTypeEnum.DateValue)
		{
			return string.Format(format, _store.GetSchemaName(_dal), cfTableAlias, "DATE_VALUE", "LT_VALUE_DATE");
		}
		if (customField.PropertyType == Filter.PropertyTypeEnum.DurValue)
		{
			return string.Format(format, _store.GetSchemaName(_dal), cfTableAlias, "DUR_VALUE", "LT_VALUE_DUR");
		}
		return SelectQuery.GenerateReferenceExpressionText(cfTableAlias, customField.PropertyColumnName);
	}

	private void CreateFilterForMultiValueCustomField(QueryState filterState, Filter.FieldOperator fieldop, SelectQuery query)
	{
		if (fieldop.Operands.Count != 1 || fieldop.Operands[0] == null || fieldop.Operands[0].ToString().Length < 1 || (fieldop.Operation != Filter.FieldOperationType.Contain && fieldop.Operation != Filter.FieldOperationType.NotContain) || (fieldop.MatchType != Filter.MatchType.MultiValueAll && fieldop.MatchType != Filter.MatchType.MultiValueAny))
		{
			return;
		}
		Filter.CustomField customField = (Filter.CustomField)fieldop.Field;
		string[] array = fieldop.Operands[0].ToString().Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(',');
			}
			if (customField.PropertyType == Filter.PropertyTypeEnum.CodeValue)
			{
				stringBuilder.Append(filterState.CreateParameter(new Guid(array[i])));
			}
			else
			{
				stringBuilder.Append(filterState.CreateParameter(array[i]));
			}
		}
		SqlObjectReference instance = SqlObjectReference.GetInstance(query.MainTable.Store, filterState.PrimaryCustomFieldTablePhysicalName, _dal);
		string text = CreateJoinClause(instance.ReferenceName, query.MainTable.ReferenceName, filterState.PrimaryTableKeyColumnNames, filterState.PrimaryTableKeyColumnNames);
		string text2 = ((fieldop.Operation == Filter.FieldOperationType.Contain) ? string.Empty : "NOT ");
		string text3 = string.Format(CultureInfo.InvariantCulture, "{0} = {1}", new object[2]
		{
			SelectQuery.GenerateReferenceExpressionText(instance.ReferenceName, "MD_PROP_UID"),
			filterState.CreateParameter(new Guid(fieldop.Field.FieldName))
		});
		string text4 = ((customField.PropertyType != Filter.PropertyTypeEnum.CodeValue) ? string.Format(CultureInfo.InvariantCulture, "{0} in (SELECT ltv.{1} FROM [{2}].{3} AS ltv WHERE ltv.{1} = {0} AND ltv.{4} IN ({5}))", SelectQuery.GenerateReferenceExpressionText(instance.ReferenceName, "CODE_VALUE"), "LT_STRUCT_UID", query.MainTable.Store.GetSchemaName(_dal), "MSP_TVF_LOOKUP_TABLE_VALUES(@siteId)", "LT_VALUE_FULL", stringBuilder) : string.Format(CultureInfo.InvariantCulture, "{0} in ({1})", new object[2]
		{
			SelectQuery.GenerateReferenceExpressionText(instance.ReferenceName, "CODE_VALUE"),
			stringBuilder
		}));
		int num = ((fieldop.MatchType != Filter.MatchType.MultiValueAll) ? 1 : array.Length);
		query.WhereClauseBuffer.AppendFormat(CultureInfo.InvariantCulture, "{0}EXISTS (\r\n  SELECT {1}\r\n  FROM {2}\r\n  WHERE {3}\r\n    AND {4}\r\n    AND {5}\r\n  GROUP BY {1}\r\n  HAVING COUNT(*) >= {6}\r\n)", text2, "MD_PROP_UID", instance.FullObjectName, text, text3, text4, num);
	}

	private object ConvertValue(SqlDbType sqlDbType, object value)
	{
		if (value == null)
		{
			return DBNull.Value;
		}
		switch (sqlDbType)
		{
		case SqlDbType.Bit:
		{
			int result;
			return int.TryParse(value.ToString(), out result) ? (result == 1) : System.Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
		case SqlDbType.DateTime:
			try
			{
				uint num = System.Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				if (num == uint.MaxValue)
				{
					return DBNull.Value;
				}
				TextConverter textConverter = new TextConverter(_dal.Context);
				return textConverter.Date.ParseWinProjDateValue(num);
			}
			catch (InvalidCastException)
			{
				return System.Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			}
		case SqlDbType.UniqueIdentifier:
		{
			string text = value as string;
			if (!string.IsNullOrEmpty(text))
			{
				return new Guid(text);
			}
			if (text != null)
			{
				return DBNull.Value;
			}
			return (Guid)value;
		}
		default:
			return value;
		}
	}

	private object ConvertParameterValue(string physicalTableName, Filter.Field field, object value)
	{
		if (TryGetColumnTypeInfo(physicalTableName, field.FieldName, out var typeInfo))
		{
			if (value.GetType() == typeof(string) && !string.IsNullOrEmpty(typeInfo.userDefinedDataTypeName))
			{
				TextConverter textConverter = new TextConverter(_dal.Context);
				string s = (string)value;
				switch (typeInfo.userDefinedDataTypeName)
				{
				case "DURATION":
				{
					int num3 = textConverter.Duration.Parse(s);
					return num3;
				}
				case "PCT":
				{
					double num2 = textConverter.Percent.Parse(s);
					return num2;
				}
				case "UNITS":
				{
					double num = textConverter.Units.Parse(s);
					return num;
				}
				default:
					return ConvertValue(typeInfo.sqlDbType, value);
				}
			}
			return ConvertValue(typeInfo.sqlDbType, value);
		}
		return value;
	}

	private object ConvertParameterValue(Filter.CustomField custField, object value)
	{
		return ConvertValue(custField.PropertyType switch
		{
			Filter.PropertyTypeEnum.CodeValue => SqlDbType.UniqueIdentifier, 
			Filter.PropertyTypeEnum.DateValue => SqlDbType.DateTime, 
			Filter.PropertyTypeEnum.DurFmt => SqlDbType.TinyInt, 
			Filter.PropertyTypeEnum.DurValue => SqlDbType.Int, 
			Filter.PropertyTypeEnum.FlagValue => SqlDbType.Bit, 
			Filter.PropertyTypeEnum.NumValue => SqlDbType.Decimal, 
			Filter.PropertyTypeEnum.TextValue => SqlDbType.VarChar, 
			_ => SqlDbType.Variant, 
		}, value);
	}

	private static string CreateJoinClause(string table1, string table2, string[] tableColumns1, string[] tableColumns2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		if (tableColumns1.Length != tableColumns2.Length)
		{
			throw new ArgumentException();
		}
		for (int i = 0; i < tableColumns1.Length; i++)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(" AND ");
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}.{1} = {2}.{3}", table1, tableColumns1[i], table2, tableColumns2[i]);
		}
		return stringBuilder.ToString();
	}

	private static void RemoveUnreferencedTablesAndRelations(QueryState filterState, DataSet dataSet, Dictionary<string, List<string>> columnsPerTableSet)
	{
		for (int num = dataSet.Tables.Count - 1; num >= 0; num--)
		{
			DataTable dataTable = dataSet.Tables[num];
			if (!filterState.InstrumentQuery || !(dataTable.TableName == QueryState.InstrumentationTableName))
			{
				string physicalTableName = filterState.GetPhysicalTableName(dataTable.TableName);
				if (filterState.PrimaryCustomFieldTablePhysicalName != filterState.GetPhysicalTableName(dataTable.TableName))
				{
					if (!dataTable.ExtendedProperties.ContainsKey("Keep") && !columnsPerTableSet.ContainsKey(physicalTableName))
					{
						for (int num2 = dataTable.ParentRelations.Count - 1; num2 >= 0; num2--)
						{
							DataRelation dataRelation = dataTable.ParentRelations[num2];
							dataRelation.ChildKeyConstraint.Table.Constraints.Remove(dataRelation.ChildKeyConstraint);
							dataSet.Relations.Remove(dataRelation);
						}
						for (int num2 = dataTable.ChildRelations.Count - 1; num2 >= 0; num2--)
						{
							DataRelation dataRelation2 = dataTable.ChildRelations[num2];
							dataRelation2.ChildKeyConstraint.Table.Constraints.Remove(dataRelation2.ChildKeyConstraint);
							dataSet.Relations.Remove(dataRelation2);
						}
						dataSet.Tables.Remove(dataTable);
					}
					else
					{
						for (int num2 = dataTable.Columns.Count - 1; num2 >= 0; num2--)
						{
							DataColumn dataColumn = dataTable.Columns[num2];
							bool flag = false;
							List<string> value = null;
							if ((!columnsPerTableSet.TryGetValue(physicalTableName, out value) || !value.Contains(dataColumn.ColumnName)) && !dataColumn.ExtendedProperties.ContainsKey("Keep"))
							{
								for (int i = 0; i < dataTable.PrimaryKey.Length; i++)
								{
									if (dataTable.PrimaryKey[i] == dataColumn)
									{
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									for (int i = dataTable.ParentRelations.Count - 1; i >= 0; i--)
									{
										DataRelation dataRelation3 = dataTable.ParentRelations[i];
										DataColumn[] parentColumns = dataRelation3.ParentColumns;
										foreach (DataColumn dataColumn2 in parentColumns)
										{
											if (dataColumn2 == dataColumn)
											{
												dataRelation3.ChildKeyConstraint.Table.Constraints.Remove(dataRelation3.ChildKeyConstraint);
												dataSet.Relations.Remove(dataRelation3);
												break;
											}
										}
									}
									for (int i = dataTable.ChildRelations.Count - 1; i >= 0; i--)
									{
										DataRelation dataRelation4 = dataTable.ChildRelations[i];
										DataColumn[] childColumns = dataRelation4.ChildColumns;
										foreach (DataColumn dataColumn3 in childColumns)
										{
											if (dataColumn3 == dataColumn)
											{
												dataRelation4.ChildKeyConstraint.Table.Constraints.Remove(dataRelation4.ChildKeyConstraint);
												dataSet.Relations.Remove(dataRelation4);
												break;
											}
										}
									}
									dataTable.Columns.Remove(dataColumn);
								}
							}
						}
					}
				}
			}
		}
	}

	private void AddColumnsToCustomFieldsQuery(SelectQuery query, CustomFieldsQueryState queryState)
	{
		Dictionary<string, QueryColumn> customFieldTableQueryColumns = GetCustomFieldTableQueryColumns(query.MainTable);
		foreach (string key in customFieldTableQueryColumns.Keys)
		{
			QueryColumn.AddTo(query.Columns, query.GetColumn(key) ?? customFieldTableQueryColumns[key]);
		}
		QueryColumn.AddTo(query.Columns, query.GetColumn(queryState.KeyColumnName));
		if (query.UnionQuery != null)
		{
			AddColumnsToCustomFieldsQuery(query.UnionQuery, queryState);
		}
		if (!query.Columns.ContainsKey("PROJ_UID") && query.BaseColumns.ContainsKey("PROJ_UID"))
		{
			QueryColumn.AddTo(query.Columns, new QueryColumn("PROJ_UID", query.MainTable));
		}
	}

	private void AddJoinsToCustomFieldsQuery(SelectQuery query, string entityParamName, string mdPropUidParamName, CustomFieldsQueryState queryState)
	{
		QueryColumn column = query.GetColumn(queryState.KeyColumnName);
		query.AddJoin(new JoinClause(JoinType.Inner, SqlObjectReference.GetSubQueryInstance(_store, entityParamName, "ENTITIES", _dal), "Item", column.Parent, column.ColumnName), addToUnion: false);
		QueryColumn column2 = query.GetColumn("MD_PROP_UID");
		if (query.MainTable.Alias != "ENTITIES")
		{
			query.AddJoin(new JoinClause(JoinType.Inner, SqlObjectReference.GetSubQueryInstance(_store, mdPropUidParamName, "CFS", _dal), "Item", query.MainTable, column2.ColumnName), addToUnion: false);
		}
		else
		{
			query.AddJoin(new JoinClause(JoinType.Inner, SqlObjectReference.GetSubQueryInstance(_store, mdPropUidParamName, "CFS", _dal), "Item", SqlObjectReference.GetSubQueryInstance(_store, "MSP_TASK_CUSTOM_FIELD_VALUES", "CFV", _dal), column2.ColumnName), addToUnion: false);
		}
		if (query.UnionQuery != null)
		{
			AddJoinsToCustomFieldsQuery(query.UnionQuery, entityParamName, mdPropUidParamName, queryState);
		}
	}

	public void FillCustomFieldDataSet(CustomFieldsQueryState queryState)
	{
		SelectQuery instance = SelectQuery.GetInstance(queryState.Query, _dal);
		AddColumnsToCustomFieldsQuery(instance, queryState);
		string text = "@ProjUids";
		string text2 = "@EntUids";
		string text3 = "@MdPropUids";
		AddJoinsToCustomFieldsQuery(instance, text2, text3, queryState);
		if (queryState.CustomFieldFilterWithProjectUids)
		{
			if (instance.WhereClauseBuffer.Length > 0)
			{
				instance.WhereClauseBuffer.Append(" AND ");
			}
			instance.WhereClauseBuffer.AppendFormat("{0}.PROJ_UID IN (SELECT Item FROM {1})", instance.MainTable.Alias, text);
		}
		StringBuilder stringBuilder = new StringBuilder();
		instance.GenerateSelectText(stringBuilder);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = stringBuilder.ToString();
		sqlCommand.CommandType = CommandType.Text;
		SqlCommand sqlCommand2 = sqlCommand;
		if (queryState.CustomFieldFilterWithProjectUids)
		{
			sqlCommand2.Parameters.Add(CreateStoredProcedureTableParameter(text, DAL.SubDal.IEnumerableToSqlDataRecords(queryState.ProjectUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray"));
		}
		sqlCommand2.Parameters.Add(CreateStoredProcedureTableParameter(text2, DAL.SubDal.IEnumerableToSqlDataRecords(queryState.EntityUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray"));
		sqlCommand2.Parameters.Add(CreateStoredProcedureTableParameter(text3, DAL.SubDal.IEnumerableToSqlDataRecords(queryState.MdPropUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray"));
		bool queryFailed = false;
		DateTime utcNow = DateTime.UtcNow;
		try
		{
			ULS.SendTraceTag(3551955u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "FilterDal: Preparing to run the following custom fields SQL query: {0}", sqlCommand2.CommandText);
			FillDataTable(sqlCommand2, queryState.ToPopulate);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3551956u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "FilterDal: Exception encountered when running FilterDal query. Exception was {0}. Query was the following custom fields SQL query: {1}. StackTrace was: {2}", ex.GetMessageForULS(), sqlCommand2.CommandText, ex.StackTrace);
			queryFailed = true;
			throw new FilterException(sqlCommand2, ex);
		}
		finally
		{
			DateTime utcNow2 = DateTime.UtcNow;
			LogCustomFieldFilterDalPerformance(queryState, utcNow, utcNow2, queryFailed);
		}
	}

	private void LogCustomFieldFilterDalPerformance(CustomFieldsQueryState queryState, DateTime cfSQLQueryStart, DateTime cfSQLQueryEnd, bool queryFailed)
	{
		IEnumerable<Guid> enumerable = queryState.MdPropUids.Select(delegate(Guid mdPropUid)
		{
			Guid? localCFMdPropUidFromSeconaryUid = CustomFields.GetLocalCFMdPropUidFromSeconaryUid(mdPropUid);
			return (!localCFMdPropUidFromSeconaryUid.HasValue) ? mdPropUid : localCFMdPropUidFromSeconaryUid.Value;
		}).Distinct();
		int num = 0;
		int num2 = 0;
		foreach (Guid item in enumerable)
		{
			if (CustomFields.IsLocalCustomField(item))
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		ProjectCustomFieldFilterDalPerformanceLog.WriteLog(_dal.Context.CorrelationId, _dal.Context.SiteId, _dal.Context.Site.Url, num, num2, cfSQLQueryStart, cfSQLQueryEnd, queryFailed);
		LogFilterDalQueryToGeneva("CustomFieldDataSet", "CustomFields", (int)(cfSQLQueryEnd - cfSQLQueryStart).TotalMilliseconds, queryFailed);
	}

	private void LogFilterDalQueryToGeneva(string dataSetName, string primaryTableLogicalName, int latencyMs, bool queryFailed)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		string operationIdSuffix = dataSetName + primaryTableLogicalName;
		QosErrorType errorType = (QosErrorType)(queryFailed ? 2 : 0);
		string errorCode = (queryFailed ? "Exception" : "Success");
		GenevaLogger.LogGenevaEvent(_dal.Context, SPFeatureId.Project_FilterDal, operationIdSuffix, latencyMs, errorType, errorCode);
	}

	private void LogInstrumentedQuery(QueryState queryState, bool queryFailed)
	{
		if (queryState.InstrumentQuery)
		{
			DataTable dataTable = queryState.DataSet.Tables[QueryState.InstrumentationTableName];
			if (dataTable != null && dataTable.Rows != null && dataTable.Rows.Count > 0)
			{
				int num = (int)dataTable.Rows[0]["DURATION"];
				ULS.SendTraceTag(24155393u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "FilterDal: Security checks for {0} took {1} milliseconds", queryState.PrimaryTableLogicalName, num);
				LogFilterDalQueryToGeneva(queryState.DataSet.DataSetName, queryState.PrimaryTableLogicalName + "_Security", num, queryFailed);
			}
		}
	}

	private bool CheckIfNeedTempTable(QueryState queryState)
	{
		if (!Flighting.IsFlightEnabled(_dal.Context, ExpFeatureId.ProjectServer_CheckTempTableIsNeedInFilterDal) || !string.IsNullOrEmpty(queryState.KeysTableName) || ((queryState.UsesResourceTables || queryState.UsesProjectTables) && (queryState.PermUid.HasValue || queryState.UseEntityUids)) || (queryState.SelectedColumnsPerQueryTableSet != null && queryState.SelectedColumnsPerQueryTableSet.Keys.Count > 1) || (queryState.Filter.Options != null && !queryState.Filter.Options.HasDefaultValues()))
		{
			ULS.SendTraceTag(17883598u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "FilterDal: Temporary Table is Required");
			return true;
		}
		ULS.SendTraceTag(17883599u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "FilterDal: Temporary Table is not Required");
		return false;
	}

	public void FillDataSet(QueryState queryState)
	{
		StringBuilder stringBuilder = new StringBuilder();
		PrepareSqlQueryParameters(queryState, out var claimsParamName, out var resParamName, out var permParamName, out var viewParamName, out var entityParamName);
		bool flag = false;
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag2 = CheckIfNeedTempTable(queryState);
		string localTempTableName = queryState.GetLocalTempTableName();
		SqlObjectReference subQueryInstance = SqlObjectReference.GetSubQueryInstance(_store, localTempTableName, "keys", _dal);
		if (flag2)
		{
			stringBuilder.Append("SET NOCOUNT ON\r\n\r\n");
			if (queryState.GenerateTimeStampsInKeysQuery)
			{
				stringBuilder.Append("DECLARE @date1 datetime = GETUTCDATE()\r\n\r\n");
			}
			GenerateKeysTempTableText(stringBuilder, queryState, localTempTableName, claimsParamName, resParamName, permParamName, viewParamName, entityParamName);
			if (queryState.GenerateTimeStampsInKeysQuery)
			{
				stringBuilder.Append("DECLARE @date2 datetime = GETUTCDATE()\r\n\r\n");
			}
			stringBuilder.Append("\r\nSET NOCOUNT OFF\r\n\r\n");
		}
		foreach (string key in queryState.SelectedColumnsPerQueryTableSet.Keys)
		{
			SelectQuery selectQuery;
			if (key == queryState.PrimaryTablePhysicalName)
			{
				selectQuery = queryState.Factory.CreateQuery(QueryType.PrimaryTable);
				if (flag2)
				{
					selectQuery.AddJoin(new JoinClause(JoinType.Inner, subQueryInstance, selectQuery.MainTable, queryState.PrimaryTableKeyColumnNames));
				}
				if (!string.IsNullOrEmpty(queryState.KeysTableName) || !flag2)
				{
					AddFilterClause(selectQuery, queryState, resParamName);
				}
			}
			else if (key == queryState.PrimaryCustomFieldTablePhysicalName)
			{
				bool flag3 = queryState.UsedCustomFieldList.Count > 0;
				flag = flag || flag3;
				string localTempTableName2 = queryState.GetLocalTempTableName();
				selectQuery = queryState.Factory.CreateQuery(QueryType.CustomFieldsTable);
				AddJoinsToCustomFieldsQuery(selectQuery, queryState, subQueryInstance, queryState.PrimaryCustomFieldTablePhysicalName, flag3, localTempTableName2);
				selectQuery.IsDistinct = true;
				if (flag3)
				{
					GenerateUsedCustomFieldKeysTempTableAndQueryParameters(stringBuilder, queryState, localTempTableName2, subQueryInstance.Store);
					stringBuilder2.AppendFormat("\r\ndrop TABLE {0}", localTempTableName2);
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(queryState.KeysTableName))
				{
					subQueryInstance = SqlObjectReference.GetSubQueryInstance(_store, queryState.KeysTableName, "keys", _dal);
				}
				selectQuery = queryState.Factory.CreateQuery(QueryType.KeysTable, subQueryInstance);
				Dictionary<string, JoinClause> joins = CreatePhysicalJoinsIncompleteTreeWithKeysTableAsRoot(queryState, subQueryInstance);
				Dictionary<string, JoinClause> dictionary = new Dictionary<string, JoinClause>();
				FindUsedJoins(SqlObjectReference.GetInstance(_store, key, _dal), subQueryInstance, joins, dictionary);
				foreach (JoinClause value in dictionary.Values)
				{
					selectQuery.AddJoin(value);
				}
			}
			PrepareCommonPartsForSingleSelectQuery(queryState, key, subQueryInstance, selectQuery, flag2);
			selectQuery.GenerateSelectText(stringBuilder);
			stringBuilder.AppendLine();
		}
		if (flag2)
		{
			if (queryState.GenerateTimeStampsInKeysQuery)
			{
				stringBuilder.Append("\r\nSELECT DATEDIFF (millisecond, @date1, @date2) AS DURATION");
			}
			stringBuilder.AppendFormat("\r\ndrop TABLE {0}", localTempTableName);
		}
		if (flag)
		{
			stringBuilder.AppendFormat("{0}", stringBuilder2.ToString());
		}
		RemoveUnreferencedTablesAndRelations(queryState, queryState.DataSet, queryState.SelectedColumnsPerQueryTableSet);
		queryState.Command.CommandText = stringBuilder.ToString();
		queryState.Command.CommandType = CommandType.Text;
		bool queryFailed = false;
		DateTime utcNow = DateTime.UtcNow;
		try
		{
			ULS.SendTraceTag(3551957u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "FilterDal: Preparing to run the following SQL query: {0}", queryState.Command.CommandText);
			if (queryState.BatchRequest != null)
			{
				queryState.BatchResults = queryState.BatchRequest.RequestExecuteDataSet<BatchResultForQuery<DataSet>>(queryState.Command, queryState.ReturnedLogicalTableNames, null, null, queryState.DataSet);
			}
			else
			{
				FillTypedDataSet(queryState.DataSet, queryState.ReturnedLogicalTableNames, queryState.Command, queryState.EnforceTypedDataSetConstraints, "FilterDAL: " + queryState.PrimaryTableLogicalName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3551958u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "FilterDal: Exception encountered when running FilterDal query. Exception was {0}. Query was the following SQL query: {1}. StackTrace was: {2}", ex.GetMessageForULS(), queryState.Command.CommandText, ex.StackTrace);
			queryFailed = true;
			throw new FilterException(queryState.Command, ex);
		}
		finally
		{
			DateTime utcNow2 = DateTime.UtcNow;
			LogFilterDalPerformance(queryState, utcNow, utcNow2, queryFailed);
		}
	}

	private void LogFilterDalPerformance(QueryState queryState, DateTime sqlQueryStart, DateTime sqlQueryEnd, bool queryFailed)
	{
		int pServerSideFiltersCount = 0;
		if (queryState.Filter.Criteria is Filter.LogicalOperator logicalOperator)
		{
			pServerSideFiltersCount = logicalOperator.Operands.Count;
		}
		else if (queryState.Filter.Criteria is Filter.FieldOperator fieldOperator)
		{
			pServerSideFiltersCount = fieldOperator.Operands.Count;
		}
		int num = 0;
		int num2 = 0;
		foreach (Guid key in queryState.UsedFilterCriteriaCustomFieldTableNames.Keys)
		{
			if (CustomFields.IsLocalCustomField(key))
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		int num3 = 0;
		int num4 = 0;
		foreach (Guid usedCustomField in queryState.UsedCustomFieldList)
		{
			if (CustomFields.IsLocalCustomField(usedCustomField))
			{
				num3++;
			}
			else
			{
				num4++;
			}
		}
		Guid pViewUid = ((queryState.Filter != null && queryState.Filter.FilterViewUID.HasValue) ? queryState.Filter.FilterViewUID.Value : Guid.Empty);
		ProjectFilterDalPerformanceLog.WriteLog(_dal.Context.CorrelationId, _dal.Context.SiteId, _dal.Context.Site.Url, pViewUid, queryState.DataSet.DataSetName, queryState.PrimaryTableLogicalName, queryState.Filter.Fields.Count, pServerSideFiltersCount, num, num2, num3, num4, sqlQueryStart, sqlQueryEnd, queryFailed);
		LogFilterDalQueryToGeneva(queryState.DataSet.DataSetName, queryState.PrimaryTableLogicalName, (int)(sqlQueryEnd - sqlQueryStart).TotalMilliseconds, queryFailed);
		LogInstrumentedQuery(queryState, queryFailed);
	}

	private void PrepareSqlQueryParameters(QueryState filterState, out string claimsParamName, out string resParamName, out string permParamName, out string viewParamName, out string entityParamName)
	{
		claimsParamName = "null";
		resParamName = "null";
		permParamName = "null";
		viewParamName = "null";
		entityParamName = "null";
		if (filterState.UsesResourceTables || filterState.UsesProjectTables || filterState.Filter.FilterTableName == "ResourceAssignment")
		{
			claimsParamName = "@Claims";
			IEnumerable<SqlDataRecord> parameterValue = DAL.SubDal.IEnumerableToSqlDataRecords(filterState.EncodedClaims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L));
			filterState.Command.Parameters.Add(CreateStoredProcedureTableParameter(claimsParamName, parameterValue, "UniqueStringArray"));
			resParamName = "@ResUid";
			filterState.Command.Parameters.Add(new SqlParameter(resParamName, filterState.ResUid));
		}
		if (filterState.PermUid.HasValue)
		{
			permParamName = "@PermUid";
			filterState.Command.Parameters.Add(new SqlParameter(permParamName, filterState.PermUid.Value));
		}
		if (filterState.UseEntityUids)
		{
			entityParamName = "@EntUids";
			filterState.Command.Parameters.Add(new SqlParameter(entityParamName, filterState.EntityUids));
		}
		if (filterState.Filter.FilterViewUID.HasValue)
		{
			viewParamName = "@ViewUid";
			filterState.Command.Parameters.Add(new SqlParameter(viewParamName, filterState.Filter.FilterViewUID.Value));
		}
	}

	private static void PrepareCommonPartsForSingleSelectQuery(QueryState queryState, string queryMainTableName, SqlObjectReference keysTable, SelectQuery query, bool isTempTableRequired)
	{
		if (isTempTableRequired)
		{
			string[] primaryTableKeyColumnNames = queryState.PrimaryTableKeyColumnNames;
			foreach (string text in primaryTableKeyColumnNames)
			{
				if (!query.BaseColumns.ContainsKey(text))
				{
					query.BaseColumns.Add(text, new QueryColumn(text, keysTable));
				}
			}
			string[] primaryTableJoinsUsedColumnNames = queryState.PrimaryTableJoinsUsedColumnNames;
			foreach (string text2 in primaryTableJoinsUsedColumnNames)
			{
				if (!query.BaseColumns.ContainsKey(text2))
				{
					query.BaseColumns.Add(text2, new QueryColumn(text2, keysTable));
				}
			}
		}
		foreach (JoinClause value2 in query.CustomJoins.Values)
		{
			JoinFilter[] joinFilters = value2.JoinFilters;
			foreach (JoinFilter joinFilter in joinFilters)
			{
				query.AddBaseColumn(new QueryColumn(joinFilter.TableColumnName, joinFilter.Table), ignoreIfExists: true);
			}
		}
		List<string> list = queryState.SelectedColumnsPerQueryTableSet[queryMainTableName];
		foreach (string item in list)
		{
			query.AddColumn(item);
		}
		if (!queryState.OrderByColumnsPerQueryTableSet.TryGetValue(queryMainTableName, out var value))
		{
			return;
		}
		foreach (Filter.FieldBase item2 in value)
		{
			query.AddOrderByColumn(item2.FieldName, item2.SortOrder);
		}
	}

	private void GenerateKeysTempTableText(StringBuilder queryBuffer, QueryState queryState, string keysTempTableName, string claimsParamName, string resParamName, string permParamName, string viewParamName, string entityParamName)
	{
		SelectKeysQuery selectKeysQuery = queryState.Factory.CreateQuery(QueryType.KeysTempTable) as SelectKeysQuery;
		if (queryState.UsesResourceTables)
		{
			SqlObjectReference columnParent = selectKeysQuery.GetColumnParent("RES_UID");
			if (queryState.PermUid.HasValue)
			{
				SqlObjectReference subQueryInstance = SqlObjectReference.GetSubQueryInstance(_store, string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_WEB_FN_SEC_GetAllResourcesResCanViewByViewID(@siteId, {1}, {2}, {3}, {4})", _store.GetSchemaName(_dal), claimsParamName, resParamName, permParamName, viewParamName), "perm", _dal);
				selectKeysQuery.AddBaseColumn(new QueryColumn("RES_UID", subQueryInstance), ignoreIfExists: true);
				selectKeysQuery.AddJoin(new JoinClause(JoinType.Inner, subQueryInstance, "RES_UID", columnParent));
			}
			if (queryState.UseEntityUids)
			{
				selectKeysQuery.AddJoin(new JoinClause(JoinType.Inner, SqlObjectReference.GetSubQueryInstance(_store, string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_Utility_ConvertGuidListToTable({1})", new object[2]
				{
					_store.GetSchemaName(_dal),
					entityParamName
				}), "LT", _dal), "TokenVal", columnParent, "RES_UID"));
			}
		}
		else if (queryState.UsesProjectTables && queryState.Filter.FilterTableName != "ResourceAssignment")
		{
			SqlObjectReference columnParent2 = selectKeysQuery.GetColumnParent("PROJ_UID");
			if (queryState.PermUid.HasValue)
			{
				SqlObjectReference subQueryInstance2 = SqlObjectReference.GetSubQueryInstance(_store, string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_WEB_FN_SEC_GetAllProjectsResCanViewByViewID(@siteId, {1}, {2}, {3}, {4})", _store.GetSchemaName(_dal), claimsParamName, resParamName, permParamName, viewParamName), "perm", _dal);
				selectKeysQuery.AddBaseColumn(new QueryColumn("PROJ_UID", subQueryInstance2), ignoreIfExists: true);
				selectKeysQuery.AddJoin(new JoinClause(JoinType.Inner, subQueryInstance2, "PROJ_UID", columnParent2));
			}
			if (queryState.UseEntityUids)
			{
				selectKeysQuery.AddJoin(new JoinClause(JoinType.Inner, SqlObjectReference.GetSubQueryInstance(_store, string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_Utility_ConvertGuidListToTable({1})", new object[2]
				{
					_store.GetSchemaName(_dal),
					entityParamName
				}), "LT", _dal), "TokenVal", columnParent2, "PROJ_UID"));
				if (queryState.PrimaryTablePhysicalName.Equals("Task"))
				{
					SqlObjectReference columnParent3 = selectKeysQuery.GetColumnParent("TASK_EXT_PROJ_UID");
					if (selectKeysQuery.WhereClauseBuffer.Length > 0)
					{
						selectKeysQuery.WhereClauseBuffer.Append(" AND ");
					}
					selectKeysQuery.WhereClauseBuffer.AppendFormat("({1}.TASK_EXT_PROJ_UID IS NULL OR NOT {1}.TASK_EXT_PROJ_UID IN (SELECT TokenVal FROM [{0}].MSP_FN_Utility_ConvertGuidListToTable({2})))", _store.GetSchemaName(_dal), columnParent3.ReferenceName, entityParamName);
				}
			}
		}
		else if (queryState.Filter.FilterTableName == "ResourceAssignment")
		{
			SqlObjectReference columnParent4 = selectKeysQuery.GetColumnParent("RES_UID");
			if (queryState.PermUid.HasValue)
			{
				SqlObjectReference subQueryInstance3 = SqlObjectReference.GetSubQueryInstance(_store, string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_WEB_FN_SEC_GetAllResourcesResCanViewByViewID(@siteId, {1}, {2}, {3}, {4})", _store.GetSchemaName(_dal), claimsParamName, resParamName, permParamName, viewParamName), "perm", _dal);
				selectKeysQuery.AddBaseColumn(new QueryColumn("RES_UID", subQueryInstance3), ignoreIfExists: true);
				selectKeysQuery.AddJoin(new JoinClause(JoinType.Inner, subQueryInstance3, "RES_UID", columnParent4));
			}
			if (queryState.UseEntityUids)
			{
				selectKeysQuery.AddJoin(new JoinClause(JoinType.Inner, SqlObjectReference.GetSubQueryInstance(_store, string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_FN_Utility_ConvertGuidListToTable({1})", new object[2]
				{
					_store.GetSchemaName(_dal),
					entityParamName
				}), "LT", _dal), "TokenVal", columnParent4, "RES_UID"));
			}
		}
		if (string.IsNullOrEmpty(queryState.KeysTableName))
		{
			AddFilterClause(selectKeysQuery, queryState, resParamName);
		}
		string[] primaryTableKeyColumnNames = queryState.PrimaryTableKeyColumnNames;
		foreach (string columnName in primaryTableKeyColumnNames)
		{
			selectKeysQuery.AddColumn(columnName);
		}
		string[] primaryTableJoinsUsedColumnNames = queryState.PrimaryTableJoinsUsedColumnNames;
		foreach (string columnName2 in primaryTableJoinsUsedColumnNames)
		{
			selectKeysQuery.AddColumn(columnName2);
		}
		if (queryState.Filter.Options != null && !queryState.Filter.Options.HasDefaultValues())
		{
			string primaryTablePhysicalName = queryState.PrimaryTablePhysicalName;
			if (!queryState.OrderByColumnsPerQueryTableSet.ContainsKey(primaryTablePhysicalName))
			{
				throw new NotSupportedException("Constructing a query with filter options Top and/or Skip and no OrderBy field is not supported as results cannot be guaranteed to be consistent.");
			}
			foreach (Filter.FieldBase item in queryState.OrderByColumnsPerQueryTableSet[primaryTablePhysicalName])
			{
				selectKeysQuery.AddOrderByColumn(item.FieldName, item.SortOrder);
			}
		}
		selectKeysQuery.GenerateQueryFilledKeysTemplTable(queryBuffer, keysTempTableName, queryState.GetColumnDefinitionsForKeysTempTable(selectKeysQuery.Columns));
	}

	private void AddFilterClause(SelectQuery query, QueryState queryState, string resParamName)
	{
		if (queryState.Filter.Criteria != null)
		{
			Dictionary<string, JoinClause> dictionary = CreatePhysicalJoinsIncompleteTreeWithKeysTableAsRoot(queryState, query.MainTable, overrideIsRequired: true, newIsRequired: false);
			foreach (JoinClause value in dictionary.Values)
			{
				query.AddJoin(value);
			}
			if (query.WhereClauseBuffer.Length > 0)
			{
				query.WhereClauseBuffer.Append(" AND ");
			}
			CreateFilter(queryState, queryState.Filter.Criteria, query);
		}
		if (queryState.FilterByRBS)
		{
			SqlObjectReference columnParent = query.GetColumnParent("RES_UID");
			query.AddJoin(new JoinClause(JoinType.Inner, SqlObjectReference.GetInstance(_store, string.Format(CultureInfo.InvariantCulture, "[{0}].MSP_WEB_FN_SEC_GetResourcesManagedByResID(@siteId, {1}, -1)", new object[2]
			{
				_store.GetSchemaName(_dal),
				resParamName
			}), "RBSFilter", _dal), "RES_UID", columnParent));
		}
	}

	private void AddJoinsToCustomFieldsQuery(SelectQuery query, QueryState queryState, SqlObjectReference keysTable, string queryName, bool useCfKeysTable, string cfKeysTempTableName)
	{
		if (queryName == AssignmentCustomFieldsViewQuery.ViewName)
		{
			string[] columnNames = new string[2] { "ASSN_UID", "PROJ_UID" };
			SqlObjectReference instance = SqlObjectReference.GetInstance(query.MainTable.Store, "placeholder", "A", _dal);
			query.AddJoin(new JoinClause(JoinType.Inner, keysTable, query.MainTable, columnNames), addToUnion: false);
			SelectQuery selectQuery = query;
			while (selectQuery != null && selectQuery.UnionQuery != null)
			{
				selectQuery.UnionQuery.AddJoin(new JoinClause(JoinType.Inner, keysTable, instance, columnNames), addToUnion: false);
				if (!SPKillSwitch.IsActivated(AssignmentCustomFieldsFilterWithProjUid, "11/22/2017", "Project_AssignmentCustomFieldsFilterWithProjUid") && selectQuery.UnionQuery.WhereClauseBuffer.Length > 0)
				{
					selectQuery.UnionQuery.WhereClauseBuffer.AppendFormat(" AND {0}.PROJ_UID IN (SELECT PROJ_UID FROM {1}) ", query.MainTable.Alias, keysTable.ObjectName);
				}
				selectQuery = selectQuery.UnionQuery;
			}
		}
		else if (queryName == ResourcePlanAssignmentCustomFieldsViewQuery.ViewName)
		{
			SqlObjectReference sqlReferenceByReferenceName = query.GetSqlReferenceByReferenceName("PLANASSN");
			query.AddJoin(new JoinClause(JoinType.Inner, keysTable, sqlReferenceByReferenceName, new string[2] { "RES_UID", "PROJ_UID" }));
		}
		else
		{
			query.AddJoin(new JoinClause(JoinType.Inner, keysTable, query.MainTable, queryState.PrimaryTableKeyColumnNames));
		}
		if (useCfKeysTable)
		{
			query.AddJoin(new JoinClause(JoinType.Inner, SqlObjectReference.GetInstance(query.MainTable.Store, cfKeysTempTableName, "cfkeys", _dal), "MD_PROP_UID", query.MainTable, isRequired: true));
		}
	}

	private void GenerateUsedCustomFieldKeysTempTableAndQueryParameters(StringBuilder queryBuffer, QueryState queryState, string cfKeysTempTableName, DataStoreEnum store)
	{
		queryBuffer.AppendFormat("CREATE TABLE {0} ({1} uniqueidentifier) {2}", cfKeysTempTableName, "MD_PROP_UID", Environment.NewLine);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("(");
		for (int i = 0; i < queryState.UsedCustomFieldList.Count; i++)
		{
			string text = queryState.CreateParameter(queryState.UsedCustomFieldList[i]);
			if (i > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(text);
			queryBuffer.AppendFormat(CultureInfo.InvariantCulture, "INSERT INTO {0} ({1}) VALUES ({2}) \r\n", new object[3] { cfKeysTempTableName, "MD_PROP_UID", text });
		}
		stringBuilder.Append(")");
		queryBuffer.AppendFormat(CultureInfo.InvariantCulture, "INSERT INTO {0} ({1}) \r\n   SELECT {2} FROM [{5}].{3} WHERE {1} IN {4} \r\n", cfKeysTempTableName, "MD_PROP_UID", "MD_PROP_UID_SECONDARY", SqlObjectReference.EnsureObjectIsTVF("MSP_CUSTOM_FIELDS", _dal), stringBuilder.ToString(), store.GetSchemaName(_dal));
		StoreBasedTableNameProvider storeBasedTableNameProvider = new StoreBasedTableNameProvider((!queryState.UnderlyingStore.HasValue) ? DataStoreEnum.PublishedStore : queryState.UnderlyingStore.Value, _dal);
		queryBuffer.AppendFormat(CultureInfo.InvariantCulture, "INSERT INTO {0} ({2}) \r\n   SELECT DISTINCT {2} FROM {3} WHERE {1} IN {4} \r\n", cfKeysTempTableName, "MD_PROP_UID_SECONDARY", "MD_PROP_UID", SqlObjectReference.EnsureObjectIsTVF(SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(store.GetSchemaName(_dal), storeBasedTableNameProvider["MSP_PROJECT_CUSTOM_FIELDS"]), _dal), stringBuilder.ToString());
		queryBuffer.AppendFormat(CultureInfo.InvariantCulture, "INSERT INTO {0} ({1}) \r\n   SELECT DISTINCT {2} FROM [{3}].{4} WHERE {1} IN {5} \r\n", cfKeysTempTableName, "MD_PROP_UID", "MD_PROP_UID_SECONDARY", store.GetSchemaName(_dal), SqlObjectReference.EnsureObjectIsTVF("MSP_PROJECT_CUSTOM_FIELDS", _dal), stringBuilder.ToString());
		queryBuffer.AppendLine();
	}

	private Dictionary<string, JoinClause> CreatePhysicalJoinsIncompleteTreeWithKeysTableAsRoot(QueryState queryState, SqlObjectReference newRootTable)
	{
		return CreatePhysicalJoinsIncompleteTreeWithKeysTableAsRoot(queryState, newRootTable, overrideIsRequired: false, newIsRequired: false);
	}

	private Dictionary<string, JoinClause> CreatePhysicalJoinsIncompleteTreeWithKeysTableAsRoot(QueryState queryState, SqlObjectReference newRootTable, bool overrideIsRequired, bool newIsRequired)
	{
		Dictionary<string, JoinClause> dictionary = new Dictionary<string, JoinClause>();
		if (queryState.Joins == null)
		{
			return dictionary;
		}
		string primaryTableLogicalName = queryState.PrimaryTableLogicalName;
		JoinClause[] joins = queryState.Joins;
		foreach (JoinClause joinClause in joins)
		{
			SqlObjectReference instance = SqlObjectReference.GetInstance(newRootTable.Store, queryState.GetPhysicalTableName(joinClause.Table.ObjectName), _dal);
			JoinFilter[] array = new JoinFilter[joinClause.JoinFilters.Length];
			for (int j = 0; j < array.Length; j++)
			{
				JoinFilter joinFilter = joinClause.JoinFilters[j];
				array[j] = new JoinFilter(referencedTable: (!(joinFilter.ReferencedTable.ObjectName == primaryTableLogicalName)) ? SqlObjectReference.GetInstance(newRootTable.Store, queryState.GetPhysicalTableName(joinFilter.ReferencedTable.ObjectName), _dal) : newRootTable, table: instance, tableColumnName: joinFilter.TableColumnName, comparisonOperator: joinFilter.ComparisonOperator, referencedTableColumnName: joinFilter.ReferencedTableColumnName);
			}
			bool isRequired = (overrideIsRequired ? newIsRequired : joinClause.IsRequired);
			JoinClause.AddTo(dictionary, new JoinClause(joinClause.JoinType, instance, isRequired, array));
		}
		return dictionary;
	}

	private static void FindUsedJoins(SqlObjectReference table, SqlObjectReference rootTable, Dictionary<string, JoinClause> joins, Dictionary<string, JoinClause> usedJoins)
	{
		if (table.ReferenceName == rootTable.ReferenceName || usedJoins.ContainsKey(table.ReferenceName))
		{
			return;
		}
		if (!joins.TryGetValue(table.ReferenceName, out var value))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Join '{0}' is missing from provided joins.", new object[1] { table.ReferenceName }));
		}
		foreach (SqlObjectReference referencedTable in value.ReferencedTables)
		{
			FindUsedJoins(referencedTable, rootTable, joins, usedJoins);
		}
		JoinClause.AddTo(usedJoins, value);
	}

	public static Dictionary<string, QueryColumn> GetCustomFieldTableQueryColumns(SqlObjectReference tbl)
	{
		Dictionary<string, QueryColumn> dictionary = new Dictionary<string, QueryColumn>();
		QueryColumn.AddTo(dictionary, new QueryColumn("CUSTOM_FIELD_UID", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_UID", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("MD_PROP_ID", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("FIELD_TYPE_ENUM", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("FLAG_VALUE", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("DUR_VALUE", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("NUM_VALUE", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("DUR_FMT", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("DATE_VALUE", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("CODE_VALUE", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("TEXT_VALUE", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("INDICATOR_VALUE", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_DATE", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("MOD_DATE", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("CREATED_REV_COUNTER", tbl));
		QueryColumn.AddTo(dictionary, new QueryColumn("MOD_REV_COUNTER", tbl));
		return dictionary;
	}
}
