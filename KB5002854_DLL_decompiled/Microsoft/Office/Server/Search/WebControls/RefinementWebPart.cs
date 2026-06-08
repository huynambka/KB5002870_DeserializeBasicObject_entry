using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:RefinementWebPart")]
public class RefinementWebPart : DataFormWebPart
{
	public const string MoreLinkPanelIDSuffix = "MoreLinkPanel_9D80D80E-97A5-4057-99C5-CC1AB0E18984";

	private QueryId _QryID;

	private string _RefinementPanelCaption;

	private string _FilterCategoriesDefinition;

	private int _AccuracyIndex = 50;

	private int _DisplayedCategories = 6;

	private int _NumberOfCharsToDisplay = 19;

	private bool _UseDefaultConfiguration = true;

	private bool _ShowMessages;

	internal QueryUIError _QueryError;

	private QueryManager _Qdra;

	protected RefinementManager _RefinementManager;

	private bool _IsMorePanelAsyncPostBackInitialized;

	private bool _IsMorePanelAsyncPostBack;

	private bool _HasValidFilterConfigXml;

	private bool _ForceOnInit;

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_QueryId", "SearchResults_CRQueryOptions", "SearchResults_QueryId_ToolTip")]
	[WebBrowsable(true)]
	public QueryId QueryNumber
	{
		get
		{
			return _QryID;
		}
		set
		{
			_QryID = value;
			_ForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("RefinementPanel_ToolPart_Prop_RefCaption", "RefinementPanel_ToolPart_Cat_Refinement", "RefinementPanel_ToolPart_Tooltip_RefCaption")]
	[WebBrowsable(true)]
	public string RefinementPanelCaption
	{
		get
		{
			return _RefinementPanelCaption;
		}
		set
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Length > 300)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.SearchBox_ErrorChars), new object[2]
				{
					value?.Length ?? 0,
					(ushort)300
				}));
			}
			_RefinementPanelCaption = value;
			_ForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("RefinementPanel_ToolPart_Prop_FilterCatDef", "RefinementPanel_ToolPart_Cat_Refinement", "RefinementPanel_ToolPart_Tooltip_FilterCatDef")]
	[WebBrowsable(true)]
	public string FilterCategoriesDefinition
	{
		get
		{
			return _FilterCategoriesDefinition;
		}
		set
		{
			_FilterCategoriesDefinition = value;
			if (!UseDefaultConfiguration)
			{
				_ForceOnInit = true;
			}
			_HasValidFilterConfigXml = IsValidXml(_FilterCategoriesDefinition, RefinementUtility.FilterConfigXmlXsd, StringResourceManager.GetString(LocStringId.RefinementPanel_ValidatingFilterConfigXML));
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("RefinementPanel_ToolPart_Prop_AccuracyIndex", "RefinementPanel_ToolPart_Cat_Refinement", "RefinementPanel_ToolPart_Tooltip_AccuracyIndex")]
	[WebBrowsable(true)]
	public int AccuracyIndex
	{
		get
		{
			return _AccuracyIndex;
		}
		set
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (value < 0)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.SearchBox_ErrorChars)));
			}
			if (value > 500)
			{
				_AccuracyIndex = 500;
			}
			else
			{
				_AccuracyIndex = value;
			}
			_ForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("RefinementPanel_ToolPart_Prop_DispCat", "RefinementPanel_ToolPart_Cat_Refinement", "RefinementPanel_ToolPart_Tooltip_DispCat")]
	[WebBrowsable(true)]
	public int DisplayedCategories
	{
		get
		{
			return _DisplayedCategories;
		}
		set
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (value < 0)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.SearchBox_ErrorChars)));
			}
			if (value > 50)
			{
				_DisplayedCategories = 50;
			}
			else
			{
				_DisplayedCategories = value;
			}
			_ForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("RefinementPanel_ToolPart_Prop_NumCharsDisp", "RefinementPanel_ToolPart_Cat_Refinement", "RefinementPanel_ToolPart_Tooltip_NumCharsDisp")]
	[WebBrowsable(true)]
	public int NumberOfCharsToDisplay
	{
		get
		{
			return _NumberOfCharsToDisplay;
		}
		set
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (value < 0)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.SearchBox_ErrorChars)));
			}
			if (value > 50)
			{
				_NumberOfCharsToDisplay = 300;
			}
			else
			{
				_NumberOfCharsToDisplay = value;
			}
			_ForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("RefinementPanel_ToolPart_Prop_UseDefaultConfig", "RefinementPanel_ToolPart_Cat_Refinement", "RefinementPanel_ToolPart_Tooltip_UseDefaultConfig")]
	[WebBrowsable(true)]
	public bool UseDefaultConfiguration
	{
		get
		{
			return _UseDefaultConfiguration;
		}
		set
		{
			_UseDefaultConfiguration = value;
			_ForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_ShowMessages", "", "SearchResults_ShowMessages_ToolTip")]
	[WebBrowsable(true)]
	public bool ShowMessages
	{
		get
		{
			return _ShowMessages;
		}
		set
		{
			_ShowMessages = value;
			_ForceOnInit = true;
		}
	}

	public RefinementWebPart()
	{
		((WebPart)(object)this).AllowConnect = false;
		Array.Resize(ref base._assemblyReferences, base._assemblyReferences.Length + 2);
		base._assemblyReferences[base._assemblyReferences.Length - 2] = "<%@ Register TagPrefix=\"SearchWC\" Namespace=\"Microsoft.Office.Server.Search.WebControls\" Assembly=\"Microsoft.Office.Server.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>";
		_QueryError = WebPartPlatform.Current.CreateQueryUIErrorObject() as QueryUIError;
	}

	public virtual string GetDefaultConfiguration(Location location)
	{
		if (location == null || location.Config.Type != LocationType.FASTSearch)
		{
			return RefinementUtility.DefaultSharePointConfiguration;
		}
		return RefinementUtility.DefaultFASTConfiguration;
	}

	public override string LoadResource(string strId)
	{
		string stringByStringId = StringResourceManager.GetStringByStringId(strId);
		if (stringByStringId != null)
		{
			return stringByStringId;
		}
		return ((DataFormWebPart)this).LoadResource(strId);
	}

	public override ToolPart[] GetToolParts()
	{
		ToolPart[] toolParts = ((DataFormWebPart)this).GetToolParts();
		if (toolParts != null && toolParts.Length == 3)
		{
			ToolPart val = toolParts[2];
			toolParts[2] = toolParts[1];
			toolParts[1] = toolParts[0];
			toolParts[0] = val;
		}
		else
		{
			ULS.SendTraceTag(1684943222u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Refinement webpart doesn't have the expected number (3) of toolpart.");
		}
		return toolParts;
	}

	protected bool IsMorePanelAsyncPostBack()
	{
		if (_IsMorePanelAsyncPostBackInitialized)
		{
			return _IsMorePanelAsyncPostBack;
		}
		_IsMorePanelAsyncPostBackInitialized = true;
		ScriptManager current = ScriptManager.GetCurrent(((Control)(object)this).Page);
		if (current == null)
		{
			ULS.SendTraceTag(1684943223u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "page.ScriptManager is null.");
			_IsMorePanelAsyncPostBack = false;
			return _IsMorePanelAsyncPostBack;
		}
		if (!current.IsInAsyncPostBack)
		{
			ULS.SendTraceTag(1684943224u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "not in async post back.");
			_IsMorePanelAsyncPostBack = false;
			return _IsMorePanelAsyncPostBack;
		}
		_IsMorePanelAsyncPostBack = true;
		return _IsMorePanelAsyncPostBack;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnInit";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			try
			{
				_ForceOnInit = false;
				if (UseDefaultConfiguration || string.IsNullOrEmpty(((DataFormWebPart)this).Xsl))
				{
					((DataFormWebPart)this).Xsl = RefinementUtility.DefaultXsl;
				}
				if (UseDefaultConfiguration || string.IsNullOrEmpty(FilterCategoriesDefinition))
				{
					FilterCategoriesDefinition = GetDefaultConfiguration(null);
				}
				((DataFormWebPart)this).SampleData = RefinementUtility.SampleData;
				_Qdra = SharedQueryManager.GetInstance(((Control)(object)this).Page, QueryNumber).QueryManager;
				if (!_HasValidFilterConfigXml)
				{
					ULS.SendTraceTag(1684943225u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "The refinement filter configuration XML is invalid.");
					((WebPart)this).OnInit(e);
					return;
				}
				_RefinementManager = RefinementManager.GetInstance(((Control)(object)this).Page, QueryNumber);
				_RefinementManager.ParentWebPart = this;
				_RefinementManager.QueryNumber = QueryNumber;
				_RefinementManager.NumberOfCharsToDisplay = NumberOfCharsToDisplay;
				_RefinementManager.DisplayedCategories = DisplayedCategories;
				_RefinementManager.AccuracyIndex = AccuracyIndex;
				_RefinementManager.UseDefaultConfiguration = UseDefaultConfiguration;
				_RefinementManager.FilterCategories = FilterCategoriesDefinition;
				((WebPart)this).OnInit(e);
			}
			catch (SrhdcException ex)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, ShowMessages));
				if (ex.InnerException != null)
				{
					_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
				}
			}
			catch (Exception ex2)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, ShowMessages));
			}
			if (_Qdra != null)
			{
				_Qdra.TraceLog.Report((WebPart)(object)this, "Refinement::OnInit", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		try
		{
			argList.SetParameter("RefinementPanelCaption", string.Empty, (object)(string.IsNullOrEmpty(RefinementPanelCaption) ? string.Empty : RefinementPanelCaption));
			argList.SetParameter("TagsCategoryId", string.Empty, (object)("Metadata" + '_' + "Tags"));
			argList.SetParameter("MetadataServiceUrl", string.Empty, (object)(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json"));
			argList.SetParameter("MoreLinkPanelIDSuffix", string.Empty, (object)"MoreLinkPanel_9D80D80E-97A5-4057-99C5-CC1AB0E18984");
			argList.SetParameter("IsUIRightToLeft", string.Empty, (object)SPContext.Current.Web.RegionalSettings.IsUIRightToLeft.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
			argList.SetParameter("ApplyButtonText", string.Empty, (object)StringResourceManager.GetString(LocStringId.RefinementPanel_MoreControlApplyButton_Text));
			argList.SetParameter("QueryId", string.Empty, (object)QueryNumber.ToString());
			argList.SetParameter("IdPrefix", string.Empty, (object)("REF_" + QueryInfo.NormalizeWebPartIdForScript(((Control)(object)this).ID) + "_"));
			argList.SetParameter("IsDesignMode", string.Empty, (object)(((Control)this).DesignMode ? "True" : "False"));
			argList.SetParameter("RefineByHeading", string.Empty, (object)StringResourceManager.GetString(LocStringId.RefinementPanel_RefineByHeading));
			if (CultureInfo.CurrentUICulture != null && CultureInfo.CurrentUICulture.TextInfo != null && CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
			{
				argList.SetParameter("IsRTL", string.Empty, (object)"True");
			}
			else
			{
				argList.SetParameter("IsRTL", string.Empty, (object)"False");
			}
			CultureInfo cultureInfo = CultureInfo.CurrentCulture;
			if (((Control)(object)this).Page.Request.UserLanguages != null && ((Control)(object)this).Page.Request.UserLanguages.Length > 0)
			{
				try
				{
					cultureInfo = new CultureInfo(((Control)(object)this).Page.Request.UserLanguages[0]);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1684943226u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "TaxonomyFilterGenerator: Ignoring exception in CultureInfo ctor and using the language of the thread instead.: {0}", ex.GetType());
				}
			}
			argList.SetParameter("CurrentLcid", string.Empty, (object)cultureInfo.LCID);
		}
		catch (SrhdcException ex2)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, ShowMessages));
			if (ex2.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex2.ToString());
			}
		}
		catch (Exception ex3)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex3, ShowMessages));
		}
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		try
		{
			if (!_HasValidFilterConfigXml)
			{
				return null;
			}
			if (NumberOfCharsToDisplay <= 0)
			{
				string text = StringResourceManager.GetString(LocStringId.RefinementPanel_InvalidNumberOfCharsToDisplay_Error);
				_QueryError.AddMessage(ErrorLevel.Fatal, text);
				ULS.SendTraceTag(1684943408u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, text);
				return null;
			}
			if (DisplayedCategories <= 0)
			{
				string text2 = StringResourceManager.GetString(LocStringId.RefinementPanel_InvalidDisplayedCategories_Error);
				_QueryError.AddMessage(ErrorLevel.Fatal, text2);
				ULS.SendTraceTag(1684943409u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, text2);
				return null;
			}
			XmlDocument xmlDocument = _RefinementManager.GetRefinementXml();
			if (xmlDocument == null || !xmlDocument.HasChildNodes || !xmlDocument.FirstChild.HasChildNodes)
			{
				xmlDocument = NoResultRefinementXml();
			}
			if (!IsValidXml(xmlDocument, RefinementUtility.FiltersXmlXsd, StringResourceManager.GetString(LocStringId.RefinementPanel_ValidatingFilterResultXML)))
			{
				return null;
			}
			return xmlDocument.CreateNavigator();
		}
		catch (SrhdcException ex)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, ShowMessages));
			if (ex.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, ShowMessages));
		}
		return null;
	}

	protected override void OnLoad(EventArgs e)
	{
		_ForceOnInit = false;
		((DataFormWebPart)this).OnLoad(e);
		if (!SearchHelper.IsSearchSKU)
		{
			CssRegistration.Register("WebTaggingUI.css");
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnPreRender";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			((DataFormWebPart)this).OnPreRender(e);
			if (!SearchHelper.IsSearchSKU)
			{
				ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "ScriptResources.resx", false, true);
				ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
				ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Rte.js", false);
				ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "ScriptForWebTaggingUI.js", false);
			}
			if (_Qdra != null)
			{
				_Qdra.TraceLog.Report((WebPart)(object)this, "Refinement::OnPreRender", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void CreateChildControls()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " CreateChildControls";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			((DataFormWebPart)this).CreateChildControls();
			if (_Qdra != null)
			{
				_Qdra.TraceLog.Report((WebPart)(object)this, "Refinement::CreateChildControls", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " RenderWebPart";
		string text2 = "ms-searchref-main";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			try
			{
				if (_ForceOnInit && !_QueryError.HasError)
				{
					output.Write("<span class=ms-descriptiontext>" + WebPartPlatform.Current.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResults_RefreshPageToSeeChanges_Text)) + "</span>");
					return;
				}
				if (!ShowMessages && !_ForceOnInit)
				{
					output.Write("<div id=\"SRCHREF\" class=\"srch-WPBody " + text2 + "\" accesskey=\"W\" >");
					((DataFormWebPart)this).RenderWebPart(output);
					output.Write("</div>");
					return;
				}
				if (_QueryError.HasError && _QueryError.IsFatal)
				{
					output.Write("<div id=\"SRCHREF_Error_" + ((Control)(object)this).ID + "\" >");
					output.Write(_QueryError.ToHtmlString());
					output.Write("</div>");
					return;
				}
				output.Write("<div id=\"SRCHREF\" class=\"srch-WPBody " + text2 + "\" >");
				output.Write(_QueryError.ToHtmlString());
				((DataFormWebPart)this).RenderWebPart(output);
				output.Write("</div>");
			}
			catch (SrhdcException ex)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, ShowMessages));
				if (ex.InnerException != null)
				{
					_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
				}
			}
			catch (Exception ex2)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, ShowMessages));
			}
			if (_Qdra != null)
			{
				_Qdra.TraceLog.Report((WebPart)(object)this, "Refinement::Render", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	private bool IsValidXml(string xmlString, string xsd, string message)
	{
		if (string.IsNullOrEmpty(xmlString) || string.IsNullOrEmpty(xsd) || string.IsNullOrEmpty(message))
		{
			ULS.SendTraceTag(1684943410u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Invalid input parameters when calling IsValidXml()");
			return false;
		}
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.CloseInput = true;
			xmlReaderSettings.XmlResolver = null;
			XmlReaderSettings settings = xmlReaderSettings;
			using (XmlReader reader = XmlReader.Create(new StringReader(xmlString), settings))
			{
				xmlDocument.Load(reader);
			}
			return IsValidXml(xmlDocument, xsd, message);
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(1684943411u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Error loading the refinement configuration XML: {0}", ex.GetType());
			_QueryError.AddMessage(ErrorLevel.Fatal, message + ": " + ex.Message);
			return false;
		}
	}

	private bool IsValidXml(XmlDocument xmlDoc, string xsd, string message)
	{
		if (xmlDoc == null || string.IsNullOrEmpty(xsd) || string.IsNullOrEmpty(message))
		{
			ULS.SendTraceTag(1684943412u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Invalid input parameters when calling IsValidXml()");
			return false;
		}
		bool result = true;
		XmlReader reader = XmlReader.Create(new StringReader(xsd));
		XmlSchema schema = XmlSchema.Read(reader, null);
		try
		{
			xmlDoc.Schemas.Add(schema);
			xmlDoc.Validate(null);
		}
		catch (XmlSchemaValidationException ex)
		{
			ULS.SendTraceTag(1684943413u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "({0}) XML validation failed: {1}", message, ex.GetType());
			_QueryError.AddMessage(ErrorLevel.Fatal, message + ": " + ex.Message);
			result = false;
		}
		return result;
	}

	private XmlDocument NoResultRefinementXml()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("FilterPanel");
		XmlElement xmlElement2 = xmlDocument.CreateElement("FilterCategory");
		xmlElement2.SetAttribute("Id", "Message");
		xmlElement2.SetAttribute("ConfigId", "Message");
		xmlElement2.SetAttribute("Type", "Message");
		xmlElement2.SetAttribute("DisplayName", string.Empty);
		xmlElement2.SetAttribute("ManagedProperty", string.Empty);
		XmlElement xmlElement3 = xmlDocument.CreateElement("Filters");
		XmlElement xmlElement4 = xmlDocument.CreateElement("Filter");
		XmlElement xmlElement5 = xmlDocument.CreateElement("Value");
		xmlElement5.InnerText = StringResourceManager.GetString(LocStringId.RefinementPanel_NoFiltersMsg_Text);
		XmlElement newChild = xmlDocument.CreateElement("Url");
		XmlElement xmlElement6 = xmlDocument.CreateElement("Selection");
		xmlElement6.InnerText = "Selected";
		xmlElement4.AppendChild(xmlElement5);
		xmlElement4.AppendChild(newChild);
		xmlElement4.AppendChild(xmlElement6);
		xmlElement3.AppendChild(xmlElement4);
		xmlElement2.AppendChild(xmlElement3);
		xmlElement.AppendChild(xmlElement2);
		xmlDocument.AppendChild(xmlElement);
		return xmlDocument;
	}
}
