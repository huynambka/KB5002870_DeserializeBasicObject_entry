using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001385 RID: 4997
	[SubsetCallableType]
	[Parent(typeof(SPContentType))]
	[ClientCallableType(Name = "EventReceiverDefinitionCollection", ServerTypeId = "{8AEF5B03-F05E-46e9-9537-6C3AAD574B7A}", CollectionChildItemType = typeof(SPEventReceiverDefinition), CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/web/eventreceivers")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPEventReceiverDefinitionCollection : SPBaseCollection
	{
		// Token: 0x0600C804 RID: 51204 RVA: 0x0050482C File Offset: 0x00502A2C
		private void Initialize(SPWeb web, object host, SPEventHostType hostType, Guid contextCollectionId)
		{
			this.m_web = web;
			this.m_host = host;
			this.m_eventReceiverHost = host as ISPEventReceiversHost;
			this.m_hostType = hostType;
			this.m_itemId = 0;
			this.m_ensured = false;
			this.m_count = 0;
			this.m_eventReceivers = null;
		}

		// Token: 0x0600C805 RID: 51205 RVA: 0x0050486B File Offset: 0x00502A6B
		internal SPEventReceiverDefinitionCollection(SPSite site)
		{
			this.Initialize(site.OpenWeb(), site, SPEventHostType.Site, Guid.Empty);
		}

		// Token: 0x0600C806 RID: 51206 RVA: 0x00504886 File Offset: 0x00502A86
		internal SPEventReceiverDefinitionCollection(SPWeb web)
		{
			this.Initialize(web, web, SPEventHostType.Web, Guid.Empty);
		}

		// Token: 0x0600C807 RID: 51207 RVA: 0x0050489C File Offset: 0x00502A9C
		internal SPEventReceiverDefinitionCollection(SPList list)
		{
			this.Initialize(list.ParentWeb, list, SPEventHostType.List, Guid.Empty);
		}

		// Token: 0x0600C808 RID: 51208 RVA: 0x005048B7 File Offset: 0x00502AB7
		internal SPEventReceiverDefinitionCollection(SPFile file)
		{
			this.Initialize(file.Files.Web, file, SPEventHostType.ListItem, Guid.Empty);
		}

		// Token: 0x0600C809 RID: 51209 RVA: 0x005048D7 File Offset: 0x00502AD7
		internal SPEventReceiverDefinitionCollection(SPContentType contentType)
		{
			this.Initialize(contentType.Web, contentType, SPEventHostType.ContentType, Guid.Empty);
		}

		// Token: 0x0600C80A RID: 51210 RVA: 0x005048F2 File Offset: 0x00502AF2
		internal SPEventReceiverDefinitionCollection(SPWeb web, SPEventElement eventElement)
		{
			this.Initialize(web, eventElement, SPEventHostType.Feature, Guid.Empty);
		}

		// Token: 0x0600C80B RID: 51211 RVA: 0x00504908 File Offset: 0x00502B08
		internal SPEventReceiverDefinitionCollection(SPSite site, SPWeb web)
		{
			this.Initialize(web, site, SPEventHostType.Site, Guid.Empty);
		}

		// Token: 0x17003C86 RID: 15494
		// (get) Token: 0x0600C80C RID: 51212 RVA: 0x0050491E File Offset: 0x00502B1E
		internal static string NameSpace
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/events";
			}
		}

		// Token: 0x0600C80D RID: 51213 RVA: 0x00504925 File Offset: 0x00502B25
		internal SPEventReceiverDefinitionCollection(SPWeb web, SPEventHostType hostType, Guid contextCollectionId, ISPEventReceiversHost host)
		{
			if (host == null)
			{
				host = this as ISPEventReceiversHost;
			}
			if (host == null || web == null || contextCollectionId == Guid.Empty)
			{
				throw new ArgumentNullException();
			}
			this.Initialize(web, host, hostType, contextCollectionId);
		}

		// Token: 0x0600C80E RID: 51214 RVA: 0x0050495E File Offset: 0x00502B5E
		internal SPEventReceiverDefinition CreateEventReceiver(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return new SPEventReceiverDefinition(this, index);
		}

		// Token: 0x0600C80F RID: 51215 RVA: 0x0050497A File Offset: 0x00502B7A
		[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal SPEventReceiverDefinition CreateEventReceiver_Client(SPEventReceiverDefinitionCreationInformation parameters)
		{
			return this.Add_Client(parameters);
		}

		// Token: 0x0600C810 RID: 51216 RVA: 0x00504983 File Offset: 0x00502B83
		internal void SetDirty()
		{
			this.m_ensured = false;
		}

		// Token: 0x0600C811 RID: 51217 RVA: 0x0050498C File Offset: 0x00502B8C
		internal void EnsureEventReceivers()
		{
			if (!this.m_ensured)
			{
				int num = 0;
				object obj = null;
				switch (this.m_hostType)
				{
				case SPEventHostType.Site:
				case SPEventHostType.Web:
				case SPEventHostType.List:
				{
					SPList splist = this.m_host as SPList;
					this.m_web.Request.GetEventReceivers((EventHostType)this.m_hostType, this.m_web.Url, (splist != null) ? splist.InternalName : null, out num, out obj);
					goto IL_010D;
				}
				case SPEventHostType.ListItem:
				{
					SPFile spfile = this.m_host as SPFile;
					if (spfile != null)
					{
						StorePath storePath = SPResourcePath.ToStorePath(this.m_web.Path);
						this.m_web.Request.GetDocEventReceivers(storePath, SPResourcePath.ToStorePath(spfile.Path), out num, out obj);
						goto IL_010D;
					}
					if (this.m_eventReceiverHost != null)
					{
						this.m_eventReceiverHost.FetchEventReceivers(out num, out obj);
						goto IL_010D;
					}
					goto IL_010D;
				}
				case SPEventHostType.ContentType:
					this.GetContentTypeEventReceivers(out num, out obj);
					goto IL_010D;
				case SPEventHostType.Feature:
					this.GetFeatureEventReceivers(out num, out obj);
					goto IL_010D;
				}
				if (this.m_eventReceiverHost != null)
				{
					this.m_eventReceiverHost.FetchEventReceivers(out num, out obj);
				}
				IL_010D:
				this.m_count = num;
				this.m_eventReceivers = (object[,])obj;
				this.m_ensured = true;
			}
		}

		// Token: 0x0600C812 RID: 51218 RVA: 0x00504AC0 File Offset: 0x00502CC0
		private void GetContentTypeEventReceivers(out int count, out object receivers)
		{
			SPContentType spcontentType = this.m_host as SPContentType;
			count = 0;
			receivers = null;
			string text = spcontentType.XmlDocuments["http://schemas.microsoft.com/sharepoint/events"];
			if (text == null)
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
			this.GetEventReceiversFromXml(childNodes, SPEventHostType.ContentType, out count, out receivers);
		}

		// Token: 0x0600C813 RID: 51219 RVA: 0x00504B48 File Offset: 0x00502D48
		private void GetFeatureEventReceivers(out int count, out object receivers)
		{
			SPEventElement speventElement = this.m_host as SPEventElement;
			XmlNodeList childNodes = speventElement.XmlDefinition.ChildNodes;
			this.GetEventReceiversFromXml(childNodes, SPEventHostType.Feature, out count, out receivers);
		}

		// Token: 0x0600C814 RID: 51220 RVA: 0x00504B78 File Offset: 0x00502D78
		private void GetEventReceiversFromXml(XmlNodeList receiversXml, SPEventHostType hostType, out int count, out object receivers)
		{
			count = this.CountEventReceiversInXml(receiversXml);
			receivers = null;
			if (count == 0)
			{
				return;
			}
			int num = 0;
			object[,] array = new object[32, count];
			foreach (object obj in receiversXml)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (this.IsXmlNodeReceiver(xmlNode))
				{
					this.GetOneEventReceiverFromXml(array, num, xmlNode);
					array[5, num] = hostType;
					num++;
				}
			}
			receivers = array;
		}

		// Token: 0x0600C815 RID: 51221 RVA: 0x00504C10 File Offset: 0x00502E10
		private bool IsXmlNodeReceiver(XmlNode xmlNode)
		{
			bool flag = false;
			if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.LocalName == "Receiver")
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600C816 RID: 51222 RVA: 0x00504C40 File Offset: 0x00502E40
		private int CountEventReceiversInXml(XmlNodeList receiversXml)
		{
			int num = 0;
			foreach (object obj in receiversXml)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (this.IsXmlNodeReceiver(xmlNode))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x0600C817 RID: 51223 RVA: 0x00504CA0 File Offset: 0x00502EA0
		private void GetOneEventReceiverFromXml(object[,] receivers, int i, XmlNode receiverXml)
		{
			this.SetDefaultReceiverFieldValues(receivers, i);
			XmlNodeList childNodes = receiverXml.ChildNodes;
			int count = childNodes.Count;
			for (int j = 0; j < count; j++)
			{
				SPEventReceiverField speventReceiverField = this.ConvertStringToEventReceiverField(childNodes[j].LocalName);
				string innerXml = childNodes[j].InnerXml;
				SPEventReceiverField speventReceiverField2 = speventReceiverField;
				switch (speventReceiverField2)
				{
				case SPEventReceiverField.Name:
				case SPEventReceiverField.Url:
				case SPEventReceiverField.Assembly:
				case SPEventReceiverField.Class:
				case SPEventReceiverField.Data:
				case SPEventReceiverField.Filter:
					receivers[(int)speventReceiverField, i] = SPHttpUtility.HtmlDecode(innerXml);
					break;
				case SPEventReceiverField.SiteId:
				case SPEventReceiverField.WebId:
				case SPEventReceiverField.HostId:
				case SPEventReceiverField.HostType:
				case SPEventReceiverField.ContextItemId:
				case SPEventReceiverField.ContextDirName:
				case SPEventReceiverField.ContextLeafName:
				case SPEventReceiverField.SolutionIdInWsp:
					break;
				case SPEventReceiverField.Synchronization:
					receivers[(int)speventReceiverField, i] = this.ConvertStringToEventReceiverSynchronization(innerXml);
					break;
				case SPEventReceiverField.Type:
					receivers[(int)speventReceiverField, i] = this.ConvertStringToEventReceiverTypeAsInt(innerXml);
					break;
				case SPEventReceiverField.SequenceNumber:
					receivers[(int)speventReceiverField, i] = int.Parse(innerXml, NumberStyles.Integer, CultureInfo.InvariantCulture);
					break;
				case SPEventReceiverField.SourceId:
					receivers[(int)speventReceiverField, i] = HexStringConverter.ToByteArray(innerXml);
					break;
				case SPEventReceiverField.SourceType:
					receivers[(int)speventReceiverField, i] = int.Parse(innerXml, NumberStyles.Integer, CultureInfo.InvariantCulture);
					break;
				default:
					if (speventReceiverField2 == SPEventReceiverField.SolutionId)
					{
						receivers[(int)speventReceiverField, i] = new Guid(innerXml);
					}
					break;
				}
			}
		}

		// Token: 0x0600C818 RID: 51224 RVA: 0x00504DF8 File Offset: 0x00502FF8
		private void SetDefaultReceiverFieldValues(object[,] receivers, int i)
		{
			receivers[0, i] = null;
			receivers[1, i] = null;
			receivers[2, i] = null;
			receivers[3, i] = null;
			receivers[4, i] = null;
			receivers[5, i] = SPEventHostType.Invalid;
			receivers[9, i] = 0;
			receivers[10, i] = -1;
			receivers[11, i] = 10000;
			receivers[12, i] = null;
			receivers[13, i] = null;
			receivers[14, i] = null;
			receivers[16, i] = null;
			receivers[17, i] = null;
			receivers[20, i] = 0;
			receivers[26, i] = SPEventReceiverUrlUse.Default;
		}

		// Token: 0x0600C819 RID: 51225 RVA: 0x00504EC1 File Offset: 0x005030C1
		private SPEventReceiverSynchronization ConvertStringToEventReceiverSynchronization(string stringSynchronization)
		{
			return SPEventReceiverDefinition.ParseEventReceiverSynchronization(stringSynchronization);
		}

		// Token: 0x0600C81A RID: 51226 RVA: 0x00504ECC File Offset: 0x005030CC
		private SPEventReceiverField ConvertStringToEventReceiverField(string stringName)
		{
			SPEventReceiverField speventReceiverField;
			try
			{
				speventReceiverField = (SPEventReceiverField)Enum.Parse(typeof(SPEventReceiverField), stringName);
			}
			catch (ArgumentException)
			{
				speventReceiverField = SPEventReceiverField.Max;
			}
			return speventReceiverField;
		}

		// Token: 0x0600C81B RID: 51227 RVA: 0x00504F08 File Offset: 0x00503108
		private int ConvertStringToEventReceiverTypeAsInt(string stringType)
		{
			return (int)Enum.Parse(typeof(SPEventReceiverType), stringType);
		}

		// Token: 0x0600C81C RID: 51228 RVA: 0x00504F2C File Offset: 0x0050312C
		internal void UpdateContentTypeEventReceiver(SPEventReceiverDefinition eventReceiver)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (eventReceiver.Index == i)
				{
					SPEventReceiverDefinition speventReceiverDefinition = this.CreateEventReceiver(i);
					this.UpdateContentTypeEventReceiver(speventReceiverDefinition, eventReceiver);
					return;
				}
			}
		}

		// Token: 0x0600C81D RID: 51229 RVA: 0x00504F64 File Offset: 0x00503164
		internal void UpdateContentTypeEventReceiver(SPEventReceiverDefinition erdOld, SPEventReceiverDefinition erdNew)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.AddEventReceiversNode(stringBuilder);
			for (int i = 0; i < this.Count; i++)
			{
				if (this.Equals(i, erdOld))
				{
					this.AddEventReceiverNode(stringBuilder, erdNew);
				}
				else
				{
					this.AddEventReceiverNode(stringBuilder, i);
				}
			}
			this.CloseEventReceiversNode(stringBuilder);
			this.SetEventReceiversInContentTypeHost(stringBuilder.ToString());
			SPChangeEntry spchangeEntry = new SPChangeEntry(SPChangeAction.Update, erdOld, erdNew, MethodBase.GetCurrentMethod());
			this.OnChanged(spchangeEntry);
		}

		// Token: 0x0600C81E RID: 51230 RVA: 0x00504FD4 File Offset: 0x005031D4
		internal void InsertContentTypeEventReceiver(SPEventReceiverDefinition eventReceiver)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.AddEventReceiversNode(stringBuilder);
			for (int i = 0; i < this.Count; i++)
			{
				this.AddEventReceiverNode(stringBuilder, i);
			}
			this.AddEventReceiverNode(stringBuilder, eventReceiver);
			this.CloseEventReceiversNode(stringBuilder);
			this.SetEventReceiversInContentTypeHost(stringBuilder.ToString());
			SPChangeEntry spchangeEntry = new SPChangeEntry(SPChangeAction.Add, null, eventReceiver, MethodBase.GetCurrentMethod());
			this.OnChanged(spchangeEntry);
		}

		// Token: 0x0600C81F RID: 51231 RVA: 0x00505038 File Offset: 0x00503238
		internal void DeleteContentTypeEventReceiver(SPEventReceiverDefinition eventReceiver)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.AddEventReceiversNode(stringBuilder);
			for (int i = 0; i < this.Count; i++)
			{
				if (!this.Equals(i, eventReceiver))
				{
					this.AddEventReceiverNode(stringBuilder, i);
				}
			}
			this.CloseEventReceiversNode(stringBuilder);
			this.SetEventReceiversInContentTypeHost(stringBuilder.ToString());
			SPChangeEntry spchangeEntry = new SPChangeEntry(SPChangeAction.Delete, eventReceiver, null, MethodBase.GetCurrentMethod());
			this.OnChanged(spchangeEntry);
		}

		// Token: 0x0600C820 RID: 51232 RVA: 0x005050A0 File Offset: 0x005032A0
		private void SetEventReceiversInContentTypeHost(string xmlReceivers)
		{
			SPContentType spcontentType = this.m_host as SPContentType;
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlReceivers)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			spcontentType.SetEventReceiversXmlDoc(xmlDocument);
			this.SetDirty();
		}

		// Token: 0x0600C821 RID: 51233 RVA: 0x00505104 File Offset: 0x00503304
		private void AddEventReceiversNode(StringBuilder xmlString)
		{
			xmlString.Append("<spe:Receivers xmlns:spe='http://schemas.microsoft.com/sharepoint/events'>");
		}

		// Token: 0x0600C822 RID: 51234 RVA: 0x00505112 File Offset: 0x00503312
		private void CloseEventReceiversNode(StringBuilder xmlString)
		{
			xmlString.Append("</spe:Receivers>");
		}

		// Token: 0x0600C823 RID: 51235 RVA: 0x00505120 File Offset: 0x00503320
		private void AddEventReceiverNode(StringBuilder xmlString, SPEventReceiverDefinition eventReceiver)
		{
			xmlString.Append("<Receiver>");
			this.AddEventReceiverName(xmlString, eventReceiver.Name);
			this.AddEventReceiverSynchronization(xmlString, eventReceiver.Synchronization);
			this.AddEventReceiverType(xmlString, eventReceiver.Type);
			this.AddEventReceiverSequenceNumber(xmlString, eventReceiver.SequenceNumber);
			this.AddEventReceiverUrl(xmlString, eventReceiver.Url);
			this.AddEventReceiverAssembly(xmlString, eventReceiver.Assembly);
			this.AddEventReceiverClass(xmlString, eventReceiver.Class);
			this.AddEventReceiverData(xmlString, eventReceiver.Data);
			this.AddEventReceiverFilter(xmlString, eventReceiver.Filter);
			xmlString.Append("</Receiver>");
		}

		// Token: 0x0600C824 RID: 51236 RVA: 0x005051BC File Offset: 0x005033BC
		private void AddEventReceiverNode(StringBuilder xmlString, int i)
		{
			xmlString.Append("<Receiver>");
			this.AddEventReceiverName(xmlString, (string)this.m_eventReceivers[1, i]);
			this.AddEventReceiverSynchronization(xmlString, (SPEventReceiverSynchronization)this.m_eventReceivers[9, i]);
			this.AddEventReceiverType(xmlString, (SPEventReceiverType)this.m_eventReceivers[10, i]);
			this.AddEventReceiverSequenceNumber(xmlString, (int)this.m_eventReceivers[11, i]);
			this.AddEventReceiverUrl(xmlString, (string)this.m_eventReceivers[12, i]);
			this.AddEventReceiverAssembly(xmlString, (string)this.m_eventReceivers[13, i]);
			this.AddEventReceiverClass(xmlString, (string)this.m_eventReceivers[14, i]);
			this.AddEventReceiverData(xmlString, (string)this.m_eventReceivers[16, i]);
			this.AddEventReceiverFilter(xmlString, (string)this.m_eventReceivers[17, i]);
			xmlString.Append("</Receiver>");
		}

		// Token: 0x0600C825 RID: 51237 RVA: 0x005052CA File Offset: 0x005034CA
		private void AddEventReceiverName(StringBuilder xmlString, string name)
		{
			xmlString.Append("<Name>");
			if (name != null)
			{
				xmlString.Append(SPHttpUtility.HtmlEncode(name));
			}
			xmlString.Append("</Name>");
		}

		// Token: 0x0600C826 RID: 51238 RVA: 0x005052F4 File Offset: 0x005034F4
		private void AddEventReceiverSynchronization(StringBuilder xmlString, SPEventReceiverSynchronization synchronization)
		{
			xmlString.Append("<Synchronization>");
			xmlString.Append(synchronization.ToString());
			xmlString.Append("</Synchronization>");
		}

		// Token: 0x0600C827 RID: 51239 RVA: 0x00505320 File Offset: 0x00503520
		private void AddEventReceiverType(StringBuilder xmlString, SPEventReceiverType type)
		{
			xmlString.Append("<Type>");
			int num = (int)type;
			xmlString.Append(num.ToString("D", CultureInfo.InvariantCulture));
			xmlString.Append("</Type>");
		}

		// Token: 0x0600C828 RID: 51240 RVA: 0x0050535F File Offset: 0x0050355F
		private void AddEventReceiverSequenceNumber(StringBuilder xmlString, int sequenceNumber)
		{
			xmlString.Append("<SequenceNumber>");
			xmlString.Append(sequenceNumber.ToString("D", CultureInfo.InvariantCulture));
			xmlString.Append("</SequenceNumber>");
		}

		// Token: 0x0600C829 RID: 51241 RVA: 0x00505391 File Offset: 0x00503591
		private void AddEventReceiverUrl(StringBuilder xmlString, string url)
		{
			xmlString.Append("<Url>");
			if (url != null)
			{
				xmlString.Append(SPHttpUtility.HtmlEncode(url));
			}
			xmlString.Append("</Url>");
		}

		// Token: 0x0600C82A RID: 51242 RVA: 0x005053BB File Offset: 0x005035BB
		private void AddEventReceiverAssembly(StringBuilder xmlString, string assembly)
		{
			xmlString.Append("<Assembly>");
			if (assembly != null)
			{
				xmlString.Append(SPHttpUtility.HtmlEncode(assembly));
			}
			xmlString.Append("</Assembly>");
		}

		// Token: 0x0600C82B RID: 51243 RVA: 0x005053E5 File Offset: 0x005035E5
		private void AddEventReceiverClass(StringBuilder xmlString, string className)
		{
			xmlString.Append("<Class>");
			if (className != null)
			{
				xmlString.Append(SPHttpUtility.HtmlEncode(className));
			}
			xmlString.Append("</Class>");
		}

		// Token: 0x0600C82C RID: 51244 RVA: 0x0050540F File Offset: 0x0050360F
		private void AddEventReceiverData(StringBuilder xmlString, string data)
		{
			xmlString.Append("<Data>");
			if (data != null)
			{
				xmlString.Append(SPHttpUtility.HtmlEncode(data));
			}
			xmlString.Append("</Data>");
		}

		// Token: 0x0600C82D RID: 51245 RVA: 0x00505439 File Offset: 0x00503639
		private void AddEventReceiverFilter(StringBuilder xmlString, string filter)
		{
			xmlString.Append("<Filter>");
			if (filter != null)
			{
				xmlString.Append(SPHttpUtility.HtmlEncode(filter));
			}
			xmlString.Append("</Filter>");
		}

		// Token: 0x0600C82E RID: 51246 RVA: 0x00505464 File Offset: 0x00503664
		private bool Equals(int i, SPEventReceiverDefinition erd)
		{
			if ((string)this.m_eventReceivers[1, i] != erd.Name)
			{
				return false;
			}
			SPEventReceiverSynchronization speventReceiverSynchronization = (SPEventReceiverSynchronization)this.m_eventReceivers[9, i];
			SPEventReceiverType speventReceiverType = (SPEventReceiverType)this.m_eventReceivers[10, i];
			if (SPEventReceiverDefinition.EffectiveSynchronization(speventReceiverSynchronization, speventReceiverType) != SPEventReceiverDefinition.EffectiveSynchronization(erd.Synchronization, erd.Type))
			{
				return false;
			}
			if ((SPEventReceiverType)this.m_eventReceivers[10, i] != erd.Type)
			{
				return false;
			}
			if ((int)this.m_eventReceivers[11, i] != erd.SequenceNumber)
			{
				return false;
			}
			string text = (string)this.m_eventReceivers[12, i];
			if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(erd.Url))
			{
				if ((string)this.m_eventReceivers[13, i] != erd.Assembly)
				{
					return false;
				}
				if ((string)this.m_eventReceivers[14, i] != erd.Class)
				{
					return false;
				}
				if ((string)this.m_eventReceivers[16, i] != erd.Data)
				{
					return false;
				}
				if ((string)this.m_eventReceivers[17, i] != erd.Filter)
				{
					return false;
				}
			}
			else
			{
				if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(erd.Url))
				{
					return false;
				}
				if (!SPUtility.StsCompareStrings(text, erd.Url))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600C82F RID: 51247 RVA: 0x005055F0 File Offset: 0x005037F0
		internal string GetSqlToAddEventReceiversToSite(SPSite site, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
		{
			return this.GetSqlToAddEventReceivers(site.ID, Guid.Empty, site.ID, SPEventHostType.Site, sourceId, solutionId, sourceType, site.ContentDatabase);
		}

		// Token: 0x0600C830 RID: 51248 RVA: 0x00505620 File Offset: 0x00503820
		internal string GetSqlToAddEventReceiversToWeb(SPWeb web, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
		{
			return this.GetSqlToAddEventReceivers(web.Site.ID, web.ID, web.ID, SPEventHostType.Web, sourceId, solutionId, sourceType, web.Site.ContentDatabase);
		}

		// Token: 0x0600C831 RID: 51249 RVA: 0x0050565C File Offset: 0x0050385C
		internal string GetSqlToAddEventReceiversToList(SPList list, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
		{
			return this.GetSqlToAddEventReceivers(list.ParentWeb.Site.ID, list.ParentWeb.ID, list.ID, SPEventHostType.List, sourceId, solutionId, sourceType, list.ParentWeb.Site.ContentDatabase);
		}

		// Token: 0x0600C832 RID: 51250 RVA: 0x005056A8 File Offset: 0x005038A8
		private string GetSqlToAddEventReceivers(Guid siteId, Guid webId, Guid hostId, SPEventHostType hostType, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType, SPContentDatabase db)
		{
			string commandText;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				for (int i = 0; i < this.Count; i++)
				{
					SPEventReceiverDefinition speventReceiverDefinition = this[i];
					bool flag = false;
					if (Guid.Empty == speventReceiverDefinition.SolutionId)
					{
						try
						{
							flag = speventReceiverDefinition.ValidReceiverFields();
						}
						catch (InvalidOperationException)
						{
						}
						if (!flag && Guid.Empty == solutionId)
						{
							throw new InvalidOperationException();
						}
					}
					spsqlCommand.AppendQuery(" EXEC proc_InsertEventReceiver ");
					spsqlCommand.AppendGuid(speventReceiverDefinition.NonEmptyId, true);
					spsqlCommand.AppendLiteral(speventReceiverDefinition.Name, true);
					spsqlCommand.AppendGuid(siteId, true);
					spsqlCommand.AppendGuid(webId, true);
					spsqlCommand.AppendGuid(hostId, true);
					spsqlCommand.AppendInt((int)hostType, true);
					spsqlCommand.AppendInt(0, true);
					spsqlCommand.AppendLiteral(null, true);
					spsqlCommand.AppendLiteral(null, true);
					spsqlCommand.AppendInt((int)speventReceiverDefinition.Synchronization, true);
					spsqlCommand.AppendInt((int)speventReceiverDefinition.Type, true);
					spsqlCommand.AppendInt(speventReceiverDefinition.SequenceNumber, true);
					spsqlCommand.AppendLiteral(speventReceiverDefinition.UrlWithAppIdentifier, true);
					spsqlCommand.AppendLiteral(speventReceiverDefinition.Assembly, true);
					spsqlCommand.AppendLiteral(speventReceiverDefinition.Class, true);
					if (speventReceiverDefinition.SolutionId != Guid.Empty)
					{
						spsqlCommand.AppendGuid(speventReceiverDefinition.SolutionId, true);
					}
					else if (flag)
					{
						spsqlCommand.AppendLiteral(null, true);
					}
					else
					{
						spsqlCommand.AppendGuid(solutionId, true);
					}
					spsqlCommand.AppendLiteral(speventReceiverDefinition.Data, true);
					spsqlCommand.AppendLiteral(speventReceiverDefinition.Filter, true);
					if (speventReceiverDefinition.SourceId != null)
					{
						spsqlCommand.AppendBinary(speventReceiverDefinition.SourceId, true);
						spsqlCommand.AppendInt((int)speventReceiverDefinition.SourceType, true);
					}
					else
					{
						spsqlCommand.AppendBinary(sourceId, true);
						spsqlCommand.AppendInt((int)sourceType, true);
					}
					spsqlCommand.AppendInt(speventReceiverDefinition.Credential, true);
					if (speventReceiverDefinition.ContextType != Guid.Empty)
					{
						spsqlCommand.AppendGuid(speventReceiverDefinition.ContextType, true);
					}
					else
					{
						spsqlCommand.AppendQuery("null,");
					}
					if (speventReceiverDefinition.ContextEventType != Guid.Empty)
					{
						spsqlCommand.AppendGuid(speventReceiverDefinition.ContextEventType, true);
					}
					else
					{
						spsqlCommand.AppendQuery("null,");
					}
					if (speventReceiverDefinition.ContextId != Guid.Empty)
					{
						spsqlCommand.AppendGuid(speventReceiverDefinition.ContextId, true);
					}
					else
					{
						spsqlCommand.AppendQuery("null,");
					}
					if (speventReceiverDefinition.ContextObjectId != Guid.Empty)
					{
						spsqlCommand.AppendGuid(speventReceiverDefinition.ContextObjectId, true);
					}
					else
					{
						spsqlCommand.AppendQuery("null,");
					}
					bool supportsEventUrlUse = db.SupportsEventUrlUse;
					if (speventReceiverDefinition.ContextCollectionId != Guid.Empty)
					{
						spsqlCommand.AppendGuid(speventReceiverDefinition.ContextCollectionId, supportsEventUrlUse);
					}
					else
					{
						spsqlCommand.AppendQuery("null");
						if (supportsEventUrlUse)
						{
							spsqlCommand.AppendQuery(",");
						}
					}
					if (supportsEventUrlUse)
					{
						spsqlCommand.AppendInt((int)speventReceiverDefinition.UrlUse, false);
					}
					spsqlCommand.AppendQuery(";");
				}
				commandText = spsqlCommand.CommandText;
			}
			return commandText;
		}

		// Token: 0x0600C833 RID: 51251 RVA: 0x005059B4 File Offset: 0x00503BB4
		internal string GetSqlToDeleteEventReceiversFromSite(SPSite site, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
		{
			return this.GetSqlToDeleteEventReceivers(site.ID, Guid.Empty, site.ID, sourceId, sourceType);
		}

		// Token: 0x0600C834 RID: 51252 RVA: 0x005059D0 File Offset: 0x00503BD0
		internal string GetSqlToDeleteEventReceiversFromWeb(SPWeb web, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
		{
			return this.GetSqlToDeleteEventReceivers(web.Site.ID, web.ID, web.ID, sourceId, sourceType);
		}

		// Token: 0x0600C835 RID: 51253 RVA: 0x005059F2 File Offset: 0x00503BF2
		internal string GetSqlToDeleteEventReceiversFromList(SPList list, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
		{
			return this.GetSqlToDeleteEventReceivers(list.ParentWeb.Site.ID, list.ParentWeb.ID, list.ID, sourceId, sourceType);
		}

		// Token: 0x0600C836 RID: 51254 RVA: 0x00505A20 File Offset: 0x00503C20
		private string GetSqlToDeleteEventReceivers(Guid siteId, Guid webId, Guid hostId, byte[] sourceId, SPEventReceiverSource sourceType)
		{
			string commandText;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery(" EXEC proc_DeleteEventReceiversBySourceId ");
				spsqlCommand.AppendBinary(sourceId, true);
				spsqlCommand.AppendInt((int)sourceType, true);
				spsqlCommand.AppendGuid(siteId, true);
				spsqlCommand.AppendGuid(webId, true);
				spsqlCommand.AppendGuid(hostId, false);
				spsqlCommand.AppendQuery(";");
				commandText = spsqlCommand.CommandText;
			}
			return commandText;
		}

		// Token: 0x17003C87 RID: 15495
		public SPEventReceiverDefinition this[int index]
		{
			get
			{
				this.EnsureEventReceivers();
				return this.CreateEventReceiver(index);
			}
		}

		// Token: 0x0600C838 RID: 51256 RVA: 0x00505AAC File Offset: 0x00503CAC
		public bool EventReceiverDefinitionExist(Guid eventReceiverId)
		{
			SPEventReceiverDefinition speventReceiverDefinition = null;
			try
			{
				speventReceiverDefinition = this[eventReceiverId];
			}
			catch
			{
			}
			return speventReceiverDefinition != null;
		}

		// Token: 0x17003C88 RID: 15496
		public SPEventReceiverDefinition this[Guid eventReceiverId]
		{
			[ClientCallableMethod(Name = "GetById", ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read)]
			get
			{
				if (this.m_eventReceiversByIdDict == null)
				{
					this.EnsureEventReceivers();
					this.m_eventReceiversByIdDict = new HybridDictionary();
					foreach (object obj in this)
					{
						SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
						this.m_eventReceiversByIdDict.Add(speventReceiverDefinition.Id, speventReceiverDefinition);
					}
				}
				return (SPEventReceiverDefinition)this.m_eventReceiversByIdDict[eventReceiverId];
			}
		}

		// Token: 0x0600C83A RID: 51258 RVA: 0x00505B74 File Offset: 0x00503D74
		internal object GetEventReceiverField(int index, SPEventReceiverField field)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.m_eventReceivers[(int)field, index];
		}

		// Token: 0x17003C89 RID: 15497
		// (get) Token: 0x0600C83B RID: 51259 RVA: 0x00505B96 File Offset: 0x00503D96
		public SPSite Site
		{
			get
			{
				return this.m_web.Site;
			}
		}

		// Token: 0x17003C8A RID: 15498
		// (get) Token: 0x0600C83C RID: 51260 RVA: 0x00505BA3 File Offset: 0x00503DA3
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x17003C8B RID: 15499
		// (get) Token: 0x0600C83D RID: 51261 RVA: 0x00505BAB File Offset: 0x00503DAB
		internal object Host
		{
			get
			{
				return this.m_host;
			}
		}

		// Token: 0x17003C8C RID: 15500
		// (get) Token: 0x0600C83E RID: 51262 RVA: 0x00505BB4 File Offset: 0x00503DB4
		public Guid HostId
		{
			get
			{
				Guid guid;
				switch (this.m_hostType)
				{
				case SPEventHostType.Site:
					guid = ((SPSite)this.m_host).SiteId;
					break;
				case SPEventHostType.Web:
					guid = ((SPWeb)this.m_host).ID;
					break;
				case SPEventHostType.List:
					guid = ((SPList)this.m_host).ID;
					break;
				default:
					if (this.m_eventReceiverHost != null)
					{
						guid = this.m_eventReceiverHost.GetReceiverHostId;
					}
					else
					{
						guid = Guid.Empty;
					}
					break;
				}
				return guid;
			}
		}

		// Token: 0x17003C8D RID: 15501
		// (get) Token: 0x0600C83F RID: 51263 RVA: 0x00505C32 File Offset: 0x00503E32
		public SPEventHostType HostType
		{
			get
			{
				return this.m_hostType;
			}
		}

		// Token: 0x17003C8E RID: 15502
		// (get) Token: 0x0600C840 RID: 51264 RVA: 0x00505C3A File Offset: 0x00503E3A
		public int ItemId
		{
			get
			{
				return this.m_itemId;
			}
		}

		// Token: 0x0600C841 RID: 51265 RVA: 0x00505C44 File Offset: 0x00503E44
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPEventReceiverDefinition Add()
		{
			SPEventReceiverDefinition speventReceiverDefinition = new SPEventReceiverDefinition(Guid.Empty, this);
			if (this.m_eventReceiverHost != null)
			{
				this.m_eventReceiverHost.AddEventReceiverCallback(speventReceiverDefinition, null);
			}
			return speventReceiverDefinition;
		}

		// Token: 0x0600C842 RID: 51266 RVA: 0x00505C73 File Offset: 0x00503E73
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPEventReceiverDefinition Add(Guid Id)
		{
			return this.Add(Id, null);
		}

		// Token: 0x0600C843 RID: 51267 RVA: 0x00505C80 File Offset: 0x00503E80
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPEventReceiverDefinition Add(Guid Id, SPList contextList)
		{
			SPEventReceiverDefinition speventReceiverDefinition = new SPEventReceiverDefinition(Id, this);
			if (this.m_eventReceiverHost != null)
			{
				this.m_eventReceiverHost.AddEventReceiverCallback(speventReceiverDefinition, contextList);
			}
			return speventReceiverDefinition;
		}

		// Token: 0x0600C844 RID: 51268 RVA: 0x00505CAC File Offset: 0x00503EAC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Add(SPEventReceiverType receiverType, string assembly, string className)
		{
			if (this.IsEventReceiverTypeDisallowed(receiverType))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverTypeDisallowed", new object[]
				{
					receiverType,
					(int)receiverType
				}));
			}
			SPEventReceiverDefinition speventReceiverDefinition = new SPEventReceiverDefinition(Guid.Empty, this);
			speventReceiverDefinition.Type = receiverType;
			speventReceiverDefinition.Assembly = assembly;
			speventReceiverDefinition.Class = className;
			if (this.m_eventReceiverHost != null)
			{
				this.m_eventReceiverHost.AddEventReceiverCallback(speventReceiverDefinition, null);
			}
			speventReceiverDefinition.Update();
		}

		// Token: 0x0600C845 RID: 51269 RVA: 0x00505D30 File Offset: 0x00503F30
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(Name = "Add")]
		internal SPEventReceiverDefinition Add_Client(SPEventReceiverDefinitionCreationInformation eventReceiverCreationInformation)
		{
			if (eventReceiverCreationInformation.Name == null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverNameCannotBeNull", new object[0]));
			}
			SPEventReceiverType type = eventReceiverCreationInformation.Type;
			if (this.IsEventReceiverTypeDisallowed(type))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverTypeDisallowed", new object[]
				{
					type,
					(int)type
				}));
			}
			SPEventReceiverDefinition speventReceiverDefinition = this.Add();
			speventReceiverDefinition.Name = eventReceiverCreationInformation.Name;
			speventReceiverDefinition.Type = eventReceiverCreationInformation.Type;
			speventReceiverDefinition.SequenceNumber = eventReceiverCreationInformation.SequenceNumber;
			speventReceiverDefinition.Synchronization = eventReceiverCreationInformation.Synchronization;
			speventReceiverDefinition.AppIdentifier = ((SPAppRequestContext.Current == null) ? null : SPAppRequestContext.Current.AppIdentifier);
			speventReceiverDefinition.Url = eventReceiverCreationInformation.Url;
			speventReceiverDefinition.Assembly = eventReceiverCreationInformation.Assembly;
			speventReceiverDefinition.Class = eventReceiverCreationInformation.Class;
			if (SPAppRequestContext.Current != null)
			{
				speventReceiverDefinition.AppIdentifier = SPAppRequestContext.Current.AppIdentifier;
			}
			speventReceiverDefinition.Update();
			return speventReceiverDefinition;
		}

		// Token: 0x0600C846 RID: 51270 RVA: 0x00505E34 File Offset: 0x00504034
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Add(SPEventReceiverType receiverType, string url)
		{
			new SPEventReceiverDefinition(Guid.Empty, this)
			{
				Type = receiverType,
				Url = url
			}.Update();
		}

		// Token: 0x0600C847 RID: 51271 RVA: 0x00505E64 File Offset: 0x00504064
		private bool IsEventReceiverTypeDisallowed(SPEventReceiverType receiverType)
		{
			switch (receiverType)
			{
			case SPEventReceiverType.AppInstalled:
			case SPEventReceiverType.AppUpgraded:
			case SPEventReceiverType.AppUninstalling:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x0600C848 RID: 51272 RVA: 0x00505E90 File Offset: 0x00504090
		internal override object ItemAtIndex(int index)
		{
			return this[index];
		}

		// Token: 0x0600C849 RID: 51273 RVA: 0x00505E99 File Offset: 0x00504099
		internal override void Undirty()
		{
			this.EnsureEventReceivers();
		}

		// Token: 0x17003C8F RID: 15503
		// (get) Token: 0x0600C84A RID: 51274 RVA: 0x00505EA1 File Offset: 0x005040A1
		internal override bool IsDirty
		{
			get
			{
				return !this.m_ensured;
			}
		}

		// Token: 0x17003C90 RID: 15504
		// (get) Token: 0x0600C84B RID: 51275 RVA: 0x00505EAC File Offset: 0x005040AC
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureEventReceivers();
				return this.m_count;
			}
		}

		// Token: 0x0600C84C RID: 51276 RVA: 0x00505EBC File Offset: 0x005040BC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
		public void CopyTo(SPEventReceiverDefinition[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException();
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index + i);
			}
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x0600C84D RID: 51277 RVA: 0x00505EF4 File Offset: 0x005040F4
		// (remove) Token: 0x0600C84E RID: 51278 RVA: 0x00505F2C File Offset: 0x0050412C
		internal event EventHandler<SPChangeEntry> Changed;

		// Token: 0x0600C84F RID: 51279 RVA: 0x00505F61 File Offset: 0x00504161
		private void OnChanged(SPChangeEntry ce)
		{
			if (this.Changed == null)
			{
				return;
			}
			this.Changed(this, ce);
		}

		// Token: 0x0600C850 RID: 51280 RVA: 0x00505F79 File Offset: 0x00504179
		internal void AttachMonitor(SPChangeMonitor cm)
		{
			if (this.m_cm != null)
			{
				this.DetachMonitor();
			}
			this.m_cm = cm;
			this.m_cm.Attach(ref this.Changed);
		}

		// Token: 0x0600C851 RID: 51281 RVA: 0x00505FA1 File Offset: 0x005041A1
		internal void DetachMonitor()
		{
			if (this.m_cm != null)
			{
				this.m_cm.Detach(ref this.Changed);
			}
			this.m_cm = null;
		}

		// Token: 0x04008139 RID: 33081
		private const string m_eventNameSpace = "http://schemas.microsoft.com/sharepoint/events";

		// Token: 0x0400813A RID: 33082
		private const string m_eventAbbreviatedNameSpace = "spe";

		// Token: 0x0400813B RID: 33083
		private SPWeb m_web;

		// Token: 0x0400813C RID: 33084
		private object m_host;

		// Token: 0x0400813D RID: 33085
		private ISPEventReceiversHost m_eventReceiverHost;

		// Token: 0x0400813E RID: 33086
		private SPEventHostType m_hostType;

		// Token: 0x0400813F RID: 33087
		private int m_itemId;

		// Token: 0x04008140 RID: 33088
		private bool m_ensured;

		// Token: 0x04008141 RID: 33089
		private int m_count;

		// Token: 0x04008142 RID: 33090
		private object[,] m_eventReceivers;

		// Token: 0x04008143 RID: 33091
		private HybridDictionary m_eventReceiversByIdDict;

		// Token: 0x04008144 RID: 33092
		private SPChangeMonitor m_cm;
	}
}
