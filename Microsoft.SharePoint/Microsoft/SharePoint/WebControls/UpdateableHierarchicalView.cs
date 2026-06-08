using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200302E RID: 12334
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class UpdateableHierarchicalView : HierarchicalDataSourceView, IDisposable
	{
		// Token: 0x1700999E RID: 39326
		// (get) Token: 0x0601DDF7 RID: 122359 RVA: 0x00A50DC1 File Offset: 0x00A4EFC1
		protected EventHandlerList Events
		{
			get
			{
				if (this._events == null)
				{
					this._events = new EventHandlerList();
				}
				return this._events;
			}
		}

		// Token: 0x140000D7 RID: 215
		// (add) Token: 0x0601DDF8 RID: 122360 RVA: 0x00A50DDC File Offset: 0x00A4EFDC
		// (remove) Token: 0x0601DDF9 RID: 122361 RVA: 0x00A50DEF File Offset: 0x00A4EFEF
		public event EventHandler UpdateableHierarchicalViewChanged
		{
			add
			{
				this.Events.AddHandler(UpdateableHierarchicalView.EventUpdateableHierarchicalViewChanged, value);
			}
			remove
			{
				this.Events.RemoveHandler(UpdateableHierarchicalView.EventUpdateableHierarchicalViewChanged, value);
			}
		}

		// Token: 0x0601DDFA RID: 122362 RVA: 0x00A50E04 File Offset: 0x00A4F004
		protected virtual void OnUpdateableHierarchicalViewChanged(EventArgs e)
		{
			EventHandler eventHandler = this.Events[UpdateableHierarchicalView.EventUpdateableHierarchicalViewChanged] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0601DDFB RID: 122363
		public abstract void Delete(IOrderedDictionary values, XmlNamespaceManager manager);

		// Token: 0x0601DDFC RID: 122364
		public abstract void Insert(IOrderedDictionary values, XmlNamespaceManager manager);

		// Token: 0x0601DDFD RID: 122365
		public abstract void Update(IOrderedDictionary values, XmlNamespaceManager manager);

		// Token: 0x0601DDFE RID: 122366 RVA: 0x00A50E32 File Offset: 0x00A4F032
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			if (this._events != null)
			{
				this._events.Dispose();
			}
		}

		// Token: 0x04019011 RID: 102417
		private static readonly object EventUpdateableHierarchicalViewChanged = new object();

		// Token: 0x04019012 RID: 102418
		private EventHandlerList _events;
	}
}
