using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200085A RID: 2138
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPDiagnosticsArea : SPDiagnosticsItem
	{
		// Token: 0x060057B4 RID: 22452 RVA: 0x002A41D2 File Offset: 0x002A23D2
		public SPDiagnosticsArea(string name, IEnumerable<SPDiagnosticsCategory> categories)
			: this(name, 0U, 0U, false, categories)
		{
		}

		// Token: 0x060057B5 RID: 22453 RVA: 0x002A41DF File Offset: 0x002A23DF
		public SPDiagnosticsArea(string name, uint messageId, uint areaId, bool hidden, IEnumerable<SPDiagnosticsCategory> categories)
			: this(name, null, messageId, areaId, hidden, categories)
		{
		}

		// Token: 0x060057B6 RID: 22454 RVA: 0x002A41EF File Offset: 0x002A23EF
		public SPDiagnosticsArea(string name, string localizedName, uint messageId, uint areaId, bool hidden, IEnumerable<SPDiagnosticsCategory> categories)
			: base(name, localizedName, messageId, areaId, hidden)
		{
			this.m_categoriesSource = categories;
		}

		// Token: 0x17001875 RID: 6261
		// (get) Token: 0x060057B7 RID: 22455 RVA: 0x002A4208 File Offset: 0x002A2408
		public SPDiagnosticsCollection<SPDiagnosticsCategory> Categories
		{
			get
			{
				if (this.m_categories == null)
				{
					SPDiagnosticsCollection<SPDiagnosticsCategory> spdiagnosticsCollection = new SPDiagnosticsCollection<SPDiagnosticsCategory>(this.m_categoriesSource);
					uint num = 1U;
					foreach (SPDiagnosticsCategory spdiagnosticsCategory in spdiagnosticsCollection)
					{
						spdiagnosticsCategory.Area = this;
						if (spdiagnosticsCategory.Id == 0U)
						{
							spdiagnosticsCategory.Id = num | base.Id;
							num += 1U;
						}
					}
					if (this.m_diagnosticsService != null)
					{
						this.m_diagnosticsService.GetLocalizedNames<SPDiagnosticsCategory>(spdiagnosticsCollection);
						this.m_diagnosticsService.GetCategoryThrottles(spdiagnosticsCollection);
					}
					this.m_categories = spdiagnosticsCollection;
				}
				return this.m_categories;
			}
		}

		// Token: 0x17001876 RID: 6262
		// (get) Token: 0x060057B8 RID: 22456 RVA: 0x002A42B8 File Offset: 0x002A24B8
		// (set) Token: 0x060057B9 RID: 22457 RVA: 0x002A42C0 File Offset: 0x002A24C0
		public SPDiagnosticsServiceBase DiagnosticsService
		{
			get
			{
				return this.m_diagnosticsService;
			}
			internal set
			{
				this.m_diagnosticsService = value;
			}
		}

		// Token: 0x04003564 RID: 13668
		private IEnumerable<SPDiagnosticsCategory> m_categoriesSource;

		// Token: 0x04003565 RID: 13669
		private SPDiagnosticsCollection<SPDiagnosticsCategory> m_categories;

		// Token: 0x04003566 RID: 13670
		private SPDiagnosticsServiceBase m_diagnosticsService;
	}
}
