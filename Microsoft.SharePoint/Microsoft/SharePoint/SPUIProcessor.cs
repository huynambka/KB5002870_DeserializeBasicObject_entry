using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint
{
	// Token: 0x020010BF RID: 4287
	internal class SPUIProcessor : CUIDataSource
	{
		// Token: 0x0600AC97 RID: 44183 RVA: 0x00457134 File Offset: 0x00455334
		internal SPUIProcessor()
		{
		}

		// Token: 0x0600AC98 RID: 44184 RVA: 0x0045713C File Offset: 0x0045533C
		protected override void Init()
		{
		}

		// Token: 0x17003428 RID: 13352
		// (get) Token: 0x0600AC99 RID: 44185 RVA: 0x0045713E File Offset: 0x0045533E
		private List<SPCustomActionElement> CustomActions
		{
			get
			{
				if (this.m_cas == null)
				{
					this.m_cas = this.ElementProvider.QueryForCustomActions(SPContext.Current.Web, null, null, SPUIProcessor.CUIPrefix + ".Ribbon", null, true);
				}
				return this.m_cas;
			}
		}

		// Token: 0x17003429 RID: 13353
		// (get) Token: 0x0600AC9A RID: 44186 RVA: 0x0045717C File Offset: 0x0045537C
		private Dictionary<string, List<XmlNode>> Extensions
		{
			get
			{
				if (this.m_dictCUD == null)
				{
					this.CreateExtensions();
				}
				return this.m_dictCUD;
			}
		}

		// Token: 0x0600AC9B RID: 44187 RVA: 0x00457194 File Offset: 0x00455394
		private void CreateExtensions()
		{
			this.m_dictCUD = new Dictionary<string, List<XmlNode>>();
			foreach (SPCustomActionElement spcustomActionElement in this.CustomActions)
			{
				if (spcustomActionElement.RegistrationType == null && spcustomActionElement.RegistrationId == null)
				{
					XmlNodeList xmlNodeList = spcustomActionElement.XmlDefinition.SelectNodes(".//spui:CommandUIExtension/spui:CommandUIDefinitions/*", base.NamespaceManager);
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlAttribute xmlAttribute = xmlNode.Attributes[SPUIProcessor.Location];
						if (xmlAttribute != null)
						{
							string value = xmlAttribute.Value;
							if (!string.IsNullOrEmpty(value))
							{
								if (!this.m_dictCUD.ContainsKey(value))
								{
									this.m_dictCUD[value] = new List<XmlNode>();
								}
								this.m_dictCUD[value].Add(xmlNode);
							}
						}
					}
				}
			}
		}

		// Token: 0x1700342A RID: 13354
		// (get) Token: 0x0600AC9C RID: 44188 RVA: 0x004572BC File Offset: 0x004554BC
		private List<XmlNode> Handlers
		{
			get
			{
				if (this.m_xnlCUH == null)
				{
					this.m_xnlCUH = new List<XmlNode>();
					foreach (SPCustomActionElement spcustomActionElement in this.CustomActions)
					{
						if (spcustomActionElement.RegistrationType == null && spcustomActionElement.RegistrationId == null)
						{
							SPWeb web = SPContext.Current.Web;
							SPBasePermissions rights = spcustomActionElement.Rights;
							XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(spcustomActionElement.XmlDefinition.OwnerDocument.NameTable);
							xmlNamespaceManager.AddNamespace("spui", this.XmlNamespace);
							XmlNodeList xmlNodeList = spcustomActionElement.XmlDefinition.SelectNodes(".//spui:CommandUIExtension/spui:CommandUIHandlers/*", xmlNamespaceManager);
							foreach (object obj in xmlNodeList)
							{
								XmlNode xmlNode = (XmlNode)obj;
								XmlNode xmlNode2 = xmlNode.Clone();
								XmlAttributeCollection attributes = xmlNode2.Attributes;
								XmlAttribute xmlAttribute = attributes["CommandAction"];
								if (xmlAttribute != null && web != null)
								{
									string value = xmlAttribute.Value;
									if (value != null)
									{
										if (value.StartsWith("javascript:", StringComparison.Ordinal))
										{
											xmlAttribute.Value = SPCustomActionElement.ReplaceUrlTokens(value, web, null, null, false);
										}
										else
										{
											xmlAttribute.Value = SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(value, web, null, null, false);
										}
									}
								}
								if (SPBasePermissions.EmptyMask != rights)
								{
									SPBasePermissions_Client spbasePermissions_Client = new SPBasePermissions_Client(rights);
									XmlAttribute xmlAttribute2 = xmlNode2.OwnerDocument.CreateAttribute("HPerms");
									xmlAttribute2.Value = spbasePermissions_Client.High.ToString(CultureInfo.InvariantCulture);
									XmlAttribute xmlAttribute3 = xmlNode2.OwnerDocument.CreateAttribute("LPerms");
									xmlAttribute3.Value = spbasePermissions_Client.Low.ToString(CultureInfo.InvariantCulture);
									attributes.Append(xmlAttribute2);
									attributes.Append(xmlAttribute3);
								}
								this.m_xnlCUH.Add(xmlNode2);
							}
						}
					}
				}
				return this.m_xnlCUH;
			}
		}

		// Token: 0x0600AC9D RID: 44189 RVA: 0x004574E8 File Offset: 0x004556E8
		internal void WriteCommandHandlerResult(UIQueryResultFormat format, TextWriter writer)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "CommandHandlers", this.XmlNamespace);
			xmlDocument.AppendChild(xmlNode);
			foreach (XmlNode xmlNode2 in this.Handlers)
			{
				XmlAttribute xmlAttribute = xmlNode2.Attributes["Command"];
				if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
				{
					xmlNode.AppendChild(xmlDocument.ImportNode(xmlNode2.CloneNode(true), true));
				}
			}
			if (format == UIQueryResultFormat.JSON)
			{
				XMLToJSONConverter.Write(xmlDocument, writer);
				return;
			}
			xmlDocument.Save(writer);
		}

		// Token: 0x0600AC9E RID: 44190 RVA: 0x004575A0 File Offset: 0x004557A0
		internal List<XmlNode> GetCommandHandlers()
		{
			return this.Handlers;
		}

		// Token: 0x0600AC9F RID: 44191 RVA: 0x004575A8 File Offset: 0x004557A8
		protected override void EnsureDocument()
		{
			if (this.CurrentQuery.Lcid != 0U)
			{
				base.Document = SPXmlDocCache.GetLocalizedXmlDocument(SPUIProcessor.c_cmduiFilePath, SPUtility.ContextCompatibilityLevel, new CultureInfo((int)this.CurrentQuery.Lcid));
				return;
			}
			base.Document = SPXmlDocCache.GetGlobalXmlDocument(SPUIProcessor.c_cmduiFilePath, SPUtility.ContextCompatibilityLevel);
		}

		// Token: 0x0600ACA0 RID: 44192 RVA: 0x00457600 File Offset: 0x00455800
		protected override void ApplyExtensions()
		{
			DataNode dataNode = this.ApplyNodeCustomizations(base.Document.DocumentElement, this.Extensions);
			base.ResultDocument.AppendChild(dataNode, false);
		}

		// Token: 0x0600ACA1 RID: 44193 RVA: 0x00457634 File Offset: 0x00455834
		protected override DataNode GetTemplateExtension(string templateId)
		{
			XmlNode xmlNode = null;
			if (this.Extensions.ContainsKey(SPUIProcessor.c_templateChildrenId))
			{
				List<XmlNode> list = this.Extensions[SPUIProcessor.c_templateChildrenId];
				foreach (XmlNode xmlNode2 in list)
				{
					XmlNode commandUIExtensionFromCUD = this.GetCommandUIExtensionFromCUD(xmlNode2);
					XmlAttribute xmlAttribute = commandUIExtensionFromCUD.Attributes["Id"];
					if (xmlAttribute != null && xmlAttribute.Value == templateId)
					{
						xmlNode = this.GetCommandUIExtensionFromCUD(xmlNode2);
						break;
					}
				}
			}
			return new DataNode(xmlNode);
		}

		// Token: 0x1700342B RID: 13355
		// (get) Token: 0x0600ACA2 RID: 44194 RVA: 0x004576E0 File Offset: 0x004558E0
		private SPElementProvider ElementProvider
		{
			get
			{
				if (this.m_ep == null)
				{
					this.m_ep = SPRequestContext.Current.ElementProvider;
				}
				return this.m_ep;
			}
		}

		// Token: 0x0600ACA3 RID: 44195 RVA: 0x00457700 File Offset: 0x00455900
		private DataNode ApplyNodeCustomizations(XmlNode xn, Dictionary<string, List<XmlNode>> cuds)
		{
			xn = this.ApplyNodeOverrides(xn, cuds);
			if (xn == null)
			{
				return null;
			}
			if (xn.Name == SPUIProcessor.TabNodeName && !this.ShouldCopy(new DataNode(xn)))
			{
				return null;
			}
			DataNode dataNode = new DataNode(xn);
			if (this.DoShallowCopy(xn))
			{
				return dataNode;
			}
			ArrayList arrayList = this.ApplyNodeChildExtensions(xn, dataNode, cuds);
			ArrayList arrayList2 = new ArrayList();
			foreach (object obj in arrayList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				DataNode dataNode2 = this.ApplyNodeCustomizations(xmlNode, cuds);
				if (dataNode2 != null)
				{
					arrayList2.Add(dataNode2);
				}
			}
			arrayList2.Sort(SequenceComparer.Instance);
			foreach (object obj2 in arrayList2)
			{
				DataNode dataNode3 = (DataNode)obj2;
				dataNode.AppendChild(dataNode3, false);
			}
			if (!this.ShouldCopy(dataNode))
			{
				return null;
			}
			return dataNode;
		}

		// Token: 0x0600ACA4 RID: 44196 RVA: 0x00457824 File Offset: 0x00455A24
		private XmlNode ApplyNodeOverrides(XmlNode xn, Dictionary<string, List<XmlNode>> cuds)
		{
			XmlAttribute xmlAttribute = xn.Attributes["Id"];
			if (xmlAttribute == null)
			{
				return xn;
			}
			string value = xmlAttribute.Value;
			XmlNode winningCUD = this.GetWinningCUD(cuds, value);
			if (winningCUD == null)
			{
				return xn;
			}
			if (winningCUD.ChildNodes.Count <= 1)
			{
				return this.GetCommandUIExtensionFromCUD(winningCUD);
			}
			return xn;
		}

		// Token: 0x0600ACA5 RID: 44197 RVA: 0x00457878 File Offset: 0x00455A78
		private XmlNode GetWinningCUD(Dictionary<string, List<XmlNode>> cuds, string id)
		{
			if (!cuds.ContainsKey(id))
			{
				return null;
			}
			List<XmlNode> list = cuds[id];
			if (list == null || list.Count == 0)
			{
				return null;
			}
			return list[0];
		}

		// Token: 0x0600ACA6 RID: 44198 RVA: 0x004578AC File Offset: 0x00455AAC
		private XmlNode GetCommandUIExtensionFromCUD(XmlNode cud)
		{
			if (cud.ChildNodes.Count == 0)
			{
				return null;
			}
			return cud.ChildNodes[0];
		}

		// Token: 0x0600ACA7 RID: 44199 RVA: 0x004578CC File Offset: 0x00455ACC
		private ArrayList ApplyNodeChildExtensions(XmlNode xn, DataNode xnNew, Dictionary<string, List<XmlNode>> cuds)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in xn.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				arrayList.Add(xmlNode);
			}
			string text = null;
			XmlAttribute xmlAttribute = xnNew.Attributes["Id"];
			if (xmlAttribute != null)
			{
				text = xmlAttribute.Value;
			}
			if (text != null)
			{
				string text2 = text + "._children";
				if (cuds.ContainsKey(text2))
				{
					List<XmlNode> list = cuds[text2];
					foreach (XmlNode xmlNode2 in list)
					{
						XmlNode commandUIExtensionFromCUD = this.GetCommandUIExtensionFromCUD(xmlNode2);
						if (commandUIExtensionFromCUD == null)
						{
							string text3 = "";
							SPWeb spweb = null;
							if (SPContext.Current != null)
							{
								spweb = SPContext.Current.Web;
							}
							if (spweb != null)
							{
								text3 = spweb.Url;
							}
							ULS.SendTraceTag(1681077305U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to get CommandUI extension XML from Custom Action.\nSPWeb: {0}\nCustom Action XML:\n\n{1}", new object[] { text3, xmlNode2.OuterXml });
						}
						else if (this.ShouldCopy(commandUIExtensionFromCUD) || commandUIExtensionFromCUD.Name != SPUIProcessor.TabNodeName)
						{
							arrayList.Add(commandUIExtensionFromCUD);
						}
					}
				}
			}
			return arrayList;
		}

		// Token: 0x0600ACA8 RID: 44200 RVA: 0x00457A4C File Offset: 0x00455C4C
		private bool DoShallowCopy(XmlNode xn)
		{
			XmlAttribute xmlAttribute = xn.Attributes["Id"];
			return xn.Name == SPUIProcessor.TemplatesNodeName || (xmlAttribute != null && xmlAttribute.Value != null && xn.Name == SPUIProcessor.TabNodeName && ((this.CurrentQuery.Type == UIQueryType.RibbonVisibleTabDeep && xmlAttribute.Value != this.CurrentQuery.Id) || this.CurrentQuery.Type == UIQueryType.RibbonShallow));
		}

		// Token: 0x0600ACA9 RID: 44201 RVA: 0x00457ADC File Offset: 0x00455CDC
		private bool ShouldCopy(XmlNode xn)
		{
			if (this.CurrentQuery.Type == UIQueryType.RibbonVisibleTabDeep)
			{
				return true;
			}
			if (this.CurrentQuery.Type != UIQueryType.RibbonTab)
			{
				return true;
			}
			string id = this.CurrentQuery.Id;
			XmlAttribute xmlAttribute = xn.Attributes["Id"];
			if (xmlAttribute == null)
			{
				return true;
			}
			string value = xmlAttribute.Value;
			if (xn.Name == SPUIProcessor.TabNodeName)
			{
				return id == value;
			}
			if (xn.Name == SPUIProcessor.ContextualGroupsNodeName)
			{
				foreach (object obj in xn.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (this.ContainsSoughtTab(xmlNode, id))
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}

		// Token: 0x0600ACAA RID: 44202 RVA: 0x00457BC4 File Offset: 0x00455DC4
		private bool ShouldCopy(DataNode xn)
		{
			if (this.CurrentQuery.Type == UIQueryType.RibbonVisibleTabDeep)
			{
				return true;
			}
			if (this.CurrentQuery.Type != UIQueryType.RibbonTab)
			{
				return true;
			}
			string id = this.CurrentQuery.Id;
			XmlAttribute xmlAttribute = xn.Attributes["Id"];
			if (xmlAttribute == null)
			{
				return true;
			}
			string value = xmlAttribute.Value;
			if (xn.Name == SPUIProcessor.TabNodeName)
			{
				return id == value;
			}
			if (xn.Name == SPUIProcessor.ContextualGroupsNodeName)
			{
				foreach (DataNode dataNode in xn.ChildNodes)
				{
					if (this.ContainsSoughtTab(dataNode, id))
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}

		// Token: 0x0600ACAB RID: 44203 RVA: 0x00457CA0 File Offset: 0x00455EA0
		private bool ContainsSoughtTab(XmlNode xnParent, string tabId)
		{
			foreach (object obj in xnParent.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlAttribute xmlAttribute = xmlNode.Attributes["Id"];
				if (xmlAttribute != null)
				{
					string value = xmlAttribute.Value;
					if (value != null && value == tabId)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600ACAC RID: 44204 RVA: 0x00457D28 File Offset: 0x00455F28
		private bool ContainsSoughtTab(DataNode xnParent, string tabId)
		{
			foreach (DataNode dataNode in xnParent.ChildNodes)
			{
				XmlAttribute xmlAttribute = dataNode.Attributes["Id"];
				if (xmlAttribute != null)
				{
					string value = xmlAttribute.Value;
					if (value != null && value == tabId)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x1700342C RID: 13356
		// (get) Token: 0x0600ACAD RID: 44205 RVA: 0x00457DA4 File Offset: 0x00455FA4
		protected override string XmlNamespace
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/";
			}
		}

		// Token: 0x04006320 RID: 25376
		private static string c_cmduiFilePath = "global\\xml\\cmdui.xml";

		// Token: 0x04006321 RID: 25377
		private static string TabNodeName = "Tab";

		// Token: 0x04006322 RID: 25378
		private static string TemplatesNodeName = "Templates";

		// Token: 0x04006323 RID: 25379
		private static string ContextualGroupsNodeName = "ContextualTabs";

		// Token: 0x04006324 RID: 25380
		private static string Location = "Location";

		// Token: 0x04006325 RID: 25381
		private static string c_templateChildrenId = "Ribbon.Templates._children";

		// Token: 0x04006326 RID: 25382
		private static string CUIPrefix = "CommandUI";

		// Token: 0x04006327 RID: 25383
		private List<SPCustomActionElement> m_cas;

		// Token: 0x04006328 RID: 25384
		private Dictionary<string, List<XmlNode>> m_dictCUD;

		// Token: 0x04006329 RID: 25385
		private List<XmlNode> m_xnlCUH;

		// Token: 0x0400632A RID: 25386
		private SPElementProvider m_ep;
	}
}
