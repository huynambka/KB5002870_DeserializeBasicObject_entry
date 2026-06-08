using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class AmbiguousBinding<TElement> : BadElement where TElement : class, IEdmNamedElement
{
	private readonly List<TElement> bindings = new List<TElement>();

	public IEnumerable<TElement> Bindings => bindings;

	public string Name
	{
		get
		{
			TElement val = bindings.First();
			return val.Name ?? string.Empty;
		}
	}

	public AmbiguousBinding(TElement first, TElement second)
		: base(new EdmError[1]
		{
			new EdmError(null, EdmErrorCode.BadAmbiguousElementBinding, Strings.Bad_AmbiguousElementBinding(first.Name))
		})
	{
		AddBinding(first);
		AddBinding(second);
	}

	public void AddBinding(TElement binding)
	{
		if (!bindings.Contains(binding))
		{
			bindings.Add(binding);
		}
	}
}
