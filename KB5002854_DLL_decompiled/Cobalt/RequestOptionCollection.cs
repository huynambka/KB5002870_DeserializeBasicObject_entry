using System.Linq;

namespace Cobalt;

public sealed class RequestOptionCollection : OptionCollection<RequestOption>
{
	public RequestOptionCollectionInput GetInput()
	{
		RequestOptionCollectionInput requestOptionCollectionInput = new RequestOptionCollectionInput();
		requestOptionCollectionInput.Inputs = base.TheOptions.Select((RequestOption x) => (RequestOptionInputData)x.InputObject).ToList();
		return requestOptionCollectionInput;
	}

	public RequestOptionCollectionOutput GetOutput()
	{
		RequestOptionCollectionOutput requestOptionCollectionOutput = new RequestOptionCollectionOutput();
		requestOptionCollectionOutput.Outputs = base.TheOptions.Select((RequestOption x) => (RequestOptionOutputData)x.OutputObject).ToList();
		return requestOptionCollectionOutput;
	}

	public void ApplyOutput(RequestOptionCollectionOutput output)
	{
		foreach (RequestOptionOutputData output2 in output.Outputs)
		{
			output2.AddToOptionCollection(this);
		}
	}
}
