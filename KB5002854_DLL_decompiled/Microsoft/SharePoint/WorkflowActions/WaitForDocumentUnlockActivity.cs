#define DEBUG
using System;
using System.Diagnostics;
using System.Workflow.ComponentModel;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

public class WaitForDocumentUnlockActivity : Activity, IActivityEventListener<QueueEventArgs>
{
	private WorkflowContext context;

	private Guid listID;

	private SPItemKey listItemKey;

	private IComparable timerQueueName;

	private IComparable checkedInQueueName;

	private IComparable uncheckedOutQueueName;

	private Guid timerSubscriptionID;

	private Guid checkedInSubscriptionID;

	private Guid uncheckedOutSubscriptionID;

	private int timerExpiresMinutes;

	public void Initialize(WorkflowContext context, Guid listID, SPItemKey listItemKey)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (0 == listID.CompareTo(Guid.Empty))
		{
			throw new ArgumentException("listID");
		}
		if (SPItemKey.IsEmpty(listItemKey))
		{
			throw new ArgumentException("listItemKey");
		}
		Debug.Assert(null == this.context, "Do not call WaitForDocumentUnlockActivity.Initialize() twice.");
		Debug.Assert(0 == this.listID.CompareTo(Guid.Empty), "Do not call WaitForDocumentUnlockActivity.Initialize() twice.");
		Debug.Assert(SPItemKey.IsEmpty(this.listItemKey), "Do not call WaitForDocumentUnlockActivity.Initialize() twice.");
		this.context = context;
		this.listID = listID;
		this.listItemKey = listItemKey;
		timerSubscriptionID = Guid.Empty;
		checkedInSubscriptionID = Guid.Empty;
		uncheckedOutSubscriptionID = Guid.Empty;
		timerExpiresMinutes = 1;
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		if (null == executionContext)
		{
			throw new InvalidOperationException();
		}
		if (context == null || listID.CompareTo(Guid.Empty) == 0 || SPItemKey.IsEmpty(listItemKey))
		{
			throw new InvalidOperationException();
		}
		SPWeb web = context.Web;
		SPList val = web.Lists[listID];
		SPListItem listItem = context.GetListItem(val, listItemKey);
		if ((int)val.BaseType == 1 && !listItem.IsNew && listItem.File != null && IsDocumentLocked(listItem.File, context.CurrentUser))
		{
			DateTime expiresAt = DateTime.UtcNow + new TimeSpan(0, timerExpiresMinutes, 0);
			WorkflowQueue queue = null;
			timerSubscriptionID = TimerEventSubscriptionHelper.CreateTimerEventSubscription(executionContext, base.WorkflowInstanceId, expiresAt, out queue);
			timerQueueName = queue.QueueName;
			queue.RegisterForQueueItemAvailable(this, base.QualifiedName);
			Guid guid = Guid.NewGuid();
			IListItemService service = executionContext.GetService<IListItemService>();
			WorkflowQueue queue2 = null;
			checkedInSubscriptionID = ExternalEventSubscriptionHelper.CreateExternalEventSubscription(executionContext, base.WorkflowInstanceId, typeof(IListItemService), "OnItemCheckedIn", new string[3] { "id", "listId", "itemId" }, new object[3] { guid, listID, listItemKey.Id }, out queue2);
			checkedInQueueName = queue2.QueueName;
			WorkflowQueue queue3 = null;
			uncheckedOutSubscriptionID = ExternalEventSubscriptionHelper.CreateExternalEventSubscription(executionContext, base.WorkflowInstanceId, typeof(IListItemService), "OnItemUncheckedOut", new string[3] { "id", "listId", "itemId" }, new object[3] { guid, listID, listItemKey.Id }, out queue3);
			uncheckedOutQueueName = queue3.QueueName;
			service.InitializeForEvent(guid, listID, listItemKey.Id);
			queue2.RegisterForQueueItemAvailable(this);
			queue3.RegisterForQueueItemAvailable(this);
			ULS.SendTraceTag(963012213u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)100, "Workflow is operating on a document that is checked out or locked for editing. Waiting for the document lock to be released.  Workflow Id: {0}, List Id: {1}, Item Id: {2}", new object[3] { base.WorkflowInstanceId, listID, listItemKey.Id });
			SPWorkflow.CreateHistoryEvent(web, base.WorkflowInstanceId, 11, (SPMember)(object)context.CurrentUser, TimeSpan.MinValue, string.Empty, SR.GetString("LogBeginWaitForDocumentUnlock"), string.Empty);
			return ActivityExecutionStatus.Executing;
		}
		DoUpdate(executionContext);
		return ActivityExecutionStatus.Closed;
	}

	protected virtual void DoUpdate(ActivityExecutionContext executionContext)
	{
	}

	void IActivityEventListener<QueueEventArgs>.OnEvent(object sender, QueueEventArgs e)
	{
		ActivityExecutionContext activityExecutionContext = sender as ActivityExecutionContext;
		SPWeb web = context.Web;
		SPList val = web.Lists[listID];
		SPListItem itemByIdFromList = listItemKey.GetItemByIdFromList(val);
		if (0 == e.QueueName.CompareTo(timerQueueName))
		{
			if (IsDocumentLocked(itemByIdFromList.File, context.CurrentUser))
			{
				TimerEventSubscriptionHelper.DeleteTimerEventSubscription(activityExecutionContext, this, timerSubscriptionID);
				timerSubscriptionID = Guid.Empty;
				if (timerExpiresMinutes < 256)
				{
					timerExpiresMinutes *= 2;
				}
				DateTime expiresAt = DateTime.UtcNow + new TimeSpan(0, timerExpiresMinutes, 0);
				WorkflowQueue queue = null;
				timerSubscriptionID = TimerEventSubscriptionHelper.CreateTimerEventSubscription(activityExecutionContext, base.WorkflowInstanceId, expiresAt, out queue);
				timerQueueName = queue.QueueName;
				queue.RegisterForQueueItemAvailable(this, base.QualifiedName);
				return;
			}
		}
		else
		{
			if (e.QueueName.CompareTo(checkedInQueueName) != 0 && 0 != e.QueueName.CompareTo(uncheckedOutQueueName))
			{
				throw new InvalidOperationException();
			}
			if (IsDocumentLocked(itemByIdFromList.File, context.CurrentUser))
			{
				return;
			}
		}
		if (!timerSubscriptionID.Equals(Guid.Empty))
		{
			TimerEventSubscriptionHelper.DeleteTimerEventSubscription(activityExecutionContext, this, timerSubscriptionID);
			timerSubscriptionID = Guid.Empty;
		}
		if (!checkedInSubscriptionID.Equals(Guid.Empty))
		{
			ExternalEventSubscriptionHelper.DeleteExternalEventSubscription(activityExecutionContext, this, checkedInQueueName, checkedInSubscriptionID);
			checkedInSubscriptionID = Guid.Empty;
		}
		if (!uncheckedOutSubscriptionID.Equals(Guid.Empty))
		{
			ExternalEventSubscriptionHelper.DeleteExternalEventSubscription(activityExecutionContext, this, uncheckedOutQueueName, uncheckedOutSubscriptionID);
			uncheckedOutSubscriptionID = Guid.Empty;
		}
		ULS.SendTraceTag(963012214u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)100, "The document lock has been released.  Workflow Id: {0}, List Id: {1}, Item Id: {2}", new object[3] { base.WorkflowInstanceId, listID, listItemKey.Id });
		SPWorkflow.CreateHistoryEvent(web, base.WorkflowInstanceId, 11, (SPMember)(object)web.CurrentUser, TimeSpan.MinValue, string.Empty, SR.GetString("LogEndWaitForDocumentUnlock"), string.Empty);
		DoUpdate(activityExecutionContext);
		activityExecutionContext.CloseActivity();
	}

	protected virtual bool IsDocumentLocked(SPFile file, SPUser currentUser)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (null == file)
		{
			throw new ArgumentNullException("file");
		}
		if (!file.Exists)
		{
			throw new ArgumentException("file");
		}
		if (currentUser == null)
		{
			throw new ArgumentNullException("currentUser");
		}
		if ((int)file.LockType == 2 && (int)file.CheckOutType == 2)
		{
			return false;
		}
		if ((int)file.LockType == 2 && (int)file.CheckOutType == 0 && file.CheckedOutByUser != null && ((SPMember)file.CheckedOutByUser).ID == ((SPMember)currentUser).ID)
		{
			return false;
		}
		return true;
	}
}
