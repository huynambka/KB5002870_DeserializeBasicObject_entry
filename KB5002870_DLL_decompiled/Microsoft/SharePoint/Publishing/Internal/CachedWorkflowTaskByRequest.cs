using System;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedWorkflowTaskByRequest : CachedListItemByRequest, ICachedWorkflowTask, ICachedListItem, ICachedObject, IDisposable, ICacheAble
{
	private bool? isCompleted = null;

	public bool IsCompleted
	{
		get
		{
			if (!isCompleted.HasValue)
			{
				isCompleted = (bool)base[SPBuiltInFieldId.Completed];
			}
			return isCompleted.Value;
		}
	}

	public CachedWorkflowTaskByRequest(ICachedObjectFactory factory, SPWorkflowTask item)
		: base(factory, (SPListItem)(object)item)
	{
	}
}
