using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin;

public interface IFormCollection : IReadableStringCollection, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
{
}
