using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AF4 RID: 2804
	[Guid("425A0057-FA12-45BF-8145-65FFBAF66831")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public abstract class SPRequestManagementRule
	{
		// Token: 0x17002328 RID: 9000
		// (get) Token: 0x060078B4 RID: 30900 RVA: 0x0037E6FA File Offset: 0x0037C8FA
		// (set) Token: 0x060078B5 RID: 30901 RVA: 0x0037E702 File Offset: 0x0037C902
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17002329 RID: 9001
		// (get) Token: 0x060078B6 RID: 30902 RVA: 0x0037E70B File Offset: 0x0037C90B
		// (set) Token: 0x060078B7 RID: 30903 RVA: 0x0037E726 File Offset: 0x0037C926
		public IEnumerable<SPRequestManagementRuleCriteria> Criteria
		{
			get
			{
				if (this.m_Criteria == null)
				{
					this.m_Criteria = new List<SPRequestManagementRuleCriteria>();
				}
				return this.m_Criteria;
			}
			set
			{
				this.m_Criteria = new List<SPRequestManagementRuleCriteria>(value);
			}
		}

		// Token: 0x1700232A RID: 9002
		// (get) Token: 0x060078B8 RID: 30904 RVA: 0x0037E734 File Offset: 0x0037C934
		// (set) Token: 0x060078B9 RID: 30905 RVA: 0x0037E73C File Offset: 0x0037C93C
		public int ExecutionGroup
		{
			get
			{
				return this.m_ExecutionGroup;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_ExecutionGroup = value;
			}
		}

		// Token: 0x1700232B RID: 9003
		// (get) Token: 0x060078BA RID: 30906 RVA: 0x0037E754 File Offset: 0x0037C954
		// (set) Token: 0x060078BB RID: 30907 RVA: 0x0037E75C File Offset: 0x0037C95C
		public DateTime Expiration
		{
			get
			{
				return this.m_Expiration;
			}
			set
			{
				this.m_Expiration = value;
			}
		}

		// Token: 0x1700232C RID: 9004
		// (get) Token: 0x060078BC RID: 30908 RVA: 0x0037E765 File Offset: 0x0037C965
		// (set) Token: 0x060078BD RID: 30909 RVA: 0x0037E76D File Offset: 0x0037C96D
		internal Guid ParentId
		{
			get
			{
				return this.m_ParentId;
			}
			set
			{
				this.m_ParentId = value;
			}
		}

		// Token: 0x1700232D RID: 9005
		// (get) Token: 0x060078BE RID: 30910 RVA: 0x0037E778 File Offset: 0x0037C978
		internal bool RequiresAuthentication
		{
			get
			{
				if (this.m_RequiresAuthentication == null)
				{
					foreach (SPRequestManagementRuleCriteria sprequestManagementRuleCriteria in this.m_Criteria)
					{
						if (sprequestManagementRuleCriteria.PropertyType == SPRequestManagementRulePropertyType.AppId || sprequestManagementRuleCriteria.PropertyType == SPRequestManagementRulePropertyType.AppTitle)
						{
							this.m_RequiresAuthentication = new bool?(true);
							break;
						}
					}
					if (this.m_RequiresAuthentication == null)
					{
						this.m_RequiresAuthentication = new bool?(false);
					}
					ULS.SendTraceTag(25262038U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Throttling rule {0} requiresauthentication= {1}", new object[]
					{
						this.Name,
						this.m_RequiresAuthentication.Value
					});
				}
				return this.m_RequiresAuthentication.Value;
			}
		}

		// Token: 0x060078BF RID: 30911 RVA: 0x0037E854 File Offset: 0x0037CA54
		protected SPRequestManagementRule()
		{
		}

		// Token: 0x060078C0 RID: 30912 RVA: 0x0037E873 File Offset: 0x0037CA73
		protected SPRequestManagementRule(string displayName)
		{
			this.m_Name = displayName;
		}

		// Token: 0x060078C1 RID: 30913 RVA: 0x0037E89C File Offset: 0x0037CA9C
		internal virtual bool EvaluateRule(HttpRequest request)
		{
			bool flag = true;
			try
			{
				if (!SPKillSwitch.IsActivated(SPRequestManagementRule.AppNameThrottling, "11/2/2017", "AppNameThrottling") && this.RequiresAuthentication && !SPAppRequestContext.IsInitialized)
				{
					flag = false;
				}
				else if (this.Expiration < DateTime.Now)
				{
					flag = false;
				}
				else
				{
					foreach (SPRequestManagementRuleCriteria sprequestManagementRuleCriteria in this.Criteria)
					{
						if (!sprequestManagementRuleCriteria.EvaluateAgainstRequest(request))
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					ULS.SendTraceTag(104642U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Rule '{0}' matched request", new object[] { this.Name });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25014407U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Couldn't evaluate throttling rule {0} {1}", new object[] { this.Name, ex.Message });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060078C2 RID: 30914 RVA: 0x0037E9A8 File Offset: 0x0037CBA8
		internal static string GetRuleName(string input)
		{
			return input.ToUpperInvariant();
		}

		// Token: 0x04004493 RID: 17555
		private string m_Name;

		// Token: 0x04004494 RID: 17556
		private List<SPRequestManagementRuleCriteria> m_Criteria;

		// Token: 0x04004495 RID: 17557
		private int m_ExecutionGroup;

		// Token: 0x04004496 RID: 17558
		private DateTime m_Expiration = DateTime.MaxValue;

		// Token: 0x04004497 RID: 17559
		private Guid m_ParentId;

		// Token: 0x04004498 RID: 17560
		private bool? m_RequiresAuthentication = null;

		// Token: 0x04004499 RID: 17561
		internal static Guid AppNameThrottling = new Guid("C88052B0-487E-4979-A4A8-9227C08C7A22");
	}
}
