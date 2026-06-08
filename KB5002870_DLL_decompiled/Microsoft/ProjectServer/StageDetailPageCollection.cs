using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "c33dca77-7bca-452a-a5fd-e2c1eb59204e", CollectionChildItemType = typeof(StageDetailPage), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/Stages('{stageid}')/ProjectDetailPages")]
public class StageDetailPageCollection : PJClientCallable, IEnumerable<StageDetailPage>, IEnumerable
{
	internal const string UrlSegment = "ProjectDetailPages";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Stages('{stageid}')/ProjectDetailPages";

	private Lazy<Uri> _urlPath;

	private Lazy<IEnumerable<WorkflowDataSet.WorkflowStagePDPsRow>> _elementsRows;

	private Lazy<Dictionary<Guid, StageDetailPage>> _pdps;

	internal Stage Stage { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal StageDetailPageCollection(Stage stage)
	{
		Stage = stage;
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { Stage.UrlPath, "ProjectDetailPages" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_elementsRows = new Lazy<IEnumerable<WorkflowDataSet.WorkflowStagePDPsRow>>(() => Stage.StageRow.GetWorkflowStagePDPsRows());
		_pdps = new Lazy<Dictionary<Guid, StageDetailPage>>(() => _elementsRows.Value.ToDictionary((WorkflowDataSet.WorkflowStagePDPsRow r) => r.PDP_UID, (WorkflowDataSet.WorkflowStagePDPsRow r) => new StageDetailPage(this, r)));
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public StageDetailPage GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public StageDetailPage GetByGuid(Guid uid)
	{
		StageDetailPage value = null;
		_pdps.Value.TryGetValue(uid, out value);
		return value;
	}

	public IEnumerator<StageDetailPage> GetEnumerator()
	{
		CultureInfo culture = ((StageCollection.Instance.TestDataSet != null) ? CultureInfo.InvariantCulture : base.Context.LanguageCulture);
		StringComparer comparer = StringComparer.Create(culture, ignoreCase: true);
		return _pdps.Value.Values.OrderBy((StageDetailPage p) => p.Page.PageType).ThenBy((StageDetailPage p) => p.Page.Name, comparer).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify stages.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "An invalid object identifier was specified in the StageDetailPageCreationInformation parameters.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10000)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public StageDetailPage Add(StageDetailPageCreationInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		ProjectDetailPage projectDetailPage = null;
		if (StageCollection.Instance.TestDataSet == null)
		{
			projectDetailPage = ((default(Guid) == parameters.Id) ? null : ProjectDetailPageCollection.Instance.GetByGuid(parameters.Id));
			if (projectDetailPage == null)
			{
				throw new PJClientCallableException(PSErrorID.GeneralItemDoesNotExist);
			}
		}
		WorkflowDataSet.WorkflowStagePDPsRow workflowStagePDPsRow = Stage.StageData.WorkflowStagePDPs.NewWorkflowStagePDPsRow();
		workflowStagePDPsRow.PDP_UID = parameters.Id;
		if (projectDetailPage == null)
		{
			workflowStagePDPsRow.PDP_NAME = "TestStagePDP";
			workflowStagePDPsRow.PDP_ID = 1;
		}
		else
		{
			workflowStagePDPsRow.PDP_NAME = projectDetailPage.Name;
			workflowStagePDPsRow.PDP_ID = ((SPItem)projectDetailPage.Item).ID;
		}
		workflowStagePDPsRow.STAGE_UID = Stage.Id;
		workflowStagePDPsRow.PDP_POSITION = parameters.Position;
		workflowStagePDPsRow.PDP_REQUIRES_ATTENTION = parameters.RequiresAttention;
		if (!string.IsNullOrEmpty(parameters.Description))
		{
			workflowStagePDPsRow.PDP_STAGE_DESCRIPTION = parameters.Description;
		}
		Stage.StageData.WorkflowStagePDPs.AddWorkflowStagePDPsRow(workflowStagePDPsRow);
		StageDetailPage stageDetailPage = new StageDetailPage(this, workflowStagePDPsRow);
		if (_pdps.IsValueCreated)
		{
			_pdps.Value.Add(stageDetailPage.Id, stageDetailPage);
		}
		return stageDetailPage;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify stages.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(StageDetailPage pdp)
	{
		if (_pdps.Value.Remove(pdp.Id))
		{
			pdp.DataSetRow.Delete();
			return true;
		}
		return false;
	}
}
