using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.XPath;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.WebPartPages.Communication;
using Microsoft.SharePoint.Workflow;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.SoapServer;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[WebService(Namespace = "http://microsoft.com/sharepoint/webpartpages")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class WebPartPagesWebService : WebService
{
	internal class ActionsFileNodeTypes
	{
		private string _collectionNodeName;

		private string _elementNodeName;

		internal string CollectionNodePath => "/WorkflowInfo/" + _collectionNodeName;

		internal string ElementNodePath => "/WorkflowInfo/" + _collectionNodeName + "/" + _elementNodeName;

		internal string EmptyCollectionText => "<" + _collectionNodeName + " />";

		internal ActionsFileNodeTypes(string collectionNodeName, string elementNodeName)
		{
			_collectionNodeName = collectionNodeName;
			_elementNodeName = elementNodeName;
		}
	}

	private const string workflowDisabledString = "<DeclarativeWorkflowDisabled/>";

	private const string workflowActionsName = "wss.actions";

	private const string workflow4ActionsName = "workflow15.actions4";

	private SPWeb _spweb;

	private static readonly Guid rejectServerSideIncludesInGetDataFromDataSourceControl = new Guid("8961BD3A-531B-4825-9A55-910A1CC81AA5");

	private static string workflowActionsKey;

	private static string workflowActionsV4Key;

	private readonly ActionsFileNodeTypes[] s_NodeTypes = new ActionsFileNodeTypes[6]
	{
		new ActionsFileNodeTypes("Actions", "Action"),
		new ActionsFileNodeTypes("Conditions", "Condition"),
		new ActionsFileNodeTypes("CompositeSteps", "CompositeStep"),
		new ActionsFileNodeTypes("AssemblyRedirects", "AssemblyRedirect"),
		new ActionsFileNodeTypes("VariableTypes", "VariableType"),
		new ActionsFileNodeTypes("Coercions", "Coercion")
	};

	private readonly ActionsFileNodeTypes[] s_NodeTypes4 = new ActionsFileNodeTypes[9]
	{
		new ActionsFileNodeTypes("Actions", "Action"),
		new ActionsFileNodeTypes("Conditions", "Condition"),
		new ActionsFileNodeTypes("CompositeSteps", "CompositeStep"),
		new ActionsFileNodeTypes("AssemblyRedirects", "AssemblyRedirect"),
		new ActionsFileNodeTypes("VariableTypes", "VariableType"),
		new ActionsFileNodeTypes("Coercions", "Coercion"),
		new ActionsFileNodeTypes("Events", "Event"),
		new ActionsFileNodeTypes("Flows", "Flow"),
		new ActionsFileNodeTypes("Blocks", "Block")
	};

	private static string s_strWorkflowFormUrlNamespaces = "http://schemas.microsoft.com/sharepoint/v4/workflow/forms";

	private static string s_strWorkflowFormDataNamespaces = "http://schemas.microsoft.com/sharepoint/v4/workflow/formdata";

	private static string wssAssemblyReference = null;

	private static string wssBaseType = string.Empty;

	private static string wssAssemblyData = string.Empty;

	public static XmlQualifiedName WebPartPagesWebServicePermissionDenied => new XmlQualifiedName("WebPartPagesWebService.PermissionDenied", "http://microsoft.com/sharepoint/webpartpages");

	public WebPartPagesWebService()
	{
	}

	public WebPartPagesWebService(SPWeb spweb)
	{
		_spweb = spweb;
	}

	internal void EnsureUserIsAuthenticated()
	{
		if (!SPUtilityInternal.IsUserAuthenticated)
		{
			SPUtility.EnsureAuthentication(_spweb);
		}
	}

	private Exception HandleException(Exception e)
	{
		if (e is DataViewWebPartException)
		{
			DataViewWebPartException ex = e as DataViewWebPartException;
			if (ex.SoapException != null)
			{
				return ex.SoapException;
			}
		}
		return WebPartPageSoapServerException.HandleException(e);
	}

	private Exception HandleConnectionException(Exception e)
	{
		if (e is DataViewWebPartException)
		{
			DataViewWebPartException ex = e as DataViewWebPartException;
			if (ex.SoapException != null)
			{
				return ex.SoapException;
			}
		}
		return WebPartPageSoapServerException.HandleException(e, "GenericConnectionErrorText");
	}

	[Obsolete("Use GetWebPartPage instead.")]
	[WebMethod]
	public string GetWebPartPageDocument(string documentName)
	{
		return GetWebPartPageCore(documentName, SPBehaviorInternal.Version2);
	}

	[WebMethod]
	public string GetWebPartPage(string documentName, SPWebServiceBehavior behavior)
	{
		return GetWebPartPageCore(documentName, SPBehaviorInternal.Version3);
	}

	private string GetWebPartPageCore(string documentName, SPBehaviorInternal behavior)
	{
		try
		{
			EnsureUserIsAuthenticated();
			ULS.SendTraceTag(943285864u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "Usage: Security - Web Services: GetWebPartPageDocument");
			SPWeb sPWeb = CreateWeb();
			documentName = Utility.CanonicalizeFullOrRelativeUrl(documentName, includeQueryString: false, out var isFullUrl);
			Uri uri;
			if (isFullUrl)
			{
				uri = new Uri(documentName);
			}
			else
			{
				string defaultUrl = sPWeb.DefaultUrl;
				int num = defaultUrl.LastIndexOf("/_vti_bin/webpartpages.asmx", StringComparison.OrdinalIgnoreCase);
				if (num == -1 || (!defaultUrl.EndsWith("/_vti_bin/webpartpages.asmx", StringComparison.OrdinalIgnoreCase) && !defaultUrl.EndsWith("/_vti_bin/webpartpages.asmx/getwebpartpagedocument", StringComparison.OrdinalIgnoreCase)))
				{
					throw new ArgumentException();
				}
				if (SPUtility.StsStartsWith(documentName, "/"))
				{
					int num2 = defaultUrl.IndexOf("://") + 3;
					int num3 = defaultUrl.Substring(num2, num).IndexOf("/");
					uri = new Uri(defaultUrl.Substring(0, num2 + num3) + documentName);
				}
				else
				{
					uri = new Uri(defaultUrl.Substring(0, num) + "/" + documentName);
				}
			}
			long bytes;
			string strFile;
			string strMetaInfo;
			using (SPWebPartManager sPWebPartManager = sPWeb.GetWebPartManagerInternal(uri, 0, PageView.Shared, forRender: false, includeHidden: true, out bytes))
			{
				SPWeb web = sPWebPartManager.Web;
				SPLimitedWebPartManager limitedWebPartManager = sPWebPartManager.LimitedWebPartManager;
				if (SPContext.Current != null)
				{
					SPContext.Current.SetDesignTimeContext(web, null);
				}
				web.GetFileAndFpMetaInfoAsString(GetWebRelativeWebPartPageUrl(web, uri.ToString(), includeQueryString: false, allowMasterPage: true), out strFile, out strMetaInfo);
				SPControl.SetContextWeb(base.Context, web);
				SPControl.SetContextSite(base.Context, web.Site);
				foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in limitedWebPartManager.WebParts)
				{
					if (webPart is Microsoft.SharePoint.WebPartPages.ErrorWebPart { FatalError: not false } errorWebPart)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString(errorWebPart.ErrorType switch
						{
							ErrorType.Unsafe => "UnsafeControlEditor", 
							ErrorType.Deserialize => "CannotDeserialize", 
							_ => "GenericErrorText", 
						}));
					}
				}
				EditingPageParser editingPageParser = new EditingPageParser(uri, strFile, web, limitedWebPartManager, behavior);
				strFile = editingPageParser.RenderForEdit();
			}
			return strMetaInfo + strFile;
		}
		catch (IncorrectWebMethodException e)
		{
			throw HandleException(e);
		}
	}

	[WebMethod]
	public string RenderWebPartForEdit(string webPartXml)
	{
		IServerDocumentDesigner documentDesigner = null;
		try
		{
			StringWriter stringWriter = null;
			XmlTextWriter xmlTextWriter = null;
			string text = null;
			string text2 = null;
			string text3 = null;
			WebPartImporter webPartImporter = null;
			string markupStorageKey = null;
			string frontPageZoneId = null;
			System.Web.UI.WebControls.WebParts.WebPart frontPagePart = null;
			List<RegisterDirectiveData> registerDirectiveDataList = null;
			EnsureUserIsAuthenticated();
			SPWeb sPWeb = CreateWeb();
			Uri pageUri = new Uri(sPWeb.Url);
			if (SPContext.Current != null)
			{
				SPContext.Current.SetDesignTimeContext(sPWeb, null);
			}
			SPWebPartManager manager = new SPWebPartManager();
			Utility.SetThreadCulture(sPWeb);
			sPWeb.Request.ReadPagesRightsCheck(sPWeb.Url);
			ULS.SendTraceTag(943285865u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "Usage: Security - Web Services: RenderWebPartForEdit");
			stringWriter = new StringWriter();
			xmlTextWriter = new XmlTextWriter(stringWriter);
			MarkupProperties partPreviewAndPropertiesFromMarkup = ToolPane.GetPartPreviewAndPropertiesFromMarkup(pageUri, webPartXml, clearConnections: true, manager, sPWeb, MarkupOption.PreviewAndProperties, bConvertWebPartFormatBehavior: false, prependRegisterDirectivesToMarkup: false, ref frontPagePart, ref markupStorageKey, ref frontPageZoneId, ref webPartImporter, ref registerDirectiveDataList, ref documentDesigner, blockPropertyTraversal: true);
			text3 = partPreviewAndPropertiesFromMarkup.Preview;
			text2 = partPreviewAndPropertiesFromMarkup.Properties;
			text = partPreviewAndPropertiesFromMarkup.Error;
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlTextWriter.Indentation = 4;
			xmlTextWriter.WriteStartElement("Results");
			xmlTextWriter.WriteStartElement("Result");
			xmlTextWriter.WriteAttributeString("ID", "0,RenderForEdit");
			xmlTextWriter.WriteAttributeString("Code", "0");
			if (text != null)
			{
				xmlTextWriter.WriteAttributeString("__error", text);
			}
			xmlTextWriter.WriteStartElement("DesignerInfo");
			xmlTextWriter.WriteElementString("Properties", text2);
			xmlTextWriter.WriteElementString("Preview", text3);
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndElement();
			if (documentDesigner != null)
			{
				documentDesigner.Destroy();
				documentDesigner = null;
			}
			return stringWriter.ToString();
		}
		catch (Exception e)
		{
			throw HandleException(e);
		}
		finally
		{
			if (documentDesigner != null)
			{
				documentDesigner.Destroy();
				documentDesigner = null;
			}
		}
	}

	[WebMethod]
	public string GetXmlDataFromDataSource(string queryXml)
	{
		EnsureUserIsAuthenticated();
		CheckPermissions();
		SPWeb web = CreateWeb();
		try
		{
			ULS.SendTraceTag(943285866u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "Usage: Security - Web Services: GetXmlDataFromDataSource");
			return DataViewWebPart.DSPGetData(queryXml, web, null);
		}
		catch (Exception e)
		{
			throw HandleException(e);
		}
	}

	[WebMethod]
	public string GetFormCapabilityFromDataSourceControl(string dscXml)
	{
		EnsureUserIsAuthenticated();
		CheckPermissions();
		StringWriter stringWriter = null;
		XmlTextWriter xmlTextWriter = null;
		try
		{
			ULS.SendTraceTag(947217762u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "Usage: Security - Web Services: GetFormCapabilityFromDataSourceControl");
			SPWeb web = CreateWeb();
			if (SPContext.Current != null)
			{
				SPContext.Current.SetDesignTimeContext(web, null);
			}
			bool blockServerSideIncludes = !SPFarm.CheckFlag((ServerDebugFlags)50007);
			EditingPageParser.VerifyControlOnSafeList(dscXml, null, web, blockServerSideIncludes);
			Page page = new Page();
			page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
			Control control;
			using (new AllowUnsafeControlsOverride())
			{
				control = page.ParseControl(dscXml, ignoreParserFilter: false);
			}
			((IParserAccessor)page).AddParsedSubObject((object)control);
			if (!(control.Controls[0] is IDataSource dataSource))
			{
				return WebPartPageResource.GetString("NotADataSourceControl");
			}
			ReparameterDataSourceControl(dataSource);
			DisableCachingIfPresent(dataSource);
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (dataSource is IHierarchicalDataSource hierarchicalDataSource && hierarchicalDataSource.GetHierarchicalView(string.Empty) is UpdateableHierarchicalView)
			{
				flag = true;
				flag2 = true;
				flag3 = true;
			}
			else
			{
				DataSourceView view = dataSource.GetView(string.Empty);
				if (view != null)
				{
					flag = view.CanUpdate;
					flag2 = view.CanInsert;
					flag3 = view.CanDelete;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.WriteStartElement("FormCapability");
			xmlTextWriter.WriteAttributeString("CanUpdate", flag.ToString());
			xmlTextWriter.WriteAttributeString("CanInsert", flag2.ToString());
			xmlTextWriter.WriteAttributeString("CanDelete", flag3.ToString());
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
			stringWriter.Flush();
			return stringBuilder.ToString();
		}
		catch (Exception e)
		{
			throw HandleException(e);
		}
		finally
		{
			xmlTextWriter?.Close();
			stringWriter?.Close();
		}
	}

	private static string UpdateDefaultView(string listViewXml, string partialViewXml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(listViewXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("View");
		xmlNode.SelectSingleNode("Query")?.RemoveAll();
		if (!string.IsNullOrEmpty(partialViewXml))
		{
			XmlDocument xmlDocument2 = new XmlDocument();
			using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(partialViewXml)))
			{
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument2.Load(xmlTextReader2);
			}
			XmlNode xmlNode2 = (xmlNode2 = xmlDocument2.SelectSingleNode("View"));
			if (xmlDocument2 != null)
			{
				XmlNode xmlNode3 = xmlNode2.SelectSingleNode("RowLimit");
				if (xmlNode3 != null)
				{
					xmlNode3 = xmlNode.OwnerDocument.ImportNode(xmlNode3, deep: true);
				}
				XmlNode xmlNode4 = xmlNode.SelectSingleNode("RowLimit");
				if (xmlNode3 != null && xmlNode4 != null)
				{
					xmlNode.ReplaceChild(xmlNode3, xmlNode4);
				}
				else if (xmlNode3 != null)
				{
					xmlNode.AppendChild(xmlNode3);
				}
				XmlNode xmlNode5 = xmlNode2.SelectSingleNode("ViewStyle");
				if (xmlNode5 != null)
				{
					xmlNode5 = xmlNode.OwnerDocument.ImportNode(xmlNode5, deep: true);
				}
				XmlNode xmlNode6 = xmlNode.SelectSingleNode("ViewStyle");
				if (xmlNode5 != null && xmlNode6 != null)
				{
					xmlNode.ReplaceChild(xmlNode5, xmlNode6);
				}
				else if (xmlNode5 != null)
				{
					xmlNode.AppendChild(xmlNode5);
				}
				else if (xmlNode6 != null)
				{
					xmlNode.RemoveChild(xmlNode6);
				}
				XmlNode xmlNode7 = xmlNode2.SelectSingleNode("ViewFields");
				if (xmlNode7 != null)
				{
					xmlNode7 = xmlNode.OwnerDocument.ImportNode(xmlNode7, deep: true);
				}
				XmlNode xmlNode8 = xmlNode.SelectSingleNode("ViewFields");
				if (xmlNode7 != null && xmlNode8 != null)
				{
					xmlNode.ReplaceChild(xmlNode7, xmlNode8);
				}
				else if (xmlNode7 != null)
				{
					xmlNode.AppendChild(xmlNode7);
				}
			}
		}
		return xmlNode.OuterXml;
	}

	private static SPView SPViewForList(SPList list)
	{
		SPView result = null;
		if (list.DefaultView != null)
		{
			result = list.DefaultView;
		}
		else if (list.Views.Count > 0)
		{
			foreach (SPView view in list.Views)
			{
				if (view.BaseViewID != "0")
				{
					result = view;
					break;
				}
			}
		}
		return result;
	}

	private static void AddAllowedFields(XmlDocument xpn, SPList list, string finder)
	{
		if (!list.HasExternalDataSource)
		{
			return;
		}
		IView finderView = list.DataSource.Entity.GetFinderView(finder);
		if (finderView == null)
		{
			return;
		}
		XmlElement xmlElement = xpn.CreateElement("AllowedFields");
		xpn.FirstChild.AppendChild(xmlElement);
		foreach (SPField field in list.Fields)
		{
			XmlNode xmlNode = xpn.CreateNode("element", "FieldRef", "");
			XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("Name");
			xmlAttribute.Value = field.InternalName;
			xmlNode.Attributes.SetNamedItem(xmlAttribute);
			XmlAttribute xmlAttribute2 = xmlNode.OwnerDocument.CreateAttribute("Allowed");
			xmlAttribute2.Value = (SPExternalList.FieldAllowedForIView(field, finderView) ? "1" : "0");
			xmlNode.Attributes.SetNamedItem(xmlAttribute2);
			xmlElement.AppendChild(xmlNode);
		}
	}

	[WebMethod]
	public string GetExpandedListViewXml(string webId, string listViewXml, string listGuid, string listUrl, string listDisplayName, bool hasConnection, bool partialView)
	{
		EnsureUserIsAuthenticated();
		CheckPermissions();
		bool flag = false;
		SPWeb sPWeb = null;
		try
		{
			ULS.SendTraceTag(1768516968u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "Usage: Security - Web Services: GetExpandedListViewXml");
			SPWeb sPWeb2 = CreateWeb();
			Guid webId2 = Guid.Empty;
			if (SPContext.Current != null)
			{
				SPContext.Current.SetDesignTimeContext(sPWeb2, null);
			}
			if (!string.IsNullOrEmpty(webId))
			{
				Guid guid = new Guid(webId);
				if (guid != Guid.Empty && guid != sPWeb2.ID && HttpContext.Current != null)
				{
					SPContext sPContext = SPContext.GetContext(HttpContext.Current);
					sPWeb = sPContext.Site.OpenWeb(guid);
					if (sPWeb.Exists)
					{
						sPWeb2 = sPWeb;
						webId2 = sPWeb.ID;
					}
				}
			}
			SPList sPListFromName = SPUtility.GetSPListFromName(null, sPWeb2, webId2, listGuid, listUrl, listDisplayName);
			SPView sPView = SPViewForList(sPListFromName);
			if (partialView || string.IsNullOrEmpty(listViewXml))
			{
				string partialViewXml = null;
				if (partialView)
				{
					partialViewXml = listViewXml;
				}
				flag = true;
				if (sPView != null)
				{
					listViewXml = sPView.GetListViewXml(noDefaultViewAttribute: true);
					if (string.IsNullOrEmpty(listViewXml))
					{
						foreach (SPView view in sPListFromName.Views)
						{
							listViewXml = view.GetListViewXml(noDefaultViewAttribute: true);
							if (!string.IsNullOrEmpty(listViewXml))
							{
								break;
							}
						}
					}
					if (!sPView.RecurrenceRowset)
					{
						listViewXml = UpdateDefaultView(listViewXml, partialViewXml);
					}
				}
			}
			XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
			xsltListViewWebPart.ListName = sPListFromName.ID.ToString();
			xsltListViewWebPart.SPList = sPListFromName;
			xsltListViewWebPart.XmlDefinition = listViewXml;
			xsltListViewWebPart.expandForClient = true;
			xsltListViewWebPart.SingleDataSource.GetXPathNavigator();
			xsltListViewWebPart.ExpandXmlDefinition();
			XmlDocument xMLDom = xsltListViewWebPart.SingleDataSource.GetXMLDom((ResultContentType)0);
			XmlNode listViewXmlDom = xsltListViewWebPart.ListViewXmlDom;
			if (hasConnection)
			{
				XmlNode xmlNode = listViewXmlDom.SelectSingleNode("ViewFields");
				if (xmlNode != null)
				{
					XmlNode xmlNode2 = listViewXmlDom.OwnerDocument.CreateNode(XmlNodeType.Element, "", "FieldRef", "");
					XmlAttribute xmlAttribute = listViewXmlDom.OwnerDocument.CreateAttribute("Name");
					xmlAttribute.Value = "SelectTitle";
					xmlNode2.Attributes.SetNamedItem(xmlAttribute);
					xmlNode.InsertBefore(xmlNode2, xmlNode.FirstChild);
				}
			}
			XmlElement xmlElement = xMLDom.ImportNode(listViewXmlDom, deep: true) as XmlElement;
			xmlElement.SetAttribute("UIVersion", sPWeb2.UIVersion.ToString(CultureInfo.InvariantCulture));
			xMLDom.FirstChild.InsertBefore(xmlElement, xMLDom.FirstChild.LastChild);
			string value = string.Empty;
			using (SecurityContext.RevertToSelf())
			{
				value = SPUtility.CustomXsls();
			}
			if (!string.IsNullOrEmpty(value))
			{
				xmlElement.SetAttribute("CustomXsl", value);
			}
			if (flag)
			{
				XmlElement xmlElement2 = xMLDom.CreateElement("ParamBindings");
				XmlText newChild = xMLDom.CreateTextNode(xsltListViewWebPart.ParameterBindings);
				xmlElement2.AppendChild(newChild);
				xMLDom.FirstChild.InsertBefore(xmlElement2, xMLDom.FirstChild.LastChild);
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(listViewXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNode xmlNode3 = xMLDom.CreateNode("element", "XmlDefinition", "");
				XmlNode newChild2 = xMLDom.ImportNode(xmlDocument.DocumentElement, deep: true);
				xmlNode3.AppendChild(newChild2);
				xMLDom.FirstChild.AppendChild(xmlNode3);
			}
			XmlNode xmlNode4 = listViewXmlDom.SelectSingleNode("//Method/@Name");
			if (xmlNode4 != null)
			{
				string value2 = xmlNode4.Value;
				if (!string.IsNullOrEmpty(value2))
				{
					AddAllowedFields(xMLDom, sPListFromName, value2);
				}
			}
			return xMLDom.OuterXml;
		}
		catch (Exception e)
		{
			throw HandleException(e);
		}
		finally
		{
			sPWeb?.Close();
		}
	}

	[WebMethod]
	public string GetDataFromDataSourceControl(string dscXml, string contextUrl)
	{
		EnsureUserIsAuthenticated();
		CheckPermissions();
		try
		{
			ULS.SendTraceTag(943285867u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "Usage: Security - Web Services: GetDatafromDataSourceControl");
			IServerWebApplication val = null;
			SPWeb sPWeb = CreateWeb();
			if (!string.IsNullOrEmpty(contextUrl) && !contextUrl.StartsWith("unsaved://"))
			{
				val = (IServerWebApplication)(object)new ServerWebApplication(sPWeb);
				if (contextUrl.StartsWith("~/"))
				{
					contextUrl = contextUrl.Substring(2);
				}
				Uri uri = new Uri(new Uri(sPWeb.Url + "/"), contextUrl);
				string designerContext = HttpUtility.UrlDecode(uri.AbsolutePath);
				val.SetDesignerContext(designerContext);
			}
			else if (SPContext.Current != null)
			{
				SPContext.Current.SetDesignTimeContext(sPWeb, null);
			}
			bool blockServerSideIncludes = !SPFarm.CheckFlag((ServerDebugFlags)50007);
			EditingPageParser.VerifyControlOnSafeList(dscXml, null, sPWeb, blockServerSideIncludes);
			Page page = new Page();
			page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
			Control control;
			using (new AllowUnsafeControlsOverride())
			{
				control = page.ParseControl(dscXml, ignoreParserFilter: false);
			}
			((IParserAccessor)page).AddParsedSubObject((object)control);
			if (!(control.Controls[0] is IDataSource dataSource))
			{
				return WebPartPageResource.GetString("NotADataSourceControl");
			}
			ReparameterDataSourceControl(dataSource);
			DisableCachingIfPresent(dataSource);
			DataFormWebPart.SetSqlPaging(dataSource as SqlDataSource, string.Empty, 99, out var _);
			SingleDataSource singleDataSource = new SingleDataSource(dataSource, base.Context);
			XmlDocument xMLDom = SingleDataSource.GetXMLDom(dataSource, (ResultContentType)0);
			if (xMLDom != null)
			{
				return xMLDom.OuterXml;
			}
			XPathNavigator xPathNavigator = singleDataSource.GetXPathNavigator();
			if (xPathNavigator != null)
			{
				return xPathNavigator.OuterXml;
			}
			return string.Empty;
		}
		catch (Exception e)
		{
			throw HandleException(e);
		}
	}

	private void ReparameterDataSourceControl(IDataSource theDataSource)
	{
		if (theDataSource is ISampleData sampleData)
		{
			sampleData.ShowSampleData = true;
		}
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(theDataSource);
		ParameterCollection parameterCollection = new ParameterCollection();
		for (int i = 0; i < properties.Count; i++)
		{
			PropertyDescriptor propertyDescriptor = properties[i];
			if (propertyDescriptor.PropertyType == parameterCollection.GetType())
			{
				ParameterCollection parameterCollection2 = propertyDescriptor.GetValue(theDataSource) as ParameterCollection;
				for (int j = 0; j < parameterCollection2.Count; j++)
				{
					Parameter parameter = new Parameter(parameterCollection2[j].Name, parameterCollection2[j].Type, parameterCollection2[j].DefaultValue);
					parameterCollection.Add(parameter);
				}
				parameterCollection2.Clear();
				for (int k = 0; k < parameterCollection.Count; k++)
				{
					parameterCollection2.Add(parameterCollection[k]);
				}
				parameterCollection = new ParameterCollection();
			}
		}
		if (!(theDataSource is AggregateDataSource aggregateDataSource))
		{
			return;
		}
		foreach (IDataSource source in aggregateDataSource.Sources)
		{
			ReparameterDataSourceControl(source);
		}
	}

	private void DisableCachingIfPresent(IDataSource theDataSource)
	{
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(theDataSource);
		properties["EnableCaching"]?.SetValue(theDataSource, false);
	}

	public string FetchLegalWorkflowActionsV4()
	{
		EnsureUserIsAuthenticated();
		SPWeb sPWeb = CreateWeb();
		int num = 15;
		if (sPWeb != null && sPWeb.Site != null)
		{
			num = sPWeb.Site.CompatibilityLevel;
		}
		if (!CreateWeb().DoesUserHavePermissions(SPBasePermissions.ManageLists))
		{
			throw SoapServerException.MakeSoapException(null, WebPartPagesWebServicePermissionDenied);
		}
		try
		{
			uint language = sPWeb.Language;
			if (workflowActionsV4Key == null)
			{
				Random random = new Random();
				workflowActionsV4Key = "workflowActions" + random.Next(1000000);
			}
			string key = workflowActionsV4Key + "_" + language + "_" + num;
			string text = (string)HttpRuntime.Cache.Get(key);
			if (text == null)
			{
				text = GetCacheableWorkflow4ActionsFromFileSystem(language);
				HttpRuntime.Cache.Insert(key, text);
			}
			string workflowActionsFromFeatureElementsV = GetWorkflowActionsFromFeatureElementsV4(language, sPWeb);
			return text.Replace("<Action UserCodeActionsMarker=\"true\" />", workflowActionsFromFeatureElementsV.ToString());
		}
		catch (SPWorkflowDisabledException)
		{
			return "<DeclarativeWorkflowDisabled/>";
		}
		catch (Exception e)
		{
			throw HandleException(e);
		}
	}

	[WebMethod]
	public string FetchLegalWorkflowActions()
	{
		EnsureUserIsAuthenticated();
		SPWeb sPWeb = CreateWeb();
		int num = 15;
		if (sPWeb != null && sPWeb.Site != null)
		{
			num = sPWeb.Site.CompatibilityLevel;
		}
		CheckPermissions();
		try
		{
			SPWorkflowNoCodeSupport.EnsureDeclarativeWorkflowEnabled(sPWeb);
			uint language = sPWeb.Language;
			if (workflowActionsKey == null)
			{
				Random random = new Random();
				workflowActionsKey = "workflowActions" + random.Next(1000000);
			}
			string key = workflowActionsKey + "_" + language + "_" + num;
			string text = (string)HttpRuntime.Cache.Get(key);
			if (text == null)
			{
				text = GetCacheableWorkflowActionsFromFileSystem(language);
				HttpRuntime.Cache.Insert(key, text);
			}
			string workflowActionsFromFeatureElements = GetWorkflowActionsFromFeatureElements(language, sPWeb);
			return text.Replace("<Action UserCodeActionsMarker=\"true\" />", workflowActionsFromFeatureElements.ToString());
		}
		catch (SPWorkflowDisabledException)
		{
			return "<DeclarativeWorkflowDisabled/>";
		}
		catch (Exception e)
		{
			throw HandleException(e);
		}
	}

	private string GetCacheableWorkflowActionsFromFileSystemCore(uint currentLcid, string actionsName, ActionsFileNodeTypes[] nodeTypes, string extension)
	{
		string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\" + currentLcid + "\\Workflow", 15);
		DirectoryInfo directoryInfo = new DirectoryInfo(versionedGenericSetupPath);
		FileInfo[] files = directoryInfo.GetFiles(actionsName);
		XmlDocument xmlDocument = null;
		FileStream fileStream = null;
		if (files != null && files.Length != 0)
		{
			try
			{
				FileInfo fileInfo = files[0];
				fileStream = fileInfo.OpenRead();
				xmlDocument = new XmlDocument();
				XmlReader reader = XmlReader.Create(fileStream);
				xmlDocument.Load(reader);
			}
			catch (IndexOutOfRangeException)
			{
				xmlDocument = null;
			}
			catch (FileNotFoundException)
			{
				xmlDocument = null;
			}
			catch (FileLoadException)
			{
				xmlDocument = null;
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
					fileStream = null;
				}
			}
		}
		if (xmlDocument == null)
		{
			xmlDocument = SetupAggregateActionsDocument(currentLcid, nodeTypes);
		}
		foreach (ActionsFileNodeTypes actionsFileNodeTypes in nodeTypes)
		{
			XmlNode xmlNode = xmlDocument.SelectSingleNode(actionsFileNodeTypes.CollectionNodePath);
			if (xmlNode == null)
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("WorkflowActionsMalFormed"));
			}
		}
		return GetFileSystemActions(xmlDocument, nodeTypes, extension, currentLcid, 15);
	}

	private string GetCacheableWorkflow4ActionsFromFileSystem(uint currentLcid)
	{
		return GetCacheableWorkflowActionsFromFileSystemCore(currentLcid, "workflow15.actions4", s_NodeTypes4, "*.actions4");
	}

	private XmlDocument SetupAggregateActionsDocument(uint currentLcid, ActionsFileNodeTypes[] nodeTypes)
	{
		XmlDocument xmlDocument = new XmlDocument();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<WorkflowInfo>");
		foreach (ActionsFileNodeTypes actionsFileNodeTypes in nodeTypes)
		{
			stringBuilder.Append(actionsFileNodeTypes.EmptyCollectionText);
		}
		stringBuilder.Append("</WorkflowInfo>");
		xmlDocument.LoadXml(stringBuilder.ToString());
		CultureInfo cultureInfo = new CultureInfo((int)currentLcid, useUserOverride: false);
		if (xmlDocument.SelectSingleNode("/WorkflowInfo") is XmlElement xmlElement)
		{
			xmlElement.SetAttribute("Language", cultureInfo.Name);
		}
		return xmlDocument;
	}

	private string GetFileSystemActions(XmlDocument aggregateActions, ActionsFileNodeTypes[] nodeTypes, string fileExtension, uint currentLcid, int buildVersion)
	{
		Dictionary<string, FileInfo> dictionary = new Dictionary<string, FileInfo>(StringComparer.OrdinalIgnoreCase);
		for (int i = 14; i <= buildVersion; i++)
		{
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\" + currentLcid + "\\Workflow", i);
			DirectoryInfo directoryInfo = new DirectoryInfo(versionedGenericSetupPath);
			FileInfo[] files = directoryInfo.GetFiles(fileExtension);
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				dictionary[fileInfo.Name] = fileInfo;
			}
		}
		FileStream fileStream = null;
		if (dictionary != null && dictionary.Values.Count > 0)
		{
			foreach (FileInfo value in dictionary.Values)
			{
				try
				{
					fileStream = value.OpenRead();
					XmlDocument xmlDocument = new XmlDocument();
					XmlReader reader = XmlReader.Create(fileStream);
					xmlDocument.Load(reader);
					if (string.Compare(value.Name, "wss.actions", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value.Name, "workflow15.actions4", StringComparison.OrdinalIgnoreCase) == 0)
					{
						continue;
					}
					foreach (ActionsFileNodeTypes actionsFileNodeTypes in nodeTypes)
					{
						XmlNode xmlNode = aggregateActions.SelectSingleNode(actionsFileNodeTypes.CollectionNodePath);
						XmlNodeList xmlNodeList = xmlDocument.SelectNodes(actionsFileNodeTypes.ElementNodePath);
						foreach (XmlNode item in xmlNodeList)
						{
							xmlNode.AppendChild(aggregateActions.ImportNode(item, deep: true));
						}
					}
				}
				catch (XmlException ex)
				{
					ULS.SendTraceTag(1591066u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Failed to process actions file {0} with error {1}", value.Name, ex.ToString());
				}
				finally
				{
					if (fileStream != null)
					{
						fileStream.Close();
						fileStream = null;
					}
				}
			}
		}
		XmlNode xmlNode2 = aggregateActions.CreateElement("Action");
		XmlAttribute xmlAttribute = aggregateActions.CreateAttribute("UserCodeActionsMarker");
		xmlAttribute.Value = "true";
		xmlNode2.Attributes.Append(xmlAttribute);
		XmlNode xmlNode3 = aggregateActions.SelectSingleNode("/WorkflowInfo/Actions");
		xmlNode3.AppendChild(xmlNode2);
		return aggregateActions.OuterXml;
	}

	private string GetCacheableWorkflowActionsFromFileSystem(uint currentLcid)
	{
		return GetCacheableWorkflowActionsFromFileSystemCore(currentLcid, "wss.actions", s_NodeTypes, "*.actions");
	}

	private string GetWorkflowActionsFromFeatureElementsV4(uint currentLcid, SPWeb contextWeb)
	{
		int compatibilityLevel = contextWeb.Site.CompatibilityLevel;
		Dictionary<Guid, SPFeatureDefinition> dictionary = new Dictionary<Guid, SPFeatureDefinition>();
		foreach (SPFeatureDefinition featureDefintion in SPFarm.Local.FeatureDefinitions.GetFeatureDefintionList(compatibilityLevel))
		{
			dictionary.Add(featureDefintion.Id, featureDefintion);
		}
		foreach (SPFeatureDefinition featureDefinition in contextWeb.Site.FeatureDefinitions)
		{
			dictionary[featureDefinition.Id] = featureDefinition;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPFeature item in (IEnumerable<SPFeature>)contextWeb.Features)
		{
			SPFeatureDefinition sPFeatureDefinition = null;
			if (dictionary.ContainsKey(item.DefinitionId))
			{
				sPFeatureDefinition = dictionary[item.DefinitionId];
			}
			if (sPFeatureDefinition != null)
			{
				CultureInfo ciElements = new CultureInfo((int)currentLcid);
				foreach (SPElementDefinition item2 in (IEnumerable)sPFeatureDefinition.GetElementDefinitions(ciElements))
				{
					if (string.Compare(item2.ElementType, "Module", StringComparison.OrdinalIgnoreCase) != 0 || !(item2 is SPModuleElement { Url: var url } sPModuleElement))
					{
						continue;
					}
					XmlNodeList xmlNodeList = sPModuleElement.XmlDefinition.SelectNodes(SPFeatureDefinition.WssPrefix + "File", sPModuleElement.FeatureDefinition.NamespaceManager);
					if (xmlNodeList == null)
					{
						continue;
					}
					foreach (XmlNode item3 in xmlNodeList)
					{
						if (!(item3 is XmlElement xmlElement))
						{
							continue;
						}
						string attribute = xmlElement.GetAttribute("Url");
						if (string.IsNullOrEmpty(attribute) || !attribute.EndsWith(".actions4", StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}
						string strUrl = (string.IsNullOrEmpty(url) ? attribute : (url + "/" + attribute));
						SPFile sPFile = new SPFile(contextWeb, strUrl);
						if (sPFile == null || !sPFile.Exists)
						{
							continue;
						}
						byte[] buffer = sPFile.OpenBinary();
						using MemoryStream stream = new MemoryStream(buffer);
						using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
						string text = streamReader.ReadToEnd().Trim();
						text = text.Replace("\t", string.Empty);
						text = text.Replace("\r\n", string.Empty);
						if (text.StartsWith("<WorkflowInfo>", StringComparison.OrdinalIgnoreCase) && text.EndsWith("</WorkflowInfo>", StringComparison.OrdinalIgnoreCase))
						{
							text = text.Substring(14, text.Length - 14 - 15).Trim();
						}
						if (text.StartsWith("<Actions>", StringComparison.OrdinalIgnoreCase) && text.EndsWith("</Actions>", StringComparison.OrdinalIgnoreCase))
						{
							text = text.Substring(9, text.Length - 9 - 10).Trim();
						}
						stringBuilder.Append(text);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(1681156400u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Feature definition with id {0} not found.", item.DefinitionId);
			}
		}
		return stringBuilder.ToString();
	}

	private string GetWorkflowActionsFromFeatureElements(uint currentLcid, SPWeb contextWeb, string elementDefinitionName = "WorkflowActions")
	{
		int compatibilityLevel = contextWeb.Site.CompatibilityLevel;
		Dictionary<Guid, SPFeatureDefinition> dictionary = new Dictionary<Guid, SPFeatureDefinition>();
		foreach (SPFeatureDefinition featureDefintion in SPFarm.Local.FeatureDefinitions.GetFeatureDefintionList(compatibilityLevel))
		{
			dictionary.Add(featureDefintion.Id, featureDefintion);
		}
		foreach (SPFeatureDefinition featureDefinition in contextWeb.Site.FeatureDefinitions)
		{
			dictionary[featureDefinition.Id] = featureDefinition;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPFeature item in (IEnumerable<SPFeature>)contextWeb.Site.Features)
		{
			SPFeatureDefinition sPFeatureDefinition = null;
			if (dictionary.ContainsKey(item.DefinitionId))
			{
				sPFeatureDefinition = dictionary[item.DefinitionId];
			}
			if (sPFeatureDefinition != null)
			{
				CultureInfo ciElements = new CultureInfo((int)currentLcid);
				foreach (SPElementDefinition item2 in (IEnumerable)sPFeatureDefinition.GetElementDefinitions(ciElements))
				{
					if (!(item2.XmlDefinition.Name == elementDefinitionName))
					{
						continue;
					}
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(item2.XmlDefinition.OwnerDocument.NameTable);
					xmlNamespaceManager.AddNamespace("sts", "http://schemas.microsoft.com/sharepoint/");
					XmlNodeList xmlNodeList = item2.XmlDefinition.SelectNodes("sts:Action", xmlNamespaceManager);
					foreach (XmlNode item3 in xmlNodeList)
					{
						XmlAttribute xmlAttribute = item3.Attributes["__SolutionId"];
						if (xmlAttribute == null)
						{
							xmlAttribute = item3.OwnerDocument.CreateAttribute("__SolutionId");
							item3.Attributes.Append(xmlAttribute);
						}
						xmlAttribute.Value = sPFeatureDefinition.SolutionId.ToString();
					}
					string value = item2.XmlDefinition.InnerXml.Replace(" xmlns=\"http://schemas.microsoft.com/sharepoint/\"", "");
					stringBuilder.Append(value);
				}
			}
			else
			{
				ULS.SendTraceTag(1401732u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Feature definition with id {0} not found.", item.DefinitionId);
			}
		}
		return stringBuilder.ToString();
	}

	[WebMethod]
	public string ValidateWorkflowMarkupAndCreateSupportObjects(string workflowMarkupText, string rulesText, string configBlob, string flag)
	{
		EnsureUserIsAuthenticated();
		CheckPermissions();
		SPWeb web = CreateWeb();
		try
		{
			SPWorkflowNoCodeSupport.EnsureDeclarativeWorkflowEnabled(web);
			int num = int.Parse(flag, CultureInfo.InvariantCulture);
			if (num < 1 || num > 2)
			{
				return "<Error>" + WebPartPageResource.GetString("FlagsArgumentOutOfRange") + "</Error>";
			}
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			streamWriter.Write(workflowMarkupText);
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter = new StreamWriter(memoryStream2);
			streamWriter.Write(rulesText);
			streamWriter.Flush();
			streamWriter.Close();
			byte[] workflowMarkupBytes = memoryStream.ToArray();
			byte[] rulesBytes = memoryStream2.ToArray();
			try
			{
				if (num >= 1 && !SPWorkflowNoCodeSupport.DoWorkflowValidateWorkflowMarkup(workflowMarkupBytes, rulesBytes, web))
				{
					return "<Error>" + WebPartPageResource.GetString("ValidationOfWorkflowMarkupFailed") + "</Error>";
				}
			}
			catch (Exception ex)
			{
				return ex.Message;
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.WriteStartElement("Success");
			if (num >= 2 && !CreateSupportObjects(web, configBlob, xmlTextWriter))
			{
				return "<Error>" + WebPartPageResource.GetString("NotAllSupportObjectsCreated") + "</Error>";
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
			stringWriter.Flush();
			return stringBuilder.ToString();
		}
		catch (SPWorkflowDisabledException)
		{
			return "<DeclarativeWorkflowDisabled/>";
		}
		catch (Exception e)
		{
			throw HandleException(e);
		}
	}

	internal bool CreateSupportObjects(SPWeb web, string configBlob, XmlTextWriter outWriter)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(configBlob)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		Guid taskListID = Guid.Empty;
		SPList sPList = null;
		XmlNode xmlNode = xmlDocument.SelectSingleNode("/WorkflowConfig/Association/@TaskListID");
		if (xmlNode != null && xmlNode.Value.ToString().Length > 0)
		{
			try
			{
				taskListID = new Guid(xmlNode.Value);
			}
			catch (Exception)
			{
			}
		}
		string text = WebPartPageResource.GetString("TaskDefaultListName");
		sPList = DoubleEnsureTaskList(web, text, text, taskListID);
		taskListID = sPList.ID;
		outWriter.WriteStartElement("TaskList");
		outWriter.WriteAttributeString("ID", taskListID.ToString("B").ToUpperInvariant());
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/WorkflowConfig/ContentTypes/ContentType");
		if (xmlNodeList.Count > 0)
		{
			sPList.ContentTypesEnabled = true;
			sPList.Update();
			IEnumerator enumerator = xmlNodeList.GetEnumerator();
			bool flag = enumerator.MoveNext();
			while (flag)
			{
				if (enumerator.Current is XmlElement xmlElement)
				{
					string attribute = xmlElement.GetAttribute("ContentTypeID");
					if (attribute != null && attribute.Length > 0)
					{
						UpdateContentTypeXmlDocuments(sPList, web, xmlElement);
					}
				}
				flag = enumerator.MoveNext();
			}
		}
		outWriter.WriteEndElement();
		return true;
	}

	private static SPList DoubleEnsureTaskList(SPWeb web, string friendlyName, string taskListName, Guid taskListID)
	{
		SPList sPList = SPWorkflowAssociation.EnsureTaskList(web, null, null, taskListID, forceListCreation: false);
		if (sPList != null)
		{
			return sPList;
		}
		return SPWorkflowAssociation.EnsureTaskList(web, friendlyName, taskListName, Guid.Empty, forceListCreation: true);
	}

	internal static bool UpdateContentTypeXmlDocuments(SPList taskList, SPWeb web, XmlElement contentTypeNode)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (contentTypeNode == null)
		{
			throw new ArgumentNullException("contentTypeNode");
		}
		taskList?.CheckPermissions(SPBasePermissions.ManageLists);
		string attribute = contentTypeNode.GetAttribute("ContentTypeID");
		SPContentTypeId id = default(SPContentTypeId);
		ref SPContentTypeId reference = ref id;
		reference = new SPContentTypeId(attribute);
		SPContentType ctType = web.ContentTypes[id];
		if (ctType == null && taskList != null)
		{
			ctType = taskList.ContentTypes[id];
		}
		if (ctType == null)
		{
			if (!web.IsRootWeb)
			{
				bool bRet = false;
				SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite elevSite, SPWeb elevWeb)
				{
					elevSite.AllowUnsafeUpdates = web.Site.AllowUnsafeUpdates;
					elevWeb.AllowUnsafeUpdates = web.AllowUnsafeUpdates;
					elevWeb.Site.RootWeb.AllowUnsafeUpdates = web.AllowUnsafeUpdates;
					ctType = elevWeb.Site.RootWeb.ContentTypes[id];
					if (ctType != null)
					{
						bRet = UpdateContentTypeXmlDocumentsInternal(ctType, contentTypeNode, bUpdateRootWebCTFromSubweb: true);
					}
				});
				return bRet;
			}
			return false;
		}
		return UpdateContentTypeXmlDocumentsInternal(ctType, contentTypeNode, bUpdateRootWebCTFromSubweb: false);
	}

	internal static bool UpdateContentTypeXmlDocumentsInternal(SPContentType ctType, XmlElement contentTypeNode, bool bUpdateRootWebCTFromSubweb)
	{
		if (ctType == null)
		{
			throw new ArgumentNullException("ctType");
		}
		if (contentTypeNode == null)
		{
			throw new ArgumentNullException("contentTypeNode");
		}
		bool flag = false;
		bool flag2 = false;
		string text = contentTypeNode.GetAttribute("Form");
		if (!string.IsNullOrEmpty(text) && !bUpdateRootWebCTFromSubweb)
		{
			if (text.Length > 0 && text[0] == '/')
			{
				text = text.Substring(1);
			}
			if (!text.Equals(ctType.EditFormUrl, StringComparison.Ordinal))
			{
				ctType.EditFormUrl = text;
				flag = true;
			}
		}
		else
		{
			string attribute = contentTypeNode.GetAttribute("WorkflowForm");
			if (!string.IsNullOrEmpty(attribute))
			{
				flag = UpdateContentTypeFormUrl(ctType, attribute);
			}
			XmlNode xmlNode = contentTypeNode.SelectSingleNode("WorkflowFormData");
			if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerXml))
			{
				flag2 = UpdateContentTypeFormData(ctType, xmlNode.InnerXml);
			}
		}
		if (flag || flag2)
		{
			if (ctType.List != null)
			{
				ctType.Update();
			}
			else
			{
				ctType.Update(updateChildren: true, throwOnSealedOrReadOnly: false);
			}
		}
		return true;
	}

	private static bool UpdateContentTypeFormUrl(SPContentType ctType, string formUrl)
	{
		if (ctType == null)
		{
			throw new ArgumentNullException("ctType");
		}
		if (string.IsNullOrEmpty(formUrl))
		{
			throw new ArgumentException("formUrl");
		}
		if (!formUrl.StartsWith(SPUtility.WebRelativeUrlPrefix, StringComparison.Ordinal) && !formUrl.StartsWith(SPUtility.SiteRelativeUrlPrefix, StringComparison.Ordinal))
		{
			formUrl = (formUrl.StartsWith("/", StringComparison.Ordinal) ? (SPUtility.SiteRelativeUrlPrefix + formUrl.Substring(1)) : (SPUtility.WebRelativeUrlPrefix + formUrl));
		}
		string text = string.Format(CultureInfo.InvariantCulture, "<WorkflowForm xmlns=\"{0}\">{1}</WorkflowForm>", new object[2] { s_strWorkflowFormUrlNamespaces, formUrl });
		if (ctType.XmlDocuments.Contains(s_strWorkflowFormUrlNamespaces))
		{
			if (ctType.XmlDocuments[s_strWorkflowFormUrlNamespaces] == text)
			{
				return false;
			}
			ctType.XmlDocuments.Delete(s_strWorkflowFormUrlNamespaces);
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		ctType.XmlDocuments.Add(xmlDocument);
		return true;
	}

	private static bool UpdateContentTypeFormData(SPContentType ctType, string formData)
	{
		if (ctType == null)
		{
			throw new ArgumentNullException("ctType");
		}
		if (string.IsNullOrEmpty(formData))
		{
			throw new ArgumentException("formData");
		}
		string text = string.Format(CultureInfo.InvariantCulture, "<WorkflowFormData xmlns=\"{0}\">{1}</WorkflowFormData>", new object[2] { s_strWorkflowFormDataNamespaces, formData });
		if (ctType.XmlDocuments.Contains(s_strWorkflowFormDataNamespaces))
		{
			if (ctType.XmlDocuments[s_strWorkflowFormDataNamespaces] == text)
			{
				return false;
			}
			ctType.XmlDocuments.Delete(s_strWorkflowFormDataNamespaces);
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		ctType.XmlDocuments.Add(xmlDocument);
		return true;
	}

	[WebMethod]
	public string AssociateWorkflowMarkup(string configUrl, string configVersion)
	{
		EnsureUserIsAuthenticated();
		CheckPermissions();
		SPWeb web = CreateWeb();
		try
		{
			SPWorkflowNoCodeSupport.EnsureDeclarativeWorkflowEnabled(web);
			SPFile sPFile = new SPFile(web, configUrl);
			if (sPFile == null)
			{
				return "<Error>" + WebPartPageResource.GetString("FailedToOpenConfigFile") + "</Error>";
			}
			byte[] array = SPWorkflowNoCodeSupport.LoadWorkflowBytes(sPFile, configVersion);
			if (array == null)
			{
				return "<Error>" + WebPartPageResource.GetString("FailedToOpenConfigFile") + "</Error>";
			}
			MemoryStream stream = new MemoryStream(array);
			XmlDocument xmlDocument;
			using (StreamReader input = new StreamReader(stream))
			{
				xmlDocument = new XmlDocument();
				XmlReader reader = XmlReader.Create(input);
				xmlDocument.Load(reader);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/WorkflowConfig/Template/@BaseID");
			if (xmlNode != null)
			{
				Guid guid = new Guid(xmlNode.Value);
				string text = SPWorkflowNoCodeSupport.WorkflowNameFromConfig(web, xmlDocument);
				if (string.IsNullOrEmpty(text))
				{
					return "<Error></Error>";
				}
				DateTime now = DateTime.Now;
				string text2 = SPWorkflowNoCodeSupport.ConfigNameEncoding(sPFile, configVersion);
				SPWorkflowTemplate sPWorkflowTemplate = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(web, text, xmlDocument, text2, now);
				if (sPWorkflowTemplate == null)
				{
					return "<Error></Error>";
				}
				SPWorkflowManager.AddNoCodeTemplate(text2, sPWorkflowTemplate);
				if (!SPWorkflowNoCodeSupport.AssociateDeclarativeWorkflow(web, sPWorkflowTemplate, xmlDocument))
				{
					return "<Error>" + WebPartPageResource.GetString("FailedToAssociateWorkflowMarkup") + "</Error>";
				}
				ULS.SendTraceTag(3213395u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "AssociateWorkflowMarkup succeeded {0} : {1}", configUrl, configVersion);
				return "<Success>" + guid.ToString() + "</Success>";
			}
			return "<Error>" + WebPartPageResource.GetString("ConfigFileLacksBaseTemplateId") + "</Error>";
		}
		catch (SPWorkflowDisabledException)
		{
			ULS.SendTraceTag(3213396u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "AssociateWorkflowMarkup failed NotEnabled {0} : {1}", configUrl, configVersion);
			return "<DeclarativeWorkflowDisabled/>";
		}
		catch (SPWorkflowExtendedFieldException ex2)
		{
			ULS.SendTraceTag(3213397u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "AssociateWorkflowMarkup failed ExtendedField {0} : {1} : {2}", configUrl, configVersion, ex2.ToString());
			return "<Error>" + SPHttpUtility.XmlValueEncode(ex2.Message) + "</Error>";
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(3213398u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "AssociateWorkflowMarkup failed {0} : {1} : {2}", configUrl, configVersion, ex3.ToString());
			throw HandleException(ex3);
		}
	}

	[WebMethod]
	public string RemoveWorkflowAssociation(string configUrl, string configVersion)
	{
		EnsureUserIsAuthenticated();
		CheckPermissions();
		SPWeb sPWeb = CreateWeb();
		try
		{
			SPWorkflowNoCodeSupport.EnsureDeclarativeWorkflowEnabled(sPWeb);
			SPFile sPFile = new SPFile(sPWeb, configUrl);
			if (sPFile == null)
			{
				return "<Error>" + WebPartPageResource.GetString("FailedToOpenConfigFile") + "</Error>";
			}
			byte[] array = SPWorkflowNoCodeSupport.LoadWorkflowBytes(sPFile, configVersion);
			if (array == null)
			{
				return "<Error>" + WebPartPageResource.GetString("FailedToOpenConfigFile") + "</Error>";
			}
			MemoryStream stream = new MemoryStream(array);
			XmlDocument xmlDocument;
			using (StreamReader input = new StreamReader(stream))
			{
				xmlDocument = new XmlDocument();
				XmlReader reader = XmlReader.Create(input);
				xmlDocument.Load(reader);
			}
			Guid guid = Guid.Empty;
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/WorkflowConfig/Template/@BaseID");
			if (xmlNode != null)
			{
				guid = new Guid(xmlNode.Value);
			}
			if (guid == Guid.Empty)
			{
				return "0";
			}
			Guid guid2 = Guid.Empty;
			SPList sPList = null;
			SPWorkflowAssociationCollection sPWorkflowAssociationCollection = null;
			xmlNode = xmlDocument.SelectSingleNode("/WorkflowConfig/Association/@ListID");
			if (xmlNode != null)
			{
				guid2 = new Guid(xmlNode.Value);
			}
			if (guid2 != Guid.Empty)
			{
				sPList = sPWeb.Lists[guid2];
				sPWorkflowAssociationCollection = sPList.WorkflowAssociations;
			}
			else
			{
				sPWorkflowAssociationCollection = sPWeb.WorkflowAssociations;
			}
			int num = 0;
			ArrayList arrayList = new ArrayList();
			foreach (SPWorkflowAssociation item in sPWorkflowAssociationCollection)
			{
				if (item.BaseId == guid)
				{
					arrayList.Add(item);
				}
			}
			if (arrayList.Count > 0)
			{
				for (int i = 0; i < arrayList.Count - 1; i++)
				{
					SPWorkflowAssociation sPWorkflowAssociation2 = (SPWorkflowAssociation)arrayList[i];
					num++;
					ULS.SendTraceTag(4264602u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "WebPartPagesWebService:RemoveWorkflowAssociation-- Removing workflow association with id {0} from list {1} on site {2}", sPWorkflowAssociation2.Id, guid2, sPWeb.ID);
					sPWorkflowAssociationCollection.Remove(sPWorkflowAssociation2.Id);
				}
				num++;
				if (sPList != null)
				{
					ULS.SendTraceTag(4264603u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "WebPartPagesWebService:RemoveWorkflowAssociation-- Removing workflow association with id {0} from list {1} on site {2}", ((SPWorkflowAssociation)arrayList[arrayList.Count - 1]).Id, guid2, sPWeb.ID);
					sPList.WorkflowAssociations.Remove(((SPWorkflowAssociation)arrayList[arrayList.Count - 1]).Id);
				}
				else
				{
					ULS.SendTraceTag(4264604u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "WebPartPagesWebService:RemoveWorkflowAssociation-- Removing workflow association with id {0} from site {1}", ((SPWorkflowAssociation)arrayList[arrayList.Count - 1]).Id, sPWeb.ID);
					sPWeb.WorkflowAssociations.Remove(((SPWorkflowAssociation)arrayList[arrayList.Count - 1]).Id);
				}
			}
			return num.ToString(CultureInfo.InvariantCulture);
		}
		catch (SPWorkflowDisabledException)
		{
			return "<DeclarativeWorkflowDisabled/>";
		}
		catch (Exception e)
		{
			throw HandleException(e);
		}
	}

	[WebMethod]
	public string ConvertWebPartFormat(string inputFormat, FormatConversionOption formatConversionOption)
	{
		IServerDocumentDesigner documentDesigner = null;
		try
		{
			WebPartImporter webPartImporter = null;
			System.Web.UI.WebControls.WebParts.WebPart frontPagePart = null;
			string markupStorageKey = null;
			string frontPageZoneId = null;
			List<RegisterDirectiveData> registerDirectiveDataList = null;
			EnsureUserIsAuthenticated();
			SPWeb sPWeb = CreateWeb();
			Uri pageUri = new Uri(sPWeb.Url);
			if (SPContext.Current != null)
			{
				SPContext.Current.SetDesignTimeContext(sPWeb, null);
			}
			Utility.SetThreadCulture(sPWeb);
			sPWeb.Request.ReadPagesRightsCheck(sPWeb.Url);
			ULS.SendTraceTag(943285868u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "Usage: Security - Web Services: ConvertWebPartFormat");
			SPWebPartManager sPWebPartManager = new SPWebPartManager();
			MarkupOption markupOption = null;
			markupOption = ((formatConversionOption != FormatConversionOption.ConvertToWebPartExportFormat) ? MarkupOption.PropertiesOnly : MarkupOption.None);
			MarkupProperties partPreviewAndPropertiesFromMarkup = ToolPane.GetPartPreviewAndPropertiesFromMarkup(pageUri, inputFormat, clearConnections: true, sPWebPartManager, sPWeb, markupOption, bConvertWebPartFormatBehavior: true, prependRegisterDirectivesToMarkup: true, ref frontPagePart, ref markupStorageKey, ref frontPageZoneId, ref webPartImporter, ref registerDirectiveDataList, ref documentDesigner, blockPropertyTraversal: true);
			if (!string.IsNullOrEmpty(partPreviewAndPropertiesFromMarkup.Error))
			{
				throw new WebPartPageUserException(partPreviewAndPropertiesFromMarkup.Error);
			}
			if (formatConversionOption == FormatConversionOption.ConvertToWebPartExportFormat)
			{
				if (frontPagePart == null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotDeserialized"));
				}
				string webPartXml = sPWebPartManager.GetWebPartXml(frontPagePart, shouldUTF8Encode: true, shouldExcludeSpecialProperties: false, export: true);
				if (documentDesigner != null)
				{
					documentDesigner.Destroy();
					documentDesigner = null;
				}
				return webPartXml;
			}
			string text = null;
			if (frontPagePart == null || string.IsNullOrEmpty(partPreviewAndPropertiesFromMarkup.Properties))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotDeserialized"));
			}
			text = ((SPWebPartManager.GetEffectiveWebPartType(frontPagePart.GetType(), SerializationTarget.Designer) != EffectiveWebPartType.AspNet) ? inputFormat : partPreviewAndPropertiesFromMarkup.Properties);
			if (documentDesigner != null)
			{
				documentDesigner.Destroy();
				documentDesigner = null;
			}
			return text;
		}
		catch (Exception e)
		{
			throw HandleException(e);
		}
		finally
		{
			if (documentDesigner != null)
			{
				documentDesigner.Destroy();
				documentDesigner = null;
			}
		}
	}

	[WebMethod]
	public string GetAssemblyMetaData(string assemblyName, string baseTypes)
	{
		EnsureUserIsAuthenticated();
		SPWeb sPWeb = CreateWeb();
		if (wssAssemblyReference == null)
		{
			wssAssemblyReference = typeof(WebPartPagesWebService).Assembly.FullName;
		}
		if (sPWeb.DoesUserHavePermissions(SPBasePermissions.ManageLists))
		{
			try
			{
				if (!string.IsNullOrEmpty(wssAssemblyData) && string.Compare(assemblyName, wssAssemblyReference, ignoreCase: true, CultureInfo.InvariantCulture) == 0 && string.Compare(baseTypes, wssBaseType, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return wssAssemblyData;
				}
				if (string.IsNullOrEmpty(assemblyName) || string.IsNullOrEmpty(baseTypes))
				{
					throw new ArgumentException();
				}
				Assembly assembly = Assembly.Load(assemblyName);
				string assemblyMetadata = ReflectionSerializer.GetAssemblyMetadata(assembly, baseTypes, (IServerSafeTypeProvider)(object)new MwdSafeTypeProvider(sPWeb));
				if (string.IsNullOrEmpty(wssAssemblyData) && !string.IsNullOrEmpty(assemblyMetadata) && string.Compare(assemblyName, wssAssemblyReference, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						wssBaseType = baseTypes;
						wssAssemblyData = assemblyMetadata;
					}
				}
				return assemblyMetadata;
			}
			catch (Exception e)
			{
				throw HandleException(e);
			}
		}
		throw SoapServerException.MakeSoapException(null, WebPartPagesWebServicePermissionDenied);
	}

	[WebMethod]
	public string GetBindingResourceData(string ResourceName)
	{
		EnsureUserIsAuthenticated();
		SPWeb sPWeb = CreateWeb();
		if (sPWeb.DoesUserHavePermissions(SPBasePermissions.ManageLists))
		{
			try
			{
				string data = null;
				CultureInfo cultureUI = Thread.CurrentThread.CurrentUICulture;
				string path = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.{1}.ResX", new object[2] { ResourceName, cultureUI.Name }));
				SecurityContext.RunAsProcess(delegate
				{
					if (!File.Exists(path))
					{
						cultureUI = cultureUI.Parent;
						path = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.{1}.ResX", new object[2] { ResourceName, cultureUI.Name }));
						if (!File.Exists(path))
						{
							path = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.ResX", new object[1] { ResourceName }));
						}
					}
					if (File.Exists(path))
					{
						FileStream stream = File.Open(path, FileMode.Open, FileAccess.Read);
						StreamReader streamReader = new StreamReader(stream);
						data = streamReader.ReadToEnd();
						streamReader.Close();
					}
				});
				return data;
			}
			catch (Exception e)
			{
				throw HandleException(e);
			}
		}
		throw SoapServerException.MakeSoapException(null, WebPartPagesWebServicePermissionDenied);
	}

	[WebMethod]
	public string ExecuteProxyUpdates(string updateData)
	{
		EnsureUserIsAuthenticated();
		SPWeb sPWeb = CreateWeb();
		if (sPWeb.DoesUserHavePermissions(SPBasePermissions.ManageLists))
		{
			try
			{
				if (string.IsNullOrEmpty(updateData))
				{
					throw new ArgumentException();
				}
				ServerWebApplication serverWebApplication = new ServerWebApplication(sPWeb);
				if (SPContext.Current != null)
				{
					SPContext.Current.SetDesignTimeContext(sPWeb, null, isRemoteAuthoringTime: true);
				}
				StringBuilder sb = new StringBuilder();
				string result = null;
				using (StringWriter stringWriter = new StringWriter(sb, CultureInfo.InvariantCulture))
				{
					bool blockServerSideIncludes = !SPFarm.CheckFlag((ServerDebugFlags)50007);
					string text = SPHttpUtility.HtmlDecode(updateData);
					string strB = SPHttpUtility.HtmlDecode(text);
					if (string.Compare(text, strB, StringComparison.OrdinalIgnoreCase) != 0)
					{
						throw new FormatException("Data contained multiple levels of encoding");
					}
					EditingPageParser.VerifyControlOnSafeList(text, null, sPWeb, blockServerSideIncludes, blockPropertyTraversal: true);
					ProxyUpdateExecutor.Execute(updateData, (TextWriter)stringWriter, (IServerWebApplication)(object)serverWebApplication);
					result = stringWriter.ToString();
				}
				if (SPContext.Current != null)
				{
					SPContext.Current.UnSetDesignTimeContext();
				}
				return result;
			}
			catch (Exception e)
			{
				throw HandleException(e);
			}
		}
		throw SoapServerException.MakeSoapException(null, WebPartPagesWebServicePermissionDenied);
	}

	[WebMethod]
	public Guid AddWebPartToZone(string pageUrl, string webPartXml, Storage storage, string zoneId, int zoneIndex)
	{
		try
		{
			EnsureUserIsAuthenticated();
			ULS.SendTraceTag(943285869u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "Usage: Security - Web Services: AddWebPart");
			SPWeb sPWeb = CreateWeb();
			Uri fullWebPartPageUrl = GetFullWebPartPageUrl(sPWeb, pageUrl, includeQueryString: true);
			if (Storage.Personal != storage && Storage.Shared != storage)
			{
				throw new ArgumentException(WebPartPageResource.GetString("InvalidStorage"));
			}
			using SPLimitedWebPartManager sPLimitedWebPartManager = sPWeb.GetLimitedWebPartManagerInternal(fullWebPartPageUrl, (storage != Storage.Shared) ? PageView.Personal : PageView.Shared, forRender: true, includeHidden: false);
			SPWeb web = sPLimitedWebPartManager.Web;
			System.Web.UI.WebControls.WebParts.WebPart importedWebPart;
			using (StringReader input = new StringReader(webPartXml))
			{
				XmlTextReader xmlTextReader = new XmlTextReader(input);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				WebPartImporter webPartImporter = WebPartImporter.Import(sPLimitedWebPartManager.WebPartManager, xmlTextReader, clearConnections: true, fullWebPartPageUrl, web);
				importedWebPart = webPartImporter.ImportedWebPart;
			}
			if (string.IsNullOrEmpty(zoneId))
			{
				return sPLimitedWebPartManager.AddWebPartInternal(importedWebPart, throwIfLocked: false);
			}
			return sPLimitedWebPartManager.AddWebPartInternal(importedWebPart, zoneId, zoneIndex, throwIfLocked: false);
		}
		catch (Exception ex)
		{
			throw WebPartPageSoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public Guid AddWebPart(string pageUrl, string webPartXml, Storage storage)
	{
		return AddWebPartToZone(pageUrl, webPartXml, storage, null, 0);
	}

	internal static string UTF8EncodedFileName(string title)
	{
		return SPHttpUtility.UrlEncodeFilenameForHttpHeader(title);
	}

	internal string GetAppropriateWebPartFilename(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		string text = webPart.Title;
		if (text.Length == 0)
		{
			text = WebPartPageResource.GetString("DefaultExportTitle");
		}
		char[] array = new char[11]
		{
			'\\', '/', ':', '?', '"', '<', '>', '|', '.', '*',
			';'
		};
		EffectiveWebPartType effectiveWebPartType = SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Export);
		string text2;
		int num;
		if (EffectiveWebPartType.SharePoint == effectiveWebPartType)
		{
			text2 = ".dwp";
			num = 124;
		}
		else
		{
			text2 = ".webpart";
			num = 120;
		}
		if (text.Length > num)
		{
			text = text.Substring(0, num);
		}
		for (int i = 0; i < array.Length; i++)
		{
			text = text.Replace(array[i], '_');
		}
		return text + text2;
	}

	internal string GetWebPartAndTitle(string pageurl, string storageKey, Storage storage, out string filename, bool fulldwp, Page exportPage, SPBehaviorInternal behavior)
	{
		return GetWebPartAndTitle(pageurl, new Guid(storageKey), storage, out filename, fulldwp, shouldUTF8Encode: true, exportPage, behavior);
	}

	internal string GetWebPartAndTitle(string pageurl, Guid storageKey, Storage storage, out string filename, bool fulldwp, bool shouldUTF8Encode, Page exportPage, SPBehaviorInternal behavior)
	{
		Uri uri = new Uri(pageurl);
		string result = null;
		filename = null;
		PageView requestedView = storage switch
		{
			Storage.Shared => PageView.Shared, 
			Storage.Personal => PageView.Personal, 
			_ => SPWeb.PageViewFromUri(uri, null), 
		};
		SPWeb sPWeb = CreateWeb();
		using SPLimitedWebPartManager sPLimitedWebPartManager = sPWeb.GetLimitedWebPartManagerInternal(uri, requestedView, forRender: false, includeHidden: true);
		SPWebPartManager webPartManager = sPLimitedWebPartManager.WebPartManager;
		_ = webPartManager.Web;
		if ((storage == Storage.Shared && !webPartManager.CustomizationMode) || (storage == Storage.Personal && !webPartManager.PersonalizationMode))
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("AccessDenied"));
		}
		System.Web.UI.WebControls.WebParts.WebPart webPart = webPartManager.ThrowIfInvalidStorageKey(storageKey);
		EffectiveWebPartType effectiveWebPartType = SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Export);
		if (EffectiveWebPartType.AspNet == effectiveWebPartType && behavior == SPBehaviorInternal.Version2)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("CallGetWebPart2Instead"));
		}
		if (fulldwp)
		{
			result = webPartManager.GetWebPartXml(webPart, shouldUTF8Encode);
		}
		else if (EffectiveWebPartType.SharePoint == effectiveWebPartType)
		{
			Microsoft.SharePoint.WebPartPages.WebPart webPart2 = webPart as Microsoft.SharePoint.WebPartPages.WebPart;
			result = (shouldUTF8Encode ? webPart2.WriteXmlAsUtf8(shouldExcludeSpecialProperties: true) : webPart2.WriteXml(shouldExcludeSpecialProperties: true));
		}
		filename = GetAppropriateWebPartFilename(webPart);
		return result;
	}

	[Obsolete("Use GetWebPart2 instead.")]
	[WebMethod]
	public string GetWebPart(string pageurl, Guid storageKey, Storage storage)
	{
		return GetWebPartCore(pageurl, storageKey, storage, SPBehaviorInternal.Version2);
	}

	[WebMethod]
	public string GetWebPart2(string pageurl, Guid storageKey, Storage storage, SPWebServiceBehavior behavior)
	{
		return GetWebPartCore(pageurl, storageKey, storage, SPBehaviorInternal.Version3);
	}

	private string GetWebPartCore(string pageurl, Guid storageKey, Storage storage, SPBehaviorInternal behavior)
	{
		try
		{
			SPWeb web = CreateWeb();
			string filename = null;
			return GetWebPartAndTitle(GetFullWebPartPageUrl(web, pageurl, includeQueryString: true).ToString(), storageKey, storage, out filename, fulldwp: true, shouldUTF8Encode: false, null, behavior);
		}
		catch (Exception ex)
		{
			throw WebPartPageSoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXml.SoapXmlElement GetCustomControlList()
	{
		EnsureUserIsAuthenticated();
		SPWeb sPWeb = CreateWeb();
		if (sPWeb.DoesUserHavePermissions(SPBasePermissions.ManageLists))
		{
			try
			{
				string customControlList = sPWeb.SafeControls.GetCustomControlList();
				return SoapXml.String2SoapXmlElement(customControlList);
			}
			catch (Exception e)
			{
				throw HandleException(e);
			}
		}
		throw SoapServerException.MakeSoapException(null, WebPartPagesWebServicePermissionDenied);
	}

	[WebMethod]
	public SoapXml.SoapXmlElement GetSafeAssemblyInfo()
	{
		EnsureUserIsAuthenticated();
		SPWeb sPWeb = CreateWeb();
		if (sPWeb.DoesUserHavePermissions(SPBasePermissions.ManageLists))
		{
			try
			{
				string safeAssemblyInfo = sPWeb.SafeControls.GetSafeAssemblyInfo();
				return SoapXml.String2SoapXmlElement(safeAssemblyInfo);
			}
			catch (Exception e)
			{
				throw HandleException(e);
			}
		}
		throw SoapServerException.MakeSoapException(null, WebPartPagesWebServicePermissionDenied);
	}

	[Obsolete("Use GetWebPartProperties2 instead.")]
	[WebMethod]
	public SoapXml.SoapXmlElement GetWebPartProperties(string pageUrl, Storage storage)
	{
		return GetWebPartPropertiesCore(pageUrl, storage, SPBehaviorInternal.Version2);
	}

	[WebMethod]
	public SoapXml.SoapXmlElement GetWebPartProperties2(string pageUrl, Storage storage, SPWebServiceBehavior behavior)
	{
		return GetWebPartPropertiesCore(pageUrl, storage, SPBehaviorInternal.Version3);
	}

	private SoapXml.SoapXmlElement GetWebPartPropertiesCore(string pageUrl, Storage storage, SPBehaviorInternal behavior)
	{
		try
		{
			EnsureUserIsAuthenticated();
			ULS.SendTraceTag(943285873u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "Usage: Security - Web Services: GetWebPartsProperties");
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter w = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
			xmlTextWriter.WriteStartElement("WebParts");
			try
			{
				SPWeb sPWeb = CreateWeb();
				string webRelativeWebPartPageUrl = GetWebRelativeWebPartPageUrl(sPWeb, pageUrl, includeQueryString: true);
				Uri uri = new Uri(sPWeb.Url + "/" + webRelativeWebPartPageUrl);
				using SPLimitedWebPartManager sPLimitedWebPartManager = sPWeb.GetLimitedWebPartManagerInternal(uri, (storage != Storage.Shared) ? PageView.Personal : PageView.Shared, forRender: false, includeHidden: true);
				SPWeb web = sPLimitedWebPartManager.Web;
				web.GetFileAndFpMetaInfoAsString(webRelativeWebPartPageUrl, out var strFile, out var _);
				EditingPageParser editingPageParser = new EditingPageParser(uri, strFile, web, sPLimitedWebPartManager, behavior);
				ArrayList allWebParts = editingPageParser.GetAllWebParts();
				foreach (System.Web.UI.WebControls.WebParts.WebPart item in allWebParts)
				{
					if (SPWebPartManager.GetEffectiveWebPartType(item.GetType(), SerializationTarget.Export) == EffectiveWebPartType.AspNet && behavior == SPBehaviorInternal.Version2)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("CallGetWebPartProperties2Instead"));
					}
					using StringReader input = new StringReader(sPLimitedWebPartManager.WebPartManager.GetWebPartXml(item, shouldUTF8Encode: false, shouldExcludeSpecialProperties: true, export: false));
					XmlTextReader xmlTextReader = new XmlTextReader(input);
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlTextReader.MoveToContent();
					xmlTextWriter.WriteStartElement("WebPart");
					xmlTextWriter.WriteAttributes(xmlTextReader, defattr: false);
					Guid guid = Guid.Empty;
					try
					{
						guid = ((item is Microsoft.SharePoint.WebPartPages.WebPart) ? ((Microsoft.SharePoint.WebPartPages.WebPart)item).StorageKey : sPLimitedWebPartManager.GetStorageKey(item));
					}
					catch
					{
					}
					xmlTextWriter.WriteAttributeString("ID", guid.ToString());
					xmlTextReader.Read();
					while (!xmlTextReader.EOF)
					{
						xmlTextWriter.WriteNode(xmlTextReader, defattr: false);
					}
				}
			}
			catch (Exception ex)
			{
				if (ex is WebPartPageUserException || ex is SPException)
				{
					xmlTextWriter.WriteComment(ex.Message);
				}
				else
				{
					xmlTextWriter.WriteComment(WebPartPageResource.GetString("GenericErrorText"));
				}
			}
			xmlTextWriter.WriteEndElement();
			string s = stringBuilder.ToString();
			return SoapXml.String2SoapXmlElement(s);
		}
		catch (Exception e)
		{
			throw HandleException(e);
		}
	}

	[Obsolete("Use SaveWebPart2 instead.")]
	[WebMethod]
	public void SaveWebPart(string pageUrl, Guid storageKey, string webPartXml, Storage storage)
	{
		SaveWebPartCore(pageUrl, storageKey, webPartXml, storage, allowTypeChange: false);
	}

	[WebMethod]
	public void SaveWebPart2(string pageUrl, Guid storageKey, string webPartXml, Storage storage, bool allowTypeChange)
	{
		SaveWebPartCore(pageUrl, storageKey, webPartXml, storage, allowTypeChange);
	}

	private void SaveWebPartCore(string pageUrl, Guid storageKey, string webPartXml, Storage storage, bool allowTypeChange)
	{
		try
		{
			EnsureUserIsAuthenticated();
			ULS.SendTraceTag(943285876u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "Usage: Security - Web Services: SaveWebPart");
			PageView requestedView = storage switch
			{
				Storage.Shared => PageView.Shared, 
				Storage.Personal => PageView.Personal, 
				_ => PageView.Default, 
			};
			SPWeb sPWeb = CreateWeb();
			Uri fullWebPartPageUrl = GetFullWebPartPageUrl(sPWeb, pageUrl, includeQueryString: true);
			using SPLimitedWebPartManager sPLimitedWebPartManager = sPWeb.GetLimitedWebPartManagerInternal(fullWebPartPageUrl, requestedView, forRender: false, includeHidden: true);
			SPWeb web = sPLimitedWebPartManager.Web;
			SPWebPartManager webPartManager = sPLimitedWebPartManager.WebPartManager;
			System.Web.UI.WebControls.WebParts.WebPart webPart = webPartManager.ThrowIfInvalidStorageKey(storageKey);
			System.Web.UI.WebControls.WebParts.WebPart importedWebPart;
			using (StringReader input = new StringReader(webPartXml))
			{
				XmlTextReader xmlTextReader = new XmlTextReader(input);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				WebPartImporter webPartImporter = WebPartImporter.Import(webPartManager, xmlTextReader, clearConnections: true, fullWebPartPageUrl, web);
				importedWebPart = webPartImporter.ImportedWebPart;
			}
			if (importedWebPart.GetType() != webPart.GetType() && (!allowTypeChange || !webPartManager.CanAddDeleteWebParts))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CannotChangeType"));
			}
			importedWebPart.ID = webPart.ID;
			if (webPartManager.GetZoneID(importedWebPart) == null)
			{
				WSSProps.SetZoneID(importedWebPart, webPartManager.GetZoneID(webPart), webPartManager);
			}
			WSSProps.SetStorageKeyInternal(importedWebPart, storageKey, webPartManager.AttachedProperties);
			webPartManager.SetSPWebPartType(importedWebPart, SPWebPartManager.GetSPWebPartType(webPart));
			Microsoft.SharePoint.WebPartPages.WebPart webPart2 = importedWebPart as Microsoft.SharePoint.WebPartPages.WebPart;
			Microsoft.SharePoint.WebPartPages.WebPart webPart3 = webPart as Microsoft.SharePoint.WebPartPages.WebPart;
			if (webPart2 != null && webPart3 != null)
			{
				webPart2.Connections = webPart3.Connections;
				webPart2.ConnectionID = webPart3.ConnectionID;
			}
			if (!importedWebPart.AllowClose && importedWebPart.IsClosed)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CantRemove"));
			}
			if (!webPart.AllowZoneChange && !importedWebPart.AllowZoneChange && webPartManager.GetZoneID(importedWebPart) != webPartManager.GetZoneID(webPart))
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("ZoneLocked"));
			}
			GetServerRelativeWebPartPageUrl(web, fullWebPartPageUrl.ToString(), includeQueryString: false);
			SPWebPartManager.TransferNonMarkupProperties(webPartManager, webPart, webPartManager, importedWebPart);
			SPLayoutProperties layoutProperties = new SPLayoutProperties(webPartManager, importedWebPart);
			webPartManager.WPSavePropertiesInternal(layoutProperties);
		}
		catch (Exception ex)
		{
			throw WebPartPageSoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void DeleteWebPart(string pageUrl, Guid storageKey, Storage storage)
	{
		try
		{
			EnsureUserIsAuthenticated();
			ULS.SendTraceTag(943285877u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "Usage: Security - Web Services: DeleteWebPart");
			PageView requestedView = storage switch
			{
				Storage.Shared => PageView.Shared, 
				Storage.Personal => PageView.Personal, 
				_ => PageView.Default, 
			};
			SPWeb sPWeb = CreateWeb();
			Uri fullWebPartPageUrl = GetFullWebPartPageUrl(sPWeb, pageUrl, includeQueryString: true);
			using SPLimitedWebPartManager sPLimitedWebPartManager = sPWeb.GetLimitedWebPartManagerInternal(fullWebPartPageUrl, requestedView, forRender: true, includeHidden: false);
			System.Web.UI.WebControls.WebParts.WebPart webPart = sPLimitedWebPartManager.WebPartManager.ThrowIfInvalidStorageKey(storageKey);
			sPLimitedWebPartManager.DeleteWebPart(webPart);
		}
		catch (Exception ex)
		{
			throw WebPartPageSoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string GetWebPartPageConnectionInfo(string sourcePageUrl, string sourcePageContents, string providerPartID, string lcid)
	{
		IServerDocumentDesigner parsingDocumentDesigner = null;
		try
		{
			EnsureUserIsAuthenticated();
			SPWeb sPWeb = CreateWeb();
			sPWeb.Request.ReadPagesRightsCheck(sPWeb.Url);
			System.Web.UI.WebControls.WebParts.WebPart webPart = null;
			Uri pageUrl = null;
			string result = null;
			if (!string.IsNullOrEmpty(sourcePageUrl))
			{
				string webRelativeWebPartPageUrl = GetWebRelativeWebPartPageUrl(sPWeb, sourcePageUrl, includeQueryString: true);
				pageUrl = new Uri(sPWeb.Url + "/" + webRelativeWebPartPageUrl);
			}
			using (SPLimitedWebPartManager limitedManager = sPWeb.GetLimitedWebPartManagerInternal(pageUrl, PageView.Shared, forRender: false, includeHidden: false))
			{
				SPWebPartManager manager;
				ArrayList wPListForConnections = GetWPListForConnections(sourcePageUrl, sourcePageContents, sPWeb, limitedManager, out manager, out parsingDocumentDesigner);
				SetThreadCulture(lcid);
				if (providerPartID == null || providerPartID.Length == 0)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("GetWebPartInvalidGuid"));
				}
				webPart = ConnectionRuntime.FindWebPartByEitherID(wPListForConnections, providerPartID);
				result = HandleConnections(manager, wPListForConnections, webPart, crossPage: false, providerPartID, lcid);
			}
			return result;
		}
		catch (Exception e)
		{
			throw HandleConnectionException(e);
		}
		finally
		{
			if (parsingDocumentDesigner != null)
			{
				parsingDocumentDesigner.Destroy();
			}
		}
	}

	[WebMethod]
	public string GetWebPartCrossPageCompatibility(string sourcePageUrl, string sourcePageContents, string targetPageUrl, string targetPageContents, string providerPartID, string lcid)
	{
		IServerDocumentDesigner parsingDocumentDesigner = null;
		IServerDocumentDesigner parsingDocumentDesigner2 = null;
		try
		{
			EnsureUserIsAuthenticated();
			SPWeb sPWeb = CreateWeb();
			sPWeb.Request.ReadPagesRightsCheck(sPWeb.Url);
			ArrayList arrayList = null;
			ArrayList arrayList2 = null;
			System.Web.UI.WebControls.WebParts.WebPart webPart = null;
			SPWebPartManager manager = null;
			SPWebPartManager manager2 = null;
			Uri pageUrl = null;
			string result = null;
			if (sourcePageUrl == targetPageUrl && sourcePageContents != null && sourcePageContents.Length == 0 && targetPageContents != null && targetPageContents.Length == 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CommunicationCrossPageSameSourceTarget"));
			}
			if (!string.IsNullOrEmpty(sourcePageUrl))
			{
				string webRelativeWebPartPageUrl = GetWebRelativeWebPartPageUrl(sPWeb, sourcePageUrl, includeQueryString: true);
				pageUrl = new Uri(sPWeb.Url + "/" + webRelativeWebPartPageUrl);
			}
			using (SPLimitedWebPartManager limitedManager = sPWeb.GetLimitedWebPartManagerInternal(pageUrl, PageView.Shared, forRender: false, includeHidden: false))
			{
				arrayList2 = GetWPListForConnections(sourcePageUrl, sourcePageContents, sPWeb, limitedManager, out manager, out parsingDocumentDesigner);
				if (!string.IsNullOrEmpty(targetPageUrl))
				{
					string webRelativeWebPartPageUrl2 = GetWebRelativeWebPartPageUrl(sPWeb, targetPageUrl, includeQueryString: true);
					pageUrl = new Uri(sPWeb.Url + "/" + webRelativeWebPartPageUrl2);
				}
				using SPLimitedWebPartManager limitedManager2 = sPWeb.GetLimitedWebPartManagerInternal(pageUrl, PageView.Shared, forRender: false, includeHidden: false);
				arrayList = GetWPListForConnections(targetPageUrl, targetPageContents, sPWeb, limitedManager2, out manager2, out parsingDocumentDesigner2);
				SetThreadCulture(lcid);
				if (providerPartID == null || providerPartID.Length == 0)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("GetWebPartInvalidGuid"));
				}
				webPart = ConnectionRuntime.FindWebPartByEitherID(arrayList2, providerPartID);
				arrayList.Add(webPart);
				result = HandleConnections(manager2, arrayList, webPart, crossPage: true, providerPartID, lcid);
			}
			return result;
		}
		catch (Exception e)
		{
			throw HandleConnectionException(e);
		}
		finally
		{
			if (parsingDocumentDesigner != null)
			{
				parsingDocumentDesigner.Destroy();
			}
			if (parsingDocumentDesigner2 != null)
			{
				parsingDocumentDesigner2.Destroy();
			}
		}
	}

	private ArrayList GetWPListForConnections(string pageUrl, string pageContents, SPWeb web, SPLimitedWebPartManager limitedManager, out SPWebPartManager manager, out IServerDocumentDesigner parsingDocumentDesigner)
	{
		ArrayList arrayList = null;
		parsingDocumentDesigner = null;
		manager = null;
		if (!web.AllowP2P)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("CommunicationNoAllowP2P"));
		}
		if (string.IsNullOrEmpty(pageContents))
		{
			if (!string.IsNullOrEmpty(pageUrl))
			{
				string webRelativeWebPartPageUrl = GetWebRelativeWebPartPageUrl(web, pageUrl, includeQueryString: true);
				Uri pageUri = new Uri(web.Url + "/" + webRelativeWebPartPageUrl);
				web.GetFileAndFpMetaInfoAsString(webRelativeWebPartPageUrl, out var strFile, out var _);
				if (limitedManager != null)
				{
					EditingPageParser editingPageParser = new EditingPageParser(pageUri, strFile, limitedManager.Web, limitedManager, SPBehaviorInternal.Version3);
					arrayList = editingPageParser.GetAllWebParts();
					manager = limitedManager.WebPartManager;
					parsingDocumentDesigner = editingPageParser.ParsingDocumentDesigner;
				}
			}
		}
		else
		{
			Uri pageUri2 = new Uri(web.Url);
			ConnectionsPageParser connectionsPageParser = new ConnectionsPageParser(pageUri2, pageContents, web);
			connectionsPageParser.Parse();
			parsingDocumentDesigner = connectionsPageParser.ParsingDocumentDesigner;
			arrayList = connectionsPageParser.WebParts;
			if (limitedManager != null && arrayList != null)
			{
				foreach (System.Web.UI.WebControls.WebParts.WebPart item in arrayList)
				{
					if (!(item is IListWebPart))
					{
						continue;
					}
					IListWebPart listWebPart = (IListWebPart)item;
					_ = listWebPart.ListId;
					if (listWebPart.ListId.Equals(Guid.Empty))
					{
						System.Web.UI.WebControls.WebParts.WebPart webPart2 = limitedManager.WebParts[item.ID];
						if (webPart2 != null && webPart2 is IListWebPart)
						{
							IListWebPart listWebPart2 = (IListWebPart)webPart2;
							listWebPart.ListId = listWebPart2.ListId;
						}
					}
				}
			}
			manager = connectionsPageParser.SPWebPartManager;
			if (manager == null)
			{
				manager = new SPWebPartManager();
			}
			foreach (SPProxyWebPartManager sPProxyWebPartManager in connectionsPageParser.SPProxyWebPartManagers)
			{
				foreach (SPWebPartConnection sPWebPartConnection in sPProxyWebPartManager.SPWebPartConnections)
				{
					manager.SPWebPartConnections.Add(sPWebPartConnection);
				}
			}
			if (connectionsPageParser.ErrorOccured)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("DesignPageParserError"));
			}
		}
		if (arrayList == null)
		{
			arrayList = new ArrayList();
		}
		return arrayList;
	}

	private SPWeb CreateWeb()
	{
		if (_spweb == null)
		{
			_spweb = SPControl.GetContextWeb(base.Context);
		}
		return _spweb;
	}

	private string GetWebRelativeWebPartPageUrl(SPWeb web, string pageUrl, bool includeQueryString)
	{
		return GetWebRelativeWebPartPageUrl(web, pageUrl, includeQueryString, allowMasterPage: false);
	}

	private string GetWebRelativeWebPartPageUrl(SPWeb web, string pageUrl, bool includeQueryString, bool allowMasterPage)
	{
		string webRelativeUrlFromUrl;
		try
		{
			webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(pageUrl, includeQueryString, canonicalizeUrl: true);
		}
		catch
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidUrlArgument"));
		}
		web.EnsureAspx(web.GetWebRelativeUrlFromUrl(pageUrl, includeQueryString: false, canonicalizeUrl: true), allowMasterPage);
		return webRelativeUrlFromUrl;
	}

	private string GetServerRelativeWebPartPageUrl(SPWeb web, string pageUrl, bool includeQueryString)
	{
		string serverRelativeUrlFromUrl;
		try
		{
			serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(pageUrl, includeQueryString, canonicalizeUrl: true);
		}
		catch
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidUrlArgument"));
		}
		web.EnsureAspx(web.GetServerRelativeUrlFromUrl(pageUrl, includeQueryString: false, canonicalizeUrl: true));
		return serverRelativeUrlFromUrl;
	}

	private Uri GetFullWebPartPageUrl(SPWeb web, string pageUrl, bool includeQueryString)
	{
		try
		{
			return web.GetFullUrlFromUrl(pageUrl, includeQueryString, canonicalizeUrl: true);
		}
		catch
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidUrlArgument"));
		}
	}

	private string HandleConnections(SPWebPartManager manager, ArrayList webParts, System.Web.UI.WebControls.WebParts.WebPart srcPart, bool crossPage, string guid, string lcid)
	{
		if (srcPart == null)
		{
			throw new ConnectionValidationException(WebPartPageResource.GetString("GetWebPartInvalidGuid"));
		}
		ConnectionRuntime connectionRuntime = new ConnectionRuntime(manager, webParts, inFrontPage: true, crossPage);
		ConnectionDesigner connectionDesigner = new ConnectionDesigner(connectionRuntime, manager, webParts, inWebServiceMode: true, crossPage);
		connectionRuntime.LoadConnections();
		connectionDesigner.DetermineWpCompatibilities(srcPart);
		SetThreadCulture(lcid);
		return connectionDesigner.GetXmlForFp(manager, srcPart, crossPage);
	}

	private void SetThreadCulture(string lcidString)
	{
		NumberFormatInfo numberFormat = Thread.CurrentThread.CurrentUICulture.NumberFormat;
		CultureInfo cultureInfo;
		try
		{
			int culture = int.Parse(lcidString, NumberStyles.Number, numberFormat);
			cultureInfo = new CultureInfo(culture, useUserOverride: true);
		}
		catch (Exception)
		{
			throw new ConnectionValidationException(WebPartPageResource.GetString("InvalidLcid"));
		}
		Utility.SetThreadCulture(cultureInfo, cultureInfo, force: true);
	}

	private void CheckPermissions()
	{
		if (!CreateWeb().DoesUserHavePermissions(SPBasePermissions.ManageLists))
		{
			throw SoapServerException.MakeSoapException(null, WebPartPagesWebServicePermissionDenied);
		}
	}
}
