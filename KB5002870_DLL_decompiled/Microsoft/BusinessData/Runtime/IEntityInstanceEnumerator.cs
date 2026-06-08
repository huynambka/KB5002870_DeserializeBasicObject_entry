using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.BusinessData.Runtime;

public interface IEntityInstanceEnumerator : IEnumerator<IEntityInstance>, IDisposable, IEnumerator, ICloseable
{
	ISharedEntityState SharedEntityState { get; }
}
