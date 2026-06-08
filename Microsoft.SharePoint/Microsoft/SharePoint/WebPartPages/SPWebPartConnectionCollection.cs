using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EF2 RID: 12018
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPWebPartConnectionCollection : CollectionBase
	{
		// Token: 0x0601D156 RID: 119126 RVA: 0x009F6AFF File Offset: 0x009F4CFF
		public SPWebPartConnectionCollection()
		{
		}

		// Token: 0x0601D157 RID: 119127 RVA: 0x009F6B07 File Offset: 0x009F4D07
		internal SPWebPartConnectionCollection(SPWebPartManager spwpm)
		{
			this._manager = spwpm;
		}

		// Token: 0x1700964A RID: 38474
		// (get) Token: 0x0601D158 RID: 119128 RVA: 0x009F6B16 File Offset: 0x009F4D16
		// (set) Token: 0x0601D159 RID: 119129 RVA: 0x009F6B1E File Offset: 0x009F4D1E
		public bool IsReadOnly
		{
			get
			{
				return this._readOnly;
			}
			internal set
			{
				this._readOnly = value;
			}
		}

		// Token: 0x1700964B RID: 38475
		public SPWebPartConnection this[int index]
		{
			get
			{
				return (SPWebPartConnection)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x1700964C RID: 38476
		public SPWebPartConnection this[string id]
		{
			get
			{
				foreach (object obj in base.List)
				{
					SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
					if (string.Equals(spwebPartConnection.ID, id, StringComparison.InvariantCultureIgnoreCase))
					{
						return spwebPartConnection;
					}
				}
				return null;
			}
		}

		// Token: 0x0601D15D RID: 119133 RVA: 0x009F6BB4 File Offset: 0x009F4DB4
		public int Add(SPWebPartConnection value)
		{
			return base.List.Add(value);
		}

		// Token: 0x0601D15E RID: 119134 RVA: 0x009F6BC4 File Offset: 0x009F4DC4
		private void CheckReadOnly()
		{
			if (this._readOnly)
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartManager_SPWebPartConnectionsReadOnly", new object[] { this._readOnlyExceptionMessageKey }));
			}
		}

		// Token: 0x0601D15F RID: 119135 RVA: 0x009F6BFA File Offset: 0x009F4DFA
		public bool Contains(SPWebPartConnection value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x0601D160 RID: 119136 RVA: 0x009F6C08 File Offset: 0x009F4E08
		internal bool ContainsProvider(WebPart provider)
		{
			foreach (object obj in base.List)
			{
				SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
				if (spwebPartConnection.Provider == provider)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601D161 RID: 119137 RVA: 0x009F6C6C File Offset: 0x009F4E6C
		public void CopyTo(SPWebPartConnection[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0601D162 RID: 119138 RVA: 0x009F6C7B File Offset: 0x009F4E7B
		public int IndexOf(SPWebPartConnection value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x0601D163 RID: 119139 RVA: 0x009F6C89 File Offset: 0x009F4E89
		public void Insert(int index, SPWebPartConnection value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x0601D164 RID: 119140 RVA: 0x009F6C98 File Offset: 0x009F4E98
		protected override void OnClear()
		{
			this.CheckReadOnly();
			base.OnClear();
		}

		// Token: 0x0601D165 RID: 119141 RVA: 0x009F6CA6 File Offset: 0x009F4EA6
		protected override void OnInsert(int index, object value)
		{
			this.CheckReadOnly();
			((SPWebPartConnection)value).SetWebPartManager(this._manager);
			base.OnInsert(index, value);
		}

		// Token: 0x0601D166 RID: 119142 RVA: 0x009F6CC7 File Offset: 0x009F4EC7
		protected override void OnRemove(int index, object value)
		{
			this.CheckReadOnly();
			base.OnRemove(index, value);
		}

		// Token: 0x0601D167 RID: 119143 RVA: 0x009F6CD7 File Offset: 0x009F4ED7
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.CheckReadOnly();
			((SPWebPartConnection)oldValue).SetWebPartManager(null);
			((SPWebPartConnection)newValue).SetWebPartManager(this._manager);
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x0601D168 RID: 119144 RVA: 0x009F6D08 File Offset: 0x009F4F08
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", WebPartPageResource.GetString("Collection_CantAddNull"));
			}
			if (!(value is SPWebPartConnection))
			{
				throw new ArgumentException(WebPartPageResource.GetString("Collection_InvalidType", new object[] { "SPWebPartConnection" }), "value");
			}
		}

		// Token: 0x0601D169 RID: 119145 RVA: 0x009F6D61 File Offset: 0x009F4F61
		public void Remove(SPWebPartConnection value)
		{
			base.List.Remove(value);
		}

		// Token: 0x0601D16A RID: 119146 RVA: 0x009F6D6F File Offset: 0x009F4F6F
		internal void SetReadOnlyExceptionKey(string exceptionMessageKey)
		{
			this._readOnlyExceptionMessageKey = exceptionMessageKey;
			this._readOnly = true;
		}

		// Token: 0x0601D16B RID: 119147 RVA: 0x009F6D80 File Offset: 0x009F4F80
		internal void SetWebPartManager(SPWebPartManager manager)
		{
			this._manager = manager;
			foreach (object obj in this)
			{
				SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
				this._manager.SPWebPartConnections.Add(spwebPartConnection);
			}
		}

		// Token: 0x0401875B RID: 100187
		private bool _readOnly;

		// Token: 0x0401875C RID: 100188
		private string _readOnlyExceptionMessageKey;

		// Token: 0x0401875D RID: 100189
		private SPWebPartManager _manager;
	}
}
