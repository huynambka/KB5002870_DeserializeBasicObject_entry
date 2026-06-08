using System.Collections.Generic;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding;

public interface IValueProviderParameterBinding
{
	IEnumerable<ValueProviderFactory> ValueProviderFactories { get; }
}
