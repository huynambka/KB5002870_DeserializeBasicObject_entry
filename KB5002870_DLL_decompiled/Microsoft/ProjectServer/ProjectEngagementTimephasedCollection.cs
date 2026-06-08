using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "23e5a777-c215-45d1-8c27-6e376f9c1edb", CollectionChildItemType = typeof(ProjectEngagementTimephasedPeriod), CollectionIndexerMethodClientName = "GetById", ObjectUrlPathPropertyName = "UrlPath", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Engagements('{engagementid}')/GetTimephasedByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}',contourType='{contourType}')")]
public class ProjectEngagementTimephasedCollection : EngagementTimephasedCollection
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Engagements('{engagementid}')/GetTimephasedByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}',contourType='{contourType}')";

	private Func<ProjectEngagementTimephasedPeriod> _periodFactory;

	protected override Func<EngagementTimephasedPeriod> PeriodDataFactory => _periodFactory;

	internal ProjectEngagementTimephasedCollection(ProjectEngagement engagement, DateTime start, DateTime end, TimeScaleClass.TimeScale timescale, EngagementContourType contourType, TextConverter overrideConverter = null)
		: base(start, end, timescale, contourType)
	{
		base.Engagement = engagement;
		Func<ProjectEngagementTimephasedPeriod> periodFactory = () => new ProjectEngagementTimephasedPeriod(overrideConverter);
		_periodFactory = periodFactory;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new ProjectEngagementTimephasedPeriod GetByStart(DateTime date)
	{
		return (ProjectEngagementTimephasedPeriod)base.GetByStart(date);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The start parameter must match the format: yyyy-MM-dd", ErrorType = typeof(PJClientCallableException), ErrorCode = 69)]
	[ClientCallableMethod(Name = "GetByStartUrl", OperationType = OperationType.Read, ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public ProjectEngagementTimephasedPeriod GetByStart([ClientCallableParameter(Name = "start", RESTfulParameterSource = RESTfulParameterSource.Path)] string date)
	{
		if (PJClientCallable<EngagementUpdateTracker>.TryParseDate(date, out var result))
		{
			return GetByStart(result);
		}
		throw new PJClientCallableException(PSErrorID.GeneralDateNotValid);
	}

	public override void AddUpdate(TrackedUpdate update)
	{
		if (base.ContourType != EngagementContourType.Draft)
		{
			throw new PJClientCallableException(PSErrorID.EngagementTimephasedChangesNotPermitted, "Can only edit timephased data for latest draft.");
		}
		base.AddUpdate(update);
	}
}
