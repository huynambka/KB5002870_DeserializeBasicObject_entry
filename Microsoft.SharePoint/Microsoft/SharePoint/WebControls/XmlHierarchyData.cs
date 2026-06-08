using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003032 RID: 12338
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal sealed class XmlHierarchyData : IHierarchyData, ICustomTypeDescriptor
	{
		// Token: 0x0601DE0E RID: 122382 RVA: 0x00A51205 File Offset: 0x00A4F405
		internal XmlHierarchyData(XmlHierarchicalEnumerable parent, XmlNode item)
		{
			this._parent = parent;
			this._item = item;
		}

		// Token: 0x0601DE0F RID: 122383 RVA: 0x00A5121B File Offset: 0x00A4F41B
		private string CreateRecursivePath(XmlNode node)
		{
			if (node.ParentNode == null)
			{
				return string.Empty;
			}
			return this.CreateRecursivePath(node.ParentNode) + this.FindNodePosition(node);
		}

		// Token: 0x0601DE10 RID: 122384 RVA: 0x00A51244 File Offset: 0x00A4F444
		private string FindNodePosition(XmlNode node)
		{
			XmlNodeList childNodes = node.ParentNode.ChildNodes;
			int num = 0;
			for (int i = 0; i < childNodes.Count; i++)
			{
				if (childNodes[i].NodeType == XmlNodeType.Element)
				{
					num++;
				}
				if (childNodes[i] == node)
				{
					return "/*[position()=" + Convert.ToString(num, CultureInfo.InvariantCulture) + "]";
				}
			}
			throw new ArgumentException("SR.GetString(SR.XmlHierarchyData_CouldNotFindNode)");
		}

		// Token: 0x0601DE11 RID: 122385 RVA: 0x00A512B2 File Offset: 0x00A4F4B2
		public override string ToString()
		{
			return this._item.Name;
		}

		// Token: 0x1700999F RID: 39327
		// (get) Token: 0x0601DE12 RID: 122386 RVA: 0x00A512BF File Offset: 0x00A4F4BF
		bool IHierarchyData.HasChildren
		{
			get
			{
				return this._item.HasChildNodes;
			}
		}

		// Token: 0x170099A0 RID: 39328
		// (get) Token: 0x0601DE13 RID: 122387 RVA: 0x00A512CC File Offset: 0x00A4F4CC
		object IHierarchyData.Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x170099A1 RID: 39329
		// (get) Token: 0x0601DE14 RID: 122388 RVA: 0x00A512D4 File Offset: 0x00A4F4D4
		string IHierarchyData.Path
		{
			get
			{
				if (this._path == null)
				{
					if (this._parent != null)
					{
						if (this._parent.Path == null)
						{
							this._parent.Path = this.CreateRecursivePath(this._item.ParentNode);
						}
						this._path = this._parent.Path + this.FindNodePosition(this._item);
					}
					else
					{
						this._path = this.CreateRecursivePath(this._item);
					}
				}
				return this._path;
			}
		}

		// Token: 0x170099A2 RID: 39330
		// (get) Token: 0x0601DE15 RID: 122389 RVA: 0x00A51356 File Offset: 0x00A4F556
		string IHierarchyData.Type
		{
			get
			{
				return this._item.Name;
			}
		}

		// Token: 0x0601DE16 RID: 122390 RVA: 0x00A51363 File Offset: 0x00A4F563
		IHierarchicalEnumerable IHierarchyData.GetChildren()
		{
			return new XmlHierarchicalEnumerable(this._item.ChildNodes);
		}

		// Token: 0x0601DE17 RID: 122391 RVA: 0x00A51378 File Offset: 0x00A4F578
		IHierarchyData IHierarchyData.GetParent()
		{
			XmlNode parentNode = this._item.ParentNode;
			if (parentNode == null)
			{
				return null;
			}
			return new XmlHierarchyData(null, parentNode);
		}

		// Token: 0x0601DE18 RID: 122392 RVA: 0x00A5139D File Offset: 0x00A4F59D
		global::System.ComponentModel.AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return global::System.ComponentModel.AttributeCollection.Empty;
		}

		// Token: 0x0601DE19 RID: 122393 RVA: 0x00A513A4 File Offset: 0x00A4F5A4
		string ICustomTypeDescriptor.GetClassName()
		{
			return base.GetType().Name;
		}

		// Token: 0x0601DE1A RID: 122394 RVA: 0x00A513B1 File Offset: 0x00A4F5B1
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x0601DE1B RID: 122395 RVA: 0x00A513B4 File Offset: 0x00A4F5B4
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x0601DE1C RID: 122396 RVA: 0x00A513B7 File Offset: 0x00A4F5B7
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x0601DE1D RID: 122397 RVA: 0x00A513BA File Offset: 0x00A4F5BA
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#Name");
		}

		// Token: 0x0601DE1E RID: 122398 RVA: 0x00A513C6 File Offset: 0x00A4F5C6
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x0601DE1F RID: 122399 RVA: 0x00A513C9 File Offset: 0x00A4F5C9
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return null;
		}

		// Token: 0x0601DE20 RID: 122400 RVA: 0x00A513CC File Offset: 0x00A4F5CC
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attrs)
		{
			return null;
		}

		// Token: 0x0601DE21 RID: 122401 RVA: 0x00A513CF File Offset: 0x00A4F5CF
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x0601DE22 RID: 122402 RVA: 0x00A513D8 File Offset: 0x00A4F5D8
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attrFilter)
		{
			List<PropertyDescriptor> list = new List<PropertyDescriptor>();
			list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#Name"));
			list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#Value"));
			list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#InnerText"));
			list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#Text"));
			XmlAttributeCollection attributes = this._item.Attributes;
			if (attributes != null)
			{
				for (int i = 0; i < attributes.Count; i++)
				{
					list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor(attributes[i].Name));
				}
			}
			return new PropertyDescriptorCollection(list.ToArray());
		}

		// Token: 0x0601DE23 RID: 122403 RVA: 0x00A5146D File Offset: 0x00A4F66D
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			if (pd is XmlHierarchyData.XmlHierarchyDataPropertyDescriptor)
			{
				return this;
			}
			return null;
		}

		// Token: 0x04019018 RID: 102424
		private XmlNode _item;

		// Token: 0x04019019 RID: 102425
		private XmlHierarchicalEnumerable _parent;

		// Token: 0x0401901A RID: 102426
		private string _path;

		// Token: 0x02003033 RID: 12339
		private class XmlHierarchyDataPropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x0601DE24 RID: 122404 RVA: 0x00A5147A File Offset: 0x00A4F67A
			public XmlHierarchyDataPropertyDescriptor(string name)
				: base(name, null)
			{
				this._name = name;
			}

			// Token: 0x170099A3 RID: 39331
			// (get) Token: 0x0601DE25 RID: 122405 RVA: 0x00A5148B File Offset: 0x00A4F68B
			public override Type ComponentType
			{
				get
				{
					return typeof(XmlHierarchyData);
				}
			}

			// Token: 0x170099A4 RID: 39332
			// (get) Token: 0x0601DE26 RID: 122406 RVA: 0x00A51497 File Offset: 0x00A4F697
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170099A5 RID: 39333
			// (get) Token: 0x0601DE27 RID: 122407 RVA: 0x00A5149A File Offset: 0x00A4F69A
			public override Type PropertyType
			{
				get
				{
					return typeof(string);
				}
			}

			// Token: 0x0601DE28 RID: 122408 RVA: 0x00A514A6 File Offset: 0x00A4F6A6
			public override bool CanResetValue(object o)
			{
				return false;
			}

			// Token: 0x0601DE29 RID: 122409 RVA: 0x00A514AC File Offset: 0x00A4F6AC
			public override object GetValue(object o)
			{
				XmlHierarchyData xmlHierarchyData = o as XmlHierarchyData;
				if (xmlHierarchyData != null)
				{
					string name;
					if ((name = this._name) != null)
					{
						if (name == "#Name")
						{
							return xmlHierarchyData._item.Name;
						}
						if (name == "#Value")
						{
							return xmlHierarchyData._item.Value;
						}
						if (name == "#InnerText")
						{
							return xmlHierarchyData._item.InnerText;
						}
						if (name == "#Text")
						{
							StringBuilder stringBuilder = new StringBuilder();
							foreach (object obj in xmlHierarchyData._item.ChildNodes)
							{
								XmlNode xmlNode = (XmlNode)obj;
								if (xmlNode.NodeType == XmlNodeType.Text)
								{
									stringBuilder.Append(xmlNode.InnerText);
								}
							}
							return stringBuilder.ToString();
						}
					}
					XmlAttributeCollection attributes = xmlHierarchyData._item.Attributes;
					if (attributes != null)
					{
						XmlAttribute xmlAttribute = attributes[this._name];
						if (xmlAttribute != null)
						{
							return xmlAttribute.Value;
						}
					}
				}
				return string.Empty;
			}

			// Token: 0x0601DE2A RID: 122410 RVA: 0x00A515D8 File Offset: 0x00A4F7D8
			public override void ResetValue(object o)
			{
			}

			// Token: 0x0601DE2B RID: 122411 RVA: 0x00A515DA File Offset: 0x00A4F7DA
			public override void SetValue(object o, object value)
			{
			}

			// Token: 0x0601DE2C RID: 122412 RVA: 0x00A515DC File Offset: 0x00A4F7DC
			public override bool ShouldSerializeValue(object o)
			{
				return true;
			}

			// Token: 0x0401901B RID: 102427
			private string _name;
		}
	}
}
