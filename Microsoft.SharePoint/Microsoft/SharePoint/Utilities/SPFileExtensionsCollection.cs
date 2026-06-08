using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002054 RID: 8276
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class SPFileExtensionsCollection : Collection<string>
	{
		// Token: 0x170061B0 RID: 25008
		// (get) Token: 0x060145C6 RID: 83398 RVA: 0x007E065B File Offset: 0x007DE85B
		internal bool ReadOnly
		{
			get
			{
				return this.m_WriteRequireFarmAdmin && SPFarm.Local != null && !SPFarm.Local.CurrentUserIsAdministrator();
			}
		}

		// Token: 0x060145C7 RID: 83399 RVA: 0x007E0681 File Offset: 0x007DE881
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public SPFileExtensionsCollection()
		{
			this.m_HashCache = new HashSet<string>();
		}

		// Token: 0x060145C8 RID: 83400 RVA: 0x007E0694 File Offset: 0x007DE894
		internal SPFileExtensionsCollection(IList<string> fileExtensions, bool writeRequireFarmAdmin)
			: base(fileExtensions)
		{
			this.m_WriteRequireFarmAdmin = writeRequireFarmAdmin;
			this.m_HashCache = new HashSet<string>();
			foreach (string text in fileExtensions)
			{
				this.m_HashCache.Add(text);
			}
		}

		// Token: 0x060145C9 RID: 83401 RVA: 0x007E06FC File Offset: 0x007DE8FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void ClearItems()
		{
			if (this.ReadOnly)
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			base.ClearItems();
			this.m_HashCache.Clear();
		}

		// Token: 0x060145CA RID: 83402 RVA: 0x007E0730 File Offset: 0x007DE930
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void InsertItem(int index, string item)
		{
			if (this.ReadOnly)
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			string text = this.ValidateInput(item);
			base.InsertItem(index, text);
			this.m_HashCache.Add(text);
		}

		// Token: 0x060145CB RID: 83403 RVA: 0x007E0778 File Offset: 0x007DE978
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RemoveItem(int index)
		{
			if (this.ReadOnly)
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			string text = base[index];
			base.RemoveItem(index);
			this.m_HashCache.Remove(text);
		}

		// Token: 0x060145CC RID: 83404 RVA: 0x007E07C0 File Offset: 0x007DE9C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void SetItem(int index, string item)
		{
			if (this.ReadOnly)
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			string text = this.ValidateInput(item);
			string text2 = base[index];
			base.SetItem(index, text);
			this.m_HashCache.Remove(text2);
			this.m_HashCache.Add(text);
		}

		// Token: 0x060145CD RID: 83405 RVA: 0x007E081D File Offset: 0x007DEA1D
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public bool ContainExtension(string extension)
		{
			return this.m_HashCache.Contains(SPFileExtensionUtil.NormalizeFileType(extension));
		}

		// Token: 0x060145CE RID: 83406 RVA: 0x007E0830 File Offset: 0x007DEA30
		private string ValidateInput(string item)
		{
			if (string.IsNullOrEmpty(item))
			{
				throw new ArgumentException("extension cannot be null or empty");
			}
			string text = SPFileExtensionUtil.NormalizeFileType(item);
			SPFileExtensionUtil.ValidateInputExtension(text);
			if (this.m_HashCache.Contains(text))
			{
				throw new ArgumentException("Item Already Exists");
			}
			if (base.Count >= 1024)
			{
				throw new ArgumentException(SPResource.GetString("BlockedTypeTooMany", new object[] { 1024 }));
			}
			return text;
		}

		// Token: 0x0400D51B RID: 54555
		private bool m_WriteRequireFarmAdmin;

		// Token: 0x0400D51C RID: 54556
		private HashSet<string> m_HashCache;
	}
}
