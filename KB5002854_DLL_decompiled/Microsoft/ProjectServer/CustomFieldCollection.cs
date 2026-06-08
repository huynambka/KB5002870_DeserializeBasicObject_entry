using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Xml;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "323E3BC2-228D-4139-9B37-D479FD1BC6C3", CollectionChildItemType = typeof(CustomField), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/CustomFields")]
public class CustomFieldCollection : PJClientCallable, IEnumerable<CustomField>, IEnumerable
{
	private const string GetCustomFieldValue = "GetCustomFieldValue";

	internal const string UrlSegment = "CustomFields";

	internal const string UrlPath = "ProjectServer/CustomFields";

	internal const string SampleUrl = "{apiroot}/ProjectServer/CustomFields";

	private static HashSet<Type> SupportedCustomFieldFilteringTypes = new HashSet<Type>
	{
		typeof(Project),
		typeof(EnterpriseResource)
	};

	private HashSet<Guid> _fieldFilter;

	private Lazy<CustomFieldDataSet> _enterpriseFieldsData;

	private Lazy<CustomFieldDataSet> _localFieldsData;

	private Lazy<Dictionary<Guid, CustomField>> _fields;

	private Guid _projectUid;

	private bool _projectIsDraft;

	private bool _usingTestDataSet;

	private static Lazy<HashSet<Guid>> _validFieldEntities = new Lazy<HashSet<Guid>>(() => new HashSet<Guid>(new Guid[5]
	{
		EntityTypes.Instance.ProjectEntity.Uid,
		EntityTypes.Instance.TaskEntity.Uid,
		EntityTypes.Instance.ResourceEntity.Uid,
		EntityTypes.Instance.AssignmentEntity.Uid,
		Resource.ReportingLocalResourceUID
	}));

	internal static CustomFieldCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new CustomFieldCollection(Guid.Empty, isDraftProject: false)).Value;

	internal CustomFieldDataSet TestDataSet
	{
		get
		{
			if (!_usingTestDataSet)
			{
				return null;
			}
			return _enterpriseFieldsData.Value;
		}
		set
		{
			_usingTestDataSet = true;
			_enterpriseFieldsData = new Lazy<CustomFieldDataSet>(() => value);
		}
	}

	private CustomFieldCollection(Guid projectUid, bool isDraftProject)
	{
		CustomFieldCollection customFieldCollection = this;
		_ = PJClientCallable<UpdateTracker>.CurrentMethod;
		_projectIsDraft = isDraftProject;
		_projectUid = projectUid;
		Func<CustomFieldDataSet> valueFactory = () => (_projectUid != Guid.Empty) ? DataSetProvider.ReadLocalCustomFieldDefinitionsForProject(PJClientCallableContext.PJContext.PSI, _projectUid, _projectIsDraft) : new CustomFieldDataSet();
		_localFieldsData = new Lazy<CustomFieldDataSet>(valueFactory);
		_enterpriseFieldsData = new Lazy<CustomFieldDataSet>(() => DataSetProvider.GetEnterpriseCustomFieldDefinitions(PJClientCallableContext.PJContext.PSI));
		Lazy<Dictionary<Guid, CustomField>> enterpriseCustomFields = new Lazy<Dictionary<Guid, CustomField>>(() => (from r in customFieldCollection._enterpriseFieldsData.Value.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && _validFieldEntities.Value.Contains(r.MD_ENT_TYPE_UID)
			select customFieldCollection.CreateField(r, projectUid, isLocal: false)).ToDictionary((CustomField f) => f.ClientId, (CustomField f) => f));
		Lazy<Dictionary<Guid, CustomField>> localCustomFields = new Lazy<Dictionary<Guid, CustomField>>(() => (from r in customFieldCollection._localFieldsData.Value.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && _validFieldEntities.Value.Contains(r.MD_ENT_TYPE_UID) && !enterpriseCustomFields.Value.ContainsKey(r.MD_PROP_UID)
			select customFieldCollection.CreateField(r, projectUid, isLocal: true)).ToDictionary((CustomField f) => f.ClientId, (CustomField f) => f));
		_fields = new Lazy<Dictionary<Guid, CustomField>>(() => localCustomFields.Value.Concat(enterpriseCustomFields.Value).ToDictionary((KeyValuePair<Guid, CustomField> f) => f.Key, (KeyValuePair<Guid, CustomField> f) => f.Value));
	}

	internal static CustomFieldCollection CreateFilteredCollection(HashSet<Guid> filter)
	{
		return CreateFilteredCollection(filter, Guid.Empty, isDraftProject: false);
	}

	internal static CustomFieldCollection CreateFilteredCollection(HashSet<Guid> filter, Guid projectUid, bool isDraftProject)
	{
		if (filter == null)
		{
			if (projectUid == Guid.Empty)
			{
				return Instance;
			}
			return new CustomFieldCollection(projectUid, isDraftProject);
		}
		CustomFieldCollection customFieldCollection = new CustomFieldCollection(projectUid, isDraftProject);
		customFieldCollection._fieldFilter = filter;
		if (Instance._usingTestDataSet)
		{
			customFieldCollection.TestDataSet = Instance.TestDataSet;
		}
		return customFieldCollection;
	}

	private CustomField CreateField(CustomFieldDataSet.CustomFieldsRow row, Guid projectUid, bool isLocal)
	{
		if (isLocal)
		{
			LocalCustomField localCustomField = new LocalCustomField(projectUid, _projectIsDraft);
			localCustomField.ClientId = row.MD_PROP_UID;
			localCustomField.FieldRow = row;
			return localCustomField;
		}
		CustomField customField = new CustomField();
		customField.ClientId = row.MD_PROP_UID;
		customField.FieldRow = row;
		return customField;
	}

	internal static void CheckCustomFieldAppPermission()
	{
		if (!AppPermission.Check(AppPermissions.Scope.Administrative, AppPermissions.Right.Manage))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "A custom field with the specified Id already exists.", ErrorType = typeof(PJClientCallableException), ErrorCode = 11518)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify custom fields.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public CustomField Add(CustomFieldCreationInformation parameters)
	{
		CheckCustomFieldAppPermission();
		CustomField customField = null;
		bool flag = parameters.Id == default(Guid) || parameters.AppAlternateId != default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		if (_fieldFilter == null)
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = (flag ? null : _enterpriseFieldsData.Value.CustomFields.FindByMD_PROP_UID(parameters.Id));
			if (customFieldsRow != null)
			{
				throw new PJClientCallableException(PSErrorID.CustomFieldIDAlreadyExists);
			}
			customFieldsRow = _enterpriseFieldsData.Value.CustomFields.NewCustomFieldsRow();
			customFieldsRow.MD_PROP_UID = parameters.Id;
			customFieldsRow.MD_PROP_TYPE_ENUM = (byte)parameters.FieldType;
			customFieldsRow.MD_PROP_NAME = parameters.Name;
			Guid guid = ((parameters.EntityType == null) ? parameters.EntityTypeId : parameters.EntityType.Uid);
			if (_validFieldEntities.Value.Contains(guid))
			{
				customFieldsRow.MD_ENT_TYPE_UID = guid;
			}
			else
			{
				customFieldsRow.MD_ENT_TYPE_UID = EntityTypes.Instance.ProjectEntity.Uid;
			}
			LookupTable lookupTable = parameters.LookupTable;
			if (lookupTable == null && parameters.LookupTableId != default(Guid))
			{
				lookupTable = LookupTableCollection.Instance.GetByGuid(parameters.LookupTableId);
			}
			if (lookupTable != null && lookupTable.FieldType == parameters.FieldType)
			{
				customFieldsRow.MD_LOOKUP_TABLE_UID = lookupTable.Id;
				if (parameters.FieldType == Microsoft.Office.Project.Server.Library.CustomField.Type.TEXT && parameters.LookupAllowMultiSelect)
				{
					customFieldsRow.MD_PROP_MAX_VALUES = 250;
				}
				if (parameters.LookupDefaultValue != default(Guid))
				{
					customFieldsRow.MD_PROP_DEFAULT_VALUE = parameters.LookupDefaultValue;
				}
			}
			if (parameters.AppAlternateId != default(Guid))
			{
				customFieldsRow.APP_ENTITY_UID = parameters.AppAlternateId;
			}
			AddGraphicalIndicatorInfo(customFieldsRow, parameters);
			_enterpriseFieldsData.Value.CustomFields.AddCustomFieldsRow(customFieldsRow);
			customField = CreateField(customFieldsRow, Guid.Empty, isLocal: false);
			customField.Formula = parameters.Formula;
			customField.Description = parameters.Description;
			customField.IsRequired = parameters.IsRequired;
			customField.IsWorkflowControlled = parameters.IsWorkflowControlled;
			customField.IsEditableInVisibility = parameters.IsEditableInVisibility;
			customField.IsMultilineText = parameters.IsMultilineText;
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(customField);
			}
			if (RESTfulOperationContext.Current != null)
			{
				Update();
			}
			lock (_fields)
			{
				if (_fields.IsValueCreated)
				{
					_fields.Value.Add(parameters.Id, customField);
				}
			}
		}
		else if (!flag && _fieldFilter.Add(parameters.Id))
		{
			customField = Instance.Add(parameters);
		}
		return customField;
	}

	private void AddGraphicalIndicatorInfo(CustomFieldDataSet.CustomFieldsRow row, CustomFieldCreationInformation parameters)
	{
		if (!string.IsNullOrEmpty(parameters.GraphicalIndicatorNonSummary))
		{
			row.MD_PROP_GRAPHICAL_INDICATOR = parameters.GraphicalIndicatorNonSummary;
		}
		else
		{
			row.SetMD_PROP_GRAPHICAL_INDICATORNull();
		}
		if (!string.IsNullOrEmpty(parameters.GraphicalIndicatorSummary))
		{
			row.MD_PROP_SUMM_GRAPHICAL_INDICATOR = parameters.GraphicalIndicatorSummary;
		}
		else
		{
			row.SetMD_PROP_SUMM_GRAPHICAL_INDICATORNull();
		}
		if (!string.IsNullOrEmpty(parameters.GraphicalIndicatorProjectSummary))
		{
			row.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR = parameters.GraphicalIndicatorProjectSummary;
		}
		else
		{
			row.SetMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull();
		}
		if (!row.IsMD_PROP_GRAPHICAL_INDICATORNull() || !row.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull() || !row.IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull())
		{
			row.MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP = parameters.ShowToolTip;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify custom fields.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(CustomField field)
	{
		CheckCustomFieldAppPermission();
		bool flag = false;
		if (_fieldFilter == null)
		{
			Guid fieldId = field.ClientId;
			flag = _fields.Value.Remove(fieldId);
			if (flag)
			{
				IEnumerable<CustomFieldDataSet.CustomFieldsRow> enumerable = from r in _enterpriseFieldsData.Value.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
					where r.RowState != DataRowState.Deleted && r.MD_PROP_UID == fieldId
					select r;
				foreach (CustomFieldDataSet.CustomFieldsRow item in enumerable)
				{
					item.Delete();
				}
			}
		}
		else if (_fieldFilter.Remove(field.ClientId))
		{
			flag = Instance.Remove(field);
		}
		return flag;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public CustomField GetById(string objectId)
	{
		if (CustomField.TryParseName(objectId, out var id) || Guid.TryParse(objectId, out id))
		{
			return GetByGuid(id);
		}
		if (LocalCustomField.TryParseName(objectId, out var isDraft, out var projectId, out id))
		{
			PublishedProject byGuid = ProjectCollection.Instance.GetByGuid(projectId);
			if (!isDraft)
			{
				return byGuid.CustomFields.GetByGuid(id);
			}
			return byGuid.Draft.CustomFields.GetByGuid(id);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public CustomField GetByGuid(Guid uid)
	{
		CustomField value = null;
		if (_fieldFilter == null)
		{
			_fields.Value.TryGetValue(uid, out value);
		}
		else if (_fieldFilter.Contains(uid))
		{
			value = Instance.GetByGuid(uid);
		}
		if (value == null)
		{
			_fields.Value.TryGetValue(uid, out value);
		}
		return value;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public CustomField GetByAppAlternateId(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByAppAlternateGuid(result);
		}
		return null;
	}

	public CustomField GetByAppAlternateGuid(Guid uid)
	{
		return _fields.Value.Values.FirstOrDefault((CustomField cf) => cf.AppAlternateId == uid);
	}

	public IEnumerator<CustomField> GetEnumerator()
	{
		IEnumerable<CustomField> source = ((_fieldFilter == null) ? _fields.Value.Values.AsEnumerable() : _fields.Value.Values.Where((CustomField fld) => _fieldFilter.Contains(fld.Id)));
		CultureInfo culture = (_usingTestDataSet ? CultureInfo.InvariantCulture : base.Context.LanguageCulture);
		StringComparer comparer = StringComparer.Create(culture, ignoreCase: true);
		return source.OrderBy((CustomField f) => f.Name, comparer).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify custom fields.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Update()
	{
		CheckCustomFieldAppPermission();
		if (_fieldFilter == null)
		{
			if (!_enterpriseFieldsData.IsValueCreated || !_enterpriseFieldsData.Value.HasChanges())
			{
				return;
			}
			CustomFieldDataSet updated = _enterpriseFieldsData.Value.GetChanges() as CustomFieldDataSet;
			Guid[] changedFields = (from r in updated.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
				where r.RowState != DataRowState.Added
				select (r.RowState != DataRowState.Deleted) ? r.MD_PROP_UID : ((Guid)r[updated.CustomFields.MD_PROP_UIDColumn, DataRowVersion.Original])).ToArray();
			if (!_usingTestDataSet)
			{
				bool checkedOut = false;
				CallPSITag(1667218u, delegate(PSI psi)
				{
					psi.CSOMWebService.CheckOutCustomFields(changedFields);
					checkedOut = true;
					psi.CSOMWebService.UpdateCustomFields2(updated, validateOnly: false, autoCheckIn: true);
					checkedOut = false;
				}, delegate(PSI psi, PSClientError err)
				{
					if (checkedOut)
					{
						psi.CSOMWebService.CheckInCustomFields(changedFields, force: false);
					}
				});
			}
			_enterpriseFieldsData.Value.AcceptChanges();
		}
		else
		{
			Instance.Update();
		}
	}

	internal static Filter.IOperator GetCustomFieldFilterMapping(Filter.FieldOperationType op, MethodCallExpression method, object value)
	{
		CustomField customField = ExtractCustomFieldDefinitionForExpression(method);
		if (customField == null)
		{
			throw new ArgumentException("Custom field identifier does not correspond to a valid custom field", "method.Arguments");
		}
		return new Filter.FieldOperator(op, customField.MatchType, customField.Id, customField.PropertyType, value);
	}

	internal static CustomField ExtractCustomFieldDefinitionForExpression(MethodCallExpression method)
	{
		if (method == null)
		{
			throw new ArgumentNullException("member");
		}
		if (method.Method.Name != "GetCustomFieldValue")
		{
			throw new NotImplementedException("Filtering is not supported via method " + method.Method.ToString());
		}
		if (!SupportedCustomFieldFilteringTypes.Contains(method.Method.DeclaringType))
		{
			throw new NotImplementedException("Filtering is not supported on type " + method.Method.DeclaringType.ToString());
		}
		if (method.Arguments == null || method.Arguments.Count != 1)
		{
			throw new ArgumentException("Cannot perform custom field lookup without a field ID", "method.Arguments");
		}
		string name = method.Arguments[0].ToString().Trim('"');
		name = XmlConvert.DecodeName(name);
		return Instance.GetById(name);
	}
}
