using System;
using System.Collections.Generic;
using Microsoft.SharePoint.WebTemplateExtensions.Actions;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Model
{
	// Token: 0x02003905 RID: 14597
	internal class ScriptAction
	{
		// Token: 0x0401B27E RID: 111230
		public string verb;

		// Token: 0x0401B27F RID: 111231
		public IScriptActionHandler actionHandler;

		// Token: 0x0401B280 RID: 111232
		public ICollection<string> stages;

		// Token: 0x0401B281 RID: 111233
		public IDictionary<string, JToken> additionalData;
	}
}
