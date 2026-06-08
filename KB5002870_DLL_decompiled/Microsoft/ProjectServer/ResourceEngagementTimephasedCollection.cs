using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "5d5a8bc5-b672-4a01-8b0e-042a41e3763e", CollectionChildItemType = typeof(ResourceEngagementTimephasedPeriod), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Engagements('{engagementid}')/GetTimephasedByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}',contourType='{contourType}')")]
public class ResourceEngagementTimephasedCollection : EngagementTimephasedCollection
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Engagements('{engagementid}')/GetTimephasedByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}',contourType='{contourType}')";

	private Func<ResourceEngagementTimephasedPeriod> _periodFactory;

	protected override Func<EngagementTimephasedPeriod> PeriodDataFactory => _periodFactory;

	internal ResourceEngagementTimephasedCollection(ResourceEngagement engagement, DateTime start, DateTime end, TimeScaleClass.TimeScale timescale, EngagementContourType contourType, TextConverter overrideConverter = null)
		: base(start, end, timescale, contourType)
	{
		base.Engagement = engagement;
		Func<ResourceEngagementTimephasedPeriod> periodFactory = () => new ResourceEngagementTimephasedPeriod(overrideConverter);
		_periodFactory = periodFactory;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new ResourceEngagementTimephasedPeriod GetByStart(DateTime date)
	{
		return (ResourceEngagementTimephasedPeriod)base.GetByStart(date);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The start parameter must match the format: yyyy-MM-dd", ErrorType = typeof(PJClientCallableException), ErrorCode = 69)]
	[ClientCallableMethod(Name = "GetByStartUrl", OperationType = OperationType.Read, ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public ResourceEngagementTimephasedPeriod GetByStart([ClientCallableParameter(Name = "start", RESTfulParameterSource = RESTfulParameterSource.Path)] string date)
	{
		if (PJClientCallable<EngagementUpdateTracker>.TryParseDate(date, out var result))
		{
			return GetByStart(result);
		}
		throw new PJClientCallableException(PSErrorID.GeneralDateNotValid);
	}

	public override void AddUpdate(TrackedUpdate update)
	{
		if (base.ContourType != EngagementContourType.Approved)
		{
			throw new PJClientCallableException(PSErrorID.EngagementTimephasedChangesNotPermitted, "Cannot edit proposed timephased data.");
		}
		base.AddUpdate(update);
	}
}
