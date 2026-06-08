using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface INamespacedDataClassDictionaryDictionary : IReadOnlyNamedDictionary<INamedDataClassDictionary>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, INamedDataClassDictionary>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, INamedDataClassDictionary>>, IEnumerable<KeyValuePair<string, INamedDataClassDictionary>>, IEnumerable<IDataClass>, IEnumerable
{
	new IEnumerator<IDataClass> GetEnumerator();
}
