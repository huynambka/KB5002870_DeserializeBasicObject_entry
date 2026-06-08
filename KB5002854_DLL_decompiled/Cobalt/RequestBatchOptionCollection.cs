using System.Linq;

namespace Cobalt;

public sealed class RequestBatchOptionCollection : OptionCollection<RequestBatchOption>
{
	public RequestBatchOptionCollectionInput GetInput()
	{
		RequestBatchOptionCollectionInput requestBatchOptionCollectionInput = new RequestBatchOptionCollectionInput();
		requestBatchOptionCollectionInput.Inputs = base.TheOptions.Select((RequestBatchOption x) => (RequestBatchOptionInputData)x.InputObject).ToList();
		return requestBatchOptionCollectionInput;
	}

	public void ApplyInput(RequestBatchOptionCollectionInput input)
	{
		foreach (RequestBatchOptionInputData input2 in input.Inputs)
		{
			input2.AddToOptionCollection(this);
		}
	}

	public RequestBatchOptionCollectionOutput GetOutput()
	{
		RequestBatchOptionCollectionOutput requestBatchOptionCollectionOutput = new RequestBatchOptionCollectionOutput();
		requestBatchOptionCollectionOutput.Outputs = base.TheOptions.Select((RequestBatchOption x) => (RequestBatchOptionOutputData)x.OutputObject).ToList();
		return requestBatchOptionCollectionOutput;
	}

	public void ApplyOutput(RequestBatchOptionCollectionOutput output)
	{
		foreach (RequestBatchOptionOutputData output2 in output.Outputs)
		{
			output2.AddToOptionCollection(this);
		}
	}
}
