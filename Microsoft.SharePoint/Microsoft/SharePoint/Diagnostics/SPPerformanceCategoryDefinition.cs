using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019CC RID: 6604
	[Guid("8E8A42A7-A4F4-475b-83B6-DBF2611C5A76")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPPerformanceCategoryDefinition : SPAutoSerializingObject
	{
		// Token: 0x17005287 RID: 21127
		// (get) Token: 0x06010A4D RID: 68173 RVA: 0x00663487 File Offset: 0x00661687
		// (set) Token: 0x06010A4E RID: 68174 RVA: 0x0066348F File Offset: 0x0066168F
		public string CategoryName
		{
			get
			{
				return this.m_CategoryName;
			}
			set
			{
				this.m_CategoryName = value;
			}
		}

		// Token: 0x17005288 RID: 21128
		// (get) Token: 0x06010A4F RID: 68175 RVA: 0x00663498 File Offset: 0x00661698
		public IList<string> CounterNames
		{
			get
			{
				return this.m_CounterNames;
			}
		}

		// Token: 0x17005289 RID: 21129
		// (get) Token: 0x06010A50 RID: 68176 RVA: 0x006634A0 File Offset: 0x006616A0
		public string LocalizedCategoryName
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_CategoryName) || PdhLocalizationNameHelper.IsSystemUseEnglishName())
				{
					return this.m_CategoryName;
				}
				string text = PdhLocalizationNameHelper.EnglishNameToLocalizationName(this.m_CategoryName);
				if (text != null)
				{
					return text;
				}
				return this.m_CategoryName;
			}
		}

		// Token: 0x1700528A RID: 21130
		// (get) Token: 0x06010A51 RID: 68177 RVA: 0x006634DF File Offset: 0x006616DF
		// (set) Token: 0x06010A52 RID: 68178 RVA: 0x006634E7 File Offset: 0x006616E7
		public string ProviderName
		{
			get
			{
				return this.m_ProviderName;
			}
			set
			{
				this.m_ProviderName = value;
			}
		}

		// Token: 0x1700528B RID: 21131
		// (get) Token: 0x06010A53 RID: 68179
		public abstract IList<string> InstanceNames { get; }

		// Token: 0x06010A54 RID: 68180 RVA: 0x006634F0 File Offset: 0x006616F0
		public SPPerformanceCategoryDefinition()
		{
		}

		// Token: 0x06010A55 RID: 68181 RVA: 0x006634F8 File Offset: 0x006616F8
		protected SPPerformanceCategoryDefinition(string categoryName, IList<string> counterNames)
		{
			this.m_CategoryName = categoryName;
			this.m_CounterNames = new List<string>();
			this.m_CounterNames.AddRange(counterNames);
		}

		// Token: 0x06010A56 RID: 68182 RVA: 0x0066351E File Offset: 0x0066171E
		public virtual bool ShouldMonitorInstance(string instanceName)
		{
			return true;
		}

		// Token: 0x06010A57 RID: 68183 RVA: 0x00663521 File Offset: 0x00661721
		public virtual void AddInstance(string instanceName)
		{
		}

		// Token: 0x06010A58 RID: 68184
		public abstract void RemoveInstance(string instanceName);

		// Token: 0x06010A59 RID: 68185 RVA: 0x00663524 File Offset: 0x00661724
		public bool ContainsCounter(string counter)
		{
			if (this.m_CounterNames == null || string.IsNullOrEmpty(counter))
			{
				return false;
			}
			bool flag = false;
			foreach (string text in this.m_CounterNames)
			{
				if (counter.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x06010A5A RID: 68186 RVA: 0x00663594 File Offset: 0x00661794
		public virtual void AddCounter(string counterName)
		{
			if (this.m_CounterNames == null)
			{
				this.m_CounterNames = new List<string>();
			}
			if (!this.CounterNames.Contains(counterName))
			{
				this.CounterNames.Add(counterName);
			}
		}

		// Token: 0x06010A5B RID: 68187 RVA: 0x006635C4 File Offset: 0x006617C4
		public virtual void RemoveCounter(string counterName)
		{
			if (this.m_CounterNames == null || string.IsNullOrEmpty(counterName))
			{
				return;
			}
			List<string> list = new List<string>();
			foreach (string text in this.m_CounterNames)
			{
				if (!text.Equals(counterName, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(text);
				}
			}
			this.m_CounterNames = list;
		}

		// Token: 0x0400AA6C RID: 43628
		internal static string s_WebServiceCategory = "SharePoint Foundation";

		// Token: 0x0400AA6D RID: 43629
		internal static string[] s_WebServiceDefaultCounterNames = new string[] { "Global Heap Size", "Native Heap Count", "Process ID" };

		// Token: 0x0400AA6E RID: 43630
		[Persisted]
		private string m_CategoryName;

		// Token: 0x0400AA6F RID: 43631
		[Persisted]
		private List<string> m_CounterNames;

		// Token: 0x0400AA70 RID: 43632
		[Persisted]
		private string m_ProviderName;
	}
}
