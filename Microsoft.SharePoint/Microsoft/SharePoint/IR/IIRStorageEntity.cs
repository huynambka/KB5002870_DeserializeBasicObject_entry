using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BCC RID: 7116
	internal interface IIRStorageEntity
	{
		// Token: 0x06011A2C RID: 72236
		IRStorageEntityBase InitFromDictionary(Dictionary<string, object> fieldValuesDict);

		// Token: 0x06011A2D RID: 72237
		Dictionary<string, object> GetAsDictionary();

		// Token: 0x06011A2E RID: 72238
		Guid GetUinqueId();
	}
}
