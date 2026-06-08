using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "6C4422D2-AD31-4D25-9F13-B3643E655EF0", CollectionChildItemType = typeof(StatusAssignmentHistoryLine), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments/History")]
public class StatusAssignmentHistoryLineCollection : PJClientCallable, IEnumerable<StatusAssignmentHistoryLine>, IEnumerable
{
	internal const string UrlSegment = "History";

	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments/History";

	private Lazy<Uri> _urlPath;

	private Lazy<IEnumerable<StatusAssignmentHistoryLine>> _historyList;

	internal StatusAssignment Assignment { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	public IEnumerator<StatusAssignmentHistoryLine> GetEnumerator()
	{
		return _historyList.Value.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public StatusAssignmentHistoryLine GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	internal StatusAssignmentHistoryLine GetByGuid(Guid uid)
	{
		return _historyList.Value.FirstOrDefault((StatusAssignmentHistoryLine elem) => elem.Id == uid);
	}

	internal StatusAssignmentHistoryLineCollection()
	{
		ULS.ShipAssertTag(8740883u, ULSCat.msoulscat_PS_ProjectStatus, Assignment != null);
		Func<Uri> valueFactory = delegate
		{
			Uri urlPath = Assignment.UrlPath;
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { urlPath, "History" }), UriKind.Relative);
		};
		_urlPath = new Lazy<Uri>(valueFactory);
		Lazy<AssnHistoryDataSet> _historyData = new Lazy<AssnHistoryDataSet>(() => CallPSITag(0u, (PSI psi) => psi.CSOMWebService.ReadAssignmentHistoryForResource(Assignment.Id, AssnHistoryItemType.Assignment, Assignment.Resource.Id)));
		_historyList = new Lazy<IEnumerable<StatusAssignmentHistoryLine>>(() => (from r in _historyData.Value.History.OfType<AssnHistoryDataSet.HistoryRow>()
			select CreateHistoryLine(r)).ToList());
	}

	private StatusAssignmentHistoryLine CreateHistoryLine(AssnHistoryDataSet.HistoryRow row)
	{
		StatusAssignmentHistoryLine statusAssignmentHistoryLine = new StatusAssignmentHistoryLine();
		statusAssignmentHistoryLine.HistoryRow = row;
		statusAssignmentHistoryLine.EntityCollection = this;
		statusAssignmentHistoryLine.ClientId = row.ASSN_TRANS_UID;
		return statusAssignmentHistoryLine;
	}
}
