using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWorkflowEventProperties : SPEventPropertiesBase
{
	internal static int defaultTerminatedById = -1;

	private Guid m_instanceId;

	private SPEventReceiverType m_eventType = SPEventReceiverType.InvalidReceiver;

	private Exception m_errorException;

	private int m_terminatedByUserId = defaultTerminatedById;

	private SPWorkflowEventCompletionType m_completionType = SPWorkflowEventCompletionType.NotApplicable;

	private SPWorkflowPostponedEventType m_postponedEvent;

	private SPWorkflowActivationProperties m_activationProperties;

	private string m_initiationData;

	private string m_associationData;

	private string m_webAbsUrl;

	private string m_webRelUrl;

	private Guid m_correlationId;

	private DateTime m_created;

	private DateTime m_modified;

	private string m_associationName;

	private Guid m_associationId;

	private Guid m_templateId;

	private int m_statusValue;

	private string m_statusText;

	private Guid m_listId;

	private Guid m_itemGuid;

	private int m_itemId;

	private ReadOnlyCollection<KeyValuePair<string, object>> m_variables;

	[SubsetCallableForceNewKeyword]
	public new SPEventReceiverType EventType => m_eventType;

	public Guid InstanceId => m_instanceId;

	public SPWorkflowActivationProperties ActivationProperties => m_activationProperties;

	public SPWorkflowPostponedEventType PostponedEvent => m_postponedEvent;

	public SPWorkflowEventCompletionType CompletionType => m_completionType;

	public int TerminatedByUserId => m_terminatedByUserId;

	public Exception ErrorException => m_errorException;

	public string InitiationData
	{
		get
		{
			if (ActivationProperties != null)
			{
				return ActivationProperties.InitiationData;
			}
			if (m_initiationData != null)
			{
				return m_initiationData;
			}
			return null;
		}
		set
		{
			if (EventType != SPEventReceiverType.WorkflowStarting || ActivationProperties == null)
			{
				string message = SPResource.GetString("WorkflowEventPropertyCannotBeChanged");
				throw new InvalidOperationException(message);
			}
			ActivationProperties.InitiationData = value;
		}
	}

	public string AssociationData
	{
		get
		{
			if (ActivationProperties != null)
			{
				return ActivationProperties.AssociationData;
			}
			if (m_associationData != null)
			{
				return m_associationData;
			}
			return null;
		}
		set
		{
			if (EventType != SPEventReceiverType.WorkflowStarting || ActivationProperties == null)
			{
				string message = SPResource.GetString("WorkflowEventPropertyCannotBeChanged");
				throw new InvalidOperationException(message);
			}
			ActivationProperties.AssociationData = value;
		}
	}

	public string RelativeWebUrl => m_webRelUrl;

	public string WebUrl => m_webAbsUrl;

	public Guid CorrelationId => m_correlationId;

	public DateTime Created => m_created;

	public DateTime Modified => m_modified;

	public string AssociationName => m_associationName;

	public Guid AssociationId => m_associationId;

	public Guid TemplateId => m_templateId;

	public int StatusValue => m_statusValue;

	public string StatusText => m_statusText;

	public Guid ListId => m_listId;

	public Guid ItemGuid => m_itemGuid;

	public int ItemId => m_itemId;

	public ReadOnlyCollection<KeyValuePair<string, object>> Variables => m_variables;

	internal override void MarshalData()
	{
	}

	private void Init(SPWorkflow workflow, SPEventReceiverType eventType, SPWorkflowActivationProperties activationProperties, string initiationData, string associationData, SPWorkflowEventCompletionType completionType, SPWorkflowPostponedEventType postponedEvent, int terminatedByUserId, Exception errorException, Guid? correlationId)
	{
		base.SiteId = workflow.SiteId;
		m_webAbsUrl = workflow.ParentWeb.Url;
		m_webRelUrl = workflow.ParentWeb.ServerRelativeUrl;
		m_instanceId = workflow.InstanceId;
		m_eventType = eventType;
		m_activationProperties = activationProperties;
		m_initiationData = initiationData;
		m_associationData = associationData;
		m_postponedEvent = postponedEvent;
		m_completionType = completionType;
		m_terminatedByUserId = terminatedByUserId;
		m_errorException = errorException;
		m_correlationId = correlationId ?? workflow.CorrelationId;
		m_created = workflow.Created;
		m_modified = workflow.Modified;
		m_associationName = workflow.ParentAssociation.Name;
		m_associationId = workflow.AssociationId;
		m_templateId = workflow.ParentAssociation.BaseTemplate.Id;
		m_statusValue = workflow.StatusValue;
		m_statusText = workflow.StatusText;
		m_listId = workflow.ListId;
		m_itemGuid = workflow.ItemGuid;
		m_itemId = workflow.ItemId;
		m_variables = new ReadOnlyCollection<KeyValuePair<string, object>>(workflow.Variables.ToList());
	}

	internal SPWorkflowEventProperties(SPWorkflow workflow, Guid correlationId, SPEventReceiverType eventType, SPWorkflowActivationProperties activationProperties)
		: base(marshalOnDemand: false)
	{
		if (eventType != SPEventReceiverType.WorkflowStarting && eventType != SPEventReceiverType.WorkflowStarted)
		{
			throw new ArgumentOutOfRangeException("eventType");
		}
		if (activationProperties == null)
		{
			throw new ArgumentNullException("activationProperties");
		}
		Init(workflow, eventType, activationProperties, null, null, SPWorkflowEventCompletionType.NotApplicable, SPWorkflowPostponedEventType.None, defaultTerminatedById, null, correlationId);
	}

	internal SPWorkflowEventProperties(SPWorkflow workflow, SPEventReceiverType eventType, string initiationData, string associationData)
		: base(marshalOnDemand: false)
	{
		if (eventType != SPEventReceiverType.WorkflowStarting && eventType != SPEventReceiverType.WorkflowStarted)
		{
			throw new ArgumentOutOfRangeException("eventType");
		}
		Init(workflow, eventType, null, initiationData, associationData, SPWorkflowEventCompletionType.NotApplicable, SPWorkflowPostponedEventType.None, defaultTerminatedById, null, null);
	}

	internal SPWorkflowEventProperties(SPWorkflow workflow, SPEventReceiverType eventType, SPWorkflowPostponedEventType postponedEventType)
		: base(marshalOnDemand: false)
	{
		if (eventType != SPEventReceiverType.WorkflowPostponed)
		{
			throw new ArgumentOutOfRangeException("eventType");
		}
		Init(workflow, eventType, null, null, null, SPWorkflowEventCompletionType.NotApplicable, postponedEventType, defaultTerminatedById, null, null);
	}

	internal SPWorkflowEventProperties(SPWorkflow workflow, SPEventReceiverType eventType, SPWorkflowEventCompletionType completionType, int terminatedByUserId, Exception errorException)
		: base(marshalOnDemand: false)
	{
		if (eventType != SPEventReceiverType.WorkflowCompleted)
		{
			throw new ArgumentOutOfRangeException("eventType");
		}
		Init(workflow, eventType, null, null, null, completionType, SPWorkflowPostponedEventType.None, terminatedByUserId, errorException, null);
	}
}
