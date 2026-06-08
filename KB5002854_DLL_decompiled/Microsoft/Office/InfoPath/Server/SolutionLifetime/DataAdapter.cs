using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class DataAdapter : IBinarySerializable, IDataAdapterInformation
{
	internal enum CreateAdapterMode
	{
		Query,
		Submit,
		QueryOrSubmit
	}

	internal const string DataAdapterUserAgent = "InfoPathDA";

	protected Solution _solution;

	protected static XmlNamespaceManager _udcNamespaceManager = CreateUdcNamespaceManager();

	protected string _dclBaseUrl;

	protected string _dclRelativeUrl;

	protected DclConnectionLinkType _dclLinkType;

	internal Solution Solution => _solution;

	public abstract string Name { get; }

	public abstract DataAdapterKind Kind { get; }

	internal virtual string UdcType => string.Empty;

	public bool IsDcl
	{
		get
		{
			if (!string.IsNullOrEmpty(_dclBaseUrl))
			{
				return !string.IsNullOrEmpty(_dclRelativeUrl);
			}
			return false;
		}
	}

	internal bool IsDclRelativeLink
	{
		get
		{
			if (IsDcl)
			{
				return _dclLinkType == DclConnectionLinkType.Relative;
			}
			return false;
		}
	}

	internal bool IsDclStoreLink
	{
		get
		{
			if (IsDcl)
			{
				return _dclLinkType == DclConnectionLinkType.Store;
			}
			return false;
		}
	}

	internal string DclBaseUrl => _dclBaseUrl;

	internal static XmlNamespaceManager UdcNamespaceNamager => _udcNamespaceManager;

	public string UdcLocation => ConstructUdcUrl(SiteAndWebCache.Fetch().EnsureRequestSite()).ToString();

	public string SubmitErrorMessage => Solution.DataAdapters.SubmitErrorMessage;

	public string DisplayValue => Solution.Information.SolutionId.DisplayValue;

	internal static DataAdapter[] CreateDataAdapter(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution, CreateAdapterMode mode)
	{
		DataAdapter[] array = new DataAdapter[1];
		string localName = dataAdapterNode.LocalName;
		bool flag = dataAdapterNode.GetAttribute("queryAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		bool flag2 = dataAdapterNode.GetAttribute("submitAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		switch (localName)
		{
		case "webServiceAdapter":
		{
			XPathNavigator xPathNavigator = dataAdapterNode.Clone();
			xPathNavigator.MoveToParent();
			if (flag2 || xPathNavigator.LocalName.Equals("submit", StringComparison.OrdinalIgnoreCase))
			{
				array[0] = new DataAdapterWebServiceSubmit();
			}
			else if (flag || xPathNavigator.LocalName.Equals("query", StringComparison.OrdinalIgnoreCase))
			{
				array[0] = new DataAdapterWebServiceQuery();
			}
			else
			{
				solution.ConverterLog.Add(ConverterLogId.DataAdapterConversionErrorInvalidDefaultQuerySubmit, ConverterLogLocation.Manifest(dataAdapterNode));
			}
			break;
		}
		case "xmlFileAdapter":
			array[0] = new DataAdapterXmlFile();
			break;
		case "emailAdapter":
			array[0] = new DataAdapterEmail();
			break;
		case "submitToHostAdapter":
			array[0] = new AdapterSubmitToHost();
			break;
		case "adoAdapter":
			if (mode == CreateAdapterMode.Submit)
			{
				solution.ConverterLog.Add(ConverterLogId.DataAdapterDatabaseSubmitNotSupported, ConverterLogLocation.Manifest(dataAdapterNode));
			}
			else
			{
				array[0] = new DataAdapterDatabaseQuery();
			}
			break;
		case "sharepointListAdapter":
			array[0] = new DataAdapterSharepointListQuery();
			break;
		case "davAdapter":
			array[0] = new DataAdapterSharePointDav();
			break;
		case "useHttpHandler":
			array[0] = new DataAdapterHttpSubmit();
			break;
		case "sharepointListAdapterRW":
			if (flag2 && flag && mode == CreateAdapterMode.QueryOrSubmit)
			{
				array = new DataAdapter[2];
			}
			CreateSharepointListAdapterRW(array, mode, flag2, flag);
			break;
		case "bdcAdapter":
			if (flag2 && flag && mode == CreateAdapterMode.QueryOrSubmit)
			{
				array = new DataAdapter[2]
				{
					new DataAdapterBdcQuery(),
					new DataAdapterBdcSubmit()
				};
			}
			break;
		default:
			ULS.ShipAssertTag(1831941994u, ULSCat.msoulscat_formservices_runtime_dataconnections, false, "NYI: unhandled adapter type", localName);
			solution.ConverterLog.Add(ConverterLogId.DataAdapterConversionErrorNotSupported, ConverterLogLocation.Manifest(dataAdapterNode));
			break;
		}
		DataAdapter[] array2 = array;
		foreach (DataAdapter dataAdapter in array2)
		{
			dataAdapter.Parse(dataAdapterNode, serverConfigNode, solutionNamespaceManager, solution);
		}
		return array;
	}

	private static void CreateSharepointListAdapterRW(DataAdapter[] dataAdapters, CreateAdapterMode mode, bool submitAllowed, bool queryAllowed)
	{
		if (submitAllowed && queryAllowed && mode == CreateAdapterMode.QueryOrSubmit)
		{
			dataAdapters[0] = new DataAdapterListDataProvider();
			dataAdapters[1] = new DataAdapterListDataProviderSubmit("Main submit connection");
		}
		else if (queryAllowed && (mode == CreateAdapterMode.Query || mode == CreateAdapterMode.QueryOrSubmit))
		{
			dataAdapters[0] = new DataAdapterListDataProvider();
		}
		else if (submitAllowed && (mode == CreateAdapterMode.Submit || mode == CreateAdapterMode.QueryOrSubmit))
		{
			dataAdapters[0] = new DataAdapterListDataProviderSubmit("Main submit connection");
		}
	}

	internal static DataAdapter CreateDataAdapter(string typeName, EnhancedBinaryReader reader, Solution solution)
	{
		if (typeof(DataAdapterWebServiceQuery).Name == typeName)
		{
			return new DataAdapterWebServiceQuery(solution, reader);
		}
		if (typeof(DataAdapterWebServiceSubmit).Name == typeName)
		{
			return new DataAdapterWebServiceSubmit(solution, reader);
		}
		if (typeof(DataAdapterEmail).Name == typeName)
		{
			return new DataAdapterEmail(solution, reader);
		}
		if (typeof(DataAdapterXmlFile).Name == typeName)
		{
			return new DataAdapterXmlFile(solution, reader);
		}
		if (typeof(DataAdapterSharepointListQuery).Name == typeName)
		{
			return new DataAdapterSharepointListQuery(solution, reader);
		}
		if (typeof(DataAdapterDatabaseQuery).Name == typeName)
		{
			return new DataAdapterDatabaseQuery(solution, reader);
		}
		if (typeof(DataAdapterSharePointDav).Name == typeName)
		{
			return new DataAdapterSharePointDav(solution, reader);
		}
		if (typeof(DataAdapterHttpSubmit).Name == typeName)
		{
			return new DataAdapterHttpSubmit(solution, reader);
		}
		if (typeof(AdapterSubmitToHost).Name == typeName)
		{
			return new AdapterSubmitToHost(solution, reader);
		}
		if (typeName.Equals("DataAdapterListDataProvider", StringComparison.OrdinalIgnoreCase))
		{
			return CreateDataAdapterListDataProvider(solution, reader);
		}
		if (typeName.Equals("DataAdapterListDataProviderSubmit", StringComparison.OrdinalIgnoreCase))
		{
			return CreateDataAdapterListDataProviderSubmit(solution, reader);
		}
		if (typeof(DataAdapterBdcQuery).Name == typeName)
		{
			return new DataAdapterBdcQuery(solution, reader);
		}
		if (typeof(DataAdapterBdcSubmit).Name == typeName)
		{
			return new DataAdapterBdcSubmit(solution, reader);
		}
		ULS.ShipAssertTag(1831941996u, ULSCat.msoulscat_formservices_runtime, false, "Unknonw type of adapter:" + typeName);
		throw new NotImplementedException();
	}

	private static DataAdapter CreateDataAdapterListDataProvider(Solution solution, EnhancedBinaryReader reader)
	{
		return new DataAdapterListDataProvider(solution, reader);
	}

	private static DataAdapter CreateDataAdapterListDataProviderSubmit(Solution solution, EnhancedBinaryReader reader)
	{
		return new DataAdapterListDataProviderSubmit(solution, reader);
	}

	internal abstract void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution);

	internal abstract Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document);

	internal DataAdapter()
	{
	}

	public abstract void Serialize(EnhancedBinaryWriter writer);

	internal abstract void Deserialize(EnhancedBinaryReader reader);

	protected void BaseSerialize(EnhancedBinaryWriter writer)
	{
		writer.WriteStringOrNull(_dclBaseUrl);
		writer.WriteStringOrNull(_dclRelativeUrl);
		writer.Write((int)_dclLinkType);
	}

	protected void BaseDeserialize(EnhancedBinaryReader reader)
	{
		_dclBaseUrl = reader.ReadStringOrNull();
		_dclRelativeUrl = reader.ReadStringOrNull();
		_dclLinkType = (DclConnectionLinkType)reader.ReadInt32();
	}

	protected static void EnsureSubmitCustomMessage(DataAdapterException dataAdapterException, DataAdapter dataAdapter)
	{
		dataAdapterException.Type = DataAdapterExceptionType.UseSubmitErrorMessage;
	}

	protected void ReadDclInformation(XPathNavigator serverConfigNode, string adapterExtTagName, XmlNamespaceManager solutionNamespaceManager)
	{
		if (serverConfigNode == null)
		{
			return;
		}
		string text = null;
		text = ((!(adapterExtTagName == "xsf2:useHttpHandlerExtension")) ? string.Format(CultureInfo.InvariantCulture, "{0}[@ref={1}]/xsf2:connectoid", new object[2]
		{
			adapterExtTagName,
			XPathPrintVisitor.EscapeQuotesForXPath(Name)
		}) : string.Format(CultureInfo.InvariantCulture, "{0}/xsf2:connectoid", new object[1] { adapterExtTagName }));
		XPathNavigator xPathNavigator = serverConfigNode.SelectSingleNode(text, solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			string attribute = xPathNavigator.GetAttribute("connectionLinkType", string.Empty);
			_dclLinkType = ((attribute == "store") ? DclConnectionLinkType.Store : DclConnectionLinkType.Relative);
			_dclBaseUrl = xPathNavigator.GetAttribute("siteCollection", string.Empty);
			_dclRelativeUrl = xPathNavigator.GetAttribute("source", string.Empty);
			if (string.IsNullOrEmpty(attribute) || string.IsNullOrEmpty(_dclBaseUrl) || string.IsNullOrEmpty(_dclRelativeUrl))
			{
				_solution.ConverterLog.Add(ConverterLogId.EmptyDclValue, ConverterLogLocation.Manifest(xPathNavigator));
			}
		}
	}

	internal Uri ConstructUdcUrl(SPSite spSite)
	{
		string absoluteLocation;
		UriKind uriKind;
		if (_dclLinkType == DclConnectionLinkType.Relative)
		{
			if (!SiteAndWebCache.TryCreateAbsoluteUrl(spSite, _dclRelativeUrl, SiteAndWebCache.UrlSyntaxType.RelativeToSiteCollection, out absoluteLocation))
			{
				DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterInvalidUrl, _dclRelativeUrl);
				throw ex;
			}
			uriKind = UriKind.Absolute;
		}
		else
		{
			absoluteLocation = _dclRelativeUrl;
			uriKind = UriKind.Relative;
		}
		try
		{
			return new Uri(absoluteLocation, uriKind);
		}
		catch (UriFormatException innerException)
		{
			DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, innerException, InfoPathResourceManager.Ids.DataAdapterInvalidUrl, _dclBaseUrl + _dclRelativeUrl);
			throw ex2;
		}
	}

	internal XmlDocument RetrieveUdcFile(Document document, string expectedUdcType, Uri udcUri)
	{
		XmlDocument udcDocument = null;
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			GlobalPTCContext item = GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData);
			item.TryGetUdcDocument(Name, out udcDocument);
			if (udcDocument == null)
			{
				DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataConnectionFileNotFound);
				ex.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionUdcQueryGenericSafeMessage);
				throw ex;
			}
		}
		else
		{
			udcDocument = RetrieveUdcFile(document, expectedUdcType, udcUri, lookForAltDataSource: true);
		}
		return udcDocument;
	}

	internal XmlDocument RetrieveUdcFileNoAltDataSource(Document document, string expectedUdcType, Uri udcUri)
	{
		XmlDocument udcDocument = null;
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			GlobalPTCContext item = GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData);
			item.TryGetUdcDocument(Name, out udcDocument);
		}
		else
		{
			udcDocument = RetrieveUdcFile(document, expectedUdcType, udcUri, lookForAltDataSource: false);
		}
		return udcDocument;
	}

	private SafeXmlDocument RetrieveUdcFile(Document document, string expectedUdcType, Uri udcUri, bool lookForAltDataSource)
	{
		SafeXmlDocument safeXmlDocument = null;
		string text = string.Empty;
		Uri uri = null;
		if (IsDclStoreLink)
		{
			if (!DataAdapterUtil.IsSolutionAdminDeployed(Solution))
			{
				DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataConnectionFileRequireAdminSolutionError, Name);
				ex.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileRequireAdminSolutionErrorSafeMessage);
				throw ex;
			}
			text = FilePathUtils.GetFileNameFromUriNoEncoding(udcUri.ToString());
			DataConnectionFile dataConnectionFile;
			try
			{
				dataConnectionFile = ((SPPersistedObjectCollection<DataConnectionFile>)(object)FormsService.GetLocal().DataConnectionFiles)[text];
			}
			catch (KeyNotFoundException)
			{
				string parameter = string.Empty;
				if (!text.EndsWith("udcx", StringComparison.OrdinalIgnoreCase))
				{
					parameter = text;
				}
				DataAdapterException ex3 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataConnectionFileNotFound, parameter);
				ex3.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionUdcNotFound);
				throw ex3;
			}
			safeXmlDocument = DataAdapterUtil.GetCachedObject<SafeXmlDocument>(udcUri.ToString() + ((SPPersistedObject)dataConnectionFile).Version);
			if (safeXmlDocument == null)
			{
				safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
				safeXmlDocument.SafeLoadXml(dataConnectionFile.Xml);
				DataAdapterUtil.SetCachedObject(udcUri.ToString() + ((SPPersistedObject)dataConnectionFile).Version, safeXmlDocument);
			}
		}
		else
		{
			uri = DataAdapterUtil.GetDomainSafeUri(this, document, udcUri, isDcl: false);
			if (uri.IsUnc || uri.IsFile)
			{
				DataAdapterException ex4 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.InvalidDclLink);
				throw ex4;
			}
			if (!DatabaseHelper.SPSiteExists(uri))
			{
				DataAdapterException ex5 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.ConnectionFileAccessGenericError);
				throw ex5;
			}
			safeXmlDocument = RetrieveUdcFileLocal(uri, lookForAltDataSource);
		}
		string text2 = SelectValueFromUdcNode(safeXmlDocument.CreateNavigator(), "/udc:DataSource/udc:Type/@Type");
		if (CultureInfo.InvariantCulture.CompareInfo.Compare(expectedUdcType, text2, CompareOptions.IgnoreCase) != 0)
		{
			DataAdapterException ex6 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.InvalidConnectionFileType, IsDclStoreLink ? text : uri.ToString(), text2, expectedUdcType);
			throw ex6;
		}
		if (lookForAltDataSource)
		{
			string text3 = null;
			text3 = SelectValueFromUdcNodeNoThrow(safeXmlDocument.CreateNavigator(), "/udc:DataSource/udc:ConnectionInfo/@AltDataSource");
			if (text3 != null)
			{
				safeXmlDocument = GetAltDataSourceUdc(document, uri, text3, expectedUdcType);
			}
		}
		return safeXmlDocument;
	}

	private SafeXmlDocument RetrieveUdcFileLocal(Uri mappedUdcUri, bool lookForAltDataSource)
	{
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Invalid comparison between Unknown and I4
		SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
		string mappedUdcUriNoLastPart = StripUriLastPart(mappedUdcUri).AbsoluteUri;
		SPWeb spWeb = siteAndWebCache.EnsureWeb(mappedUdcUriNoLastPart);
		SPFile spFile = null;
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			CodeToRunElevated val = null;
			SiteAndWebCache.FileAccessStatus fileAccessStatus;
			SiteAndWebCache.FileRecord fileRecord = SiteAndWebCache.Fetch().EnsureFileAndCheckAcl(mappedUdcUri.AbsoluteUri, out fileAccessStatus);
			if (fileAccessStatus == SiteAndWebCache.FileAccessStatus.Unknown || fileAccessStatus == SiteAndWebCache.FileAccessStatus.NotPresent || fileRecord == null)
			{
				DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, lookForAltDataSource ? InfoPathResourceManager.Ids.ConnectionFileNotFound : InfoPathResourceManager.Ids.AltConnectionFileNotFound, mappedUdcUri.ToString());
				ex.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionUdcQueryGenericSafeMessage);
				throw ex;
			}
			if (fileAccessStatus == SiteAndWebCache.FileAccessStatus.NoAccess)
			{
				DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.ConnectionFileAccessDenied, mappedUdcUri.ToString());
				if (Kind == DataAdapterKind.Query)
				{
					ex2.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionUdcQueryGenericSafeMessage);
				}
				else
				{
					ex2.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionUdcSubmitGenericSafeMessage);
				}
				throw ex2;
			}
			spFile = SiteAndWebCache.GetSPFileFromFileRecord(fileRecord);
			string eTag = NonAdminSolution.GetFileTag(spFile);
			SafeXmlDocument xmlDocument = null;
			xmlDocument = DataAdapterUtil.GetCachedObject<SafeXmlDocument>(mappedUdcUri.ToString() + eTag);
			if (xmlDocument == null)
			{
				bool flag = false;
				try
				{
					SPList list = spWeb.GetList(mappedUdcUri.AbsoluteUri);
					flag = (int)list.BaseTemplate == 130;
				}
				catch (SPException)
				{
				}
				if (!flag)
				{
					DataAdapterException ex4 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataConnectionFileNotFromDcl, mappedUdcUri.ToString());
					throw ex4;
				}
				try
				{
					try
					{
						using Stream inStream = spFile.OpenBinaryStream();
						xmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
						xmlDocument.SafeLoad(inStream);
					}
					catch (UnauthorizedAccessException)
					{
						if (!((SPSecurableObject)spFile.Item).DoesUserHavePermissions((SPBasePermissions)1))
						{
							throw;
						}
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								//IL_000b: Unknown result type (might be due to invalid IL or missing references)
								//IL_0011: Expected O, but got Unknown
								SPSite val2 = new SPSite(mappedUdcUriNoLastPart);
								try
								{
									SPWeb val3 = (spWeb = val2.OpenWeb());
									try
									{
										spFile = spWeb.GetFile(mappedUdcUri.AbsoluteUri);
										eTag = NonAdminSolution.GetFileTag(spFile);
										using Stream inStream2 = spFile.OpenBinaryStream();
										xmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
										xmlDocument.SafeLoad(inStream2);
									}
									finally
									{
										((IDisposable)val3)?.Dispose();
									}
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
					}
				}
				catch (XmlException ex6)
				{
					DataAdapterException ex7 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.InvalidUdcFile, ex6.Message);
					throw ex7;
				}
				catch (UnauthorizedAccessException)
				{
					DataAdapterException ex9 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.ConnectionFileAccessDenied, mappedUdcUri.ToString());
					throw ex9;
				}
				DataAdapterUtil.SetCachedObject(mappedUdcUri.ToString() + eTag, xmlDocument);
			}
			return xmlDocument;
		}
	}

	private SafeXmlDocument GetAltDataSourceUdc(Document document, Uri originalUdcUri, string altDataSource, string expectedUdcType)
	{
		bool flag = false;
		try
		{
			Uri uri = new Uri(altDataSource, UriKind.RelativeOrAbsolute);
			if (uri.IsAbsoluteUri)
			{
				flag = true;
			}
		}
		catch (UriFormatException)
		{
			flag = true;
		}
		if (flag)
		{
			DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.AltConnectionFileMustBeRelative);
			throw ex2;
		}
		Uri udcUri = ((originalUdcUri == null) ? new Uri(altDataSource, UriKind.RelativeOrAbsolute) : ReplaceUriLastPart(originalUdcUri, altDataSource));
		return RetrieveUdcFile(document, expectedUdcType, udcUri, lookForAltDataSource: false);
	}

	private static Uri StripUriLastPart(Uri uriOriginal)
	{
		UriBuilder uriBuilder = new UriBuilder(uriOriginal);
		StringBuilder stringBuilder = new StringBuilder();
		string[] segments = uriOriginal.Segments;
		for (int i = 0; i < segments.Length - 1; i++)
		{
			stringBuilder.Append(segments[i]);
		}
		uriBuilder.Path = stringBuilder.ToString();
		return uriBuilder.Uri;
	}

	private static Uri ReplaceUriLastPart(Uri uriOriginal, string lastPart)
	{
		return new Uri(StripUriLastPart(uriOriginal), lastPart);
	}

	internal string SelectValueFromUdcNode(XPathNavigator node, string xPath)
	{
		string text = SelectValueFromUdcNodeNoThrow(node, xPath);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		int num = xPath.LastIndexOf("/", StringComparison.Ordinal);
		string parameter = ((num == -1) ? xPath : xPath.Substring(num + 1));
		DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.MissingConnectionFileValue, parameter);
		throw ex;
	}

	internal static string SelectValueFromUdcNodeNoThrow(XPathNavigator node, string xPath)
	{
		XPathNavigator xPathNavigator = node.SelectSingleNode(xPath, _udcNamespaceManager);
		if (xPathNavigator != null)
		{
			string text = ((string)xPathNavigator.TypedValue).Trim();
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		return null;
	}

	internal static NetworkCredential CreateNetwordCredential(DataAdapterCredentials credentials)
	{
		NetworkCredential networkCredential = null;
		if (!string.IsNullOrEmpty(credentials.UserName))
		{
			string[] array = credentials.UserName.Split(new char[1] { '\\' }, 2);
			if (array.Length > 1)
			{
				return new NetworkCredential(array[1], credentials.Password, array[0]);
			}
			return new NetworkCredential(credentials.UserName, credentials.Password);
		}
		return (NetworkCredential)CredentialCache.DefaultCredentials;
	}

	internal static CredentialCache CreateCredentialCache(string url, DataAdapterCredentials credentials)
	{
		return CreateCredentialCache(new Uri(url), credentials);
	}

	internal static CredentialCache CreateCredentialCache(Uri uri, DataAdapterCredentials credentials)
	{
		CredentialCache credentialCache = new CredentialCache();
		NetworkCredential cred = CreateNetwordCredential(credentials);
		credentialCache.Add(uri, credentials.CredentialType, cred);
		return credentialCache;
	}

	internal static void LogSsoAttempted(DataAdapterCredentials credentials)
	{
		if (!string.IsNullOrEmpty(credentials.SsoAppId))
		{
			if (credentials.CredentialTypeEnum == CredentialType.CD)
			{
				Monitoring.LogEventTag(1831941998u, MonitoringEvent.IpfsSsoPTAttempted, credentials.SsoAppId);
			}
			else if (credentials.CredentialTypeEnum == CredentialType.Ntlm || credentials.CredentialTypeEnum == CredentialType.Kerberos || credentials.CredentialTypeEnum == CredentialType.Basic || credentials.CredentialTypeEnum == CredentialType.Digest)
			{
				Monitoring.LogEventTag(1831941999u, MonitoringEvent.IpfsSsoLogonAttempted, credentials.SsoAppId);
			}
		}
	}

	private static XmlNamespaceManager CreateUdcNamespaceManager()
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		xmlNamespaceManager.AddNamespace("udc", "http://schemas.microsoft.com/office/infopath/2006/udc");
		return xmlNamespaceManager;
	}

	internal void CheckUdcDataRequireSsl(string url, DataAdapterCredentials credentials)
	{
		CheckUdcDataRequireSsl(new Uri(url), credentials);
	}

	internal void CheckUdcDataRequireSsl(Uri uri, DataAdapterCredentials credentials)
	{
		CredentialType credentialTypeEnum = credentials.CredentialTypeEnum;
		if ((credentialTypeEnum == CredentialType.Basic || credentialTypeEnum == CredentialType.Digest) && FormsServiceHelper.RequireSslForDataConnections && uri.Scheme != Uri.UriSchemeHttps)
		{
			DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataRequireSslError);
			throw ex;
		}
	}

	internal static WebRequest CreateWebRequestHelper(Uri requestUri)
	{
		WebRequest webRequest = WebRequest.Create(requestUri);
		if (webRequest is HttpWebRequest httpWebRequest)
		{
			httpWebRequest.UserAgent = "InfoPathDA";
			httpWebRequest.AllowAutoRedirect = false;
		}
		return webRequest;
	}

	internal Uri CreateUriForDataConnection(Document document, string stringUri, UriKind uriKind)
	{
		Uri uri = null;
		string uriString = stringUri;
		if (uriKind == UriKind.Absolute && document != null)
		{
			uriString = UrlUtils.GetAbsoluteUrl(document.HostInformation.AbsoluteSolutionLocation, stringUri);
		}
		try
		{
			return new Uri(uriString, uriKind);
		}
		catch (UriFormatException)
		{
			throw new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterInvalidUrl, stringUri);
		}
	}
}
