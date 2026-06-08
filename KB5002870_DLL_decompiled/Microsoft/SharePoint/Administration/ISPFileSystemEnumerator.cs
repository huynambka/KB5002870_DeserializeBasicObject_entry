using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Administration;

internal interface ISPFileSystemEnumerator : IEnumerator<SPFileSystemEnumerator.SPFileSlimToProcess>, IDisposable, IEnumerator
{
	void SerializeStateTo(XElement parentNode);
}
