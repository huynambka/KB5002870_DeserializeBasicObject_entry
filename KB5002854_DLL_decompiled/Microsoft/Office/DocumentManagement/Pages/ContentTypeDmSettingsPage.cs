using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ContentTypeDmSettingsPage : LayoutsPageBase
{
	private const string customXsnNamespace = "http://schemas.microsoft.com/office/2006/metadata/customXsn";

	private const string xpathXsnLocation = "/cust:customXsn/cust:xsnLocation";

	private const string xpathCached = "/cust:customXsn/cust:cached";

	private const string xpathOpenByDefault = "/cust:customXsn/cust:openByDefault";

	private const string xpathXsnScope = "/cust:customXsn/cust:xsnScope";

	protected RadioButton rbtnDefaultGroup;

	protected RadioButton rbtnUploadGroup;

	protected RadioButton rbtnExistingGroup;

	protected TextBox tbExistingUrl;

	protected CheckBox cbDefaultOpenTemplate;

	protected HyperLink aEditTemplate;

	protected HyperLink aCreateTemplate;

	protected InputFormCustomValidator cusValUploadXsn;

	protected InputFormCustomValidator cusValXsnUrl;

	private XmlDocument m_xdCustomXsn;

	protected string m_strXsnLocation;

	protected bool m_fCached = true;

	protected bool m_fOpenByDefault;

	protected string m_strXsnScope;

	protected bool m_fPushdown;

	private SPContentType m_ct;

	private SPContentTypeCollection m_ctc;

	private SPList m_list;

	private string m_ctUrl;

	private static char[] hexDigits = new char[16]
	{
		'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
		'a', 'b', 'c', 'd', 'e', 'f'
	};

	protected string UrlFragment
	{
		get
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (CurrentList == null)
			{
				return "ctype=" + SPHttpUtility.UrlKeyValueEncode(((object)WssContentType.Id/*cast due to .constrained prefix*/).ToString());
			}
			return "ctype=" + SPHttpUtility.UrlKeyValueEncode(((object)WssContentType.Id/*cast due to .constrained prefix*/).ToString()) + "&List=" + CurrentList.ID.ToString();
		}
	}

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			if (CurrentList == null)
			{
				return (SPBasePermissions)264192;
			}
			return (SPBasePermissions)2048;
		}
	}

	protected SPContentType WssContentType
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			if (m_ct == null)
			{
				string text = ((Page)this).Request.QueryString["ctype"];
				SPContentTypeId val = default(SPContentTypeId);
				((SPContentTypeId)(ref val))._002Ector(text);
				m_ct = WssContentTypes[val];
			}
			return m_ct;
		}
	}

	protected SPContentTypeCollection WssContentTypes
	{
		get
		{
			if (m_ctc == null)
			{
				if (CurrentList == null)
				{
					m_ctc = ((UnsecuredLayoutsPageBase)this).Web.ContentTypes;
				}
				else
				{
					m_ctc = CurrentList.ContentTypes;
				}
			}
			return m_ctc;
		}
	}

	protected SPList CurrentList
	{
		get
		{
			if (m_list == null)
			{
				string text = ((Page)this).Request.QueryString["List"];
				if (!string.IsNullOrEmpty(text))
				{
					m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists[new Guid(text)];
				}
			}
			return m_list;
		}
	}

	protected string ContentTypeUrl
	{
		get
		{
			if (m_ctUrl == null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
				m_ctUrl = contextWeb.Url;
				if (CurrentList != null)
				{
					StringBuilder stringBuilder = new StringBuilder(m_ctUrl);
					stringBuilder.Append("/");
					stringBuilder.Append(CurrentList.RootFolder.Url);
					m_ctUrl = stringBuilder.ToString();
				}
			}
			return m_ctUrl;
		}
	}

	protected string PushdownArgs
	{
		get
		{
			if (m_fPushdown)
			{
				return "vstrCtId, vstrContentTypeUrl";
			}
			return "\"\", \"\"";
		}
	}

	protected string VersionId
	{
		get
		{
			string schemaXml = WssContentType.SchemaXml;
			int num = schemaXml.IndexOf("<Fields", StringComparison.Ordinal);
			int num2 = schemaXml.LastIndexOf("</Fields>", StringComparison.Ordinal);
			if (num < 0 || num2 < 0)
			{
				return string.Empty;
			}
			num2 += "</Fields>".Length;
			if (schemaXml[num + "<Fields".Length] != ' ' && schemaXml[num + "<Fields".Length] != '>')
			{
				return string.Empty;
			}
			string s = schemaXml.Substring(num, num2 - num);
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			byte[] bytes = uTF8Encoding.GetBytes(s);
			using MD5 mD = new MD5CryptoServiceProvider();
			byte[] bytes2 = mD.ComputeHash(bytes);
			return ToHexString(bytes2);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		EnsureParse();
		if (!m_fCached)
		{
			rbtnExistingGroup.Checked = true;
		}
		if (m_strXsnLocation != null && CurrentList != null && m_strXsnScope != ((UnsecuredLayoutsPageBase)this).Web.Site.MakeFullUrl(WssContentType.Scope))
		{
			string text = m_strXsnLocation.Substring(m_strXsnLocation.LastIndexOf('/') + 1);
			SPContentType val = WssContentType;
			while (val != null && val.Id != SPBuiltInContentTypeId.System)
			{
				string text2 = ((UnsecuredLayoutsPageBase)this).Web.Url + "/_cts/" + val.Name + "/" + text;
				if (m_strXsnLocation == text2)
				{
					m_strXsnLocation = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + WssContentType.ResourceFolder.Url + "/" + text;
					m_strXsnScope = ((UnsecuredLayoutsPageBase)this).Web.Site.MakeFullUrl(WssContentType.Scope);
					m_fPushdown = true;
					break;
				}
				val = val.Parent;
			}
		}
		tbExistingUrl.Text = m_strXsnLocation;
		cbDefaultOpenTemplate.Checked = m_fOpenByDefault;
	}

	protected void OnSubmit(object o, EventArgs e)
	{
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected O, but got Unknown
		if (!((Page)this).IsValid)
		{
			return;
		}
		bool flag = false;
		EnsureParse();
		if (cbDefaultOpenTemplate.Checked != m_fOpenByDefault)
		{
			m_fOpenByDefault = cbDefaultOpenTemplate.Checked;
			flag = true;
		}
		if (rbtnDefaultGroup.Checked)
		{
			if (m_xdCustomXsn != null && !m_fCached)
			{
				m_fCached = true;
				flag = true;
			}
		}
		else if (rbtnExistingGroup.Checked)
		{
			if (m_strXsnLocation != tbExistingUrl.Text)
			{
				m_strXsnScope = ((UnsecuredLayoutsPageBase)this).Web.Site.MakeFullUrl(WssContentType.Scope);
			}
			m_strXsnLocation = tbExistingUrl.Text;
			m_fCached = false;
			flag = true;
		}
		else if (rbtnUploadGroup.Checked)
		{
			HttpFileCollection files = ((Page)this).Request.Files;
			HttpPostedFile httpPostedFile = files[0];
			if (httpPostedFile.FileName.Length > 0 && httpPostedFile.ContentLength > 0)
			{
				string fileName = httpPostedFile.FileName;
				fileName = fileName.Substring(fileName.LastIndexOf('\\') + 1);
				SPFolder resourceFolder = WssContentType.ResourceFolder;
				byte[] array = new byte[httpPostedFile.ContentLength];
				httpPostedFile.InputStream.Read(array, 0, httpPostedFile.ContentLength);
				SPFile val = resourceFolder.Files.Add(fileName, array, true);
				m_strXsnLocation = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + val.Url;
				m_fCached = false;
				m_fOpenByDefault = cbDefaultOpenTemplate.Checked;
				m_strXsnScope = ((UnsecuredLayoutsPageBase)this).Web.Site.MakeFullUrl(WssContentType.Scope);
				flag = true;
			}
		}
		if (flag)
		{
			string text = "ManageContentType.aspx?" + UrlFragment;
			SPLongOperation val2 = new SPLongOperation((Page)(object)this);
			try
			{
				val2.Begin();
				UpdateContentType();
				val2.End(text, (SPRedirectFlags)5, ((Control)(object)this).Context, (string)null);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		RedirectToPreviousPage();
	}

	protected void OnCancel(object o, EventArgs e)
	{
		RedirectToPreviousPage();
	}

	private void RedirectToPreviousPage()
	{
		SPUtility.Redirect("ManageContentType.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, UrlFragment);
	}

	private void UpdateContentType()
	{
		XmlDocument xmlDocument = BuildCustomXml();
		WssContentType.XmlDocuments.Delete("http://schemas.microsoft.com/office/2006/metadata/customXsn");
		WssContentType.XmlDocuments.Add(xmlDocument);
		if (CurrentList == null)
		{
			WssContentType.Update(true, false);
		}
		else
		{
			WssContentType.Update();
		}
	}

	private void CrackCustomXml(XmlDocument xd)
	{
		XmlNode xmlNode = null;
		string text = null;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xd.NameTable);
		xmlNamespaceManager.AddNamespace("cust", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
		m_strXsnLocation = xd.SelectSingleNode("/cust:customXsn/cust:xsnLocation", xmlNamespaceManager).InnerText;
		xmlNode = xd.SelectSingleNode("/cust:customXsn/cust:cached", xmlNamespaceManager);
		m_fCached = xmlNode != null && xmlNode.InnerText == bool.TrueString;
		text = xd.SelectSingleNode("/cust:customXsn/cust:openByDefault", xmlNamespaceManager).InnerText;
		m_fOpenByDefault = !string.IsNullOrEmpty(text) && text == bool.TrueString;
		m_strXsnScope = xd.SelectSingleNode("/cust:customXsn/cust:xsnScope", xmlNamespaceManager).InnerText;
	}

	private void EnsureParse()
	{
		if (m_xdCustomXsn == null)
		{
			string text = WssContentType.XmlDocuments["http://schemas.microsoft.com/office/2006/metadata/customXsn"];
			if (!string.IsNullOrEmpty(text))
			{
				m_xdCustomXsn = new XmlDocument();
				using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				m_xdCustomXsn.Load(xmlTextReader);
			}
		}
		if (m_xdCustomXsn != null)
		{
			CrackCustomXml(m_xdCustomXsn);
		}
	}

	private XmlDocument BuildCustomXml()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "customXsn", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
		xmlDocument.AppendChild(xmlNode);
		XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "xsnLocation", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
		xmlNode.AppendChild(xmlNode2);
		XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Text, "xsnLocationText", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
		xmlNode3.Value = m_strXsnLocation;
		xmlNode2.AppendChild(xmlNode3);
		xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "cached", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
		xmlNode.AppendChild(xmlNode2);
		xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Text, "cachedText", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
		xmlNode3.Value = m_fCached.ToString();
		xmlNode2.AppendChild(xmlNode3);
		xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "openByDefault", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
		xmlNode.AppendChild(xmlNode2);
		xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Text, "openByDefaultText", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
		xmlNode3.Value = m_fOpenByDefault.ToString();
		xmlNode2.AppendChild(xmlNode3);
		xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "xsnScope", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
		xmlNode.AppendChild(xmlNode2);
		xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Text, "xsnScopeText", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
		xmlNode3.Value = m_strXsnScope;
		xmlNode2.AppendChild(xmlNode3);
		return xmlDocument;
	}

	private static string ToHexString(byte[] bytes)
	{
		char[] array = new char[bytes.Length * 2];
		for (int i = 0; i < bytes.Length; i++)
		{
			int num = bytes[i];
			array[i * 2] = hexDigits[num >> 4];
			array[i * 2 + 1] = hexDigits[num & 0xF];
		}
		return new string(array);
	}

	protected void CusValUploadXsn_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		CustomValidator customValidator = (CustomValidator)sender;
		HtmlInputFile htmlInputFile = (HtmlInputFile)customValidator.FindControl(customValidator.ControlToValidate);
		try
		{
			Uri uri = new Uri(e.Value);
			e.IsValid = uri.IsFile || uri.IsUnc;
		}
		catch (ArgumentNullException)
		{
			e.IsValid = false;
		}
		catch (UriFormatException)
		{
			string fileName = Path.GetFileName(e.Value);
			if (fileName != e.Value)
			{
				e.IsValid = false;
			}
		}
		if (e.IsValid && (htmlInputFile.PostedFile == null || htmlInputFile.PostedFile.ContentLength == 0))
		{
			e.IsValid = false;
		}
	}

	protected void CusValXsnUrl_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		try
		{
			Uri uri = new Uri(e.Value);
			string text = uri.Scheme.ToLower(CultureInfo.InvariantCulture);
			e.IsValid = uri.IsUnc || text == Uri.UriSchemeHttp || text == Uri.UriSchemeHttps || text == "urn";
		}
		catch (ArgumentNullException)
		{
			e.IsValid = false;
		}
		catch (UriFormatException)
		{
			e.IsValid = false;
		}
	}
}
