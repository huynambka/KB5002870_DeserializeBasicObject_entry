using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface IEntityReferenceCollection : Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IEntityReference>, IEnumerable<IEntityReference>, IEnumerable
{
	IEntityReference this[string @namespace, string name] { get; }
}
