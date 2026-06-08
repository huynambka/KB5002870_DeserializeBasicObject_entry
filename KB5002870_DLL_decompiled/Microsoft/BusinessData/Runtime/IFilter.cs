using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public interface IFilter
{
	string LocalizedDisplayName { get; }

	IFilterDescriptor FilterDescriptor { get; }
}
