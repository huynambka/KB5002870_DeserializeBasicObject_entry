using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing;

internal class CachedWorkflow
{
	private Guid associationId;

	private Guid listId;

	private Guid instanceId;

	private SPWorkflowState internalState;

	private string parentAssociationData;

	private int author;

	private List<ICachedWorkflowTask> tasks = new List<ICachedWorkflowTask>();

	public Guid AssociationId => associationId;

	public Guid ListId => listId;

	public Guid InstanceId => instanceId;

	public SPWorkflowState InternalState => internalState;

	public string ParentAssociationData => parentAssociationData;

	public int Author => author;

	public List<ICachedWorkflowTask> Tasks => tasks;

	public CachedWorkflow(SPWorkflow workflow)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		associationId = workflow.AssociationId;
		listId = workflow.ListId;
		instanceId = workflow.InstanceId;
		internalState = workflow.InternalState;
		parentAssociationData = ((workflow.ParentAssociation != null) ? workflow.ParentAssociation.AssociationData : null);
		author = workflow.Author;
	}
}
