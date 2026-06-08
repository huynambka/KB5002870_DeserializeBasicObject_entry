using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008D0 RID: 2256
	internal interface ISPFileSystemEnumerator : IEnumerator<SPFileSystemEnumerator.SPFileSlimToProcess>, IDisposable, IEnumerator
	{
		// Token: 0x06005D83 RID: 23939
		void SerializeStateTo(XElement parentNode);
	}
}
