using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001319 RID: 4889
	internal class SPFeatureFieldElementDefinitionCollection
	{
		// Token: 0x0600C2E0 RID: 49888 RVA: 0x004ED4C6 File Offset: 0x004EB6C6
		public SPFeatureFieldElementDefinitionCollection(SPFeaturePropertyCollection props)
		{
			this.props = props;
			this.elements = new List<SPFieldElement>();
			this.dictId = new Hashtable();
			this.htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, true));
		}

		// Token: 0x04007267 RID: 29287
		public SPFeaturePropertyCollection props;

		// Token: 0x04007268 RID: 29288
		public List<SPFieldElement> elements;

		// Token: 0x04007269 RID: 29289
		public Hashtable dictId;

		// Token: 0x0400726A RID: 29290
		public Hashtable htName;
	}
}
