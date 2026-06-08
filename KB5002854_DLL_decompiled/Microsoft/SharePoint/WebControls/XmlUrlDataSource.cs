using System;
using System.Collections;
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
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class XmlUrlDataSource : BaseXmlDataSource, IDataSource, ICloneable, ISSOProcessorProvider
{
	private string _method = "GET";

	private ParameterCollection _methodParameters;

	private ParameterCollection _insertParameters;

	private ParameterCollection _updateParameters;

	private ParameterCollection _deleteParameters;

	private IOrderedDictionary _currentCollection;

	private string _insertCommand;

	private string _updateCommand;

	private string _deleteCommand;

	private string _authType;

	private string _authName;

	private string _authPassword;

	public string DeleteCommand
	{
		get
		{
			return _deleteCommand;
		}
		set
		{
			_deleteCommand = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection DeleteParameters
	{
		get
		{
			if (_deleteParameters == null)
			{
				_deleteParameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)_deleteParameters).TrackViewState();
				}
			}
			return _deleteParameters;
		}
	}

	public string HttpMethod
	{
		get
		{
			return _method;
		}
		set
		{
			if (string.Compare("GET", value) == 0 || string.Compare("POST", value) == 0)
			{
				_method = value;
			}
		}
	}

	public string InsertCommand
	{
		get
		{
			return _insertCommand;
		}
		set
		{
			_insertCommand = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection InsertParameters
	{
		get
		{
			if (_insertParameters == null)
			{
				_insertParameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)_insertParameters).TrackViewState();
				}
			}
			return _insertParameters;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection SelectParameters
	{
		get
		{
			if (_methodParameters == null)
			{
				_methodParameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)_methodParameters).TrackViewState();
				}
			}
			return _methodParameters;
		}
	}

	public string SelectCommand
	{
		get
		{
			return base.XmlDocPath;
		}
		set
		{
			base.XmlDocPath = value;
		}
	}

	public string UpdateCommand
	{
		get
		{
			return _updateCommand;
		}
		set
		{
			_updateCommand = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection UpdateParameters
	{
		get
		{
			if (_updateParameters == null)
			{
				_updateParameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)_updateParameters).TrackViewState();
				}
			}
			return _updateParameters;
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

	protected override bool AppendUserNameToCacheKey
	{
		get
		{
			if (AuthType == null || AuthType.Equals("None"))
			{
				return false;
			}
			return true;
		}
	}

	object ICloneable.Clone()
	{
		XmlUrlDataSource xmlUrlDataSource = new XmlUrlDataSource();
		xmlUrlDataSource.CacheDuration = CacheDuration;
		xmlUrlDataSource.ErrorCacheDuration = ErrorCacheDuration;
		xmlUrlDataSource.CacheExpirationPolicy = CacheExpirationPolicy;
		xmlUrlDataSource.CacheKeyDependency = CacheKeyDependency;
		xmlUrlDataSource.EnableCaching = EnableCaching;
		xmlUrlDataSource.XPath = base.XPath;
		foreach (Parameter dataFileParameter in base.DataFileParameters)
		{
			xmlUrlDataSource.DataFileParameters.Add(dataFileParameter);
		}
		xmlUrlDataSource.DeleteCommand = DeleteCommand;
		xmlUrlDataSource.InsertCommand = InsertCommand;
		xmlUrlDataSource.UpdateCommand = UpdateCommand;
		xmlUrlDataSource.SelectCommand = SelectCommand;
		xmlUrlDataSource.HttpMethod = HttpMethod;
		xmlUrlDataSource.AuthType = AuthType;
		xmlUrlDataSource.AuthUserName = AuthUserName;
		xmlUrlDataSource.AuthPassword = AuthPassword;
		foreach (Parameter selectParameter in SelectParameters)
		{
			xmlUrlDataSource.SelectParameters.Add(selectParameter);
		}
		foreach (Parameter updateParameter in UpdateParameters)
		{
			xmlUrlDataSource.UpdateParameters.Add(updateParameter);
		}
		foreach (Parameter insertParameter in InsertParameters)
		{
			xmlUrlDataSource.InsertParameters.Add(insertParameter);
		}
		foreach (Parameter deleteParameter in DeleteParameters)
		{
			xmlUrlDataSource.DeleteParameters.Add(deleteParameter);
		}
		return xmlUrlDataSource;
	}

	protected override string UseDataFileParameters()
	{
		if (base.DataFileParameters.Count == 0)
		{
			return base.XmlDocPath;
		}
		if (base.DataFileParameters.Count == 1)
		{
			IOrderedDictionary values = base.DataFileParameters.GetValues(Context, this);
			if (values == null)
			{
				return SelectCommand;
			}
			return (string)values[0];
		}
		if (base.DataFileParameters.Count > 1)
		{
			return string.Empty;
		}
		return string.Empty;
	}

	public void SetForSelect()
	{
		_currentCollection = SelectParameters.GetValues(Context, this);
	}

	internal void Insert(IOrderedDictionary values, XmlNamespaceManager manager)
	{
		if (values == null)
		{
			values = SetCurrentCollectionValues(InsertParameters);
		}
		_currentCollection = values;
		Execute(InsertCommand);
	}

	internal void Update(IOrderedDictionary values, XmlNamespaceManager manager)
	{
		if (values == null)
		{
			values = SetCurrentCollectionValues(UpdateParameters);
		}
		_currentCollection = values;
		Execute(UpdateCommand);
	}

	internal void Delete(IOrderedDictionary values, XmlNamespaceManager manager)
	{
		if (values == null)
		{
			values = SetCurrentCollectionValues(DeleteParameters);
		}
		_currentCollection = values;
		Execute(DeleteCommand);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override HierarchicalDataSourceView GetHierarchicalView(string viewName)
	{
		return new XmlUrlHierarchicalDataSourceView(this, viewName);
	}

	protected override string FetchData(string requestUrl)
	{
		string empty = string.Empty;
		SPSite spsite = null;
		if (_currentCollection == null)
		{
			SetForSelect();
		}
		string text = BuildArguments();
		if (HttpMethod == "GET" && !string.IsNullOrEmpty(text))
		{
			requestUrl += "?";
			requestUrl += text;
		}
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(new Uri(requestUrl), SPContext.Current);
			httpWebRequest.Timeout = BaseXmlDataSource.GetAdminSettings(out spsite).RequestTimeout * 1000;
			if (AuthType != null && AuthType.CompareTo("Basic") == 0)
			{
				string text2 = null;
				string text3 = AuthUserName;
				if (text3.IndexOf('\\') != -1)
				{
					string[] array = text3.Split('\\');
					text2 = array[0];
					text3 = array[1];
				}
				NetworkCredential credentials = ((text2 != null) ? new NetworkCredential(text3, AuthPassword, text2) : new NetworkCredential(text3, AuthPassword));
				httpWebRequest.Credentials = credentials;
			}
			else if ((AuthType != null && AuthType.CompareTo("None") == 0) || !AllowAuthenticatedExternalDataSource())
			{
				httpWebRequest.UseDefaultCredentials = false;
			}
			else
			{
				httpWebRequest.UseDefaultCredentials = true;
			}
			httpWebRequest.Method = HttpMethod;
			if (HttpMethod == "POST")
			{
				httpWebRequest.ContentType = "application/x-www-form-urlencoded";
				if (text == null)
				{
					text = string.Empty;
				}
				byte[] bytes = Encoding.UTF8.GetBytes(text);
				httpWebRequest.ContentLength = bytes.Length;
				Stream requestStream = httpWebRequest.GetRequestStream();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Close();
			}
			WebResponse response = httpWebRequest.GetResponse();
			Stream responseStream = response.GetResponseStream();
			int num = 4096;
			byte[] array2 = new byte[num];
			int num2 = 0;
			while (true)
			{
				int num3 = responseStream.Read(array2, num2, num - num2);
				if (num3 == 0)
				{
					break;
				}
				num2 += num3;
				if (num2 == num)
				{
					num *= 2;
					byte[] array3 = new byte[num];
					array2.CopyTo(array3, 0);
					array2 = array3;
				}
			}
			responseStream.Close();
			MemoryStream input = new MemoryStream(array2, 0, num2);
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			XmlSecureResolver xmlResolver = new XmlSecureResolver(new XmlUrlResolver(), requestUrl);
			xmlTextReader.XmlResolver = xmlResolver;
			XmlReader xmlReader = XmlReader.Create(xmlTextReader, xmlReaderSettings);
			do
			{
				xmlReader.Read();
			}
			while (xmlReader.NodeType != XmlNodeType.Element);
			Encoding encoding = xmlTextReader.Encoding;
			xmlReader.Close();
			input = new MemoryStream(array2, 0, num2);
			StreamReader streamReader = ((encoding != null) ? new StreamReader(input, encoding) : new StreamReader(input));
			empty = streamReader.ReadToEnd();
			streamReader.Close();
			return empty;
		}
		catch (WebException lastException)
		{
			base.LastException = lastException;
			return string.Empty;
		}
		finally
		{
			spsite?.Close();
		}
	}

	private string BuildArguments()
	{
		IOrderedDictionary currentCollection = _currentCollection;
		StringBuilder stringBuilder = new StringBuilder();
		if (currentCollection != null)
		{
			foreach (DictionaryEntry item in currentCollection)
			{
				string stringToEscape = (string)item.Key;
				object value = item.Value;
				if (value != null)
				{
					stringBuilder.Append(Uri.EscapeDataString(stringToEscape) + "=" + Uri.EscapeDataString(value.ToString()) + "&");
				}
				else
				{
					stringBuilder.Append(Uri.EscapeDataString(stringToEscape) + "&");
				}
			}
			if (stringBuilder.Length == 0)
			{
				return null;
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		return stringBuilder.ToString();
	}

	private IOrderedDictionary SetCurrentCollectionValues(ParameterCollection parameters)
	{
		IOrderedDictionary values = parameters.GetValues(Context, this);
		IOrderedDictionary orderedDictionary = new OrderedDictionary();
		foreach (DictionaryEntry item in values)
		{
			string name = (string)item.Key;
			object obj = item.Value;
			Parameter parameter = parameters[name];
			if (parameter != null)
			{
				TypeCode type = parameter.Type;
				if (type == TypeCode.DBNull)
				{
					obj = DBNull.Value;
				}
				else if (obj != null && type != TypeCode.Object)
				{
					obj = Convert.ChangeType(obj, type, CultureInfo.CurrentCulture);
				}
			}
			string key = parameter.Name;
			int num = 1;
			while (orderedDictionary.Contains(key))
			{
				key = parameter.Name + num.ToString(CultureInfo.InvariantCulture);
				num++;
			}
			orderedDictionary.Add(parameter.Name, obj);
		}
		return orderedDictionary;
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
		catch
		{
		}
		return false;
	}
}
