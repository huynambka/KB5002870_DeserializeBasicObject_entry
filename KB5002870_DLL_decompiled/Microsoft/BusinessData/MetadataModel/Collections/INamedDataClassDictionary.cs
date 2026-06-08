using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface INamedDataClassDictionary : IReadOnlyNamedDictionary<IDataClass>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IDataClass>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IDataClass>>, IEnumerable<KeyValuePair<string, IDataClass>>, IEnumerable
{
}
