using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002391 RID: 9105
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class PersistedObjectContextSelector<T> : ContextSelector<T> where T : SPPersistedObject
	{
		// Token: 0x0601650A RID: 91402 RVA: 0x0088A794 File Offset: 0x00888994
		protected override T GetItem()
		{
			T t2;
			try
			{
				if (!string.IsNullOrEmpty(base.CurrentId))
				{
					Guid guid = new Guid(base.CurrentId);
					SPPersistedObject @object = SPFarm.Local.GetObject(guid);
					T t = @object as T;
					t2 = t;
				}
				else
				{
					t2 = default(T);
				}
			}
			catch
			{
				t2 = default(T);
			}
			return t2;
		}

		// Token: 0x17006A9B RID: 27291
		// (get) Token: 0x0601650B RID: 91403 RVA: 0x0088A804 File Offset: 0x00888A04
		public override string CurrentName
		{
			get
			{
				if (base.CurrentItem != null)
				{
					T currentItem = base.CurrentItem;
					return currentItem.DisplayName;
				}
				return string.Empty;
			}
		}

		// Token: 0x17006A9C RID: 27292
		// (get) Token: 0x0601650C RID: 91404 RVA: 0x0088A840 File Offset: 0x00888A40
		protected override string TypeName
		{
			get
			{
				if (base.CurrentItem != null)
				{
					T currentItem = base.CurrentItem;
					return currentItem.TypeName;
				}
				return base.TypeName;
			}
		}
	}
}
