using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public interface IOutputFilter : IFilter
{
	ITypeDescriptor OutputTypeDescriptor { get; }

	object Value { get; }
}
