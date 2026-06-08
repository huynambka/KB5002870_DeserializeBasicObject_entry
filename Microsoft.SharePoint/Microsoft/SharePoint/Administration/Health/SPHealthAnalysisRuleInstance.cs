using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health
{
	// Token: 0x02000ADB RID: 2779
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPHealthAnalysisRuleInstance
	{
		// Token: 0x17002201 RID: 8705
		// (get) Token: 0x06007532 RID: 30002 RVA: 0x0035F15B File Offset: 0x0035D35B
		public Guid ID
		{
			get
			{
				return this.ruleListItem.UniqueId;
			}
		}

		// Token: 0x17002202 RID: 8706
		// (get) Token: 0x06007533 RID: 30003 RVA: 0x0035F168 File Offset: 0x0035D368
		public string Name
		{
			get
			{
				return SPHealthAnalysisRuleInstance.GetFriendlyName(this.ruleListItem["HealthRuleType"].ToString());
			}
		}

		// Token: 0x17002203 RID: 8707
		// (get) Token: 0x06007534 RID: 30004 RVA: 0x0035F184 File Offset: 0x0035D384
		// (set) Token: 0x06007535 RID: 30005 RVA: 0x0035F18C File Offset: 0x0035D38C
		public bool Enabled
		{
			get
			{
				return this.isEnabled;
			}
			set
			{
				this.isEnabled = value;
			}
		}

		// Token: 0x17002204 RID: 8708
		// (get) Token: 0x06007536 RID: 30006 RVA: 0x0035F195 File Offset: 0x0035D395
		public string Category
		{
			get
			{
				return this.ruleListItem["HealthReportCategory"].ToString();
			}
		}

		// Token: 0x17002205 RID: 8709
		// (get) Token: 0x06007537 RID: 30007 RVA: 0x0035F1AC File Offset: 0x0035D3AC
		public string Summary
		{
			get
			{
				return this.ruleListItem["Title"].ToString();
			}
		}

		// Token: 0x06007538 RID: 30008 RVA: 0x0035F1C3 File Offset: 0x0035D3C3
		internal SPHealthAnalysisRuleInstance()
		{
		}

		// Token: 0x06007539 RID: 30009 RVA: 0x0035F1CC File Offset: 0x0035D3CC
		public static List<SPHealthAnalysisRuleInstance> Lookup(string name)
		{
			List<SPHealthAnalysisRuleInstance> list = new List<SPHealthAnalysisRuleInstance>();
			foreach (object obj in SPHealthRulesList.Local.Items)
			{
				SPListItem splistItem = (SPListItem)obj;
				Type type = Type.GetType(splistItem["HealthRuleType"].ToString());
				if (type.Name.Equals(name))
				{
					list.Add(SPHealthAnalysisRuleInstance.GetInstanceByListItem(splistItem));
				}
			}
			return list;
		}

		// Token: 0x0600753A RID: 30010 RVA: 0x0035F25C File Offset: 0x0035D45C
		public static SPHealthAnalysisRuleInstance Lookup(Guid id)
		{
			SPListItem splistItem = null;
			try
			{
				splistItem = SPHealthRulesList.Local.GetItemByUniqueId(id);
			}
			catch (ArgumentException)
			{
				return null;
			}
			return SPHealthAnalysisRuleInstance.GetInstanceByListItem(splistItem);
		}

		// Token: 0x0600753B RID: 30011 RVA: 0x0035F298 File Offset: 0x0035D498
		public void Update()
		{
			this.ruleListItem["HealthRuleCheckEnabled"] = this.Enabled;
			this.ruleListItem.Update();
		}

		// Token: 0x0600753C RID: 30012 RVA: 0x0035F2C0 File Offset: 0x0035D4C0
		internal static SPHealthAnalysisRuleInstance GetInstanceByListItem(SPListItem rule)
		{
			return new SPHealthAnalysisRuleInstance
			{
				ruleListItem = rule,
				isEnabled = bool.Parse(rule["HealthRuleCheckEnabled"].ToString())
			};
		}

		// Token: 0x0600753D RID: 30013 RVA: 0x0035F2F6 File Offset: 0x0035D4F6
		private static string GetFriendlyName(string ruleAssemblyQualifiedName)
		{
			return Type.GetType(ruleAssemblyQualifiedName).Name;
		}

		// Token: 0x040043AF RID: 17327
		private const string HealthRuleCheckEnabledFieldName = "HealthRuleCheckEnabled";

		// Token: 0x040043B0 RID: 17328
		private const string HealthRuleTypeFieldName = "HealthRuleType";

		// Token: 0x040043B1 RID: 17329
		private const string HealthRuleCategoryFieldName = "HealthReportCategory";

		// Token: 0x040043B2 RID: 17330
		private const string HealthRuleTitleFieldName = "Title";

		// Token: 0x040043B3 RID: 17331
		private SPListItem ruleListItem;

		// Token: 0x040043B4 RID: 17332
		private bool isEnabled;
	}
}
