using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "849701B0-C41F-4DE9-84E2-2D80978A037A", FactoryType = typeof(StatusAssignmentHistoryLineFactory), ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments/History('{transactionId}')")]
public class StatusAssignmentHistoryLine : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments/History('{transactionId}')";

	private Lazy<Uri> _urlPath;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(5)
	{
		{ "ASSN_TRANS_UID", "Id" },
		{ "ASSN_TRANS_TYPE_ENUM", "UpdateType" },
		{ "ASSN_TRANS_COMMENT_TYPE_ENUM", "Decision" },
		{ "ASSN_TRANS_DATE_ENTERED", "Submitted" },
		{ "ASSN_TRANS_COMMENT", "Comment" }
	});

	internal StatusAssignmentHistoryLineCollection EntityCollection { get; set; }

	internal AssnHistoryDataSet.HistoryRow HistoryRow { get; set; }

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(EntityCollection.Assignment.Resource.Id, EntityCollection.Assignment.Id, Id);

	internal Uri UrlPath => _urlPath.Value;

	[ClientCallableProperty]
	public SPUser Author
	{
		get
		{
			if (HistoryRow != null && !HistoryRow.IsASSN_TRANS_AUTHOR_RES_UIDNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(HistoryRow.ASSN_TRANS_AUTHOR_RES_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public Guid Id => HistoryRow.ASSN_TRANS_UID;

	[ClientCallableProperty]
	public StatusUpdateType UpdateType => (StatusUpdateType)HistoryRow.ASSN_TRANS_TYPE_ENUM;

	[ClientCallableProperty]
	public TaskManagement.StatusApprovalType Decision => (TaskManagement.StatusApprovalType)HistoryRow.ASSN_TRANS_COMMENT_TYPE_ENUM;

	[ClientCallableProperty]
	public DateTime Submitted => HistoryRow.ASSN_TRANS_DATE_ENTERED;

	[ClientCallableProperty]
	public string Comment
	{
		get
		{
			if (!HistoryRow.IsASSN_TRANS_COMMENTNull())
			{
				return HistoryRow.ASSN_TRANS_COMMENT;
			}
			return null;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal StatusAssignmentHistoryLine()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { EntityCollection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}
}
