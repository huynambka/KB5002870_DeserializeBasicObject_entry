using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health
{
	// Token: 0x02000AD8 RID: 2776
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPHealthAnalysisRule
	{
		// Token: 0x170021F2 RID: 8690
		// (get) Token: 0x06007518 RID: 29976 RVA: 0x0035F0C3 File Offset: 0x0035D2C3
		// (set) Token: 0x06007519 RID: 29977 RVA: 0x0035F0CB File Offset: 0x0035D2CB
		internal string ExceptionText { get; set; }

		// Token: 0x170021F3 RID: 8691
		// (get) Token: 0x0600751A RID: 29978
		public abstract string Summary { get; }

		// Token: 0x170021F4 RID: 8692
		// (get) Token: 0x0600751B RID: 29979
		public abstract string Explanation { get; }

		// Token: 0x170021F5 RID: 8693
		// (get) Token: 0x0600751C RID: 29980
		public abstract string Remedy { get; }

		// Token: 0x170021F6 RID: 8694
		// (get) Token: 0x0600751D RID: 29981
		public abstract SPHealthCheckErrorLevel ErrorLevel { get; }

		// Token: 0x170021F7 RID: 8695
		// (get) Token: 0x0600751E RID: 29982
		public abstract SPHealthCategory Category { get; }

		// Token: 0x170021F8 RID: 8696
		// (get) Token: 0x0600751F RID: 29983 RVA: 0x0035F0D4 File Offset: 0x0035D2D4
		// (set) Token: 0x06007520 RID: 29984 RVA: 0x0035F0DC File Offset: 0x0035D2DC
		public virtual string CustomCategory { get; set; }

		// Token: 0x170021F9 RID: 8697
		// (get) Token: 0x06007521 RID: 29985 RVA: 0x0035F0E5 File Offset: 0x0035D2E5
		public virtual SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170021FA RID: 8698
		// (get) Token: 0x06007522 RID: 29986 RVA: 0x0035F0E8 File Offset: 0x0035D2E8
		public virtual Version Version
		{
			get
			{
				return new Version(1, 0);
			}
		}

		// Token: 0x170021FB RID: 8699
		// (get) Token: 0x06007523 RID: 29987 RVA: 0x0035F0F1 File Offset: 0x0035D2F1
		public virtual long KnowledgeBaseArticleId
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170021FC RID: 8700
		// (get) Token: 0x06007524 RID: 29988 RVA: 0x0035F0F5 File Offset: 0x0035D2F5
		public virtual bool Enabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06007525 RID: 29989
		public abstract SPHealthCheckStatus Check();
	}
}
