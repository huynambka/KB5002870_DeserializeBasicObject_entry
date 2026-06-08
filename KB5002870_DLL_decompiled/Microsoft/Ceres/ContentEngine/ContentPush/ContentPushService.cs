using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Services.ContentPush;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Manager;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush;

internal class ContentPushService : IContentPushService
{
	private static readonly string ComponentName = typeof(IContentPushService).FullName;

	internal IContentPushManager PushManager { get; set; }

	internal ContentPushService()
	{
	}

	public void Push(IList<Document> items)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (items == null || items.Count == 0)
		{
			ULS.SendTraceTag(4745100u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, ComponentName + " : Received empty batch.");
			return;
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(4745101u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, ComponentName + " : Received batch of {0} items.", new object[1] { items.Count });
		}
		PushManager.AddDocumentForProcessing(items);
		TimeSpan timeSpan = DateTime.UtcNow - utcNow;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(4745102u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200, ComponentName + " : Registered batch of {0} items in {1} milliseconds.", new object[2] { items.Count, timeSpan.TotalMilliseconds });
		}
	}

	public IList<Status> GetStatus(IList<ExternalKey> externalIdentifier)
	{
		IList<Status> result = default(IList<Status>);
		if (PushManager.TryGetStatus(externalIdentifier, ref result))
		{
			return result;
		}
		return null;
	}

	public void Clear(Guid tenantId)
	{
		throw new NotImplementedException();
	}
}
