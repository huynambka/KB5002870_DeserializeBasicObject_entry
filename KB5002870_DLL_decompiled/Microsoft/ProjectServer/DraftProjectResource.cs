using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "7C605B45-1710-4752-822B-92D287A5265B", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(DraftProjectResourceObjectFactory), ObjectUrlPathPropertyName = "UrlPath", ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", PutUpdateMethodClientName = "RESTfulUpdate", PatchUpdateMethodClientName = "RESTfulUpdate", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/ProjectResources('{resourceid}')")]
public class DraftProjectResource : ProjectResource
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/ProjectResources('{resourceid}')";

	private Lazy<DraftAssignmentCollection> _assignments;

	[ClientCallableProperty]
	public DraftAssignmentCollection Assignments => _assignments.Value;

	[ClientCallableProperty]
	public SPUser DefaultAssignmentOwner
	{
		get
		{
			return base.DefaultAssignmentOwnerImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DefaultAssignmentOwnerImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public double MaximumCapacity
	{
		get
		{
			return base.MaximumCapacityImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.MaximumCapacityImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			return base.NameImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.NameImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public AccrueAt CostAccrual
	{
		get
		{
			return base.CostAccrualImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CostAccrualImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public BookingType DefaultBookingType
	{
		get
		{
			return base.DefaultBookingTypeImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DefaultBookingTypeImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool CanLevel
	{
		get
		{
			return base.CanLevelImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CanLevelImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Code
	{
		get
		{
			return base.CodeImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CodeImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string CostCenter
	{
		get
		{
			return base.CostCenterImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CostCenterImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public double CostPerUse
	{
		get
		{
			return base.CostPerUseImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CostPerUseImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Group
	{
		get
		{
			return base.GroupImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.GroupImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Initials
	{
		get
		{
			return base.InitialsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.InitialsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string MaterialLabel
	{
		get
		{
			return base.MaterialLabelImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.MaterialLabelImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public double OvertimeRate
	{
		get
		{
			return base.OvertimeRateImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.OvertimeRateImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public Resource.OvertimeRateFormat OvertimeRateUnits
	{
		get
		{
			return base.OvertimeRateUnitsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.OvertimeRateUnitsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Phonetics
	{
		get
		{
			return base.PhoneticsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.PhoneticsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public double StandardRate
	{
		get
		{
			return base.StandardRateImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.StandardRateImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public Resource.StandardRateFormat StandardRateUnits
	{
		get
		{
			return base.StandardRateUnitsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.StandardRateUnitsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Email
	{
		get
		{
			return base.EmailImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.EmailImpl = value;
			SnapshotUpdate();
		}
	}

	internal DraftProjectResource()
	{
		Func<DraftAssignmentCollection> valueFactory = () => ((DraftProject)base.Collection.ProjectEntity).Assignments.CreateFilteredCollection(base.ClientId, null);
		_assignments = new Lazy<DraftAssignmentCollection>(valueFactory);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableMethod(SetExpandoFieldValueIndexer = true)]
	public void SetCustomFieldValue(string fieldName, object value)
	{
		if (CustomField.TryParseName(fieldName, out var id) || LocalCustomField.TryParseName(fieldName, out id))
		{
			SetCustomFieldById(id, value);
		}
	}

	public void SetCustomFieldById(Guid fieldId, object value)
	{
		_customFieldsProvider.Value[fieldId].Value = value;
		SnapshotUpdate();
	}

	private IDraftProject GetDraftProject()
	{
		return (IDraftProject)base.Collection.ProjectEntity;
	}

	private void SnapshotUpdate()
	{
		DraftProject.SnapshotType type = (base.IsEnterpriseResource ? DraftProject.SnapshotType.UpdateProjectTeam : DraftProject.SnapshotType.Update);
		GetDraftProject().Snapshot(type);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void RESTfulUpdate()
	{
		GetDraftProject().Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (((DraftProjectResourceCollection)base.Collection).Remove(this) && RESTfulOperationContext.Current != null)
		{
			RESTfulUpdate();
		}
	}
}
