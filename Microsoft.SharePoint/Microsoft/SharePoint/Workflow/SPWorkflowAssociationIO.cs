using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200251D RID: 9501
	[Guid("BDEADEEE-C265-11d0-BCED-00A0C90AB50F")]
	[ClassInterface(ClassInterfaceType.None)]
	internal class SPWorkflowAssociationIO : ISPWorkflowAssociationIO
	{
		// Token: 0x06017524 RID: 95524 RVA: 0x008E7DF8 File Offset: 0x008E5FF8
		public void ImportListAssociations(SPWeb web, string associationsXML, HybridDictionary guidMapper, HybridDictionary contentTypeIdMapper)
		{
			if (string.IsNullOrEmpty(associationsXML))
			{
				return;
			}
			HybridDictionary hybridDictionary = new HybridDictionary();
			this.ImportAssociationsCore(associationsXML, "/WorkflowAssociations/List/WorkflowAssociation", web, hybridDictionary, false, guidMapper, contentTypeIdMapper);
			this.ImportAssociationsCore(associationsXML, "/WorkflowAssociations/ContentTypes/WorkflowAssociation", web, hybridDictionary, true, guidMapper, contentTypeIdMapper);
		}

		// Token: 0x06017525 RID: 95525 RVA: 0x008E7E38 File Offset: 0x008E6038
		public void ImportContentTypeAssociations(SPWeb web, string associationsXML, HybridDictionary guidMapper, HybridDictionary contentTypeIdMapper)
		{
			if (string.IsNullOrEmpty(associationsXML))
			{
				return;
			}
			HybridDictionary hybridDictionary = new HybridDictionary();
			this.ImportAssociationsCore(associationsXML, "/WorkflowAssociations/WorkflowAssociation", web, hybridDictionary, true, guidMapper, contentTypeIdMapper);
		}

		// Token: 0x06017526 RID: 95526 RVA: 0x008E7E68 File Offset: 0x008E6068
		public void ExportListAssociations(Guid siteId, int nZone, Guid webId, Guid listId, ref byte[] userToken, ref Guid tranLockerId, out string associationsXML)
		{
			SPSite spsite = null;
			SPList splist = null;
			SPUtility.SetCurrentThreadLockerId(tranLockerId);
			try
			{
				if (userToken != null)
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken));
				}
				else
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone);
				}
				SPWeb spweb = spsite.OpenWeb(webId);
				if (listId != Guid.Empty)
				{
					splist = spweb.Lists[listId];
				}
				this.ExportListAssociations(spweb, splist, out associationsXML);
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
		}

		// Token: 0x06017527 RID: 95527 RVA: 0x008E7EF4 File Offset: 0x008E60F4
		public void ImportListAssociations(Guid siteId, int nZone, Guid webId, ref byte[] userToken, ref Guid tranLockerId, string associationsXML, string guidMappingXML, string contentTypeIdMappingXML)
		{
			if (string.IsNullOrEmpty(associationsXML))
			{
				return;
			}
			SPSite spsite = null;
			HybridDictionary hybridDictionary = this.ConvertMappingXmlToDict(guidMappingXML, typeof(Guid));
			HybridDictionary hybridDictionary2 = this.ConvertMappingXmlToDict(contentTypeIdMappingXML, typeof(string));
			SPUtility.SetCurrentThreadLockerId(tranLockerId);
			try
			{
				if (userToken != null)
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken));
				}
				else
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone);
				}
				spsite.AdministratorOperationMode = true;
				SPWeb spweb = spsite.OpenWeb(webId);
				this.ImportListAssociations(spweb, associationsXML, hybridDictionary, hybridDictionary2);
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
		}

		// Token: 0x06017528 RID: 95528 RVA: 0x008E7F9C File Offset: 0x008E619C
		public void ExportContentTypeAssociations(Guid siteId, int nZone, Guid webId, ref byte[] userToken, ref Guid tranLockerId, out string associationsXML)
		{
			SPSite spsite = null;
			SPUtility.SetCurrentThreadLockerId(tranLockerId);
			try
			{
				if (userToken != null)
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken));
				}
				else
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone);
				}
				SPWeb spweb = spsite.OpenWeb(webId);
				this.ExportContentTypeAssociations(spweb, out associationsXML);
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
		}

		// Token: 0x06017529 RID: 95529 RVA: 0x008E8008 File Offset: 0x008E6208
		public void ImportContentTypeAssociations(Guid siteId, int nZone, Guid webId, ref byte[] userToken, ref Guid tranLockerId, string associationsXML, string guidMappingXML, string contentTypeIdMappingXML)
		{
			if (string.IsNullOrEmpty(associationsXML))
			{
				return;
			}
			SPSite spsite = null;
			HybridDictionary hybridDictionary = this.ConvertMappingXmlToDict(guidMappingXML, typeof(Guid));
			HybridDictionary hybridDictionary2 = this.ConvertMappingXmlToDict(contentTypeIdMappingXML, typeof(string));
			SPUtility.SetCurrentThreadLockerId(tranLockerId);
			try
			{
				if (userToken != null)
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken));
				}
				else
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone);
				}
				SPWeb spweb = spsite.OpenWeb(webId);
				this.ImportContentTypeAssociations(spweb, associationsXML, hybridDictionary, hybridDictionary2);
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
		}

		// Token: 0x0601752A RID: 95530 RVA: 0x008E80A8 File Offset: 0x008E62A8
		public void ExportSiteAssociations(Guid siteId, int nZone, Guid webId, ref byte[] userToken, ref Guid tranLockerId, out string associationsXML)
		{
			SPSite spsite = null;
			SPUtility.SetCurrentThreadLockerId(tranLockerId);
			try
			{
				if (userToken != null)
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken));
				}
				else
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone);
				}
				SPWeb spweb = spsite.OpenWeb(webId);
				this.ExportSiteAssociations(spweb, out associationsXML);
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
		}

		// Token: 0x0601752B RID: 95531 RVA: 0x008E8114 File Offset: 0x008E6314
		public void ImportSiteAssociations(Guid siteId, int nZone, Guid webId, ref byte[] userToken, ref Guid tranLockerId, string associationsXML, string guidMappingXML, string contentTypeIdMappingXML)
		{
			if (string.IsNullOrEmpty(associationsXML))
			{
				return;
			}
			SPSite spsite = null;
			HybridDictionary hybridDictionary = this.ConvertMappingXmlToDict(guidMappingXML, typeof(Guid));
			HybridDictionary hybridDictionary2 = this.ConvertMappingXmlToDict(contentTypeIdMappingXML, typeof(string));
			SPUtility.SetCurrentThreadLockerId(tranLockerId);
			try
			{
				if (userToken != null)
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken));
				}
				else
				{
					spsite = new SPSite(siteId, (SPUrlZone)nZone);
				}
				SPWeb spweb = spsite.OpenWeb(webId);
				this.ImportAssociationsCore(associationsXML, "/WorkflowAssociations/Site/WorkflowAssociation", spweb, null, false, hybridDictionary, hybridDictionary2);
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
		}

		// Token: 0x0601752C RID: 95532 RVA: 0x008E81BC File Offset: 0x008E63BC
		private void ImportAssociationsCore(string associationsXML, string parentXPath, SPWeb web, HybridDictionary listCache, bool bContentTypeAssociation, HybridDictionary guidMapper, HybridDictionary contentTypeIdMapper)
		{
			int id = web.CurrentUser.ID;
			bool flag = guidMapper != null && guidMapper.Count > 0;
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(associationsXML));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlTextReader);
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes(parentXPath);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				try
				{
					SPList splist;
					if (xmlNode.Attributes["ListId"] != null)
					{
						Guid guid = new Guid(xmlNode.Attributes["ListId"].Value);
						if (flag)
						{
							guid = (Guid)guidMapper[guid];
						}
						if (listCache.Contains(guid))
						{
							splist = (SPList)listCache[guid];
						}
						else
						{
							splist = web.Lists[guid];
							listCache.Add(guid, splist);
						}
					}
					else
					{
						splist = null;
					}
					SPWorkflowAssociation spworkflowAssociation = new SPWorkflowAssociation();
					spworkflowAssociation.Import(web, splist, xmlNode.FirstChild.ChildNodes, guidMapper, contentTypeIdMapper, id);
					if (splist != null)
					{
						if (bContentTypeAssociation)
						{
							splist.ContentTypes[spworkflowAssociation.ContentTypeId].WorkflowAssociations.Add(spworkflowAssociation);
						}
						else
						{
							splist.WorkflowAssociations.Add(spworkflowAssociation);
						}
					}
					else if (bContentTypeAssociation)
					{
						web.AvailableContentTypes[spworkflowAssociation.ContentTypeId].WorkflowAssociations.Add(spworkflowAssociation);
					}
					else
					{
						web.WorkflowAssociations.Add(spworkflowAssociation);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x0601752D RID: 95533 RVA: 0x008E83A8 File Offset: 0x008E65A8
		public void ExportContentTypeAssociations(SPWeb web, out string associationsXML)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder2, CultureInfo.InvariantCulture));
			associationsXML = null;
			xmlTextWriter.WriteStartElement(SPWorkflowAssociationIO.rootTag);
			xmlTextWriter.WriteAttributeString("List", "FALSE");
			stringBuilder.Append("<");
			stringBuilder.Append(SPWorkflowAssociationIO.rootTag);
			stringBuilder.Append(">");
			if (this.ExportContentTypeAssociationsCore(stringBuilder, web.Site, web.AvailableContentTypes, Guid.Empty))
			{
				stringBuilder.Append("</");
				stringBuilder.Append(SPWorkflowAssociationIO.rootTag);
				stringBuilder.Append(">");
				xmlTextWriter.WriteCData(stringBuilder.ToString());
				xmlTextWriter.WriteEndElement();
				associationsXML = stringBuilder2.ToString();
			}
		}

		// Token: 0x0601752E RID: 95534 RVA: 0x008E846C File Offset: 0x008E666C
		private void ExportListAssociations(SPWeb web, SPList oneList, out string associationsXML)
		{
			bool flag = false;
			associationsXML = null;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder2, CultureInfo.InvariantCulture));
			ICollection collection;
			if (oneList == null)
			{
				collection = web.Lists;
			}
			else
			{
				collection = new Collection<SPList> { oneList };
			}
			xmlTextWriter.WriteStartElement(SPWorkflowAssociationIO.rootTag);
			xmlTextWriter.WriteAttributeString("List", "TRUE");
			stringBuilder.Append("<");
			stringBuilder.Append(SPWorkflowAssociationIO.rootTag);
			stringBuilder.Append(">");
			foreach (object obj in collection)
			{
				SPList splist = (SPList)obj;
				if (splist.WorkflowsAssociated)
				{
					stringBuilder.Append("<List>");
					flag |= splist.WorkflowAssociations.ExportXml(stringBuilder, splist.ID);
					stringBuilder.Append("</List>");
					stringBuilder.Append("<ContentTypes>");
					flag |= this.ExportContentTypeAssociationsCore(stringBuilder, web.Site, splist.ContentTypes, splist.ID);
					stringBuilder.Append("</ContentTypes>");
				}
			}
			if (flag)
			{
				stringBuilder.Append("</");
				stringBuilder.Append(SPWorkflowAssociationIO.rootTag);
				stringBuilder.Append(">");
				xmlTextWriter.WriteCData(stringBuilder.ToString());
				xmlTextWriter.WriteEndElement();
				associationsXML = stringBuilder2.ToString();
			}
		}

		// Token: 0x0601752F RID: 95535 RVA: 0x008E85FC File Offset: 0x008E67FC
		public void ExportSiteAssociations(SPWeb web, out string associationsXML)
		{
			bool flag = false;
			associationsXML = null;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder2, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement(SPWorkflowAssociationIO.rootTag);
			xmlTextWriter.WriteAttributeString("List", "FALSE");
			stringBuilder.Append("<");
			stringBuilder.Append(SPWorkflowAssociationIO.rootTag);
			stringBuilder.Append(">");
			stringBuilder.Append("<Site>");
			flag |= web.WorkflowAssociations.ExportXml(stringBuilder, Guid.Empty);
			stringBuilder.Append("</Site>");
			if (flag)
			{
				stringBuilder.Append("</");
				stringBuilder.Append(SPWorkflowAssociationIO.rootTag);
				stringBuilder.Append(">");
				xmlTextWriter.WriteCData(stringBuilder.ToString());
				xmlTextWriter.WriteEndElement();
				associationsXML = stringBuilder2.ToString();
			}
		}

		// Token: 0x06017530 RID: 95536 RVA: 0x008E86D8 File Offset: 0x008E68D8
		private bool ExportContentTypeAssociationsCore(StringBuilder strXml, SPSite site, SPContentTypeCollection ctc, Guid listId)
		{
			bool flag = false;
			foreach (object obj in ctc)
			{
				SPContentType spcontentType = (SPContentType)obj;
				flag |= spcontentType.WorkflowAssociations.ExportXml(strXml, listId);
			}
			return flag;
		}

		// Token: 0x06017531 RID: 95537 RVA: 0x008E873C File Offset: 0x008E693C
		private HybridDictionary ConvertMappingXmlToDict(string mappingXML, Type mapType)
		{
			HybridDictionary hybridDictionary = null;
			if (!string.IsNullOrEmpty(mappingXML))
			{
				hybridDictionary = new HybridDictionary();
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(mappingXML));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.Read();
				while (!xmlTextReader.EOF)
				{
					xmlTextReader.Read();
					if (xmlTextReader.IsStartElement())
					{
						object obj = xmlTextReader.GetAttribute("k");
						object obj2 = xmlTextReader.GetAttribute("v");
						if (mapType == typeof(Guid))
						{
							obj = new Guid((string)obj);
							obj2 = new Guid((string)obj2);
						}
						hybridDictionary.Add(obj, obj2);
					}
				}
			}
			return hybridDictionary;
		}

		// Token: 0x0400F147 RID: 61767
		private static readonly string rootTag = "WorkflowAssociations";
	}
}
