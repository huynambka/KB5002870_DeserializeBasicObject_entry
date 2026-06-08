using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "3998b151-000c-43ef-8d47-4f79ec2ddfe9")]
public abstract class Engagement : PJClientCallable<EngagementUpdateTracker>
{
	private Lazy<EngagementCommentCollection> _comments;

	private Lazy<Uri> _urlPath;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(18)
	{
		{ "EGMT_NAME", "Description" },
		{ "COMMITTED_FINISH_DATE", "ApprovedFinish" },
		{ "COMMITTED_MAX_UNITS", "ApprovedMaxUnits" },
		{ "COMMITTED_START_DATE", "ApprovedStart" },
		{ "COMMITTED_WORK", "ApprovedWork" },
		{ "CREATED_DATE", "CreatedDate" },
		{ "DRAFT_FINISH_DATE", "RequestedFinish" },
		{ "DRAFT_MAX_UNITS", "RequestedMaxUnits" },
		{ "DRAFT_START_DATE", "RequestedStart" },
		{ "DRAFT_WORK", "RequestedWork" },
		{ "LAST_MODIFIED_DATE", "Modified" },
		{ "PROPOSED_FINISH_DATE", "RequestedFinish" },
		{ "PROPOSED_MAX_UNITS", "RequestedMaxUnits" },
		{ "PROPOSED_START_DATE", "RequestedStart" },
		{ "PROPOSED_WORK", "RequestedWork" },
		{ "REVIEWED_DATE", "ReviewedDate" },
		{ "STATUS", "Status" },
		{ "SUBMITTED_DATE", "SubmittedDate" }
	});

	protected abstract EngagementCollection EngagementCollection { get; }

	internal EngagementDataSet EngagementData { get; set; }

	internal EngagementDataSet.EngagementsRow EngagementRow { get; set; }

	internal abstract string ObjectId { get; }

	internal Uri UrlPath => _urlPath.Value;

	internal bool CommentsLoaded { get; set; }

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public EngagementCommentCollection Comments => _comments.Value;

	[ClientCallableProperty]
	public SPUser ModifiedBy
	{
		get
		{
			if (!EngagementRow.IsLAST_MODIFIED_BY_RES_UIDNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(EngagementRow.LAST_MODIFIED_BY_RES_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public SPUser ReviewedBy
	{
		get
		{
			if (!EngagementRow.IsREVIEWER_RES_UIDNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(EngagementRow.REVIEWER_RES_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public SPUser SubmittedBy
	{
		get
		{
			if (!EngagementRow.IsSUBMITTER_RES_UIDNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(EngagementRow.SUBMITTER_RES_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public virtual EnterpriseResource Resource
	{
		get
		{
			return EnterpriseResourceCollection.Instance.GetByGuid(EngagementRow.RES_UID);
		}
		set
		{
			if (value == null)
			{
				throw new PJClientCallableException(PSErrorID.GeneralParameterCannotBeNull);
			}
			EngagementRow.RES_UID = value.Id;
			AddPropertyUpdate("RES_UID", value.Id);
		}
	}

	[ClientCallableProperty]
	public virtual Project Project => ProjectCollection.Instance.GetByGuid(EngagementRow.PROJ_UID);

	[ClientCallableProperty]
	public abstract bool TimephasedEditsOnly { get; }

	internal string ObjectVersion => string.Join(":", new int[3] { EngagementRow.DRAFT_REV_COUNTER, EngagementRow.PROPOSED_REV_COUNTER, EngagementRow.COMMITTED_REV_COUNTER });

	[ClientCallableProperty]
	public string Description
	{
		get
		{
			if (!EngagementRow.IsEGMT_NAMENull())
			{
				return EngagementRow.EGMT_NAME;
			}
			return null;
		}
		set
		{
			EngagementRow.EGMT_NAME = value;
		}
	}

	[ClientCallableProperty]
	public DateTime CreatedDate
	{
		get
		{
			if (!EngagementRow.IsCREATED_DATENull())
			{
				return EngagementRow.CREATED_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime Modified
	{
		get
		{
			if (!EngagementRow.IsLAST_MODIFIED_DATENull())
			{
				return EngagementRow.LAST_MODIFIED_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime ReviewedDate
	{
		get
		{
			if (!EngagementRow.IsREVIEWED_DATENull())
			{
				return EngagementRow.REVIEWED_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public EngagementStatus Status
	{
		get
		{
			return (EngagementStatus)EngagementRow.STATUS;
		}
		set
		{
			EngagementRow.STATUS = (byte)value;
		}
	}

	[ClientCallableProperty]
	public DateTime SubmittedDate
	{
		get
		{
			if (!EngagementRow.IsSUBMITTED_DATENull())
			{
				return EngagementRow.SUBMITTED_DATE;
			}
			return default(DateTime);
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal Engagement()
		: this(null)
	{
	}

	internal Engagement(TextConverter overrideConverter)
		: base(overrideConverter)
	{
		Func<EngagementCommentCollection> valueFactory = () => InitCommentCollection();
		_comments = new Lazy<EngagementCommentCollection>(valueFactory);
		_urlPath = new Lazy<Uri>(() => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { EngagementCollection.UrlPath, base.ClientId }), UriKind.Relative));
	}

	internal abstract EngagementCommentCollection InitCommentCollection();

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the Engagement.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void RESTfulUpdate()
	{
		EngagementCollection.Update();
	}

	internal void ApplyTimephasedValues(IEnumerable<EngagementTimephasedPeriodCreationInformation> timephased)
	{
		foreach (EngagementTimephasedPeriodCreationInformation item in timephased)
		{
			EngagementTimephasedUpdate engagementTimephasedUpdate = new EngagementTimephasedUpdate();
			engagementTimephasedUpdate.Start = item.Start;
			engagementTimephasedUpdate.End = EngagementUtilities.GetAdjustedFinishDate(item.Start, item.End);
			EngagementTimephasedUpdate engagementTimephasedUpdate2 = engagementTimephasedUpdate;
			if (item.MaxUnits != 0.0)
			{
				engagementTimephasedUpdate2.Value = item.MaxUnits * 10000.0;
				engagementTimephasedUpdate2.UpdateType = EngagementTimephasedUpdateType.Units;
			}
			else
			{
				engagementTimephasedUpdate2.UpdateType = EngagementTimephasedUpdateType.Work;
				engagementTimephasedUpdate2.Value = item.WorkTimeSpan.TotalMilliseconds / 60.0;
			}
			AddUpdate(engagementTimephasedUpdate2);
		}
	}
}
