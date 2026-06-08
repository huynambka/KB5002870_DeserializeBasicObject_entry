using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "F97903CB-3125-474C-BDAD-03E77D26D0BD", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(PlanAssignmentObjectFactory), ObjectUrlPathPropertyName = "UrlPath", ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/GetResourcePlanByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}')/Assignments('{assignmentid}')")]
public class PlanAssignment : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/GetResourcePlanByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}')/Assignments('{assignmentid}')";

	internal Lazy<PlanAssignmentCustomFieldProvider> _customFieldsProvider;

	private Lazy<PlanAssignmentIntervalCollection> _intervals;

	private Lazy<Uri> _urlPath;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(12)
	{
		{ "RES_TYPE", "ResourceType" },
		{ "ASSN_BOOKING_TYPE", "BookingType" },
		{ "RES_CAN_LEVEL", "CanLevel" },
		{ "RES_CODE", "Code" },
		{ "RES_COST_CENTER", "CostCenter" },
		{ "RES_GROUP", "Group" },
		{ "RES_HIRE_DATE", "HireDate" },
		{ "RES_IS_TEAM", "IsTeam" },
		{ "RES_NAME", "Name" },
		{ "RES_PHONETICS", "Phonetics" },
		{ "RES_TERMINATION_DATE", "TerminationDate" },
		{ "WRES_EMAIL", "Email" }
	});

	internal PlanAssignmentCollection Collection { get; set; }

	internal ResourcePlanDataSet PlanData { get; set; }

	internal ResourcePlanDataSet.PlanResourcesRow AssignmentRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(Collection.ResourcePlanEntity.ObjectId, base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	public string[] CustomFieldNames => _customFieldsProvider.Value.FieldNames.ToArray();

	[ClientCallableProperty]
	public CustomFieldCollection CustomFields => _customFieldsProvider.Value.FieldCollection;

	[ClientCallableProperty]
	public EnterpriseResource Resource => EnterpriseResourceCollection.Instance.GetByGuid(AssignmentRow.RES_UID);

	[ClientCallableProperty]
	public EnterpriseResourceType ResourceType => EnterpriseResource.MakeEnterpriseResourceType(AssignmentRow.RES_TYPE);

	[ClientCallableProperty]
	public PlanAssignmentIntervalCollection Intervals => _intervals.Value;

	[ClientCallableProperty]
	public BookingType BookingType
	{
		get
		{
			return EnumConverter.ToEnumValue<BookingType>(AssignmentRow.ASSN_BOOKING_TYPE);
		}
		set
		{
			if (value != BookingType.NotSpecified)
			{
				AssignmentRow.ASSN_BOOKING_TYPE = (byte)EnumConverter.ToInt(value);
			}
		}
	}

	[ClientCallableProperty]
	public bool CanLevel
	{
		get
		{
			if (!AssignmentRow.IsRES_CAN_LEVELNull())
			{
				return AssignmentRow.RES_CAN_LEVEL;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public string Code
	{
		get
		{
			if (!AssignmentRow.IsRES_CODENull())
			{
				return AssignmentRow.RES_CODE;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public string CostCenter
	{
		get
		{
			if (!AssignmentRow.IsRES_COST_CENTERNull())
			{
				return AssignmentRow.RES_COST_CENTER;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public string Group
	{
		get
		{
			if (!AssignmentRow.IsRES_GROUPNull())
			{
				return AssignmentRow.RES_GROUP;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public DateTime HireDate
	{
		get
		{
			if (!AssignmentRow.IsRES_HIRE_DATENull())
			{
				return AssignmentRow.RES_HIRE_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public bool IsTeam
	{
		get
		{
			if (!AssignmentRow.IsRES_IS_TEAMNull())
			{
				return AssignmentRow.RES_IS_TEAM;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public string Name => AssignmentRow.RES_NAME;

	[ClientCallableProperty]
	public string Phonetics
	{
		get
		{
			if (!AssignmentRow.IsRES_PHONETICSNull())
			{
				return AssignmentRow.RES_PHONETICS;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public DateTime TerminationDate
	{
		get
		{
			if (!AssignmentRow.IsRES_TERMINATION_DATENull())
			{
				return AssignmentRow.RES_TERMINATION_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public string Email
	{
		get
		{
			if (!AssignmentRow.IsWRES_EMAILNull())
			{
				return AssignmentRow.WRES_EMAIL;
			}
			return null;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal PlanAssignment()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { Collection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_customFieldsProvider = new Lazy<PlanAssignmentCustomFieldProvider>(() => new PlanAssignmentCustomFieldProvider(base.ClientId, Collection.ResourcePlanEntity.Id, PlanData));
		_intervals = new Lazy<PlanAssignmentIntervalCollection>(() => new PlanAssignmentIntervalCollection
		{
			Assignment = this,
			PlanData = PlanData
		});
	}

	protected override void ConfigureConverter(TextConverter converter)
	{
		base.ConfigureConverter(converter);
		Collection.ResourcePlanEntity.ProjectEntity.OverrideCurrency(converter);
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

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Update()
	{
		Collection.ResourcePlanEntity.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		Collection.Remove(this);
	}
}
