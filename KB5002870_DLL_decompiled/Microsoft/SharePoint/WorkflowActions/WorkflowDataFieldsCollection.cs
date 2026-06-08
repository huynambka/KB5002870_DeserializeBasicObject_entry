using System;
using System.Collections.ObjectModel;
using System.Workflow.ComponentModel;

namespace Microsoft.SharePoint.WorkflowActions;

public class WorkflowDataFieldsCollection : KeyedCollection<string, WorkflowDataField>
{
	private Activity ownerActivity = null;

	public WorkflowDataFieldsCollection(Activity ownerActivity)
	{
		if (ownerActivity == null)
		{
			throw new ArgumentNullException("ownerActivity");
		}
		this.ownerActivity = ownerActivity;
	}

	public WorkflowDataField GetItem(string key)
	{
		return base[key];
	}

	protected override string GetKeyForItem(WorkflowDataField item)
	{
		return item.Name;
	}
}
