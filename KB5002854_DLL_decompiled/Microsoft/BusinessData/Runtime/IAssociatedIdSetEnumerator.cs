using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public interface IAssociatedIdSetEnumerator : IEnumerator<IAssociatedIdSet>, IDisposable, IEnumerator
{
	IAssociation Association { get; }
}
