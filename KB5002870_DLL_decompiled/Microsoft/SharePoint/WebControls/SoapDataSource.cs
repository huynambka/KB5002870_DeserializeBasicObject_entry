using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SoapDataSource : BaseXmlDataSource, IDataSource, ISSOProcessorProvider
{
	private class SOAPDDSErrors
	{
		internal const string ONLYONEAUTH = "Only one authentication element is allowed in the header.";

		internal const string ONLYSUPPORTBASICAUTH = "Only basic authentication method is supported.";

		internal const string NOTPASSTHROUGHQUERY = "This query is not a passthrough query";

		internal const string NOTPASSTHROUGHUPDATE = "This query is not a passthrough update";

		internal const string PARAMETERMISSING = "Some parameter is missing in the passthrough query";

		internal const string ELMMISSING = "The '{0}' parameter is missing in the passthrough query";

		internal const string INVALIDXMLVERSION = "Invalid <?xml ... ?> version string in the response";

		internal const string ELMDUPLICATE = "Duplicate element '{0}' found in the passthrough query. Only one instance of this element is allowed.";

		internal const string INVALIDELEM = "{0} is an invalid element in the passthrough query";

		internal const string INVALIDPROXYELEM = "{0} is an invalid element in the proxy element";
	}

	public const string SZVersionEncodingScheme = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\n";

	public const string SZVersionEncodingStart = "<?xml";

	public const string SZVersionEncodingEnd = "?>";

	private SoapCommand _selectCommand = new SoapCommand();

	private SoapCommand _insertCommand = new SoapCommand();

	private SoapCommand _updateCommand = new SoapCommand();

	private SoapCommand _deleteCommand = new SoapCommand();

	private string _authType;

	private string _authName;

	private string _authPassword;

	private ParameterCollection _authenticationParameters;

	private string _wsdlPath;

	public string SelectUrl
	{
		get
		{
			return _selectCommand.Url;
		}
		set
		{
			_selectCommand.Url = value;
		}
	}

	public string InsertUrl
	{
		get
		{
			return _insertCommand.Url;
		}
		set
		{
			_insertCommand.Url = value;
		}
	}

	public string UpdateUrl
	{
		get
		{
			return _updateCommand.Url;
		}
		set
		{
			_updateCommand.Url = value;
		}
	}

	public string DeleteUrl
	{
		get
		{
			return _deleteCommand.Url;
		}
		set
		{
			_deleteCommand.Url = value;
		}
	}

	public string SelectAction
	{
		get
		{
			return _selectCommand.Action;
		}
		set
		{
			_selectCommand.Action = value;
		}
	}

	public string InsertAction
	{
		get
		{
			return _insertCommand.Action;
		}
		set
		{
			_insertCommand.Action = value;
		}
	}

	public string UpdateAction
	{
		get
		{
			return _updateCommand.Action;
		}
		set
		{
			_updateCommand.Action = value;
		}
	}

	public string DeleteAction
	{
		get
		{
			return _deleteCommand.Action;
		}
		set
		{
			_deleteCommand.Action = value;
		}
	}

	public string SelectPort
	{
		get
		{
			return _selectCommand.Port;
		}
		set
		{
			_selectCommand.Port = value;
		}
	}

	public string InsertPort
	{
		get
		{
			return _insertCommand.Port;
		}
		set
		{
			_insertCommand.Port = value;
		}
	}

	public string UpdatePort
	{
		get
		{
			return _updateCommand.Port;
		}
		set
		{
			_updateCommand.Port = value;
		}
	}

	public string DeletePort
	{
		get
		{
			return _deleteCommand.Port;
		}
		set
		{
			_deleteCommand.Port = value;
		}
	}

	public string SelectServiceName
	{
		get
		{
			return _selectCommand.ServiceName;
		}
		set
		{
			_selectCommand.ServiceName = value;
		}
	}

	public string InsertServiceName
	{
		get
		{
			return _insertCommand.ServiceName;
		}
		set
		{
			_insertCommand.ServiceName = value;
		}
	}

	public string UpdateServiceName
	{
		get
		{
			return _updateCommand.ServiceName;
		}
		set
		{
			_updateCommand.ServiceName = value;
		}
	}

	public string DeleteServiceName
	{
		get
		{
			return _deleteCommand.ServiceName;
		}
		set
		{
			_deleteCommand.ServiceName = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string SelectCommand
	{
		get
		{
			return _selectCommand.Envelope;
		}
		set
		{
			_selectCommand.Envelope = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string InsertCommand
	{
		get
		{
			return _insertCommand.Envelope;
		}
		set
		{
			_insertCommand.Envelope = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string UpdateCommand
	{
		get
		{
			return _updateCommand.Envelope;
		}
		set
		{
			_updateCommand.Envelope = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string DeleteCommand
	{
		get
		{
			return _deleteCommand.Envelope;
		}
		set
		{
			_deleteCommand.Envelope = value;
		}
	}

	public string AuthType
	{
		get
		{
			return _authType;
		}
		set
		{
			_authType = value;
		}
	}

	public string AuthUserName
	{
		get
		{
			return _authName;
		}
		set
		{
			_authName = value;
		}
	}

	public string AuthPassword
	{
		get
		{
			return _authPassword;
		}
		set
		{
			_authPassword = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection SelectParameters
	{
		get
		{
			if (_selectCommand.Parameters == null)
			{
				_selectCommand.Parameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)_selectCommand.Parameters).TrackViewState();
				}
			}
			return _selectCommand.Parameters;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection UpdateParameters
	{
		get
		{
			if (_updateCommand.Parameters == null)
			{
				_updateCommand.Parameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)_updateCommand.Parameters).TrackViewState();
				}
			}
			return _updateCommand.Parameters;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection InsertParameters
	{
		get
		{
			if (_insertCommand.Parameters == null)
			{
				_insertCommand.Parameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)_insertCommand.Parameters).TrackViewState();
				}
			}
			return _insertCommand.Parameters;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection DeleteParameters
	{
		get
		{
			if (_deleteCommand.Parameters == null)
			{
				_deleteCommand.Parameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)_deleteCommand.Parameters).TrackViewState();
				}
			}
			return _deleteCommand.Parameters;
		}
	}

	public ParameterCollection AuthenticationParameters
	{
		get
		{
			if (_authenticationParameters == null)
			{
				_authenticationParameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)_authenticationParameters).TrackViewState();
				}
			}
			return _authenticationParameters;
		}
	}

	public string WsdlPath
	{
		get
		{
			return _wsdlPath;
		}
		set
		{
			_wsdlPath = value;
		}
	}

	event EventHandler IDataSource.DataSourceChanged
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		add
		{
			((IHierarchicalDataSource)this).DataSourceChanged += value;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		remove
		{
			((IHierarchicalDataSource)this).DataSourceChanged -= value;
		}
	}

	public SoapDataSource()
	{
		ULS.SendTraceTag(588870350u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SoapDataSource: Confirm usage to deprecate SoapDataSource");
	}

	protected override string FetchData(string requestUrl)
	{
		return ExecuteInternal(_selectCommand);
	}

	private string GetResponseString(SoapCommand currentSoapCommand)
	{
		Stream stream = null;
		Stream stream2 = null;
		WebResponse webResponse = null;
		StreamReader streamReader = null;
		string text = null;
		SPSite spsite = null;
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		StringBuilder stringBuilder = new StringBuilder("");
		stringBuilder.Append("<?xml version=\"1.0\" encoding=\"utf-8\" ?>\n").Append(doParamReplacement(currentSoapCommand));
		byte[] bytes = uTF8Encoding.GetBytes(stringBuilder.ToString());
		try
		{
			ULS.SendTraceTag(588870349u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SoapDataSource: confirm usage SoapDataSource.GetResponseString");
			HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(new Uri(currentSoapCommand.Url), SPContext.Current);
			if (AuthType != null && AuthType.CompareTo("Basic") == 0)
			{
				string text2 = null;
				string userName = AuthUserName;
				if (AuthUserName.IndexOf('\\') != -1)
				{
					string[] array = AuthUserName.Split('\\');
					text2 = array[0];
					userName = array[1];
				}
				NetworkCredential credentials = ((text2 != null) ? new NetworkCredential(userName, AuthPassword, text2) : new NetworkCredential(userName, AuthPassword));
				httpWebRequest.Credentials = credentials;
			}
			else
			{
				bool flag = false;
				if (AllowAuthenticatedExternalDataSource())
				{
					flag = true;
				}
				else
				{
					try
					{
						flag = SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, currentSoapCommand.Url);
					}
					catch
					{
						flag = false;
					}
				}
				httpWebRequest.UseDefaultCredentials = flag;
			}
			httpWebRequest.Method = "POST";
			httpWebRequest.Timeout = BaseXmlDataSource.GetAdminSettings(out spsite).RequestTimeout * 1000;
			httpWebRequest.ContentType = "text/xml; charset=utf-8";
			httpWebRequest.ContentLength = bytes.Length;
			httpWebRequest.Headers.Add("SOAPAction", currentSoapCommand.Action);
			stream2 = httpWebRequest.GetRequestStream();
			stream2.Write(bytes, 0, bytes.Length);
			stream2.Close();
			webResponse = httpWebRequest.GetResponse();
			stream = webResponse.GetResponseStream();
			streamReader = new StreamReader(stream);
			text = streamReader.ReadToEnd();
			webResponse.Close();
			return text;
		}
		catch (Exception)
		{
			stream2?.Close();
			webResponse?.Close();
			throw;
		}
		finally
		{
			spsite?.Close();
		}
	}

	private string ExecuteInternal(SoapCommand currentSoapCommand)
	{
		string text = null;
		text = GetResponseString(currentSoapCommand);
		int num = text.IndexOf('<');
		if (num != -1 && text.IndexOf("<?xml", num, "<?xml".Length) == num)
		{
			int num2 = text.IndexOf("?>", 0);
			if (num2 == -1)
			{
				throw new Exception(string.Format(BaseXmlDataSource.FormatProvider, "Invalid <?xml ... ?> version string in the response"));
			}
			text = text.Remove(0, num2 + "?>".Length);
		}
		return text;
	}

	private void DecodeAndReplaceParams(XmlNode currNode, ParameterCollection paramList, IOrderedDictionary namesAndValues)
	{
		if (currNode.HasChildNodes)
		{
			for (int i = 0; i < currNode.ChildNodes.Count; i++)
			{
				DecodeAndReplaceParams(currNode.ChildNodes[i], paramList, namesAndValues);
			}
			return;
		}
		if (paramList == null)
		{
			currNode.ParentNode.InnerXml = SPStringUtility.DecodeFriendly(currNode.InnerText);
			return;
		}
		string text = currNode.InnerText;
		int num = 0;
		int num2 = text.IndexOf('{', num);
		while (-1 != num2)
		{
			string text2 = text.Substring(0, num) + SPStringUtility.DecodeFriendly(text.Substring(num, num2 - num));
			text = text2 + text.Substring(num2);
			num2 = text2.Length;
			num = text.IndexOf('}', num2);
			if (-1 == num)
			{
				throw new Exception(string.Format(BaseXmlDataSource.FormatProvider, "The '{0}' parameter is missing in the passthrough query", new object[1] { "}" }));
			}
			string text3 = text.Substring(num2 + 1, num - num2 - 1);
			if (paramList[text3] != null)
			{
				string text4 = namesAndValues[text3].ToString();
				text = text.Substring(0, num2) + text4 + text.Substring(num + 1);
				num = num2 + text4.Length;
				num2 = text.IndexOf('{', num);
				continue;
			}
			throw new Exception(string.Format(BaseXmlDataSource.FormatProvider, "The '{0}' parameter is missing in the passthrough query", new object[1] { text3 }));
		}
		text = text.Substring(0, num) + SPStringUtility.DecodeFriendly(text.Substring(num));
		currNode.ParentNode.InnerXml = text;
	}

	private string doParamReplacement(SoapCommand currentSoapCommand)
	{
		string envelope = currentSoapCommand.Envelope;
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(envelope)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
		XmlNode xmlNode = xmlDocument.DocumentElement.SelectSingleNode("//soap:Body", xmlNamespaceManager);
		XmlNode firstChild = xmlNode.FirstChild;
		DecodeAndReplaceParams(firstChild, currentSoapCommand.Parameters, (currentSoapCommand.Parameters != null) ? currentSoapCommand.Parameters.GetValues(HttpContext.Current, this) : null);
		return xmlDocument.OuterXml;
	}

	public int Insert()
	{
		ExecuteInternal(_insertCommand);
		return 0;
	}

	public int Update()
	{
		ExecuteInternal(_updateCommand);
		return 0;
	}

	public int Delete()
	{
		ExecuteInternal(_deleteCommand);
		return 0;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override HierarchicalDataSourceView GetHierarchicalView(string viewName)
	{
		return new SoapDataSourceView(this, viewName);
	}

	public bool ProcessSSO(ref string domainName, ref string userName, ref string password)
	{
		try
		{
			string authType = AuthType;
			if (!string.IsNullOrEmpty(authType) && string.Compare(authType, 0, "sso:", 0, 4, ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				string ssoAppId = authType.Substring(4, authType.Length - 4);
				SsoHelper ssoHelper = new SsoHelper();
				string userName2;
				string password2;
				bool ssoCredentials = ssoHelper.GetSsoCredentials(ssoAppId, out userName2, out password2);
				if (!ssoCredentials)
				{
					AuthUserName = userName2;
					AuthPassword = password2;
				}
				else
				{
					string[] array = userName2.ToString().Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length != 2)
					{
						return false;
					}
					domainName = array[0];
					userName = array[1];
					password = password2;
				}
				return ssoCredentials;
			}
		}
		catch (NeedSsoCredentialsException)
		{
			throw;
		}
		catch (NeedHybridSsoCredentialsException)
		{
			throw;
		}
		catch
		{
		}
		return false;
	}
}
