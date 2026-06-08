using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "f6167b82-e04e-4ce2-8631-09ce14f6277e", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(EnterpriseResourceObjectFactory), ObjectUrlPathPropertyName = "UrlPath", ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')")]
public class EnterpriseResource : PJClientCallable, IClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')";

	private Lazy<Uri> _urlPath;

	private Lazy<StatusAssignmentCollection> _assignments;

	private Lazy<EnterpriseResourceCostRateTableCollection> _costRateTables;

	private Lazy<EnterpriseResourceCustomFieldProvider> _customFieldsProvider;

	private Lazy<ResourceEngagementCollection> _engagements;

	private Lazy<CalendarExceptionCollection> _exceptions;

	private Lazy<UserPermissionCollection> _permissions;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(23)
	{
		{ "RES_UID", "Id" },
		{ "RES_CHECKOUTBY", "IsCheckedOut" },
		{ "RES_TYPE", "ResourceType" },
		{ "WRES_ACCOUNT", "User" },
		{ "RES_ID", "ResourceIdentifier" },
		{ "CREATED_DATE", "Created" },
		{ "MOD_DATE", "Modified" },
		{ "RES_ACCRUE_AT", "CostAccrual" },
		{ "RES_BOOKING_TYPE", "DefaultBookingType" },
		{ "RES_CAN_LEVEL", "CanLevel" },
		{ "RES_CODE", "Code" },
		{ "RES_COST_CENTER", "CostCenter" },
		{ "RES_EXTERNAL_ID", "ExternalId" },
		{ "RES_GROUP", "Group" },
		{ "RES_HIRE_DATE", "HireDate" },
		{ "RES_INITIALS", "Initials" },
		{ "RES_IS_TEAM", "IsTeam" },
		{ "RES_MATERIAL_LABEL", "MaterialLabel" },
		{ "RES_NAME", "Name" },
		{ "RES_PHONETICS", "Phonetics" },
		{ "RES_REQUIRES_ENGAGEMENTS", "RequiresEngagements" },
		{ "RES_TERMINATION_DATE", "TerminationDate" },
		{ "WRES_EMAIL", "Email" }
	});

	internal ResourceDataSet ResourcesData { get; set; }

	internal ResourceDataSet.ResourcesRow ResourceRow { get; set; }

	public Uri UrlPath => _urlPath.Value;

	public string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(base.ClientId);

	[ClientCallableProperty]
	[FilterMapping("GetFieldMappingForId")]
	public Guid Id => base.ClientId;

	public string[] CustomFieldNames => _customFieldsProvider.Value.FieldNames.ToArray();

	[ClientCallableProperty]
	public CustomFieldCollection CustomFields => _customFieldsProvider.Value.FieldCollection;

	[ClientCallableProperty]
	public EnterpriseResourceCostRateTableCollection CostRateTables => _costRateTables.Value;

	[ClientCallableProperty]
	public SPUser TimesheetManager
	{
		get
		{
			if (!ResourceRow.IsRES_TIMESHEET_MGR_UIDNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(ResourceRow.RES_TIMESHEET_MGR_UID);
			}
			return null;
		}
		set
		{
			EnterpriseResource byUser = EnterpriseResourceCollection.Instance.GetByUser(value);
			if (byUser == null)
			{
				ResourceRow.SetRES_TIMESHEET_MGR_UIDNull();
			}
			else
			{
				ResourceRow.RES_TIMESHEET_MGR_UID = byUser.Id;
			}
		}
	}

	[ClientCallableProperty]
	public SPUser DefaultAssignmentOwner
	{
		get
		{
			if (!ResourceRow.IsRES_DEF_ASSN_OWNERNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(ResourceRow.RES_DEF_ASSN_OWNER);
			}
			return null;
		}
		set
		{
			EnterpriseResource byUser = EnterpriseResourceCollection.Instance.GetByUser(value);
			if (byUser == null)
			{
				ResourceRow.SetRES_DEF_ASSN_OWNERNull();
			}
			else
			{
				ResourceRow.RES_DEF_ASSN_OWNER = byUser.Id;
			}
		}
	}

	[ClientCallableProperty]
	[FilterMapping("GetFieldMappingForIsCheckedOut")]
	public bool IsCheckedOut => !ResourceRow.IsRES_CHECKOUTBYNull();

	[ClientCallableProperty]
	[FilterMapping("GetFieldMappingForIsActive")]
	public bool IsActive
	{
		get
		{
			return ResourceRow.RES_TYPE < 100;
		}
		set
		{
			if (value != IsActive)
			{
				ResourceRow.RES_TYPE = (value ? MakeActive(ResourceRow.RES_TYPE) : MakeInactive(ResourceRow.RES_TYPE));
			}
		}
	}

	[ClientCallableProperty]
	[FilterMapping("GetFieldMappingForIsGeneric")]
	public bool IsGeneric => Microsoft.Office.Project.Server.BusinessLayer.Resource.IsGenericResource(ResourceRow.RES_TYPE);

	[ClientCallableProperty]
	[FilterMapping("GetFieldMappingForIsBudget")]
	public bool IsBudget => Microsoft.Office.Project.Server.BusinessLayer.Resource.IsBudgetResource(ResourceRow.RES_TYPE);

	[ClientCallableProperty]
	[FilterMapping("GetFieldMappingForResourceType")]
	public EnterpriseResourceType ResourceType => MakeEnterpriseResourceType(ResourceRow.RES_TYPE);

	[ClientCallableProperty(Name = "Assignments")]
	public StatusAssignmentCollection Assignments => _assignments.Value;

	[ClientCallableProperty(Name = "Engagements")]
	public ResourceEngagementCollection Engagements => _engagements.Value;

	[ClientCallableProperty]
	public static EnterpriseResource Self => EnterpriseResourceCollection.Instance.GetCurrent();

	internal Guid CalendarId
	{
		get
		{
			if (!ResourceRow.IsBaseCalendarUniqueIdNull())
			{
				return ResourceRow.BaseCalendarUniqueId;
			}
			return default(Guid);
		}
	}

	[ClientCallableProperty]
	public Calendar BaseCalendar
	{
		get
		{
			return CalendarCollection.Instance.GetByGuid(CalendarId);
		}
		set
		{
			if (value == null || value.Id == default(Guid))
			{
				ResourceRow.SetBaseCalendarUniqueIdNull();
			}
			else
			{
				ResourceRow.BaseCalendarUniqueId = value.Id;
			}
		}
	}

	[ClientCallableProperty]
	public SPUser User
	{
		get
		{
			return UsersCollection.Instance.GetSPUserByResourceUid(base.ClientId);
		}
		set
		{
			if (value == null)
			{
				throw new PJClientCallableException(PSErrorID.CSOMUnknownUser);
			}
			if (HasAccount(ResourceRow) || UsersCollection.Instance.UsersByUid.ContainsKey(base.ClientId) || UsersCollection.Instance.UsersByLoginAccount.ContainsKey(((SPPrincipal)value).LoginName))
			{
				throw new PJClientCallableException(PSErrorID.ResourceAlreadyExists);
			}
			UsersCollection.Instance.Invalidate();
			EnterpriseResourceCollection.Instance.PendingUserLinks.Add(base.ClientId, ((SPPrincipal)value).LoginName);
		}
	}

	[ClientCallableProperty(Name = "ResourceCalendarExceptions")]
	public CalendarExceptionCollection ResourceCalendarExceptions => _exceptions.Value;

	internal static IReadOnlyList<string> IndexedOrderedFields
	{
		get
		{
			List<string> list = new List<string>();
			list.Add("RES_NAME");
			return list;
		}
	}

	[ClientCallableProperty(Name = "UserPermissions", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public UserPermissionCollection Permissions => _permissions.Value;

	[ClientCallableProperty]
	public int ResourceIdentifier => ResourceRow.RES_ID;

	[ClientCallableProperty]
	public DateTime Created
	{
		get
		{
			if (!ResourceRow.IsCREATED_DATENull())
			{
				return ResourceRow.CREATED_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime Modified
	{
		get
		{
			if (!ResourceRow.IsMOD_DATENull())
			{
				return ResourceRow.MOD_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public AccrueAt CostAccrual
	{
		get
		{
			if (!ResourceRow.IsRES_ACCRUE_ATNull())
			{
				return EnumConverter.ToEnumValue<AccrueAt>(ResourceRow.RES_ACCRUE_AT);
			}
			return AccrueAt.NotSpecified;
		}
		set
		{
			if (value == AccrueAt.NotSpecified)
			{
				ResourceRow.SetRES_ACCRUE_ATNull();
			}
			else
			{
				ResourceRow.RES_ACCRUE_AT = (short)EnumConverter.ToInt(value);
			}
		}
	}

	[ClientCallableProperty]
	public BookingType DefaultBookingType
	{
		get
		{
			if (!ResourceRow.IsRES_BOOKING_TYPENull())
			{
				return EnumConverter.ToEnumValue<BookingType>(ResourceRow.RES_BOOKING_TYPE);
			}
			return BookingType.NotSpecified;
		}
		set
		{
			if (value == BookingType.NotSpecified)
			{
				ResourceRow.SetRES_BOOKING_TYPENull();
			}
			else
			{
				ResourceRow.RES_BOOKING_TYPE = EnumConverter.ToInt(value);
			}
		}
	}

	[ClientCallableProperty]
	public bool CanLevel
	{
		get
		{
			if (!ResourceRow.IsRES_CAN_LEVELNull())
			{
				return ResourceRow.RES_CAN_LEVEL;
			}
			return false;
		}
		set
		{
			ResourceRow.RES_CAN_LEVEL = value;
		}
	}

	[ClientCallableProperty]
	public string Code
	{
		get
		{
			if (!ResourceRow.IsRES_CODENull())
			{
				return ResourceRow.RES_CODE;
			}
			return null;
		}
		set
		{
			ResourceRow.RES_CODE = value;
		}
	}

	[ClientCallableProperty]
	public string CostCenter
	{
		get
		{
			if (!ResourceRow.IsRES_COST_CENTERNull())
			{
				return ResourceRow.RES_COST_CENTER;
			}
			return null;
		}
		set
		{
			ResourceRow.RES_COST_CENTER = value;
		}
	}

	[ClientCallableProperty]
	public string ExternalId
	{
		get
		{
			if (!ResourceRow.IsRES_EXTERNAL_IDNull())
			{
				return ResourceRow.RES_EXTERNAL_ID;
			}
			return null;
		}
		set
		{
			ResourceRow.RES_EXTERNAL_ID = value;
		}
	}

	[ClientCallableProperty]
	public string Group
	{
		get
		{
			if (!ResourceRow.IsRES_GROUPNull())
			{
				return ResourceRow.RES_GROUP;
			}
			return null;
		}
		set
		{
			ResourceRow.RES_GROUP = value;
		}
	}

	[ClientCallableProperty]
	public DateTime HireDate
	{
		get
		{
			if (!ResourceRow.IsRES_HIRE_DATENull())
			{
				return ResourceRow.RES_HIRE_DATE;
			}
			return default(DateTime);
		}
		set
		{
			ResourceRow.RES_HIRE_DATE = value;
		}
	}

	[ClientCallableProperty]
	public string Initials
	{
		get
		{
			if (!ResourceRow.IsRES_INITIALSNull())
			{
				return ResourceRow.RES_INITIALS;
			}
			return null;
		}
		set
		{
			ResourceRow.RES_INITIALS = value;
		}
	}

	[ClientCallableProperty]
	public bool IsTeam
	{
		get
		{
			if (!ResourceRow.IsRES_IS_TEAMNull())
			{
				return ResourceRow.RES_IS_TEAM;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public string MaterialLabel
	{
		get
		{
			if (!ResourceRow.IsRES_MATERIAL_LABELNull())
			{
				return ResourceRow.RES_MATERIAL_LABEL;
			}
			return null;
		}
		set
		{
			ResourceRow.RES_MATERIAL_LABEL = value;
		}
	}

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			return ResourceRow.RES_NAME;
		}
		set
		{
			ResourceRow.RES_NAME = value;
		}
	}

	[ClientCallableProperty]
	public string Phonetics
	{
		get
		{
			if (!ResourceRow.IsRES_PHONETICSNull())
			{
				return ResourceRow.RES_PHONETICS;
			}
			return null;
		}
		set
		{
			ResourceRow.RES_PHONETICS = value;
		}
	}

	[ClientCallableProperty]
	public bool RequiresEngagements
	{
		get
		{
			if (!ResourceRow.IsRES_REQUIRES_ENGAGEMENTSNull())
			{
				return ResourceRow.RES_REQUIRES_ENGAGEMENTS;
			}
			return false;
		}
		set
		{
			ResourceRow.RES_REQUIRES_ENGAGEMENTS = value;
		}
	}

	[ClientCallableProperty]
	public DateTime TerminationDate
	{
		get
		{
			if (!ResourceRow.IsRES_TERMINATION_DATENull())
			{
				return ResourceRow.RES_TERMINATION_DATE;
			}
			return default(DateTime);
		}
		set
		{
			ResourceRow.RES_TERMINATION_DATE = value;
		}
	}

	[ClientCallableProperty]
	public string Email
	{
		get
		{
			if (!ResourceRow.IsWRES_EMAILNull())
			{
				return ResourceRow.WRES_EMAIL;
			}
			return null;
		}
		set
		{
			ResourceRow.WRES_EMAIL = value;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	public EnterpriseResource()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/EnterpriseResources", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_assignments = new Lazy<StatusAssignmentCollection>(() => new StatusAssignmentCollection
		{
			ResourceEntity = this
		});
		_costRateTables = new Lazy<EnterpriseResourceCostRateTableCollection>(() => (ResourceType == EnterpriseResourceType.Cost) ? null : new EnterpriseResourceCostRateTableCollection(this));
		_customFieldsProvider = new Lazy<EnterpriseResourceCustomFieldProvider>(() => new EnterpriseResourceCustomFieldProvider(base.ClientId, ResourcesData));
		_engagements = new Lazy<ResourceEngagementCollection>(() => new ResourceEngagementCollection
		{
			ResourceEntity = this
		});
		_exceptions = new Lazy<CalendarExceptionCollection>(() => CalendarExceptionCollection.CreateResourceCalendarExceptionCollection(this));
		_permissions = new Lazy<UserPermissionCollection>(() => new UserPermissionCollection(this)
		{
			Type = PermissionMapping.PermissionType.Resource
		});
	}

	public object GetCustomFieldValue(string fieldName)
	{
		object result = null;
		if (CustomField.TryParseName(fieldName, out var id))
		{
			result = GetCustomFieldById(id);
		}
		return result;
	}

	public object GetCustomFieldById(Guid fieldId)
	{
		return _customFieldsProvider.Value[fieldId]?.Value;
	}

	[ClientCallableMethod(SetExpandoFieldValueIndexer = true)]
	public void SetCustomFieldValue(string fieldName, object value)
	{
		if (CustomField.TryParseName(fieldName, out var id))
		{
			SetCustomFieldById(id, value);
		}
	}

	public void SetCustomFieldById(Guid fieldId, object value)
	{
		_customFieldsProvider.Value[fieldId].Value = value;
	}

	private static int MakeActive(int type)
	{
		if (type >= 100)
		{
			type -= 100;
		}
		return type;
	}

	private static int MakeInactive(int type)
	{
		if (type < 100)
		{
			type += 100;
		}
		return type;
	}

	internal static EnterpriseResourceType MakeEnterpriseResourceType(int resType)
	{
		switch (MakeActive(resType))
		{
		case 2:
		case 20:
		case 50:
		case 53:
			return EnterpriseResourceType.Work;
		case 21:
		case 22:
		case 52:
		case 55:
			return EnterpriseResourceType.Material;
		case 25:
		case 26:
		case 51:
		case 54:
			return EnterpriseResourceType.Cost;
		default:
			return EnterpriseResourceType.NotSpecified;
		}
	}

	internal static bool HasAccount(ResourceDataSet.ResourcesRow row)
	{
		if (!row.IsWRES_ACCOUNTNull() && !string.IsNullOrWhiteSpace(row.WRES_ACCOUNT))
		{
			return MakeActive(row.RES_TYPE) < 20;
		}
		return false;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify enterprise resources.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Update()
	{
		EnterpriseResourceCollection.Instance.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify enterprise resources.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (EnterpriseResourceCollection.Instance.Remove(this))
		{
			Update();
		}
	}

	[ClientCallableMethod]
	public void ForceCheckIn()
	{
		CallPSITag(1667219u, delegate(PSI psi)
		{
			psi.CSOMWebService.CheckInResources(new Guid[1] { Id }, force: true);
		});
	}

	public static Filter.LogicalOperator GetFieldMappingForResourceType(Filter.FieldOperationType operation, object operand)
	{
		Microsoft.Office.Project.Server.Library.Resource.Type[] resourceTypes = (EnterpriseResourceType)operand switch
		{
			EnterpriseResourceType.Work => new Microsoft.Office.Project.Server.Library.Resource.Type[4]
			{
				Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource,
				Microsoft.Office.Project.Server.Library.Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM,
				Microsoft.Office.Project.Server.Library.Resource.Type.CAN_LOG_IN_MAXIMUM,
				Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetWorkResource
			}, 
			EnterpriseResourceType.Material => new Microsoft.Office.Project.Server.Library.Resource.Type[4]
			{
				Microsoft.Office.Project.Server.Library.Resource.Type.MaterialResource,
				Microsoft.Office.Project.Server.Library.Resource.Type.BudgetMaterialResource,
				Microsoft.Office.Project.Server.Library.Resource.Type.GenericMaterialResource,
				Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetMaterialResource
			}, 
			EnterpriseResourceType.Cost => new Microsoft.Office.Project.Server.Library.Resource.Type[4]
			{
				Microsoft.Office.Project.Server.Library.Resource.Type.CostResources,
				Microsoft.Office.Project.Server.Library.Resource.Type.BudgetCostResource,
				Microsoft.Office.Project.Server.Library.Resource.Type.GenericCostResources,
				Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetCostResource
			}, 
			_ => throw new InvalidOperationException($"Unsupported EnterpriseResourceType. Cannot filter by value {operand}"), 
		};
		if (operation == Filter.FieldOperationType.Equal)
		{
			return GetFieldTypeMappingForResourceType(resourceTypes, Filter.LogicalOperationType.Or, Filter.FieldOperationType.Equal);
		}
		return GetFieldTypeMappingForResourceType(resourceTypes, Filter.LogicalOperationType.And, Filter.FieldOperationType.NotEqual);
	}

	private static Filter.LogicalOperator GetFieldTypeMappingForResourceType(Microsoft.Office.Project.Server.Library.Resource.Type[] resourceTypes, Filter.LogicalOperationType logicalOperation, Filter.FieldOperationType fieldOperation)
	{
		return new Filter.LogicalOperator(logicalOperation, (from i in resourceTypes.Select((Microsoft.Office.Project.Server.Library.Resource.Type r) => (int)r).Concat(resourceTypes.Select((Microsoft.Office.Project.Server.Library.Resource.Type r) => (int)(r + 100)))
			select new Filter.FieldOperator(fieldOperation, "RES_TYPE", i)).ToArray());
	}

	public static Filter.FieldOperator GetFieldMappingForIsCheckedOut(Filter.FieldOperationType operation, object operand)
	{
		bool operandValueForBooleanOperation = QueryTranslator.GetOperandValueForBooleanOperation(operation, operand);
		if (operation == Filter.FieldOperationType.Equal == operandValueForBooleanOperation)
		{
			return new Filter.FieldOperator(Filter.FieldOperationType.IsNotNull, "RES_CHECKOUTBY");
		}
		return new Filter.FieldOperator(Filter.FieldOperationType.IsNull, "RES_CHECKOUTBY");
	}

	public static Filter.FieldOperator GetFieldMappingForIsActive(Filter.FieldOperationType operation, object operand)
	{
		bool operandValueForBooleanOperation = QueryTranslator.GetOperandValueForBooleanOperation(operation, operand);
		if (operation == Filter.FieldOperationType.Equal == operandValueForBooleanOperation)
		{
			return new Filter.FieldOperator(Filter.FieldOperationType.LessThan, "RES_TYPE", Microsoft.Office.Project.Server.Library.Resource.Type.INACTIVATED_OFFSET);
		}
		return new Filter.FieldOperator(Filter.FieldOperationType.GreaterThan, "RES_TYPE", Microsoft.Office.Project.Server.Library.Resource.Type.INACTIVATED_OFFSET);
	}

	public static Filter.LogicalOperator GetFieldMappingForIsGeneric(Filter.FieldOperationType operation, object operand)
	{
		bool operandValueForBooleanOperation = QueryTranslator.GetOperandValueForBooleanOperation(operation, operand);
		int[] source = new int[12]
		{
			54, 55, 53, 26, 22, 20, 154, 155, 153, 126,
			122, 120
		};
		if (operation == Filter.FieldOperationType.Equal == operandValueForBooleanOperation)
		{
			return new Filter.LogicalOperator(Filter.LogicalOperationType.Or, source.Select((int i) => new Filter.FieldOperator(Filter.FieldOperationType.Equal, "RES_TYPE", i)).ToArray());
		}
		return new Filter.LogicalOperator(Filter.LogicalOperationType.And, source.Select((int i) => new Filter.FieldOperator(Filter.FieldOperationType.NotEqual, "RES_TYPE", i)).ToArray());
	}

	public static Filter.LogicalOperator GetFieldMappingForIsBudget(Filter.FieldOperationType operation, object operand)
	{
		bool operandValueForBooleanOperation = QueryTranslator.GetOperandValueForBooleanOperation(operation, operand);
		int[] source = new int[12]
		{
			51, 52, 50, 54, 55, 53, 151, 152, 150, 154,
			155, 153
		};
		if (operation == Filter.FieldOperationType.Equal == operandValueForBooleanOperation)
		{
			return new Filter.LogicalOperator(Filter.LogicalOperationType.Or, source.Select((int i) => new Filter.FieldOperator(Filter.FieldOperationType.Equal, "RES_TYPE", i)).ToArray());
		}
		return new Filter.LogicalOperator(Filter.LogicalOperationType.And, source.Select((int i) => new Filter.FieldOperator(Filter.FieldOperationType.NotEqual, "RES_TYPE", i)).ToArray());
	}

	public static Filter.FieldOperator GetFieldMappingForId(Filter.FieldOperationType operation, object operand)
	{
		if (operation != Filter.FieldOperationType.Equal && operation != Filter.FieldOperationType.NotEqual)
		{
			throw new ArgumentException($"Invalid operation type {operation}");
		}
		Guid result = Guid.Empty;
		if (!Guid.TryParse(operand.ToString(), out result))
		{
			throw new ArgumentException($"Invalid Guid value {operand}");
		}
		return new Filter.FieldOperator(operation, "RES_UID", result);
	}
}
