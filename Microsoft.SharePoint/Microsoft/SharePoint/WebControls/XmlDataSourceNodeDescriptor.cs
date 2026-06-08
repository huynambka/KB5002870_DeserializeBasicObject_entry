using System;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003035 RID: 12341
	internal sealed class XmlDataSourceNodeDescriptor : ICustomTypeDescriptor, IXPathNavigable
	{
		// Token: 0x170099A7 RID: 39335
		// (get) Token: 0x0601DE32 RID: 122418 RVA: 0x00A51794 File Offset: 0x00A4F994
		public XmlNode Node
		{
			get
			{
				return this._node;
			}
		}

		// Token: 0x0601DE33 RID: 122419 RVA: 0x00A5179C File Offset: 0x00A4F99C
		public XmlDataSourceNodeDescriptor(XmlNode node, PropertyDescriptorCollection propDescs)
		{
			this._node = node;
			this._propDescs = propDescs;
		}

		// Token: 0x0601DE34 RID: 122420 RVA: 0x00A517B2 File Offset: 0x00A4F9B2
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return AttributeCollection.Empty;
		}

		// Token: 0x0601DE35 RID: 122421 RVA: 0x00A517B9 File Offset: 0x00A4F9B9
		string ICustomTypeDescriptor.GetClassName()
		{
			return base.GetType().Name;
		}

		// Token: 0x0601DE36 RID: 122422 RVA: 0x00A517C6 File Offset: 0x00A4F9C6
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x0601DE37 RID: 122423 RVA: 0x00A517C9 File Offset: 0x00A4F9C9
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x0601DE38 RID: 122424 RVA: 0x00A517CC File Offset: 0x00A4F9CC
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x0601DE39 RID: 122425 RVA: 0x00A517CF File Offset: 0x00A4F9CF
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x0601DE3A RID: 122426 RVA: 0x00A517D2 File Offset: 0x00A4F9D2
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x0601DE3B RID: 122427 RVA: 0x00A517D5 File Offset: 0x00A4F9D5
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return null;
		}

		// Token: 0x0601DE3C RID: 122428 RVA: 0x00A517D8 File Offset: 0x00A4F9D8
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attrs)
		{
			return null;
		}

		// Token: 0x0601DE3D RID: 122429 RVA: 0x00A517DB File Offset: 0x00A4F9DB
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x0601DE3E RID: 122430 RVA: 0x00A517E4 File Offset: 0x00A4F9E4
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attrFilter)
		{
			return this._propDescs;
		}

		// Token: 0x0601DE3F RID: 122431 RVA: 0x00A517EC File Offset: 0x00A4F9EC
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			if (pd is XmlDataSourcePropertyDescriptor)
			{
				return this;
			}
			return null;
		}

		// Token: 0x0601DE40 RID: 122432 RVA: 0x00A517F9 File Offset: 0x00A4F9F9
		XPathNavigator IXPathNavigable.CreateNavigator()
		{
			return this._node.CreateNavigator();
		}

		// Token: 0x0401901E RID: 102430
		private XmlNode _node;

		// Token: 0x0401901F RID: 102431
		private PropertyDescriptorCollection _propDescs;
	}
}
