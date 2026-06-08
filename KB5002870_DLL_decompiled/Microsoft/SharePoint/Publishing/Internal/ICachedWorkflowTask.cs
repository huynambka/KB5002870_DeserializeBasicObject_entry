using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface ICachedWorkflowTask : ICachedListItem, ICachedObject, IDisposable, ICacheAble
{
	bool IsCompleted { get; }
}
