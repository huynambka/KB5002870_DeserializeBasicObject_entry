using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "4FB6A0CF-2675-4A37-A25C-265703BB77A5", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(PublishedProjectResourceObjectFactory), ObjectUrlPathPropertyName = "UrlPath", ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/ProjectResources('{resourceid}')")]
public class PublishedProjectResource : ProjectResource
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/ProjectResources('{resourceid}')";

	private Lazy<PublishedAssignmentCollection> _assignments;

	[ClientCallableProperty]
	public PublishedAssignmentCollection Assignments => _assignments.Value;

	[ClientCallableProperty]
	public SPUser DefaultAssignmentOwner => base.DefaultAssignmentOwnerImpl;

	[ClientCallableProperty]
	public double MaximumCapacity => base.MaximumCapacityImpl;

	[ClientCallableProperty]
	public string Name => base.NameImpl;

	[ClientCallableProperty]
	public AccrueAt CostAccrual => base.CostAccrualImpl;

	[ClientCallableProperty]
	public BookingType DefaultBookingType => base.DefaultBookingTypeImpl;

	[ClientCallableProperty]
	public bool CanLevel => base.CanLevelImpl;

	[ClientCallableProperty]
	public string Code => base.CodeImpl;

	[ClientCallableProperty]
	public string CostCenter => base.CostCenterImpl;

	[ClientCallableProperty]
	public double CostPerUse => base.CostPerUseImpl;

	[ClientCallableProperty]
	public string Group => base.GroupImpl;

	[ClientCallableProperty]
	public string Initials => base.InitialsImpl;

	[ClientCallableProperty]
	public string MaterialLabel => base.MaterialLabelImpl;

	[ClientCallableProperty]
	public double OvertimeRate => base.OvertimeRateImpl;

	[ClientCallableProperty]
	public Resource.OvertimeRateFormat OvertimeRateUnits => base.OvertimeRateUnitsImpl;

	[ClientCallableProperty]
	public string Phonetics => base.PhoneticsImpl;

	[ClientCallableProperty]
	public double StandardRate => base.StandardRateImpl;

	[ClientCallableProperty]
	public Resource.StandardRateFormat StandardRateUnits => base.StandardRateUnitsImpl;

	[ClientCallableProperty]
	public string Email => base.EmailImpl;

	internal PublishedProjectResource()
	{
		Func<PublishedAssignmentCollection> valueFactory = () => ((PublishedProject)base.Collection.ProjectEntity).Assignments.CreateFilteredCollection(base.ClientId, null);
		_assignments = new Lazy<PublishedAssignmentCollection>(valueFactory);
	}
}
