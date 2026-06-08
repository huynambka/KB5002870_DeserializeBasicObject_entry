using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface ITypeDescriptorCollection : Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<ITypeDescriptor>, IEnumerable<ITypeDescriptor>, IEnumerable
{
}
