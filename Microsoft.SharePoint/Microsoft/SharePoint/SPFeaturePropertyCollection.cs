using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013E1 RID: 5089
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFeaturePropertyCollection : IEnumerable
	{
		// Token: 0x0600CB4C RID: 52044 RVA: 0x00517515 File Offset: 0x00515715
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator GetEnumerator()
		{
			return this.m_dictProps.Values.GetEnumerator();
		}

		// Token: 0x17003D64 RID: 15716
		// (get) Token: 0x0600CB4D RID: 52045 RVA: 0x0051752C File Offset: 0x0051572C
		public int Count
		{
			get
			{
				return this.m_dictProps.Count;
			}
		}

		// Token: 0x17003D65 RID: 15717
		// (get) Token: 0x0600CB4E RID: 52046 RVA: 0x00517539 File Offset: 0x00515739
		// (set) Token: 0x0600CB4F RID: 52047 RVA: 0x00517541 File Offset: 0x00515741
		internal SPFeature Feature
		{
			get
			{
				return this.m_feat;
			}
			set
			{
				this.m_feat = value;
			}
		}

		// Token: 0x17003D66 RID: 15718
		public object this[int index]
		{
			get
			{
				IEnumerator enumerator = this.GetEnumerator();
				for (int i = 0; i <= index; i++)
				{
					enumerator.MoveNext();
				}
				return enumerator.Current;
			}
		}

		// Token: 0x17003D67 RID: 15719
		public SPFeatureProperty this[string propertyName]
		{
			get
			{
				if (this.m_dictProps.ContainsKey(propertyName))
				{
					return this.m_dictProps[propertyName];
				}
				return null;
			}
		}

		// Token: 0x0600CB52 RID: 52050 RVA: 0x00517597 File Offset: 0x00515797
		public void Update()
		{
			if (this.m_feat == null)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotUpdateFeatureDefProps", new object[0]));
			}
			if (this.m_fDirty)
			{
				this.m_feat.CommitProperties();
				this.m_fDirty = false;
			}
		}

		// Token: 0x0600CB53 RID: 52051 RVA: 0x005175D4 File Offset: 0x005157D4
		public void Delete()
		{
			throw new InvalidOperationException(SPResource.GetString("MethodNotSupported", new object[] { "Delete" }));
		}

		// Token: 0x0600CB54 RID: 52052 RVA: 0x00517600 File Offset: 0x00515800
		public void Add(SPFeatureProperty property)
		{
			this.m_dictProps.Add(property.Name, property);
			this.m_fDirty = true;
		}

		// Token: 0x0600CB55 RID: 52053 RVA: 0x0051761B File Offset: 0x0051581B
		public void Remove(string name)
		{
			this.m_dictProps.Remove(name);
			this.m_fDirty = true;
		}

		// Token: 0x0600CB56 RID: 52054 RVA: 0x00517631 File Offset: 0x00515831
		internal void MarkDirty()
		{
			this.m_fDirty = true;
		}

		// Token: 0x0600CB57 RID: 52055 RVA: 0x0051763C File Offset: 0x0051583C
		internal static string BuildPropertiesXmlFromCollection(SPFeaturePropertyCollection props)
		{
			string text = null;
			if (props != null && props.Count > 0)
			{
				text = "<Properties>";
				foreach (object obj in props)
				{
					SPFeatureProperty spfeatureProperty = (SPFeatureProperty)obj;
					text += "<Property ";
					text += "Key=\"";
					text += SPHttpUtility.HtmlEncode(spfeatureProperty.Name);
					text += "\" Value=\"";
					if (spfeatureProperty.Value != null)
					{
						text += SPHttpUtility.HtmlEncode(spfeatureProperty.Value);
					}
					text += "\" />";
				}
				text += "</Properties>";
			}
			return text;
		}

		// Token: 0x0600CB58 RID: 52056 RVA: 0x0051770C File Offset: 0x0051590C
		internal SPFeaturePropertyCollection(SPFeature feat)
		{
			this.m_feat = feat;
			this.m_dictProps = new Dictionary<string, SPFeatureProperty>();
		}

		// Token: 0x0600CB59 RID: 52057 RVA: 0x00517728 File Offset: 0x00515928
		internal void BuildPropertyCollectionFromXml(string sProperties)
		{
			if (!string.IsNullOrEmpty(sProperties))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(sProperties)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNode documentElement = xmlDocument.DocumentElement;
				this.BuildPropertyCollectionFromXmlNode(documentElement);
			}
		}

		// Token: 0x0600CB5A RID: 52058 RVA: 0x00517788 File Offset: 0x00515988
		internal void BuildPropertyCollectionFromXmlNode(XmlNode xnProperties)
		{
			string text = "*[name()='Property']";
			XmlNodeList xmlNodeList = xnProperties.SelectNodes(text);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlAttributeCollection attributes = xmlNode.Attributes;
				XmlAttribute xmlAttribute = attributes["Key"];
				XmlAttribute xmlAttribute2 = attributes["Value"];
				SPFeatureProperty spfeatureProperty = new SPFeatureProperty(this, xmlAttribute.Value, (xmlAttribute2 == null) ? null : xmlAttribute2.Value);
				this.Add(spfeatureProperty);
			}
		}

		// Token: 0x0600CB5B RID: 52059 RVA: 0x00517830 File Offset: 0x00515A30
		internal static SPFeaturePropertyCollection DetermineActivationProperties(SPFeatureDefinition featdef, SPFeaturePropertyCollection propsCustom)
		{
			SPFeaturePropertyCollection spfeaturePropertyCollection = new SPFeaturePropertyCollection(null);
			if (featdef.Properties != null)
			{
				foreach (object obj in featdef.Properties)
				{
					SPFeatureProperty spfeatureProperty = (SPFeatureProperty)obj;
					spfeaturePropertyCollection.Add(spfeatureProperty);
				}
			}
			if (propsCustom != null)
			{
				foreach (object obj2 in propsCustom)
				{
					SPFeatureProperty spfeatureProperty2 = (SPFeatureProperty)obj2;
					SPFeatureProperty spfeatureProperty3 = spfeaturePropertyCollection[spfeatureProperty2.Name];
					if (spfeatureProperty3 == null)
					{
						spfeaturePropertyCollection.Add(spfeatureProperty2);
					}
					else
					{
						spfeatureProperty3.Value = spfeatureProperty2.Value;
					}
				}
			}
			return spfeaturePropertyCollection;
		}

		// Token: 0x040082F0 RID: 33520
		private bool m_fDirty;

		// Token: 0x040082F1 RID: 33521
		private Dictionary<string, SPFeatureProperty> m_dictProps;

		// Token: 0x040082F2 RID: 33522
		private SPFeature m_feat;
	}
}
