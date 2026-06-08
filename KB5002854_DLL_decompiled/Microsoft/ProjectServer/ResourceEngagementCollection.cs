using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "97604274-9c03-4e0d-900e-b0d406ee018a", CollectionChildItemType = typeof(ResourceEngagement), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Engagements")]
public class ResourceEngagementCollection : EngagementCollection
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Engagements";

	private Lazy<Uri> _urlPath;

	internal override Uri UrlPath => _urlPath.Value;

	internal EnterpriseResource ResourceEntity { get; set; }

	protected override IEnumerable<string> EditableSchedulingScalarColumnNames => new string[4] { "COMMITTED_FINISH_DATE", "COMMITTED_MAX_UNITS", "COMMITTED_START_DATE", "COMMITTED_WORK" };

	internal ResourceEngagementCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { ResourceEntity.UrlPath, "Engagements" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	internal override EngagementDataSet RetrieveEngagementData()
	{
		return CallPSITag(19142479u, PJClientCallable<UpdateTracker>.CurrentMethod, (PSI psi) => DataSetProvider.ReadEngagementsForResource(ResourceEntity.Id, psi));
	}

	protected override Engagement CreateEngagement(EngagementDataSet.EngagementsRow row)
	{
		ResourceEngagement resourceEngagement = new ResourceEngagement();
		resourceEngagement.ClientId = row.EGMT_UID;
		resourceEngagement.Collection = this;
		resourceEngagement.EngagementData = base.EngagementData.Value;
		resourceEngagement.EngagementRow = row;
		return resourceEngagement;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override bool Remove(Engagement engagement)
	{
		return base.Remove(engagement);
	}

	[ClientCallableMethod]
	public override void Update()
	{
		bool flag = base.EngagementData.IsValueCreated && base.EngagementData.Value.HasChanges();
		TrackedUpdatesInfo<Guid>[] trackedUpdates = GetAndValidateTrackedUpdates();
		if (flag || trackedUpdates.Any())
		{
			EngagementDataSet mergeData = CallPSITag(19142480u, PJClientCallable<UpdateTracker>.CurrentMethod, (PSI psi) => psi.CSOMWebService.UpdateEngagementsForResources(base.EngagementData.Value, trackedUpdates));
			try
			{
				EngagementCollection.MergeUpdatesIntoEngagementsData(mergeData, base.EngagementData.Value);
				InitializeEngagementLookup();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19142481u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "Failure merging updated engagement data into the collection datatset: {0}.", ex);
				InitializeEngagementLookupWithError();
			}
		}
		ResetUpdateTracking();
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public ResourceEngagement GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public new ResourceEngagement GetByGuid(Guid uid)
	{
		return (ResourceEngagement)base.GetByGuid(uid);
	}
}
