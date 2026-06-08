using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class BatchingFilter : InputOutputFilter
{
	public BatchingFilter(IFilterDescriptor fd, IMethodInstance mi)
		: base(fd, mi)
	{
	}
}
