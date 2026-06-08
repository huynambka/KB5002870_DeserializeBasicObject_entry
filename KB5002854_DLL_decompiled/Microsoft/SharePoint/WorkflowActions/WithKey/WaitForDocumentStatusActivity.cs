#define DEBUG
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions.WithKey;

[ToolboxItem(false)]
public class WaitForDocumentStatusActivity : Activity, IActivityEventListener<QueueEventArgs>
{
	private WorkflowContext context;

	private Guid listID;

	private SPItemKey listItemKey;

	private IComparable timerQueueName;

	private IComparable checkedInQueueName;

	private IComparable uncheckedOutQueueName;

	private IComparable checkedOutQueueName;

	private Guid timerSubscriptionID;

	private Guid checkedInSubscriptionID;

	private Guid uncheckedOutSubscriptionID;

	private Guid checkedOutSubscriptionID;

	private int timerExpiresMinutes;

	private SPDocumentStatusType documentStatus;

	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(WaitForDocumentStatusActivity));

	public static DependencyProperty __ListIdProperty = DependencyProperty.Register("__ListId", typeof(string), typeof(WaitForDocumentStatusActivity));

	public static DependencyProperty __ListItemProperty = DependencyProperty.Register("__ListItem", typeof(SPItemKey), typeof(WaitForDocumentStatusActivity));

	public static DependencyProperty DocumentStatusProperty = DependencyProperty.Register("DocumentStatus", typeof(string), typeof(WaitForDocumentStatusActivity));

	public static DependencyProperty CommentsProperty = DependencyProperty.Register("Comments", typeof(string), typeof(WaitForDocumentStatusActivity));

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Required)]
	public WorkflowContext __Context
	{
		get
		{
			return (WorkflowContext)GetValue(__ContextProperty);
		}
		set
		{
			SetValue(__ContextProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public string __ListId
	{
		get
		{
			return (string)GetValue(__ListIdProperty);
		}
		set
		{
			SetValue(__ListIdProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public SPItemKey __ListItem
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPItemKey)GetValue(__ListItemProperty);
		}
		set
		{
			SetValue(__ListItemProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public string DocumentStatus
	{
		get
		{
			return (string)GetValue(DocumentStatusProperty);
		}
		set
		{
			SetValue(DocumentStatusProperty, value);
		}
	}

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[ValidationOption(ValidationOption.Optional)]
	public string Comments
	{
		get
		{
			return (string)GetValue(CommentsProperty);
		}
		set
		{
			SetValue(CommentsProperty, value);
		}
	}

	public void Initialize(WorkflowContext context, Guid listID, SPItemKey listItemKey)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (listID.Equals(Guid.Empty))
		{
			throw new ArgumentException("listID");
		}
		if (SPItemKey.IsEmpty(listItemKey))
		{
			throw new ArgumentException("listItemKey");
		}
		Debug.Assert(null == this.context, "Do not call WaitForDocumentStatusActivity.Initialize() twice.");
		Debug.Assert(this.listID.Equals(Guid.Empty), "Do not call WaitForDocumentStatusActivity.Initialize() twice.");
		Debug.Assert(SPItemKey.IsEmpty(this.listItemKey), "Do not call WaitForDocumentStatusActivity.Initialize() twice.");
		this.context = context;
		this.listID = listID;
		this.listItemKey = listItemKey;
		timerSubscriptionID = Guid.Empty;
		checkedInSubscriptionID = Guid.Empty;
		uncheckedOutSubscriptionID = Guid.Empty;
		checkedOutSubscriptionID = Guid.Empty;
		timerExpiresMinutes = 1;
		documentStatus = (SPDocumentStatusType)Enum.Parse(typeof(SPDocumentStatusType), DocumentStatus, ignoreCase: true);
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		if (null == executionContext)
		{
			throw new InvalidOperationException();
		}
		Guid listGuid = Helper.GetListGuid(__Context, __ListId);
		Initialize(__Context, listGuid, __ListItem);
		if (context == null || listID.Equals(Guid.Empty) || SPItemKey.IsEmpty(listItemKey))
		{
			throw new InvalidOperationException();
		}
		SPWeb web = context.Web;
		SPList val = web.Lists[listID];
		SPListItem listItem = context.GetListItem(val, listItemKey);
		if ((int)val.BaseType == 1 && !listItem.IsNew)
		{
			Guid guid = new Guid((string)listItem[SPBuiltInFieldId.GUID]);
			IListItemService service = executionContext.GetService<IListItemService>();
			service.InitializeForEvent(guid, listID, listItemKey.Id);
			switch (documentStatus)
			{
			case SPDocumentStatusType.Unlock:
				if (IsDocumentLocked(listItem.File))
				{
					SubscribeTimerEvent(executionContext);
					LogEvent(SR.GetString("LogBeginWaitForDocumentUnlock"));
					break;
				}
				return ActivityExecutionStatus.Closed;
			case SPDocumentStatusType.CheckIn:
				if (IsDocumentCheckedIn(listItem.File))
				{
					return ActivityExecutionStatus.Closed;
				}
				SubscribeCheckInEvent(executionContext, guid);
				LogEvent(SR.GetString("LogBeginWaitForDocumentCheckIn"));
				break;
			case SPDocumentStatusType.CheckOut:
				if (IsDocumentCheckedOut(listItem.File))
				{
					return ActivityExecutionStatus.Closed;
				}
				SubscribeCheckOutEvent(executionContext, guid);
				LogEvent(SR.GetString("LogBeginWaitForDocumentCheckOut"));
				break;
			case SPDocumentStatusType.Discard:
				if (IsDocumentCheckedIn(listItem.File))
				{
					return ActivityExecutionStatus.Closed;
				}
				SubscribeUncheckOutEvent(executionContext, guid);
				LogEvent(SR.GetString("LogBeginWaitForDocumentUncheckOut"));
				break;
			default:
				throw new InvalidOperationException();
			}
			return ActivityExecutionStatus.Executing;
		}
		return ActivityExecutionStatus.Closed;
	}

	void IActivityEventListener<QueueEventArgs>.OnEvent(object sender, QueueEventArgs e)
	{
		ActivityExecutionContext activityExecutionContext = sender as ActivityExecutionContext;
		bool flag = false;
		SPWeb web = context.Web;
		SPList list = web.Lists[listID];
		SPListItem listItem = context.GetListItem(list, listItemKey);
		switch (documentStatus)
		{
		case SPDocumentStatusType.Unlock:
			if (!e.QueueName.Equals(timerQueueName))
			{
				break;
			}
			if (IsDocumentLocked(listItem.File))
			{
				TimerEventSubscriptionHelper.DeleteTimerEventSubscription(activityExecutionContext, this, timerSubscriptionID);
				timerSubscriptionID = Guid.Empty;
				if (timerExpiresMinutes < 256)
				{
					timerExpiresMinutes *= 2;
				}
				SubscribeTimerEvent(activityExecutionContext);
			}
			else
			{
				flag = true;
				LogEvent(SR.GetString("LogEndWaitForDocumentUnlock"));
			}
			break;
		case SPDocumentStatusType.CheckIn:
			if (e.QueueName.Equals(checkedInQueueName) && IsDocumentCheckedIn(listItem.File))
			{
				flag = true;
				LogEvent(SR.GetString("LogEndWaitForDocumentCheckIn"));
			}
			break;
		case SPDocumentStatusType.CheckOut:
			if (e.QueueName.Equals(checkedOutQueueName) && IsDocumentCheckedOut(listItem.File))
			{
				flag = true;
				LogEvent(SR.GetString("LogEndWaitForDocumentCheckOut"));
			}
			break;
		case SPDocumentStatusType.Discard:
			if (e.QueueName.Equals(uncheckedOutQueueName) && IsDocumentCheckedIn(listItem.File))
			{
				flag = true;
				LogEvent(SR.GetString("LogEndWaitForDocumentUncheckOut"));
			}
			break;
		default:
			ULS.SendTraceTag(1702443057u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)100, "WaitForDocumentActivity reached an unexpected state", new object[3] { base.WorkflowInstanceId, listID, listItemKey.Id });
			break;
		}
		if (flag)
		{
			DeleteSubscriptions(activityExecutionContext);
			activityExecutionContext.CloseActivity();
		}
	}

	private bool IsDocumentCheckedIn(SPFile file)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		if (null == file)
		{
			throw new ArgumentNullException("file");
		}
		if (!file.Exists)
		{
			throw new FileNotFoundException();
		}
		bool flag = false;
		SPWeb web = context.Web;
		SPList list = web.Lists[listID];
		if ((int)context.GetCheckOutType(list, listItemKey) != 2)
		{
			return false;
		}
		return true;
	}

	private bool IsDocumentCheckedOut(SPFile file)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		if (null == file)
		{
			throw new ArgumentNullException("file");
		}
		if (!file.Exists)
		{
			throw new FileNotFoundException();
		}
		bool flag = false;
		SPWeb web = context.Web;
		SPList list = web.Lists[listID];
		if ((int)context.GetCheckOutType(list, listItemKey) == 2)
		{
			return false;
		}
		return true;
	}

	private bool IsDocumentLocked(SPFile file)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (null == file)
		{
			throw new ArgumentNullException("file");
		}
		if (!file.Exists)
		{
			throw new FileNotFoundException();
		}
		return (int)file.LockType != 2;
	}

	protected void SubscribeTimerEvent(ActivityExecutionContext executionContext)
	{
		DateTime expiresAt = DateTime.UtcNow + new TimeSpan(0, timerExpiresMinutes, 0);
		WorkflowQueue queue = null;
		timerSubscriptionID = TimerEventSubscriptionHelper.CreateTimerEventSubscription(executionContext, base.WorkflowInstanceId, expiresAt, out queue);
		timerQueueName = queue.QueueName;
		queue.RegisterForQueueItemAvailable(this, base.QualifiedName);
	}

	protected void SubscribeCheckInEvent(ActivityExecutionContext executionContext, Guid correlationGuid)
	{
		WorkflowQueue queue = null;
		checkedInSubscriptionID = ExternalEventSubscriptionHelper.CreateExternalEventSubscription(executionContext, base.WorkflowInstanceId, typeof(IListItemService), "OnItemCheckedIn", new string[3] { "id", "listId", "itemId" }, new object[3] { correlationGuid, listID, listItemKey.Id }, out queue);
		checkedInQueueName = queue.QueueName;
		queue.RegisterForQueueItemAvailable(this);
	}

	protected void SubscribeCheckOutEvent(ActivityExecutionContext executionContext, Guid correlationGuid)
	{
		WorkflowQueue queue = null;
		checkedOutSubscriptionID = ExternalEventSubscriptionHelper.CreateExternalEventSubscription(executionContext, base.WorkflowInstanceId, typeof(IListItemService), "OnItemCheckedOut", new string[3] { "id", "listId", "itemId" }, new object[3] { correlationGuid, listID, listItemKey.Id }, out queue);
		checkedOutQueueName = queue.QueueName;
		queue.RegisterForQueueItemAvailable(this);
	}

	protected void SubscribeUncheckOutEvent(ActivityExecutionContext executionContext, Guid correlationGuid)
	{
		WorkflowQueue queue = null;
		uncheckedOutSubscriptionID = ExternalEventSubscriptionHelper.CreateExternalEventSubscription(executionContext, base.WorkflowInstanceId, typeof(IListItemService), "OnItemUncheckedOut", new string[3] { "id", "listId", "itemId" }, new object[3] { correlationGuid, listID, listItemKey.Id }, out queue);
		uncheckedOutQueueName = queue.QueueName;
		queue.RegisterForQueueItemAvailable(this);
	}

	protected void LogEvent(string description)
	{
		SPWorkflow.CreateHistoryEvent(context.Web, base.WorkflowInstanceId, 11, (SPMember)(object)context.CurrentUser, TimeSpan.MinValue, string.Empty, description, string.Empty);
	}

	protected void DeleteSubscriptions(ActivityExecutionContext context)
	{
		if (!timerSubscriptionID.Equals(Guid.Empty))
		{
			TimerEventSubscriptionHelper.DeleteTimerEventSubscription(context, this, timerSubscriptionID);
			timerSubscriptionID = Guid.Empty;
		}
		if (!checkedInSubscriptionID.Equals(Guid.Empty))
		{
			ExternalEventSubscriptionHelper.DeleteExternalEventSubscription(context, this, checkedInQueueName, checkedInSubscriptionID);
			checkedInSubscriptionID = Guid.Empty;
		}
		if (!uncheckedOutSubscriptionID.Equals(Guid.Empty))
		{
			ExternalEventSubscriptionHelper.DeleteExternalEventSubscription(context, this, uncheckedOutQueueName, uncheckedOutSubscriptionID);
			uncheckedOutSubscriptionID = Guid.Empty;
		}
		if (!checkedOutSubscriptionID.Equals(Guid.Empty))
		{
			ExternalEventSubscriptionHelper.DeleteExternalEventSubscription(context, this, checkedOutQueueName, checkedOutSubscriptionID);
			checkedOutSubscriptionID = Guid.Empty;
		}
	}
}
