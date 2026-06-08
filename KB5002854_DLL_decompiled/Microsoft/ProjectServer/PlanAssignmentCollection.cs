using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "4DCE929E-5819-498A-893C-113AB27882C9", CollectionChildItemType = typeof(PlanAssignment), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/GetResourcePlanByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}')/Assignments")]
public class PlanAssignmentCollection : PJClientCallable, IEnumerable<PlanAssignment>, IEnumerable
{
	internal const string UrlSegment = "Assignments";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/GetResourcePlanByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}')/Assignments";

	private Lazy<Uri> _urlPath;

	private Lazy<Dictionary<Guid, PlanAssignment>> _assignments;

	internal ResourcePlan ResourcePlanEntity { get; set; }

	internal ResourcePlanDataSet PlanData { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal PlanAssignmentCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { ResourcePlanEntity.UrlPath, "Assignments" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_assignments = new Lazy<Dictionary<Guid, PlanAssignment>>(() => PlanData.PlanResources.OfType<ResourcePlanDataSet.PlanResourcesRow>().ToDictionary((ResourcePlanDataSet.PlanResourcesRow r) => r.ASSN_UID, (ResourcePlanDataSet.PlanResourcesRow r) => CreateAssignment(r)));
	}

	private PlanAssignment CreateAssignment(ResourcePlanDataSet.PlanResourcesRow row)
	{
		PlanAssignment planAssignment = new PlanAssignment();
		planAssignment.ClientId = row.ASSN_UID;
		planAssignment.Collection = this;
		planAssignment.PlanData = PlanData;
		planAssignment.AssignmentRow = row;
		return planAssignment;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public PlanAssignment GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public PlanAssignment GetByGuid(Guid uid)
	{
		PlanAssignment value = null;
		_assignments.Value.TryGetValue(uid, out value);
		return value;
	}

	public IEnumerator<PlanAssignment> GetEnumerator()
	{
		return _assignments.Value.Values.OrderBy((PlanAssignment a) => a.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public PlanAssignment Add(PlanAssignmentCreationInformation parameters)
	{
		PlanAssignment planAssignment = null;
		if (parameters.Id == default(Guid))
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		else if (PlanData.PlanResources.OfType<ResourcePlanDataSet.PlanResourcesRow>().Any((ResourcePlanDataSet.PlanResourcesRow r) => r.ASSN_UID == parameters.Id))
		{
			throw new PJClientCallableException(PSErrorID.ResourcePlanAlreadyExists);
		}
		if (PlanData.PlanResources.FindByRES_UIDPROJ_UID(parameters.ResourceId, base.ClientId) != null)
		{
			throw new PJClientCallableException(PSErrorID.ResourceIsUsedInResourcePlan);
		}
		ResourcePlanDataSet.PlanResourcesRow planResourcesRow = PlanData.PlanResources.NewPlanResourcesRow();
		planResourcesRow.PROJ_UID = base.ClientId;
		planResourcesRow.ASSN_UID = parameters.Id;
		planResourcesRow.RES_UID = parameters.ResourceId;
		planResourcesRow.ASSN_BOOKING_TYPE = ((parameters.BookingType == BookingType.NotSpecified) ? ((byte)EnumConverter.ToInt(BookingType.Committed)) : ((byte)EnumConverter.ToInt(parameters.BookingType)));
		if (parameters.Intervals != null)
		{
			Dictionary<string, int> dictionary = parameters.Intervals.ToDictionary(delegate(PlanAssignmentIntervalCreationInformation i)
			{
				ResourcePlanDataSet.DatesRow datesRow = PlanData.Dates.OfType<ResourcePlanDataSet.DatesRow>().FirstOrDefault((ResourcePlanDataSet.DatesRow r) => r.StartDate <= i.Interval && r.EndDate > i.Interval);
				if (datesRow == null)
				{
					throw new PJClientCallableException(PSErrorID.ResourcePlanInvalidTimescale);
				}
				return datesRow.IntervalName;
			}, delegate(PlanAssignmentIntervalCreationInformation i)
			{
				if (!TryParseDuration(i.Duration, out var duration))
				{
					throw new PJClientCallableException(PSErrorID.ResourcePlanInvalidTimescale);
				}
				return duration.Value;
			});
			foreach (KeyValuePair<string, int> item in dictionary)
			{
				planResourcesRow[item.Key] = item.Value;
			}
		}
		PlanData.PlanResources.AddPlanResourcesRow(planResourcesRow);
		planAssignment = CreateAssignment(planResourcesRow);
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(planAssignment);
		}
		if (RESTfulOperationContext.Current != null)
		{
			planAssignment.Update();
		}
		if (_assignments.IsValueCreated)
		{
			_assignments.Value.Add(parameters.Id, planAssignment);
		}
		return planAssignment;
	}

	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(PlanAssignment assignment)
	{
		bool flag = false;
		Guid clientId = assignment.ClientId;
		flag = _assignments.Value.Remove(clientId);
		if (flag)
		{
			assignment.AssignmentRow.Delete();
		}
		return flag;
	}
}
