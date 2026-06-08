using System;
using System.ComponentModel;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003036 RID: 12342
	internal sealed class XmlDataSourcePropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x0601DE41 RID: 122433 RVA: 0x00A51806 File Offset: 0x00A4FA06
		public XmlDataSourcePropertyDescriptor(string name)
			: base(name, null)
		{
			this._name = name;
		}

		// Token: 0x170099A8 RID: 39336
		// (get) Token: 0x0601DE42 RID: 122434 RVA: 0x00A51817 File Offset: 0x00A4FA17
		public override Type ComponentType
		{
			get
			{
				return typeof(XmlDataSourceNodeDescriptor);
			}
		}

		// Token: 0x170099A9 RID: 39337
		// (get) Token: 0x0601DE43 RID: 122435 RVA: 0x00A51823 File Offset: 0x00A4FA23
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170099AA RID: 39338
		// (get) Token: 0x0601DE44 RID: 122436 RVA: 0x00A51826 File Offset: 0x00A4FA26
		public override Type PropertyType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x0601DE45 RID: 122437 RVA: 0x00A51832 File Offset: 0x00A4FA32
		public override bool CanResetValue(object o)
		{
			return false;
		}

		// Token: 0x0601DE46 RID: 122438 RVA: 0x00A51838 File Offset: 0x00A4FA38
		public override object GetValue(object o)
		{
			string empty = string.Empty;
			XmlDataSourceNodeDescriptor xmlDataSourceNodeDescriptor = o as XmlDataSourceNodeDescriptor;
			if (xmlDataSourceNodeDescriptor != null)
			{
				if (this._name.StartsWith("@"))
				{
					XmlAttributeCollection attributes = xmlDataSourceNodeDescriptor.Node.Attributes;
					if (attributes != null)
					{
						XmlAttribute xmlAttribute = attributes[this._name.Substring(1)];
						if (xmlAttribute != null)
						{
							return xmlAttribute.Value;
						}
					}
				}
				else
				{
					if (this._name == "text()")
					{
						StringBuilder stringBuilder = new StringBuilder();
						foreach (object obj in xmlDataSourceNodeDescriptor.Node.ChildNodes)
						{
							XmlNode xmlNode = (XmlNode)obj;
							if (xmlNode.NodeType == XmlNodeType.Text)
							{
								stringBuilder.Append(xmlNode.InnerText);
							}
						}
						return stringBuilder.ToString();
					}
					foreach (object obj2 in xmlDataSourceNodeDescriptor.Node.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						if (xmlNode2.Name == this._name)
						{
							return xmlNode2.InnerText;
						}
					}
					return empty;
				}
			}
			return empty;
		}

		// Token: 0x0601DE47 RID: 122439 RVA: 0x00A5199C File Offset: 0x00A4FB9C
		public override void ResetValue(object o)
		{
		}

		// Token: 0x0601DE48 RID: 122440 RVA: 0x00A5199E File Offset: 0x00A4FB9E
		public override void SetValue(object o, object value)
		{
		}

		// Token: 0x0601DE49 RID: 122441 RVA: 0x00A519A0 File Offset: 0x00A4FBA0
		public override bool ShouldSerializeValue(object o)
		{
			return true;
		}

		// Token: 0x04019020 RID: 102432
		private string _name;
	}
}
