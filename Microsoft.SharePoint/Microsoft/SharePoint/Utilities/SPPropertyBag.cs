using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200209E RID: 8350
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPPropertyBag : StringDictionary
	{
		// Token: 0x06014879 RID: 84089 RVA: 0x007F3680 File Offset: 0x007F1880
		internal SPPropertyBag(SPPropertyBag.GetProperties getProperties, SPPropertyBag.UpdateProperties updateProperties)
		{
			this.m_GetProperties = getProperties;
			this.m_UpdateProperties = updateProperties;
			StringDictionary stringDictionary = this.m_GetProperties();
			IDictionaryEnumerator dictionaryEnumerator = (IDictionaryEnumerator)stringDictionary.GetEnumerator();
			while (dictionaryEnumerator.MoveNext())
			{
				base.Add(dictionaryEnumerator.Key.ToString(), dictionaryEnumerator.Value.ToString());
			}
		}

		// Token: 0x0601487A RID: 84090 RVA: 0x007F36DF File Offset: 0x007F18DF
		public void Update()
		{
			this.m_UpdateProperties(this);
		}

		// Token: 0x0400D68E RID: 54926
		private SPPropertyBag.GetProperties m_GetProperties;

		// Token: 0x0400D68F RID: 54927
		private SPPropertyBag.UpdateProperties m_UpdateProperties;

		// Token: 0x0200209F RID: 8351
		// (Invoke) Token: 0x0601487C RID: 84092
		internal delegate StringDictionary GetProperties();

		// Token: 0x020020A0 RID: 8352
		// (Invoke) Token: 0x06014880 RID: 84096
		internal delegate void UpdateProperties(StringDictionary data);
	}
}
