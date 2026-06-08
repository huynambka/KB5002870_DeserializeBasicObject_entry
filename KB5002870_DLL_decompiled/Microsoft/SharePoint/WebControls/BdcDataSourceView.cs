using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class BdcDataSourceView : DataSourceView, IStateManager
{
	private const int MaxSampleRows = 20;

	private const string BDFilterNameParameter = "BDFilterName";

	private const string BDFilterValueParameter = "BDFilterValue";

	private BdcDataSource associatedDataSource;

	private HttpContext httpContext;

	private bool trackingViewState;

	private ParameterCollection selectParameters;

	private ParameterCollection filterParameters;

	private ParameterCollection sourceEntityParameters;

	private string sortExpression;

	private StateBag stateBag;

	private ILobSystemInstance associatedLobSystemInstance;

	private bool enabled;

	private bool showSampleData;

	private bool returnedAnyData;

	private EntityInstanceCollection parentEntityInstances;

	private string selectCommand;

	private string insertCommand;

	private string updateCommand;

	private string deleteCommand;

	private SPList _list;

	private ILobSystemInstance LobSystem
	{
		get
		{
			if (associatedLobSystemInstance == null)
			{
				CheckEntityProperties();
				IEntity entity = GetEntity(EntityName);
				if (entity == null)
				{
					throw new InvalidOperationException(SPResource.GetString("BDCDataSourceEntityInValid"));
				}
				ILobSystem lobSystem = ((IDataClass)entity).GetLobSystem();
				INamedLobSystemInstanceDictionary lobSystemInstances = lobSystem.GetLobSystemInstances();
				if (lobSystemInstances != null)
				{
					associatedLobSystemInstance = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances)[LobSystemInstanceName];
				}
			}
			return associatedLobSystemInstance;
		}
	}

	public string MetadataFile
	{
		get
		{
			object obj = ViewState["MetadataFile"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["MetadataFile"] = value;
		}
	}

	public string LobSystemInstanceName
	{
		get
		{
			object obj = ViewState["LobSystemInstanceName"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["LobSystemInstanceName"] = value;
		}
	}

	public string EntityNamespace
	{
		get
		{
			object obj = ViewState["EntityNamespace"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["EntityNamespace"] = value;
		}
	}

	public string EntityName
	{
		get
		{
			object obj = ViewState["Entity"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Entity"] = value;
		}
	}

	public long EntityId
	{
		get
		{
			object obj = ViewState["EntityId"];
			if (obj == null)
			{
				return 0L;
			}
			return (long)obj;
		}
		set
		{
			ViewState["EntityId"] = value;
		}
	}

	public string FinderName
	{
		get
		{
			object obj = ViewState["FinderName"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["FinderName"] = value;
		}
	}

	public string SpecificFinderName
	{
		get
		{
			object obj = ViewState["SpecificFinderName"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["SpecificFinderName"] = value;
		}
	}

	public string AssociationName
	{
		get
		{
			object obj = ViewState["Association"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Association"] = value;
		}
	}

	public object[] ItemIDs
	{
		get
		{
			return (object[])ViewState["ItemID"];
		}
		set
		{
			ViewState["ItemID"] = value;
		}
	}

	public int MaxRows
	{
		get
		{
			object obj = ViewState["MaxRows"];
			if (obj != null)
			{
				return (int)obj;
			}
			return 0;
		}
		set
		{
			ViewState["MaxRows"] = value;
		}
	}

	public BdcDataSourceMode Mode
	{
		get
		{
			object obj = ViewState["Mode"];
			if (obj != null)
			{
				return (BdcDataSourceMode)obj;
			}
			return BdcDataSourceMode.List;
		}
		set
		{
			ViewState["Mode"] = value;
		}
	}

	public bool Enabled
	{
		get
		{
			return enabled;
		}
		set
		{
			enabled = value;
		}
	}

	public bool ShowSampleData
	{
		get
		{
			return showSampleData;
		}
		set
		{
			showSampleData = value;
		}
	}

	public bool ReturnedAnyData => returnedAnyData;

	public ICollection<IEntityInstance> ParentEntityInstances
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			if (parentEntityInstances == null)
			{
				parentEntityInstances = new EntityInstanceCollection();
			}
			return (ICollection<IEntityInstance>)parentEntityInstances;
		}
	}

	public ParameterCollection SelectParameters
	{
		get
		{
			if (selectParameters == null)
			{
				selectParameters = new ParameterCollection();
				selectParameters.ParametersChanged += SelectParametersChangedEventHandler;
				if (trackingViewState)
				{
					((IStateManager)selectParameters).TrackViewState();
				}
			}
			return selectParameters;
		}
	}

	public ParameterCollection FilterParameters
	{
		get
		{
			if (filterParameters == null)
			{
				filterParameters = new ParameterCollection();
				filterParameters.ParametersChanged += SelectParametersChangedEventHandler;
				if (trackingViewState)
				{
					((IStateManager)filterParameters).TrackViewState();
				}
			}
			return filterParameters;
		}
	}

	public ParameterCollection SourceEntityParameters
	{
		get
		{
			if (sourceEntityParameters == null)
			{
				sourceEntityParameters = new ParameterCollection();
				sourceEntityParameters.ParametersChanged += SelectParametersChangedEventHandler;
				if (trackingViewState)
				{
					((IStateManager)sourceEntityParameters).TrackViewState();
				}
			}
			return sourceEntityParameters;
		}
	}

	public string Sort
	{
		get
		{
			return sortExpression;
		}
		set
		{
			sortExpression = value;
		}
	}

	public override bool CanDelete => false;

	public override bool CanInsert => false;

	public override bool CanUpdate => false;

	public override bool CanPage => false;

	public override bool CanSort => false;

	private StateBag ViewState
	{
		get
		{
			if (stateBag == null)
			{
				stateBag = new StateBag();
				if (trackingViewState)
				{
					((IStateManager)stateBag).TrackViewState();
				}
			}
			return stateBag;
		}
	}

	public string SelectCommand
	{
		get
		{
			return selectCommand;
		}
		set
		{
			selectCommand = value;
		}
	}

	public string InsertCommand
	{
		get
		{
			return insertCommand;
		}
		set
		{
			insertCommand = value;
		}
	}

	public string UpdateCommand
	{
		get
		{
			return updateCommand;
		}
		set
		{
			updateCommand = value;
		}
	}

	public string DeleteCommand
	{
		get
		{
			return deleteCommand;
		}
		set
		{
			deleteCommand = value;
		}
	}

	public SPList List
	{
		get
		{
			return _list;
		}
		set
		{
			_list = value;
		}
	}

	public IDataSource DataSource => associatedDataSource;

	private bool IsTrackingViewState => trackingViewState;

	bool IStateManager.IsTrackingViewState => IsTrackingViewState;

	public BdcDataSourceView(BdcDataSource owner, string name, HttpContext context)
		: base(owner, name)
	{
		enabled = true;
		associatedDataSource = owner;
		httpContext = context;
	}

	public IEnumerable Select(DataSourceSelectArguments arguments)
	{
		return ExecuteSelect(arguments);
	}

	public void OpenConnection()
	{
		if (LobSystem.CurrentConnection == null)
		{
			LobSystem.OpenConnection();
		}
	}

	public void CloseConnection()
	{
		if (LobSystem.CurrentConnection != null)
		{
			LobSystem.CloseConnection();
		}
	}

	private void TrackViewState()
	{
		trackingViewState = true;
		if (stateBag != null)
		{
			((IStateManager)stateBag).TrackViewState();
		}
		if (selectParameters != null)
		{
			((IStateManager)selectParameters).TrackViewState();
		}
	}

	private object SaveViewState()
	{
		object[] array = new object[1] { (stateBag != null) ? ((IStateManager)stateBag).SaveViewState() : null };
		if (array[0] == null)
		{
			return null;
		}
		return array;
	}

	private void LoadViewState(object savedState)
	{
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			if (array[0] != null)
			{
				((IStateManager)ViewState).LoadViewState(array[0]);
			}
		}
	}

	protected override int ExecuteInsert(IDictionary values)
	{
		if (IsModeCUDIncompatible())
		{
			return 0;
		}
		CheckRequiredParameters(Mode);
		IEntity entity = GetEntity(EntityName);
		if (entity != null)
		{
			IView specificFinderView = entity.GetSpecificFinderView(SpecificFinderName);
			if (specificFinderView != null)
			{
				IFieldValueDictionary defaultValues = specificFinderView.GetDefaultValues();
				BdcClientUtil.FillValues(specificFinderView, defaultValues, values);
				entity.CreateWithFields(defaultValues, LobSystem);
				return 1;
			}
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceSystemInstanceNameInValid"));
		}
		throw new InvalidOperationException(SPResource.GetString("BDCDataSourceEntityInValid"));
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		if (!Enabled && !ShowSampleData)
		{
			return null;
		}
		CheckRequiredParameters(Mode);
		IEntity entity = GetEntity(EntityName);
		return GetEntityInstances(entity, Mode);
	}

	protected override int ExecuteUpdate(IDictionary keys, IDictionary values, IDictionary oldValues)
	{
		if (IsModeCUDIncompatible())
		{
			return 0;
		}
		CheckRequiredParameters(Mode);
		IEntityInstance temporaryEntityInstance = GetTemporaryEntityInstance(keys);
		if (temporaryEntityInstance != null)
		{
			BdcClientUtil.FillValues(((IFieldValueDictionary)temporaryEntityInstance).ViewDefinition, (IFieldValueDictionary)(object)temporaryEntityInstance, values);
			temporaryEntityInstance.Update();
			return 1;
		}
		throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewCannotFindInstanceToUpdate"));
	}

	protected override int ExecuteDelete(IDictionary keys, IDictionary oldValues)
	{
		if (IsModeCUDIncompatible())
		{
			return 0;
		}
		CheckRequiredParameters(Mode);
		IEntityInstance temporaryEntityInstance = GetTemporaryEntityInstance(keys);
		if (temporaryEntityInstance != null)
		{
			temporaryEntityInstance.Delete();
			return 1;
		}
		throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewCannotFindInstanceToDelete"));
	}

	private bool IsModeCUDIncompatible()
	{
		if (!Enabled || ShowSampleData)
		{
			return true;
		}
		if (Mode != BdcDataSourceMode.Item && Mode != BdcDataSourceMode.List)
		{
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewCreateUpdateDeleteModeIncompatibility"));
		}
		return false;
	}

	private IEntityInstance GetTemporaryEntityInstance(IDictionary keys)
	{
		IEntityInstance val = null;
		IEntity entity = GetEntity(EntityName);
		if (ItemIDs != null && ItemIDs.Length > 0)
		{
			return FindOne(entity, ItemIDs);
		}
		if (keys != null && keys.Values != null && keys.Values.Count > 0)
		{
			ICollection values = keys.Values;
			object[] array = new object[values.Count];
			keys.Values.CopyTo(array, 0);
			return FindOne(entity, array);
		}
		return null;
	}

	private IEntity GetEntity(string entity)
	{
		//IL_003f: Expected O, but got Unknown
		IEntity val = null;
		IMetadataCatalog metadataCatalog = BdcClientUtil.MetadataCatalog;
		if (EntityId > 0)
		{
			DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog = metadataCatalog as DatabaseBackedMetadataCatalog;
			IEntity val2 = null;
			try
			{
				IMetadataObject byId = databaseBackedMetadataCatalog.GetById((uint)EntityId, typeof(IEntity));
				val2 = (IEntity)(object)((byId is IEntity) ? byId : null);
			}
			catch (MetadataObjectNotFoundException ex)
			{
				MetadataObjectNotFoundException ex2 = ex;
				ULS.SendTraceTag(1717909873u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "IEntity could not  be retrieved using the MetadataObjectId. EntityId: " + EntityId.ToString(CultureInfo.InvariantCulture) + ". Error: " + ((object)ex2).ToString());
			}
			if (val2 != null && ((IDataClass)val2).Namespace == EntityNamespace && ((IMetadataStruct)val2).Name == entity)
			{
				val = val2;
			}
		}
		if (val == null)
		{
			val = BdcClientUtil.MetadataCatalog.GetEntity(EntityNamespace, entity);
		}
		return val;
	}

	private void SelectParametersChangedEventHandler(object o, EventArgs e)
	{
		OnDataSourceViewChanged(EventArgs.Empty);
	}

	private void CheckRequiredParameters(BdcDataSourceMode effectiveMode)
	{
		switch (effectiveMode)
		{
		case BdcDataSourceMode.List:
			CheckListParameters();
			break;
		case BdcDataSourceMode.Item:
			CheckItemParameters();
			break;
		case BdcDataSourceMode.AssociationList:
			CheckAssociationParameters();
			break;
		}
	}

	private void CheckListParameters()
	{
		CheckEntityProperties();
		CheckMaxRowsProperty();
		if (!ShowSampleData)
		{
			CheckFinderProperty();
		}
	}

	private void CheckItemParameters()
	{
		CheckEntityProperties();
		if (!ShowSampleData)
		{
			CheckItemIdProperty();
			CheckSpecificFinderProperty();
		}
	}

	private void CheckAssociationParameters()
	{
		CheckEntityProperties();
		if (!ShowSampleData)
		{
			CheckAssociationProperty();
		}
		CheckMaxRowsProperty();
	}

	private void CheckMaxRowsProperty()
	{
		if (MaxRows != 0 && MaxRows < 1)
		{
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewMaxRowOutOfRange"));
		}
	}

	private void CheckFinderProperty()
	{
		if (string.IsNullOrEmpty(FinderName))
		{
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewNullOrEmptyFinderName"));
		}
	}

	private void CheckSpecificFinderProperty()
	{
		if (string.IsNullOrEmpty(SpecificFinderName))
		{
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewNullOrEmptySpecificFinderName"));
		}
	}

	private void CheckEntityProperties()
	{
		if (string.IsNullOrEmpty(EntityNamespace))
		{
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewEntityNamespaceInValid"));
		}
		if (string.IsNullOrEmpty(EntityName))
		{
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewEntityNameInValid"));
		}
		if (string.IsNullOrEmpty(LobSystemInstanceName))
		{
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceSystemInstanceNameInValid"));
		}
	}

	private void CheckItemIdProperty()
	{
		if (ItemIDs == null && ParentEntityInstances.Count == 0)
		{
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewItemIdInvalid"));
		}
	}

	private void CheckAssociationProperty()
	{
		if (string.IsNullOrEmpty(AssociationName))
		{
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewAssociationNameInvalid"));
		}
	}

	private IEnumerable GetEntityInstances(IEntity entity, BdcDataSourceMode effectiveMode)
	{
		return effectiveMode switch
		{
			BdcDataSourceMode.List => GetList(entity), 
			BdcDataSourceMode.Item => GetItem(entity), 
			BdcDataSourceMode.AssociationList => GetAssociationList(entity), 
			_ => null, 
		};
	}

	private void SetFilters(IFilterCollection filterCollection)
	{
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected O, but got Unknown
		Dictionary<string, IFilter> dictionary = new Dictionary<string, IFilter>(((IReadOnlyCollection<IFilter>)(object)filterCollection).Count);
		foreach (IFilter item in (IEnumerable<IFilter>)filterCollection)
		{
			dictionary.Add(((IMetadataStruct)item.FilterDescriptor).Name, item);
		}
		List<BusinessDataParameter> list = new List<BusinessDataParameter>();
		foreach (Parameter selectParameter in SelectParameters)
		{
			if (!dictionary.TryGetValue(selectParameter.Name, out var value))
			{
				continue;
			}
			BusinessDataParameter businessDataParameter = selectParameter as BusinessDataParameter;
			if (businessDataParameter == null)
			{
				businessDataParameter = new BusinessDataParameter();
				businessDataParameter.Name = selectParameter.Name;
				businessDataParameter.DefaultValue = selectParameter.DefaultValue;
				businessDataParameter.Operator = FilterOperator.Equals;
			}
			else if (value is WildcardFilter)
			{
				string text = businessDataParameter.DefaultValue;
				switch (businessDataParameter.Operator)
				{
				case FilterOperator.Contains:
					text = "*" + text + "*";
					break;
				case FilterOperator.StartsWith:
					text += "*";
					break;
				case FilterOperator.EndsWith:
					text = "*" + text;
					break;
				}
				businessDataParameter.DefaultValue = text;
			}
			list.Add(businessDataParameter);
		}
		foreach (BusinessDataParameter item2 in list)
		{
			IUserInputFilter val = (IUserInputFilter)dictionary[item2.Name];
			if (val is WildcardFilter wildcardFilter)
			{
				wildcardFilter.SystemIndependentValue = item2.DefaultValue;
			}
			else if (val is ComparisonFilter comparisonFilter)
			{
				Type valueType = comparisonFilter.GetValueType();
				try
				{
					comparisonFilter.Value = BdcClientUtil.ChangeType(item2.DefaultValue, valueType, CultureInfo.CurrentCulture);
				}
				catch (InvalidCastException ex)
				{
					LogInvalidQueryValue(ex, (IFilter)(object)val, valueType, item2.DefaultValue);
				}
				catch (FormatException ex2)
				{
					LogInvalidQueryValue(ex2, (IFilter)(object)val, valueType, item2.DefaultValue);
				}
				catch (OverflowException ex3)
				{
					LogInvalidQueryValue(ex3, (IFilter)(object)val, valueType, item2.DefaultValue);
				}
			}
			else if (val is EqualsFilter equalsFilter)
			{
				Type valueType2 = equalsFilter.GetValueType();
				try
				{
					equalsFilter.Value = BdcClientUtil.ChangeType(item2.DefaultValue, valueType2, CultureInfo.CurrentCulture);
				}
				catch (InvalidCastException ex4)
				{
					LogInvalidQueryValue(ex4, (IFilter)(object)val, valueType2, item2.DefaultValue);
				}
				catch (FormatException ex5)
				{
					LogInvalidQueryValue(ex5, (IFilter)(object)val, valueType2, item2.DefaultValue);
				}
				catch (OverflowException ex6)
				{
					LogInvalidQueryValue(ex6, (IFilter)(object)val, valueType2, item2.DefaultValue);
				}
			}
		}
		int maxRows = MaxRows;
		if (maxRows == 0)
		{
			return;
		}
		foreach (IFilter item3 in (IEnumerable<IFilter>)filterCollection)
		{
			if (item3 is LimitFilter limitFilter)
			{
				limitFilter.Value = (uint)Math.Min(Math.Max(0, maxRows), 200);
			}
		}
	}

	private void LogInvalidQueryValue(Exception ex, IFilter filter, Type filterValueType, string filterValue)
	{
		ULS.SendTraceTag(2002937209u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Unable to convert query value '" + filterValue + "' to type " + filterValueType.FullName + " for the '" + ((IMetadataStruct)filter.FilterDescriptor).Name + "' filter of the '" + EntityName + "' entity." + ((ex == null) ? "" : (" Exception was: " + ex.ToString())));
	}

	private IEnumerable GetList(IEntity entity)
	{
		IEnumerable result = null;
		ULS.SendTraceTag(2002937444u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Entering BDCDataSourceView::GetList");
		if (ShowSampleData && (SelectParameters.Count == 0 || HasComplexFieldsWithoutRenderers(entity)))
		{
			return GetSampleData(entity, 20);
		}
		string text = FinderName;
		if (string.IsNullOrEmpty(text))
		{
			text = ((IMetadataStruct)BdcClientUtil.GetDefaultMethod(entity, (MethodInstanceType)1)).Name;
		}
		IMethodInstance val = ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)entity).GetMethodInstances())[text];
		IFilterCollection filters = val.GetFilters();
		SetFilters(filters);
		IEntityInstanceEnumerator val2 = null;
		try
		{
			val2 = entity.FindFiltered(filters, text, LobSystem);
			result = GetDataView(val2);
		}
		finally
		{
			if (val2 != null)
			{
				((ICloseable)val2).Close();
			}
		}
		ULS.SendTraceTag(2002937702u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Leaving BDCDataSourceView::GetList");
		return result;
	}

	private IEnumerable GetSampleData(IEntity entity, int numberOfRows)
	{
		DataTable dataTable = new DataTable(((IMetadataStruct)entity).Name);
		dataTable.Locale = CultureInfo.CurrentCulture;
		IView bdcView = GetBdcView(entity);
		foreach (IField item in (IEnumerable<IField>)bdcView.Fields)
		{
			Type type = GetFieldType(item);
			if (type.IsGenericType && !type.ContainsGenericParameters)
			{
				Type genericTypeDefinition = type.GetGenericTypeDefinition();
				if (genericTypeDefinition == typeof(Nullable<>))
				{
					type = type.GetGenericArguments()[0];
				}
			}
			if (IsComplexType(type))
			{
				type = typeof(string);
			}
			dataTable.Columns.Add(item.Name, type);
		}
		for (int i = 0; i < numberOfRows; i++)
		{
			DataRow dataRow = dataTable.NewRow();
			foreach (DataColumn column in dataTable.Columns)
			{
				switch (Type.GetTypeCode(column.DataType))
				{
				case TypeCode.SByte:
				case TypeCode.Byte:
				case TypeCode.Int16:
				case TypeCode.UInt16:
				case TypeCode.Int32:
				case TypeCode.UInt32:
				case TypeCode.Int64:
				case TypeCode.UInt64:
					dataRow[column] = i % 128;
					break;
				case TypeCode.Single:
				case TypeCode.Double:
					dataRow[column] = 1.2345 * (double)i;
					break;
				case TypeCode.Decimal:
					dataRow[column] = 1.01m * (decimal)i;
					break;
				case TypeCode.Boolean:
					dataRow[column] = i % 2 == 0;
					break;
				case TypeCode.String:
				{
					IField val = null;
					string text = column.ColumnName;
					foreach (IField item2 in (IEnumerable<IField>)bdcView.Fields)
					{
						if (string.Equals(item2.Name, column.ColumnName, StringComparison.Ordinal))
						{
							val = item2;
							break;
						}
					}
					if (val != null)
					{
						text = BdcClientUtil.GetLocalizedName(val);
					}
					dataRow[column] = text + " " + i.ToString(CultureInfo.CurrentUICulture);
					break;
				}
				case TypeCode.DateTime:
					dataRow[column] = DateTime.Now;
					break;
				default:
					if (column.DataType == typeof(Guid))
					{
						dataRow[column] = Guid.NewGuid();
					}
					else
					{
						dataRow[column] = DBNull.Value;
					}
					break;
				}
			}
			dataTable.Rows.Add(dataRow);
		}
		return new DataView(dataTable);
	}

	private IEntityInstance FindOne(IEntity entity, object[] userValues)
	{
		string text = SpecificFinderName;
		if (string.IsNullOrEmpty(text))
		{
			text = ((IMetadataStruct)BdcClientUtil.GetDefaultMethod(entity, (MethodInstanceType)2)).Name;
		}
		return BdcClientUtil.FindEntity(entity, text, userValues, LobSystem);
	}

	private IEnumerable GetItem(IEntity entity)
	{
		IEnumerable result = null;
		if (ShowSampleData && ((ParentEntityInstances.Count == 0 && ItemIDs == null) || HasComplexFieldsWithoutRenderers(entity)))
		{
			result = GetSampleData(entity, 1);
		}
		else
		{
			IEntityInstance val = ((ParentEntityInstances.Count != 1) ? FindOne(entity, ItemIDs) : ((List<IEntityInstance>)(object)parentEntityInstances)[0]);
			if (val != null)
			{
				if (!string.IsNullOrEmpty(SpecificFinderName) && ((IFieldValueDictionary)val).ViewDefinition.Name != SpecificFinderName)
				{
					val = val.SwitchView(SpecificFinderName);
				}
				DataTable entityAsFormattedDataTable = val.EntityAsFormattedDataTable;
				ULS.SendTraceTag(2002937709u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "BDCDataSourceView::GetItem returning a table with rowcount = " + entityAsFormattedDataTable.Rows.Count);
				result = new DataView(entityAsFormattedDataTable);
			}
		}
		return result;
	}

	private IEnumerable GetAssociationList(IEntity entity)
	{
		IEnumerable enumerable = null;
		IAssociation val = null;
		val = ((!string.IsNullOrEmpty(AssociationName)) ? ((IReadOnlyDictionary<string, IAssociation>)(object)entity.GetDestinationAssociations())[AssociationName] : BdcClientUtil.GetDefaultAssociation(entity));
		if (ShowSampleData)
		{
			return GetSampleData(entity, 20);
		}
		if (ParentEntityInstances.Count == 0)
		{
			INamedEntityDictionary val2 = ((IReadOnlyDictionary<string, INamedEntityDictionary>)(object)LobSystem.GetEntities())[EntityNamespace];
			IOrderedDictionary values = SourceEntityParameters.GetValues(httpContext, associatedDataSource);
			foreach (DictionaryEntry item2 in values)
			{
				string[] userValues = new string[1] { item2.Value.ToString() };
				IEntityInstance item = FindOne(((IReadOnlyDictionary<string, IEntity>)(object)val2)[item2.Key.ToString()], userValues);
				ParentEntityInstances.Add(item);
			}
		}
		IFilterCollection filters = ((IMethodInstance)val).GetFilters();
		SetFilters(filters);
		IEntityInstanceEnumerator val3 = null;
		try
		{
			val3 = entity.FindAssociated(parentEntityInstances, val, filters, LobSystem);
			return GetDataView(val3);
		}
		finally
		{
			if (val3 != null)
			{
				((ICloseable)val3).Close();
			}
		}
	}

	private IEnumerable GetDataView(IEntityInstanceEnumerator entityInstanceDataReader)
	{
		DataTable dataTable = null;
		DataView dataView = null;
		if (entityInstanceDataReader != null)
		{
			EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(entityInstanceDataReader, createSerializedIdColumn: true);
			dataTable = entityDataTableAdapter.EntitiesAsDataTable;
			SPContext current = SPContext.Current;
			if (current != null)
			{
				SPWeb web = current.Web;
				if (web != null)
				{
					CultureInfo cultureInfo = null;
					SPRegionalSettings regionalSettings = web.RegionalSettings;
					if (regionalSettings != null)
					{
						try
						{
							cultureInfo = CultureInfo.GetCultureInfo((int)regionalSettings.CollationLCID);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1664514409u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Invalid SPWeb culture settings. Error was: {0}", ex.ToString());
						}
					}
					if (cultureInfo == null)
					{
						cultureInfo = web.Locale;
					}
					if (cultureInfo != null)
					{
						dataTable.Locale = cultureInfo;
					}
				}
			}
			dataView = new DataView(dataTable);
			dataView.RowFilter = GetFilterExpression(dataView.Table);
			if (!string.IsNullOrEmpty(Sort))
			{
				try
				{
					dataView.Sort = Sort;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(2002937720u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Invalid sorting expression '{0}'. Error was: {1}", Sort, ex2.ToString());
				}
			}
		}
		else
		{
			DataTable dataTable2 = new DataTable();
			dataTable2.Locale = CultureInfo.InvariantCulture;
			dataView = new DataView(dataTable2);
		}
		ULS.SendTraceTag(2002937721u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "BDCDataSourceView::GetDataView returning a table with rowcount = " + dataView.Table.Rows.Count);
		returnedAnyData = dataView.Table.Rows.Count > 0;
		return dataView;
	}

	private void LogInvalidFilterValue(Exception ex, DataColumn column, string filterValue)
	{
		ULS.SendTraceTag(2002937957u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Unable to convert filter value '" + filterValue + "' to type " + column.DataType.FullName + " for the '" + column.ColumnName + "' field of the '" + EntityName + "' entity." + ((ex == null) ? "" : (" Exception was: " + ex.ToString())));
	}

	private IView GetBdcView(IEntity entity)
	{
		IView val = null;
		switch (Mode)
		{
		case BdcDataSourceMode.AssociationList:
		{
			IAssociation val2 = null;
			if (string.IsNullOrEmpty(AssociationName))
			{
				val2 = BdcClientUtil.GetDefaultAssociation(entity);
			}
			else
			{
				INamedAssociationDictionary destinationAssociations = entity.GetDestinationAssociations();
				val2 = ((IReadOnlyDictionary<string, IAssociation>)(object)destinationAssociations)[AssociationName];
			}
			return entity.GetAssociationView(val2);
		}
		case BdcDataSourceMode.Item:
			if (string.IsNullOrEmpty(SpecificFinderName))
			{
				return entity.GetDefaultSpecificFinderView();
			}
			return entity.GetSpecificFinderView(SpecificFinderName);
		case BdcDataSourceMode.List:
			if (string.IsNullOrEmpty(FinderName))
			{
				IMethodInstance defaultMethod = BdcClientUtil.GetDefaultMethod(entity, (MethodInstanceType)1);
				return entity.GetFinderView(((IMetadataStruct)defaultMethod).Name);
			}
			return entity.GetFinderView(FinderName);
		default:
			throw new InvalidOperationException("Unknown data mode: " + Mode);
		}
	}

	private bool HasComplexFieldsWithoutRenderers(IEntity entity)
	{
		foreach (IField item in (IEnumerable<IField>)GetBdcView(entity).Fields)
		{
			if (IsComplexType(GetFieldType(item)) && !BdcClientUtil.HasRenderer(item))
			{
				return true;
			}
		}
		return false;
	}

	private static Type GetFieldType(IField field)
	{
		return field.TypeDescriptor.GetParameter().TypeReflector.GetDotNetType(field.TypeDescriptor);
	}

	private static bool IsComplexType(Type type)
	{
		TypeCode typeCode = Type.GetTypeCode(type);
		if (typeCode == TypeCode.Object)
		{
			if (type != typeof(Guid))
			{
				return type != typeof(byte[]);
			}
			return false;
		}
		return typeCode == TypeCode.Empty;
	}

	void IStateManager.LoadViewState(object savedState)
	{
		LoadViewState(savedState);
	}

	object IStateManager.SaveViewState()
	{
		return SaveViewState();
	}

	void IStateManager.TrackViewState()
	{
		TrackViewState();
	}

	private string GetFilterExpression(DataTable table)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Parameter filterParameter in FilterParameters)
		{
			DataColumn dataColumn = table.Columns[filterParameter.Name];
			if (dataColumn == null)
			{
				continue;
			}
			FilterOperator filterOperator = ((filterParameter is BusinessDataParameter businessDataParameter) ? businessDataParameter.Operator : FilterOperator.Equals);
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(" AND ");
			}
			string value = EscapeFilterColumnName(filterParameter.Name);
			string text = filterParameter.DefaultValue;
			DateTime result;
			if (text == null)
			{
				switch (filterOperator)
				{
				case FilterOperator.Equals:
				case FilterOperator.LessEq:
					stringBuilder.Append(value).Append(" IS NULL");
					break;
				case FilterOperator.NotEquals:
				case FilterOperator.Greater:
					stringBuilder.Append(value).Append(" IS NOT NULL");
					break;
				case FilterOperator.Less:
					return "0=1";
				}
			}
			else if ((filterOperator == FilterOperator.Equals || filterOperator == FilterOperator.NotEquals) && dataColumn.DataType == typeof(DateTime) && DateTime.TryParse(text, DateTimeFormatInfo.CurrentInfo, DateTimeStyles.None, out result))
			{
				TimeSpan timeOfDay = result.TimeOfDay;
				DateTime date = ((timeOfDay.Seconds != 0 || timeOfDay.Milliseconds != 0) ? result.AddSeconds(1.0) : ((timeOfDay.Ticks == 0) ? result.AddDays(1.0) : result.AddMinutes(1.0)));
				if (filterOperator == FilterOperator.Equals)
				{
					stringBuilder.Append(value).Append(">='").Append(FilterConversions.DateToString(result))
						.Append("' AND ")
						.Append(value)
						.Append("<'")
						.Append(FilterConversions.DateToString(date))
						.Append('\'');
				}
				else
				{
					stringBuilder.Append('(').Append(value).Append("<'")
						.Append(FilterConversions.DateToString(result))
						.Append("' OR ")
						.Append(value)
						.Append(">='")
						.Append(FilterConversions.DateToString(date))
						.Append("')");
				}
			}
			else
			{
				if ((filterOperator == FilterOperator.Contains || filterOperator == FilterOperator.EndsWith || filterOperator == FilterOperator.StartsWith) && dataColumn.DataType != typeof(string))
				{
					continue;
				}
				try
				{
					switch (Type.GetTypeCode(dataColumn.DataType))
					{
					case TypeCode.SByte:
					case TypeCode.Byte:
					case TypeCode.Int16:
					case TypeCode.UInt16:
					case TypeCode.Int32:
					case TypeCode.UInt32:
					case TypeCode.Int64:
					case TypeCode.UInt64:
					case TypeCode.Single:
					case TypeCode.Double:
					case TypeCode.Decimal:
					{
						object obj = Convert.ChangeType(text, dataColumn.DataType, CultureInfo.CurrentCulture);
						text = Convert.ToString(obj, CultureInfo.InvariantCulture);
						goto IL_0464;
					}
					case TypeCode.Char:
						if (text.Length == 1)
						{
							text = ((int)text[0]).ToString(CultureInfo.InvariantCulture);
							goto IL_0464;
						}
						LogInvalidFilterValue(null, dataColumn, text);
						return "0=1";
					case TypeCode.Boolean:
						text = (Convert.ToBoolean(text, CultureInfo.CurrentCulture) ? "0" : "1");
						goto IL_0464;
					case TypeCode.DateTime:
					{
						DateTime date2 = Convert.ToDateTime(text, CultureInfo.CurrentCulture);
						text = "'" + FilterConversions.DateToString(date2) + "'";
						goto IL_0464;
					}
					case TypeCode.String:
						text = EscapeFilterExpressionLiteral(text);
						switch (filterOperator)
						{
						case FilterOperator.Contains:
							text = "%" + text + "%";
							break;
						case FilterOperator.StartsWith:
							text += "%";
							break;
						case FilterOperator.EndsWith:
							text = "%" + text;
							break;
						}
						text = "'" + text + "'";
						goto IL_0464;
					case TypeCode.Object:
						if (dataColumn.DataType == typeof(Guid))
						{
							text = "'" + new Guid(text).ToString("D") + "'";
							goto IL_0464;
						}
						break;
					case TypeCode.Empty:
					case TypeCode.DBNull:
					case (TypeCode)17:
						break;
					}
				}
				catch (InvalidCastException ex)
				{
					LogInvalidFilterValue(ex, dataColumn, text);
					return "0=1";
				}
				catch (FormatException ex2)
				{
					LogInvalidFilterValue(ex2, dataColumn, text);
					return "0=1";
				}
				catch (OverflowException ex3)
				{
					LogInvalidFilterValue(ex3, dataColumn, text);
					return "0=1";
				}
			}
			continue;
			IL_0464:
			stringBuilder.Append(value).Append(FilterOperatorString(filterOperator)).Append(text);
		}
		return stringBuilder.ToString();
	}

	private static string EscapeFilterColumnName(string str)
	{
		return "[" + str.Replace("]", "\\]") + "]";
	}

	private static string EscapeFilterExpressionLiteral(string str)
	{
		StringBuilder stringBuilder = new StringBuilder(str.Length);
		foreach (char c in str)
		{
			if (c == '\'' || c == '%' || c == '*' || c == '[' || c == ']')
			{
				stringBuilder.Append('[').Append(c).Append(']');
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private static string FilterOperatorString(FilterOperator op)
	{
		switch (op)
		{
		case FilterOperator.Equals:
			return "=";
		case FilterOperator.Less:
			return "<";
		case FilterOperator.LessEq:
			return "<=";
		case FilterOperator.Greater:
			return ">";
		case FilterOperator.GreaterEq:
			return ">=";
		case FilterOperator.NotEquals:
			return "<>";
		case FilterOperator.StartsWith:
		case FilterOperator.Contains:
		case FilterOperator.EndsWith:
			return " LIKE ";
		default:
			throw new ArgumentException("No such filter operator: " + op);
		}
	}
}
