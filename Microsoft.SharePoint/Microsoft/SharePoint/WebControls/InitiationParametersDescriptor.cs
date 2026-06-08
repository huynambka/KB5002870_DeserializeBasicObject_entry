using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023EA RID: 9194
	internal class InitiationParametersDescriptor : ICustomTypeDescriptor
	{
		// Token: 0x0601696C RID: 92524 RVA: 0x008A2B8C File Offset: 0x008A0D8C
		public InitiationParametersDescriptor()
		{
			this._names = new ArrayList();
			this._values = new ArrayList();
			this._types = new ArrayList();
		}

		// Token: 0x0601696D RID: 92525 RVA: 0x008A2BB5 File Offset: 0x008A0DB5
		public void Add(string name, string type, string startValue)
		{
			this._names.Add(name);
			this._types.Add(type);
			this._values.Add(startValue);
			this._nameValueDict = null;
		}

		// Token: 0x17006C50 RID: 27728
		// (get) Token: 0x0601696E RID: 92526 RVA: 0x008A2BE5 File Offset: 0x008A0DE5
		public ArrayList Values
		{
			get
			{
				return this._values;
			}
		}

		// Token: 0x17006C51 RID: 27729
		// (get) Token: 0x0601696F RID: 92527 RVA: 0x008A2BF0 File Offset: 0x008A0DF0
		private HybridDictionary NameValues
		{
			get
			{
				if (this._nameValueDict == null)
				{
					this._nameValueDict = new HybridDictionary(this._names.Count);
					for (int i = 0; i < this._names.Count; i++)
					{
						this._nameValueDict.Add(this._names[i], this._values[i]);
					}
				}
				return this._nameValueDict;
			}
		}

		// Token: 0x06016970 RID: 92528 RVA: 0x008A2C5A File Offset: 0x008A0E5A
		public string GetValue(string name)
		{
			return (string)this.NameValues[name];
		}

		// Token: 0x06016971 RID: 92529 RVA: 0x008A2C6D File Offset: 0x008A0E6D
		public bool Contains(string name)
		{
			return this.NameValues.Contains(name);
		}

		// Token: 0x06016972 RID: 92530 RVA: 0x008A2C7B File Offset: 0x008A0E7B
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return AttributeCollection.Empty;
		}

		// Token: 0x06016973 RID: 92531 RVA: 0x008A2C82 File Offset: 0x008A0E82
		string ICustomTypeDescriptor.GetClassName()
		{
			return base.GetType().Name;
		}

		// Token: 0x06016974 RID: 92532 RVA: 0x008A2C8F File Offset: 0x008A0E8F
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x06016975 RID: 92533 RVA: 0x008A2C92 File Offset: 0x008A0E92
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x06016976 RID: 92534 RVA: 0x008A2C95 File Offset: 0x008A0E95
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x06016977 RID: 92535 RVA: 0x008A2C98 File Offset: 0x008A0E98
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x06016978 RID: 92536 RVA: 0x008A2C9B File Offset: 0x008A0E9B
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x06016979 RID: 92537 RVA: 0x008A2C9E File Offset: 0x008A0E9E
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return null;
		}

		// Token: 0x0601697A RID: 92538 RVA: 0x008A2CA1 File Offset: 0x008A0EA1
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return null;
		}

		// Token: 0x0601697B RID: 92539 RVA: 0x008A2CA4 File Offset: 0x008A0EA4
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x0601697C RID: 92540 RVA: 0x008A2CB0 File Offset: 0x008A0EB0
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			List<PropertyDescriptor> list = new List<PropertyDescriptor>();
			for (int i = 0; i < this._names.Count; i++)
			{
				list.Add(new WorkflowDataSourcePropertyDescriptor((string)this._names[i], i));
			}
			return new PropertyDescriptorCollection(list.ToArray());
		}

		// Token: 0x0601697D RID: 92541 RVA: 0x008A2D01 File Offset: 0x008A0F01
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			if (pd is WorkflowDataSourcePropertyDescriptor)
			{
				return this;
			}
			return null;
		}

		// Token: 0x0400E6DB RID: 59099
		private ArrayList _names;

		// Token: 0x0400E6DC RID: 59100
		private ArrayList _values;

		// Token: 0x0400E6DD RID: 59101
		private ArrayList _types;

		// Token: 0x0400E6DE RID: 59102
		private HybridDictionary _nameValueDict;
	}
}
