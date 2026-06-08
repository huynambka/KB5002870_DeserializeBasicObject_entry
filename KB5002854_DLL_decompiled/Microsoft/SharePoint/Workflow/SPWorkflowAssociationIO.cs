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

namespace Microsoft.SharePoint.Workflow;

[ClassInterface(ClassInterfaceType.None)]
[Guid("BDEADEEE-C265-11d0-BCED-00A0C90AB50F")]
internal class SPWorkflowAssociationIO : ISPWorkflowAssociationIO
{
	private static readonly string rootTag = "WorkflowAssociations";

	public void ImportListAssociations(SPWeb web, string associationsXML, HybridDictionary guidMapper, HybridDictionary contentTypeIdMapper)
	{
		if (!string.IsNullOrEmpty(associationsXML))
		{
			HybridDictionary listCache = new HybridDictionary();
			ImportAssociationsCore(associationsXML, "/WorkflowAssociations/List/WorkflowAssociation", web, listCache, bContentTypeAssociation: false, guidMapper, contentTypeIdMapper);
			ImportAssociationsCore(associationsXML, "/WorkflowAssociations/ContentTypes/WorkflowAssociation", web, listCache, bContentTypeAssociation: true, guidMapper, contentTypeIdMapper);
		}
	}

	public void ImportContentTypeAssociations(SPWeb web, string associationsXML, HybridDictionary guidMapper, HybridDictionary contentTypeIdMapper)
	{
		if (!string.IsNullOrEmpty(associationsXML))
		{
			HybridDictionary listCache = new HybridDictionary();
			ImportAssociationsCore(associationsXML, "/WorkflowAssociations/WorkflowAssociation", web, listCache, bContentTypeAssociation: true, guidMapper, contentTypeIdMapper);
		}
	}

	public void ExportListAssociations(Guid siteId, int nZone, Guid webId, Guid listId, ref byte[] userToken, ref Guid tranLockerId, out string associationsXML)
	{
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		SPList oneList = null;
		SPUtility.SetCurrentThreadLockerId(tranLockerId);
		try
		{
			sPSite = ((userToken == null) ? new SPSite(siteId, (SPUrlZone)nZone) : new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken)));
			sPWeb = sPSite.OpenWeb(webId);
			if (listId != Guid.Empty)
			{
				oneList = sPWeb.Lists[listId];
			}
			ExportListAssociations(sPWeb, oneList, out associationsXML);
		}
		finally
		{
			sPSite?.Dispose();
		}
	}

	public void ImportListAssociations(Guid siteId, int nZone, Guid webId, ref byte[] userToken, ref Guid tranLockerId, string associationsXML, string guidMappingXML, string contentTypeIdMappingXML)
	{
		if (string.IsNullOrEmpty(associationsXML))
		{
			return;
		}
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		HybridDictionary guidMapper = ConvertMappingXmlToDict(guidMappingXML, typeof(Guid));
		HybridDictionary contentTypeIdMapper = ConvertMappingXmlToDict(contentTypeIdMappingXML, typeof(string));
		SPUtility.SetCurrentThreadLockerId(tranLockerId);
		try
		{
			sPSite = ((userToken == null) ? new SPSite(siteId, (SPUrlZone)nZone) : new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken)));
			sPSite.AdministratorOperationMode = true;
			sPWeb = sPSite.OpenWeb(webId);
			ImportListAssociations(sPWeb, associationsXML, guidMapper, contentTypeIdMapper);
		}
		finally
		{
			sPSite?.Dispose();
		}
	}

	public void ExportContentTypeAssociations(Guid siteId, int nZone, Guid webId, ref byte[] userToken, ref Guid tranLockerId, out string associationsXML)
	{
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		SPUtility.SetCurrentThreadLockerId(tranLockerId);
		try
		{
			sPSite = ((userToken == null) ? new SPSite(siteId, (SPUrlZone)nZone) : new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken)));
			sPWeb = sPSite.OpenWeb(webId);
			ExportContentTypeAssociations(sPWeb, out associationsXML);
		}
		finally
		{
			sPSite?.Dispose();
		}
	}

	public void ImportContentTypeAssociations(Guid siteId, int nZone, Guid webId, ref byte[] userToken, ref Guid tranLockerId, string associationsXML, string guidMappingXML, string contentTypeIdMappingXML)
	{
		if (string.IsNullOrEmpty(associationsXML))
		{
			return;
		}
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		HybridDictionary guidMapper = ConvertMappingXmlToDict(guidMappingXML, typeof(Guid));
		HybridDictionary contentTypeIdMapper = ConvertMappingXmlToDict(contentTypeIdMappingXML, typeof(string));
		SPUtility.SetCurrentThreadLockerId(tranLockerId);
		try
		{
			sPSite = ((userToken == null) ? new SPSite(siteId, (SPUrlZone)nZone) : new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken)));
			sPWeb = sPSite.OpenWeb(webId);
			ImportContentTypeAssociations(sPWeb, associationsXML, guidMapper, contentTypeIdMapper);
		}
		finally
		{
			sPSite?.Dispose();
		}
	}

	public void ExportSiteAssociations(Guid siteId, int nZone, Guid webId, ref byte[] userToken, ref Guid tranLockerId, out string associationsXML)
	{
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		SPUtility.SetCurrentThreadLockerId(tranLockerId);
		try
		{
			sPSite = ((userToken == null) ? new SPSite(siteId, (SPUrlZone)nZone) : new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken)));
			sPWeb = sPSite.OpenWeb(webId);
			ExportSiteAssociations(sPWeb, out associationsXML);
		}
		finally
		{
			sPSite?.Dispose();
		}
	}

	public void ImportSiteAssociations(Guid siteId, int nZone, Guid webId, ref byte[] userToken, ref Guid tranLockerId, string associationsXML, string guidMappingXML, string contentTypeIdMappingXML)
	{
		if (string.IsNullOrEmpty(associationsXML))
		{
			return;
		}
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		HybridDictionary guidMapper = ConvertMappingXmlToDict(guidMappingXML, typeof(Guid));
		HybridDictionary contentTypeIdMapper = ConvertMappingXmlToDict(contentTypeIdMappingXML, typeof(string));
		SPUtility.SetCurrentThreadLockerId(tranLockerId);
		try
		{
			sPSite = ((userToken == null) ? new SPSite(siteId, (SPUrlZone)nZone) : new SPSite(siteId, (SPUrlZone)nZone, new SPUserToken(userToken)));
			sPWeb = sPSite.OpenWeb(webId);
			ImportAssociationsCore(associationsXML, "/WorkflowAssociations/Site/WorkflowAssociation", sPWeb, null, bContentTypeAssociation: false, guidMapper, contentTypeIdMapper);
		}
		finally
		{
			sPSite?.Dispose();
		}
	}

	private void ImportAssociationsCore(string associationsXML, string parentXPath, SPWeb web, HybridDictionary listCache, bool bContentTypeAssociation, HybridDictionary guidMapper, HybridDictionary contentTypeIdMapper)
	{
		int iD = web.CurrentUser.ID;
		bool flag = guidMapper != null && guidMapper.Count > 0;
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(associationsXML));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(xmlTextReader);
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(parentXPath);
		foreach (XmlNode item in xmlNodeList)
		{
			try
			{
				SPList sPList;
				if (item.Attributes["ListId"] != null)
				{
					Guid guid = new Guid(item.Attributes["ListId"].Value);
					if (flag)
					{
						guid = (Guid)guidMapper[guid];
					}
					if (listCache.Contains(guid))
					{
						sPList = (SPList)listCache[guid];
					}
					else
					{
						sPList = web.Lists[guid];
						listCache.Add(guid, sPList);
					}
				}
				else
				{
					sPList = null;
				}
				SPWorkflowAssociation sPWorkflowAssociation = new SPWorkflowAssociation();
				sPWorkflowAssociation.Import(web, sPList, item.FirstChild.ChildNodes, guidMapper, contentTypeIdMapper, iD);
				if (sPList != null)
				{
					if (bContentTypeAssociation)
					{
						sPList.ContentTypes[sPWorkflowAssociation.ContentTypeId].WorkflowAssociations.Add(sPWorkflowAssociation);
					}
					else
					{
						sPList.WorkflowAssociations.Add(sPWorkflowAssociation);
					}
				}
				else if (bContentTypeAssociation)
				{
					web.AvailableContentTypes[sPWorkflowAssociation.ContentTypeId].WorkflowAssociations.Add(sPWorkflowAssociation);
				}
				else
				{
					web.WorkflowAssociations.Add(sPWorkflowAssociation);
				}
			}
			catch
			{
			}
		}
	}

	public void ExportContentTypeAssociations(SPWeb web, out string associationsXML)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder2, CultureInfo.InvariantCulture));
		associationsXML = null;
		xmlTextWriter.WriteStartElement(rootTag);
		xmlTextWriter.WriteAttributeString("List", "FALSE");
		stringBuilder.Append("<");
		stringBuilder.Append(rootTag);
		stringBuilder.Append(">");
		if (ExportContentTypeAssociationsCore(stringBuilder, web.Site, web.AvailableContentTypes, Guid.Empty))
		{
			stringBuilder.Append("</");
			stringBuilder.Append(rootTag);
			stringBuilder.Append(">");
			xmlTextWriter.WriteCData(stringBuilder.ToString());
			xmlTextWriter.WriteEndElement();
			associationsXML = stringBuilder2.ToString();
		}
	}

	private void ExportListAssociations(SPWeb web, SPList oneList, out string associationsXML)
	{
		ICollection collection = null;
		bool flag = false;
		associationsXML = null;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder2, CultureInfo.InvariantCulture));
		if (oneList == null)
		{
			collection = web.Lists;
		}
		else
		{
			Collection<SPList> collection2 = new Collection<SPList>();
			collection2.Add(oneList);
			collection = collection2;
		}
		xmlTextWriter.WriteStartElement(rootTag);
		xmlTextWriter.WriteAttributeString("List", "TRUE");
		stringBuilder.Append("<");
		stringBuilder.Append(rootTag);
		stringBuilder.Append(">");
		foreach (SPList item in collection)
		{
			if (item.WorkflowsAssociated)
			{
				stringBuilder.Append("<List>");
				flag |= item.WorkflowAssociations.ExportXml(stringBuilder, item.ID);
				stringBuilder.Append("</List>");
				stringBuilder.Append("<ContentTypes>");
				flag |= ExportContentTypeAssociationsCore(stringBuilder, web.Site, item.ContentTypes, item.ID);
				stringBuilder.Append("</ContentTypes>");
			}
		}
		if (flag)
		{
			stringBuilder.Append("</");
			stringBuilder.Append(rootTag);
			stringBuilder.Append(">");
			xmlTextWriter.WriteCData(stringBuilder.ToString());
			xmlTextWriter.WriteEndElement();
			associationsXML = stringBuilder2.ToString();
		}
	}

	public void ExportSiteAssociations(SPWeb web, out string associationsXML)
	{
		bool flag = false;
		associationsXML = null;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder2, CultureInfo.InvariantCulture));
		xmlTextWriter.WriteStartElement(rootTag);
		xmlTextWriter.WriteAttributeString("List", "FALSE");
		stringBuilder.Append("<");
		stringBuilder.Append(rootTag);
		stringBuilder.Append(">");
		stringBuilder.Append("<Site>");
		flag |= web.WorkflowAssociations.ExportXml(stringBuilder, Guid.Empty);
		stringBuilder.Append("</Site>");
		if (flag)
		{
			stringBuilder.Append("</");
			stringBuilder.Append(rootTag);
			stringBuilder.Append(">");
			xmlTextWriter.WriteCData(stringBuilder.ToString());
			xmlTextWriter.WriteEndElement();
			associationsXML = stringBuilder2.ToString();
		}
	}

	private bool ExportContentTypeAssociationsCore(StringBuilder strXml, SPSite site, SPContentTypeCollection ctc, Guid listId)
	{
		bool flag = false;
		foreach (SPContentType item in ctc)
		{
			flag |= item.WorkflowAssociations.ExportXml(strXml, listId);
		}
		return flag;
	}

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
}
