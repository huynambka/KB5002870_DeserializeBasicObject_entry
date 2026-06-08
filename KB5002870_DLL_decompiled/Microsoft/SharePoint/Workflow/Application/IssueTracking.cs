using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WorkflowActions;
using Microsoft.SharePoint.WorkflowUtil;

namespace Microsoft.SharePoint.Workflow.Application;

[Serializable]
[WorkflowMarkupSource("D:\\dbs\\el\\zlt\\dev\\sts\\wfapps\\issuetracking\\IssueTracking.xoml", "31F2BBB168AEBF3CDFF9AEEACC967BEA")]
public class IssueTracking : SequentialWorkflowActivity, IDisposable
{
	internal const string m_cUseAT = "UseAT";

	private const string v_strCheckDelete = "DeleteOnComplete";

	public Guid m_workflowId = default(Guid);

	public SPWorkflowTaskProperties m_beforeProps = new SPWorkflowTaskProperties();

	public SPWorkflowTaskProperties m_afterProps = new SPWorkflowTaskProperties();

	public string m_emailBody = null;

	public StringDictionary m_emailHeaders = new StringDictionary();

	public SPWorkflowActivationProperties m_creationProps;

	internal bool m_fWorkflowSuccessful = true;

	internal bool m_fSetMetadataOnSuccess = false;

	internal string m_metadataField = null;

	internal string m_metadataValue = null;

	internal bool m_fTaskCompleted = false;

	internal bool m_fStopNow = false;

	internal string m_originatorEmail;

	internal Guid m_emptyGuid = Guid.Empty;

	internal string m_originator;

	internal string m_templateName = null;

	internal int m_cTaskCount = 0;

	internal Hashtable m_creationParams;

	internal int m_defaultTaskType = 0;

	internal string m_defaultTaskDescription = null;

	internal string m_defaultTaskTitle = null;

	internal string m_itemUrl = null;

	internal DateTime m_defaultTaskDueDate = DateTime.MinValue;

	public SPEventType m_alertEventType = (SPEventType)0;

	public SPAlertFrequency m_alertEventFrequency = (SPAlertFrequency)0;

	public Guid m_taskId;

	public Guid m_taskId2;

	public SPWorkflowActivationProperties m_initProps = new SPWorkflowActivationProperties();

	public Hashtable m_itemAProperties = null;

	public Hashtable m_itemBProperties = null;

	private string m_strCompleted = null;

	private string m_strStatus = null;

	public string m_historyDescStart = null;

	public string m_historyDescEnd = null;

	public string m_historyOutcome = null;

	public int m_historyUserId = 0;

	internal string m_statusField = null;

	internal string m_initialState = null;

	internal string m_middleState = null;

	internal string m_finalState = null;

	internal string m_lastState = null;

	internal string[] m_customMessageText = new string[2];

	internal string[] m_customMessageField = new string[2];

	internal string[] m_customMessageTextBody = new string[2];

	internal string[] m_customMessageBodyField = new string[2];

	internal string[] m_dueDateField = new string[2];

	internal string[] m_addFLAT = new string[2];

	internal string[] m_assignedToField = new string[2];

	internal string[] m_customAssignedTo = new string[2];

	internal string[] m_toText = new string[2];

	internal string[] m_subjectText = new string[2];

	internal string[] m_bodyText = new string[2];

	internal bool[] m_addLFCustomMessageBody = new bool[2];

	internal bool[] m_insertLinkToListItem = new bool[2];

	internal bool[] m_addLFDueDate = new bool[2];

	internal bool[] m_addLFCustomMessage = new bool[2];

	internal bool[] m_sendEmailCheck = new bool[2];

	internal bool[] m_toTextCheck = new bool[2];

	internal bool[] m_subjectTextCheck = new bool[2];

	internal bool[] m_bodyTextCheck = new bool[2];

	public TimeSpan m_historyDuration;

	internal DateTime m_startDate;

	public string m_executor = null;

	public SPWorkflowTaskProperties m_afterProperties = new SPWorkflowTaskProperties();

	public SPWorkflowTaskProperties m_beforeProperties = new SPWorkflowTaskProperties();

	public string m_outcome;

	public string m_reason;

	public SPWorkflowTaskProperties m_creationProperties = null;

	private bool m_fGotChanged = false;

	private bool m_fGotDelete = false;

	private bool m_fDoneWaiting = false;

	private CodeActivity WSSTaskScope_wssIssueResolvedcodeCheckFlags;

	private RollbackTask WSSTaskScope_wssIssueResolvedrollbackTask;

	private CodeActivity WSSTaskScope_wssIssueTrackingTaskcodeCheckFlags;

	private RollbackTask WSSTaskScope_wssIssueTrackingTaskrollbackTask;

	private IfElseBranchActivity WSSTaskScope_wssIssueResolvedifElseBranch2;

	private IfElseBranchActivity WSSTaskScope_wssIssueResolvedifElseBranch1;

	private OnWorkflowItemChanged onItemChanged2;

	private OnWorkflowItemDeleted onItemDeleted2;

	private OnTaskChanged WSSTaskScope_wssIssueResolvedonTaskChanged;

	private OnTaskDeleted WSSTaskScope_wssIssueResolvedonTaskDeleted;

	private IfElseBranchActivity WSSTaskScope_wssIssueTrackingTaskifElseBranch2;

	private IfElseBranchActivity WSSTaskScope_wssIssueTrackingTaskifElseBranch1;

	private OnWorkflowItemChanged onItemChanged1;

	private OnWorkflowItemDeleted onItemDeleted1;

	private OnTaskChanged WSSTaskScope_wssIssueTrackingTaskonTaskChanged;

	private OnTaskDeleted WSSTaskScope_wssIssueTrackingTaskonTaskDeleted;

	private CompleteTask WSSTaskScope_wssIssueResolvedcompleteTask;

	private DeleteTask WSSTaskScope_wssIssueResolveddeleteTask;

	private IfElseActivity WSSTaskScope_wssIssueResolvedifElse1;

	private ConditionedActivityGroup WSSTaskScope_wssIssueResolvedconditionedActivityGroup1;

	private CodeActivity WSSTaskScope_wssIssueResolvedcodeClearFlags;

	private CompleteTask WSSTaskScope_wssIssueTrackingTaskcompleteTask;

	private DeleteTask WSSTaskScope_wssIssueTrackingTaskdeleteTask;

	private IfElseActivity WSSTaskScope_wssIssueTrackingTaskifElse1;

	private ConditionedActivityGroup WSSTaskScope_wssIssueTrackingTaskconditionedActivityGroup1;

	private CodeActivity WSSTaskScope_wssIssueTrackingTaskcodeClearFlags;

	private IfElseBranchActivity WSSTaskScope_wssIssueTrackingCompleteTask2;

	private IfElseBranchActivity WSSTaskScope_wssIssueResolvedifElseBranch3;

	private SequenceActivity WSSTaskScope_wssIssueResolvedsequence1;

	private SendEmail sendEmail2;

	private IfElseBranchActivity WSSTaskScope_wssIssueTrackingCompleteTask1;

	private IfElseBranchActivity WSSTaskScope_wssIssueTrackingTaskifElseBranch3;

	private SequenceActivity WSSTaskScope_wssIssueTrackingTasksequence1;

	private IfElseActivity WSSTaskScope_wssIssueResolvedifElse2;

	private WhileActivity WSSTaskScope_wssIssueResolvedwhile1;

	private CreateTask WSSTaskScope_wssIssueResolvedcreateTask;

	private CodeActivity WSSTaskScope_wssIssueResolvedcodeGetTaskProps;

	private IfElseBranchActivity WSSTaskScope_wssIssueSendEmailIfElseBranch2;

	private IfElseActivity WSSTaskScope_wssIssueTrackingTaskifElse2;

	private WhileActivity WSSTaskScope_wssIssueTrackingTaskwhile1;

	private CreateTask WSSTaskScope_wssIssueTrackingTaskcreateTask;

	private CodeActivity WSSTaskScope_wssIssueTrackingTaskcodeGetTaskProps;

	private SynchronizationScopeActivity wssIssueResolved;

	private IfElseActivity WSSTaskScope_wssIssueSendEmailIfElse2;

	private IfElseBranchActivity WSSTaskScope_wssIssueTrackingCreateFirstTaskBranch;

	private SendEmail sendEmail1;

	private IfElseBranchActivity WSSTaskScope_wssIssueTrackingCreateSecondTaskBranch;

	private IfElseActivity WSSTaskScope_wssIssueTrackingCreateFirstTask;

	private IfElseBranchActivity WSSTaskScope_wssIssueSendEmailIfElseBranch1;

	private IfElseActivity WSSTaskScope_wssIssueTrackingCreateSecondTask;

	private SynchronizationScopeActivity wssIssueTrackingTask;

	private IfElseActivity WSSTaskScope_wssIssueSendEmailIfElse1;

	private CodeActivity WSSTaskScope_wssIssueTrackingTaskcodeResetTaskIds;

	private SynchronizationScopeActivity wssIssueTrackingTaskAll;

	private LogToHistoryListActivity codeLogCompletionHistory;

	private WhileActivity WSSTaskScope_wssIssueAll;

	private LogToHistoryListActivity codeLogActivationHistory;

	private OnWorkflowActivated onWorkflowActivated1;

	private IssueTracking MyWorkflow => this;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public SPWeb WorkflowWeb => m_initProps.Web;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public SPListItem WorkflowItem
	{
		get
		{
			if (!m_fStopNow)
			{
				return m_initProps.Item;
			}
			return null;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	internal string WorkflowItemUrl
	{
		get
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Invalid comparison between Unknown and I4
			if (m_itemUrl == null)
			{
				string text = null;
				if ((int)WorkflowItem.ParentList.BaseType == 1)
				{
					text = WorkflowItem.Url;
				}
				else
				{
					SPForm val = WorkflowItem.ParentList.Forms[(PAGETYPE)4];
					text = val.Url + "?ID=" + ((SPItem)WorkflowItem).ID;
				}
				if (!WorkflowWeb.ServerRelativeUrl.Equals("/"))
				{
					text = WorkflowWeb.ServerRelativeUrl + "/" + text;
				}
				m_itemUrl = SPHttpUtility.UrlPathEncode(WorkflowWeb.Site.MakeFullUrl(text), false, true);
			}
			return m_itemUrl;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public SPList WorkflowTaskList => m_initProps.TaskList;

	public new void Dispose()
	{
		if (m_creationProps != null)
		{
			m_creationProps.Dispose();
		}
		if (m_initProps != null)
		{
			m_initProps.Dispose();
		}
	}

	public void OnWorkflowActivated(object sender, EventArgs e)
	{
		SPField val = null;
		m_workflowId = m_initProps.WorkflowId;
		m_startDate = DateTime.UtcNow;
		m_originator = m_initProps.Originator;
		m_originatorEmail = m_initProps.OriginatorEmail;
		m_templateName = m_initProps.TemplateName;
		if (!string.IsNullOrEmpty(m_originator) && GetUser(m_originator, out var user))
		{
			m_historyUserId = ((SPMember)user).ID;
		}
		m_defaultTaskTitle = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingTaskTitle"), m_originatorEmail, WorkflowItem.Title, WorkflowItemUrl);
		m_defaultTaskDescription = LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingTaskDescription");
		m_creationParams = XmlUtil.XmlToHashtable(m_initProps.InitiationData);
		if (GetParam(m_creationParams, "StatusField", out var value))
		{
			m_statusField = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "InitialState", out value))
		{
			m_initialState = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "MiddleState", out value))
		{
			m_middleState = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "FinalState", out value))
		{
			m_finalState = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "CustomMessageText", out value))
		{
			m_customMessageText[0] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "CustomMessageField", out value))
		{
			m_customMessageField[0] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "CustomMessageTextBody", out value))
		{
			m_customMessageTextBody[0] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "CustomMessageBodyField", out value))
		{
			m_customMessageBodyField[0] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "DueDateField", out value))
		{
			m_dueDateField[0] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "AddLFAT", out value))
		{
			m_addFLAT[0] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "AssignedToField", out value))
		{
			m_assignedToField[0] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "CustomAssignedTo", out value))
		{
			m_customAssignedTo[0] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "ToText", out value))
		{
			m_toText[0] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "SubjectText", out value))
		{
			m_subjectText[0] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "BodyText", out value))
		{
			m_bodyText[0] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "AddLFCustomMessage", out value))
		{
			m_addLFCustomMessage[0] = ToBool(value, m_addLFCustomMessage[0]);
		}
		if (GetParam(m_creationParams, "AddLFCustomMessageBody", out value))
		{
			m_addLFCustomMessageBody[0] = ToBool(value, m_addLFCustomMessageBody[0]);
		}
		if (GetParam(m_creationParams, "InsertLinkToListItem", out value))
		{
			m_insertLinkToListItem[0] = ToBool(value, m_insertLinkToListItem[0]);
		}
		if (GetParam(m_creationParams, "AddLFDueDate", out value))
		{
			m_addLFDueDate[0] = ToBool(value, m_addLFDueDate[0]);
		}
		if (GetParam(m_creationParams, "SendEmailCheck", out value))
		{
			m_sendEmailCheck[0] = ToBool(value, m_sendEmailCheck[0]);
		}
		if (GetParam(m_creationParams, "ToTextCheck", out value))
		{
			m_toTextCheck[0] = ToBool(value, m_toTextCheck[0]);
		}
		if (GetParam(m_creationParams, "SubjectTextCheck", out value))
		{
			m_subjectTextCheck[0] = ToBool(value, m_subjectTextCheck[0]);
		}
		if (GetParam(m_creationParams, "BodyTextCheck", out value))
		{
			m_bodyTextCheck[0] = ToBool(value, m_bodyTextCheck[0]);
		}
		if (GetParam(m_creationParams, "CustomMessageText2", out value))
		{
			m_customMessageText[1] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "CustomMessageField2", out value))
		{
			m_customMessageField[1] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "CustomMessageTextBody2", out value))
		{
			m_customMessageTextBody[1] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "CustomMessageBodyField2", out value))
		{
			m_customMessageBodyField[1] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "DueDateField2", out value))
		{
			m_dueDateField[1] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "AddLFAT2", out value))
		{
			m_addFLAT[1] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "AssignedToField2", out value))
		{
			m_assignedToField[1] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "CustomAssignedTo2", out value))
		{
			m_customAssignedTo[1] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "ToText2", out value))
		{
			m_toText[1] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "SubjectText2", out value))
		{
			m_subjectText[1] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "BodyText2", out value))
		{
			m_bodyText[1] = ToUnescapedString(value);
		}
		if (GetParam(m_creationParams, "AddLFCustomMessage2", out value))
		{
			m_addLFCustomMessage[1] = ToBool(value, m_addLFCustomMessage[0]);
		}
		if (GetParam(m_creationParams, "AddLFCustomMessageBody2", out value))
		{
			m_addLFCustomMessageBody[1] = ToBool(value, m_addLFCustomMessageBody[0]);
		}
		if (GetParam(m_creationParams, "InsertLinkToListItem2", out value))
		{
			m_insertLinkToListItem[1] = ToBool(value, m_insertLinkToListItem[0]);
		}
		if (GetParam(m_creationParams, "AddLFDueDate2", out value))
		{
			m_addLFDueDate[1] = ToBool(value, m_addLFDueDate[0]);
		}
		if (GetParam(m_creationParams, "SendEmailCheck2", out value))
		{
			m_sendEmailCheck[1] = ToBool(value, m_sendEmailCheck[0]);
		}
		if (GetParam(m_creationParams, "ToTextCheck2", out value))
		{
			m_toTextCheck[1] = ToBool(value, m_toTextCheck[0]);
		}
		if (GetParam(m_creationParams, "SubjectTextCheck2", out value))
		{
			m_subjectTextCheck[1] = ToBool(value, m_subjectTextCheck[0]);
		}
		if (GetParam(m_creationParams, "BodyTextCheck2", out value))
		{
			m_bodyTextCheck[1] = ToBool(value, m_bodyTextCheck[0]);
		}
		m_statusField = FixUpFieldName(m_statusField);
		m_customMessageField[0] = FixUpFieldName(m_customMessageField[0]);
		m_customMessageField[1] = FixUpFieldName(m_customMessageField[1]);
		m_customMessageBodyField[0] = FixUpFieldName(m_customMessageBodyField[0]);
		m_customMessageBodyField[1] = FixUpFieldName(m_customMessageBodyField[1]);
		m_dueDateField[0] = FixUpFieldName(m_dueDateField[0]);
		m_dueDateField[1] = FixUpFieldName(m_dueDateField[1]);
		m_assignedToField[0] = FixUpFieldName(m_assignedToField[0]);
		m_assignedToField[1] = FixUpFieldName(m_assignedToField[1]);
		if (null == ((SPItem)WorkflowItem)[m_statusField])
		{
			((SPItem)WorkflowItem)[m_statusField] = m_initialState;
			((SPItem)WorkflowItem).Update();
			m_lastState = m_initialState;
		}
		else
		{
			m_lastState = ((SPItem)WorkflowItem)[m_statusField].ToString();
		}
		if (m_lastState.Equals(m_finalState))
		{
			m_historyDescStart = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingHistoryStartItemCompleted"), WorkflowItemUrl, m_statusField, ((SPItem)WorkflowItem)[m_statusField].ToString());
		}
		else
		{
			m_historyDescStart = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingStartedHistory"), WorkflowItemUrl);
		}
		m_historyDescEnd = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingClosedHistory"), WorkflowItemUrl);
		m_strCompleted = LocUtil.GetResourceString(WorkflowWeb, "idsItemRWf_Completed");
		try
		{
			val = WorkflowTaskList.Fields[SPBuiltInFieldId.TaskStatus];
		}
		catch (ArgumentException)
		{
			try
			{
				val = WorkflowTaskList.Fields.GetFieldByInternalName("Status");
			}
			catch (ArgumentException)
			{
			}
		}
		if (val != null)
		{
			m_strStatus = val.InternalName;
			return;
		}
		throw new MissingFieldException();
	}

	private string FixUpFieldName(string strIdOrInternalName)
	{
		string result = null;
		if (!string.IsNullOrEmpty(strIdOrInternalName))
		{
			SPField val = null;
			try
			{
				try
				{
					Guid guid = new Guid(strIdOrInternalName);
					val = ((SPItem)WorkflowItem).Fields[guid];
				}
				catch (FormatException)
				{
					val = ((SPItem)WorkflowItem).Fields.GetFieldByInternalName(strIdOrInternalName);
				}
			}
			catch (ArgumentException)
			{
			}
			if (null != val)
			{
				result = val.InternalName;
			}
		}
		return result;
	}

	internal SPWorkflowTaskProperties CreateNewTask(int taskType)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		string text = null;
		string text2 = null;
		string text3 = null;
		DateTime dueDate = m_defaultTaskDueDate;
		if (taskType != 0 && taskType != 1)
		{
			return null;
		}
		text = GetTaskAssignedToEmailOrUser(taskType, fEmail: false);
		if (m_addLFDueDate[taskType] && m_dueDateField[taskType] != null && ((SPItem)WorkflowItem)[m_dueDateField[taskType]] != null)
		{
			dueDate = (DateTime)((SPItem)WorkflowItem)[m_dueDateField[taskType]];
		}
		text3 = GetTaskTitle(taskType);
		text2 = SPHttpUtility.HtmlEncode(m_customMessageTextBody[taskType]);
		if (m_addLFCustomMessageBody[taskType] && m_customMessageBodyField[taskType] != null && ((SPItem)WorkflowItem)[m_customMessageBodyField[taskType]] != null)
		{
			text2 = text2 + " " + (string)((SPItem)WorkflowItem)[m_customMessageBodyField[taskType]];
		}
		if (m_insertLinkToListItem[taskType])
		{
			text2 = text2 + " " + WorkflowItemUrl;
		}
		if (string.IsNullOrEmpty(text2))
		{
			text2 = m_defaultTaskDescription;
		}
		SPWorkflowTaskProperties val = new SPWorkflowTaskProperties();
		val.Description = text2;
		val.DueDate = dueDate;
		val.TaskType = taskType;
		val.Title = text3;
		val.StartDate = WorkflowWeb.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
		switch (taskType)
		{
		case 0:
			m_fTaskCompleted = false;
			if (string.IsNullOrEmpty(text3))
			{
				val.Title = m_defaultTaskTitle;
			}
			break;
		case 1:
			m_fTaskCompleted = false;
			if (string.IsNullOrEmpty(text3))
			{
				val.Title = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingTaskTitleResolved"), m_originatorEmail, WorkflowItem.Title, WorkflowItemUrl);
			}
			break;
		}
		val.AssignedTo = text;
		m_cTaskCount++;
		m_fDoneWaiting = false;
		ClearFlags(null, null);
		return val;
	}

	public void OnTaskDeleted(Guid taskId, SPWorkflowTaskProperties creationProperties, string executor)
	{
	}

	public void IsTaskDeleted(Guid taskId, SPWorkflowTaskProperties creationProperties, string executor)
	{
	}

	public void OnBeforeStartedEmail(object sender, EventArgs e)
	{
		string workflowItemUrl = WorkflowItemUrl;
		string text = m_originatorEmail;
		string text2 = null;
		string text3 = null;
		text2 = m_toText[m_cTaskCount];
		if (!string.IsNullOrEmpty(text2))
		{
			text = text2;
		}
		if (m_toTextCheck[m_cTaskCount])
		{
			text = ((!string.IsNullOrEmpty(text)) ? (text + "; " + GetTaskAssignedToEmailOrUser(m_cTaskCount, fEmail: true)) : GetTaskAssignedToEmailOrUser(m_cTaskCount, fEmail: true));
		}
		text3 = m_subjectText[m_cTaskCount];
		if (m_subjectTextCheck[m_cTaskCount])
		{
			text3 = text3 + " " + GetTaskTitle(m_cTaskCount);
		}
		m_emailHeaders.Clear();
		m_emailHeaders["to"] = text;
		m_emailHeaders["subject"] = text3;
		m_emailBody = SPHttpUtility.HtmlEncode(m_bodyText[m_cTaskCount]);
		if (m_bodyTextCheck[m_cTaskCount])
		{
			string emailBody = m_emailBody;
			m_emailBody = emailBody + "<br><br><a href=\"" + workflowItemUrl + "\">" + workflowItemUrl + "</a>";
		}
	}

	private string GetTaskTitle(int state)
	{
		string text = null;
		text = SPHttpUtility.HtmlEncode(m_customMessageText[state]);
		if (m_addLFCustomMessage[state] && m_customMessageField[state] != null && ((SPItem)WorkflowItem)[m_customMessageField[state]] != null)
		{
			text = text + " " + ((SPItem)WorkflowItem)[m_customMessageField[state]].ToString();
		}
		return text;
	}

	private string GetTaskAssignedToEmailOrUser(int state, bool fEmail)
	{
		string text = null;
		string text2 = null;
		SPUser user;
		if ("UseAT" == m_addFLAT[state])
		{
			if (m_assignedToField[state] != null && ((SPItem)WorkflowItem)[m_assignedToField[state]] != null)
			{
				text2 = (string)((SPItem)WorkflowItem)[m_assignedToField[state]];
			}
			if (string.IsNullOrEmpty(text2) || !GetUser(text2, out user))
			{
				return fEmail ? m_originatorEmail : m_originator;
			}
			return fEmail ? user.Email : ((SPPrincipal)user).LoginName;
		}
		if (fEmail && !string.IsNullOrEmpty(m_customAssignedTo[state]) && GetUser(m_customAssignedTo[state], out user))
		{
			return user.Email;
		}
		return m_customAssignedTo[state];
	}

	public SPListItem WorkflowTaskItem(Guid taskId)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		SPList workflowTaskList = WorkflowTaskList;
		SPListItem result = null;
		if (workflowTaskList == null)
		{
			return null;
		}
		string text = "<Where>";
		string text2 = text;
		string[] array = new string[6] { text2, "<Eq><FieldRef ID=\"", null, null, null, null };
		Guid gUID = SPBuiltInFieldId.GUID;
		array[2] = gUID.ToString("B");
		array[3] = "\"/><Value Type=\"Guid\">";
		array[4] = taskId.ToString();
		array[5] = "</Value></Eq>";
		text = string.Concat(array);
		text += "</Where>";
		text += "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />";
		SPQuery val = new SPQuery();
		val.Query = text;
		val.MeetingInstanceId = -2;
		val.RowLimit = 1u;
		try
		{
			SPListItemCollection items = workflowTaskList.GetItems(val);
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val2 = item;
				string text3 = (string)((SPItem)val2)["GUID"];
				if (text3 != null && taskId == new Guid(text3))
				{
					result = val2;
					break;
				}
			}
		}
		catch
		{
		}
		return result;
	}

	internal bool GetUser(string userName, out SPUser user)
	{
		return FormUtil.GetSPUserFromName(WorkflowWeb, userName, out user);
	}

	internal SPWorkflowTaskProperties GetCreationProperties()
	{
		return CreateNewTask(m_cTaskCount);
	}

	internal bool IsTaskCompleted(Guid taskId, SPWorkflowTaskProperties creationProps, Hashtable properties, string executor, out string outcome)
	{
		outcome = null;
		string text = null;
		SPListItem val = WorkflowTaskItem(taskId);
		SPListItem workflowItem = WorkflowItem;
		if (workflowItem == null || val == null || m_fStopNow)
		{
			return m_fTaskCompleted;
		}
		if (creationProps.TaskType == 0 && (string)((SPItem)val)[m_strStatus] == m_strCompleted)
		{
			if (!m_middleState.Equals(((SPItem)workflowItem)[m_statusField].ToString()) && !m_finalState.Equals(((SPItem)workflowItem)[m_statusField].ToString()))
			{
				((SPItem)workflowItem)[m_statusField] = m_middleState;
				m_lastState = m_middleState;
				if ("UseAT" == m_addFLAT[creationProps.TaskType] && "UseAT" == m_addFLAT[creationProps.TaskType + 1])
				{
					string value = null;
					if (null != m_assignedToField[creationProps.TaskType + 1])
					{
						value = ((SPItem)workflowItem)[m_assignedToField[creationProps.TaskType + 1]].ToString();
					}
					if (!string.IsNullOrEmpty(value) && null != m_assignedToField[creationProps.TaskType])
					{
						((SPItem)workflowItem)[m_assignedToField[creationProps.TaskType]] = ((SPItem)workflowItem)[m_assignedToField[creationProps.TaskType + 1]];
					}
				}
				((SPItem)workflowItem).Update();
				text = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingChangeHistory"), WorkflowItemUrl, m_initProps.List, m_statusField, ((SPItem)WorkflowItem)[m_statusField].ToString());
			}
			m_fTaskCompleted = true;
		}
		if (creationProps.TaskType == 1 && (string)((SPItem)val)[m_strStatus] == m_strCompleted)
		{
			if (!m_finalState.Equals(((SPItem)workflowItem)[m_statusField].ToString()) && !m_initialState.Equals(((SPItem)workflowItem)[m_statusField].ToString()))
			{
				((SPItem)workflowItem)[m_statusField] = m_finalState;
				m_lastState = m_finalState;
				((SPItem)workflowItem).Update();
				text = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingChangeHistory"), WorkflowItemUrl, m_initProps.List, m_statusField, ((SPItem)WorkflowItem)[m_statusField].ToString());
			}
			m_fTaskCompleted = true;
		}
		if (m_middleState.Equals(((SPItem)workflowItem)[m_statusField].ToString()))
		{
			outcome = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingClosed"));
		}
		else if (m_finalState.Equals(((SPItem)workflowItem)[m_statusField].ToString()))
		{
			outcome = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingClosed"));
		}
		else if (m_initialState.Equals(((SPItem)workflowItem)[m_statusField].ToString()))
		{
			outcome = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingResolvedDueToBackwardStage"));
		}
		if (m_fTaskCompleted && null != text)
		{
			SPUser user = null;
			if (!string.IsNullOrEmpty(m_executor))
			{
				GetUser(m_executor, out user);
			}
			AddHistoryEvent(WorkflowWeb, (SPWorkflowHistoryEventType)6, user, outcome, text, "", WorkflowWeb.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).Subtract(m_creationProperties.StartDate));
		}
		return m_fTaskCompleted;
	}

	public void FIssueNotResolved(object sender, ConditionalEventArgs e)
	{
		if (m_fStopNow || (((SPItem)WorkflowItem)[m_statusField] != null && ((SPItem)WorkflowItem)[m_statusField].ToString() == m_middleState))
		{
			e.Result = false;
		}
		else
		{
			FIssueNotClosed(sender, e);
		}
	}

	public void FIssueNotClosed(object sender, ConditionalEventArgs e)
	{
		if (m_fStopNow || (((SPItem)WorkflowItem)[m_statusField] != null && ((SPItem)WorkflowItem)[m_statusField].ToString() == m_finalState))
		{
			e.Result = false;
		}
		else
		{
			e.Result = true;
		}
	}

	public void FShouldCompleteFirstTask(object sender, ConditionalEventArgs e)
	{
		e.Result = 1 == m_cTaskCount && null != WorkflowTaskItem(m_taskId);
	}

	public void FShouldCompleteSecondTask(object sender, ConditionalEventArgs e)
	{
		e.Result = 2 == m_cTaskCount && null != WorkflowTaskItem(m_taskId2);
	}

	internal bool IsChangeAllowed(Guid taskId, SPWorkflowTaskProperties beforeProperties, SPWorkflowTaskProperties afterProperties, string executor, out string reason)
	{
		reason = null;
		return true;
	}

	public void OnTaskChanged(object sender, EventArgs e)
	{
	}

	public void OnItemDeleted(object sender, EventArgs e)
	{
		m_fStopNow = true;
		m_historyOutcome = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingHistoryOutcomeItemDeleted"));
	}

	public void OnItemChanged(object sender, EventArgs e)
	{
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected O, but got Unknown
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Expected O, but got Unknown
		string text = null;
		string outcome = null;
		if (m_fStopNow)
		{
			return;
		}
		if (((SPItem)WorkflowItem)[m_statusField] != null && ((SPItem)WorkflowItem)[m_statusField].ToString() == m_finalState && m_lastState != m_finalState)
		{
			SPListItem val = WorkflowTaskItem((m_cTaskCount == 1) ? m_taskId : m_taskId2);
			if (null != val)
			{
				((SPItem)val)[m_strStatus] = m_strCompleted;
				((SPItem)val).Update();
			}
			m_fGotChanged = true;
			m_lastState = m_finalState;
			text = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingChangeHistory"), WorkflowItemUrl, m_initProps.List, m_statusField, ((SPItem)WorkflowItem)[m_statusField].ToString());
			outcome = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingClosed"));
		}
		else if (((SPItem)WorkflowItem)[m_statusField] != null && ((SPItem)WorkflowItem)[m_statusField].ToString() == m_middleState && m_lastState != m_middleState)
		{
			SPListItem val = WorkflowTaskItem(m_taskId);
			if (null != val)
			{
				((SPItem)val)[m_strStatus] = m_strCompleted;
				((SPItem)val).Update();
			}
			m_fGotChanged = true;
			m_lastState = m_middleState;
			text = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingChangeHistory"), WorkflowItemUrl, m_initProps.List, m_statusField, ((SPItem)WorkflowItem)[m_statusField].ToString());
			outcome = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingClosed"));
		}
		else if (((SPItem)WorkflowItem)[m_statusField] != null && ((SPItem)WorkflowItem)[m_statusField].ToString() == m_initialState && m_lastState != m_initialState)
		{
			SPListItem val = WorkflowTaskItem((m_cTaskCount == 1) ? m_taskId : m_taskId2);
			if (null != val)
			{
				((SPItem)val)[m_strStatus] = m_strCompleted;
				((SPItem)val).Update();
			}
			m_fGotChanged = true;
			m_lastState = m_initialState;
			text = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingChange2To1History"), WorkflowItemUrl, m_initProps.List, m_statusField, ((SPItem)WorkflowItem)[m_statusField].ToString());
			outcome = string.Format(LocUtil.GetResourceString(WorkflowWeb, "idsIssueTrackingResolvedDueToBackwardStage"));
		}
		if (m_fGotChanged && null != text)
		{
			SPUser user = null;
			if (!string.IsNullOrEmpty(((ExternalDataEventArgs)(SPItemEventArgs)e).Identity))
			{
				GetUser(((ExternalDataEventArgs)(SPItemEventArgs)e).Identity, out user);
			}
			AddHistoryEvent(WorkflowWeb, (SPWorkflowHistoryEventType)6, user, outcome, text, "", WorkflowWeb.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).Subtract(m_creationProperties.StartDate));
		}
	}

	private static bool GetParam(Hashtable parameters, string key, out string value)
	{
		value = parameters[key] as string;
		return !string.IsNullOrEmpty(value);
	}

	private static string ToUnescapedString(object input)
	{
		if (!(input is string))
		{
			return input.ToString();
		}
		return SPHttpUtility.HtmlDecode((string)input);
	}

	internal static bool ToBool(object input, bool def)
	{
		try
		{
			if (!(input is bool result))
			{
				if (input is string)
				{
					return bool.Parse((string)input);
				}
				return def;
			}
			return result;
		}
		catch
		{
			return def;
		}
	}

	public void LogCompletionHistory(object sender, EventArgs e)
	{
		m_historyDuration = DateTime.UtcNow.Subtract(m_startDate);
	}

	internal static void AddHistoryEvent(SPWeb web, SPWorkflowHistoryEventType eventId, SPUser user, string outcome, string desc, string otherData, TimeSpan span)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected I4, but got Unknown
		if (outcome.Length > 255)
		{
			outcome = outcome.Substring(0, 252) + "...";
		}
		if (desc.Length > 255)
		{
			desc = desc.Substring(0, 252) + "...";
		}
		SPWorkflow.CreateHistoryEvent(web, WorkflowEnvironment.WorkflowInstanceId, (int)eventId, (SPMember)(object)user, span, outcome, desc, otherData);
	}

	public void NeedRollback(object sender, ConditionalEventArgs e)
	{
		if (m_fGotDelete)
		{
			e.Result = false;
		}
		else
		{
			e.Result = !IsChangeAllowed((m_cTaskCount == 1) ? m_taskId : m_taskId2, m_beforeProperties, m_afterProperties, m_executor, out m_reason);
		}
	}

	public void SendEmailState(object sender, ConditionalEventArgs e)
	{
		e.Result = m_sendEmailCheck[m_cTaskCount];
	}

	public void ShouldDelete(object sender, ConditionalEventArgs e)
	{
		try
		{
			e.Result = bool.Parse("DeleteOnComplete");
		}
		catch
		{
			e.Result = false;
		}
	}

	public void WaitingForTask(object sender, ConditionalEventArgs e)
	{
		e.Result = !m_fDoneWaiting;
	}

	public void NeedProcessEvent(object sender, ConditionalEventArgs e)
	{
		e.Result = m_fGotChanged || m_fGotDelete || m_fStopNow;
	}

	public void FalseFunction(object sender, ConditionalEventArgs e)
	{
		e.Result = false;
	}

	public void TrueFunction(object sender, ConditionalEventArgs e)
	{
		e.Result = true;
	}

	public void ClearFlags(object sender, EventArgs e)
	{
		m_fGotChanged = false;
		m_fGotDelete = false;
	}

	public void OnMyTaskChanged(object sender, EventArgs e)
	{
		m_fGotChanged = true;
	}

	public void OnMyTaskDeleted(object sender, EventArgs e)
	{
		m_fGotDelete = true;
	}

	public void CheckFlags(object sender, EventArgs e)
	{
		if (m_fStopNow)
		{
			OnTaskDeleted(m_taskId, m_creationProperties, m_executor);
			m_fDoneWaiting = true;
		}
		if (!m_fGotChanged)
		{
			return;
		}
		m_fDoneWaiting = IsTaskCompleted((m_cTaskCount == 1) ? m_taskId : m_taskId2, m_creationProperties, m_afterProperties.ExtendedProperties, m_executor, out m_outcome);
		if (!m_fDoneWaiting && WorkflowItem != null && null == WorkflowTaskItem((m_cTaskCount == 1) ? m_taskId : m_taskId2))
		{
			if (m_cTaskCount == 1 && (m_middleState.Equals(((SPItem)WorkflowItem)[m_statusField].ToString()) || m_finalState.Equals(((SPItem)WorkflowItem)[m_statusField].ToString())))
			{
				m_fDoneWaiting = true;
			}
			else if (m_cTaskCount == 2 && m_finalState.Equals(((SPItem)WorkflowItem)[m_statusField].ToString()))
			{
				m_fDoneWaiting = true;
			}
		}
	}

	public void GetTaskProps(object sender, EventArgs e)
	{
		if (m_cTaskCount == 0 && m_middleState == ((SPItem)WorkflowItem)[m_statusField].ToString())
		{
			m_cTaskCount++;
		}
		m_creationProperties = GetCreationProperties();
	}

	public void ResetTaskIds(object sender, EventArgs e)
	{
		m_taskId = Guid.NewGuid();
		m_taskId2 = Guid.NewGuid();
		m_cTaskCount = 0;
	}

	public IssueTracking()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected O, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected O, but got Unknown
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Expected O, but got Unknown
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Expected O, but got Unknown
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Expected O, but got Unknown
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Expected O, but got Unknown
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Expected O, but got Unknown
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Expected O, but got Unknown
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Expected O, but got Unknown
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Expected O, but got Unknown
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Expected O, but got Unknown
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Expected O, but got Unknown
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Expected O, but got Unknown
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Expected O, but got Unknown
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Expected O, but got Unknown
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Expected O, but got Unknown
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Expected O, but got Unknown
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Expected O, but got Unknown
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Expected O, but got Unknown
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Expected O, but got Unknown
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Expected O, but got Unknown
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Expected O, but got Unknown
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Expected O, but got Unknown
		base.CanModifyActivities = true;
		ActivityBind activityBind = new ActivityBind();
		ActivityBind activityBind2 = new ActivityBind();
		ActivityBind activityBind3 = new ActivityBind();
		CorrelationToken correlationToken = new CorrelationToken();
		ActivityBind activityBind4 = new ActivityBind();
		ActivityBind activityBind5 = new ActivityBind();
		ActivityBind activityBind6 = new ActivityBind();
		CorrelationToken correlationToken2 = new CorrelationToken();
		ActivityBind activityBind7 = new ActivityBind();
		CodeCondition codeCondition = new CodeCondition();
		ActivityBind activityBind8 = new ActivityBind();
		ActivityBind activityBind9 = new ActivityBind();
		ActivityBind activityBind10 = new ActivityBind();
		ActivityBind activityBind11 = new ActivityBind();
		ActivityBind activityBind12 = new ActivityBind();
		CodeCondition codeCondition2 = new CodeCondition();
		CorrelationToken correlationToken3 = new CorrelationToken();
		ActivityBind activityBind13 = new ActivityBind();
		ActivityBind activityBind14 = new ActivityBind();
		ActivityBind activityBind15 = new ActivityBind();
		ActivityBind activityBind16 = new ActivityBind();
		ActivityBind activityBind17 = new ActivityBind();
		CodeCondition codeCondition3 = new CodeCondition();
		CorrelationToken correlationToken4 = new CorrelationToken();
		ActivityBind activityBind18 = new ActivityBind();
		ActivityBind activityBind19 = new ActivityBind();
		ActivityBind activityBind20 = new ActivityBind();
		ActivityBind activityBind21 = new ActivityBind();
		ActivityBind activityBind22 = new ActivityBind();
		ActivityBind activityBind23 = new ActivityBind();
		CodeCondition codeCondition4 = new CodeCondition();
		CorrelationToken correlationToken5 = new CorrelationToken();
		ActivityBind activityBind24 = new ActivityBind();
		ActivityBind activityBind25 = new ActivityBind();
		ActivityBind activityBind26 = new ActivityBind();
		ActivityBind activityBind27 = new ActivityBind();
		CodeCondition codeCondition5 = new CodeCondition();
		CorrelationToken correlationToken6 = new CorrelationToken();
		ActivityBind activityBind28 = new ActivityBind();
		CodeCondition codeCondition6 = new CodeCondition();
		ActivityBind activityBind29 = new ActivityBind();
		ActivityBind activityBind30 = new ActivityBind();
		ActivityBind activityBind31 = new ActivityBind();
		ActivityBind activityBind32 = new ActivityBind();
		ActivityBind activityBind33 = new ActivityBind();
		CodeCondition codeCondition7 = new CodeCondition();
		CorrelationToken correlationToken7 = new CorrelationToken();
		ActivityBind activityBind34 = new ActivityBind();
		ActivityBind activityBind35 = new ActivityBind();
		ActivityBind activityBind36 = new ActivityBind();
		ActivityBind activityBind37 = new ActivityBind();
		ActivityBind activityBind38 = new ActivityBind();
		CodeCondition codeCondition8 = new CodeCondition();
		CorrelationToken correlationToken8 = new CorrelationToken();
		ActivityBind activityBind39 = new ActivityBind();
		ActivityBind activityBind40 = new ActivityBind();
		ActivityBind activityBind41 = new ActivityBind();
		ActivityBind activityBind42 = new ActivityBind();
		ActivityBind activityBind43 = new ActivityBind();
		ActivityBind activityBind44 = new ActivityBind();
		CodeCondition codeCondition9 = new CodeCondition();
		CorrelationToken correlationToken9 = new CorrelationToken();
		ActivityBind activityBind45 = new ActivityBind();
		ActivityBind activityBind46 = new ActivityBind();
		ActivityBind activityBind47 = new ActivityBind();
		ActivityBind activityBind48 = new ActivityBind();
		CodeCondition codeCondition10 = new CodeCondition();
		CorrelationToken correlationToken10 = new CorrelationToken();
		ActivityBind activityBind49 = new ActivityBind();
		ActivityBind activityBind50 = new ActivityBind();
		CorrelationToken correlationToken11 = new CorrelationToken();
		ActivityBind activityBind51 = new ActivityBind();
		CorrelationToken correlationToken12 = new CorrelationToken();
		ActivityBind activityBind52 = new ActivityBind();
		CodeCondition codeCondition11 = new CodeCondition();
		ActivityBind activityBind53 = new ActivityBind();
		ActivityBind activityBind54 = new ActivityBind();
		ActivityBind activityBind55 = new ActivityBind();
		CorrelationToken correlationToken13 = new CorrelationToken();
		ActivityBind activityBind56 = new ActivityBind();
		CorrelationToken correlationToken14 = new CorrelationToken();
		ActivityBind activityBind57 = new ActivityBind();
		CodeCondition codeCondition12 = new CodeCondition();
		ActivityBind activityBind58 = new ActivityBind();
		ActivityBind activityBind59 = new ActivityBind();
		CodeCondition codeCondition13 = new CodeCondition();
		ActivityBind activityBind60 = new ActivityBind();
		CodeCondition codeCondition14 = new CodeCondition();
		ActivityBind activityBind61 = new ActivityBind();
		ActivityBind activityBind62 = new ActivityBind();
		ActivityBind activityBind63 = new ActivityBind();
		ActivityBind activityBind64 = new ActivityBind();
		CorrelationToken correlationToken15 = new CorrelationToken();
		ActivityBind activityBind65 = new ActivityBind();
		CodeCondition codeCondition15 = new CodeCondition();
		ActivityBind activityBind66 = new ActivityBind();
		CodeCondition codeCondition16 = new CodeCondition();
		ActivityBind activityBind67 = new ActivityBind();
		CodeCondition codeCondition17 = new CodeCondition();
		ActivityBind activityBind68 = new ActivityBind();
		ActivityBind activityBind69 = new ActivityBind();
		CorrelationToken correlationToken16 = new CorrelationToken();
		ActivityBind activityBind70 = new ActivityBind();
		ActivityBind activityBind71 = new ActivityBind();
		CodeCondition codeCondition18 = new CodeCondition();
		ActivityBind activityBind72 = new ActivityBind();
		CodeCondition codeCondition19 = new CodeCondition();
		ActivityBind activityBind73 = new ActivityBind();
		ActivityBind activityBind74 = new ActivityBind();
		CorrelationToken correlationToken17 = new CorrelationToken();
		ActivityBind activityBind75 = new ActivityBind();
		ActivityBind activityBind76 = new ActivityBind();
		CodeCondition codeCondition20 = new CodeCondition();
		ActivityBind activityBind77 = new ActivityBind();
		ActivityBind activityBind78 = new ActivityBind();
		ActivityBind activityBind79 = new ActivityBind();
		ActivityBind activityBind80 = new ActivityBind();
		CorrelationToken correlationToken18 = new CorrelationToken();
		ActivityBind activityBind81 = new ActivityBind();
		CodeCondition codeCondition21 = new CodeCondition();
		ActivityBind activityBind82 = new ActivityBind();
		CodeCondition codeCondition22 = new CodeCondition();
		ActivityBind activityBind83 = new ActivityBind();
		ActivityBind activityBind84 = new ActivityBind();
		ActivityBind activityBind85 = new ActivityBind();
		ActivityBind activityBind86 = new ActivityBind();
		ActivityBind activityBind87 = new ActivityBind();
		ActivityBind activityBind88 = new ActivityBind();
		ActivityBind activityBind89 = new ActivityBind();
		CodeCondition codeCondition23 = new CodeCondition();
		ActivityBind activityBind90 = new ActivityBind();
		ActivityBind activityBind91 = new ActivityBind();
		ActivityBind activityBind92 = new ActivityBind();
		ActivityBind activityBind93 = new ActivityBind();
		ActivityBind activityBind94 = new ActivityBind();
		CorrelationToken correlationToken19 = new CorrelationToken();
		WSSTaskScope_wssIssueResolvedcodeCheckFlags = new CodeActivity();
		WSSTaskScope_wssIssueResolvedrollbackTask = new RollbackTask();
		WSSTaskScope_wssIssueTrackingTaskcodeCheckFlags = new CodeActivity();
		WSSTaskScope_wssIssueTrackingTaskrollbackTask = new RollbackTask();
		WSSTaskScope_wssIssueResolvedifElseBranch2 = new IfElseBranchActivity();
		WSSTaskScope_wssIssueResolvedifElseBranch1 = new IfElseBranchActivity();
		onItemChanged2 = new OnWorkflowItemChanged();
		onItemDeleted2 = new OnWorkflowItemDeleted();
		WSSTaskScope_wssIssueResolvedonTaskChanged = new OnTaskChanged();
		WSSTaskScope_wssIssueResolvedonTaskDeleted = new OnTaskDeleted();
		WSSTaskScope_wssIssueTrackingTaskifElseBranch2 = new IfElseBranchActivity();
		WSSTaskScope_wssIssueTrackingTaskifElseBranch1 = new IfElseBranchActivity();
		onItemChanged1 = new OnWorkflowItemChanged();
		onItemDeleted1 = new OnWorkflowItemDeleted();
		WSSTaskScope_wssIssueTrackingTaskonTaskChanged = new OnTaskChanged();
		WSSTaskScope_wssIssueTrackingTaskonTaskDeleted = new OnTaskDeleted();
		WSSTaskScope_wssIssueResolvedcompleteTask = new CompleteTask();
		WSSTaskScope_wssIssueResolveddeleteTask = new DeleteTask();
		WSSTaskScope_wssIssueResolvedifElse1 = new IfElseActivity();
		WSSTaskScope_wssIssueResolvedconditionedActivityGroup1 = new ConditionedActivityGroup();
		WSSTaskScope_wssIssueResolvedcodeClearFlags = new CodeActivity();
		WSSTaskScope_wssIssueTrackingTaskcompleteTask = new CompleteTask();
		WSSTaskScope_wssIssueTrackingTaskdeleteTask = new DeleteTask();
		WSSTaskScope_wssIssueTrackingTaskifElse1 = new IfElseActivity();
		WSSTaskScope_wssIssueTrackingTaskconditionedActivityGroup1 = new ConditionedActivityGroup();
		WSSTaskScope_wssIssueTrackingTaskcodeClearFlags = new CodeActivity();
		WSSTaskScope_wssIssueTrackingCompleteTask2 = new IfElseBranchActivity();
		WSSTaskScope_wssIssueResolvedifElseBranch3 = new IfElseBranchActivity();
		WSSTaskScope_wssIssueResolvedsequence1 = new SequenceActivity();
		sendEmail2 = new SendEmail();
		WSSTaskScope_wssIssueTrackingCompleteTask1 = new IfElseBranchActivity();
		WSSTaskScope_wssIssueTrackingTaskifElseBranch3 = new IfElseBranchActivity();
		WSSTaskScope_wssIssueTrackingTasksequence1 = new SequenceActivity();
		WSSTaskScope_wssIssueResolvedifElse2 = new IfElseActivity();
		WSSTaskScope_wssIssueResolvedwhile1 = new WhileActivity();
		WSSTaskScope_wssIssueResolvedcreateTask = new CreateTask();
		WSSTaskScope_wssIssueResolvedcodeGetTaskProps = new CodeActivity();
		WSSTaskScope_wssIssueSendEmailIfElseBranch2 = new IfElseBranchActivity();
		WSSTaskScope_wssIssueTrackingTaskifElse2 = new IfElseActivity();
		WSSTaskScope_wssIssueTrackingTaskwhile1 = new WhileActivity();
		WSSTaskScope_wssIssueTrackingTaskcreateTask = new CreateTask();
		WSSTaskScope_wssIssueTrackingTaskcodeGetTaskProps = new CodeActivity();
		wssIssueResolved = new SynchronizationScopeActivity();
		WSSTaskScope_wssIssueSendEmailIfElse2 = new IfElseActivity();
		WSSTaskScope_wssIssueTrackingCreateFirstTaskBranch = new IfElseBranchActivity();
		sendEmail1 = new SendEmail();
		WSSTaskScope_wssIssueTrackingCreateSecondTaskBranch = new IfElseBranchActivity();
		WSSTaskScope_wssIssueTrackingCreateFirstTask = new IfElseActivity();
		WSSTaskScope_wssIssueSendEmailIfElseBranch1 = new IfElseBranchActivity();
		WSSTaskScope_wssIssueTrackingCreateSecondTask = new IfElseActivity();
		wssIssueTrackingTask = new SynchronizationScopeActivity();
		WSSTaskScope_wssIssueSendEmailIfElse1 = new IfElseActivity();
		WSSTaskScope_wssIssueTrackingTaskcodeResetTaskIds = new CodeActivity();
		wssIssueTrackingTaskAll = new SynchronizationScopeActivity();
		codeLogCompletionHistory = new LogToHistoryListActivity();
		WSSTaskScope_wssIssueAll = new WhileActivity();
		codeLogActivationHistory = new LogToHistoryListActivity();
		onWorkflowActivated1 = new OnWorkflowActivated();
		activityBind.Name = "IssueTracking";
		activityBind.Path = "CheckFlags";
		WSSTaskScope_wssIssueResolvedcodeCheckFlags.Name = "WSSTaskScope_wssIssueResolvedcodeCheckFlags";
		WSSTaskScope_wssIssueResolvedcodeCheckFlags.SetBinding(CodeActivity.ExecuteCodeEvent, activityBind);
		activityBind2.Name = "IssueTracking";
		activityBind2.Path = "m_taskId2";
		activityBind3.Name = "IssueTracking";
		activityBind3.Path = "m_reason";
		correlationToken.Name = "m_taskRef2";
		correlationToken.OwnerActivityName = "wssIssueResolved";
		((CallExternalMethodActivity)(object)WSSTaskScope_wssIssueResolvedrollbackTask).CorrelationToken = correlationToken;
		((Activity)(object)WSSTaskScope_wssIssueResolvedrollbackTask).Name = "WSSTaskScope_wssIssueResolvedrollbackTask";
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedrollbackTask).SetBinding(RollbackTask.TaskIdProperty, activityBind2);
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedrollbackTask).SetBinding(RollbackTask.ReasonProperty, activityBind3);
		activityBind4.Name = "IssueTracking";
		activityBind4.Path = "CheckFlags";
		WSSTaskScope_wssIssueTrackingTaskcodeCheckFlags.Name = "WSSTaskScope_wssIssueTrackingTaskcodeCheckFlags";
		WSSTaskScope_wssIssueTrackingTaskcodeCheckFlags.SetBinding(CodeActivity.ExecuteCodeEvent, activityBind4);
		activityBind5.Name = "IssueTracking";
		activityBind5.Path = "m_taskId";
		activityBind6.Name = "IssueTracking";
		activityBind6.Path = "m_reason";
		correlationToken2.Name = "m_taskRef";
		correlationToken2.OwnerActivityName = "wssIssueTrackingTask";
		((CallExternalMethodActivity)(object)WSSTaskScope_wssIssueTrackingTaskrollbackTask).CorrelationToken = correlationToken2;
		((Activity)(object)WSSTaskScope_wssIssueTrackingTaskrollbackTask).Name = "WSSTaskScope_wssIssueTrackingTaskrollbackTask";
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskrollbackTask).SetBinding(RollbackTask.TaskIdProperty, activityBind5);
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskrollbackTask).SetBinding(RollbackTask.ReasonProperty, activityBind6);
		WSSTaskScope_wssIssueResolvedifElseBranch2.Activities.Add(WSSTaskScope_wssIssueResolvedcodeCheckFlags);
		WSSTaskScope_wssIssueResolvedifElseBranch2.Name = "WSSTaskScope_wssIssueResolvedifElseBranch2";
		WSSTaskScope_wssIssueResolvedifElseBranch1.Activities.Add((Activity)(object)WSSTaskScope_wssIssueResolvedrollbackTask);
		activityBind7.Name = "IssueTracking";
		activityBind7.Path = "NeedRollback";
		codeCondition.SetBinding(CodeCondition.ConditionEvent, activityBind7);
		WSSTaskScope_wssIssueResolvedifElseBranch1.Condition = codeCondition;
		WSSTaskScope_wssIssueResolvedifElseBranch1.Name = "WSSTaskScope_wssIssueResolvedifElseBranch1";
		activityBind8.Name = "IssueTracking";
		activityBind8.Path = "m_workflowId";
		activityBind9.Name = "IssueTracking";
		activityBind9.Path = "m_itemBProperties";
		activityBind10.Name = "IssueTracking";
		activityBind10.Path = "m_itemAProperties";
		activityBind11.Name = "IssueTracking";
		activityBind11.Path = "OnItemChanged";
		activityBind12.Name = "IssueTracking";
		activityBind12.Path = "TrueFunction";
		codeCondition2.SetBinding(CodeCondition.ConditionEvent, activityBind12);
		correlationToken3.Name = "m_refObj";
		correlationToken3.OwnerActivityName = "IssueTracking";
		((HandleExternalEventActivity)(object)onItemChanged2).CorrelationToken = correlationToken3;
		((Activity)(object)onItemChanged2).Name = "onItemChanged2";
		((DependencyObject)(object)onItemChanged2).SetBinding(OnWorkflowItemChanged.WorkflowIdProperty, activityBind8);
		((DependencyObject)(object)onItemChanged2).SetBinding(OnWorkflowItemChanged.BeforePropertiesProperty, activityBind9);
		((DependencyObject)(object)onItemChanged2).SetBinding(OnWorkflowItemChanged.AfterPropertiesProperty, activityBind10);
		((DependencyObject)(object)onItemChanged2).SetBinding(HandleExternalEventActivity.InvokedEvent, activityBind11);
		((DependencyObject)(object)onItemChanged2).SetValue(ConditionedActivityGroup.WhenConditionProperty, (object)codeCondition2);
		activityBind13.Name = "IssueTracking";
		activityBind13.Path = "m_workflowId";
		activityBind14.Name = "IssueTracking";
		activityBind14.Path = "m_itemBProperties";
		activityBind15.Name = "IssueTracking";
		activityBind15.Path = "m_itemAProperties";
		activityBind16.Name = "IssueTracking";
		activityBind16.Path = "OnItemDeleted";
		activityBind17.Name = "IssueTracking";
		activityBind17.Path = "TrueFunction";
		codeCondition3.SetBinding(CodeCondition.ConditionEvent, activityBind17);
		correlationToken4.Name = "m_refObj";
		correlationToken4.OwnerActivityName = "IssueTracking";
		((HandleExternalEventActivity)(object)onItemDeleted2).CorrelationToken = correlationToken4;
		((Activity)(object)onItemDeleted2).Name = "onItemDeleted2";
		((DependencyObject)(object)onItemDeleted2).SetBinding(OnWorkflowItemDeleted.WorkflowIdProperty, activityBind13);
		((DependencyObject)(object)onItemDeleted2).SetBinding(OnWorkflowItemDeleted.BeforePropertiesProperty, activityBind14);
		((DependencyObject)(object)onItemDeleted2).SetBinding(OnWorkflowItemDeleted.AfterPropertiesProperty, activityBind15);
		((DependencyObject)(object)onItemDeleted2).SetBinding(HandleExternalEventActivity.InvokedEvent, activityBind16);
		((DependencyObject)(object)onItemDeleted2).SetValue(ConditionedActivityGroup.WhenConditionProperty, (object)codeCondition3);
		activityBind18.Name = "IssueTracking";
		activityBind18.Path = "m_taskId2";
		activityBind19.Name = "IssueTracking";
		activityBind19.Path = "m_executor";
		activityBind20.Name = "IssueTracking";
		activityBind20.Path = "m_beforeProperties";
		activityBind21.Name = "IssueTracking";
		activityBind21.Path = "m_afterProperties";
		activityBind22.Name = "IssueTracking";
		activityBind22.Path = "OnMyTaskChanged";
		activityBind23.Name = "IssueTracking";
		activityBind23.Path = "TrueFunction";
		codeCondition4.SetBinding(CodeCondition.ConditionEvent, activityBind23);
		correlationToken5.Name = "m_taskRef2";
		correlationToken5.OwnerActivityName = "wssIssueResolved";
		((HandleExternalEventActivity)(object)WSSTaskScope_wssIssueResolvedonTaskChanged).CorrelationToken = correlationToken5;
		((Activity)(object)WSSTaskScope_wssIssueResolvedonTaskChanged).Name = "WSSTaskScope_wssIssueResolvedonTaskChanged";
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedonTaskChanged).SetBinding(OnTaskChanged.TaskIdProperty, activityBind18);
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedonTaskChanged).SetBinding(OnTaskChanged.ExecutorProperty, activityBind19);
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedonTaskChanged).SetBinding(OnTaskChanged.BeforePropertiesProperty, activityBind20);
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedonTaskChanged).SetBinding(OnTaskChanged.AfterPropertiesProperty, activityBind21);
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedonTaskChanged).SetBinding(HandleExternalEventActivity.InvokedEvent, activityBind22);
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedonTaskChanged).SetValue(ConditionedActivityGroup.WhenConditionProperty, (object)codeCondition4);
		activityBind24.Name = "IssueTracking";
		activityBind24.Path = "m_taskId2";
		activityBind25.Name = "IssueTracking";
		activityBind25.Path = "m_executor";
		activityBind26.Name = "IssueTracking";
		activityBind26.Path = "OnMyTaskDeleted";
		activityBind27.Name = "IssueTracking";
		activityBind27.Path = "TrueFunction";
		codeCondition5.SetBinding(CodeCondition.ConditionEvent, activityBind27);
		correlationToken6.Name = "m_taskRef2";
		correlationToken6.OwnerActivityName = "wssIssueResolved";
		((HandleExternalEventActivity)(object)WSSTaskScope_wssIssueResolvedonTaskDeleted).CorrelationToken = correlationToken6;
		((Activity)(object)WSSTaskScope_wssIssueResolvedonTaskDeleted).Name = "WSSTaskScope_wssIssueResolvedonTaskDeleted";
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedonTaskDeleted).SetBinding(OnTaskDeleted.TaskIdProperty, activityBind24);
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedonTaskDeleted).SetBinding(OnTaskDeleted.ExecutorProperty, activityBind25);
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedonTaskDeleted).SetBinding(HandleExternalEventActivity.InvokedEvent, activityBind26);
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedonTaskDeleted).SetValue(ConditionedActivityGroup.WhenConditionProperty, (object)codeCondition5);
		WSSTaskScope_wssIssueTrackingTaskifElseBranch2.Activities.Add(WSSTaskScope_wssIssueTrackingTaskcodeCheckFlags);
		WSSTaskScope_wssIssueTrackingTaskifElseBranch2.Name = "WSSTaskScope_wssIssueTrackingTaskifElseBranch2";
		WSSTaskScope_wssIssueTrackingTaskifElseBranch1.Activities.Add((Activity)(object)WSSTaskScope_wssIssueTrackingTaskrollbackTask);
		activityBind28.Name = "IssueTracking";
		activityBind28.Path = "NeedRollback";
		codeCondition6.SetBinding(CodeCondition.ConditionEvent, activityBind28);
		WSSTaskScope_wssIssueTrackingTaskifElseBranch1.Condition = codeCondition6;
		WSSTaskScope_wssIssueTrackingTaskifElseBranch1.Name = "WSSTaskScope_wssIssueTrackingTaskifElseBranch1";
		activityBind29.Name = "IssueTracking";
		activityBind29.Path = "m_workflowId";
		activityBind30.Name = "IssueTracking";
		activityBind30.Path = "m_itemBProperties";
		activityBind31.Name = "IssueTracking";
		activityBind31.Path = "m_itemAProperties";
		activityBind32.Name = "IssueTracking";
		activityBind32.Path = "OnItemChanged";
		activityBind33.Name = "IssueTracking";
		activityBind33.Path = "TrueFunction";
		codeCondition7.SetBinding(CodeCondition.ConditionEvent, activityBind33);
		correlationToken7.Name = "m_refObj";
		correlationToken7.OwnerActivityName = "IssueTracking";
		((HandleExternalEventActivity)(object)onItemChanged1).CorrelationToken = correlationToken7;
		((Activity)(object)onItemChanged1).Name = "onItemChanged1";
		((DependencyObject)(object)onItemChanged1).SetBinding(OnWorkflowItemChanged.WorkflowIdProperty, activityBind29);
		((DependencyObject)(object)onItemChanged1).SetBinding(OnWorkflowItemChanged.BeforePropertiesProperty, activityBind30);
		((DependencyObject)(object)onItemChanged1).SetBinding(OnWorkflowItemChanged.AfterPropertiesProperty, activityBind31);
		((DependencyObject)(object)onItemChanged1).SetBinding(HandleExternalEventActivity.InvokedEvent, activityBind32);
		((DependencyObject)(object)onItemChanged1).SetValue(ConditionedActivityGroup.WhenConditionProperty, (object)codeCondition7);
		activityBind34.Name = "IssueTracking";
		activityBind34.Path = "m_workflowId";
		activityBind35.Name = "IssueTracking";
		activityBind35.Path = "m_itemBProperties";
		activityBind36.Name = "IssueTracking";
		activityBind36.Path = "m_itemAProperties";
		activityBind37.Name = "IssueTracking";
		activityBind37.Path = "OnItemDeleted";
		activityBind38.Name = "IssueTracking";
		activityBind38.Path = "TrueFunction";
		codeCondition8.SetBinding(CodeCondition.ConditionEvent, activityBind38);
		correlationToken8.Name = "m_refObj";
		correlationToken8.OwnerActivityName = "IssueTracking";
		((HandleExternalEventActivity)(object)onItemDeleted1).CorrelationToken = correlationToken8;
		((Activity)(object)onItemDeleted1).Name = "onItemDeleted1";
		((DependencyObject)(object)onItemDeleted1).SetBinding(OnWorkflowItemDeleted.WorkflowIdProperty, activityBind34);
		((DependencyObject)(object)onItemDeleted1).SetBinding(OnWorkflowItemDeleted.BeforePropertiesProperty, activityBind35);
		((DependencyObject)(object)onItemDeleted1).SetBinding(OnWorkflowItemDeleted.AfterPropertiesProperty, activityBind36);
		((DependencyObject)(object)onItemDeleted1).SetBinding(HandleExternalEventActivity.InvokedEvent, activityBind37);
		((DependencyObject)(object)onItemDeleted1).SetValue(ConditionedActivityGroup.WhenConditionProperty, (object)codeCondition8);
		activityBind39.Name = "IssueTracking";
		activityBind39.Path = "m_taskId";
		activityBind40.Name = "IssueTracking";
		activityBind40.Path = "m_executor";
		activityBind41.Name = "IssueTracking";
		activityBind41.Path = "m_beforeProperties";
		activityBind42.Name = "IssueTracking";
		activityBind42.Path = "m_afterProperties";
		activityBind43.Name = "IssueTracking";
		activityBind43.Path = "OnMyTaskChanged";
		activityBind44.Name = "IssueTracking";
		activityBind44.Path = "TrueFunction";
		codeCondition9.SetBinding(CodeCondition.ConditionEvent, activityBind44);
		correlationToken9.Name = "m_taskRef";
		correlationToken9.OwnerActivityName = "wssIssueTrackingTask";
		((HandleExternalEventActivity)(object)WSSTaskScope_wssIssueTrackingTaskonTaskChanged).CorrelationToken = correlationToken9;
		((Activity)(object)WSSTaskScope_wssIssueTrackingTaskonTaskChanged).Name = "WSSTaskScope_wssIssueTrackingTaskonTaskChanged";
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskonTaskChanged).SetBinding(OnTaskChanged.TaskIdProperty, activityBind39);
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskonTaskChanged).SetBinding(OnTaskChanged.ExecutorProperty, activityBind40);
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskonTaskChanged).SetBinding(OnTaskChanged.BeforePropertiesProperty, activityBind41);
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskonTaskChanged).SetBinding(OnTaskChanged.AfterPropertiesProperty, activityBind42);
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskonTaskChanged).SetBinding(HandleExternalEventActivity.InvokedEvent, activityBind43);
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskonTaskChanged).SetValue(ConditionedActivityGroup.WhenConditionProperty, (object)codeCondition9);
		activityBind45.Name = "IssueTracking";
		activityBind45.Path = "m_taskId";
		activityBind46.Name = "IssueTracking";
		activityBind46.Path = "m_executor";
		activityBind47.Name = "IssueTracking";
		activityBind47.Path = "OnMyTaskDeleted";
		activityBind48.Name = "IssueTracking";
		activityBind48.Path = "TrueFunction";
		codeCondition10.SetBinding(CodeCondition.ConditionEvent, activityBind48);
		correlationToken10.Name = "m_taskRef";
		correlationToken10.OwnerActivityName = "wssIssueTrackingTask";
		((HandleExternalEventActivity)(object)WSSTaskScope_wssIssueTrackingTaskonTaskDeleted).CorrelationToken = correlationToken10;
		((Activity)(object)WSSTaskScope_wssIssueTrackingTaskonTaskDeleted).Name = "WSSTaskScope_wssIssueTrackingTaskonTaskDeleted";
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskonTaskDeleted).SetBinding(OnTaskDeleted.TaskIdProperty, activityBind45);
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskonTaskDeleted).SetBinding(OnTaskDeleted.ExecutorProperty, activityBind46);
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskonTaskDeleted).SetBinding(HandleExternalEventActivity.InvokedEvent, activityBind47);
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskonTaskDeleted).SetValue(ConditionedActivityGroup.WhenConditionProperty, (object)codeCondition10);
		activityBind49.Name = "IssueTracking";
		activityBind49.Path = "m_taskId2";
		activityBind50.Name = "IssueTracking";
		activityBind50.Path = "m_outcome";
		correlationToken11.Name = "m_taskRef2";
		correlationToken11.OwnerActivityName = "wssIssueResolved";
		((CallExternalMethodActivity)(object)WSSTaskScope_wssIssueResolvedcompleteTask).CorrelationToken = correlationToken11;
		((Activity)(object)WSSTaskScope_wssIssueResolvedcompleteTask).Name = "WSSTaskScope_wssIssueResolvedcompleteTask";
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedcompleteTask).SetBinding(CompleteTask.TaskIdProperty, activityBind49);
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedcompleteTask).SetBinding(CompleteTask.TaskOutcomeProperty, activityBind50);
		activityBind51.Name = "IssueTracking";
		activityBind51.Path = "m_taskId2";
		correlationToken12.Name = "m_taskRef2";
		correlationToken12.OwnerActivityName = "wssIssueResolved";
		((CallExternalMethodActivity)(object)WSSTaskScope_wssIssueResolveddeleteTask).CorrelationToken = correlationToken12;
		((Activity)(object)WSSTaskScope_wssIssueResolveddeleteTask).Name = "WSSTaskScope_wssIssueResolveddeleteTask";
		((DependencyObject)(object)WSSTaskScope_wssIssueResolveddeleteTask).SetBinding(DeleteTask.TaskIdProperty, activityBind51);
		WSSTaskScope_wssIssueResolvedifElse1.Activities.Add(WSSTaskScope_wssIssueResolvedifElseBranch1);
		WSSTaskScope_wssIssueResolvedifElse1.Activities.Add(WSSTaskScope_wssIssueResolvedifElseBranch2);
		WSSTaskScope_wssIssueResolvedifElse1.Name = "WSSTaskScope_wssIssueResolvedifElse1";
		WSSTaskScope_wssIssueResolvedconditionedActivityGroup1.Activities.Add((Activity)(object)WSSTaskScope_wssIssueResolvedonTaskDeleted);
		WSSTaskScope_wssIssueResolvedconditionedActivityGroup1.Activities.Add((Activity)(object)WSSTaskScope_wssIssueResolvedonTaskChanged);
		WSSTaskScope_wssIssueResolvedconditionedActivityGroup1.Activities.Add((Activity)(object)onItemDeleted2);
		WSSTaskScope_wssIssueResolvedconditionedActivityGroup1.Activities.Add((Activity)(object)onItemChanged2);
		WSSTaskScope_wssIssueResolvedconditionedActivityGroup1.Name = "WSSTaskScope_wssIssueResolvedconditionedActivityGroup1";
		activityBind52.Name = "IssueTracking";
		activityBind52.Path = "NeedProcessEvent";
		codeCondition11.SetBinding(CodeCondition.ConditionEvent, activityBind52);
		WSSTaskScope_wssIssueResolvedconditionedActivityGroup1.UntilCondition = codeCondition11;
		activityBind53.Name = "IssueTracking";
		activityBind53.Path = "ClearFlags";
		WSSTaskScope_wssIssueResolvedcodeClearFlags.Name = "WSSTaskScope_wssIssueResolvedcodeClearFlags";
		WSSTaskScope_wssIssueResolvedcodeClearFlags.SetBinding(CodeActivity.ExecuteCodeEvent, activityBind53);
		activityBind54.Name = "IssueTracking";
		activityBind54.Path = "m_taskId";
		activityBind55.Name = "IssueTracking";
		activityBind55.Path = "m_outcome";
		correlationToken13.Name = "m_taskRef";
		correlationToken13.OwnerActivityName = "wssIssueTrackingTask";
		((CallExternalMethodActivity)(object)WSSTaskScope_wssIssueTrackingTaskcompleteTask).CorrelationToken = correlationToken13;
		((Activity)(object)WSSTaskScope_wssIssueTrackingTaskcompleteTask).Name = "WSSTaskScope_wssIssueTrackingTaskcompleteTask";
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskcompleteTask).SetBinding(CompleteTask.TaskIdProperty, activityBind54);
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskcompleteTask).SetBinding(CompleteTask.TaskOutcomeProperty, activityBind55);
		activityBind56.Name = "IssueTracking";
		activityBind56.Path = "m_taskId";
		correlationToken14.Name = "m_taskRef";
		correlationToken14.OwnerActivityName = "wssIssueTrackingTask";
		((CallExternalMethodActivity)(object)WSSTaskScope_wssIssueTrackingTaskdeleteTask).CorrelationToken = correlationToken14;
		((Activity)(object)WSSTaskScope_wssIssueTrackingTaskdeleteTask).Name = "WSSTaskScope_wssIssueTrackingTaskdeleteTask";
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskdeleteTask).SetBinding(DeleteTask.TaskIdProperty, activityBind56);
		WSSTaskScope_wssIssueTrackingTaskifElse1.Activities.Add(WSSTaskScope_wssIssueTrackingTaskifElseBranch1);
		WSSTaskScope_wssIssueTrackingTaskifElse1.Activities.Add(WSSTaskScope_wssIssueTrackingTaskifElseBranch2);
		WSSTaskScope_wssIssueTrackingTaskifElse1.Name = "WSSTaskScope_wssIssueTrackingTaskifElse1";
		WSSTaskScope_wssIssueTrackingTaskconditionedActivityGroup1.Activities.Add((Activity)(object)WSSTaskScope_wssIssueTrackingTaskonTaskDeleted);
		WSSTaskScope_wssIssueTrackingTaskconditionedActivityGroup1.Activities.Add((Activity)(object)WSSTaskScope_wssIssueTrackingTaskonTaskChanged);
		WSSTaskScope_wssIssueTrackingTaskconditionedActivityGroup1.Activities.Add((Activity)(object)onItemDeleted1);
		WSSTaskScope_wssIssueTrackingTaskconditionedActivityGroup1.Activities.Add((Activity)(object)onItemChanged1);
		WSSTaskScope_wssIssueTrackingTaskconditionedActivityGroup1.Name = "WSSTaskScope_wssIssueTrackingTaskconditionedActivityGroup1";
		activityBind57.Name = "IssueTracking";
		activityBind57.Path = "NeedProcessEvent";
		codeCondition12.SetBinding(CodeCondition.ConditionEvent, activityBind57);
		WSSTaskScope_wssIssueTrackingTaskconditionedActivityGroup1.UntilCondition = codeCondition12;
		activityBind58.Name = "IssueTracking";
		activityBind58.Path = "ClearFlags";
		WSSTaskScope_wssIssueTrackingTaskcodeClearFlags.Name = "WSSTaskScope_wssIssueTrackingTaskcodeClearFlags";
		WSSTaskScope_wssIssueTrackingTaskcodeClearFlags.SetBinding(CodeActivity.ExecuteCodeEvent, activityBind58);
		WSSTaskScope_wssIssueTrackingCompleteTask2.Activities.Add((Activity)(object)WSSTaskScope_wssIssueResolvedcompleteTask);
		activityBind59.Name = "IssueTracking";
		activityBind59.Path = "FShouldCompleteSecondTask";
		codeCondition13.SetBinding(CodeCondition.ConditionEvent, activityBind59);
		WSSTaskScope_wssIssueTrackingCompleteTask2.Condition = codeCondition13;
		WSSTaskScope_wssIssueTrackingCompleteTask2.Name = "WSSTaskScope_wssIssueTrackingCompleteTask2";
		WSSTaskScope_wssIssueResolvedifElseBranch3.Activities.Add((Activity)(object)WSSTaskScope_wssIssueResolveddeleteTask);
		activityBind60.Name = "IssueTracking";
		activityBind60.Path = "ShouldDelete";
		codeCondition14.SetBinding(CodeCondition.ConditionEvent, activityBind60);
		WSSTaskScope_wssIssueResolvedifElseBranch3.Condition = codeCondition14;
		WSSTaskScope_wssIssueResolvedifElseBranch3.Name = "WSSTaskScope_wssIssueResolvedifElseBranch3";
		WSSTaskScope_wssIssueResolvedsequence1.Activities.Add(WSSTaskScope_wssIssueResolvedcodeClearFlags);
		WSSTaskScope_wssIssueResolvedsequence1.Activities.Add(WSSTaskScope_wssIssueResolvedconditionedActivityGroup1);
		WSSTaskScope_wssIssueResolvedsequence1.Activities.Add(WSSTaskScope_wssIssueResolvedifElse1);
		WSSTaskScope_wssIssueResolvedsequence1.Name = "WSSTaskScope_wssIssueResolvedsequence1";
		activityBind61.Name = "IssueTracking";
		activityBind61.Path = "m_workflowId";
		activityBind62.Name = "IssueTracking";
		activityBind62.Path = "m_emailHeaders";
		activityBind63.Name = "IssueTracking";
		activityBind63.Path = "m_emailBody";
		activityBind64.Name = "IssueTracking";
		activityBind64.Path = "OnBeforeStartedEmail";
		sendEmail2.BCC = null;
		sendEmail2.CC = null;
		correlationToken15.Name = "m_refObj";
		correlationToken15.OwnerActivityName = "IssueTracking";
		((CallExternalMethodActivity)(object)sendEmail2).CorrelationToken = correlationToken15;
		sendEmail2.From = null;
		sendEmail2.IncludeStatus = false;
		((Activity)(object)sendEmail2).Name = "sendEmail2";
		sendEmail2.Subject = null;
		sendEmail2.To = null;
		((DependencyObject)(object)sendEmail2).SetBinding(SendEmail.WorkflowIdProperty, activityBind61);
		((DependencyObject)(object)sendEmail2).SetBinding(SendEmail.HeadersProperty, activityBind62);
		((DependencyObject)(object)sendEmail2).SetBinding(SendEmail.BodyProperty, activityBind63);
		((DependencyObject)(object)sendEmail2).SetBinding(CallExternalMethodActivity.MethodInvokingEvent, activityBind64);
		WSSTaskScope_wssIssueTrackingCompleteTask1.Activities.Add((Activity)(object)WSSTaskScope_wssIssueTrackingTaskcompleteTask);
		activityBind65.Name = "IssueTracking";
		activityBind65.Path = "FShouldCompleteFirstTask";
		codeCondition15.SetBinding(CodeCondition.ConditionEvent, activityBind65);
		WSSTaskScope_wssIssueTrackingCompleteTask1.Condition = codeCondition15;
		WSSTaskScope_wssIssueTrackingCompleteTask1.Name = "WSSTaskScope_wssIssueTrackingCompleteTask1";
		WSSTaskScope_wssIssueTrackingTaskifElseBranch3.Activities.Add((Activity)(object)WSSTaskScope_wssIssueTrackingTaskdeleteTask);
		activityBind66.Name = "IssueTracking";
		activityBind66.Path = "ShouldDelete";
		codeCondition16.SetBinding(CodeCondition.ConditionEvent, activityBind66);
		WSSTaskScope_wssIssueTrackingTaskifElseBranch3.Condition = codeCondition16;
		WSSTaskScope_wssIssueTrackingTaskifElseBranch3.Name = "WSSTaskScope_wssIssueTrackingTaskifElseBranch3";
		WSSTaskScope_wssIssueTrackingTasksequence1.Activities.Add(WSSTaskScope_wssIssueTrackingTaskcodeClearFlags);
		WSSTaskScope_wssIssueTrackingTasksequence1.Activities.Add(WSSTaskScope_wssIssueTrackingTaskconditionedActivityGroup1);
		WSSTaskScope_wssIssueTrackingTasksequence1.Activities.Add(WSSTaskScope_wssIssueTrackingTaskifElse1);
		WSSTaskScope_wssIssueTrackingTasksequence1.Name = "WSSTaskScope_wssIssueTrackingTasksequence1";
		WSSTaskScope_wssIssueResolvedifElse2.Activities.Add(WSSTaskScope_wssIssueResolvedifElseBranch3);
		WSSTaskScope_wssIssueResolvedifElse2.Activities.Add(WSSTaskScope_wssIssueTrackingCompleteTask2);
		WSSTaskScope_wssIssueResolvedifElse2.Name = "WSSTaskScope_wssIssueResolvedifElse2";
		WSSTaskScope_wssIssueResolvedwhile1.Activities.Add(WSSTaskScope_wssIssueResolvedsequence1);
		activityBind67.Name = "IssueTracking";
		activityBind67.Path = "WaitingForTask";
		codeCondition17.SetBinding(CodeCondition.ConditionEvent, activityBind67);
		WSSTaskScope_wssIssueResolvedwhile1.Condition = codeCondition17;
		WSSTaskScope_wssIssueResolvedwhile1.Name = "WSSTaskScope_wssIssueResolvedwhile1";
		activityBind68.Name = "IssueTracking";
		activityBind68.Path = "m_taskId2";
		activityBind69.Name = "IssueTracking";
		activityBind69.Path = "m_creationProperties";
		correlationToken16.Name = "m_taskRef2";
		correlationToken16.OwnerActivityName = "wssIssueResolved";
		((CallExternalMethodActivity)(object)WSSTaskScope_wssIssueResolvedcreateTask).CorrelationToken = correlationToken16;
		WSSTaskScope_wssIssueResolvedcreateTask.ListItemId = -1;
		((Activity)(object)WSSTaskScope_wssIssueResolvedcreateTask).Name = "WSSTaskScope_wssIssueResolvedcreateTask";
		WSSTaskScope_wssIssueResolvedcreateTask.SpecialPermissions = null;
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedcreateTask).SetBinding(CreateTask.TaskIdProperty, activityBind68);
		((DependencyObject)(object)WSSTaskScope_wssIssueResolvedcreateTask).SetBinding(CreateTask.TaskPropertiesProperty, activityBind69);
		activityBind70.Name = "IssueTracking";
		activityBind70.Path = "GetTaskProps";
		WSSTaskScope_wssIssueResolvedcodeGetTaskProps.Name = "WSSTaskScope_wssIssueResolvedcodeGetTaskProps";
		WSSTaskScope_wssIssueResolvedcodeGetTaskProps.SetBinding(CodeActivity.ExecuteCodeEvent, activityBind70);
		WSSTaskScope_wssIssueSendEmailIfElseBranch2.Activities.Add((Activity)(object)sendEmail2);
		activityBind71.Name = "IssueTracking";
		activityBind71.Path = "SendEmailState";
		codeCondition18.SetBinding(CodeCondition.ConditionEvent, activityBind71);
		WSSTaskScope_wssIssueSendEmailIfElseBranch2.Condition = codeCondition18;
		WSSTaskScope_wssIssueSendEmailIfElseBranch2.Name = "WSSTaskScope_wssIssueSendEmailIfElseBranch2";
		WSSTaskScope_wssIssueTrackingTaskifElse2.Activities.Add(WSSTaskScope_wssIssueTrackingTaskifElseBranch3);
		WSSTaskScope_wssIssueTrackingTaskifElse2.Activities.Add(WSSTaskScope_wssIssueTrackingCompleteTask1);
		WSSTaskScope_wssIssueTrackingTaskifElse2.Name = "WSSTaskScope_wssIssueTrackingTaskifElse2";
		WSSTaskScope_wssIssueTrackingTaskwhile1.Activities.Add(WSSTaskScope_wssIssueTrackingTasksequence1);
		activityBind72.Name = "IssueTracking";
		activityBind72.Path = "WaitingForTask";
		codeCondition19.SetBinding(CodeCondition.ConditionEvent, activityBind72);
		WSSTaskScope_wssIssueTrackingTaskwhile1.Condition = codeCondition19;
		WSSTaskScope_wssIssueTrackingTaskwhile1.Name = "WSSTaskScope_wssIssueTrackingTaskwhile1";
		activityBind73.Name = "IssueTracking";
		activityBind73.Path = "m_taskId";
		activityBind74.Name = "IssueTracking";
		activityBind74.Path = "m_creationProperties";
		correlationToken17.Name = "m_taskRef";
		correlationToken17.OwnerActivityName = "wssIssueTrackingTask";
		((CallExternalMethodActivity)(object)WSSTaskScope_wssIssueTrackingTaskcreateTask).CorrelationToken = correlationToken17;
		WSSTaskScope_wssIssueTrackingTaskcreateTask.ListItemId = -1;
		((Activity)(object)WSSTaskScope_wssIssueTrackingTaskcreateTask).Name = "WSSTaskScope_wssIssueTrackingTaskcreateTask";
		WSSTaskScope_wssIssueTrackingTaskcreateTask.SpecialPermissions = null;
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskcreateTask).SetBinding(CreateTask.TaskIdProperty, activityBind73);
		((DependencyObject)(object)WSSTaskScope_wssIssueTrackingTaskcreateTask).SetBinding(CreateTask.TaskPropertiesProperty, activityBind74);
		activityBind75.Name = "IssueTracking";
		activityBind75.Path = "GetTaskProps";
		WSSTaskScope_wssIssueTrackingTaskcodeGetTaskProps.Name = "WSSTaskScope_wssIssueTrackingTaskcodeGetTaskProps";
		WSSTaskScope_wssIssueTrackingTaskcodeGetTaskProps.SetBinding(CodeActivity.ExecuteCodeEvent, activityBind75);
		wssIssueResolved.Activities.Add(WSSTaskScope_wssIssueResolvedcodeGetTaskProps);
		wssIssueResolved.Activities.Add((Activity)(object)WSSTaskScope_wssIssueResolvedcreateTask);
		wssIssueResolved.Activities.Add(WSSTaskScope_wssIssueResolvedwhile1);
		wssIssueResolved.Activities.Add(WSSTaskScope_wssIssueResolvedifElse2);
		wssIssueResolved.Name = "wssIssueResolved";
		wssIssueResolved.SynchronizationHandles = null;
		WSSTaskScope_wssIssueSendEmailIfElse2.Activities.Add(WSSTaskScope_wssIssueSendEmailIfElseBranch2);
		WSSTaskScope_wssIssueSendEmailIfElse2.Name = "WSSTaskScope_wssIssueSendEmailIfElse2";
		WSSTaskScope_wssIssueTrackingCreateFirstTaskBranch.Activities.Add(WSSTaskScope_wssIssueTrackingTaskcodeGetTaskProps);
		WSSTaskScope_wssIssueTrackingCreateFirstTaskBranch.Activities.Add((Activity)(object)WSSTaskScope_wssIssueTrackingTaskcreateTask);
		WSSTaskScope_wssIssueTrackingCreateFirstTaskBranch.Activities.Add(WSSTaskScope_wssIssueTrackingTaskwhile1);
		WSSTaskScope_wssIssueTrackingCreateFirstTaskBranch.Activities.Add(WSSTaskScope_wssIssueTrackingTaskifElse2);
		activityBind76.Name = "IssueTracking";
		activityBind76.Path = "FIssueNotResolved";
		codeCondition20.SetBinding(CodeCondition.ConditionEvent, activityBind76);
		WSSTaskScope_wssIssueTrackingCreateFirstTaskBranch.Condition = codeCondition20;
		WSSTaskScope_wssIssueTrackingCreateFirstTaskBranch.Name = "WSSTaskScope_wssIssueTrackingCreateFirstTaskBranch";
		activityBind77.Name = "IssueTracking";
		activityBind77.Path = "m_workflowId";
		activityBind78.Name = "IssueTracking";
		activityBind78.Path = "m_emailHeaders";
		activityBind79.Name = "IssueTracking";
		activityBind79.Path = "m_emailBody";
		activityBind80.Name = "IssueTracking";
		activityBind80.Path = "OnBeforeStartedEmail";
		sendEmail1.BCC = null;
		sendEmail1.CC = null;
		correlationToken18.Name = "m_refObj";
		correlationToken18.OwnerActivityName = "IssueTracking";
		((CallExternalMethodActivity)(object)sendEmail1).CorrelationToken = correlationToken18;
		sendEmail1.From = null;
		sendEmail1.IncludeStatus = false;
		((Activity)(object)sendEmail1).Name = "sendEmail1";
		sendEmail1.Subject = null;
		sendEmail1.To = null;
		((DependencyObject)(object)sendEmail1).SetBinding(SendEmail.WorkflowIdProperty, activityBind77);
		((DependencyObject)(object)sendEmail1).SetBinding(SendEmail.HeadersProperty, activityBind78);
		((DependencyObject)(object)sendEmail1).SetBinding(SendEmail.BodyProperty, activityBind79);
		((DependencyObject)(object)sendEmail1).SetBinding(CallExternalMethodActivity.MethodInvokingEvent, activityBind80);
		WSSTaskScope_wssIssueTrackingCreateSecondTaskBranch.Activities.Add(WSSTaskScope_wssIssueSendEmailIfElse2);
		WSSTaskScope_wssIssueTrackingCreateSecondTaskBranch.Activities.Add(wssIssueResolved);
		activityBind81.Name = "IssueTracking";
		activityBind81.Path = "FIssueNotClosed";
		codeCondition21.SetBinding(CodeCondition.ConditionEvent, activityBind81);
		WSSTaskScope_wssIssueTrackingCreateSecondTaskBranch.Condition = codeCondition21;
		WSSTaskScope_wssIssueTrackingCreateSecondTaskBranch.Name = "WSSTaskScope_wssIssueTrackingCreateSecondTaskBranch";
		WSSTaskScope_wssIssueTrackingCreateFirstTask.Activities.Add(WSSTaskScope_wssIssueTrackingCreateFirstTaskBranch);
		WSSTaskScope_wssIssueTrackingCreateFirstTask.Name = "WSSTaskScope_wssIssueTrackingCreateFirstTask";
		WSSTaskScope_wssIssueSendEmailIfElseBranch1.Activities.Add((Activity)(object)sendEmail1);
		activityBind82.Name = "IssueTracking";
		activityBind82.Path = "SendEmailState";
		codeCondition22.SetBinding(CodeCondition.ConditionEvent, activityBind82);
		WSSTaskScope_wssIssueSendEmailIfElseBranch1.Condition = codeCondition22;
		WSSTaskScope_wssIssueSendEmailIfElseBranch1.Name = "WSSTaskScope_wssIssueSendEmailIfElseBranch1";
		WSSTaskScope_wssIssueTrackingCreateSecondTask.Activities.Add(WSSTaskScope_wssIssueTrackingCreateSecondTaskBranch);
		WSSTaskScope_wssIssueTrackingCreateSecondTask.Name = "WSSTaskScope_wssIssueTrackingCreateSecondTask";
		wssIssueTrackingTask.Activities.Add(WSSTaskScope_wssIssueTrackingCreateFirstTask);
		wssIssueTrackingTask.Name = "wssIssueTrackingTask";
		wssIssueTrackingTask.SynchronizationHandles = null;
		WSSTaskScope_wssIssueSendEmailIfElse1.Activities.Add(WSSTaskScope_wssIssueSendEmailIfElseBranch1);
		WSSTaskScope_wssIssueSendEmailIfElse1.Name = "WSSTaskScope_wssIssueSendEmailIfElse1";
		activityBind83.Name = "IssueTracking";
		activityBind83.Path = "ResetTaskIds";
		WSSTaskScope_wssIssueTrackingTaskcodeResetTaskIds.Name = "WSSTaskScope_wssIssueTrackingTaskcodeResetTaskIds";
		WSSTaskScope_wssIssueTrackingTaskcodeResetTaskIds.SetBinding(CodeActivity.ExecuteCodeEvent, activityBind83);
		wssIssueTrackingTaskAll.Activities.Add(WSSTaskScope_wssIssueTrackingTaskcodeResetTaskIds);
		wssIssueTrackingTaskAll.Activities.Add(WSSTaskScope_wssIssueSendEmailIfElse1);
		wssIssueTrackingTaskAll.Activities.Add(wssIssueTrackingTask);
		wssIssueTrackingTaskAll.Activities.Add(WSSTaskScope_wssIssueTrackingCreateSecondTask);
		wssIssueTrackingTaskAll.Name = "wssIssueTrackingTaskAll";
		wssIssueTrackingTaskAll.SynchronizationHandles = null;
		activityBind84.Name = "IssueTracking";
		activityBind84.Path = "LogCompletionHistory";
		activityBind85.Name = "IssueTracking";
		activityBind85.Path = "m_historyDescEnd";
		activityBind86.Name = "IssueTracking";
		activityBind86.Path = "m_historyUserId";
		activityBind87.Name = "IssueTracking";
		activityBind87.Path = "m_historyOutcome";
		activityBind88.Name = "IssueTracking";
		activityBind88.Path = "m_historyDuration";
		codeLogCompletionHistory.EventId = (SPWorkflowHistoryEventType)2;
		((Activity)(object)codeLogCompletionHistory).Name = "codeLogCompletionHistory";
		codeLogCompletionHistory.OtherData = "";
		((DependencyObject)(object)codeLogCompletionHistory).SetBinding(LogToHistoryListActivity.MethodInvokingEvent, activityBind84);
		((DependencyObject)(object)codeLogCompletionHistory).SetBinding(LogToHistoryListActivity.HistoryDescriptionProperty, activityBind85);
		((DependencyObject)(object)codeLogCompletionHistory).SetBinding(LogToHistoryListActivity.UserIdProperty, activityBind86);
		((DependencyObject)(object)codeLogCompletionHistory).SetBinding(LogToHistoryListActivity.HistoryOutcomeProperty, activityBind87);
		((DependencyObject)(object)codeLogCompletionHistory).SetBinding(LogToHistoryListActivity.DurationProperty, activityBind88);
		WSSTaskScope_wssIssueAll.Activities.Add(wssIssueTrackingTaskAll);
		activityBind89.Name = "IssueTracking";
		activityBind89.Path = "FIssueNotClosed";
		codeCondition23.SetBinding(CodeCondition.ConditionEvent, activityBind89);
		WSSTaskScope_wssIssueAll.Condition = codeCondition23;
		WSSTaskScope_wssIssueAll.Name = "WSSTaskScope_wssIssueAll";
		activityBind90.Name = "IssueTracking";
		activityBind90.Path = "m_historyDescStart";
		activityBind91.Name = "IssueTracking";
		activityBind91.Path = "m_historyUserId";
		codeLogActivationHistory.Duration = TimeSpan.Parse("-10675199.02:48:05.4775808");
		codeLogActivationHistory.EventId = (SPWorkflowHistoryEventType)1;
		codeLogActivationHistory.HistoryOutcome = "";
		((Activity)(object)codeLogActivationHistory).Name = "codeLogActivationHistory";
		codeLogActivationHistory.OtherData = "";
		((DependencyObject)(object)codeLogActivationHistory).SetBinding(LogToHistoryListActivity.HistoryDescriptionProperty, activityBind90);
		((DependencyObject)(object)codeLogActivationHistory).SetBinding(LogToHistoryListActivity.UserIdProperty, activityBind91);
		activityBind92.Name = "IssueTracking";
		activityBind92.Path = "m_workflowId";
		activityBind93.Name = "IssueTracking";
		activityBind93.Path = "m_initProps";
		activityBind94.Name = "IssueTracking";
		activityBind94.Path = "OnWorkflowActivated";
		correlationToken19.Name = "m_refObj";
		correlationToken19.OwnerActivityName = "IssueTracking";
		((HandleExternalEventActivity)(object)onWorkflowActivated1).CorrelationToken = correlationToken19;
		((HandleExternalEventActivity)(object)onWorkflowActivated1).EventName = "OnWorkflowActivated";
		((Activity)(object)onWorkflowActivated1).Name = "onWorkflowActivated1";
		((DependencyObject)(object)onWorkflowActivated1).SetBinding(OnWorkflowActivated.WorkflowIdProperty, activityBind92);
		((DependencyObject)(object)onWorkflowActivated1).SetBinding(OnWorkflowActivated.WorkflowPropertiesProperty, activityBind93);
		((DependencyObject)(object)onWorkflowActivated1).SetBinding(HandleExternalEventActivity.InvokedEvent, activityBind94);
		base.Activities.Add((Activity)(object)onWorkflowActivated1);
		base.Activities.Add((Activity)(object)codeLogActivationHistory);
		base.Activities.Add(WSSTaskScope_wssIssueAll);
		base.Activities.Add((Activity)(object)codeLogCompletionHistory);
		base.Name = "IssueTracking";
		base.CanModifyActivities = false;
	}
}
