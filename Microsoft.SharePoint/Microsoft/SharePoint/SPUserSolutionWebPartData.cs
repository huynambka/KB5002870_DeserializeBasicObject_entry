using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x0200123D RID: 4669
	internal sealed class SPUserSolutionWebPartData
	{
		// Token: 0x0600B8FF RID: 47359 RVA: 0x004B2258 File Offset: 0x004B0458
		internal SPUserSolutionWebPartData()
		{
			this.Initialize(null);
		}

		// Token: 0x0600B900 RID: 47360 RVA: 0x004B2267 File Offset: 0x004B0467
		internal SPUserSolutionWebPartData(byte[] webPartData)
		{
			if (webPartData == null)
			{
				throw new ArgumentNullException("webPartData");
			}
			this.Initialize(webPartData);
		}

		// Token: 0x0600B901 RID: 47361 RVA: 0x004B2284 File Offset: 0x004B0484
		private void Initialize(byte[] webPartData)
		{
			this.m_webPartDataXml = new XmlDocument();
			if (webPartData != null)
			{
				using (XmlReader xmlReader = XmlReader.Create(new MemoryStream(webPartData)))
				{
					this.m_webPartDataXml.Load(xmlReader);
					goto IL_0042;
				}
			}
			this.m_webPartDataXml.LoadXml("<WebPartData xmlns=\"http://schemas.microsoft.com/sharepoint/\"></WebPartData>");
			IL_0042:
			this.m_xmlnsManager = new XmlNamespaceManager(this.m_webPartDataXml.NameTable);
			this.m_xmlnsManager.AddNamespace("wpv3", "http://schemas.microsoft.com/WebPart/v3");
			this.m_xmlnsManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
		}

		// Token: 0x0600B902 RID: 47362 RVA: 0x004B2324 File Offset: 0x004B0524
		internal byte[] GetWebPartDataXml()
		{
			byte[] array = null;
			if (this.m_webPartDataXml != null && this.m_webPartDataXml.DocumentElement.ChildNodes.Count > 0)
			{
				UTF8Encoding utf8Encoding = new UTF8Encoding();
				array = utf8Encoding.GetBytes(this.m_webPartDataXml.DocumentElement.OuterXml);
			}
			return array;
		}

		// Token: 0x0600B903 RID: 47363 RVA: 0x004B2374 File Offset: 0x004B0574
		internal void SetTileProperties(List<KeyValuePair<string, string>> properties)
		{
			XmlElement xmlElement = this.m_webPartDataXml.DocumentElement.SelectSingleNode("sp:TileData", this.m_xmlnsManager) as XmlElement;
			if (xmlElement != null)
			{
				this.m_webPartDataXml.DocumentElement.RemoveChild(xmlElement);
			}
			if (properties != null && properties.Count > 0)
			{
				xmlElement = this.m_webPartDataXml.CreateElement("TileData", "http://schemas.microsoft.com/sharepoint/");
				this.m_webPartDataXml.DocumentElement.AppendChild(xmlElement);
				foreach (KeyValuePair<string, string> keyValuePair in properties)
				{
					XmlElement xmlElement2 = this.m_webPartDataXml.CreateElement(keyValuePair.Key, "http://schemas.microsoft.com/sharepoint/");
					xmlElement2.InnerText = keyValuePair.Value;
					xmlElement.AppendChild(xmlElement2);
				}
			}
		}

		// Token: 0x0600B904 RID: 47364 RVA: 0x004B2458 File Offset: 0x004B0658
		internal void AddWebPartImportFile(string webPartFileXml)
		{
			XmlElement xmlElement = this.m_webPartDataXml.DocumentElement.SelectSingleNode("sp:webParts", this.m_xmlnsManager) as XmlElement;
			if (xmlElement == null)
			{
				xmlElement = this.m_webPartDataXml.CreateElement("webParts", "http://schemas.microsoft.com/sharepoint/");
				this.m_webPartDataXml.DocumentElement.AppendChild(xmlElement);
			}
			XmlDocumentFragment xmlDocumentFragment = this.m_webPartDataXml.CreateDocumentFragment();
			xmlDocumentFragment.InnerXml = webPartFileXml;
			xmlElement.AppendChild(xmlDocumentFragment);
		}

		// Token: 0x0600B905 RID: 47365 RVA: 0x004B24CC File Offset: 0x004B06CC
		internal SPUserSolutionWebPartData.TileData GetTileData()
		{
			XmlElement xmlElement = this.m_webPartDataXml.DocumentElement.SelectSingleNode("sp:TileData", this.m_xmlnsManager) as XmlElement;
			if (this.m_tileData == null && xmlElement != null)
			{
				this.m_tileData = new SPUserSolutionWebPartData.TileData(this.m_xmlnsManager, xmlElement);
			}
			return this.m_tileData;
		}

		// Token: 0x0600B906 RID: 47366 RVA: 0x004B2520 File Offset: 0x004B0720
		internal List<SPUserSolutionWebPartData.WebPartItem> GetWebPartItems()
		{
			List<SPUserSolutionWebPartData.WebPartItem> list = null;
			XmlNodeList xmlNodeList = this.m_webPartDataXml.DocumentElement.SelectNodes("sp:webParts/wpv3:webPart", this.m_xmlnsManager);
			if (xmlNodeList != null)
			{
				list = new List<SPUserSolutionWebPartData.WebPartItem>();
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						list.Add(new SPUserSolutionWebPartData.WebPartItem(xmlElement, this.m_xmlnsManager));
					}
				}
			}
			return list;
		}

		// Token: 0x04006D76 RID: 28022
		private XmlDocument m_webPartDataXml;

		// Token: 0x04006D77 RID: 28023
		private XmlNamespaceManager m_xmlnsManager;

		// Token: 0x04006D78 RID: 28024
		private SPUserSolutionWebPartData.TileData m_tileData;

		// Token: 0x0200123E RID: 4670
		internal class WebPartItem
		{
			// Token: 0x0600B907 RID: 47367 RVA: 0x004B25B8 File Offset: 0x004B07B8
			internal WebPartItem(XmlElement webpartElement, XmlNamespaceManager namespaceManager)
			{
				this.m_webPartElement = webpartElement;
				this.m_namespaceManager = namespaceManager;
			}

			// Token: 0x0600B908 RID: 47368 RVA: 0x004B25D0 File Offset: 0x004B07D0
			internal string GetWebPartFile()
			{
				return "<webParts>" + this.m_webPartElement.OuterXml.ToString() + "</webParts>";
			}

			// Token: 0x17003766 RID: 14182
			// (get) Token: 0x0600B909 RID: 47369 RVA: 0x004B25FE File Offset: 0x004B07FE
			internal string Description
			{
				get
				{
					return this.GetWebPartFilePropertyValue("Description");
				}
			}

			// Token: 0x17003767 RID: 14183
			// (get) Token: 0x0600B90A RID: 47370 RVA: 0x004B260B File Offset: 0x004B080B
			internal string Title
			{
				get
				{
					return this.GetWebPartFilePropertyValue("Title");
				}
			}

			// Token: 0x17003768 RID: 14184
			// (get) Token: 0x0600B90B RID: 47371 RVA: 0x004B2618 File Offset: 0x004B0818
			internal string Name
			{
				get
				{
					return this.GetWebPartFilePropertyValue("WebPartName");
				}
			}

			// Token: 0x17003769 RID: 14185
			// (get) Token: 0x0600B90C RID: 47372 RVA: 0x004B2628 File Offset: 0x004B0828
			internal Guid FeatureId
			{
				get
				{
					Guid empty = Guid.Empty;
					string webPartFilePropertyValue = this.GetWebPartFilePropertyValue("FeatureId");
					if (string.IsNullOrEmpty(webPartFilePropertyValue) || !Guid.TryParse(webPartFilePropertyValue, out empty))
					{
						ULS.SendTraceTag(2412953U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Invalid value for WebPartData featureId. {0} ", new object[] { webPartFilePropertyValue });
					}
					return empty;
				}
			}

			// Token: 0x0600B90D RID: 47373 RVA: 0x004B267C File Offset: 0x004B087C
			private string GetWebPartFilePropertyValue(string propName)
			{
				string text = null;
				XmlNode xmlNode = this.m_webPartElement.SelectSingleNode("wpv3:data/wpv3:properties/wpv3:property[@name='" + propName + "']", this.m_namespaceManager);
				if (xmlNode != null)
				{
					text = xmlNode.InnerText.ToString();
				}
				return text;
			}

			// Token: 0x04006D79 RID: 28025
			private XmlElement m_webPartElement;

			// Token: 0x04006D7A RID: 28026
			private XmlNamespaceManager m_namespaceManager;
		}

		// Token: 0x0200123F RID: 4671
		internal class TileData
		{
			// Token: 0x0600B90E RID: 47374 RVA: 0x004B26BD File Offset: 0x004B08BD
			internal TileData(XmlNamespaceManager namespaceManager, XmlElement element)
			{
				this.m_namespaceManager = namespaceManager;
				this.m_tileDataElement = element;
			}

			// Token: 0x1700376A RID: 14186
			// (get) Token: 0x0600B90F RID: 47375 RVA: 0x004B26D3 File Offset: 0x004B08D3
			internal string StartPage
			{
				get
				{
					return this.GetPropertyValue("StartPage");
				}
			}

			// Token: 0x1700376B RID: 14187
			// (get) Token: 0x0600B910 RID: 47376 RVA: 0x004B26E0 File Offset: 0x004B08E0
			internal string TileUrl
			{
				get
				{
					return this.GetPropertyValue("TileUrl");
				}
			}

			// Token: 0x1700376C RID: 14188
			// (get) Token: 0x0600B911 RID: 47377 RVA: 0x004B26ED File Offset: 0x004B08ED
			internal string Description
			{
				get
				{
					return this.GetPropertyValue("Description");
				}
			}

			// Token: 0x1700376D RID: 14189
			// (get) Token: 0x0600B912 RID: 47378 RVA: 0x004B26FA File Offset: 0x004B08FA
			internal string Title
			{
				get
				{
					return this.GetPropertyValue("Title");
				}
			}

			// Token: 0x1700376E RID: 14190
			// (get) Token: 0x0600B913 RID: 47379 RVA: 0x004B2707 File Offset: 0x004B0907
			internal string DefaultWidth
			{
				get
				{
					return this.GetPropertyValue("DefaultWidth");
				}
			}

			// Token: 0x1700376F RID: 14191
			// (get) Token: 0x0600B914 RID: 47380 RVA: 0x004B2714 File Offset: 0x004B0914
			internal string DefaultHeight
			{
				get
				{
					return this.GetPropertyValue("DefaultHeight");
				}
			}

			// Token: 0x0600B915 RID: 47381 RVA: 0x004B2724 File Offset: 0x004B0924
			private string GetPropertyValue(string propName)
			{
				XmlNode xmlNode = this.m_tileDataElement.SelectSingleNode("sp:" + propName, this.m_namespaceManager);
				if (xmlNode != null)
				{
					return xmlNode.InnerText.ToString();
				}
				return null;
			}

			// Token: 0x04006D7B RID: 28027
			private XmlElement m_tileDataElement;

			// Token: 0x04006D7C RID: 28028
			private XmlNamespaceManager m_namespaceManager;
		}
	}
}
