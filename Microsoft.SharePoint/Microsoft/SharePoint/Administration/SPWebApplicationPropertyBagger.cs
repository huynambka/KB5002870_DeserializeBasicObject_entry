using System;
using System.Collections.Specialized;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000786 RID: 1926
	internal class SPWebApplicationPropertyBagger
	{
		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x06004B17 RID: 19223 RVA: 0x0024AC0C File Offset: 0x00248E0C
		public SPPropertyBag PropertyBag
		{
			get
			{
				return this.m_Bag;
			}
		}

		// Token: 0x06004B18 RID: 19224 RVA: 0x0024AC14 File Offset: 0x00248E14
		public SPWebApplicationPropertyBagger(SPWebApplication app)
		{
			this.m_Application = app;
			this.m_Bag = new SPPropertyBag(new SPPropertyBag.GetProperties(this.GetProperties), new SPPropertyBag.UpdateProperties(this.UpdateProperties));
		}

		// Token: 0x06004B19 RID: 19225 RVA: 0x0024AC48 File Offset: 0x00248E48
		private StringDictionary GetProperties()
		{
			StringDictionary virtualServerProperties = SPBackwardCompatibilityPropertyMapper.GetVirtualServerProperties(this.m_Application);
			this.m_OriginalProperties = new StringDictionary();
			foreach (object obj in virtualServerProperties.Keys)
			{
				string text = (string)obj;
				this.m_OriginalProperties[text] = virtualServerProperties[text];
			}
			return virtualServerProperties;
		}

		// Token: 0x06004B1A RID: 19226 RVA: 0x0024ACC8 File Offset: 0x00248EC8
		protected virtual void UpdateProperties(StringDictionary data)
		{
			SPBackwardCompatibilityPropertyMapper.UpdateVirtualServerProperties(this.m_Application, data);
			foreach (object obj in data.Keys)
			{
				string text = (string)obj;
				if (this.m_OriginalProperties.ContainsKey(text))
				{
					this.m_OriginalProperties.Remove(text);
				}
			}
			bool flag = false;
			foreach (object obj2 in this.m_OriginalProperties.Keys)
			{
				string text2 = (string)obj2;
				if (this.m_Application.Properties.ContainsKey(text2))
				{
					this.m_Application.Properties.Remove(text2);
					flag = true;
				}
			}
			if (flag)
			{
				this.m_Application.Update();
			}
		}

		// Token: 0x04002E78 RID: 11896
		protected SPWebApplication m_Application;

		// Token: 0x04002E79 RID: 11897
		private SPPropertyBag m_Bag;

		// Token: 0x04002E7A RID: 11898
		private StringDictionary m_OriginalProperties;
	}
}
