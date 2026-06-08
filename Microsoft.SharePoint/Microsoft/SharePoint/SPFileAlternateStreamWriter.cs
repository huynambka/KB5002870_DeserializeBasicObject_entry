using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint
{
	// Token: 0x0200144B RID: 5195
	// (Invoke) Token: 0x0600D17E RID: 53630
	internal delegate void SPFileAlternateStreamWriter(uint streamIndex, Stream data, Dictionary<object, object> propChanges, string contentTag);
}
