using System;
using System.ComponentModel;

namespace Microsoft.SharePoint
{
	// Token: 0x02002F1A RID: 12058
	internal class SPPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x0601D282 RID: 119426 RVA: 0x009F9E38 File Offset: 0x009F8038
		internal SPPropertyDescriptor(PropertyDescriptor prop, string displayName)
			: base(prop.Name, null)
		{
			this.m_prop = prop;
			if (displayName != null && displayName.Length > 0)
			{
				this.m_displayName = displayName;
				return;
			}
			this.m_displayName = prop.Name;
		}

		// Token: 0x0601D283 RID: 119427 RVA: 0x009F9E6E File Offset: 0x009F806E
		internal SPPropertyDescriptor(PropertyDescriptor prop, string displayName, bool? isFieldLookup)
			: this(prop, displayName)
		{
			this.m_isLookupField = isFieldLookup;
		}

		// Token: 0x170096A8 RID: 38568
		// (get) Token: 0x0601D284 RID: 119428 RVA: 0x009F9E7F File Offset: 0x009F807F
		// (set) Token: 0x0601D285 RID: 119429 RVA: 0x009F9E87 File Offset: 0x009F8087
		public bool? IsLookupField
		{
			get
			{
				return this.m_isLookupField;
			}
			set
			{
				this.m_isLookupField = value;
			}
		}

		// Token: 0x170096A9 RID: 38569
		// (get) Token: 0x0601D286 RID: 119430 RVA: 0x009F9E90 File Offset: 0x009F8090
		public override string DisplayName
		{
			get
			{
				return this.m_displayName;
			}
		}

		// Token: 0x170096AA RID: 38570
		// (get) Token: 0x0601D287 RID: 119431 RVA: 0x009F9E98 File Offset: 0x009F8098
		public override AttributeCollection Attributes
		{
			get
			{
				return this.m_prop.Attributes;
			}
		}

		// Token: 0x170096AB RID: 38571
		// (get) Token: 0x0601D288 RID: 119432 RVA: 0x009F9EA5 File Offset: 0x009F80A5
		public override Type ComponentType
		{
			get
			{
				return this.m_prop.ComponentType;
			}
		}

		// Token: 0x170096AC RID: 38572
		// (get) Token: 0x0601D289 RID: 119433 RVA: 0x009F9EB2 File Offset: 0x009F80B2
		public override Type PropertyType
		{
			get
			{
				return this.m_prop.PropertyType;
			}
		}

		// Token: 0x170096AD RID: 38573
		// (get) Token: 0x0601D28A RID: 119434 RVA: 0x009F9EBF File Offset: 0x009F80BF
		public override bool IsReadOnly
		{
			get
			{
				return this.m_prop.IsReadOnly;
			}
		}

		// Token: 0x0601D28B RID: 119435 RVA: 0x009F9ECC File Offset: 0x009F80CC
		public override bool Equals(object other)
		{
			return this.m_prop.Equals(other);
		}

		// Token: 0x0601D28C RID: 119436 RVA: 0x009F9EDA File Offset: 0x009F80DA
		public override int GetHashCode()
		{
			return this.m_prop.GetHashCode();
		}

		// Token: 0x0601D28D RID: 119437 RVA: 0x009F9EE7 File Offset: 0x009F80E7
		public override bool CanResetValue(object component)
		{
			return this.m_prop.CanResetValue(component);
		}

		// Token: 0x0601D28E RID: 119438 RVA: 0x009F9EF5 File Offset: 0x009F80F5
		public override object GetValue(object component)
		{
			return this.m_prop.GetValue(component);
		}

		// Token: 0x0601D28F RID: 119439 RVA: 0x009F9F03 File Offset: 0x009F8103
		public override void ResetValue(object component)
		{
			this.m_prop.ResetValue(component);
		}

		// Token: 0x0601D290 RID: 119440 RVA: 0x009F9F11 File Offset: 0x009F8111
		public override void SetValue(object component, object value)
		{
			this.m_prop.SetValue(component, value);
		}

		// Token: 0x0601D291 RID: 119441 RVA: 0x009F9F20 File Offset: 0x009F8120
		public override bool ShouldSerializeValue(object component)
		{
			return this.m_prop.ShouldSerializeValue(component);
		}

		// Token: 0x170096AE RID: 38574
		// (get) Token: 0x0601D292 RID: 119442 RVA: 0x009F9F2E File Offset: 0x009F812E
		public override bool IsBrowsable
		{
			get
			{
				return this.m_prop.IsBrowsable;
			}
		}

		// Token: 0x040187CD RID: 100301
		private PropertyDescriptor m_prop;

		// Token: 0x040187CE RID: 100302
		private string m_displayName;

		// Token: 0x040187CF RID: 100303
		private bool? m_isLookupField;
	}
}
