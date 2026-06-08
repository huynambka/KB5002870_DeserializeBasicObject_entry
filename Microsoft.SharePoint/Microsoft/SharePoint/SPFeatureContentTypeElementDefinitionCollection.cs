using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001318 RID: 4888
	internal class SPFeatureContentTypeElementDefinitionCollection
	{
		// Token: 0x0600C2DF RID: 49887 RVA: 0x004ED48B File Offset: 0x004EB68B
		public SPFeatureContentTypeElementDefinitionCollection(SPFeaturePropertyCollection props)
		{
			this.props = props;
			this.elements = new List<SPContentTypeElement>();
			this.dictId = new Hashtable();
			this.htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, true));
		}

		// Token: 0x04007263 RID: 29283
		public SPFeaturePropertyCollection props;

		// Token: 0x04007264 RID: 29284
		public List<SPContentTypeElement> elements;

		// Token: 0x04007265 RID: 29285
		public Hashtable dictId;

		// Token: 0x04007266 RID: 29286
		public Hashtable htName;
	}
}
