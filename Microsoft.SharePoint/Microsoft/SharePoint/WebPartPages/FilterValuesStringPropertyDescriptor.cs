using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FF5 RID: 12277
	internal class FilterValuesStringPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x0601DBD3 RID: 121811 RVA: 0x00A4716D File Offset: 0x00A4536D
		public FilterValuesStringPropertyDescriptor(ITransformableFilterValues provider)
			: base(provider.ParameterName, null)
		{
			this.provider = provider;
		}

		// Token: 0x170098EA RID: 39146
		// (get) Token: 0x0601DBD4 RID: 121812 RVA: 0x00A47183 File Offset: 0x00A45383
		public bool IsAllValue
		{
			get
			{
				if (this.values == null)
				{
					this.values = this.provider.ParameterValues;
				}
				return this.values == null || this.values.Count == 0;
			}
		}

		// Token: 0x0601DBD5 RID: 121813 RVA: 0x00A471B6 File Offset: 0x00A453B6
		public override bool CanResetValue(object component)
		{
			return false;
		}

		// Token: 0x0601DBD6 RID: 121814 RVA: 0x00A471B9 File Offset: 0x00A453B9
		public override PropertyDescriptorCollection GetChildProperties(object instance, Attribute[] filter)
		{
			return new PropertyDescriptorCollection(null);
		}

		// Token: 0x0601DBD7 RID: 121815 RVA: 0x00A471C1 File Offset: 0x00A453C1
		public override object GetValue(object component)
		{
			if (this.values == null)
			{
				this.values = this.provider.ParameterValues;
			}
			if (this.values != null && this.values.Count != 0)
			{
				return this.values[0];
			}
			return null;
		}

		// Token: 0x0601DBD8 RID: 121816 RVA: 0x00A471FF File Offset: 0x00A453FF
		public override void ResetValue(object component)
		{
		}

		// Token: 0x0601DBD9 RID: 121817 RVA: 0x00A47201 File Offset: 0x00A45401
		public override void SetValue(object component, object value)
		{
		}

		// Token: 0x0601DBDA RID: 121818 RVA: 0x00A47203 File Offset: 0x00A45403
		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}

		// Token: 0x170098EB RID: 39147
		// (get) Token: 0x0601DBDB RID: 121819 RVA: 0x00A47206 File Offset: 0x00A45406
		public override Type ComponentType
		{
			get
			{
				return this.provider.GetType();
			}
		}

		// Token: 0x170098EC RID: 39148
		// (get) Token: 0x0601DBDC RID: 121820 RVA: 0x00A47213 File Offset: 0x00A45413
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170098ED RID: 39149
		// (get) Token: 0x0601DBDD RID: 121821 RVA: 0x00A47216 File Offset: 0x00A45416
		public override Type PropertyType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x04018EC3 RID: 102083
		private ITransformableFilterValues provider;

		// Token: 0x04018EC4 RID: 102084
		private ReadOnlyCollection<string> values;
	}
}
