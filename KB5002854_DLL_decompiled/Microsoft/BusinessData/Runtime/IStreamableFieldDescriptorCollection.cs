using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.Runtime;

public interface IStreamableFieldDescriptorCollection : Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IStreamableFieldDescriptor>, IEnumerable<IStreamableFieldDescriptor>, IEnumerable
{
}
