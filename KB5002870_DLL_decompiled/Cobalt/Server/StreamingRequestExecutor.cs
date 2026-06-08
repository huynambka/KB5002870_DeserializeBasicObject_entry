using System;

namespace Cobalt.Server;

public class StreamingRequestExecutor : RequestExecutor
{
	private readonly RequestExecutor _innerRequestExecutor;

	private readonly ulong _innerRequestQuotaInBytes;

	public StreamingRequestExecutor(RequestExecutor innerRequestExecutor, ulong innerRequestQuotaInBytes = 8388608uL)
	{
		if (innerRequestExecutor == null)
		{
			throw new ArgumentNullException("innerRequestExecutor");
		}
		_innerRequestExecutor = innerRequestExecutor;
		_innerRequestQuotaInBytes = innerRequestQuotaInBytes;
	}

	public override bool HandlesRequest(Request request)
	{
		if (request is QueryChangesRequest && _innerRequestExecutor.HandlesRequest(request) && request.RequestBatch != null)
		{
			return XmlProtocolWriterNew.IsStreamingSupported(request.RequestBatch);
		}
		return false;
	}

	protected override void OnExecuteRequest(Request request)
	{
		QueryChangesRequest outerRequest = (QueryChangesRequest)request;
		ExecuteQueryChangesRequest(outerRequest);
	}

	private void ExecuteQueryChangesRequest(QueryChangesRequest outerRequest)
	{
		ulong remainingOuterRequestQuota = ((outerRequest.Input.DataElementQuotaInBytes != 0) ? outerRequest.Input.DataElementQuotaInBytes : ulong.MaxValue);
		Knowledge innerRequestKnowledge = outerRequest.Input.Knowledge;
		Knowledge knowledge = Knowledge.Empty;
		bool roundInputKnowledgeToWholeCellChanges = outerRequest.Input.RoundInputKnowledgeToWholeCellChanges;
		bool flag = true;
		QueryChangesRequest innerRequest = null;
		bool flag2 = true;
		do
		{
			RequestBatch requestBatch = new RequestBatch();
			requestBatch.CloneAllInputFrom(outerRequest.RequestBatch, (Request r) => r == outerRequest, delegate(Request source, Request dest)
			{
				innerRequest = (QueryChangesRequest)dest;
				innerRequest.Input.Knowledge = innerRequestKnowledge;
				innerRequest.Input.DataElementQuotaInBytes = Math.Min(_innerRequestQuotaInBytes, remainingOuterRequestQuota);
				innerRequest.Input.RoundInputKnowledgeToWholeCellChanges = roundInputKnowledgeToWholeCellChanges;
			});
			_innerRequestExecutor.OnExecuteRequestInternal(innerRequest);
			if (innerRequest.Error != null)
			{
				outerRequest.SetCompletedWithError(innerRequest.Error);
				break;
			}
			remainingOuterRequestQuota = Utils.SubtractMinZero(remainingOuterRequestQuota, requestBatch.ResponseDataElementCollection.TotalObjectDataSize);
			if (roundInputKnowledgeToWholeCellChanges)
			{
				innerRequestKnowledge = innerRequest.Output.LearnedKnowledge;
				knowledge = innerRequest.Output.LearnedKnowledge;
				roundInputKnowledgeToWholeCellChanges = false;
			}
			else
			{
				innerRequestKnowledge = Knowledge.Merge(innerRequestKnowledge, innerRequest.Output.LearnedKnowledge);
				knowledge = Knowledge.Merge(knowledge, innerRequest.Output.LearnedKnowledge);
			}
			if (innerRequest.RequestOptions.HasOption<WssCellRequestOption>())
			{
				bool? haveOnlyDemotionChanges = innerRequest.RequestOptions.Option<WssCellRequestOption>().Output.HaveOnlyDemotionChanges;
				flag = haveOnlyDemotionChanges.HasValue && flag && haveOnlyDemotionChanges.Value;
			}
			if (flag2)
			{
				bool value = false;
				if (!innerRequest.Output.IsPartialResult || remainingOuterRequestQuota == 0)
				{
					value = flag;
				}
				CopyQueryChangesOutputExcludingDataElements(outerRequest, innerRequest, value, knowledge);
				flag2 = false;
			}
			outerRequest.ResponseDataElementCollection.AddDataElements(requestBatch.ResponseDataElementCollection);
		}
		while (innerRequest.Output.IsPartialResult && remainingOuterRequestQuota != 0);
		CopyQueryChangesOutputExcludingDataElements(outerRequest, innerRequest, flag, knowledge);
	}

	private static void CopyQueryChangesOutputExcludingDataElements(QueryChangesRequest toRequest, QueryChangesRequest fromRequest, bool? haveOnlyDemotionChanges, Knowledge learnedKnowledge)
	{
		foreach (RequestBatchOption theOption in toRequest.RequestBatchOptions.TheOptions)
		{
			if (!(theOption is CellRequestBatchOption))
			{
				RequestBatchOption option = fromRequest.RequestBatchOptions.GetOption(theOption.GetType());
				theOption.OutputObject = (OutputData)option.OutputObject.Clone();
			}
		}
		foreach (RequestOption theOption2 in toRequest.RequestOptions.TheOptions)
		{
			RequestOption option2 = fromRequest.RequestOptions.GetOption(theOption2.GetType());
			theOption2.OutputObject = (OutputData)option2.OutputObject.Clone();
			if (theOption2 is WssCellRequestOption wssCellRequestOption && haveOnlyDemotionChanges.HasValue)
			{
				wssCellRequestOption.Output.HaveOnlyDemotionChanges = haveOnlyDemotionChanges;
			}
		}
		toRequest.CloneOutputFrom(fromRequest);
		if (fromRequest.CompletedSuccessfully)
		{
			toRequest.Output.LearnedKnowledge = learnedKnowledge;
		}
	}
}
