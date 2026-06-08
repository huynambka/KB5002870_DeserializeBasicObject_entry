using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024B2 RID: 9394
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPWorkflowEventProperties : SPEventPropertiesBase
	{
		// Token: 0x17006DC9 RID: 28105
		// (get) Token: 0x06016F1E RID: 93982 RVA: 0x008BFE3E File Offset: 0x008BE03E
		[SubsetCallableForceNewKeyword]
		public new SPEventReceiverType EventType
		{
			get
			{
				return this.m_eventType;
			}
		}

		// Token: 0x17006DCA RID: 28106
		// (get) Token: 0x06016F1F RID: 93983 RVA: 0x008BFE46 File Offset: 0x008BE046
		public Guid InstanceId
		{
			get
			{
				return this.m_instanceId;
			}
		}

		// Token: 0x17006DCB RID: 28107
		// (get) Token: 0x06016F20 RID: 93984 RVA: 0x008BFE4E File Offset: 0x008BE04E
		public SPWorkflowActivationProperties ActivationProperties
		{
			get
			{
				return this.m_activationProperties;
			}
		}

		// Token: 0x17006DCC RID: 28108
		// (get) Token: 0x06016F21 RID: 93985 RVA: 0x008BFE56 File Offset: 0x008BE056
		public SPWorkflowPostponedEventType PostponedEvent
		{
			get
			{
				return this.m_postponedEvent;
			}
		}

		// Token: 0x17006DCD RID: 28109
		// (get) Token: 0x06016F22 RID: 93986 RVA: 0x008BFE5E File Offset: 0x008BE05E
		public SPWorkflowEventCompletionType CompletionType
		{
			get
			{
				return this.m_completionType;
			}
		}

		// Token: 0x17006DCE RID: 28110
		// (get) Token: 0x06016F23 RID: 93987 RVA: 0x008BFE66 File Offset: 0x008BE066
		public int TerminatedByUserId
		{
			get
			{
				return this.m_terminatedByUserId;
			}
		}

		// Token: 0x17006DCF RID: 28111
		// (get) Token: 0x06016F24 RID: 93988 RVA: 0x008BFE6E File Offset: 0x008BE06E
		public Exception ErrorException
		{
			get
			{
				return this.m_errorException;
			}
		}

		// Token: 0x17006DD0 RID: 28112
		// (get) Token: 0x06016F25 RID: 93989 RVA: 0x008BFE76 File Offset: 0x008BE076
		// (set) Token: 0x06016F26 RID: 93990 RVA: 0x008BFE9C File Offset: 0x008BE09C
		public string InitiationData
		{
			get
			{
				if (this.ActivationProperties != null)
				{
					return this.ActivationProperties.InitiationData;
				}
				if (this.m_initiationData != null)
				{
					return this.m_initiationData;
				}
				return null;
			}
			set
			{
				if (this.EventType != SPEventReceiverType.WorkflowStarting || this.ActivationProperties == null)
				{
					string @string = SPResource.GetString("WorkflowEventPropertyCannotBeChanged", new object[0]);
					throw new InvalidOperationException(@string);
				}
				this.ActivationProperties.InitiationData = value;
			}
		}

		// Token: 0x17006DD1 RID: 28113
		// (get) Token: 0x06016F27 RID: 93991 RVA: 0x008BFEE2 File Offset: 0x008BE0E2
		// (set) Token: 0x06016F28 RID: 93992 RVA: 0x008BFF08 File Offset: 0x008BE108
		public string AssociationData
		{
			get
			{
				if (this.ActivationProperties != null)
				{
					return this.ActivationProperties.AssociationData;
				}
				if (this.m_associationData != null)
				{
					return this.m_associationData;
				}
				return null;
			}
			set
			{
				if (this.EventType != SPEventReceiverType.WorkflowStarting || this.ActivationProperties == null)
				{
					string @string = SPResource.GetString("WorkflowEventPropertyCannotBeChanged", new object[0]);
					throw new InvalidOperationException(@string);
				}
				this.ActivationProperties.AssociationData = value;
			}
		}

		// Token: 0x17006DD2 RID: 28114
		// (get) Token: 0x06016F29 RID: 93993 RVA: 0x008BFF4E File Offset: 0x008BE14E
		public string RelativeWebUrl
		{
			get
			{
				return this.m_webRelUrl;
			}
		}

		// Token: 0x17006DD3 RID: 28115
		// (get) Token: 0x06016F2A RID: 93994 RVA: 0x008BFF56 File Offset: 0x008BE156
		public string WebUrl
		{
			get
			{
				return this.m_webAbsUrl;
			}
		}

		// Token: 0x17006DD4 RID: 28116
		// (get) Token: 0x06016F2B RID: 93995 RVA: 0x008BFF5E File Offset: 0x008BE15E
		public Guid CorrelationId
		{
			get
			{
				return this.m_correlationId;
			}
		}

		// Token: 0x17006DD5 RID: 28117
		// (get) Token: 0x06016F2C RID: 93996 RVA: 0x008BFF66 File Offset: 0x008BE166
		public DateTime Created
		{
			get
			{
				return this.m_created;
			}
		}

		// Token: 0x17006DD6 RID: 28118
		// (get) Token: 0x06016F2D RID: 93997 RVA: 0x008BFF6E File Offset: 0x008BE16E
		public DateTime Modified
		{
			get
			{
				return this.m_modified;
			}
		}

		// Token: 0x17006DD7 RID: 28119
		// (get) Token: 0x06016F2E RID: 93998 RVA: 0x008BFF76 File Offset: 0x008BE176
		public string AssociationName
		{
			get
			{
				return this.m_associationName;
			}
		}

		// Token: 0x17006DD8 RID: 28120
		// (get) Token: 0x06016F2F RID: 93999 RVA: 0x008BFF7E File Offset: 0x008BE17E
		public Guid AssociationId
		{
			get
			{
				return this.m_associationId;
			}
		}

		// Token: 0x17006DD9 RID: 28121
		// (get) Token: 0x06016F30 RID: 94000 RVA: 0x008BFF86 File Offset: 0x008BE186
		public Guid TemplateId
		{
			get
			{
				return this.m_templateId;
			}
		}

		// Token: 0x17006DDA RID: 28122
		// (get) Token: 0x06016F31 RID: 94001 RVA: 0x008BFF8E File Offset: 0x008BE18E
		public int StatusValue
		{
			get
			{
				return this.m_statusValue;
			}
		}

		// Token: 0x17006DDB RID: 28123
		// (get) Token: 0x06016F32 RID: 94002 RVA: 0x008BFF96 File Offset: 0x008BE196
		public string StatusText
		{
			get
			{
				return this.m_statusText;
			}
		}

		// Token: 0x17006DDC RID: 28124
		// (get) Token: 0x06016F33 RID: 94003 RVA: 0x008BFF9E File Offset: 0x008BE19E
		public Guid ListId
		{
			get
			{
				return this.m_listId;
			}
		}

		// Token: 0x17006DDD RID: 28125
		// (get) Token: 0x06016F34 RID: 94004 RVA: 0x008BFFA6 File Offset: 0x008BE1A6
		public Guid ItemGuid
		{
			get
			{
				return this.m_itemGuid;
			}
		}

		// Token: 0x17006DDE RID: 28126
		// (get) Token: 0x06016F35 RID: 94005 RVA: 0x008BFFAE File Offset: 0x008BE1AE
		public int ItemId
		{
			get
			{
				return this.m_itemId;
			}
		}

		// Token: 0x17006DDF RID: 28127
		// (get) Token: 0x06016F36 RID: 94006 RVA: 0x008BFFB6 File Offset: 0x008BE1B6
		public ReadOnlyCollection<KeyValuePair<string, object>> Variables
		{
			get
			{
				return this.m_variables;
			}
		}

		// Token: 0x06016F37 RID: 94007 RVA: 0x008BFFBE File Offset: 0x008BE1BE
		internal override void MarshalData()
		{
		}

		// Token: 0x06016F38 RID: 94008 RVA: 0x008BFFC0 File Offset: 0x008BE1C0
		private void Init(SPWorkflow workflow, SPEventReceiverType eventType, SPWorkflowActivationProperties activationProperties, string initiationData, string associationData, SPWorkflowEventCompletionType completionType, SPWorkflowPostponedEventType postponedEvent, int terminatedByUserId, Exception errorException, Guid? correlationId)
		{
			base.SiteId = workflow.SiteId;
			this.m_webAbsUrl = workflow.ParentWeb.Url;
			this.m_webRelUrl = workflow.ParentWeb.ServerRelativeUrl;
			this.m_instanceId = workflow.InstanceId;
			this.m_eventType = eventType;
			this.m_activationProperties = activationProperties;
			this.m_initiationData = initiationData;
			this.m_associationData = associationData;
			this.m_postponedEvent = postponedEvent;
			this.m_completionType = completionType;
			this.m_terminatedByUserId = terminatedByUserId;
			this.m_errorException = errorException;
			this.m_correlationId = correlationId ?? workflow.CorrelationId;
			this.m_created = workflow.Created;
			this.m_modified = workflow.Modified;
			this.m_associationName = workflow.ParentAssociation.Name;
			this.m_associationId = workflow.AssociationId;
			this.m_templateId = workflow.ParentAssociation.BaseTemplate.Id;
			this.m_statusValue = workflow.StatusValue;
			this.m_statusText = workflow.StatusText;
			this.m_listId = workflow.ListId;
			this.m_itemGuid = workflow.ItemGuid;
			this.m_itemId = workflow.ItemId;
			this.m_variables = new ReadOnlyCollection<KeyValuePair<string, object>>(workflow.Variables.ToList<KeyValuePair<string, object>>());
		}

		// Token: 0x06016F39 RID: 94009 RVA: 0x008C0104 File Offset: 0x008BE304
		internal SPWorkflowEventProperties(SPWorkflow workflow, Guid correlationId, SPEventReceiverType eventType, SPWorkflowActivationProperties activationProperties)
			: base(false)
		{
			if (eventType != SPEventReceiverType.WorkflowStarting && eventType != SPEventReceiverType.WorkflowStarted)
			{
				throw new ArgumentOutOfRangeException("eventType");
			}
			if (activationProperties == null)
			{
				throw new ArgumentNullException("activationProperties");
			}
			this.Init(workflow, eventType, activationProperties, null, null, SPWorkflowEventCompletionType.NotApplicable, SPWorkflowPostponedEventType.None, SPWorkflowEventProperties.defaultTerminatedById, null, new Guid?(correlationId));
		}

		// Token: 0x06016F3A RID: 94010 RVA: 0x008C0178 File Offset: 0x008BE378
		internal SPWorkflowEventProperties(SPWorkflow workflow, SPEventReceiverType eventType, string initiationData, string associationData)
			: base(false)
		{
			if (eventType != SPEventReceiverType.WorkflowStarting && eventType != SPEventReceiverType.WorkflowStarted)
			{
				throw new ArgumentOutOfRangeException("eventType");
			}
			this.Init(workflow, eventType, null, initiationData, associationData, SPWorkflowEventCompletionType.NotApplicable, SPWorkflowPostponedEventType.None, SPWorkflowEventProperties.defaultTerminatedById, null, null);
		}

		// Token: 0x06016F3B RID: 94011 RVA: 0x008C01E0 File Offset: 0x008BE3E0
		internal SPWorkflowEventProperties(SPWorkflow workflow, SPEventReceiverType eventType, SPWorkflowPostponedEventType postponedEventType)
			: base(false)
		{
			if (eventType != SPEventReceiverType.WorkflowPostponed)
			{
				throw new ArgumentOutOfRangeException("eventType");
			}
			this.Init(workflow, eventType, null, null, null, SPWorkflowEventCompletionType.NotApplicable, postponedEventType, SPWorkflowEventProperties.defaultTerminatedById, null, null);
		}

		// Token: 0x06016F3C RID: 94012 RVA: 0x008C023C File Offset: 0x008BE43C
		internal SPWorkflowEventProperties(SPWorkflow workflow, SPEventReceiverType eventType, SPWorkflowEventCompletionType completionType, int terminatedByUserId, Exception errorException)
			: base(false)
		{
			if (eventType != SPEventReceiverType.WorkflowCompleted)
			{
				throw new ArgumentOutOfRangeException("eventType");
			}
			this.Init(workflow, eventType, null, null, null, completionType, SPWorkflowPostponedEventType.None, terminatedByUserId, errorException, null);
		}

		// Token: 0x0400EED7 RID: 61143
		internal static int defaultTerminatedById = -1;

		// Token: 0x0400EED8 RID: 61144
		private Guid m_instanceId;

		// Token: 0x0400EED9 RID: 61145
		private SPEventReceiverType m_eventType = SPEventReceiverType.InvalidReceiver;

		// Token: 0x0400EEDA RID: 61146
		private Exception m_errorException;

		// Token: 0x0400EEDB RID: 61147
		private int m_terminatedByUserId = SPWorkflowEventProperties.defaultTerminatedById;

		// Token: 0x0400EEDC RID: 61148
		private SPWorkflowEventCompletionType m_completionType = SPWorkflowEventCompletionType.NotApplicable;

		// Token: 0x0400EEDD RID: 61149
		private SPWorkflowPostponedEventType m_postponedEvent;

		// Token: 0x0400EEDE RID: 61150
		private SPWorkflowActivationProperties m_activationProperties;

		// Token: 0x0400EEDF RID: 61151
		private string m_initiationData;

		// Token: 0x0400EEE0 RID: 61152
		private string m_associationData;

		// Token: 0x0400EEE1 RID: 61153
		private string m_webAbsUrl;

		// Token: 0x0400EEE2 RID: 61154
		private string m_webRelUrl;

		// Token: 0x0400EEE3 RID: 61155
		private Guid m_correlationId;

		// Token: 0x0400EEE4 RID: 61156
		private DateTime m_created;

		// Token: 0x0400EEE5 RID: 61157
		private DateTime m_modified;

		// Token: 0x0400EEE6 RID: 61158
		private string m_associationName;

		// Token: 0x0400EEE7 RID: 61159
		private Guid m_associationId;

		// Token: 0x0400EEE8 RID: 61160
		private Guid m_templateId;

		// Token: 0x0400EEE9 RID: 61161
		private int m_statusValue;

		// Token: 0x0400EEEA RID: 61162
		private string m_statusText;

		// Token: 0x0400EEEB RID: 61163
		private Guid m_listId;

		// Token: 0x0400EEEC RID: 61164
		private Guid m_itemGuid;

		// Token: 0x0400EEED RID: 61165
		private int m_itemId;

		// Token: 0x0400EEEE RID: 61166
		private ReadOnlyCollection<KeyValuePair<string, object>> m_variables;
	}
}
