using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F28 RID: 12072
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebPartTransformerCollection : CollectionBase
	{
		// Token: 0x170096DF RID: 38623
		// (get) Token: 0x0601D32C RID: 119596 RVA: 0x009FC966 File Offset: 0x009FAB66
		public bool IsReadOnly
		{
			get
			{
				return this._readOnly;
			}
		}

		// Token: 0x170096E0 RID: 38624
		public WebPartTransformer this[int index]
		{
			get
			{
				return (WebPartTransformer)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x0601D32F RID: 119599 RVA: 0x009FC990 File Offset: 0x009FAB90
		public int Add(WebPartTransformer transformer)
		{
			return base.List.Add(transformer);
		}

		// Token: 0x0601D330 RID: 119600 RVA: 0x009FC99E File Offset: 0x009FAB9E
		private void CheckReadOnly()
		{
			if (this._readOnly)
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartTransformerCollection_ReadOnly"));
			}
		}

		// Token: 0x0601D331 RID: 119601 RVA: 0x009FC9B8 File Offset: 0x009FABB8
		public bool Contains(WebPartTransformer transformer)
		{
			return base.List.Contains(transformer);
		}

		// Token: 0x0601D332 RID: 119602 RVA: 0x009FC9C6 File Offset: 0x009FABC6
		public void CopyTo(WebPartTransformer[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0601D333 RID: 119603 RVA: 0x009FC9D5 File Offset: 0x009FABD5
		public int IndexOf(WebPartTransformer transformer)
		{
			return base.List.IndexOf(transformer);
		}

		// Token: 0x0601D334 RID: 119604 RVA: 0x009FC9E3 File Offset: 0x009FABE3
		public void Insert(int index, WebPartTransformer transformer)
		{
			base.List.Insert(index, transformer);
		}

		// Token: 0x0601D335 RID: 119605 RVA: 0x009FC9F2 File Offset: 0x009FABF2
		protected override void OnClear()
		{
			this.CheckReadOnly();
			base.OnClear();
		}

		// Token: 0x0601D336 RID: 119606 RVA: 0x009FCA00 File Offset: 0x009FAC00
		protected override void OnInsert(int index, object value)
		{
			this.CheckReadOnly();
			if (base.List.Count > 0)
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartTransformerCollection_NotEmpty"));
			}
			base.OnInsert(index, value);
		}

		// Token: 0x0601D337 RID: 119607 RVA: 0x009FCA2E File Offset: 0x009FAC2E
		protected override void OnRemove(int index, object value)
		{
			this.CheckReadOnly();
			base.OnRemove(index, value);
		}

		// Token: 0x0601D338 RID: 119608 RVA: 0x009FCA3E File Offset: 0x009FAC3E
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.CheckReadOnly();
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x0601D339 RID: 119609 RVA: 0x009FCA50 File Offset: 0x009FAC50
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", WebPartPageResource.GetString("Collection_CantAddNull"));
			}
			if (!(value is WebPartTransformer))
			{
				throw new ArgumentException(WebPartPageResource.GetString("Collection_InvalidType", new object[] { "WebPartTransformer" }), "value");
			}
		}

		// Token: 0x0601D33A RID: 119610 RVA: 0x009FCAA9 File Offset: 0x009FACA9
		public void Remove(WebPartTransformer transformer)
		{
			base.List.Remove(transformer);
		}

		// Token: 0x0601D33B RID: 119611 RVA: 0x009FCAB7 File Offset: 0x009FACB7
		internal void SetReadOnly()
		{
			this._readOnly = true;
		}

		// Token: 0x0401881C RID: 100380
		private bool _readOnly;
	}
}
