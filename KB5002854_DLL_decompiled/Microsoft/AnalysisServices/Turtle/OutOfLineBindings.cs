using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Turtle;

public class OutOfLineBindings
{
	private List<OutOfLineBinding> bindings;

	public IEnumerable<OutOfLineBinding> Bindings => bindings;

	public OutOfLineBindings()
	{
		bindings = new List<OutOfLineBinding>();
	}

	public void Add(OutOfLineBinding binding)
	{
		bindings.Add(binding);
	}
}
