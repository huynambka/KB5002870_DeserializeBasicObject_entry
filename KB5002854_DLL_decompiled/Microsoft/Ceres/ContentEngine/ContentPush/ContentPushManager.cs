using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.ContentEngine.Services.ContentPush;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Manager;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.Queue;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.Status;

namespace Microsoft.Ceres.ContentEngine.ContentPush;

public class ContentPushManager : IContentPushManager
{
	private static readonly string ComponentName = typeof(IContentPushManager).FullName;

	internal IIdMappingService IdMappingService { get; set; }

	internal IStatusStorage<Status> StatusStorage { get; set; }

	internal IQueueStorage<ProcessingDocument> ProcessingQueue { get; set; }

	public void AddDocumentForProcessing(IList<Document> items)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		ProcessingDocument[] array = (ProcessingDocument[])(object)new ProcessingDocument[items.Count];
		ExternalKey[] array2 = items.Select((Document item) => item.Key).ToArray();
		IList<long> list = IdMappingService.Map((IList<ExternalKey>)array2);
		StatusStorage.Create(list);
		for (int num = 0; num < list.Count; num++)
		{
			ProcessingDocument val = new ProcessingDocument(list[num], items[num]);
			array[num] = val;
		}
		ProcessingQueue.Enqueue(array);
	}

	public bool TryGetNextForProcessing(TimeSpan waitTime, out ProcessingDocument document)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		if (ProcessingQueue.Dequeue(waitTime, ref document))
		{
			IStatusStorage<Status> statusStorage = StatusStorage;
			long internalId = document.InternalId;
			Status val = new Status();
			val.State = (State)2;
			statusStorage.Update(internalId, val);
			return true;
		}
		return false;
	}

	public void CompleteDocument(long id, Operation op)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		switch (op - 1)
		{
		case 0:
		{
			Status val = new Status();
			val.State = (State)3;
			Status val2 = val;
			StatusStorage.Update(id, val2);
			break;
		}
		case 1:
			IdMappingService.DeleteMapping(id);
			StatusStorage.Remove(id);
			break;
		}
		ProcessingQueue.Complete(id);
	}

	public void FailDocument(long id, int errorCode, string errorMessage)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		Status val = new Status();
		val.State = (State)4;
		val.ErrorCode = errorCode;
		val.ErrorMessage = errorMessage;
		Status val2 = val;
		StatusStorage.Update(id, val2);
		ProcessingQueue.Abandon(id);
	}

	public bool TryGetStatus(IList<ExternalKey> ids, out IList<Status> statuses)
	{
		IList<long> list = IdMappingService.Map(ids);
		statuses = StatusStorage.Get(list);
		for (int i = 0; i < list.Count; i++)
		{
			statuses[i].ExternalIdentifier = ids[i];
		}
		return true;
	}
}
