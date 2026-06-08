using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;

namespace Microsoft.SharePoint.WebTemplateExtensions.Model
{
	// Token: 0x02003906 RID: 14598
	internal class SiteScript
	{
		// Token: 0x0401B282 RID: 111234
		public IReadOnlyList<ScriptAction> actions;

		// Token: 0x0401B283 RID: 111235
		public IDictionary<Guid, string> bindata;

		// Token: 0x0401B284 RID: 111236
		public SiteScriptMetadata metadata;

		// Token: 0x0401B285 RID: 111237
		public int version;
	}
}
