using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020015CB RID: 5579
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPScriptSafeCollection : SPBaseCollection, IEnumerable<string>, IEnumerable
	{
		// Token: 0x0600E3C1 RID: 58305 RVA: 0x00598853 File Offset: 0x00596A53
		internal SPScriptSafeCollection(SPSite site, ScriptSafeRecordTypes type)
		{
			this.m_site = site;
			this.m_type = type;
		}

		// Token: 0x1700458A RID: 17802
		public string this[int index]
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureValuesLoaded();
				return this.m_values[index];
			}
		}

		// Token: 0x1700458B RID: 17803
		// (get) Token: 0x0600E3C3 RID: 58307 RVA: 0x0059887D File Offset: 0x00596A7D
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureValuesLoaded();
				return this.m_values.Count;
			}
		}

		// Token: 0x0600E3C4 RID: 58308 RVA: 0x00598890 File Offset: 0x00596A90
		internal override object ItemAtIndex(int iIndex)
		{
			this.EnsureValuesLoaded();
			return this.m_values[iIndex];
		}

		// Token: 0x1700458C RID: 17804
		// (get) Token: 0x0600E3C5 RID: 58309 RVA: 0x005988A4 File Offset: 0x00596AA4
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600E3C6 RID: 58310 RVA: 0x005988A7 File Offset: 0x00596AA7
		internal override void Undirty()
		{
		}

		// Token: 0x0600E3C7 RID: 58311
		protected internal abstract string ValidateAndNormalizeValue(string item);

		// Token: 0x0600E3C8 RID: 58312 RVA: 0x005988C0 File Offset: 0x00596AC0
		protected internal void InternalAdd(string item)
		{
			if (string.IsNullOrEmpty(item))
			{
				throw new ArgumentNullException("item");
			}
			if (!this.m_site.RootWeb.CurrentUser.IsSiteAdmin || !this.m_site.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
			{
				throw new UnauthorizedAccessException();
			}
			item = this.ValidateAndNormalizeValue(item);
			if (item.IndexOf(";", StringComparison.OrdinalIgnoreCase) != -1)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidValue", new object[0]), "item");
			}
			this.EnsureValuesLoaded();
			if (this.m_values.Where<string>((string v) => v.Equals(item, StringComparison.Ordinal)).Any<string>())
			{
				return;
			}
			List<string> values = this.m_values;
			this.m_values = null;
			values.Add(item);
			ScriptSafeLoader.UpdateItems(this.m_site, values, this.m_type);
		}

		// Token: 0x0600E3C9 RID: 58313 RVA: 0x005989D8 File Offset: 0x00596BD8
		protected internal void InternalRemove(string item)
		{
			if (string.IsNullOrEmpty(item))
			{
				throw new ArgumentNullException("item");
			}
			if (!this.m_site.RootWeb.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			item = this.ValidateAndNormalizeValue(item);
			this.EnsureValuesLoaded();
			if (!this.m_values.Where<string>((string v) => v.Equals(item, StringComparison.Ordinal)).Any<string>())
			{
				return;
			}
			List<string> values = this.m_values;
			this.m_values = null;
			values.Remove(item);
			ScriptSafeLoader.UpdateItems(this.m_site, values, this.m_type);
		}

		// Token: 0x0600E3CA RID: 58314 RVA: 0x00598A8B File Offset: 0x00596C8B
		public void CopyTo(string[] array, int arrayIndex)
		{
			this.EnsureValuesLoaded();
			this.m_values.CopyTo(array, arrayIndex);
		}

		// Token: 0x1700458D RID: 17805
		// (get) Token: 0x0600E3CB RID: 58315 RVA: 0x00598AA0 File Offset: 0x00596CA0
		internal SPSite Site
		{
			get
			{
				return this.m_site;
			}
		}

		// Token: 0x0600E3CC RID: 58316 RVA: 0x00598AA8 File Offset: 0x00596CA8
		private void EnsureValuesLoaded()
		{
			if (this.m_values == null)
			{
				ULS.SendTraceTag(70922U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ScriptSafeCollection of type {0} for site {1} is being loaded", new object[] { this.m_type, this.m_site });
				this.m_values = ScriptSafeLoader.LoadValues(this.m_site, this.m_type);
			}
		}

		// Token: 0x0600E3CD RID: 58317 RVA: 0x00598B09 File Offset: 0x00596D09
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			return base.GetTypedEnumerator<string>();
		}

		// Token: 0x04008F56 RID: 36694
		protected readonly SPSite m_site;

		// Token: 0x04008F57 RID: 36695
		private readonly ScriptSafeRecordTypes m_type;

		// Token: 0x04008F58 RID: 36696
		private List<string> m_values;
	}
}
