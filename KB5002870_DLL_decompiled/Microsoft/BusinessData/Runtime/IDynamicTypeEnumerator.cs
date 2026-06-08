using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.BusinessData.Runtime;

public interface IDynamicTypeEnumerator : IEnumerator<DynamicType>, IDisposable, IEnumerator
{
}
