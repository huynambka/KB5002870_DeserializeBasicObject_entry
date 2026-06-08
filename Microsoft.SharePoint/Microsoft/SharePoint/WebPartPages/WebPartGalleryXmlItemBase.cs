using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F9B RID: 12187
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class WebPartGalleryXmlItemBase : WebPartGalleryItemBase
	{
		// Token: 0x0601D878 RID: 120952 RVA: 0x00A2A5C4 File Offset: 0x00A287C4
		protected WebPartGalleryXmlItemBase(WebPartGallerySource source, Page page, XmlDocument doc)
			: base(source, page)
		{
			if (string.Equals(doc.DocumentElement.LocalName, "WebPart", StringComparison.Ordinal))
			{
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(doc.NameTable);
				xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v2");
				XmlNode xmlNode = doc.DocumentElement.SelectSingleNode("wp:Title", xmlNamespaceManager);
				if (xmlNode != null)
				{
					this.title = xmlNode.InnerText;
				}
				xmlNode = doc.DocumentElement.SelectSingleNode("wp:Description", xmlNamespaceManager);
				if (xmlNode != null)
				{
					this.description = xmlNode.InnerText;
				}
				if (!string.IsNullOrEmpty(this.description))
				{
					this.description = SPHttpUtility.HtmlEncode(this.description);
				}
				xmlNode = doc.DocumentElement.SelectSingleNode("wp:PartImageLarge", xmlNamespaceManager);
				if (xmlNode != null)
				{
					this.iconUrl = xmlNode.InnerText;
				}
			}
			else
			{
				XmlNamespaceManager xmlNamespaceManager2 = new XmlNamespaceManager(doc.NameTable);
				xmlNamespaceManager2.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v3");
				XmlNode xmlNode2 = doc.SelectSingleNode("/webParts/wp:webPart", xmlNamespaceManager2);
				if (xmlNode2 == null)
				{
					throw new ArgumentException(WebPartPageResource.GetString("CanNotParseDWP", null));
				}
				foreach (object obj in xmlNode2.SelectNodes("wp:data/wp:properties/wp:property", xmlNamespaceManager2))
				{
					XmlNode xmlNode3 = (XmlNode)obj;
					if (xmlNode3.Attributes["name"] != null)
					{
						this.ProcessWebPartProperty(xmlNode3.Attributes["name"].Value, xmlNode3.InnerText);
					}
				}
			}
			this.document = doc;
		}

		// Token: 0x0601D879 RID: 120953 RVA: 0x00A2A768 File Offset: 0x00A28968
		protected virtual void ProcessWebPartProperty(string name, string innerText)
		{
			if (name != null)
			{
				if (name == "Title")
				{
					this.title = innerText;
					return;
				}
				if (name == "Description")
				{
					this.description = innerText;
					return;
				}
				if (!(name == "CatalogIconImageUrl"))
				{
					return;
				}
				this.iconUrl = innerText;
			}
		}

		// Token: 0x170097F5 RID: 38901
		// (get) Token: 0x0601D87A RID: 120954 RVA: 0x00A2A7B9 File Offset: 0x00A289B9
		public override string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x170097F6 RID: 38902
		// (get) Token: 0x0601D87B RID: 120955 RVA: 0x00A2A7C1 File Offset: 0x00A289C1
		public override string IconUrl
		{
			get
			{
				return this.iconUrl;
			}
		}

		// Token: 0x170097F7 RID: 38903
		// (get) Token: 0x0601D87C RID: 120956 RVA: 0x00A2A7C9 File Offset: 0x00A289C9
		public override bool IsRecommended
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170097F8 RID: 38904
		// (get) Token: 0x0601D87D RID: 120957 RVA: 0x00A2A7CC File Offset: 0x00A289CC
		public override string Title
		{
			get
			{
				return this.title;
			}
		}

		// Token: 0x0601D87E RID: 120958 RVA: 0x00A2A7D4 File Offset: 0x00A289D4
		public override WebPart Instantiate()
		{
			return base.InstantiateFromXml(this.document);
		}

		// Token: 0x04018B67 RID: 101223
		private string description;

		// Token: 0x04018B68 RID: 101224
		private string iconUrl;

		// Token: 0x04018B69 RID: 101225
		private string title;

		// Token: 0x04018B6A RID: 101226
		private readonly XmlDocument document;
	}
}
