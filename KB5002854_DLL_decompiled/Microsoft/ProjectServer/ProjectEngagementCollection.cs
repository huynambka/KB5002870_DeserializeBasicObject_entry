using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "4a254501-ce44-49b2-b958-62ffdb4a5eb8", CollectionChildItemType = typeof(ProjectEngagement), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Engagements")]
public class ProjectEngagementCollection : EngagementCollection
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Engagements";

	private Lazy<Uri> _urlPath;

	internal override Uri UrlPath => _urlPath.Value;

	internal Project ProjectEntity { get; set; }

	protected override IEnumerable<string> EditableSchedulingScalarColumnNames => new string[4] { "DRAFT_FINISH_DATE", "DRAFT_MAX_UNITS", "DRAFT_START_DATE", "DRAFT_WORK" };

	internal ProjectEngagementCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { ProjectEntity.UrlPath, "Engagements" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	internal override EngagementDataSet RetrieveEngagementData()
	{
		return CallPSITag(19142482u, PJClientCallable<UpdateTracker>.CurrentMethod, (PSI psi) => DataSetProvider.ReadEngagementsForProject(ProjectEntity.Id, psi));
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "Must provide a resource.", ErrorType = typeof(PJClientCallableException), ErrorCode = 2000)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "Must provide a start date.", ErrorType = typeof(PJClientCallableException), ErrorCode = 33012)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "Must provide a finish date when specifying max units.", ErrorType = typeof(PJClientCallableException), ErrorCode = 33011)]
	[ClientCallableExceptionConstraint(FixedId = "d", Condition = "Must provide a unique Id or allow the system to generate one.", ErrorType = typeof(PJClientCallableException), ErrorCode = 33014)]
	[ClientCallableExceptionConstraint(FixedId = "e", Condition = "Cannot specify timephased data at the same time as Start, Finish, Work or MaxUnits.", ErrorType = typeof(PJClientCallableException), ErrorCode = 33015)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public ProjectEngagement Add(ProjectEngagementCreationInformation parameters)
	{
		parameters.ProjectId = ProjectEntity.Id;
		if (parameters.ResourceId == default(Guid) && parameters.Resource != null)
		{
			parameters.ResourceId = parameters.Resource.Id;
		}
		ProjectEngagement projectEngagement = (ProjectEngagement)MakeEngagementObject(parameters);
		if (parameters.TimephasedPeriodData != null && parameters.TimephasedPeriodData.Count > 0)
		{
			if (parameters.ContainsTimephasedAndScalarValues)
			{
				throw new PJClientCallableException(PSErrorID.EngagementGeneralInvalidData, "Cannot specify timephased data and scalar scheduling values at the same time.");
			}
			projectEngagement.ApplyTimephasedValues(parameters.TimephasedPeriodData);
		}
		else
		{
			if (parameters.Start == default(DateTime))
			{
				throw new PJClientCallableException("Must provide a start date.");
			}
			projectEngagement.RequestedStart = parameters.Start.Date;
			if (parameters.Finish == default(DateTime))
			{
				throw new PJClientCallableException("Must provide a finish date");
			}
			projectEngagement.RequestedFinish = EngagementUtilities.GetAdjustedFinishDate(parameters.Start, parameters.Finish);
			if (parameters.MaxUnits != 0.0)
			{
				projectEngagement.RequestedMaxUnits = parameters.MaxUnits;
			}
			else
			{
				projectEngagement.RequestedWorkTimeSpan = parameters.WorkTimeSpan;
			}
		}
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(projectEngagement);
		}
		if (RESTfulOperationContext.Current != null)
		{
			Update();
		}
		return projectEngagement;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override bool Remove(Engagement engagement)
	{
		return base.Remove(engagement);
	}

	[ClientCallableMethod]
	public override void Update()
	{
		bool flag = false;
		HashSet<Guid> engagementsGuidsToSubmit;
		if (base.EngagementData.IsValueCreated && base.EngagementData.Value.HasChanges())
		{
			flag = true;
			Dictionary<EngagementStatus, IEnumerable<EngagementDataSet.EngagementsRow>> dictionary = (from row in Microsoft.Office.Project.Server.BusinessLayer.Engagement.EnumerateEngagements(base.EngagementData.Value)
				where (row.RowState & (DataRowState.Added | DataRowState.Modified)) != 0
				group row by (EngagementStatus)row.STATUS).ToDictionary((IGrouping<EngagementStatus, EngagementDataSet.EngagementsRow> grp) => grp.Key, (IGrouping<EngagementStatus, EngagementDataSet.EngagementsRow> grp) => grp.AsEnumerable());
			IEnumerable<EngagementDataSet.EngagementsRow> value;
			IEnumerable<Guid> first = ((!dictionary.TryGetValue(EngagementStatus.Reproposed, out value)) ? new Guid[0] : (from row in value.Apply(delegate(EngagementDataSet.EngagementsRow row)
				{
					row.STATUS = 1;
				})
				select row.EGMT_UID));
			IEnumerable<Guid> second = ((!dictionary.TryGetValue(EngagementStatus.Proposed, out value)) ? new Guid[0] : (from row in value
				where row.RowState == DataRowState.Added || row.ColumnValueIsChanged("STATUS")
				select row.EGMT_UID));
			engagementsGuidsToSubmit = new HashSet<Guid>(first.Concat(second));
		}
		else
		{
			engagementsGuidsToSubmit = new HashSet<Guid>();
		}
		TrackedUpdatesInfo<Guid>[] trackedUpdates = GetAndValidateTrackedUpdates();
		if (trackedUpdates.Any())
		{
			flag = true;
			IEnumerable<TrackedUpdatesInfo<Guid>> source = trackedUpdates.Where(delegate(TrackedUpdatesInfo<Guid> update)
			{
				PropertyUpdate<Guid> propertyUpdate = update.Updates.OfType<PropertyUpdate<Guid>>().LastOrDefault((PropertyUpdate<Guid> prop) => prop.PropertyName == "RES_UID");
				EngagementDataSet.EngagementsRow engagementsRow;
				return propertyUpdate != null && (engagementsRow = base.EngagementData.Value.Engagements.FindByEGMT_UID(update.UpdateTrackingId)) != null && engagementsRow.RowState == DataRowState.Modified && (byte)engagementsRow["STATUS", DataRowVersion.Original] != 2 && !propertyUpdate.NewValue.Equals(engagementsRow["RES_UID", DataRowVersion.Original]) && !engagementsGuidsToSubmit.Contains(update.UpdateTrackingId);
			});
			if (source.Any())
			{
				throw new PJClientCallableException("Cannot update resource without resubmitting");
			}
		}
		if (flag)
		{
			EngagementDataSet mergeData = CallPSITag(19142483u, PJClientCallable<UpdateTracker>.CurrentMethod, (PSI psi) => psi.CSOMWebService.UpdateEngagementsForProject(base.EngagementData.Value, trackedUpdates, engagementsGuidsToSubmit.ToArray()));
			try
			{
				EngagementCollection.MergeUpdatesIntoEngagementsData(mergeData, base.EngagementData.Value);
				InitializeEngagementLookup();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19142484u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "Failure merging updated engagement data into the collection datatset: {0}.", ex);
				InitializeEngagementLookupWithError();
			}
		}
		ResetUpdateTracking();
	}

	protected override Engagement CreateEngagement(EngagementDataSet.EngagementsRow row)
	{
		ProjectEngagement projectEngagement = new ProjectEngagement();
		projectEngagement.ClientId = row.EGMT_UID;
		projectEngagement.Collection = this;
		projectEngagement.EngagementData = base.EngagementData.Value;
		projectEngagement.EngagementRow = row;
		return projectEngagement;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public ProjectEngagement GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public new ProjectEngagement GetByGuid(Guid uid)
	{
		return (ProjectEngagement)base.GetByGuid(uid);
	}
}
