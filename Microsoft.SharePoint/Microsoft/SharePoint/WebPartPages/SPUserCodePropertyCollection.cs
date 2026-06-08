using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F3C RID: 12092
	[Editor(typeof(CollectionEditor), typeof(UITypeEditor))]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class SPUserCodePropertyCollection : CollectionBase
	{
		// Token: 0x0601D551 RID: 120145 RVA: 0x00A0D174 File Offset: 0x00A0B374
		internal SPUserCodePropertyCollection()
		{
		}

		// Token: 0x0601D552 RID: 120146 RVA: 0x00A0D17C File Offset: 0x00A0B37C
		public void CopyTo(SPUserCodeProperty[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			base.List.CopyTo(array, index);
		}

		// Token: 0x0601D553 RID: 120147 RVA: 0x00A0D199 File Offset: 0x00A0B399
		public int IndexOf(SPUserCodeProperty userCodeProperty)
		{
			if (userCodeProperty == null)
			{
				throw new ArgumentNullException("userCodeProperty");
			}
			return base.List.IndexOf(userCodeProperty);
		}

		// Token: 0x0601D554 RID: 120148 RVA: 0x00A0D1B5 File Offset: 0x00A0B3B5
		public void Add(SPUserCodeProperty userCodeProperty)
		{
			if (userCodeProperty == null)
			{
				throw new ArgumentNullException("userCodeProperty");
			}
			if (string.IsNullOrEmpty(userCodeProperty.Name))
			{
				throw new ArgumentException("userCodeProperty");
			}
			userCodeProperty.ClearValidationFlag();
			base.List.Add(userCodeProperty);
		}

		// Token: 0x1700976B RID: 38763
		public SPUserCodeProperty this[int index]
		{
			get
			{
				return base.List[index] as SPUserCodeProperty;
			}
			set
			{
				if (value != null)
				{
					value.ClearValidationFlag();
				}
				base.List[index] = value;
			}
		}

		// Token: 0x1700976C RID: 38764
		public SPUserCodeProperty this[string propertyName]
		{
			get
			{
				int num = this.FindPropertyIndexByName(propertyName);
				if (num < 0)
				{
					return null;
				}
				return this[num];
			}
		}

		// Token: 0x1700976D RID: 38765
		// (get) Token: 0x0601D558 RID: 120152 RVA: 0x00A0D23E File Offset: 0x00A0B43E
		public bool IsReadonly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601D559 RID: 120153 RVA: 0x00A0D241 File Offset: 0x00A0B441
		public void Insert(int index, SPUserCodeProperty userCodeProperty)
		{
			if (userCodeProperty == null)
			{
				throw new ArgumentNullException("userCodeProperty");
			}
			userCodeProperty.ClearValidationFlag();
			base.List.Insert(index, userCodeProperty);
		}

		// Token: 0x0601D55A RID: 120154 RVA: 0x00A0D264 File Offset: 0x00A0B464
		public void Remove(SPUserCodeProperty userCodeProperty)
		{
			if (userCodeProperty == null)
			{
				throw new ArgumentNullException("userCodeProperty");
			}
			base.List.Remove(userCodeProperty);
		}

		// Token: 0x0601D55B RID: 120155 RVA: 0x00A0D280 File Offset: 0x00A0B480
		public bool Contains(SPUserCodeProperty userCodeProperty)
		{
			if (userCodeProperty == null)
			{
				throw new ArgumentNullException("userCodeProperty");
			}
			return base.List.Contains(userCodeProperty);
		}

		// Token: 0x0601D55C RID: 120156 RVA: 0x00A0D29C File Offset: 0x00A0B49C
		internal void AddOrUpdateInternal(SPUserCodeProperty userCodeProperty)
		{
			int num = this.FindPropertyIndexByName(userCodeProperty.Name);
			if (num >= 0)
			{
				base.InnerList[num] = userCodeProperty;
				return;
			}
			base.InnerList.Add(userCodeProperty);
		}

		// Token: 0x0601D55D RID: 120157 RVA: 0x00A0D2D8 File Offset: 0x00A0B4D8
		internal void ApplyPropertyMetaDataFromCollection(SPUserCodePropertyCollection metaDataCollection)
		{
			bool flag = false;
			foreach (object obj in base.InnerList)
			{
				SPUserCodeProperty spuserCodeProperty = (SPUserCodeProperty)obj;
				if (!spuserCodeProperty.Validated)
				{
					SPUserCodeProperty spuserCodeProperty2 = metaDataCollection[spuserCodeProperty.Name];
					if (spuserCodeProperty2 != null && spuserCodeProperty2.Validated)
					{
						spuserCodeProperty.SetPropertyMetaData(spuserCodeProperty2);
					}
					else
					{
						flag = true;
					}
				}
			}
			this.m_hasUnVerifiedProperties = flag;
		}

		// Token: 0x1700976E RID: 38766
		// (get) Token: 0x0601D55E RID: 120158 RVA: 0x00A0D364 File Offset: 0x00A0B564
		internal bool HasUnVerifiedProperties
		{
			get
			{
				return this.m_hasUnVerifiedProperties;
			}
		}

		// Token: 0x0601D55F RID: 120159 RVA: 0x00A0D36C File Offset: 0x00A0B56C
		private int FindPropertyIndexByName(string propertyName)
		{
			int count = base.List.Count;
			for (int i = 0; i < count; i++)
			{
				SPUserCodeProperty spuserCodeProperty = base.List[i] as SPUserCodeProperty;
				if (string.Compare(spuserCodeProperty.Name, propertyName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0601D560 RID: 120160 RVA: 0x00A0D3B5 File Offset: 0x00A0B5B5
		protected override void OnClear()
		{
			this.m_hasUnVerifiedProperties = false;
			base.OnClear();
		}

		// Token: 0x0601D561 RID: 120161 RVA: 0x00A0D3C4 File Offset: 0x00A0B5C4
		protected override void OnInsert(int index, object value)
		{
			this.m_hasUnVerifiedProperties = true;
			base.OnInsert(index, value);
		}

		// Token: 0x0601D562 RID: 120162 RVA: 0x00A0D3D5 File Offset: 0x00A0B5D5
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.m_hasUnVerifiedProperties = true;
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x04018933 RID: 100659
		private bool m_hasUnVerifiedProperties;
	}
}
