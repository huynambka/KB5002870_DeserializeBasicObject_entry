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

namespace Microsoft.SharePoint.SoapServer
{
	// Token: 0x02002EE3 RID: 12003
	[WebService(Namespace = "http://microsoft.com/sharepoint/webpartpages")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class WebPartPagesWebService : WebService
	{
		// Token: 0x170095FC RID: 38396
		// (get) Token: 0x0601D03B RID: 118843 RVA: 0x009EDFFC File Offset: 0x009EC1FC
		public static XmlQualifiedName WebPartPagesWebServicePermissionDenied
		{
			get
			{
				return new XmlQualifiedName("WebPartPagesWebService.PermissionDenied", "http://microsoft.com/sharepoint/webpartpages");
			}
		}

		// Token: 0x0601D03C RID: 118844 RVA: 0x009EE010 File Offset: 0x009EC210
		public WebPartPagesWebService()
		{
		}

		// Token: 0x0601D03D RID: 118845 RVA: 0x009EE150 File Offset: 0x009EC350
		public WebPartPagesWebService(SPWeb spweb)
		{
			this._spweb = spweb;
		}

		// Token: 0x0601D03E RID: 118846 RVA: 0x009EE295 File Offset: 0x009EC495
		internal void EnsureUserIsAuthenticated()
		{
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				SPUtility.EnsureAuthentication(this._spweb);
			}
		}

		// Token: 0x0601D03F RID: 118847 RVA: 0x009EE2AC File Offset: 0x009EC4AC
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

		// Token: 0x0601D040 RID: 118848 RVA: 0x009EE2E0 File Offset: 0x009EC4E0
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

		// Token: 0x0601D041 RID: 118849 RVA: 0x009EE316 File Offset: 0x009EC516
		[Obsolete("Use GetWebPartPage instead.")]
		[WebMethod]
		public string GetWebPartPageDocument(string documentName)
		{
			return this.GetWebPartPageCore(documentName, SPBehaviorInternal.Version2);
		}

		// Token: 0x0601D042 RID: 118850 RVA: 0x009EE320 File Offset: 0x009EC520
		[WebMethod]
		public string GetWebPartPage(string documentName, SPWebServiceBehavior behavior)
		{
			return this.GetWebPartPageCore(documentName, SPBehaviorInternal.Version3);
		}

		// Token: 0x0601D043 RID: 118851 RVA: 0x009EE32C File Offset: 0x009EC52C
		private string GetWebPartPageCore(string documentName, SPBehaviorInternal behavior)
		{
			string text4;
			try
			{
				this.EnsureUserIsAuthenticated();
				ULS.SendTraceTag(943285864U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "Usage: Security - Web Services: GetWebPartPageDocument" });
				SPWeb spweb = this.CreateWeb();
				bool flag;
				documentName = Utility.CanonicalizeFullOrRelativeUrl(documentName, false, out flag);
				Uri uri;
				if (flag)
				{
					uri = new Uri(documentName);
				}
				else
				{
					string defaultUrl = spweb.DefaultUrl;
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
				long num4;
				string text;
				string text2;
				using (SPWebPartManager webPartManagerInternal = spweb.GetWebPartManagerInternal(uri, 0, PageView.Shared, false, true, out num4))
				{
					SPWeb web = webPartManagerInternal.Web;
					SPLimitedWebPartManager limitedWebPartManager = webPartManagerInternal.LimitedWebPartManager;
					if (SPContext.Current != null)
					{
						SPContext.Current.SetDesignTimeContext(web, null);
					}
					web.GetFileAndFpMetaInfoAsString(this.GetWebRelativeWebPartPageUrl(web, uri.ToString(), false, true), out text, out text2);
					SPControl.SetContextWeb(base.Context, web);
					SPControl.SetContextSite(base.Context, web.Site);
					foreach (object obj in limitedWebPartManager.WebParts)
					{
						global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
						Microsoft.SharePoint.WebPartPages.ErrorWebPart errorWebPart = webPart as Microsoft.SharePoint.WebPartPages.ErrorWebPart;
						if (errorWebPart != null && errorWebPart.FatalError)
						{
							string text3;
							switch (errorWebPart.ErrorType)
							{
							case ErrorType.Unsafe:
								text3 = "UnsafeControlEditor";
								break;
							case ErrorType.Deserialize:
								text3 = "CannotDeserialize";
								break;
							default:
								text3 = "GenericErrorText";
								break;
							}
							throw new WebPartPageUserException(WebPartPageResource.GetString(text3));
						}
					}
					EditingPageParser editingPageParser = new EditingPageParser(uri, text, web, limitedWebPartManager, behavior);
					text = editingPageParser.RenderForEdit();
				}
				text4 = text2 + text;
			}
			catch (IncorrectWebMethodException ex)
			{
				throw this.HandleException(ex);
			}
			return text4;
		}

		// Token: 0x0601D044 RID: 118852 RVA: 0x009EE5CC File Offset: 0x009EC7CC
		[WebMethod]
		public string RenderWebPartForEdit(string webPartXml)
		{
			IServerDocumentDesigner serverDocumentDesigner = null;
			string text3;
			try
			{
				WebPartImporter webPartImporter = null;
				string text = null;
				string text2 = null;
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = null;
				List<RegisterDirectiveData> list = null;
				this.EnsureUserIsAuthenticated();
				SPWeb spweb = this.CreateWeb();
				Uri uri = new Uri(spweb.Url);
				if (SPContext.Current != null)
				{
					SPContext.Current.SetDesignTimeContext(spweb, null);
				}
				SPWebPartManager spwebPartManager = new SPWebPartManager();
				Utility.SetThreadCulture(spweb);
				spweb.Request.ReadPagesRightsCheck(spweb.Url);
				ULS.SendTraceTag(943285865U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "Usage: Security - Web Services: RenderWebPartForEdit" });
				StringWriter stringWriter = new StringWriter();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
				MarkupProperties partPreviewAndPropertiesFromMarkup = ToolPane.GetPartPreviewAndPropertiesFromMarkup(uri, webPartXml, true, spwebPartManager, spweb, MarkupOption.PreviewAndProperties, false, false, ref webPart, ref text, ref text2, ref webPartImporter, ref list, ref serverDocumentDesigner, true);
				string preview = partPreviewAndPropertiesFromMarkup.Preview;
				string properties = partPreviewAndPropertiesFromMarkup.Properties;
				string error = partPreviewAndPropertiesFromMarkup.Error;
				xmlTextWriter.Formatting = Formatting.Indented;
				xmlTextWriter.Indentation = 4;
				xmlTextWriter.WriteStartElement("Results");
				xmlTextWriter.WriteStartElement("Result");
				xmlTextWriter.WriteAttributeString("ID", "0,RenderForEdit");
				xmlTextWriter.WriteAttributeString("Code", "0");
				if (error != null)
				{
					xmlTextWriter.WriteAttributeString("__error", error);
				}
				xmlTextWriter.WriteStartElement("DesignerInfo");
				xmlTextWriter.WriteElementString("Properties", properties);
				xmlTextWriter.WriteElementString("Preview", preview);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				if (serverDocumentDesigner != null)
				{
					serverDocumentDesigner.Destroy();
					serverDocumentDesigner = null;
				}
				text3 = stringWriter.ToString();
			}
			catch (Exception ex)
			{
				throw this.HandleException(ex);
			}
			finally
			{
				if (serverDocumentDesigner != null)
				{
					serverDocumentDesigner.Destroy();
					serverDocumentDesigner = null;
				}
			}
			return text3;
		}

		// Token: 0x0601D045 RID: 118853 RVA: 0x009EE7A8 File Offset: 0x009EC9A8
		[WebMethod]
		public string GetXmlDataFromDataSource(string queryXml)
		{
			this.EnsureUserIsAuthenticated();
			this.CheckPermissions();
			SPWeb spweb = this.CreateWeb();
			string text2;
			try
			{
				ULS.SendTraceTag(943285866U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "Usage: Security - Web Services: GetXmlDataFromDataSource" });
				string text = DataViewWebPart.DSPGetData(queryXml, spweb, null);
				text2 = text;
			}
			catch (Exception ex)
			{
				throw this.HandleException(ex);
			}
			return text2;
		}

		// Token: 0x0601D046 RID: 118854 RVA: 0x009EE818 File Offset: 0x009ECA18
		[WebMethod]
		public string GetFormCapabilityFromDataSourceControl(string dscXml)
		{
			this.EnsureUserIsAuthenticated();
			this.CheckPermissions();
			StringWriter stringWriter = null;
			XmlTextWriter xmlTextWriter = null;
			string text;
			try
			{
				ULS.SendTraceTag(947217762U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "Usage: Security - Web Services: GetFormCapabilityFromDataSourceControl" });
				SPWeb spweb = this.CreateWeb();
				if (SPContext.Current != null)
				{
					SPContext.Current.SetDesignTimeContext(spweb, null);
				}
				bool flag = !SPFarm.CheckFlag(ServerDebugFlags.DisableServerSideIncludes);
				EditingPageParser.VerifyControlOnSafeList(dscXml, null, spweb, flag, false);
				Page page = new Page();
				page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
				Control control;
				using (new AllowUnsafeControlsOverride())
				{
					control = page.ParseControl(dscXml, false);
				}
				((IParserAccessor)page).AddParsedSubObject(control);
				IDataSource dataSource = control.Controls[0] as IDataSource;
				if (dataSource == null)
				{
					text = WebPartPageResource.GetString("NotADataSourceControl");
				}
				else
				{
					this.ReparameterDataSourceControl(dataSource);
					this.DisableCachingIfPresent(dataSource);
					bool flag2 = false;
					bool flag3 = false;
					bool flag4 = false;
					IHierarchicalDataSource hierarchicalDataSource = dataSource as IHierarchicalDataSource;
					if (hierarchicalDataSource != null && hierarchicalDataSource.GetHierarchicalView(string.Empty) is UpdateableHierarchicalView)
					{
						flag2 = true;
						flag3 = true;
						flag4 = true;
					}
					else
					{
						DataSourceView view = dataSource.GetView(string.Empty);
						if (view != null)
						{
							flag2 = view.CanUpdate;
							flag3 = view.CanInsert;
							flag4 = view.CanDelete;
						}
					}
					StringBuilder stringBuilder = new StringBuilder();
					stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
					xmlTextWriter = new XmlTextWriter(stringWriter);
					xmlTextWriter.WriteStartElement("FormCapability");
					xmlTextWriter.WriteAttributeString("CanUpdate", flag2.ToString());
					xmlTextWriter.WriteAttributeString("CanInsert", flag3.ToString());
					xmlTextWriter.WriteAttributeString("CanDelete", flag4.ToString());
					xmlTextWriter.WriteEndElement();
					xmlTextWriter.Flush();
					stringWriter.Flush();
					text = stringBuilder.ToString();
				}
			}
			catch (Exception ex)
			{
				throw this.HandleException(ex);
			}
			finally
			{
				if (xmlTextWriter != null)
				{
					xmlTextWriter.Close();
				}
				if (stringWriter != null)
				{
					stringWriter.Close();
				}
			}
			return text;
		}

		// Token: 0x0601D047 RID: 118855 RVA: 0x009EEA4C File Offset: 0x009ECC4C
		private static string UpdateDefaultView(string listViewXml, string partialViewXml)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(listViewXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode("View");
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("Query");
			if (xmlNode2 != null)
			{
				xmlNode2.RemoveAll();
			}
			if (!string.IsNullOrEmpty(partialViewXml))
			{
				XmlDocument xmlDocument2 = new XmlDocument();
				using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(partialViewXml)))
				{
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument2.Load(xmlTextReader2);
				}
				XmlNode xmlNode3 = xmlDocument2.SelectSingleNode("View");
				if (xmlDocument2 != null)
				{
					XmlNode xmlNode4 = xmlNode3.SelectSingleNode("RowLimit");
					if (xmlNode4 != null)
					{
						xmlNode4 = xmlNode.OwnerDocument.ImportNode(xmlNode4, true);
					}
					XmlNode xmlNode5 = xmlNode.SelectSingleNode("RowLimit");
					if (xmlNode4 != null && xmlNode5 != null)
					{
						xmlNode.ReplaceChild(xmlNode4, xmlNode5);
					}
					else if (xmlNode4 != null)
					{
						xmlNode.AppendChild(xmlNode4);
					}
					XmlNode xmlNode6 = xmlNode3.SelectSingleNode("ViewStyle");
					if (xmlNode6 != null)
					{
						xmlNode6 = xmlNode.OwnerDocument.ImportNode(xmlNode6, true);
					}
					XmlNode xmlNode7 = xmlNode.SelectSingleNode("ViewStyle");
					if (xmlNode6 != null && xmlNode7 != null)
					{
						xmlNode.ReplaceChild(xmlNode6, xmlNode7);
					}
					else if (xmlNode6 != null)
					{
						xmlNode.AppendChild(xmlNode6);
					}
					else if (xmlNode7 != null)
					{
						xmlNode.RemoveChild(xmlNode7);
					}
					XmlNode xmlNode8 = xmlNode3.SelectSingleNode("ViewFields");
					if (xmlNode8 != null)
					{
						xmlNode8 = xmlNode.OwnerDocument.ImportNode(xmlNode8, true);
					}
					XmlNode xmlNode9 = xmlNode.SelectSingleNode("ViewFields");
					if (xmlNode8 != null && xmlNode9 != null)
					{
						xmlNode.ReplaceChild(xmlNode8, xmlNode9);
					}
					else if (xmlNode8 != null)
					{
						xmlNode.AppendChild(xmlNode8);
					}
				}
			}
			return xmlNode.OuterXml;
		}

		// Token: 0x0601D048 RID: 118856 RVA: 0x009EEC20 File Offset: 0x009ECE20
		private static SPView SPViewForList(SPList list)
		{
			SPView spview = null;
			if (list.DefaultView != null)
			{
				spview = list.DefaultView;
			}
			else if (list.Views.Count > 0)
			{
				foreach (object obj in list.Views)
				{
					SPView spview2 = (SPView)obj;
					if (spview2.BaseViewID != "0")
					{
						spview = spview2;
						break;
					}
				}
			}
			return spview;
		}

		// Token: 0x0601D049 RID: 118857 RVA: 0x009EECAC File Offset: 0x009ECEAC
		private static void AddAllowedFields(XmlDocument xpn, SPList list, string finder)
		{
			if (list.HasExternalDataSource)
			{
				IView finderView = list.DataSource.Entity.GetFinderView(finder);
				if (finderView != null)
				{
					XmlElement xmlElement = xpn.CreateElement("AllowedFields");
					xpn.FirstChild.AppendChild(xmlElement);
					foreach (object obj in list.Fields)
					{
						SPField spfield = (SPField)obj;
						XmlNode xmlNode = xpn.CreateNode("element", "FieldRef", "");
						XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("Name");
						xmlAttribute.Value = spfield.InternalName;
						xmlNode.Attributes.SetNamedItem(xmlAttribute);
						XmlAttribute xmlAttribute2 = xmlNode.OwnerDocument.CreateAttribute("Allowed");
						xmlAttribute2.Value = (SPExternalList.FieldAllowedForIView(spfield, finderView) ? "1" : "0");
						xmlNode.Attributes.SetNamedItem(xmlAttribute2);
						xmlElement.AppendChild(xmlNode);
					}
				}
			}
		}

		// Token: 0x0601D04A RID: 118858 RVA: 0x009EEDD0 File Offset: 0x009ECFD0
		[WebMethod]
		public string GetExpandedListViewXml(string webId, string listViewXml, string listGuid, string listUrl, string listDisplayName, bool hasConnection, bool partialView)
		{
			this.EnsureUserIsAuthenticated();
			this.CheckPermissions();
			bool flag = false;
			SPWeb spweb = null;
			string outerXml;
			try
			{
				ULS.SendTraceTag(1768516968U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "Usage: Security - Web Services: GetExpandedListViewXml" });
				SPWeb spweb2 = this.CreateWeb();
				Guid guid = Guid.Empty;
				if (SPContext.Current != null)
				{
					SPContext.Current.SetDesignTimeContext(spweb2, null);
				}
				if (!string.IsNullOrEmpty(webId))
				{
					Guid guid2 = new Guid(webId);
					if (guid2 != Guid.Empty && guid2 != spweb2.ID && HttpContext.Current != null)
					{
						SPContext context = SPContext.GetContext(HttpContext.Current);
						spweb = context.Site.OpenWeb(guid2);
						if (spweb.Exists)
						{
							spweb2 = spweb;
							guid = spweb.ID;
						}
					}
				}
				SPList splistFromName = SPUtility.GetSPListFromName(null, spweb2, guid, listGuid, listUrl, listDisplayName);
				SPView spview = WebPartPagesWebService.SPViewForList(splistFromName);
				if (partialView || string.IsNullOrEmpty(listViewXml))
				{
					string text = null;
					if (partialView)
					{
						text = listViewXml;
					}
					flag = true;
					if (spview != null)
					{
						listViewXml = spview.GetListViewXml(true);
						if (string.IsNullOrEmpty(listViewXml))
						{
							foreach (object obj in splistFromName.Views)
							{
								SPView spview2 = (SPView)obj;
								listViewXml = spview2.GetListViewXml(true);
								if (!string.IsNullOrEmpty(listViewXml))
								{
									break;
								}
							}
						}
						if (!spview.RecurrenceRowset)
						{
							listViewXml = WebPartPagesWebService.UpdateDefaultView(listViewXml, text);
						}
					}
				}
				XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
				xsltListViewWebPart.ListName = splistFromName.ID.ToString();
				xsltListViewWebPart.SPList = splistFromName;
				xsltListViewWebPart.XmlDefinition = listViewXml;
				xsltListViewWebPart.expandForClient = true;
				xsltListViewWebPart.SingleDataSource.GetXPathNavigator();
				xsltListViewWebPart.ExpandXmlDefinition();
				XmlDocument xmldom = xsltListViewWebPart.SingleDataSource.GetXMLDom(ResultContentType.Both);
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
				XmlElement xmlElement = xmldom.ImportNode(listViewXmlDom, true) as XmlElement;
				xmlElement.SetAttribute("UIVersion", spweb2.UIVersion.ToString(CultureInfo.InvariantCulture));
				xmldom.FirstChild.InsertBefore(xmlElement, xmldom.FirstChild.LastChild);
				string text2 = string.Empty;
				using (SecurityContext.RevertToSelf())
				{
					text2 = SPUtility.CustomXsls();
				}
				if (!string.IsNullOrEmpty(text2))
				{
					xmlElement.SetAttribute("CustomXsl", text2);
				}
				if (flag)
				{
					XmlElement xmlElement2 = xmldom.CreateElement("ParamBindings");
					XmlText xmlText = xmldom.CreateTextNode(xsltListViewWebPart.ParameterBindings);
					xmlElement2.AppendChild(xmlText);
					xmldom.FirstChild.InsertBefore(xmlElement2, xmldom.FirstChild.LastChild);
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(listViewXml)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					XmlNode xmlNode3 = xmldom.CreateNode("element", "XmlDefinition", "");
					XmlNode xmlNode4 = xmldom.ImportNode(xmlDocument.DocumentElement, true);
					xmlNode3.AppendChild(xmlNode4);
					xmldom.FirstChild.AppendChild(xmlNode3);
				}
				XmlNode xmlNode5 = listViewXmlDom.SelectSingleNode("//Method/@Name");
				if (xmlNode5 != null)
				{
					string value = xmlNode5.Value;
					if (!string.IsNullOrEmpty(value))
					{
						WebPartPagesWebService.AddAllowedFields(xmldom, splistFromName, value);
					}
				}
				outerXml = xmldom.OuterXml;
			}
			catch (Exception ex)
			{
				throw this.HandleException(ex);
			}
			finally
			{
				if (spweb != null)
				{
					spweb.Close();
				}
			}
			return outerXml;
		}

		// Token: 0x0601D04B RID: 118859 RVA: 0x009EF230 File Offset: 0x009ED430
		[WebMethod]
		public string GetDataFromDataSourceControl(string dscXml, string contextUrl)
		{
			this.EnsureUserIsAuthenticated();
			this.CheckPermissions();
			string text2;
			try
			{
				ULS.SendTraceTag(943285867U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "Usage: Security - Web Services: GetDatafromDataSourceControl" });
				SPWeb spweb = this.CreateWeb();
				if (!string.IsNullOrEmpty(contextUrl) && !contextUrl.StartsWith("unsaved://"))
				{
					IServerWebApplication serverWebApplication = new ServerWebApplication(spweb);
					if (contextUrl.StartsWith("~/"))
					{
						contextUrl = contextUrl.Substring(2);
					}
					Uri uri = new Uri(new Uri(spweb.Url + "/"), contextUrl);
					string text = HttpUtility.UrlDecode(uri.AbsolutePath);
					serverWebApplication.SetDesignerContext(text);
				}
				else if (SPContext.Current != null)
				{
					SPContext.Current.SetDesignTimeContext(spweb, null);
				}
				bool flag = !SPFarm.CheckFlag(ServerDebugFlags.DisableServerSideIncludes);
				EditingPageParser.VerifyControlOnSafeList(dscXml, null, spweb, flag, false);
				Page page = new Page();
				page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
				Control control;
				using (new AllowUnsafeControlsOverride())
				{
					control = page.ParseControl(dscXml, false);
				}
				((IParserAccessor)page).AddParsedSubObject(control);
				IDataSource dataSource = control.Controls[0] as IDataSource;
				if (dataSource == null)
				{
					text2 = WebPartPageResource.GetString("NotADataSourceControl");
				}
				else
				{
					this.ReparameterDataSourceControl(dataSource);
					this.DisableCachingIfPresent(dataSource);
					string text3;
					DataFormWebPart.SetSqlPaging(dataSource as SqlDataSource, string.Empty, 99, out text3);
					SingleDataSource singleDataSource = new SingleDataSource(dataSource, base.Context);
					XmlDocument xmldom = SingleDataSource.GetXMLDom(dataSource, ResultContentType.Both);
					if (xmldom != null)
					{
						text2 = xmldom.OuterXml;
					}
					else
					{
						XPathNavigator xpathNavigator = singleDataSource.GetXPathNavigator();
						if (xpathNavigator != null)
						{
							text2 = xpathNavigator.OuterXml;
						}
						else
						{
							text2 = string.Empty;
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw this.HandleException(ex);
			}
			return text2;
		}

		// Token: 0x0601D04C RID: 118860 RVA: 0x009EF420 File Offset: 0x009ED620
		private void ReparameterDataSourceControl(IDataSource theDataSource)
		{
			ISampleData sampleData = theDataSource as ISampleData;
			if (sampleData != null)
			{
				sampleData.ShowSampleData = true;
			}
			PropertyDescriptorCollection properties = global::System.ComponentModel.TypeDescriptor.GetProperties(theDataSource);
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
			AggregateDataSource aggregateDataSource = theDataSource as AggregateDataSource;
			if (aggregateDataSource != null)
			{
				foreach (object obj in aggregateDataSource.Sources)
				{
					IDataSource dataSource = (IDataSource)obj;
					this.ReparameterDataSourceControl(dataSource);
				}
			}
		}

		// Token: 0x0601D04D RID: 118861 RVA: 0x009EF578 File Offset: 0x009ED778
		private void DisableCachingIfPresent(IDataSource theDataSource)
		{
			PropertyDescriptorCollection properties = global::System.ComponentModel.TypeDescriptor.GetProperties(theDataSource);
			PropertyDescriptor propertyDescriptor = properties["EnableCaching"];
			if (propertyDescriptor != null)
			{
				propertyDescriptor.SetValue(theDataSource, false);
			}
		}

		// Token: 0x0601D04E RID: 118862 RVA: 0x009EF5A8 File Offset: 0x009ED7A8
		public string FetchLegalWorkflowActionsV4()
		{
			this.EnsureUserIsAuthenticated();
			SPWeb spweb = this.CreateWeb();
			int num = 15;
			if (spweb != null && spweb.Site != null)
			{
				num = spweb.Site.CompatibilityLevel;
			}
			if (!this.CreateWeb().DoesUserHavePermissions(SPBasePermissions.ManageLists))
			{
				throw SoapServerException.MakeSoapException(null, WebPartPagesWebService.WebPartPagesWebServicePermissionDenied);
			}
			string text3;
			try
			{
				uint language = spweb.Language;
				if (WebPartPagesWebService.workflowActionsV4Key == null)
				{
					Random random = new Random();
					WebPartPagesWebService.workflowActionsV4Key = "workflowActions" + random.Next(1000000);
				}
				string text = string.Concat(new object[]
				{
					WebPartPagesWebService.workflowActionsV4Key,
					"_",
					language,
					"_",
					num
				});
				string text2 = (string)HttpRuntime.Cache.Get(text);
				if (text2 == null)
				{
					text2 = this.GetCacheableWorkflow4ActionsFromFileSystem(language);
					HttpRuntime.Cache.Insert(text, text2);
				}
				string workflowActionsFromFeatureElementsV = this.GetWorkflowActionsFromFeatureElementsV4(language, spweb);
				text2 = text2.Replace("<Action UserCodeActionsMarker=\"true\" />", workflowActionsFromFeatureElementsV.ToString());
				text3 = text2;
			}
			catch (SPWorkflowDisabledException)
			{
				text3 = "<DeclarativeWorkflowDisabled/>";
			}
			catch (Exception ex)
			{
				throw this.HandleException(ex);
			}
			return text3;
		}

		// Token: 0x0601D04F RID: 118863 RVA: 0x009EF6F4 File Offset: 0x009ED8F4
		[WebMethod]
		public string FetchLegalWorkflowActions()
		{
			this.EnsureUserIsAuthenticated();
			SPWeb spweb = this.CreateWeb();
			int num = 15;
			if (spweb != null && spweb.Site != null)
			{
				num = spweb.Site.CompatibilityLevel;
			}
			this.CheckPermissions();
			string text3;
			try
			{
				SPWorkflowNoCodeSupport.EnsureDeclarativeWorkflowEnabled(spweb);
				uint language = spweb.Language;
				if (WebPartPagesWebService.workflowActionsKey == null)
				{
					Random random = new Random();
					WebPartPagesWebService.workflowActionsKey = "workflowActions" + random.Next(1000000);
				}
				string text = string.Concat(new object[]
				{
					WebPartPagesWebService.workflowActionsKey,
					"_",
					language,
					"_",
					num
				});
				string text2 = (string)HttpRuntime.Cache.Get(text);
				if (text2 == null)
				{
					text2 = this.GetCacheableWorkflowActionsFromFileSystem(language);
					HttpRuntime.Cache.Insert(text, text2);
				}
				string workflowActionsFromFeatureElements = this.GetWorkflowActionsFromFeatureElements(language, spweb, "WorkflowActions");
				text2 = text2.Replace("<Action UserCodeActionsMarker=\"true\" />", workflowActionsFromFeatureElements.ToString());
				text3 = text2;
			}
			catch (SPWorkflowDisabledException)
			{
				text3 = "<DeclarativeWorkflowDisabled/>";
			}
			catch (Exception ex)
			{
				throw this.HandleException(ex);
			}
			return text3;
		}

		// Token: 0x0601D050 RID: 118864 RVA: 0x009EF834 File Offset: 0x009EDA34
		private string GetCacheableWorkflowActionsFromFileSystemCore(uint currentLcid, string actionsName, WebPartPagesWebService.ActionsFileNodeTypes[] nodeTypes, string extension)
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
					XmlReader xmlReader = XmlReader.Create(fileStream);
					xmlDocument.Load(xmlReader);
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
				xmlDocument = this.SetupAggregateActionsDocument(currentLcid, nodeTypes);
			}
			foreach (WebPartPagesWebService.ActionsFileNodeTypes actionsFileNodeTypes in nodeTypes)
			{
				if (xmlDocument.SelectSingleNode(actionsFileNodeTypes.CollectionNodePath) == null)
				{
					throw new InvalidOperationException(WebPartPageResource.GetString("WorkflowActionsMalFormed"));
				}
			}
			return this.GetFileSystemActions(xmlDocument, nodeTypes, extension, currentLcid, 15);
		}

		// Token: 0x0601D051 RID: 118865 RVA: 0x009EF950 File Offset: 0x009EDB50
		private string GetCacheableWorkflow4ActionsFromFileSystem(uint currentLcid)
		{
			return this.GetCacheableWorkflowActionsFromFileSystemCore(currentLcid, "workflow15.actions4", this.s_NodeTypes4, "*.actions4");
		}

		// Token: 0x0601D052 RID: 118866 RVA: 0x009EF96C File Offset: 0x009EDB6C
		private XmlDocument SetupAggregateActionsDocument(uint currentLcid, WebPartPagesWebService.ActionsFileNodeTypes[] nodeTypes)
		{
			XmlDocument xmlDocument = new XmlDocument();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<WorkflowInfo>");
			foreach (WebPartPagesWebService.ActionsFileNodeTypes actionsFileNodeTypes in nodeTypes)
			{
				stringBuilder.Append(actionsFileNodeTypes.EmptyCollectionText);
			}
			stringBuilder.Append("</WorkflowInfo>");
			xmlDocument.LoadXml(stringBuilder.ToString());
			CultureInfo cultureInfo = new CultureInfo((int)currentLcid, false);
			XmlElement xmlElement = xmlDocument.SelectSingleNode("/WorkflowInfo") as XmlElement;
			if (xmlElement != null)
			{
				xmlElement.SetAttribute("Language", cultureInfo.Name);
			}
			return xmlDocument;
		}

		// Token: 0x0601D053 RID: 118867 RVA: 0x009EFA04 File Offset: 0x009EDC04
		private string GetFileSystemActions(XmlDocument aggregateActions, WebPartPagesWebService.ActionsFileNodeTypes[] nodeTypes, string fileExtension, uint currentLcid, int buildVersion)
		{
			Dictionary<string, FileInfo> dictionary = new Dictionary<string, FileInfo>(StringComparer.OrdinalIgnoreCase);
			for (int i = 14; i <= buildVersion; i++)
			{
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\" + currentLcid + "\\Workflow", i);
				DirectoryInfo directoryInfo = new DirectoryInfo(versionedGenericSetupPath);
				FileInfo[] files = directoryInfo.GetFiles(fileExtension);
				foreach (FileInfo fileInfo in files)
				{
					dictionary[fileInfo.Name] = fileInfo;
				}
			}
			FileStream fileStream = null;
			if (dictionary != null && dictionary.Values.Count > 0)
			{
				foreach (FileInfo fileInfo2 in dictionary.Values)
				{
					try
					{
						fileStream = fileInfo2.OpenRead();
						XmlDocument xmlDocument = new XmlDocument();
						XmlReader xmlReader = XmlReader.Create(fileStream);
						xmlDocument.Load(xmlReader);
						if (string.Compare(fileInfo2.Name, "wss.actions", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(fileInfo2.Name, "workflow15.actions4", StringComparison.OrdinalIgnoreCase) != 0)
						{
							foreach (WebPartPagesWebService.ActionsFileNodeTypes actionsFileNodeTypes in nodeTypes)
							{
								XmlNode xmlNode = aggregateActions.SelectSingleNode(actionsFileNodeTypes.CollectionNodePath);
								XmlNodeList xmlNodeList = xmlDocument.SelectNodes(actionsFileNodeTypes.ElementNodePath);
								foreach (object obj in xmlNodeList)
								{
									XmlNode xmlNode2 = (XmlNode)obj;
									xmlNode.AppendChild(aggregateActions.ImportNode(xmlNode2, true));
								}
							}
						}
					}
					catch (XmlException ex)
					{
						ULS.SendTraceTag(1591066U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Failed to process actions file {0} with error {1}", new object[]
						{
							fileInfo2.Name,
							ex.ToString()
						});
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
			XmlNode xmlNode3 = aggregateActions.CreateElement("Action");
			XmlAttribute xmlAttribute = aggregateActions.CreateAttribute("UserCodeActionsMarker");
			xmlAttribute.Value = "true";
			xmlNode3.Attributes.Append(xmlAttribute);
			XmlNode xmlNode4 = aggregateActions.SelectSingleNode("/WorkflowInfo/Actions");
			xmlNode4.AppendChild(xmlNode3);
			return aggregateActions.OuterXml;
		}

		// Token: 0x0601D054 RID: 118868 RVA: 0x009EFCB4 File Offset: 0x009EDEB4
		private string GetCacheableWorkflowActionsFromFileSystem(uint currentLcid)
		{
			return this.GetCacheableWorkflowActionsFromFileSystemCore(currentLcid, "wss.actions", this.s_NodeTypes, "*.actions");
		}

		// Token: 0x0601D055 RID: 118869 RVA: 0x009EFCD0 File Offset: 0x009EDED0
		private string GetWorkflowActionsFromFeatureElementsV4(uint currentLcid, SPWeb contextWeb)
		{
			int compatibilityLevel = contextWeb.Site.CompatibilityLevel;
			Dictionary<Guid, SPFeatureDefinition> dictionary = new Dictionary<Guid, SPFeatureDefinition>();
			foreach (SPFeatureDefinition spfeatureDefinition in SPFarm.Local.FeatureDefinitions.GetFeatureDefintionList(compatibilityLevel))
			{
				dictionary.Add(spfeatureDefinition.Id, spfeatureDefinition);
			}
			foreach (SPFeatureDefinition spfeatureDefinition2 in contextWeb.Site.FeatureDefinitions)
			{
				dictionary[spfeatureDefinition2.Id] = spfeatureDefinition2;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)contextWeb.Features))
			{
				SPFeatureDefinition spfeatureDefinition3 = null;
				if (dictionary.ContainsKey(spfeature.DefinitionId))
				{
					spfeatureDefinition3 = dictionary[spfeature.DefinitionId];
				}
				if (spfeatureDefinition3 != null)
				{
					CultureInfo cultureInfo = new CultureInfo((int)currentLcid);
					using (IEnumerator enumerator4 = ((IEnumerable)spfeatureDefinition3.GetElementDefinitions(cultureInfo)).GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							object obj = enumerator4.Current;
							SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
							if (string.Compare(spelementDefinition.ElementType, "Module", StringComparison.OrdinalIgnoreCase) == 0)
							{
								SPModuleElement spmoduleElement = spelementDefinition as SPModuleElement;
								if (spmoduleElement != null)
								{
									string url = spmoduleElement.Url;
									XmlNodeList xmlNodeList = spmoduleElement.XmlDefinition.SelectNodes(SPFeatureDefinition.WssPrefix + "File", spmoduleElement.FeatureDefinition.NamespaceManager);
									if (xmlNodeList != null)
									{
										foreach (object obj2 in xmlNodeList)
										{
											XmlNode xmlNode = (XmlNode)obj2;
											XmlElement xmlElement = xmlNode as XmlElement;
											if (xmlElement != null)
											{
												string attribute = xmlElement.GetAttribute("Url");
												if (!string.IsNullOrEmpty(attribute) && attribute.EndsWith(".actions4", StringComparison.OrdinalIgnoreCase))
												{
													string text = (string.IsNullOrEmpty(url) ? attribute : (url + "/" + attribute));
													SPFile spfile = new SPFile(contextWeb, text);
													if (spfile != null && spfile.Exists)
													{
														byte[] array = spfile.OpenBinary();
														using (MemoryStream memoryStream = new MemoryStream(array))
														{
															using (StreamReader streamReader = new StreamReader(memoryStream, Encoding.UTF8))
															{
																string text2 = streamReader.ReadToEnd().Trim();
																text2 = text2.Replace("\t", string.Empty);
																text2 = text2.Replace("\r\n", string.Empty);
																if (text2.StartsWith("<WorkflowInfo>", StringComparison.OrdinalIgnoreCase) && text2.EndsWith("</WorkflowInfo>", StringComparison.OrdinalIgnoreCase))
																{
																	text2 = text2.Substring(14, text2.Length - 14 - 15).Trim();
																}
																if (text2.StartsWith("<Actions>", StringComparison.OrdinalIgnoreCase) && text2.EndsWith("</Actions>", StringComparison.OrdinalIgnoreCase))
																{
																	text2 = text2.Substring(9, text2.Length - 9 - 10).Trim();
																}
																stringBuilder.Append(text2);
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
						continue;
					}
				}
				ULS.SendTraceTag(1681156400U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Feature definition with id {0} not found.", new object[] { spfeature.DefinitionId });
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601D056 RID: 118870 RVA: 0x009F0118 File Offset: 0x009EE318
		private string GetWorkflowActionsFromFeatureElements(uint currentLcid, SPWeb contextWeb, string elementDefinitionName = "WorkflowActions")
		{
			int compatibilityLevel = contextWeb.Site.CompatibilityLevel;
			Dictionary<Guid, SPFeatureDefinition> dictionary = new Dictionary<Guid, SPFeatureDefinition>();
			foreach (SPFeatureDefinition spfeatureDefinition in SPFarm.Local.FeatureDefinitions.GetFeatureDefintionList(compatibilityLevel))
			{
				dictionary.Add(spfeatureDefinition.Id, spfeatureDefinition);
			}
			foreach (SPFeatureDefinition spfeatureDefinition2 in contextWeb.Site.FeatureDefinitions)
			{
				dictionary[spfeatureDefinition2.Id] = spfeatureDefinition2;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)contextWeb.Site.Features))
			{
				SPFeatureDefinition spfeatureDefinition3 = null;
				if (dictionary.ContainsKey(spfeature.DefinitionId))
				{
					spfeatureDefinition3 = dictionary[spfeature.DefinitionId];
				}
				if (spfeatureDefinition3 != null)
				{
					CultureInfo cultureInfo = new CultureInfo((int)currentLcid);
					using (IEnumerator enumerator4 = ((IEnumerable)spfeatureDefinition3.GetElementDefinitions(cultureInfo)).GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							object obj = enumerator4.Current;
							SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
							if (spelementDefinition.XmlDefinition.Name == elementDefinitionName)
							{
								XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(spelementDefinition.XmlDefinition.OwnerDocument.NameTable);
								xmlNamespaceManager.AddNamespace("sts", "http://schemas.microsoft.com/sharepoint/");
								XmlNodeList xmlNodeList = spelementDefinition.XmlDefinition.SelectNodes("sts:Action", xmlNamespaceManager);
								foreach (object obj2 in xmlNodeList)
								{
									XmlNode xmlNode = (XmlNode)obj2;
									XmlAttribute xmlAttribute = xmlNode.Attributes["__SolutionId"];
									if (xmlAttribute == null)
									{
										xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("__SolutionId");
										xmlNode.Attributes.Append(xmlAttribute);
									}
									xmlAttribute.Value = spfeatureDefinition3.SolutionId.ToString();
								}
								string text = spelementDefinition.XmlDefinition.InnerXml.Replace(" xmlns=\"http://schemas.microsoft.com/sharepoint/\"", "");
								stringBuilder.Append(text);
							}
						}
						continue;
					}
				}
				ULS.SendTraceTag(1401732U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Feature definition with id {0} not found.", new object[] { spfeature.DefinitionId });
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601D057 RID: 118871 RVA: 0x009F043C File Offset: 0x009EE63C
		[WebMethod]
		public string ValidateWorkflowMarkupAndCreateSupportObjects(string workflowMarkupText, string rulesText, string configBlob, string flag)
		{
			this.EnsureUserIsAuthenticated();
			this.CheckPermissions();
			SPWeb spweb = this.CreateWeb();
			string text;
			try
			{
				SPWorkflowNoCodeSupport.EnsureDeclarativeWorkflowEnabled(spweb);
				int num = int.Parse(flag, CultureInfo.InvariantCulture);
				if (num < 1 || num > 2)
				{
					text = "<Error>" + WebPartPageResource.GetString("FlagsArgumentOutOfRange") + "</Error>";
				}
				else
				{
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
					byte[] array = memoryStream.ToArray();
					byte[] array2 = memoryStream2.ToArray();
					try
					{
						if (num >= 1 && !SPWorkflowNoCodeSupport.DoWorkflowValidateWorkflowMarkup(array, array2, spweb))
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
					if (num >= 2 && !this.CreateSupportObjects(spweb, configBlob, xmlTextWriter))
					{
						text = "<Error>" + WebPartPageResource.GetString("NotAllSupportObjectsCreated") + "</Error>";
					}
					else
					{
						xmlTextWriter.WriteEndElement();
						xmlTextWriter.Flush();
						stringWriter.Flush();
						text = stringBuilder.ToString();
					}
				}
			}
			catch (SPWorkflowDisabledException)
			{
				text = "<DeclarativeWorkflowDisabled/>";
			}
			catch (Exception ex2)
			{
				throw this.HandleException(ex2);
			}
			return text;
		}

		// Token: 0x0601D058 RID: 118872 RVA: 0x009F0610 File Offset: 0x009EE810
		internal bool CreateSupportObjects(SPWeb web, string configBlob, XmlTextWriter outWriter)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(configBlob)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			Guid guid = Guid.Empty;
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/WorkflowConfig/Association/@TaskListID");
			if (xmlNode != null && xmlNode.Value.ToString().Length > 0)
			{
				try
				{
					guid = new Guid(xmlNode.Value);
				}
				catch (Exception)
				{
				}
			}
			string @string = WebPartPageResource.GetString("TaskDefaultListName");
			SPList splist = WebPartPagesWebService.DoubleEnsureTaskList(web, @string, @string, guid);
			guid = splist.ID;
			outWriter.WriteStartElement("TaskList");
			outWriter.WriteAttributeString("ID", guid.ToString("B").ToUpperInvariant());
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/WorkflowConfig/ContentTypes/ContentType");
			if (xmlNodeList.Count > 0)
			{
				splist.ContentTypesEnabled = true;
				splist.Update();
				IEnumerator enumerator = xmlNodeList.GetEnumerator();
				bool flag = enumerator.MoveNext();
				while (flag)
				{
					XmlElement xmlElement = enumerator.Current as XmlElement;
					if (xmlElement != null)
					{
						string attribute = xmlElement.GetAttribute("ContentTypeID");
						if (attribute != null && attribute.Length > 0)
						{
							WebPartPagesWebService.UpdateContentTypeXmlDocuments(splist, web, xmlElement);
						}
					}
					flag = enumerator.MoveNext();
				}
			}
			outWriter.WriteEndElement();
			return true;
		}

		// Token: 0x0601D059 RID: 118873 RVA: 0x009F0770 File Offset: 0x009EE970
		private static SPList DoubleEnsureTaskList(SPWeb web, string friendlyName, string taskListName, Guid taskListID)
		{
			SPList splist = SPWorkflowAssociation.EnsureTaskList(web, null, null, taskListID, false);
			if (splist != null)
			{
				return splist;
			}
			return SPWorkflowAssociation.EnsureTaskList(web, friendlyName, taskListName, Guid.Empty, true);
		}

		// Token: 0x0601D05A RID: 118874 RVA: 0x009F0864 File Offset: 0x009EEA64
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
			if (taskList != null)
			{
				taskList.CheckPermissions(SPBasePermissions.ManageLists);
			}
			string attribute = contentTypeNode.GetAttribute("ContentTypeID");
			SPContentTypeId id = new SPContentTypeId(attribute);
			SPContentType ctType = web.ContentTypes[id];
			if (ctType == null && taskList != null)
			{
				ctType = taskList.ContentTypes[id];
			}
			if (ctType != null)
			{
				return WebPartPagesWebService.UpdateContentTypeXmlDocumentsInternal(ctType, contentTypeNode, false);
			}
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
						bRet = WebPartPagesWebService.UpdateContentTypeXmlDocumentsInternal(ctType, contentTypeNode, true);
					}
				});
				return bRet;
			}
			return false;
		}

		// Token: 0x0601D05B RID: 118875 RVA: 0x009F0978 File Offset: 0x009EEB78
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
					flag = WebPartPagesWebService.UpdateContentTypeFormUrl(ctType, attribute);
				}
				XmlNode xmlNode = contentTypeNode.SelectSingleNode("WorkflowFormData");
				if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerXml))
				{
					flag2 = WebPartPagesWebService.UpdateContentTypeFormData(ctType, xmlNode.InnerXml);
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
					ctType.Update(true, false);
				}
			}
			return true;
		}

		// Token: 0x0601D05C RID: 118876 RVA: 0x009F0A5C File Offset: 0x009EEC5C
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
				if (!formUrl.StartsWith("/", StringComparison.Ordinal))
				{
					formUrl = SPUtility.WebRelativeUrlPrefix + formUrl;
				}
				else
				{
					formUrl = SPUtility.SiteRelativeUrlPrefix + formUrl.Substring(1);
				}
			}
			string text = string.Format(CultureInfo.InvariantCulture, "<WorkflowForm xmlns=\"{0}\">{1}</WorkflowForm>", new object[]
			{
				WebPartPagesWebService.s_strWorkflowFormUrlNamespaces,
				formUrl
			});
			if (ctType.XmlDocuments.Contains(WebPartPagesWebService.s_strWorkflowFormUrlNamespaces))
			{
				if (ctType.XmlDocuments[WebPartPagesWebService.s_strWorkflowFormUrlNamespaces] == text)
				{
					return false;
				}
				ctType.XmlDocuments.Delete(WebPartPagesWebService.s_strWorkflowFormUrlNamespaces);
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

		// Token: 0x0601D05D RID: 118877 RVA: 0x009F0B80 File Offset: 0x009EED80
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
			string text = string.Format(CultureInfo.InvariantCulture, "<WorkflowFormData xmlns=\"{0}\">{1}</WorkflowFormData>", new object[]
			{
				WebPartPagesWebService.s_strWorkflowFormDataNamespaces,
				formData
			});
			if (ctType.XmlDocuments.Contains(WebPartPagesWebService.s_strWorkflowFormDataNamespaces))
			{
				if (ctType.XmlDocuments[WebPartPagesWebService.s_strWorkflowFormDataNamespaces] == text)
				{
					return false;
				}
				ctType.XmlDocuments.Delete(WebPartPagesWebService.s_strWorkflowFormDataNamespaces);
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

		// Token: 0x0601D05E RID: 118878 RVA: 0x009F0C58 File Offset: 0x009EEE58
		[WebMethod]
		public string AssociateWorkflowMarkup(string configUrl, string configVersion)
		{
			this.EnsureUserIsAuthenticated();
			this.CheckPermissions();
			SPWeb spweb = this.CreateWeb();
			string text;
			try
			{
				SPWorkflowNoCodeSupport.EnsureDeclarativeWorkflowEnabled(spweb);
				SPFile spfile = new SPFile(spweb, configUrl);
				if (spfile == null)
				{
					text = "<Error>" + WebPartPageResource.GetString("FailedToOpenConfigFile") + "</Error>";
				}
				else
				{
					byte[] array = SPWorkflowNoCodeSupport.LoadWorkflowBytes(spfile, configVersion);
					if (array == null)
					{
						text = "<Error>" + WebPartPageResource.GetString("FailedToOpenConfigFile") + "</Error>";
					}
					else
					{
						MemoryStream memoryStream = new MemoryStream(array);
						XmlDocument xmlDocument;
						using (StreamReader streamReader = new StreamReader(memoryStream))
						{
							xmlDocument = new XmlDocument();
							XmlReader xmlReader = XmlReader.Create(streamReader);
							xmlDocument.Load(xmlReader);
						}
						XmlNode xmlNode = xmlDocument.SelectSingleNode("/WorkflowConfig/Template/@BaseID");
						if (xmlNode != null)
						{
							Guid guid = new Guid(xmlNode.Value);
							string text2 = SPWorkflowNoCodeSupport.WorkflowNameFromConfig(spweb, xmlDocument);
							if (string.IsNullOrEmpty(text2))
							{
								text = "<Error></Error>";
							}
							else
							{
								DateTime now = DateTime.Now;
								string text3 = SPWorkflowNoCodeSupport.ConfigNameEncoding(spfile, configVersion);
								SPWorkflowTemplate spworkflowTemplate = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(spweb, text2, xmlDocument, text3, now);
								if (spworkflowTemplate == null)
								{
									text = "<Error></Error>";
								}
								else
								{
									SPWorkflowManager.AddNoCodeTemplate(text3, spworkflowTemplate);
									if (!SPWorkflowNoCodeSupport.AssociateDeclarativeWorkflow(spweb, spworkflowTemplate, xmlDocument))
									{
										text = "<Error>" + WebPartPageResource.GetString("FailedToAssociateWorkflowMarkup") + "</Error>";
									}
									else
									{
										ULS.SendTraceTag(3213395U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "AssociateWorkflowMarkup succeeded {0} : {1}", new object[] { configUrl, configVersion });
										text = "<Success>" + guid.ToString() + "</Success>";
									}
								}
							}
						}
						else
						{
							text = "<Error>" + WebPartPageResource.GetString("ConfigFileLacksBaseTemplateId") + "</Error>";
						}
					}
				}
			}
			catch (SPWorkflowDisabledException)
			{
				ULS.SendTraceTag(3213396U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "AssociateWorkflowMarkup failed NotEnabled {0} : {1}", new object[] { configUrl, configVersion });
				text = "<DeclarativeWorkflowDisabled/>";
			}
			catch (SPWorkflowExtendedFieldException ex)
			{
				ULS.SendTraceTag(3213397U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "AssociateWorkflowMarkup failed ExtendedField {0} : {1} : {2}", new object[]
				{
					configUrl,
					configVersion,
					ex.ToString()
				});
				text = "<Error>" + SPHttpUtility.XmlValueEncode(ex.Message) + "</Error>";
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(3213398U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "AssociateWorkflowMarkup failed {0} : {1} : {2}", new object[]
				{
					configUrl,
					configVersion,
					ex2.ToString()
				});
				throw this.HandleException(ex2);
			}
			return text;
		}

		// Token: 0x0601D05F RID: 118879 RVA: 0x009F0F4C File Offset: 0x009EF14C
		[WebMethod]
		public string RemoveWorkflowAssociation(string configUrl, string configVersion)
		{
			this.EnsureUserIsAuthenticated();
			this.CheckPermissions();
			SPWeb spweb = this.CreateWeb();
			string text;
			try
			{
				SPWorkflowNoCodeSupport.EnsureDeclarativeWorkflowEnabled(spweb);
				SPFile spfile = new SPFile(spweb, configUrl);
				if (spfile == null)
				{
					text = "<Error>" + WebPartPageResource.GetString("FailedToOpenConfigFile") + "</Error>";
				}
				else
				{
					byte[] array = SPWorkflowNoCodeSupport.LoadWorkflowBytes(spfile, configVersion);
					if (array == null)
					{
						text = "<Error>" + WebPartPageResource.GetString("FailedToOpenConfigFile") + "</Error>";
					}
					else
					{
						MemoryStream memoryStream = new MemoryStream(array);
						XmlDocument xmlDocument;
						using (StreamReader streamReader = new StreamReader(memoryStream))
						{
							xmlDocument = new XmlDocument();
							XmlReader xmlReader = XmlReader.Create(streamReader);
							xmlDocument.Load(xmlReader);
						}
						Guid empty = Guid.Empty;
						XmlNode xmlNode = xmlDocument.SelectSingleNode("/WorkflowConfig/Template/@BaseID");
						if (xmlNode != null)
						{
							empty = new Guid(xmlNode.Value);
						}
						if (empty == Guid.Empty)
						{
							text = "0";
						}
						else
						{
							Guid empty2 = Guid.Empty;
							SPList splist = null;
							SPWorkflowAssociationCollection spworkflowAssociationCollection = null;
							xmlNode = xmlDocument.SelectSingleNode("/WorkflowConfig/Association/@ListID");
							if (xmlNode != null)
							{
								empty2 = new Guid(xmlNode.Value);
							}
							if (empty2 != Guid.Empty)
							{
								splist = spweb.Lists[empty2];
								spworkflowAssociationCollection = splist.WorkflowAssociations;
							}
							else
							{
								spworkflowAssociationCollection = spweb.WorkflowAssociations;
							}
							int num = 0;
							ArrayList arrayList = new ArrayList();
							foreach (object obj in spworkflowAssociationCollection)
							{
								SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
								if (spworkflowAssociation.BaseId == empty)
								{
									arrayList.Add(spworkflowAssociation);
								}
							}
							if (arrayList.Count > 0)
							{
								for (int i = 0; i < arrayList.Count - 1; i++)
								{
									SPWorkflowAssociation spworkflowAssociation2 = (SPWorkflowAssociation)arrayList[i];
									num++;
									ULS.SendTraceTag(4264602U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "WebPartPagesWebService:RemoveWorkflowAssociation-- Removing workflow association with id {0} from list {1} on site {2}", new object[] { spworkflowAssociation2.Id, empty2, spweb.ID });
									spworkflowAssociationCollection.Remove(spworkflowAssociation2.Id);
								}
								num++;
								if (splist != null)
								{
									ULS.SendTraceTag(4264603U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "WebPartPagesWebService:RemoveWorkflowAssociation-- Removing workflow association with id {0} from list {1} on site {2}", new object[]
									{
										((SPWorkflowAssociation)arrayList[arrayList.Count - 1]).Id,
										empty2,
										spweb.ID
									});
									splist.WorkflowAssociations.Remove(((SPWorkflowAssociation)arrayList[arrayList.Count - 1]).Id);
								}
								else
								{
									ULS.SendTraceTag(4264604U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "WebPartPagesWebService:RemoveWorkflowAssociation-- Removing workflow association with id {0} from site {1}", new object[]
									{
										((SPWorkflowAssociation)arrayList[arrayList.Count - 1]).Id,
										spweb.ID
									});
									spweb.WorkflowAssociations.Remove(((SPWorkflowAssociation)arrayList[arrayList.Count - 1]).Id);
								}
							}
							text = num.ToString(CultureInfo.InvariantCulture);
						}
					}
				}
			}
			catch (SPWorkflowDisabledException)
			{
				text = "<DeclarativeWorkflowDisabled/>";
			}
			catch (Exception ex)
			{
				throw this.HandleException(ex);
			}
			return text;
		}

		// Token: 0x0601D060 RID: 118880 RVA: 0x009F1324 File Offset: 0x009EF524
		[WebMethod]
		public string ConvertWebPartFormat(string inputFormat, FormatConversionOption formatConversionOption)
		{
			IServerDocumentDesigner serverDocumentDesigner = null;
			string text3;
			try
			{
				WebPartImporter webPartImporter = null;
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = null;
				string text = null;
				string text2 = null;
				List<RegisterDirectiveData> list = null;
				this.EnsureUserIsAuthenticated();
				SPWeb spweb = this.CreateWeb();
				Uri uri = new Uri(spweb.Url);
				if (SPContext.Current != null)
				{
					SPContext.Current.SetDesignTimeContext(spweb, null);
				}
				Utility.SetThreadCulture(spweb);
				spweb.Request.ReadPagesRightsCheck(spweb.Url);
				ULS.SendTraceTag(943285868U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "Usage: Security - Web Services: ConvertWebPartFormat" });
				SPWebPartManager spwebPartManager = new SPWebPartManager();
				MarkupOption markupOption;
				if (formatConversionOption == FormatConversionOption.ConvertToWebPartExportFormat)
				{
					markupOption = MarkupOption.None;
				}
				else
				{
					markupOption = MarkupOption.PropertiesOnly;
				}
				MarkupProperties partPreviewAndPropertiesFromMarkup = ToolPane.GetPartPreviewAndPropertiesFromMarkup(uri, inputFormat, true, spwebPartManager, spweb, markupOption, true, true, ref webPart, ref text, ref text2, ref webPartImporter, ref list, ref serverDocumentDesigner, true);
				if (!string.IsNullOrEmpty(partPreviewAndPropertiesFromMarkup.Error))
				{
					throw new WebPartPageUserException(partPreviewAndPropertiesFromMarkup.Error);
				}
				if (formatConversionOption == FormatConversionOption.ConvertToWebPartExportFormat)
				{
					if (webPart == null)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotDeserialized"));
					}
					string webPartXml = spwebPartManager.GetWebPartXml(webPart, true, false, true);
					if (serverDocumentDesigner != null)
					{
						serverDocumentDesigner.Destroy();
						serverDocumentDesigner = null;
					}
					text3 = webPartXml;
				}
				else
				{
					if (webPart == null || string.IsNullOrEmpty(partPreviewAndPropertiesFromMarkup.Properties))
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotDeserialized"));
					}
					string text4;
					if (SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Designer) == EffectiveWebPartType.AspNet)
					{
						text4 = partPreviewAndPropertiesFromMarkup.Properties;
					}
					else
					{
						text4 = inputFormat;
					}
					if (serverDocumentDesigner != null)
					{
						serverDocumentDesigner.Destroy();
						serverDocumentDesigner = null;
					}
					text3 = text4;
				}
			}
			catch (Exception ex)
			{
				throw this.HandleException(ex);
			}
			finally
			{
				if (serverDocumentDesigner != null)
				{
					serverDocumentDesigner.Destroy();
					serverDocumentDesigner = null;
				}
			}
			return text3;
		}

		// Token: 0x0601D061 RID: 118881 RVA: 0x009F14E0 File Offset: 0x009EF6E0
		[WebMethod]
		public string GetAssemblyMetaData(string assemblyName, string baseTypes)
		{
			this.EnsureUserIsAuthenticated();
			SPWeb spweb = this.CreateWeb();
			if (WebPartPagesWebService.wssAssemblyReference == null)
			{
				WebPartPagesWebService.wssAssemblyReference = typeof(WebPartPagesWebService).Assembly.FullName;
			}
			if (spweb.DoesUserHavePermissions(SPBasePermissions.ManageLists))
			{
				try
				{
					if (!string.IsNullOrEmpty(WebPartPagesWebService.wssAssemblyData) && string.Compare(assemblyName, WebPartPagesWebService.wssAssemblyReference, true, CultureInfo.InvariantCulture) == 0 && string.Compare(baseTypes, WebPartPagesWebService.wssBaseType, true, CultureInfo.InvariantCulture) == 0)
					{
						return WebPartPagesWebService.wssAssemblyData;
					}
					if (string.IsNullOrEmpty(assemblyName) || string.IsNullOrEmpty(baseTypes))
					{
						throw new ArgumentException();
					}
					Assembly assembly = Assembly.Load(assemblyName);
					string assemblyMetadata = ReflectionSerializer.GetAssemblyMetadata(assembly, baseTypes, new MwdSafeTypeProvider(spweb));
					if (string.IsNullOrEmpty(WebPartPagesWebService.wssAssemblyData) && !string.IsNullOrEmpty(assemblyMetadata) && string.Compare(assemblyName, WebPartPagesWebService.wssAssemblyReference, true, CultureInfo.InvariantCulture) == 0)
					{
						using (SPInitializeOnceLock.AcquireWriterLock())
						{
							WebPartPagesWebService.wssBaseType = baseTypes;
							WebPartPagesWebService.wssAssemblyData = assemblyMetadata;
						}
					}
					return assemblyMetadata;
				}
				catch (Exception ex)
				{
					throw this.HandleException(ex);
				}
			}
			throw SoapServerException.MakeSoapException(null, WebPartPagesWebService.WebPartPagesWebServicePermissionDenied);
		}

		// Token: 0x0601D062 RID: 118882 RVA: 0x009F1718 File Offset: 0x009EF918
		[WebMethod]
		public string GetBindingResourceData(string ResourceName)
		{
			this.EnsureUserIsAuthenticated();
			SPWeb spweb = this.CreateWeb();
			if (spweb.DoesUserHavePermissions(SPBasePermissions.ManageLists))
			{
				try
				{
					string data = null;
					CultureInfo cultureUI = Thread.CurrentThread.CurrentUICulture;
					string path = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.{1}.ResX", new object[] { ResourceName, cultureUI.Name }));
					SecurityContext.RunAsProcess(delegate
					{
						if (!File.Exists(path))
						{
							cultureUI = cultureUI.Parent;
							path = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.{1}.ResX", new object[] { ResourceName, cultureUI.Name }));
							if (!File.Exists(path))
							{
								path = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.ResX", new object[] { ResourceName }));
							}
						}
						if (File.Exists(path))
						{
							FileStream fileStream = File.Open(path, FileMode.Open, FileAccess.Read);
							StreamReader streamReader = new StreamReader(fileStream);
							data = streamReader.ReadToEnd();
							streamReader.Close();
						}
					});
					return data;
				}
				catch (Exception ex)
				{
					throw this.HandleException(ex);
				}
			}
			throw SoapServerException.MakeSoapException(null, WebPartPagesWebService.WebPartPagesWebServicePermissionDenied);
		}

		// Token: 0x0601D063 RID: 118883 RVA: 0x009F1800 File Offset: 0x009EFA00
		[WebMethod]
		public string ExecuteProxyUpdates(string updateData)
		{
			this.EnsureUserIsAuthenticated();
			SPWeb spweb = this.CreateWeb();
			if (spweb.DoesUserHavePermissions(SPBasePermissions.ManageLists))
			{
				try
				{
					if (string.IsNullOrEmpty(updateData))
					{
						throw new ArgumentException();
					}
					ServerWebApplication serverWebApplication = new ServerWebApplication(spweb);
					if (SPContext.Current != null)
					{
						SPContext.Current.SetDesignTimeContext(spweb, null, true);
					}
					StringBuilder stringBuilder = new StringBuilder();
					string text = null;
					using (StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
					{
						bool flag = !SPFarm.CheckFlag(ServerDebugFlags.DisableServerSideIncludes);
						string text2 = SPHttpUtility.HtmlDecode(updateData);
						string text3 = SPHttpUtility.HtmlDecode(text2);
						if (string.Compare(text2, text3, StringComparison.OrdinalIgnoreCase) != 0)
						{
							throw new FormatException("Data contained multiple levels of encoding");
						}
						EditingPageParser.VerifyControlOnSafeList(text2, null, spweb, flag, true);
						ProxyUpdateExecutor.Execute(updateData, stringWriter, serverWebApplication);
						text = stringWriter.ToString();
					}
					if (SPContext.Current != null)
					{
						SPContext.Current.UnSetDesignTimeContext();
					}
					return text;
				}
				catch (Exception ex)
				{
					throw this.HandleException(ex);
				}
			}
			throw SoapServerException.MakeSoapException(null, WebPartPagesWebService.WebPartPagesWebServicePermissionDenied);
		}

		// Token: 0x0601D064 RID: 118884 RVA: 0x009F1918 File Offset: 0x009EFB18
		[WebMethod]
		public Guid AddWebPartToZone(string pageUrl, string webPartXml, Storage storage, string zoneId, int zoneIndex)
		{
			Guid guid2;
			try
			{
				this.EnsureUserIsAuthenticated();
				ULS.SendTraceTag(943285869U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "Usage: Security - Web Services: AddWebPart" });
				SPWeb spweb = this.CreateWeb();
				Uri fullWebPartPageUrl = this.GetFullWebPartPageUrl(spweb, pageUrl, true);
				if (Storage.Personal != storage && Storage.Shared != storage)
				{
					throw new ArgumentException(WebPartPageResource.GetString("InvalidStorage"));
				}
				Guid guid;
				using (SPLimitedWebPartManager limitedWebPartManagerInternal = spweb.GetLimitedWebPartManagerInternal(fullWebPartPageUrl, (storage == Storage.Shared) ? PageView.Shared : PageView.Personal, true, false))
				{
					SPWeb web = limitedWebPartManagerInternal.Web;
					global::System.Web.UI.WebControls.WebParts.WebPart importedWebPart;
					using (StringReader stringReader = new StringReader(webPartXml))
					{
						XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						WebPartImporter webPartImporter = WebPartImporter.Import(limitedWebPartManagerInternal.WebPartManager, xmlTextReader, true, fullWebPartPageUrl, web);
						importedWebPart = webPartImporter.ImportedWebPart;
					}
					if (string.IsNullOrEmpty(zoneId))
					{
						guid = limitedWebPartManagerInternal.AddWebPartInternal(importedWebPart, false);
					}
					else
					{
						guid = limitedWebPartManagerInternal.AddWebPartInternal(importedWebPart, zoneId, zoneIndex, false);
					}
				}
				guid2 = guid;
			}
			catch (Exception ex)
			{
				throw WebPartPageSoapServerException.HandleException(ex);
			}
			return guid2;
		}

		// Token: 0x0601D065 RID: 118885 RVA: 0x009F1A44 File Offset: 0x009EFC44
		[WebMethod]
		public Guid AddWebPart(string pageUrl, string webPartXml, Storage storage)
		{
			return this.AddWebPartToZone(pageUrl, webPartXml, storage, null, 0);
		}

		// Token: 0x0601D066 RID: 118886 RVA: 0x009F1A54 File Offset: 0x009EFC54
		internal static string UTF8EncodedFileName(string title)
		{
			return SPHttpUtility.UrlEncodeFilenameForHttpHeader(title);
		}

		// Token: 0x0601D067 RID: 118887 RVA: 0x009F1A88 File Offset: 0x009EFC88
		internal string GetAppropriateWebPartFilename(global::System.Web.UI.WebControls.WebParts.WebPart webPart)
		{
			string text = webPart.Title;
			if (text.Length == 0)
			{
				text = WebPartPageResource.GetString("DefaultExportTitle");
			}
			char[] array = new char[]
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

		// Token: 0x0601D068 RID: 118888 RVA: 0x009F1B24 File Offset: 0x009EFD24
		internal string GetWebPartAndTitle(string pageurl, string storageKey, Storage storage, out string filename, bool fulldwp, Page exportPage, SPBehaviorInternal behavior)
		{
			return this.GetWebPartAndTitle(pageurl, new Guid(storageKey), storage, out filename, fulldwp, true, exportPage, behavior);
		}

		// Token: 0x0601D069 RID: 118889 RVA: 0x009F1B48 File Offset: 0x009EFD48
		internal string GetWebPartAndTitle(string pageurl, Guid storageKey, Storage storage, out string filename, bool fulldwp, bool shouldUTF8Encode, Page exportPage, SPBehaviorInternal behavior)
		{
			Uri uri = new Uri(pageurl);
			string text = null;
			filename = null;
			PageView pageView;
			switch (storage)
			{
			default:
				pageView = SPWeb.PageViewFromUri(uri, null);
				break;
			case Storage.Personal:
				pageView = PageView.Personal;
				break;
			case Storage.Shared:
				pageView = PageView.Shared;
				break;
			}
			SPWeb spweb = this.CreateWeb();
			using (SPLimitedWebPartManager limitedWebPartManagerInternal = spweb.GetLimitedWebPartManagerInternal(uri, pageView, false, true))
			{
				SPWebPartManager webPartManager = limitedWebPartManagerInternal.WebPartManager;
				SPWeb web = webPartManager.Web;
				if ((storage == Storage.Shared && !webPartManager.CustomizationMode) || (storage == Storage.Personal && !webPartManager.PersonalizationMode))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("AccessDenied"));
				}
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = webPartManager.ThrowIfInvalidStorageKey(storageKey);
				EffectiveWebPartType effectiveWebPartType = SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Export);
				if (EffectiveWebPartType.AspNet == effectiveWebPartType && behavior == SPBehaviorInternal.Version2)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("CallGetWebPart2Instead"));
				}
				if (fulldwp)
				{
					text = webPartManager.GetWebPartXml(webPart, shouldUTF8Encode);
				}
				else if (EffectiveWebPartType.SharePoint == effectiveWebPartType)
				{
					Microsoft.SharePoint.WebPartPages.WebPart webPart2 = webPart as Microsoft.SharePoint.WebPartPages.WebPart;
					text = (shouldUTF8Encode ? webPart2.WriteXmlAsUtf8(true) : webPart2.WriteXml(true));
				}
				filename = this.GetAppropriateWebPartFilename(webPart);
			}
			return text;
		}

		// Token: 0x0601D06A RID: 118890 RVA: 0x009F1C6C File Offset: 0x009EFE6C
		[Obsolete("Use GetWebPart2 instead.")]
		[WebMethod]
		public string GetWebPart(string pageurl, Guid storageKey, Storage storage)
		{
			return this.GetWebPartCore(pageurl, storageKey, storage, SPBehaviorInternal.Version2);
		}

		// Token: 0x0601D06B RID: 118891 RVA: 0x009F1C78 File Offset: 0x009EFE78
		[WebMethod]
		public string GetWebPart2(string pageurl, Guid storageKey, Storage storage, SPWebServiceBehavior behavior)
		{
			return this.GetWebPartCore(pageurl, storageKey, storage, SPBehaviorInternal.Version3);
		}

		// Token: 0x0601D06C RID: 118892 RVA: 0x009F1C84 File Offset: 0x009EFE84
		private string GetWebPartCore(string pageurl, Guid storageKey, Storage storage, SPBehaviorInternal behavior)
		{
			string text2;
			try
			{
				SPWeb spweb = this.CreateWeb();
				string text = null;
				string webPartAndTitle = this.GetWebPartAndTitle(this.GetFullWebPartPageUrl(spweb, pageurl, true).ToString(), storageKey, storage, out text, true, false, null, behavior);
				text2 = webPartAndTitle;
			}
			catch (Exception ex)
			{
				throw WebPartPageSoapServerException.HandleException(ex);
			}
			return text2;
		}

		// Token: 0x0601D06D RID: 118893 RVA: 0x009F1CD8 File Offset: 0x009EFED8
		[WebMethod]
		public SoapXml.SoapXmlElement GetCustomControlList()
		{
			this.EnsureUserIsAuthenticated();
			SPWeb spweb = this.CreateWeb();
			if (spweb.DoesUserHavePermissions(SPBasePermissions.ManageLists))
			{
				try
				{
					string customControlList = spweb.SafeControls.GetCustomControlList();
					return SoapXml.String2SoapXmlElement(customControlList);
				}
				catch (Exception ex)
				{
					throw this.HandleException(ex);
				}
			}
			throw SoapServerException.MakeSoapException(null, WebPartPagesWebService.WebPartPagesWebServicePermissionDenied);
		}

		// Token: 0x0601D06E RID: 118894 RVA: 0x009F1D3C File Offset: 0x009EFF3C
		[WebMethod]
		public SoapXml.SoapXmlElement GetSafeAssemblyInfo()
		{
			this.EnsureUserIsAuthenticated();
			SPWeb spweb = this.CreateWeb();
			if (spweb.DoesUserHavePermissions(SPBasePermissions.ManageLists))
			{
				try
				{
					string safeAssemblyInfo = spweb.SafeControls.GetSafeAssemblyInfo();
					return SoapXml.String2SoapXmlElement(safeAssemblyInfo);
				}
				catch (Exception ex)
				{
					throw this.HandleException(ex);
				}
			}
			throw SoapServerException.MakeSoapException(null, WebPartPagesWebService.WebPartPagesWebServicePermissionDenied);
		}

		// Token: 0x0601D06F RID: 118895 RVA: 0x009F1DA0 File Offset: 0x009EFFA0
		[WebMethod]
		[Obsolete("Use GetWebPartProperties2 instead.")]
		public SoapXml.SoapXmlElement GetWebPartProperties(string pageUrl, Storage storage)
		{
			return this.GetWebPartPropertiesCore(pageUrl, storage, SPBehaviorInternal.Version2);
		}

		// Token: 0x0601D070 RID: 118896 RVA: 0x009F1DAB File Offset: 0x009EFFAB
		[WebMethod]
		public SoapXml.SoapXmlElement GetWebPartProperties2(string pageUrl, Storage storage, SPWebServiceBehavior behavior)
		{
			return this.GetWebPartPropertiesCore(pageUrl, storage, SPBehaviorInternal.Version3);
		}

		// Token: 0x0601D071 RID: 118897 RVA: 0x009F1DB8 File Offset: 0x009EFFB8
		private SoapXml.SoapXmlElement GetWebPartPropertiesCore(string pageUrl, Storage storage, SPBehaviorInternal behavior)
		{
			SoapXml.SoapXmlElement soapXmlElement;
			try
			{
				this.EnsureUserIsAuthenticated();
				ULS.SendTraceTag(943285873U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "Usage: Security - Web Services: GetWebPartsProperties" });
				StringBuilder stringBuilder = new StringBuilder();
				StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
				XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
				xmlTextWriter.WriteStartElement("WebParts");
				try
				{
					SPWeb spweb = this.CreateWeb();
					string webRelativeWebPartPageUrl = this.GetWebRelativeWebPartPageUrl(spweb, pageUrl, true);
					Uri uri = new Uri(spweb.Url + "/" + webRelativeWebPartPageUrl);
					using (SPLimitedWebPartManager limitedWebPartManagerInternal = spweb.GetLimitedWebPartManagerInternal(uri, (storage == Storage.Shared) ? PageView.Shared : PageView.Personal, false, true))
					{
						SPWeb web = limitedWebPartManagerInternal.Web;
						string text;
						string text2;
						web.GetFileAndFpMetaInfoAsString(webRelativeWebPartPageUrl, out text, out text2);
						EditingPageParser editingPageParser = new EditingPageParser(uri, text, web, limitedWebPartManagerInternal, behavior);
						ArrayList allWebParts = editingPageParser.GetAllWebParts();
						foreach (object obj in allWebParts)
						{
							global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
							if (SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Export) == EffectiveWebPartType.AspNet && behavior == SPBehaviorInternal.Version2)
							{
								throw new WebPartPageUserException(WebPartPageResource.GetString("CallGetWebPartProperties2Instead"));
							}
							using (StringReader stringReader = new StringReader(limitedWebPartManagerInternal.WebPartManager.GetWebPartXml(webPart, false, true, false)))
							{
								XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlTextReader.MoveToContent();
								xmlTextWriter.WriteStartElement("WebPart");
								xmlTextWriter.WriteAttributes(xmlTextReader, false);
								Guid guid = Guid.Empty;
								try
								{
									guid = ((webPart is Microsoft.SharePoint.WebPartPages.WebPart) ? ((Microsoft.SharePoint.WebPartPages.WebPart)webPart).StorageKey : limitedWebPartManagerInternal.GetStorageKey(webPart));
								}
								catch
								{
								}
								xmlTextWriter.WriteAttributeString("ID", guid.ToString());
								xmlTextReader.Read();
								while (!xmlTextReader.EOF)
								{
									xmlTextWriter.WriteNode(xmlTextReader, false);
								}
							}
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
				string text3 = stringBuilder.ToString();
				soapXmlElement = SoapXml.String2SoapXmlElement(text3);
			}
			catch (Exception ex2)
			{
				throw this.HandleException(ex2);
			}
			return soapXmlElement;
		}

		// Token: 0x0601D072 RID: 118898 RVA: 0x009F20A0 File Offset: 0x009F02A0
		[WebMethod]
		[Obsolete("Use SaveWebPart2 instead.")]
		public void SaveWebPart(string pageUrl, Guid storageKey, string webPartXml, Storage storage)
		{
			this.SaveWebPartCore(pageUrl, storageKey, webPartXml, storage, false);
		}

		// Token: 0x0601D073 RID: 118899 RVA: 0x009F20AE File Offset: 0x009F02AE
		[WebMethod]
		public void SaveWebPart2(string pageUrl, Guid storageKey, string webPartXml, Storage storage, bool allowTypeChange)
		{
			this.SaveWebPartCore(pageUrl, storageKey, webPartXml, storage, allowTypeChange);
		}

		// Token: 0x0601D074 RID: 118900 RVA: 0x009F20C0 File Offset: 0x009F02C0
		private void SaveWebPartCore(string pageUrl, Guid storageKey, string webPartXml, Storage storage, bool allowTypeChange)
		{
			try
			{
				this.EnsureUserIsAuthenticated();
				ULS.SendTraceTag(943285876U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "Usage: Security - Web Services: SaveWebPart" });
				PageView pageView;
				switch (storage)
				{
				default:
					pageView = PageView.Default;
					break;
				case Storage.Personal:
					pageView = PageView.Personal;
					break;
				case Storage.Shared:
					pageView = PageView.Shared;
					break;
				}
				SPWeb spweb = this.CreateWeb();
				Uri fullWebPartPageUrl = this.GetFullWebPartPageUrl(spweb, pageUrl, true);
				using (SPLimitedWebPartManager limitedWebPartManagerInternal = spweb.GetLimitedWebPartManagerInternal(fullWebPartPageUrl, pageView, false, true))
				{
					SPWeb web = limitedWebPartManagerInternal.Web;
					SPWebPartManager webPartManager = limitedWebPartManagerInternal.WebPartManager;
					global::System.Web.UI.WebControls.WebParts.WebPart webPart = webPartManager.ThrowIfInvalidStorageKey(storageKey);
					global::System.Web.UI.WebControls.WebParts.WebPart importedWebPart;
					using (StringReader stringReader = new StringReader(webPartXml))
					{
						WebPartImporter webPartImporter = WebPartImporter.Import(webPartManager, new XmlTextReader(stringReader)
						{
							DtdProcessing = DtdProcessing.Prohibit
						}, true, fullWebPartPageUrl, web);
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
					this.GetServerRelativeWebPartPageUrl(web, fullWebPartPageUrl.ToString(), false);
					SPWebPartManager.TransferNonMarkupProperties(webPartManager, webPart, webPartManager, importedWebPart);
					SPLayoutProperties splayoutProperties = new SPLayoutProperties(webPartManager, importedWebPart);
					webPartManager.WPSavePropertiesInternal(splayoutProperties);
				}
			}
			catch (Exception ex)
			{
				throw WebPartPageSoapServerException.HandleException(ex);
			}
		}

		// Token: 0x0601D075 RID: 118901 RVA: 0x009F2338 File Offset: 0x009F0538
		[WebMethod]
		public void DeleteWebPart(string pageUrl, Guid storageKey, Storage storage)
		{
			try
			{
				this.EnsureUserIsAuthenticated();
				ULS.SendTraceTag(943285877U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "Usage: Security - Web Services: DeleteWebPart" });
				PageView pageView;
				switch (storage)
				{
				default:
					pageView = PageView.Default;
					break;
				case Storage.Personal:
					pageView = PageView.Personal;
					break;
				case Storage.Shared:
					pageView = PageView.Shared;
					break;
				}
				SPWeb spweb = this.CreateWeb();
				Uri fullWebPartPageUrl = this.GetFullWebPartPageUrl(spweb, pageUrl, true);
				using (SPLimitedWebPartManager limitedWebPartManagerInternal = spweb.GetLimitedWebPartManagerInternal(fullWebPartPageUrl, pageView, true, false))
				{
					global::System.Web.UI.WebControls.WebParts.WebPart webPart = limitedWebPartManagerInternal.WebPartManager.ThrowIfInvalidStorageKey(storageKey);
					limitedWebPartManagerInternal.DeleteWebPart(webPart);
				}
			}
			catch (Exception ex)
			{
				throw WebPartPageSoapServerException.HandleException(ex);
			}
		}

		// Token: 0x0601D076 RID: 118902 RVA: 0x009F23FC File Offset: 0x009F05FC
		[WebMethod]
		public string GetWebPartPageConnectionInfo(string sourcePageUrl, string sourcePageContents, string providerPartID, string lcid)
		{
			IServerDocumentDesigner serverDocumentDesigner = null;
			string text2;
			try
			{
				this.EnsureUserIsAuthenticated();
				SPWeb spweb = this.CreateWeb();
				spweb.Request.ReadPagesRightsCheck(spweb.Url);
				Uri uri = null;
				string text = null;
				if (!string.IsNullOrEmpty(sourcePageUrl))
				{
					string webRelativeWebPartPageUrl = this.GetWebRelativeWebPartPageUrl(spweb, sourcePageUrl, true);
					uri = new Uri(spweb.Url + "/" + webRelativeWebPartPageUrl);
				}
				using (SPLimitedWebPartManager limitedWebPartManagerInternal = spweb.GetLimitedWebPartManagerInternal(uri, PageView.Shared, false, false))
				{
					SPWebPartManager spwebPartManager;
					ArrayList wplistForConnections = this.GetWPListForConnections(sourcePageUrl, sourcePageContents, spweb, limitedWebPartManagerInternal, out spwebPartManager, out serverDocumentDesigner);
					this.SetThreadCulture(lcid);
					if (providerPartID == null || providerPartID.Length == 0)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("GetWebPartInvalidGuid"));
					}
					global::System.Web.UI.WebControls.WebParts.WebPart webPart = ConnectionRuntime.FindWebPartByEitherID(wplistForConnections, providerPartID);
					text = this.HandleConnections(spwebPartManager, wplistForConnections, webPart, false, providerPartID, lcid);
				}
				text2 = text;
			}
			catch (Exception ex)
			{
				throw this.HandleConnectionException(ex);
			}
			finally
			{
				if (serverDocumentDesigner != null)
				{
					serverDocumentDesigner.Destroy();
				}
			}
			return text2;
		}

		// Token: 0x0601D077 RID: 118903 RVA: 0x009F2510 File Offset: 0x009F0710
		[WebMethod]
		public string GetWebPartCrossPageCompatibility(string sourcePageUrl, string sourcePageContents, string targetPageUrl, string targetPageContents, string providerPartID, string lcid)
		{
			IServerDocumentDesigner serverDocumentDesigner = null;
			IServerDocumentDesigner serverDocumentDesigner2 = null;
			string text2;
			try
			{
				this.EnsureUserIsAuthenticated();
				SPWeb spweb = this.CreateWeb();
				spweb.Request.ReadPagesRightsCheck(spweb.Url);
				SPWebPartManager spwebPartManager = null;
				SPWebPartManager spwebPartManager2 = null;
				Uri uri = null;
				string text = null;
				if (sourcePageUrl == targetPageUrl && sourcePageContents != null && sourcePageContents.Length == 0 && targetPageContents != null && targetPageContents.Length == 0)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("CommunicationCrossPageSameSourceTarget"));
				}
				if (!string.IsNullOrEmpty(sourcePageUrl))
				{
					string webRelativeWebPartPageUrl = this.GetWebRelativeWebPartPageUrl(spweb, sourcePageUrl, true);
					uri = new Uri(spweb.Url + "/" + webRelativeWebPartPageUrl);
				}
				using (SPLimitedWebPartManager limitedWebPartManagerInternal = spweb.GetLimitedWebPartManagerInternal(uri, PageView.Shared, false, false))
				{
					ArrayList wplistForConnections = this.GetWPListForConnections(sourcePageUrl, sourcePageContents, spweb, limitedWebPartManagerInternal, out spwebPartManager, out serverDocumentDesigner);
					if (!string.IsNullOrEmpty(targetPageUrl))
					{
						string webRelativeWebPartPageUrl2 = this.GetWebRelativeWebPartPageUrl(spweb, targetPageUrl, true);
						uri = new Uri(spweb.Url + "/" + webRelativeWebPartPageUrl2);
					}
					using (SPLimitedWebPartManager limitedWebPartManagerInternal2 = spweb.GetLimitedWebPartManagerInternal(uri, PageView.Shared, false, false))
					{
						ArrayList wplistForConnections2 = this.GetWPListForConnections(targetPageUrl, targetPageContents, spweb, limitedWebPartManagerInternal2, out spwebPartManager2, out serverDocumentDesigner2);
						this.SetThreadCulture(lcid);
						if (providerPartID == null || providerPartID.Length == 0)
						{
							throw new WebPartPageUserException(WebPartPageResource.GetString("GetWebPartInvalidGuid"));
						}
						global::System.Web.UI.WebControls.WebParts.WebPart webPart = ConnectionRuntime.FindWebPartByEitherID(wplistForConnections, providerPartID);
						wplistForConnections2.Add(webPart);
						text = this.HandleConnections(spwebPartManager2, wplistForConnections2, webPart, true, providerPartID, lcid);
					}
				}
				text2 = text;
			}
			catch (Exception ex)
			{
				throw this.HandleConnectionException(ex);
			}
			finally
			{
				if (serverDocumentDesigner != null)
				{
					serverDocumentDesigner.Destroy();
				}
				if (serverDocumentDesigner2 != null)
				{
					serverDocumentDesigner2.Destroy();
				}
			}
			return text2;
		}

		// Token: 0x0601D078 RID: 118904 RVA: 0x009F270C File Offset: 0x009F090C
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
					string webRelativeWebPartPageUrl = this.GetWebRelativeWebPartPageUrl(web, pageUrl, true);
					Uri uri = new Uri(web.Url + "/" + webRelativeWebPartPageUrl);
					string text;
					string text2;
					web.GetFileAndFpMetaInfoAsString(webRelativeWebPartPageUrl, out text, out text2);
					if (limitedManager != null)
					{
						EditingPageParser editingPageParser = new EditingPageParser(uri, text, limitedManager.Web, limitedManager, SPBehaviorInternal.Version3);
						arrayList = editingPageParser.GetAllWebParts();
						manager = limitedManager.WebPartManager;
						parsingDocumentDesigner = editingPageParser.ParsingDocumentDesigner;
					}
				}
			}
			else
			{
				Uri uri2 = new Uri(web.Url);
				ConnectionsPageParser connectionsPageParser = new ConnectionsPageParser(uri2, pageContents, web);
				connectionsPageParser.Parse();
				parsingDocumentDesigner = connectionsPageParser.ParsingDocumentDesigner;
				arrayList = connectionsPageParser.WebParts;
				if (limitedManager != null && arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
						if (webPart is IListWebPart)
						{
							IListWebPart listWebPart = (IListWebPart)webPart;
							Guid listId = listWebPart.ListId;
							if (listWebPart.ListId.Equals(Guid.Empty))
							{
								global::System.Web.UI.WebControls.WebParts.WebPart webPart2 = limitedManager.WebParts[webPart.ID];
								if (webPart2 != null && webPart2 is IListWebPart)
								{
									IListWebPart listWebPart2 = (IListWebPart)webPart2;
									listWebPart.ListId = listWebPart2.ListId;
								}
							}
						}
					}
				}
				manager = connectionsPageParser.SPWebPartManager;
				if (manager == null)
				{
					manager = new SPWebPartManager();
				}
				foreach (object obj2 in connectionsPageParser.SPProxyWebPartManagers)
				{
					SPProxyWebPartManager spproxyWebPartManager = (SPProxyWebPartManager)obj2;
					foreach (object obj3 in spproxyWebPartManager.SPWebPartConnections)
					{
						SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj3;
						manager.SPWebPartConnections.Add(spwebPartConnection);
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

		// Token: 0x0601D079 RID: 118905 RVA: 0x009F2988 File Offset: 0x009F0B88
		private SPWeb CreateWeb()
		{
			if (this._spweb == null)
			{
				this._spweb = SPControl.GetContextWeb(base.Context);
			}
			return this._spweb;
		}

		// Token: 0x0601D07A RID: 118906 RVA: 0x009F29A9 File Offset: 0x009F0BA9
		private string GetWebRelativeWebPartPageUrl(SPWeb web, string pageUrl, bool includeQueryString)
		{
			return this.GetWebRelativeWebPartPageUrl(web, pageUrl, includeQueryString, false);
		}

		// Token: 0x0601D07B RID: 118907 RVA: 0x009F29B8 File Offset: 0x009F0BB8
		private string GetWebRelativeWebPartPageUrl(SPWeb web, string pageUrl, bool includeQueryString, bool allowMasterPage)
		{
			string webRelativeUrlFromUrl;
			try
			{
				webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(pageUrl, includeQueryString, true);
			}
			catch
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidUrlArgument"));
			}
			web.EnsureAspx(web.GetWebRelativeUrlFromUrl(pageUrl, false, true), allowMasterPage);
			return webRelativeUrlFromUrl;
		}

		// Token: 0x0601D07C RID: 118908 RVA: 0x009F2A04 File Offset: 0x009F0C04
		private string GetServerRelativeWebPartPageUrl(SPWeb web, string pageUrl, bool includeQueryString)
		{
			string serverRelativeUrlFromUrl;
			try
			{
				serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(pageUrl, includeQueryString, true);
			}
			catch
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidUrlArgument"));
			}
			web.EnsureAspx(web.GetServerRelativeUrlFromUrl(pageUrl, false, true));
			return serverRelativeUrlFromUrl;
		}

		// Token: 0x0601D07D RID: 118909 RVA: 0x009F2A50 File Offset: 0x009F0C50
		private Uri GetFullWebPartPageUrl(SPWeb web, string pageUrl, bool includeQueryString)
		{
			Uri fullUrlFromUrl;
			try
			{
				fullUrlFromUrl = web.GetFullUrlFromUrl(pageUrl, includeQueryString, true);
			}
			catch
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidUrlArgument"));
			}
			return fullUrlFromUrl;
		}

		// Token: 0x0601D07E RID: 118910 RVA: 0x009F2A8C File Offset: 0x009F0C8C
		private string HandleConnections(SPWebPartManager manager, ArrayList webParts, global::System.Web.UI.WebControls.WebParts.WebPart srcPart, bool crossPage, string guid, string lcid)
		{
			if (srcPart == null)
			{
				throw new ConnectionValidationException(WebPartPageResource.GetString("GetWebPartInvalidGuid"));
			}
			ConnectionRuntime connectionRuntime = new ConnectionRuntime(manager, webParts, true, crossPage);
			ConnectionDesigner connectionDesigner = new ConnectionDesigner(connectionRuntime, manager, webParts, true, crossPage);
			connectionRuntime.LoadConnections();
			connectionDesigner.DetermineWpCompatibilities(srcPart);
			this.SetThreadCulture(lcid);
			return connectionDesigner.GetXmlForFp(manager, srcPart, crossPage);
		}

		// Token: 0x0601D07F RID: 118911 RVA: 0x009F2AE4 File Offset: 0x009F0CE4
		private void SetThreadCulture(string lcidString)
		{
			NumberFormatInfo numberFormat = Thread.CurrentThread.CurrentUICulture.NumberFormat;
			CultureInfo cultureInfo;
			try
			{
				int num = int.Parse(lcidString, NumberStyles.Number, numberFormat);
				cultureInfo = new CultureInfo(num, true);
			}
			catch (Exception)
			{
				throw new ConnectionValidationException(WebPartPageResource.GetString("InvalidLcid"));
			}
			Utility.SetThreadCulture(cultureInfo, cultureInfo, true);
		}

		// Token: 0x0601D080 RID: 118912 RVA: 0x009F2B40 File Offset: 0x009F0D40
		private void CheckPermissions()
		{
			if (!this.CreateWeb().DoesUserHavePermissions(SPBasePermissions.ManageLists))
			{
				throw SoapServerException.MakeSoapException(null, WebPartPagesWebService.WebPartPagesWebServicePermissionDenied);
			}
		}

		// Token: 0x040186F2 RID: 100082
		private const string workflowDisabledString = "<DeclarativeWorkflowDisabled/>";

		// Token: 0x040186F3 RID: 100083
		private const string workflowActionsName = "wss.actions";

		// Token: 0x040186F4 RID: 100084
		private const string workflow4ActionsName = "workflow15.actions4";

		// Token: 0x040186F5 RID: 100085
		private SPWeb _spweb;

		// Token: 0x040186F6 RID: 100086
		private static readonly Guid rejectServerSideIncludesInGetDataFromDataSourceControl = new Guid("8961BD3A-531B-4825-9A55-910A1CC81AA5");

		// Token: 0x040186F7 RID: 100087
		private static string workflowActionsKey;

		// Token: 0x040186F8 RID: 100088
		private static string workflowActionsV4Key;

		// Token: 0x040186F9 RID: 100089
		private readonly WebPartPagesWebService.ActionsFileNodeTypes[] s_NodeTypes = new WebPartPagesWebService.ActionsFileNodeTypes[]
		{
			new WebPartPagesWebService.ActionsFileNodeTypes("Actions", "Action"),
			new WebPartPagesWebService.ActionsFileNodeTypes("Conditions", "Condition"),
			new WebPartPagesWebService.ActionsFileNodeTypes("CompositeSteps", "CompositeStep"),
			new WebPartPagesWebService.ActionsFileNodeTypes("AssemblyRedirects", "AssemblyRedirect"),
			new WebPartPagesWebService.ActionsFileNodeTypes("VariableTypes", "VariableType"),
			new WebPartPagesWebService.ActionsFileNodeTypes("Coercions", "Coercion")
		};

		// Token: 0x040186FA RID: 100090
		private readonly WebPartPagesWebService.ActionsFileNodeTypes[] s_NodeTypes4 = new WebPartPagesWebService.ActionsFileNodeTypes[]
		{
			new WebPartPagesWebService.ActionsFileNodeTypes("Actions", "Action"),
			new WebPartPagesWebService.ActionsFileNodeTypes("Conditions", "Condition"),
			new WebPartPagesWebService.ActionsFileNodeTypes("CompositeSteps", "CompositeStep"),
			new WebPartPagesWebService.ActionsFileNodeTypes("AssemblyRedirects", "AssemblyRedirect"),
			new WebPartPagesWebService.ActionsFileNodeTypes("VariableTypes", "VariableType"),
			new WebPartPagesWebService.ActionsFileNodeTypes("Coercions", "Coercion"),
			new WebPartPagesWebService.ActionsFileNodeTypes("Events", "Event"),
			new WebPartPagesWebService.ActionsFileNodeTypes("Flows", "Flow"),
			new WebPartPagesWebService.ActionsFileNodeTypes("Blocks", "Block")
		};

		// Token: 0x040186FB RID: 100091
		private static string s_strWorkflowFormUrlNamespaces = "http://schemas.microsoft.com/sharepoint/v4/workflow/forms";

		// Token: 0x040186FC RID: 100092
		private static string s_strWorkflowFormDataNamespaces = "http://schemas.microsoft.com/sharepoint/v4/workflow/formdata";

		// Token: 0x040186FD RID: 100093
		private static string wssAssemblyReference = null;

		// Token: 0x040186FE RID: 100094
		private static string wssBaseType = string.Empty;

		// Token: 0x040186FF RID: 100095
		private static string wssAssemblyData = string.Empty;

		// Token: 0x02002EE4 RID: 12004
		internal class ActionsFileNodeTypes
		{
			// Token: 0x0601D082 RID: 118914 RVA: 0x009F2BA0 File Offset: 0x009F0DA0
			internal ActionsFileNodeTypes(string collectionNodeName, string elementNodeName)
			{
				this._collectionNodeName = collectionNodeName;
				this._elementNodeName = elementNodeName;
			}

			// Token: 0x170095FD RID: 38397
			// (get) Token: 0x0601D083 RID: 118915 RVA: 0x009F2BB6 File Offset: 0x009F0DB6
			internal string CollectionNodePath
			{
				get
				{
					return "/WorkflowInfo/" + this._collectionNodeName;
				}
			}

			// Token: 0x170095FE RID: 38398
			// (get) Token: 0x0601D084 RID: 118916 RVA: 0x009F2BC8 File Offset: 0x009F0DC8
			internal string ElementNodePath
			{
				get
				{
					return "/WorkflowInfo/" + this._collectionNodeName + "/" + this._elementNodeName;
				}
			}

			// Token: 0x170095FF RID: 38399
			// (get) Token: 0x0601D085 RID: 118917 RVA: 0x009F2BE5 File Offset: 0x009F0DE5
			internal string EmptyCollectionText
			{
				get
				{
					return "<" + this._collectionNodeName + " />";
				}
			}

			// Token: 0x04018700 RID: 100096
			private string _collectionNodeName;

			// Token: 0x04018701 RID: 100097
			private string _elementNodeName;
		}
	}
}
