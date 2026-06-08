using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:TCSCResultsWebPart")]
public sealed class TCSCResultsWebPart : CoreResultsWebPart
{
	private DualChineseDropDownModes m_dcScope;

	private bool m_dcConvert;

	private bool m_dcLanguage;

	private string _stringTC = "";

	private string _stringSC = "";

	private string _stringSuggest = "";

	private bool _bChs;

	private int _rowCount;

	private int _itemCountOf1028;

	private int _itemCountOf2052;

	private int _itemCountOfOthers;

	private int _itemsPerPage = 10;

	private int _currentPage = 1;

	private string _tcscXsl = "";

	[WebBrowsable(false)]
	public string QueryCHT => _stringTC;

	[WebBrowsable(false)]
	public string QueryCHS => _stringSC;

	[WebBrowsable(false)]
	public DualChineseDropDownModes QueryScope => m_dcScope;

	public TCSCResultsWebPart()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<root xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"><Columns>");
		StringEnumerator enumerator = Configuration.Properties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				stringBuilder.Append("<Column Name=\"");
				stringBuilder.Append(current);
				stringBuilder.Append("\"/>");
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		stringBuilder.Append("<Column Name=\"DetectedLanguage\"/></Columns></root>");
		base.PropertiesToRetrieve = stringBuilder.ToString();
	}

	protected override void CreateDataSource()
	{
		((DataFormWebPart)this).DataSource = new TCSCResultsDatasource(this);
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		int num = 0;
		TCSCResultsDatasource tCSCResultsDatasource = ((DataFormWebPart)this).DataSource as TCSCResultsDatasource;
		TCSCResultsDatasourceView tCSCResultsDatasourceView = tCSCResultsDatasource.GetView() as TCSCResultsDatasourceView;
		_ = tCSCResultsDatasourceView.LocationList;
		int itemsPerPage = tCSCResultsDatasourceView.LocationList.ItemsPerPage;
		int startItem = tCSCResultsDatasourceView.LocationList.StartItem;
		tCSCResultsDatasourceView.LocationList.ItemsPerPage = 100;
		tCSCResultsDatasourceView.LocationList.StartItem = 1;
		int count = tCSCResultsDatasourceView.LocationList.Count;
		int[] array = new int[count];
		int[] array2 = new int[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = tCSCResultsDatasourceView.LocationList[i].ItemsPerPage;
			array2[i] = tCSCResultsDatasourceView.LocationList[i].StartItem;
			tCSCResultsDatasourceView.LocationList[i].ItemsPerPage = 100;
			tCSCResultsDatasourceView.LocationList[i].StartItem = 1;
		}
		xmlResponseDoc = tCSCResultsDatasourceView.GetXmlResponseDoc(null);
		int num2 = 0;
		int num3 = 0;
		for (int j = 0; j < tCSCResultsDatasourceView.LocationList.Count; j++)
		{
			tCSCResultsDatasourceView.LocationList[j].ItemsPerPage = array[j];
			tCSCResultsDatasourceView.LocationList[j].StartItem = array2[j];
			num2 += tCSCResultsDatasourceView.LocationList[j].ReturnedResults;
			if (num2 > tCSCResultsDatasourceView.LocationList[j].StartItem - 1)
			{
				tCSCResultsDatasourceView.LocationList[j].ReturnedResults -= tCSCResultsDatasourceView.LocationList[j].StartItem - 1;
				num2 -= tCSCResultsDatasourceView.LocationList[j].StartItem - 1;
			}
			if (num2 > tCSCResultsDatasourceView.LocationList[j].ItemsPerPage)
			{
				tCSCResultsDatasourceView.LocationList[j].ReturnedResults -= num2 - tCSCResultsDatasourceView.LocationList[j].ItemsPerPage;
				num2 = tCSCResultsDatasourceView.LocationList[j].ItemsPerPage;
			}
			num3 += tCSCResultsDatasourceView.LocationList[j].TotalResults;
			if (num3 > 100)
			{
				tCSCResultsDatasourceView.LocationList[j].TotalResults -= num3 - 100;
				num3 = 100;
			}
		}
		tCSCResultsDatasourceView.LocationList.ItemsPerPage = itemsPerPage;
		tCSCResultsDatasourceView.LocationList.StartItem = startItem;
		if (xmlResponseDoc == null)
		{
			return new XmlDocument().CreateNavigator();
		}
		lock (TCSCEng._TCSCEng)
		{
			flag = TCSCEng.TCSCInitialize();
			XmlNodeList xmlNodeList = xmlResponseDoc.DocumentElement.SelectNodes("Result");
			Array array3 = Array.CreateInstance(typeof(XmlNode), xmlNodeList.Count);
			_rowCount = xmlNodeList.Count;
			XmlNode newChild;
			XmlNode newChild2;
			if (m_dcScope == DualChineseDropDownModes.BothChinese)
			{
				XmlNodeList xmlNodeList2 = xmlResponseDoc.DocumentElement.SelectNodes("TotalResults");
				int num4 = 0;
				for (int k = 0; k < xmlNodeList2.Count; k++)
				{
					XmlNode xmlNode = xmlNodeList2[k];
					if (xmlNode != null && int.TryParse(xmlNode.InnerText, out var result))
					{
						num4 += result;
					}
					else
					{
						ULS.SendTraceTag(1718891892u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't parse TotalResults.");
					}
				}
				XmlElement xmlElement = xmlResponseDoc.CreateElement("TotalResults");
				xmlElement.InnerText = num4.ToString(CultureInfo.InvariantCulture);
				newChild = xmlElement;
				XmlNodeList xmlNodeList3 = xmlResponseDoc.DocumentElement.SelectNodes("NumberOfResults");
				int num5 = 0;
				for (int l = 0; l < xmlNodeList3.Count; l++)
				{
					XmlNode xmlNode2 = xmlNodeList3[l];
					if (xmlNode2 != null && int.TryParse(xmlNode2.InnerText, out var result2))
					{
						num5 += result2;
					}
					else
					{
						ULS.SendTraceTag(1718891893u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't parse NumberOfResults.");
					}
				}
				XmlElement xmlElement2 = xmlResponseDoc.CreateElement("NumberOfResults");
				xmlElement2.InnerText = num5.ToString(CultureInfo.InvariantCulture);
				newChild2 = xmlElement2;
			}
			else
			{
				newChild = xmlResponseDoc.DocumentElement.SelectSingleNode("TotalResults");
				newChild2 = xmlResponseDoc.DocumentElement.SelectSingleNode("NumberOfResults");
			}
			for (int m = 0; m < _rowCount; m++)
			{
				XmlNode xmlNode3 = xmlNodeList[m];
				XmlNode xmlNode4 = xmlNode3["url"];
				if (xmlNode4 == null)
				{
					XmlNode xmlNode5 = xmlNode3["path"];
					if (xmlNode5 != null)
					{
						XmlElement xmlElement3 = xmlResponseDoc.CreateElement("url");
						xmlElement3.InnerText = xmlNode5.InnerText;
						xmlNode3.AppendChild(xmlElement3);
					}
				}
				num = 0;
				XmlNode xmlNode6 = xmlNode3["detectedlanguage"];
				if (xmlNode6 != null)
				{
					string innerText = xmlNode6.InnerText;
					if (string.Equals(innerText.ToLower(), "zh-tw"))
					{
						num = 1028;
						xmlNode6.InnerText = "1028";
					}
					else if (string.Equals(innerText.ToLower(), "zh-cn"))
					{
						num = 2052;
						xmlNode6.InnerText = "2052";
					}
					else
					{
						int.TryParse(xmlNode6.InnerText, out num);
					}
				}
				if (1028 == num)
				{
					flag2 = true;
					flag3 = false;
				}
				else if (2052 == num)
				{
					flag2 = false;
					flag3 = true;
				}
				else
				{
					flag2 = false;
					flag3 = false;
				}
				XmlNode xmlNode7 = xmlNode3["hithighlightedsummary"];
				if (xmlNode7 != null && flag && m_dcConvert && (flag2 || flag3))
				{
					xmlNode7.InnerXml = DoConvertText(xmlNode7.InnerXml, !_bChs, flag2);
				}
				if (flag && m_dcConvert && (flag2 || flag3))
				{
					XmlNode xmlNode8 = xmlNode3["HHTitle"];
					if (xmlNode8 != null)
					{
						xmlNode8.InnerXml = DoConvertText(xmlNode8.InnerXml, !_bChs, flag2);
					}
					XmlNode xmlNode9 = xmlNode3["hithighlightedproperties"];
					if (xmlNode9 != null)
					{
						XmlNode xmlNode10 = xmlNode9["HHTitle"];
						if (xmlNode10 != null)
						{
							string innerXml = xmlNode10.InnerXml;
							innerXml = DoConvertText(innerXml, !_bChs, flag2);
							xmlNode10.InnerXml = innerXml;
						}
					}
				}
				array3.SetValue(xmlNodeList[m], m);
			}
			if (m_dcLanguage)
			{
				LanguageCompareClass comparer = new LanguageCompareClass(_bChs);
				Array.Sort(array3, comparer);
			}
			else if (m_dcScope == DualChineseDropDownModes.BothChinese)
			{
				RankCompareClass comparer2 = new RankCompareClass();
				Array.Sort(array3, comparer2);
			}
			XmlElement documentElement = xmlResponseDoc.DocumentElement;
			documentElement.RemoveAll();
			int num6 = 0;
			IEnumerator enumerator = array3.GetEnumerator();
			while (enumerator.MoveNext() && num6 < 100)
			{
				num = 0;
				XmlNode xmlNode11 = ((XmlNode)enumerator.Current)["detectedlanguage"];
				if (xmlNode11 != null)
				{
					int.TryParse(xmlNode11.InnerText, out num);
				}
				if (1028 == num)
				{
					_itemCountOf1028++;
				}
				else if (2052 == num)
				{
					_itemCountOf2052++;
				}
				else
				{
					_itemCountOfOthers++;
				}
				documentElement.AppendChild((XmlNode)enumerator.Current);
				num6++;
			}
			documentElement.AppendChild(newChild);
			documentElement.AppendChild(newChild2);
			if (flag)
			{
				TCSCEng.TCSCUninitialize();
			}
		}
		return xmlResponseDoc.CreateNavigator();
	}

	protected override void OnInit(EventArgs e)
	{
		_tcscXsl = ((DataFormWebPart)this).Xsl;
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		try
		{
			((DataFormWebPart)this).Xsl = string.Format(_tcscXsl, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoFixedQuery), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_AllNoiseQueryExceptionMsg_Error), "(" + WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_TRADITIONAL_CHINESE) + ")", "(" + WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_SIMPLIFIED_CHINESE) + ")", "(" + WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_OTHER_LANGUAGES) + ")", WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_TRADITIONAL_CHINESE), WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_SIMPLIFIED_CHINESE), WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_OTHER_LANGUAGES), WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_ITEMS_TEXT), WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_HINT_TEXT), WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_JUMP_TEXT), WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_OR_TEXT), PrefixPartSpecificID("TCSCHelp"));
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1684943927u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Xsl was modified.");
		}
		m_dcScope = DualChineseDropDownModes.BothChinese;
		string text = ((Control)(object)this).Page.Request.QueryString["dcs"];
		if (text != null)
		{
			m_dcScope = (DualChineseDropDownModes)int.Parse(text);
		}
		m_dcConvert = true;
		text = ((Control)(object)this).Page.Request.QueryString["dcc"];
		if (text != null)
		{
			m_dcConvert = false;
		}
		m_dcLanguage = false;
		text = ((Control)(object)this).Page.Request.QueryString["dcl"];
		if (text != null)
		{
			m_dcLanguage = true;
		}
		_bChs = false;
		text = ((Control)(object)this).Page.Request.QueryString["dcq"];
		if (text != null)
		{
			_bChs = true;
		}
		string userQuery = qdra.UserQuery;
		lock (TCSCEng._TCSCEng)
		{
			if (TCSCEng.TCSCInitialize())
			{
				if (_bChs)
				{
					_stringSC = userQuery;
					_stringTC = DoConvertText(userQuery, toCHT: true, fromCHT: false);
					_stringSuggest = DoConvertText(userQuery, toCHT: false, fromCHT: true);
				}
				else
				{
					_stringTC = userQuery;
					_stringSC = DoConvertText(userQuery, toCHT: false, fromCHT: true);
					_stringSuggest = DoConvertText(userQuery, toCHT: true, fromCHT: false);
				}
				TCSCEng.TCSCUninitialize();
			}
		}
		if (_stringSuggest == _stringTC || _stringSuggest == _stringSC)
		{
			_stringSuggest = "";
		}
		if (!(_stringTC != _stringSC))
		{
			return;
		}
		SearchResultsBaseDatasource searchResultsBaseDatasource = ((DataFormWebPart)this).DataSource as SearchResultsBaseDatasource;
		switch (m_dcScope)
		{
		case DualChineseDropDownModes.TraditionalChinese:
			if (_bChs)
			{
				searchResultsBaseDatasource.Query = _stringTC;
			}
			break;
		case DualChineseDropDownModes.SimplifiedChinese:
			if (!_bChs)
			{
				searchResultsBaseDatasource.Query = _stringSC;
			}
			break;
		default:
			searchResultsBaseDatasource.Query = _stringTC;
			break;
		}
		qdra.Clear();
		searchResultsBaseDatasource.AllPropertiesSet();
		qdra.IsTriggered(searchResultsBaseDatasource.GetView().LocationList);
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		base.ModifyXsltArgumentList(argList);
		argList.SetParameter("TCSC", string.Empty, (object)(!_bChs));
		argList.RemoveParameter("IsNoKeyword", string.Empty);
		argList.SetParameter("IsNoKeyword", string.Empty, (object)(string.IsNullOrEmpty(_stringTC) && string.IsNullOrEmpty(_stringSC)));
		argList.RemoveParameter("IsFixedQuery", string.Empty);
		argList.SetParameter("IsFixedQuery", string.Empty, (object)false);
		argList.RemoveParameter("MoreResultsLink", string.Empty);
		argList.SetParameter("MoreResultsLink", string.Empty, (object)"");
		argList.RemoveParameter("ShowActionLinks", string.Empty);
		argList.SetParameter("ShowActionLinks", string.Empty, (object)(DualChineseDropDownModes.BothChinese == m_dcScope));
		argList.RemoveParameter("ShowMessage", string.Empty);
		argList.SetParameter("ShowMessage", string.Empty, (object)(_rowCount == 0));
		argList.RemoveParameter("ResultsBy", string.Empty);
		argList.RemoveParameter("ViewByName", string.Empty);
		if (!m_dcLanguage)
		{
			argList.SetParameter("ResultsBy", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_RESULTS_BY_RELV));
			argList.SetParameter("ViewByName", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_VIEW_BY_LANG));
		}
		else
		{
			argList.SetParameter("ResultsBy", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_RESULTS_BY_LANG));
			argList.SetParameter("ViewByName", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_VIEW_BY_RELV));
		}
		FullResultLocationList fullResultLocationList = null;
		foreach (LocationList item in qdra)
		{
			if (item is FullResultLocationList)
			{
				fullResultLocationList = (FullResultLocationList)item;
				break;
			}
		}
		if (fullResultLocationList != null)
		{
			_currentPage = fullResultLocationList.StartItem;
			_itemsPerPage = fullResultLocationList.ItemsPerPage;
		}
		argList.SetParameter("StartItem", string.Empty, (object)_currentPage.ToString());
		argList.SetParameter("EndItem", string.Empty, (object)Math.Min(_rowCount, _currentPage + _itemsPerPage - 1).ToString());
		argList.RemoveParameter("ViewByUrl", string.Empty);
		argList.SetParameter("ViewByUrl", string.Empty, (object)GetPostUrl(_bChs ? _stringSC : _stringTC, !m_dcLanguage));
		if (!_bChs)
		{
			argList.SetParameter("ViewByUrlTC", string.Empty, (object)GetPostUrl(_bChs ? _stringSC : _stringTC, bByLang: true, "TC"));
			argList.SetParameter("ViewByUrlSC", string.Empty, (object)GetPostUrl(_bChs ? _stringSC : _stringTC, bByLang: true, "SC", 1 + _itemCountOf1028 / _itemsPerPage * _itemsPerPage));
		}
		else
		{
			argList.SetParameter("ViewByUrlSC", string.Empty, (object)GetPostUrl(_bChs ? _stringSC : _stringTC, bByLang: true, "SC"));
			argList.SetParameter("ViewByUrlTC", string.Empty, (object)GetPostUrl(_bChs ? _stringSC : _stringTC, bByLang: true, "TC", 1 + _itemCountOf2052 / _itemsPerPage * _itemsPerPage));
		}
		argList.SetParameter("ViewByUrlOther", string.Empty, (object)GetPostUrl(_bChs ? _stringSC : _stringTC, bByLang: true, "OT", 1 + (_itemCountOf1028 + _itemCountOf2052) / _itemsPerPage * _itemsPerPage));
		argList.SetParameter("ByLang", string.Empty, (object)m_dcLanguage);
		argList.SetParameter("n1028", string.Empty, (object)_itemCountOf1028.ToString());
		argList.SetParameter("n2052", string.Empty, (object)_itemCountOf2052.ToString());
		argList.SetParameter("nOthers", string.Empty, (object)_itemCountOfOthers.ToString());
		argList.RemoveParameter("IdPrefix", string.Empty);
		argList.SetParameter("IdPrefix", string.Empty, (object)("SRB_" + QueryInfo.NormalizeWebPartIdForScript(((Control)(object)this).ID) + "_"));
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string text = PrefixPartSpecificID("TCSCHelp");
		if (!((Control)(object)this).Page.ClientScript.IsStartupScriptRegistered(text))
		{
			StringBuilder stringBuilder = new StringBuilder(512);
			stringBuilder.Append("<script language='javascript'>function ");
			stringBuilder.Append(text);
			stringBuilder.Append("(){window.open('");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_HELP_LINK));
			stringBuilder.Append("', '_hlp', 'toolbar=0,status=0,menubar=0,resizable=1,scrollbars=1,width=640,height=' + Math.round(window.screen.availableHeight*2/3));return false;}</script>");
			((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), text, stringBuilder.ToString());
		}
	}

	private string DoConvertText(string text, bool toCHT, bool fromCHT)
	{
		string strOutput = text;
		if (toCHT && !fromCHT)
		{
			TCSCEng.TCSCConvertText(text, out strOutput, 0u);
		}
		else if (!toCHT && fromCHT)
		{
			TCSCEng.TCSCConvertText(text, out strOutput, 1u);
		}
		return strOutput;
	}

	public static string EnsureIsAllowedProtocol(string urlToCheck)
	{
		if (urlToCheck != null && urlToCheck.Length > 0 && SPUrlUtility.IsProtocolAllowed(urlToCheck))
		{
			return urlToCheck;
		}
		return string.Empty;
	}

	private string GetPostUrl(string strKey, bool bByLang)
	{
		return GetPostUrl(strKey, bByLang, null);
	}

	private string GetPostUrl(string strKey, bool bByLang, string strLabel)
	{
		return GetPostUrl(strKey, bByLang, strLabel, 0);
	}

	private string GetPostUrl(string strKey, bool bByLang, string strLabel, int iStart)
	{
		string rawUrl = ((Control)(object)this).Page.Request.RawUrl;
		IUrlBuilder urlBuilder = WebPartPlatform.Current.CreateUrlBuilder(rawUrl.Split('?')[0]);
		urlBuilder.SetParam("k", strKey);
		if (m_dcScope != DualChineseDropDownModes.BothChinese)
		{
			urlBuilder.SetParam("dcs", Convert.ToString((int)m_dcScope, CultureInfo.InvariantCulture));
		}
		if (!m_dcConvert)
		{
			urlBuilder.SetParam("dcc", "1");
		}
		if (bByLang)
		{
			urlBuilder.SetParam("dcl", "1");
		}
		if (_bChs)
		{
			urlBuilder.SetParam("dcq", "1");
		}
		if (iStart > 1)
		{
			urlBuilder.SetParam(SearchWPCommon.m_csQIStartAtArr[(int)base.QueryNumber], Convert.ToString(iStart, CultureInfo.InvariantCulture));
		}
		string text = urlBuilder.URL;
		if (!string.IsNullOrEmpty(strLabel))
		{
			text = text + "#" + strLabel;
		}
		return text;
	}
}
