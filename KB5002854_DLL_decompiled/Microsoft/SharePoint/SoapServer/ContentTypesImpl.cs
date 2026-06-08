using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class ContentTypesImpl : SPBaseImpl, IContentTypes
{
	private const string OfficeClientUserAgentSubstring = "Microsoft Office";

	private const string SyncClientUserAgentSubstring = "SkyDrive Pro";

	private const string WorkspaceClientUserAgentSubstring = "Sharepoint Workspace";

	private const string XPath_Fields = "/ContentType/Fields/Field";

	private const string XPath_OpenByDefaultDoc = "/ContentType/XmlDocuments/XmlDocument";

	private const string XPath_OpenByDefault = "./custns:customXsn/custns:openByDefault";

	private const string AttrName_Name = "Name";

	private const string AttrName_Required = "Required";

	private const string AttrValue_False = "False";

	internal const string GuidFormat = "B";

	public ContentTypesImpl(WebService webService)
		: base(webService)
	{
	}

	public SPChunkedStringBuffer GetListContentTypesAndProps(string listName, string contentTypeId, IListData iListData, string propPrefix, bool includeWebProps)
	{
		SPList sPList = GetSPList(listName, bGetMetaData: false);
		SPChunkedStringBuffer listContentTypes = GetListContentTypes(sPList, contentTypeId);
		SPChunkedStringBuffer listWebPropertiesWithPrefix = iListData.GetListWebPropertiesWithPrefix(sPList, propPrefix, includeWebProps);
		try
		{
			listContentTypes.Append(listWebPropertiesWithPrefix);
			return listContentTypes;
		}
		finally
		{
			((IDisposable)listWebPropertiesWithPrefix)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetListContentTypes(string listName, string contentTypeId)
	{
		SPList sPList = GetSPList(listName, bGetMetaData: false);
		return GetListContentTypes(sPList, contentTypeId);
	}

	public SPChunkedStringBuffer GetListContentTypes(SPList list, string contentTypeId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("ContentTypes");
			SPContentTypeCollection contentTypes = list.ContentTypes;
			try
			{
				if (!list.IsUserInformationList)
				{
					SetAttributesForContentTypeOrder(list, val2);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684955443u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "ContentTypeOrder for list {1} in web {2} threw exception. Exception Message : {0}", new object[4] { ex.Message, list.ID, list.ParentWebUrl, list.TemplateFeatureId });
			}
			bool flag = false;
			SPContentTypeId val3 = default(SPContentTypeId);
			((SPContentTypeId)(ref val3))._002Ector("0x");
			try
			{
				SPContentTypeId val4 = default(SPContentTypeId);
				((SPContentTypeId)(ref val4))._002Ector(contentTypeId);
				val3 = contentTypes.BestMatch(val4);
				flag = true;
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			foreach (SPContentType item in (SPBaseCollection)contentTypes)
			{
				SPContentType val5 = item;
				((XmlWriter)(object)val2).WriteStartElement("ContentType");
				((XmlWriter)(object)val2).WriteAttributeString("Name", val5.Name);
				((XmlWriter)(object)val2).WriteAttributeString("ID", ((object)val5.Id/*cast due to .constrained prefix*/).ToString());
				((XmlWriter)(object)val2).WriteAttributeString("Description", val5.Description);
				((XmlWriter)(object)val2).WriteAttributeString("Scope", val5.Web.Site.MakeFullUrl(val5.Scope));
				((XmlWriter)(object)val2).WriteAttributeString("Version", val5.Version.ToString(CultureInfo.InvariantCulture));
				if (flag && val5.Id == val3)
				{
					((XmlWriter)(object)val2).WriteAttributeString("BestMatch", "TRUE");
				}
				val5.XmlDocuments.Save((XmlWriter)(object)val2, false);
				((XmlWriter)(object)val2).WriteEndElement();
				if (list.ForceDefaultContentType)
				{
					break;
				}
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (base.Context.Request != null && SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent))
		{
			string value = Guid.Empty.ToString("B");
			string value2 = ((object)(SPListTemplateType)(-1)).ToString();
			string text = "Undefined";
			string value3 = ((object)(WebTemplate)(-1)).ToString();
			if (list != null)
			{
				_ = list.ID;
				value = list.ID.ToString("B");
				value2 = ((object)list.BaseTemplate).ToString();
				if (list.ParentWeb != null)
				{
					value3 = list.ParentWeb.WebTemplateId.ToString();
					text = ((list.ParentWeb.CurrentUser != null) ? list.ParentWeb.CurrentUser.IsSiteAdmin.ToString() : text);
				}
			}
			SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(19973252u), "Groove GetListContentTypes request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
			{
				{ "ListId", value },
				{ "SPListTemplateType", value2 },
				{ "IsSiteAdmin", text },
				{ "WebTemplateId", value3 }
			}, (string)null);
		}
		return val;
	}

	private void SetAttributesForContentTypeOrder(SPList list, SPXmlTextWriter w)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!list.AllowContentTypes)
		{
			return;
		}
		IList<SPContentType> list2 = list.RootFolder.UniqueContentTypeOrder;
		if (list2 == null || list2.Count == 0)
		{
			list2 = list.DefaultContentTypeOrder;
		}
		if (list2 == null || list2.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPContentType item in list2)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(((object)item.Id/*cast due to .constrained prefix*/).ToString());
		}
		if (stringBuilder.Length > 0)
		{
			((XmlWriter)(object)w).WriteAttributeString("ContentTypeOrder", stringBuilder.ToString());
		}
	}

	public SPChunkedStringBuffer GetListContentType(string listName, string contentTypeId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected O, but got Unknown
		SPList sPList = GetSPList(listName, bGetMetaData: false);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeId);
		SPContentType val2 = sPList.ContentTypes[val];
		SPChunkedStringBuffer val3 = new SPChunkedStringBuffer();
		SPXmlTextWriter val4 = new SPXmlTextWriter(val3);
		try
		{
			val2.GetSchemaXml((XmlTextWriter)(object)val4);
			((XmlWriter)(object)val4).Flush();
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
		if ((VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DocumentWebParserDisabled) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DocumentTurnOffParserEnabledUpgrade)) && sPList.ParserDisabled && HttpContext.Current != null && HttpContext.Current.Request != null && !string.IsNullOrEmpty(HttpContext.Current.Request.UserAgent) && HttpContext.Current.Request.UserAgent.IndexOf("Microsoft Office", StringComparison.OrdinalIgnoreCase) > -1 && HttpContext.Current.Request.UserAgent.IndexOf("SkyDrive Pro", StringComparison.OrdinalIgnoreCase) < 0 && HttpContext.Current.Request.UserAgent.IndexOf("Sharepoint Workspace", StringComparison.OrdinalIgnoreCase) < 0)
		{
			SPMonitoredScope val5 = new SPMonitoredScope("ContentType XML touchup for parser off", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				ULS.SendTraceTag(6833249u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "SPList parser is off. Touch up the GetListContentType SOAP response for Office Clients (excluding sync client) to not show custom properties in the panel");
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(((object)val3).ToString());
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/ContentType/Fields/Field");
				if (xmlNodeList != null)
				{
					foreach (XmlNode item in xmlNodeList)
					{
						if (item.Attributes != null && item.Attributes["Required"] != null && !string.Equals(item.Attributes["Required"].Value, "False", StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(6833250u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Touching up the GetListContentType SOAP response: make property [{0}] NON-Required", new object[1] { (item.Attributes["Name"] == null) ? "Unknown" : item.Attributes["Name"].Value });
							item.Attributes["Required"].Value = "False".ToUpper(CultureInfo.InvariantCulture);
						}
					}
				}
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("custns", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
				XmlNodeList xmlNodeList2 = xmlDocument.SelectNodes("/ContentType/XmlDocuments/XmlDocument");
				if (xmlNodeList2 != null)
				{
					foreach (XmlNode item2 in xmlNodeList2)
					{
						XmlNode xmlNode3 = item2.SelectSingleNode("./custns:customXsn/custns:openByDefault", xmlNamespaceManager);
						if (xmlNode3 != null && !string.Equals(xmlNode3.InnerText, "False", StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(6833251u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Touching up the GetListContentType SOAP response: found [openByDefaultNode] that is not False and force it to be False");
							xmlNode3.InnerText = "False";
						}
					}
				}
				val3 = new SPChunkedStringBuffer(xmlDocument.ToString());
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		if (base.Context.Request != null && SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent))
		{
			string value = Guid.Empty.ToString("B");
			string value2 = ((object)(SPListTemplateType)(-1)).ToString();
			string text = "Undefined";
			string value3 = ((object)(WebTemplate)(-1)).ToString();
			if (sPList != null)
			{
				_ = sPList.ID;
				value = sPList.ID.ToString("B");
				value2 = ((object)sPList.BaseTemplate).ToString();
				if (sPList.ParentWeb != null)
				{
					value3 = sPList.ParentWeb.WebTemplateId.ToString();
					text = ((sPList.ParentWeb.CurrentUser != null) ? sPList.ParentWeb.CurrentUser.IsSiteAdmin.ToString() : text);
				}
			}
			SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(19973253u), "Groove GetListContentType request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
			{
				{ "ListId", value },
				{ "SPListTemplateType", value2 },
				{ "IsSiteAdmin", text },
				{ "WebTemplateId", value3 }
			}, (string)null);
		}
		return val3;
	}

	public string CreateContentType(string listName, string displayName, string parentTypeID, string fields, string contentTypeProperties, string addToView)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = base.Web;
		SPList sPList = GetSPList(listName, bGetMetaData: false);
		((SPSecurableObject)sPList).CheckPermissions((SPBasePermissions)2048);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(parentTypeID);
		SPContentType val2 = web.AvailableContentTypes[val];
		SPContentType val3 = new SPContentType(val2, sPList.ContentTypes, displayName);
		val3.ReadOnly = false;
		if ((int)sPList.BaseTemplate == 107 && ((SPContentTypeId)(ref val)).IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
		{
			sPList.PrepForWorkflow(val3);
		}
		else
		{
			sPList.ContentTypes.Add(val3);
		}
		SPChunkedStringBuffer val4 = new SPChunkedStringBuffer();
		try
		{
			SPXmlTextWriter val5 = new SPXmlTextWriter(val4);
			try
			{
				UpdateContentType((XmlTextWriter)(object)val5, sPList, web, val3, contentTypeProperties, fields, string.Empty, string.Empty, addToView);
				((XmlWriter)(object)val5).Flush();
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
		return ((object)val3.Id/*cast due to .constrained prefix*/).ToString();
	}

	public SPChunkedStringBuffer UpdateContentType(string listName, string contentTypeId, string contentTypeProperties, string newFields, string updateFields, string deleteFields, string addToView)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		SPList sPList = GetSPList(listName, bGetMetaData: false);
		((SPSecurableObject)sPList).CheckPermissions((SPBasePermissions)2048);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeId);
		SPContentType contentType = sPList.ContentTypes[val];
		SPChunkedStringBuffer val2 = new SPChunkedStringBuffer();
		SPXmlTextWriter val3 = new SPXmlTextWriter(val2);
		try
		{
			UpdateContentType((XmlTextWriter)(object)val3, sPList, base.Web, contentType, contentTypeProperties, newFields, updateFields, deleteFields, addToView);
			((XmlWriter)(object)val3).Flush();
			return val2;
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	public string DeleteContentType(string listName, string contentTypeId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		SPList sPList = GetSPList(listName, bGetMetaData: false);
		((SPSecurableObject)sPList).CheckPermissions((SPBasePermissions)2048);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeId);
		sPList.ContentTypes.Delete(val);
		sPList.Update();
		return "<Success/>";
	}

	public string UpdateContentTypeXmlDocument(string listName, string contentTypeId, string newDocument)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		SPList sPList = GetSPList(listName, bGetMetaData: false);
		((SPSecurableObject)sPList).CheckPermissions((SPBasePermissions)2048);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeId);
		SPContentType val2 = sPList.ContentTypes[val];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(newDocument)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		try
		{
			if (val2.XmlDocuments[xmlDocument.DocumentElement.NamespaceURI] != null)
			{
				val2.XmlDocuments.Delete(xmlDocument.DocumentElement.NamespaceURI);
			}
		}
		catch
		{
		}
		val2.XmlDocuments.Add(xmlDocument);
		val2.Update();
		return "<Success/>";
	}

	public string DeleteContentTypeXmlDocument(string listName, string contentTypeId, string documentUri)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		SPList sPList = GetSPList(listName, bGetMetaData: false);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeId);
		((SPSecurableObject)sPList).CheckPermissions((SPBasePermissions)2048);
		SPContentType val2 = sPList.ContentTypes[val];
		val2.XmlDocuments.Delete(documentUri);
		return "<Success/>";
	}

	public string ApplyContentTypeTemplateToList(string webUrl, string contentTypeId, string listName)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		SPList sPList = GetSPList(listName, bGetMetaData: false);
		((SPSecurableObject)sPList).CheckPermissions((SPBasePermissions)2048);
		SPWeb web = base.Web;
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)2048);
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)262144);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeId);
		SPContentType val2 = web.AvailableContentTypes[val];
		if ((int)sPList.BaseTemplate == 107 && ((SPContentTypeId)(ref val)).IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
		{
			sPList.PrepForWorkflow(val2);
		}
		else
		{
			sPList.ContentTypes.Add(val2);
		}
		sPList.Update();
		return "<Success/>";
	}

	public SPChunkedStringBuffer GetContentTypeTemplates()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPWeb web = base.Web;
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)2048);
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)262144);
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			GetGeneralContentTypes((XmlTextWriter)(object)val2, web.AvailableContentTypes);
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetContentTypeTemplate(string contentTypeId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		SPWeb web = base.Web;
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)2048);
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)262144);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeId);
		SPContentType val2 = web.AvailableContentTypes[val];
		SPChunkedStringBuffer val3 = new SPChunkedStringBuffer();
		SPXmlTextWriter val4 = new SPXmlTextWriter(val3);
		try
		{
			val2.GetSchemaXml((XmlTextWriter)(object)val4);
			((XmlWriter)(object)val4).Flush();
			return val3;
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
	}

	public string CreateContentTypeTemplate(string displayName, string parentType, string newFields, string contentTypeProperties)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = base.Web;
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)2048);
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)262144);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(parentType);
		SPContentType val2 = web.AvailableContentTypes[val];
		if (val2 == null)
		{
			throw new SPException(SPResource.GetString("ParentContentTypeDoesNotExist", new object[0]));
		}
		SPContentType val3 = new SPContentType(val2, web.ContentTypes, displayName);
		val3.ReadOnly = false;
		web.ContentTypes.Add(val3);
		SPChunkedStringBuffer val4 = new SPChunkedStringBuffer();
		try
		{
			SPXmlTextWriter val5 = new SPXmlTextWriter(val4);
			try
			{
				UpdateContentType((XmlTextWriter)(object)val5, null, web, val3, contentTypeProperties, newFields, string.Empty, string.Empty, string.Empty);
				((XmlWriter)(object)val5).Flush();
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
		return ((object)val3.Id/*cast due to .constrained prefix*/).ToString();
	}

	public SPChunkedStringBuffer UpdateContentTypeTemplate(string contentTypeId, string contentTypeProperties, string newFields, string updateFields, string deleteFields)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		SPWeb web = base.Web;
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)2048);
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)262144);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeId);
		SPContentType contentType = web.ContentTypes[val];
		SPChunkedStringBuffer val2 = new SPChunkedStringBuffer();
		SPXmlTextWriter val3 = new SPXmlTextWriter(val2);
		try
		{
			UpdateContentType((XmlTextWriter)(object)val3, null, web, contentType, contentTypeProperties, newFields, updateFields, deleteFields, string.Empty);
			((XmlWriter)(object)val3).Flush();
			return val2;
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	public string DeleteContentTypeTemplate(string contentTypeId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = base.Web;
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)2048);
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)262144);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeId);
		web.ContentTypes.Delete(val);
		return "<Success/>";
	}

	public string UpdateContentTypeTemplateXmlDocument(string contentTypeId, string newDocument)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = base.Web;
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)2048);
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)262144);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(newDocument)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeId);
		SPContentType val2 = web.ContentTypes[val];
		try
		{
			if (val2.XmlDocuments[xmlDocument.DocumentElement.NamespaceURI] != null)
			{
				val2.XmlDocuments.Delete(xmlDocument.DocumentElement.NamespaceURI);
			}
		}
		catch
		{
		}
		val2.XmlDocuments.Add(xmlDocument);
		val2.Update(true, false);
		return "<Success/>";
	}

	public string RemoveContentTypeTemplateXmlDocument(string contentTypeId, string documentUri)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = base.Web;
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)2048);
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)262144);
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeId);
		SPContentType val2 = web.ContentTypes[val];
		val2.XmlDocuments.Delete(documentUri);
		val2.Update(true, false);
		return "<Success/>";
	}

	public SPChunkedStringBuffer GetColumnTemplates()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			base.Web.AvailableFields.GetSchemaXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer UpdateColumnTemplates(string newFields, string updateFields, string deleteFields)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPWeb web = base.Web;
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)2048);
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)262144);
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("Results");
			ListSchemaImpl.UpdateAbstractListFields(web.Fields, null, null, newFields, updateFields, deleteFields, (XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public string DeleteColumnTemplate(string fieldID)
	{
		SPWeb web = base.Web;
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)2048);
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)262144);
		SPField val = web.Fields[fieldID];
		web.Fields.Delete(val.InternalName);
		return "<Success/>";
	}

	private void GetGeneralContentTypes(XmlTextWriter xwtr, SPContentTypeCollection contentTypes)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		xwtr.WriteStartElement("ContentTypes");
		foreach (SPContentType item in (SPBaseCollection)contentTypes)
		{
			SPContentType val = item;
			xwtr.WriteStartElement("ContentType");
			xwtr.WriteAttributeString("Name", val.Name);
			xwtr.WriteAttributeString("ID", ((object)val.Id/*cast due to .constrained prefix*/).ToString());
			xwtr.WriteAttributeString("Description", val.Description);
			xwtr.WriteAttributeString("Group", val.Group);
			xwtr.WriteAttributeString("NewDocumentControl", val.NewDocumentControl);
			xwtr.WriteAttributeString("Scope", val.Web.Site.MakeFullUrl(val.Scope));
			xwtr.WriteAttributeString("Version", val.Version.ToString());
			xwtr.WriteAttributeString("RequireClientRenderingOnNew", val.RequireClientRenderingOnNew ? "TRUE" : "FALSE");
			xwtr.WriteEndElement();
		}
		xwtr.WriteEndElement();
	}

	private void UpdateContentType(XmlTextWriter responseWriter, SPList list, SPWeb web, SPContentType contentType, string contentTypeProperties, string insertFields, string updateFields, string deleteFields, string addToView)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		bool addToView2 = addToView == "TRUE";
		responseWriter.WriteStartElement("Results");
		UpdateContentTypeFields(list, web, contentType, deleteFields, ListSchemaImpl.CommitType.DELETE, responseWriter, addToView: true);
		if (list != null)
		{
			contentType = list.ContentTypes[contentType.Id];
		}
		UpdateContentTypeFields(list, web, contentType, insertFields, ListSchemaImpl.CommitType.ADD, responseWriter, addToView2);
		if (list != null)
		{
			contentType = list.ContentTypes[contentType.Id];
		}
		UpdateContentTypeFields(list, web, contentType, updateFields, ListSchemaImpl.CommitType.UPDATE, responseWriter, addToView: true);
		if (list != null)
		{
			contentType = list.ContentTypes[contentType.Id];
		}
		UpdateProp(list, contentType, contentTypeProperties, responseWriter);
		responseWriter.WriteStartElement("ListProperties");
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		try
		{
			SPXmlTextWriter val2 = new SPXmlTextWriter(val);
			try
			{
				contentType.GetSchemaXml((XmlTextWriter)(object)val2);
				((XmlWriter)(object)val2).Flush();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			SPXmlTextReader val3 = new SPXmlTextReader(val);
			try
			{
				XmlUtil.CopyXmlElementAttributes2Writer(responseWriter, (XmlTextReader)(object)val3);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		responseWriter.WriteEndElement();
		responseWriter.WriteEndElement();
	}

	private void UpdateContentTypeFields(SPList list, SPWeb web, SPContentType contentType, string fieldsXml, ListSchemaImpl.CommitType type, XmlTextWriter responseWriter, bool addToView)
	{
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Expected O, but got Unknown
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected O, but got Unknown
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Invalid comparison between Unknown and I4
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Invalid comparison between Unknown and I4
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Invalid comparison between Unknown and I4
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Invalid comparison between Unknown and I4
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		if (fieldsXml == null)
		{
			return;
		}
		fieldsXml.Trim();
		if (fieldsXml == null || fieldsXml.Length == 0)
		{
			return;
		}
		using StringReader input = new StringReader(fieldsXml);
		using XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.NodeType != XmlNodeType.Element || !(xmlTextReader.Name == "Method"))
			{
				continue;
			}
			string attribute = xmlTextReader.GetAttribute("ID");
			if (attribute == null)
			{
				continue;
			}
			responseWriter.WriteStartElement("Method");
			responseWriter.WriteAttributeString("ID", attribute);
			xmlTextReader.ReadStartElement();
			if (xmlTextReader.NodeType != XmlNodeType.Element || !(xmlTextReader.Name == "Field"))
			{
				continue;
			}
			string text = xmlTextReader.GetAttribute("Name");
			string attribute2 = xmlTextReader.GetAttribute("ID");
			string attribute3 = xmlTextReader.GetAttribute("DisplayName");
			string attribute4 = xmlTextReader.GetAttribute("Hidden");
			string attribute5 = xmlTextReader.GetAttribute("PrimaryPITarget");
			string attribute6 = xmlTextReader.GetAttribute("PrimaryPIAttribute");
			string attribute7 = xmlTextReader.GetAttribute("PITarget");
			string attribute8 = xmlTextReader.GetAttribute("PIAttribute");
			string attribute9 = xmlTextReader.GetAttribute("Node");
			string attribute10 = xmlTextReader.GetAttribute("Aggregation");
			string attribute11 = xmlTextReader.GetAttribute("ReadOnly");
			xmlTextReader.ReadOuterXml();
			string attribute12 = xmlTextReader.GetAttribute("Required");
			SPField val = null;
			SPFieldLink val2 = null;
			bool flag = true;
			switch (type)
			{
			case ListSchemaImpl.CommitType.ADD:
				try
				{
					if (list != null)
					{
						if (SPUtility.IsGuid(attribute2))
						{
							val = list.Fields[new Guid(attribute2)];
							text = val.InternalName;
						}
						else
						{
							val = list.Fields.GetFieldByInternalName(text);
						}
					}
				}
				catch (ArgumentException)
				{
				}
				try
				{
					if (val == null && web != null)
					{
						if (SPUtility.IsGuid(attribute2))
						{
							val = web.AvailableFields[new Guid(attribute2)];
							text = val.InternalName;
						}
						else
						{
							val = web.AvailableFields.GetFieldByInternalName(text);
						}
					}
				}
				catch (ArgumentException)
				{
				}
				if (val == null)
				{
					responseWriter.WriteRaw(ListSchemaImpl.MakeFaultReturnString(SoapErrors.GetErrorInfo((SoapErrorsEnum)7)));
					break;
				}
				val2 = ((!SPUtility.IsGuid(attribute2)) ? contentType.FieldLinks[text] : contentType.FieldLinks[new Guid(attribute2)]);
				if (val2 == null)
				{
					val2 = new SPFieldLink(val);
				}
				if (attribute3 != null)
				{
					val2.DisplayName = attribute3;
				}
				if (attribute5 != null)
				{
					val2.PrimaryPITarget = attribute5;
				}
				if (attribute6 != null)
				{
					val2.PrimaryPIAttribute = attribute6;
				}
				if (attribute7 != null)
				{
					val2.PITarget = attribute7;
				}
				if (attribute8 != null)
				{
					val2.PIAttribute = attribute8;
				}
				if (attribute9 != null)
				{
					val2.XPath = attribute9;
				}
				if (attribute10 != null)
				{
					val2.AggregationFunction = attribute10;
				}
				val2.ReadOnly = attribute11 == "TRUE";
				val2.Hidden = attribute4 == "TRUE";
				val2.Required = attribute12 == "TRUE";
				if (list != null)
				{
					try
					{
						if (list.Fields[val2.Id] == null)
						{
							flag = false;
						}
					}
					catch (ArgumentException)
					{
						flag = false;
					}
				}
				if (contentType.FieldLinks[val.InternalName] == null)
				{
					contentType.FieldLinks.Add(val2);
				}
				if (list != null && !flag)
				{
					contentType = list.ContentTypes[contentType.Id];
				}
				contentType.Update(list == null, false);
				if (addToView && attribute4 != "TRUE")
				{
					val = list.Fields[val2.Id];
					if ((int)val.Type != 19 && (int)val.Type != 12)
					{
						SPView defaultView2 = list.DefaultView;
						SPViewFieldCollection viewFields2 = defaultView2.ViewFields;
						if (!viewFields2.Exists(val.InternalName))
						{
							viewFields2.Add(val);
							defaultView2.Update();
						}
					}
				}
				if (val2 != null)
				{
					responseWriter.WriteRaw(ListSchemaImpl.MakeSuccessReturnString(string.Empty));
					val2.GetSchemaXml(responseWriter);
				}
				else
				{
					responseWriter.WriteRaw(ListSchemaImpl.MakeFaultReturnString(SoapErrors.GetErrorInfo((SoapErrorsEnum)7)));
				}
				break;
			case ListSchemaImpl.CommitType.UPDATE:
				try
				{
					val2 = ((!SPUtility.IsGuid(attribute2)) ? contentType.FieldLinks[text] : contentType.FieldLinks[new Guid(attribute2)]);
				}
				catch (ArgumentException)
				{
				}
				if (val2 != null)
				{
					if (list != null)
					{
						Guid id = val2.Id;
						if (list.Fields.Contains(id))
						{
							SPField val3 = list.Fields[id];
							if (attribute3 != null)
							{
								val3.Title = attribute3;
							}
							if (attribute5 != null)
							{
								val3.PrimaryPITarget = attribute5;
							}
							if (attribute6 != null)
							{
								val3.PrimaryPIAttribute = attribute6;
							}
							if (attribute7 != null)
							{
								val3.PITarget = attribute7;
							}
							if (attribute8 != null)
							{
								val3.PIAttribute = attribute8;
							}
							if (attribute9 != null)
							{
								val3.XPath = attribute9;
							}
							if (attribute10 != null)
							{
								val3.AggregationFunction = attribute10;
							}
							val3.ReadOnlyField = attribute11 == "TRUE";
							val3.Required = attribute12 == "TRUE";
							if (val3.CanToggleHidden)
							{
								val3.Hidden = attribute4 == "TRUE";
							}
							val3.Update();
							if (list != null)
							{
								contentType = list.ContentTypes[contentType.Id];
							}
							if (attribute3 != null)
							{
								contentType.FieldLinks[id].DisplayName = attribute3;
							}
							contentType.Update(list == null, false);
							responseWriter.WriteRaw(ListSchemaImpl.MakeSuccessReturnString(string.Empty));
							responseWriter.WriteRaw(val3.SchemaXml);
						}
						else
						{
							responseWriter.WriteRaw(ListSchemaImpl.MakeFaultReturnString(SoapErrors.GetErrorInfo((SoapErrorsEnum)7)));
						}
					}
					else
					{
						if (attribute3 != null)
						{
							val2.DisplayName = attribute3;
						}
						if (attribute5 != null)
						{
							val2.PrimaryPITarget = attribute5;
						}
						if (attribute6 != null)
						{
							val2.PrimaryPIAttribute = attribute6;
						}
						if (attribute7 != null)
						{
							val2.PITarget = attribute7;
						}
						if (attribute8 != null)
						{
							val2.PIAttribute = attribute8;
						}
						if (attribute9 != null)
						{
							val2.XPath = attribute9;
						}
						if (attribute10 != null)
						{
							val2.AggregationFunction = attribute10;
						}
						val2.ReadOnly = attribute11 == "TRUE";
						val2.Hidden = attribute4 == "TRUE";
						val2.Required = attribute12 == "TRUE";
						contentType.Update(list == null, false);
						responseWriter.WriteRaw(ListSchemaImpl.MakeSuccessReturnString(string.Empty));
						val2.GetSchemaXml(responseWriter);
					}
				}
				else
				{
					responseWriter.WriteRaw(ListSchemaImpl.MakeFaultReturnString(SoapErrors.GetErrorInfo((SoapErrorsEnum)7)));
				}
				break;
			case ListSchemaImpl.CommitType.DELETE:
				if (list != null)
				{
					bool flag2 = false;
					try
					{
						if (SPUtility.IsGuid(attribute2))
						{
							val = list.Fields[new Guid(attribute2)];
							text = val.InternalName;
						}
						else
						{
							val = list.Fields.GetFieldByInternalName(text);
						}
					}
					catch (ArgumentException)
					{
						responseWriter.WriteRaw(ListSchemaImpl.MakeFaultReturnString(SoapErrors.GetErrorInfo((SoapErrorsEnum)7)));
						break;
					}
					if ((int)val.Type != 19 && (int)val.Type != 12)
					{
						SPView defaultView = list.DefaultView;
						SPViewFieldCollection viewFields = defaultView.ViewFields;
						if (viewFields.Exists(list.Fields[val.Id].InternalName))
						{
							viewFields.Delete(list.Fields[val.Id]);
						}
						defaultView.Update();
					}
					flag2 = val.ReadOnlyField;
					val.ReadOnlyField = false;
					val.Update(true);
					if (list != null)
					{
						contentType = list.ContentTypes[contentType.Id];
					}
					contentType.Update(list == null, false);
					contentType.FieldLinks.Delete(text);
					contentType.Update(list == null, false);
					try
					{
						list.Fields.Delete(text);
						list.Update();
					}
					catch (Exception)
					{
						if (flag2)
						{
							val.ReadOnlyField = flag2;
							val.Update();
						}
					}
					responseWriter.WriteRaw(ListSchemaImpl.MakeSuccessReturnString(""));
					break;
				}
				try
				{
					if (val == null && web != null)
					{
						val = ((!SPUtility.IsGuid(attribute2)) ? web.AvailableFields.GetFieldByInternalName(text) : web.AvailableFields[new Guid(attribute2)]);
					}
				}
				catch (ArgumentException)
				{
				}
				if (val == null)
				{
					responseWriter.WriteRaw(ListSchemaImpl.MakeFaultReturnString(SoapErrors.GetErrorInfo((SoapErrorsEnum)7)));
					break;
				}
				if (val2 == null)
				{
					val2 = new SPFieldLink(val);
				}
				if (contentType.FieldLinks[val.InternalName] != null)
				{
					contentType.FieldLinks.Delete(val2.Name);
				}
				contentType.Update(list == null, false);
				if (val2 != null)
				{
					responseWriter.WriteRaw(ListSchemaImpl.MakeSuccessReturnString(string.Empty));
					val2.GetSchemaXml(responseWriter);
				}
				else
				{
					responseWriter.WriteRaw(ListSchemaImpl.MakeFaultReturnString(SoapErrors.GetErrorInfo((SoapErrorsEnum)7)));
				}
				break;
			}
			responseWriter.WriteEndElement();
		}
	}

	private void UpdateProp(SPList list, SPContentType contentType, string strListPropXML, XmlTextWriter responseWriter)
	{
		bool flag = false;
		strListPropXML.Trim();
		if (strListPropXML == null || strListPropXML.Length == 0)
		{
			return;
		}
		using (StringReader input = new StringReader(strListPropXML))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType != XmlNodeType.Element || !(xmlTextReader.Name == "ContentType") || !xmlTextReader.HasAttributes)
				{
					continue;
				}
				while (xmlTextReader.MoveToNextAttribute())
				{
					string value = xmlTextReader.Value;
					switch (xmlTextReader.Name)
					{
					case "Description":
						contentType.Description = value;
						flag = true;
						break;
					case "DocumentTemplate":
						contentType.DocumentTemplate = value;
						flag = true;
						break;
					case "Group":
						contentType.Group = value;
						flag = true;
						break;
					case "Title":
						contentType.Name = value;
						flag = true;
						break;
					case "NewDocumentControl":
						contentType.NewDocumentControl = value;
						flag = true;
						break;
					case "RequireClientRenderingOnNew":
						contentType.RequireClientRenderingOnNew = string.Compare(value, "TRUE", StringComparison.Ordinal) == 0;
						flag = true;
						break;
					}
				}
			}
		}
		if (flag)
		{
			contentType.Update(list == null, false);
		}
	}
}
