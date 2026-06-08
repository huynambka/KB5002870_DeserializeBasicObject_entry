using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200152E RID: 5422
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPLimitedWebPartCollection : ReadOnlyCollectionBase
	{
		// Token: 0x0600DE08 RID: 56840 RVA: 0x0057573A File Offset: 0x0057393A
		internal SPLimitedWebPartCollection(SPLimitedWebPartManager limitedManager)
		{
			if (limitedManager == null)
			{
				throw new ArgumentNullException();
			}
			this.m_limitedManager = limitedManager;
		}

		// Token: 0x1700444C RID: 17484
		// (get) Token: 0x0600DE09 RID: 56841 RVA: 0x00575752 File Offset: 0x00573952
		internal SPLimitedWebPartManager LimitedWebPartManager
		{
			get
			{
				return this.m_limitedManager;
			}
		}

		// Token: 0x1700444D RID: 17485
		public WebPart this[int index]
		{
			get
			{
				return (WebPart)base.InnerList[index];
			}
		}

		// Token: 0x1700444E RID: 17486
		public WebPart this[string id]
		{
			get
			{
				foreach (object obj in base.InnerList)
				{
					WebPart webPart = (WebPart)obj;
					if (webPart != null)
					{
						if (string.Compare(webPart.ID, id, true, CultureInfo.InvariantCulture) == 0)
						{
							return webPart;
						}
						if (webPart is GenericWebPart)
						{
							Control childControl = ((GenericWebPart)webPart).ChildControl;
							if (childControl != null && string.Compare(childControl.ID, id, true, CultureInfo.InvariantCulture) == 0)
							{
								return webPart;
							}
						}
					}
				}
				return null;
			}
		}

		// Token: 0x1700444F RID: 17487
		public WebPart this[Guid storageKey]
		{
			get
			{
				WebPart webPart;
				if (!this.TryGetWebPart(storageKey, out webPart))
				{
					throw new ArgumentOutOfRangeException();
				}
				return webPart;
			}
		}

		// Token: 0x0600DE0D RID: 56845 RVA: 0x00575833 File Offset: 0x00573A33
		public bool Contains(WebPart value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x0600DE0E RID: 56846 RVA: 0x00575841 File Offset: 0x00573A41
		public int IndexOf(WebPart value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x0600DE0F RID: 56847 RVA: 0x0057584F File Offset: 0x00573A4F
		public void CopyTo(WebPart[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x0600DE10 RID: 56848 RVA: 0x00575860 File Offset: 0x00573A60
		internal int Add(WebPart webPart)
		{
			int num = base.InnerList.Add(webPart);
			WebPart webPart2 = webPart as WebPart;
			if (webPart2 != null)
			{
				webPart2.LimitedWebPartManager = this.m_limitedManager;
			}
			return num;
		}

		// Token: 0x0600DE11 RID: 56849 RVA: 0x00575894 File Offset: 0x00573A94
		internal void Remove(WebPart webPart)
		{
			base.InnerList.Remove(webPart);
			WebPart webPart2 = webPart as WebPart;
			if (webPart2 != null)
			{
				webPart2.LimitedWebPartManager = null;
			}
		}

		// Token: 0x0600DE12 RID: 56850 RVA: 0x005758C0 File Offset: 0x00573AC0
		internal void Clear()
		{
			foreach (object obj in base.InnerList)
			{
				WebPart webPart = (WebPart)obj;
				WebPart webPart2 = webPart as WebPart;
				if (webPart2 != null)
				{
					webPart2.LimitedWebPartManager = null;
				}
			}
			base.InnerList.Clear();
		}

		// Token: 0x0600DE13 RID: 56851 RVA: 0x00575930 File Offset: 0x00573B30
		internal bool TryGetWebPart(Guid storageKey, out WebPart webPart)
		{
			webPart = null;
			SPWebPartManager webPartManager = this.m_limitedManager.WebPartManager;
			foreach (object obj in base.InnerList)
			{
				WebPart webPart2 = (WebPart)obj;
				if (WSSProps.GetStorageKey(webPart2, webPartManager.AttachedProperties).Equals(storageKey))
				{
					webPart = webPart2;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04008BDE RID: 35806
		private SPLimitedWebPartManager m_limitedManager;
	}
}
