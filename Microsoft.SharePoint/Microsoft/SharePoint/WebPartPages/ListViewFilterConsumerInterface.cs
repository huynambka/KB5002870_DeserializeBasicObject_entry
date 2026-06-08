using System;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E6E RID: 11886
	internal class ListViewFilterConsumerInterface : ListPartInterfaceBase, IFilterConsumer
	{
		// Token: 0x17009518 RID: 38168
		// (get) Token: 0x0601CBCA RID: 117706 RVA: 0x009CD59D File Offset: 0x009CB79D
		public bool GotFilter
		{
			get
			{
				return this.gotFilter;
			}
		}

		// Token: 0x140000BB RID: 187
		// (add) Token: 0x0601CBCB RID: 117707 RVA: 0x009CD5A8 File Offset: 0x009CB7A8
		// (remove) Token: 0x0601CBCC RID: 117708 RVA: 0x009CD5E0 File Offset: 0x009CB7E0
		public event FilterConsumerInitEventHandler FilterConsumerInit;

		// Token: 0x0601CBCD RID: 117709 RVA: 0x009CD615 File Offset: 0x009CB815
		public void SetFilter(object sender, SetFilterEventArgs setFilterArgs)
		{
			this.gotFilter = true;
			((ListViewWebPart)this.myParentWebPart).ConnectionFilterString = setFilterArgs.FilterExpression;
		}

		// Token: 0x0601CBCE RID: 117710 RVA: 0x009CD634 File Offset: 0x009CB834
		public void ClearFilter(object sender, EventArgs e)
		{
			this.gotFilter = true;
			((ListViewWebPart)this.myParentWebPart).ConnectionFilterString = string.Empty;
		}

		// Token: 0x0601CBCF RID: 117711 RVA: 0x009CD652 File Offset: 0x009CB852
		public void NoFilter(object sender, EventArgs e)
		{
			this.gotFilter = true;
			((ListViewWebPart)this.myParentWebPart).ConnectionFilterString = string.Empty;
		}

		// Token: 0x0601CBD0 RID: 117712 RVA: 0x009CD670 File Offset: 0x009CB870
		public ListViewFilterConsumerInterface(WebPart parentWebPart)
		{
			if (parentWebPart != null)
			{
				this.myParentWebPart = parentWebPart;
				base.InterfaceName = "ListViewFilterConsumer_WPQ_";
				base.InterfaceType = "IFilterConsumer";
				base.InterfaceParameter = "FILTERCONNECT";
				base.MenuName = WebPartPageResource.GetString("FilterConsumerMenuName");
				base.Description = WebPartPageResource.GetString("FilterConsumerDescription");
				this.maxConnections = 1;
			}
		}

		// Token: 0x17009519 RID: 38169
		// (get) Token: 0x0601CBD1 RID: 117713 RVA: 0x009CD6D8 File Offset: 0x009CB8D8
		private FilterConsumerInitEventArgs InitArgs
		{
			get
			{
				if (this.filterConsumerInitArgs != null)
				{
					return this.filterConsumerInitArgs;
				}
				int num = this.viewFieldsCache.Count;
				int num2 = 0;
				foreach (object obj in this.viewFieldsCache)
				{
					string text = (string)obj;
					SPField field = this.list.Fields.GetField(text);
					if (this.CannotFilterOnField(field) || ListPartInterfaceBase.FieldShouldBeHidden(text))
					{
						num--;
					}
				}
				if (num > 0)
				{
					this.filterConsumerInitArgs = new FilterConsumerInitEventArgs();
					this.filterConsumerInitArgs.FieldList = new string[num];
					this.filterConsumerInitArgs.FieldDisplayList = new string[num];
					foreach (object obj2 in this.viewFieldsCache)
					{
						string text2 = (string)obj2;
						SPField field2 = this.list.Fields.GetField(text2);
						if (!this.CannotFilterOnField(field2) && !ListPartInterfaceBase.FieldShouldBeHidden(text2))
						{
							this.filterConsumerInitArgs.FieldList[num2] = field2.InternalName;
							this.filterConsumerInitArgs.FieldDisplayList[num2] = field2.Title;
							num2++;
						}
					}
				}
				return this.filterConsumerInitArgs;
			}
		}

		// Token: 0x0601CBD2 RID: 117714 RVA: 0x009CD84C File Offset: 0x009CBA4C
		public override InitEventArgs GetInitEventArgs()
		{
			return this.InitArgs;
		}

		// Token: 0x0601CBD3 RID: 117715 RVA: 0x009CD854 File Offset: 0x009CBA54
		public override void FireInitIfAppropriate()
		{
			if (base.ConnectionCount > 0)
			{
				this.FilterConsumerInit(this, this.InitArgs);
			}
		}

		// Token: 0x0601CBD4 RID: 117716 RVA: 0x009CD874 File Offset: 0x009CBA74
		private bool CannotFilterOnField(SPField field)
		{
			return field is SPFieldUrl || field is SPFieldMultiLineText || field is SPFieldMultiColumn || !field.Filterable;
		}

		// Token: 0x04017F85 RID: 98181
		internal const string ListViewConsumerName = "ListViewFilterConsumer_WPQ_";

		// Token: 0x04017F86 RID: 98182
		private bool gotFilter;

		// Token: 0x04017F88 RID: 98184
		private FilterConsumerInitEventArgs filterConsumerInitArgs;
	}
}
