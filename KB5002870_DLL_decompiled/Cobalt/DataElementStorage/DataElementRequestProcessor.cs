using System;

namespace Cobalt.DataElementStorage;

public class DataElementRequestProcessor : RequestExecutor
{
	public override bool HandlesRequest(Request request)
	{
		if (!(request is GetDataElementsRequest))
		{
			return request is PutDataElementsRequest;
		}
		return true;
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (request is GetDataElementsRequest request2)
		{
			HandleGet(request2);
		}
		if (request is PutDataElementsRequest request3)
		{
			HandlePut(request3);
		}
	}

	private void HandleGet(GetDataElementsRequest request)
	{
		throw new NotImplementedException();
	}

	private void HandlePut(PutDataElementsRequest request)
	{
		throw new NotImplementedException();
	}
}
