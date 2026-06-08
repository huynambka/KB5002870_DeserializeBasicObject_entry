using System;
using System.Collections.Specialized;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000785 RID: 1925
	internal class SPClusterPropertyBagger
	{
		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x06004B13 RID: 19219 RVA: 0x0024AA50 File Offset: 0x00248C50
		public SPPropertyBag PropertyBag
		{
			get
			{
				return this.m_Bag;
			}
		}

		// Token: 0x06004B14 RID: 19220 RVA: 0x0024AA58 File Offset: 0x00248C58
		public SPClusterPropertyBagger(SPAdministrationWebApplication app)
		{
			this.m_Application = app;
			this.m_Bag = new SPPropertyBag(new SPPropertyBag.GetProperties(this.GetProperties), new SPPropertyBag.UpdateProperties(this.UpdateProperties));
		}

		// Token: 0x06004B15 RID: 19221 RVA: 0x0024AA8C File Offset: 0x00248C8C
		private StringDictionary GetProperties()
		{
			StringDictionary clusterProperties = SPBackwardCompatibilityPropertyMapper.GetClusterProperties(this.m_Application);
			this.m_OriginalProperties = new StringDictionary();
			foreach (object obj in clusterProperties.Keys)
			{
				string text = (string)obj;
				this.m_OriginalProperties[text] = clusterProperties[text];
			}
			return clusterProperties;
		}

		// Token: 0x06004B16 RID: 19222 RVA: 0x0024AB0C File Offset: 0x00248D0C
		protected virtual void UpdateProperties(StringDictionary data)
		{
			SPBackwardCompatibilityPropertyMapper.UpdateClusterProperties(this.m_Application, data);
			foreach (object obj in data.Keys)
			{
				string text = (string)obj;
				if (this.m_OriginalProperties.ContainsKey(text))
				{
					this.m_OriginalProperties.Remove(text);
				}
			}
			bool flag = false;
			SPFarm farm = this.m_Application.Farm;
			foreach (object obj2 in this.m_OriginalProperties.Keys)
			{
				string text2 = (string)obj2;
				if (farm.Properties.ContainsKey(text2))
				{
					farm.Properties.Remove(text2);
					flag = true;
				}
			}
			if (flag)
			{
				farm.Update();
			}
		}

		// Token: 0x04002E75 RID: 11893
		protected SPAdministrationWebApplication m_Application;

		// Token: 0x04002E76 RID: 11894
		private SPPropertyBag m_Bag;

		// Token: 0x04002E77 RID: 11895
		private StringDictionary m_OriginalProperties;
	}
}
