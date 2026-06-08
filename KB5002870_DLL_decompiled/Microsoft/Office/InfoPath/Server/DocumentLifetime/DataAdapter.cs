using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal abstract class DataAdapter
{
	internal enum AdapterType
	{
		WebServiceQuery,
		WebServiceSubmit,
		Email,
		XmlFile,
		DatabaseQuery,
		SharepointListQuery,
		SharePointDAVSubmit,
		HttpSubmit,
		SubmitToHost,
		ListProvider,
		ListProviderSubmit,
		BdcQuery,
		BdcSubmit
	}

	internal enum SsoCredentialContents
	{
		UserName = 1,
		Password = 2,
		WindowsCredentials = 0x10
	}

	protected bool _setThroughOM;

	protected string _ssoAppId;

	protected string _userName;

	protected string _password;

	protected string _credentialType;

	protected CredentialType _credentialTypeEnum;

	protected Document _document;

	protected long _auxDomSize;

	protected bool _dataChangedThisPostback;

	protected bool _urlModifiedByRule;

	internal abstract string Name { get; }

	internal abstract Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter { get; }

	internal abstract AdapterType Type { get; }

	internal Document Document => _document;

	internal long DataSize => _auxDomSize;

	internal bool DataChangedThisPostback
	{
		get
		{
			return _dataChangedThisPostback;
		}
		set
		{
			_dataChangedThisPostback = value;
		}
	}

	internal bool UrlModifiedByRule
	{
		get
		{
			return _urlModifiedByRule;
		}
		set
		{
			_urlModifiedByRule = value;
		}
	}

	internal bool SetThroughOM => _setThroughOM;

	internal virtual void FinishDeserialization(Document document)
	{
		_document = document;
	}

	internal abstract void Execute();

	internal abstract bool NeedsSerialization();

	internal virtual bool SupportsDelayQuery()
	{
		return false;
	}

	protected void BaseSerialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_setThroughOM);
		writer.Write(_urlModifiedByRule);
		writer.WriteStringOrNull(_ssoAppId);
		writer.WriteStringOrNull(_userName);
		writer.WriteStringOrNull(_password);
		writer.Write(_auxDomSize);
		writer.WriteStringOrNull(_credentialType);
		writer.Write((int)_credentialTypeEnum);
	}

	protected void BaseDeserialize(EnhancedBinaryReader reader)
	{
		_setThroughOM = reader.ReadBoolean();
		_urlModifiedByRule = reader.ReadBoolean();
		_ssoAppId = reader.ReadStringOrNull();
		_userName = reader.ReadStringOrNull();
		_password = reader.ReadStringOrNull();
		_auxDomSize = reader.ReadInt64();
		_credentialType = reader.ReadStringOrNull();
		_credentialTypeEnum = (CredentialType)reader.ReadInt32();
	}

	protected DataAdapter()
	{
		_credentialTypeEnum = CredentialType.None;
	}

	protected DataAdapter(Document document)
		: this()
	{
		_document = document;
	}

	protected bool EnsureUdcInfo(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter solnAdapter, string expectedUdcType, ref string parameter, string xPath)
	{
		string parameter2 = null;
		return EnsureUdcInfoInternal(solnAdapter, expectedUdcType, ref parameter, xPath, optionalParameter1: false, parameter2Missing: true, ref parameter2, null, parameter3Missing: true, ref parameter2, null, optionalParameter3: false, parameter4Missing: true, ref parameter2, null, optionalParameter4: false, followAltDataSource: true);
	}

	protected bool EnsureUdcInfo(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter solnAdapter, string expectedUdcType, ref string parameter1, string xPath1, ref string parameter2, string xPath2)
	{
		string parameter3 = null;
		return EnsureUdcInfoInternal(solnAdapter, expectedUdcType, ref parameter1, xPath1, optionalParameter1: false, parameter2Missing: false, ref parameter2, xPath2, parameter3Missing: true, ref parameter3, null, optionalParameter3: false, parameter4Missing: true, ref parameter3, null, optionalParameter4: false, followAltDataSource: true);
	}

	internal bool EnsureUdcInfo(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter solnAdapter, string expectedUdcType, ref string parameter1, string xPath1, ref string parameter2, string xPath2, ref string parameter3, string xPath3, bool optionalParameter3, bool followAltDataSource)
	{
		string parameter4 = null;
		return EnsureUdcInfoInternal(solnAdapter, expectedUdcType, ref parameter1, xPath1, optionalParameter1: false, parameter2Missing: false, ref parameter2, xPath2, parameter3Missing: false, ref parameter3, xPath3, optionalParameter3, parameter4Missing: true, ref parameter4, null, optionalParameter4: false, followAltDataSource);
	}

	internal bool EnsureUdcInfo(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter solnAdapter, string expectedUdcType, ref string parameter1, string xPath1, bool optionalParameter1, ref string parameter2, string xPath2, ref string parameter3, string xPath3, bool optionalParameter3, ref string parameter4, string xPath4, bool optionalParameter4)
	{
		return EnsureUdcInfoInternal(solnAdapter, expectedUdcType, ref parameter1, xPath1, optionalParameter1, parameter2Missing: false, ref parameter2, xPath2, parameter3Missing: false, ref parameter3, xPath3, optionalParameter3, parameter4Missing: false, ref parameter4, xPath4, optionalParameter4, followAltDataSource: true);
	}

	private bool EnsureUdcInfoInternal(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter solnAdapter, string expectedUdcType, ref string parameter1, string xPath1, bool optionalParameter1, bool parameter2Missing, ref string parameter2, string xPath2, bool parameter3Missing, ref string parameter3, string xPath3, bool optionalParameter3, bool parameter4Missing, ref string parameter4, string xPath4, bool optionalParameter4, bool followAltDataSource)
	{
		if ((_urlModifiedByRule || !_setThroughOM) && solnAdapter.IsDcl)
		{
			if (string.IsNullOrEmpty(parameter1) || (!parameter2Missing && string.IsNullOrEmpty(parameter2)) || (!parameter3Missing && string.IsNullOrEmpty(parameter3)) || (!parameter4Missing && string.IsNullOrEmpty(parameter4)))
			{
				XPathNavigator udcFileForVeryfication = GetUdcFileForVeryfication(solnAdapter, expectedUdcType, followAltDataSource);
				string empty = string.Empty;
				string text = string.Empty;
				string text2 = string.Empty;
				string text3 = string.Empty;
				empty = ((!optionalParameter1) ? solnAdapter.SelectValueFromUdcNode(udcFileForVeryfication, xPath1) : Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter.SelectValueFromUdcNodeNoThrow(udcFileForVeryfication, xPath1));
				if (!parameter2Missing)
				{
					text = solnAdapter.SelectValueFromUdcNode(udcFileForVeryfication, xPath2);
				}
				if (!parameter3Missing)
				{
					text2 = ((!optionalParameter3) ? solnAdapter.SelectValueFromUdcNode(udcFileForVeryfication, xPath3) : Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter.SelectValueFromUdcNodeNoThrow(udcFileForVeryfication, xPath3));
				}
				if (!parameter4Missing)
				{
					text3 = ((!optionalParameter4) ? solnAdapter.SelectValueFromUdcNode(udcFileForVeryfication, xPath4) : Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter.SelectValueFromUdcNodeNoThrow(udcFileForVeryfication, xPath4));
				}
				XPathNavigator xPathNavigator = udcFileForVeryfication.SelectSingleNode("/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:SSO", Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter.UdcNamespaceNamager);
				if (xPathNavigator != null)
				{
					_ssoAppId = Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter.SelectValueFromUdcNodeNoThrow(udcFileForVeryfication, "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:SSO/@AppId");
				}
				if (!string.IsNullOrEmpty(_ssoAppId))
				{
					_credentialType = solnAdapter.SelectValueFromUdcNode(udcFileForVeryfication, "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:SSO/@CredentialType");
					_credentialTypeEnum = MapCredentialTypeStringToEnum(_credentialType);
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFS_SOLUTIONOPENWITHSSOAUTH);
				}
				else
				{
					XPathNavigator xPathNavigator2 = udcFileForVeryfication.SelectSingleNode("/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:UseExplicit", Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter.UdcNamespaceNamager);
					if (xPathNavigator2 != null)
					{
						_userName = Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter.SelectValueFromUdcNodeNoThrow(udcFileForVeryfication, "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:UseExplicit/udc:UserId");
					}
					if (!string.IsNullOrEmpty(_userName))
					{
						_password = Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter.SelectValueFromUdcNodeNoThrow(udcFileForVeryfication, "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:UseExplicit/udc:Password");
						_credentialType = solnAdapter.SelectValueFromUdcNode(udcFileForVeryfication, "/udc:DataSource/udc:ConnectionInfo/udc:Authentication/udc:UseExplicit/@CredentialType");
						_credentialTypeEnum = MapCredentialTypeStringToEnum(_credentialType);
						InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFS_SOLUTIONOPENWITHEXPLICITAUTH);
					}
				}
				parameter1 = empty;
				if (!parameter2Missing)
				{
					parameter2 = text;
				}
				if (!parameter3Missing)
				{
					parameter3 = text2;
				}
				if (!parameter4Missing)
				{
					parameter4 = text3;
				}
			}
			return true;
		}
		return false;
	}

	private XPathNavigator GetUdcFileForVeryfication(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter solnAdapter, string expectedUdcType, bool followAltDataSource)
	{
		SPSite spSite = ((Document != null) ? Document.ContextSite : SiteAndWebCache.Fetch().EnsureRequestSite());
		Uri udcUri = solnAdapter.ConstructUdcUrl(spSite);
		XmlDocument xmlDocument = ((!followAltDataSource) ? solnAdapter.RetrieveUdcFileNoAltDataSource(Document, expectedUdcType, udcUri) : solnAdapter.RetrieveUdcFile(Document, expectedUdcType, udcUri));
		return xmlDocument.CreateNavigator();
	}

	private static void ValidateCredentials(DataAdapterInformation adapterInfo, CredentialType credentialTypeEnum, string userName, string password, bool isLocalSPListOrDav)
	{
		AdapterType adapterType = adapterInfo.AdapterType;
		if (credentialTypeEnum == CredentialType.None)
		{
			DataAdapterException ex = new DataAdapterException(adapterInfo, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.UseExplicitCredentialTypeMissing);
			throw ex;
		}
		InfoPathResourceManager.Ids ids = InfoPathResourceManager.Ids.CredentialTypeUnsupported;
		string text = null;
		bool flag = false;
		switch (credentialTypeEnum)
		{
		case CredentialType.Sql:
			ids = InfoPathResourceManager.Ids.IDS_Null;
			flag = true;
			if (adapterType != AdapterType.DatabaseQuery)
			{
				ids = InfoPathResourceManager.Ids.SqlCredentialTypeInvalidForAdapter;
			}
			break;
		case CredentialType.Ntlm:
		case CredentialType.Kerberos:
			ids = InfoPathResourceManager.Ids.IDS_Null;
			break;
		case CredentialType.CD:
			ids = InfoPathResourceManager.Ids.IDS_Null;
			flag = true;
			break;
		case CredentialType.Basic:
		case CredentialType.Digest:
			ids = InfoPathResourceManager.Ids.IDS_Null;
			switch (adapterType)
			{
			case AdapterType.SharepointListQuery:
			case AdapterType.SharePointDAVSubmit:
			case AdapterType.ListProvider:
				if (isLocalSPListOrDav)
				{
					ids = InfoPathResourceManager.Ids.BasicOrDigestCredentialTypeInvalidForAdapter;
				}
				break;
			default:
				ids = InfoPathResourceManager.Ids.BasicOrDigestCredentialTypeInvalidForAdapter;
				break;
			case AdapterType.WebServiceQuery:
			case AdapterType.WebServiceSubmit:
			case AdapterType.HttpSubmit:
				break;
			}
			break;
		}
		if (ids == InfoPathResourceManager.Ids.IDS_Null)
		{
			if (string.IsNullOrEmpty(userName))
			{
				ids = InfoPathResourceManager.Ids.MissingCredentialField;
				text = "UserId";
			}
			if (!flag && string.IsNullOrEmpty(password))
			{
				ids = InfoPathResourceManager.Ids.MissingCredentialField;
				text = "Password";
			}
		}
		if (ids != InfoPathResourceManager.Ids.IDS_Null)
		{
			DataAdapterException ex2 = ((text == null) ? new DataAdapterException(adapterInfo, DataAdapterExceptionType.Internal, null, ids) : new DataAdapterException(adapterInfo, DataAdapterExceptionType.Internal, null, ids, text));
			throw ex2;
		}
	}

	private static void ValidateSsoCredentials(DataAdapterInformation adapterInfo, SsoCredentialContents ssoCredentialContents, string credentialType, CredentialType credentialTypeEnum, string ssoAppId)
	{
		bool flag = (ssoCredentialContents & SsoCredentialContents.WindowsCredentials) != 0;
		bool flag2 = (ssoCredentialContents & SsoCredentialContents.Password) != 0;
		bool flag3 = (ssoCredentialContents & SsoCredentialContents.UserName) != 0;
		InfoPathResourceManager.Ids ids = InfoPathResourceManager.Ids.IDS_Null;
		string[] parameters = null;
		if (flag3)
		{
			if (flag)
			{
				if (flag2)
				{
					if (credentialTypeEnum != CredentialType.Ntlm && credentialTypeEnum != CredentialType.Kerberos)
					{
						ids = InfoPathResourceManager.Ids.SsoCredentialsMismatch;
					}
				}
				else if (credentialTypeEnum != CredentialType.CD)
				{
					ids = InfoPathResourceManager.Ids.SsoCredentialsMismatch;
				}
			}
			else if (flag2)
			{
				if (credentialTypeEnum != CredentialType.Sql && credentialTypeEnum != CredentialType.Basic && credentialTypeEnum != CredentialType.Digest)
				{
					ids = InfoPathResourceManager.Ids.SsoCredentialsMismatch;
				}
			}
			else if (credentialTypeEnum != CredentialType.Sql)
			{
				ids = InfoPathResourceManager.Ids.SsoCredentialsMismatch;
			}
		}
		else
		{
			ids = InfoPathResourceManager.Ids.NoSsoUsername;
		}
		switch (ids)
		{
		case InfoPathResourceManager.Ids.NoSsoUsername:
			parameters = new string[1] { ssoAppId };
			break;
		case InfoPathResourceManager.Ids.SsoCredentialsMismatch:
			parameters = new string[4]
			{
				credentialType,
				flag ? "yes" : "no",
				flag3 ? "yes" : "no",
				flag2 ? "yes" : "no"
			};
			break;
		case InfoPathResourceManager.Ids.IDS_Null:
			return;
		}
		DataAdapterException ex = new DataAdapterException(adapterInfo, DataAdapterExceptionType.Internal, null, ids, parameters);
		throw ex;
	}

	internal DataAdapterCredentials GetUdcCredentials()
	{
		return GetUdcCredentials(isLocalSPListOrDav: false);
	}

	internal DataAdapterCredentials GetUdcCredentials(bool isLocalSPListOrDav)
	{
		DataAdapterCredentials credentials = null;
		if (!string.IsNullOrEmpty(_ssoAppId))
		{
			CheckIfUdcAuthenticationAllowed();
			BuildSSOCredentials(new DataAdapterInformation(SolutionAdapter, Type), isLocalSPListOrDav, _ssoAppId, _credentialType, _credentialTypeEnum, out credentials);
		}
		else if (!string.IsNullOrEmpty(_userName))
		{
			CheckIfUdcAuthenticationAllowed();
			credentials = new DataAdapterCredentials(_userName, _password, _credentialType, _credentialTypeEnum, string.Empty);
			ValidateCredentials(new DataAdapterInformation(SolutionAdapter.Name, SolutionAdapter.Kind, Type), _credentialTypeEnum, credentials.UserName, credentials.Password, isLocalSPListOrDav);
			RecordSsoSqmPoints(_credentialTypeEnum);
		}
		else
		{
			switch ((!PartialTrustExecutorHelper.IsPartialTrustAppDomain) ? HttpContext.Current.User.Identity.AuthenticationType : "NTLM")
			{
			case "Negotiate":
			case "Kerberos":
				credentials = new DataAdapterCredentials(string.Empty, string.Empty, "Negotiate", CredentialType.Kerberos, string.Empty);
				break;
			default:
				credentials = new DataAdapterCredentials(string.Empty, string.Empty, "Ntlm", CredentialType.Ntlm, string.Empty);
				break;
			}
		}
		return credentials;
	}

	internal static void BuildSSOCredentials(DataAdapterInformation adapterInfo, string ssoAppId, string credentialType, CredentialType credentialTypeEnum, out DataAdapterCredentials credentials)
	{
		BuildSSOCredentials(adapterInfo, isLocalSPListOrDav: false, ssoAppId, credentialType, credentialTypeEnum, out credentials);
	}

	private static void BuildSSOCredentials(DataAdapterInformation adapterInfo, bool isLocalSPListOrDav, string ssoAppId, string credentialType, CredentialType credentialTypeEnum, out DataAdapterCredentials credentials)
	{
		string userName = string.Empty;
		string password = string.Empty;
		bool isPartialTrustAppDomain = PartialTrustExecutorHelper.IsPartialTrustAppDomain;
		try
		{
			if (!isPartialTrustAppDomain)
			{
				GetSsoCredentials(adapterInfo, ssoAppId, credentialType, credentialTypeEnum, out userName, out password);
				RecordSsoSqmPoints(credentialTypeEnum);
			}
		}
		catch (TargetInvocationException ex)
		{
			Exception innerException = ex.InnerException;
			ULS.SendTraceTag(1831888692u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "GetSsoCredentials failure: {0}", ex.Message);
			if (innerException is NotSupportedException)
			{
				DataAdapterException ex2 = new DataAdapterException(adapterInfo, DataAdapterExceptionType.Internal, innerException, innerException.Message);
				throw ex2;
			}
		}
		catch (SsoException ex3)
		{
			ULS.SendTraceTag(1831888693u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "GetSsoCredentials failure: {0}", ex3.Message);
			DataAdapterException ex4 = new DataAdapterException(adapterInfo, DataAdapterExceptionType.Internal, ex3.RealSsoException, InfoPathResourceManager.Ids.SsoError, ex3.RealSsoException.Message);
			throw ex4;
		}
		catch (FileNotFoundException ex5)
		{
			ULS.SendTraceTag(1831888694u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "GetSsoCredentials failure: {0}", ex5.Message);
			DataAdapterException ex6 = new DataAdapterException(adapterInfo, DataAdapterExceptionType.Internal, ex5, InfoPathResourceManager.Ids.SsoNotAvailableOrConfigured);
			throw ex6;
		}
		credentials = new DataAdapterCredentials(userName, password, credentialType, credentialTypeEnum, ssoAppId);
		if (!isPartialTrustAppDomain)
		{
			ValidateCredentials(adapterInfo, credentialTypeEnum, credentials.UserName, credentials.Password, isLocalSPListOrDav);
		}
	}

	private void CheckUdcAuthenticationAllowedInFormsService()
	{
		if (SolutionAdapter.Solution.Information.SolutionId.Model != SolutionDeploymentModel.Admin && !FormsServiceHelper.AllowUdcAuthenticationForDataConnections)
		{
			ThrowUdcException();
		}
	}

	private void CheckIfUdcAuthenticationAllowedInternal()
	{
		SPSite spSite = null;
		CheckUdcAuthenticationAllowedInFormsService();
		if (SiteSubscriptionUtils.IsSiteSubscription(out spSite) && !SiteSubscriptionUtils.HasWebProxyConfigDelegated(spSite.SiteSubscription))
		{
			ThrowUdcException();
		}
	}

	private void CheckIfUdcAuthenticationAllowed()
	{
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			CheckUdcAuthenticationAllowedInFormsService();
		}
		else
		{
			CheckIfUdcAuthenticationAllowedInternal();
		}
	}

	private void ThrowUdcException()
	{
		DataAdapterException ex = new DataAdapterException(SolutionAdapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAllowUdcAuthenticationError);
		throw ex;
	}

	private static void GetSsoCredentials(DataAdapterInformation adapterInfo, string ssoAppId, string credentialType, CredentialType credentialTypeEnum, out string userName, out string password)
	{
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected I4, but got Unknown
		userName = string.Empty;
		password = string.Empty;
		Assembly assembly = null;
		object obj = null;
		try
		{
			assembly = Assembly.Load(SsoAssemblyInfo.SsoAssemblyName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1831888695u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Could not load MOSS SecureStore Provider: {0}", ex.Message);
			throw;
		}
		try
		{
			Type type = assembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreProviderFactory");
			obj = type.InvokeMember("Create", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, null, CultureInfo.InvariantCulture);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1831888696u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Invoking SecureStoreProviderFactory.Create via reflection failed: {0}", ex2.Message);
			throw;
		}
		try
		{
			ISecureStoreProviderExtended val = (ISecureStoreProviderExtended)((obj is ISecureStoreProviderExtended) ? obj : null);
			if (val == null)
			{
				ULS.SendTraceTag(1831888697u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Available SecureStoreProviderFactory did not support ISecureStoreProviderExtended interface");
				throw new DataAdapterException(adapterInfo, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.SsoNotAvailableOrConfigured);
			}
			ITargetApplicationDefinition targetApplication = val.GetTargetApplication(ssoAppId);
			if (targetApplication == null)
			{
				ULS.SendTraceTag(1831888737u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "SecureStoreProvider did not contain an application with the SsoAppId provided by the UDC");
				throw new DataAdapterException(adapterInfo, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.SsoNotAvailableOrConfigured);
			}
			SecureStoreCredentialCollection credentials = ((ISecureStoreProvider)val).GetCredentials(ssoAppId);
			try
			{
				SsoCredentialContents ssoCredentialContents = (SsoCredentialContents)0;
				ISecureStoreCredential val2 = null;
				ISecureStoreCredential val3 = null;
				if (credentials == null || ((System.Collections.ObjectModel.ReadOnlyCollection<ISecureStoreCredential>)(object)credentials).Count == 0)
				{
					ULS.SendTraceTag(1831888738u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "No credentials found for the SsoAppId provided by the UDC");
				}
				else
				{
					bool flag = false;
					bool flag2 = false;
					foreach (ISecureStoreCredential item in (System.Collections.ObjectModel.ReadOnlyCollection<ISecureStoreCredential>)(object)credentials)
					{
						SecureStoreCredentialType credentialType2 = item.CredentialType;
						switch ((int)credentialType2)
						{
						case 0:
							val2 = item;
							flag2 = true;
							ssoCredentialContents |= SsoCredentialContents.UserName;
							break;
						case 5:
							val2 = item;
							flag = true;
							ssoCredentialContents = ssoCredentialContents | SsoCredentialContents.UserName | SsoCredentialContents.WindowsCredentials;
							break;
						case 1:
							val3 = item;
							flag2 = true;
							ssoCredentialContents |= SsoCredentialContents.Password;
							break;
						case 6:
							val3 = item;
							flag = true;
							ssoCredentialContents = ssoCredentialContents | SsoCredentialContents.Password | SsoCredentialContents.WindowsCredentials;
							break;
						}
					}
					if (flag && flag2)
					{
						ULS.SendTraceTag(1831888743u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Unsuported mix of Windows and non-Windows credentials.");
					}
					if (val2 == null)
					{
						ULS.SendTraceTag(1831888744u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "User name isn't specified.");
					}
				}
				ValidateSsoCredentials(adapterInfo, ssoCredentialContents, credentialType, credentialTypeEnum, ssoAppId);
				if (val2 != null)
				{
					userName = GetStringFromCredential(val2);
					if (string.IsNullOrEmpty(userName))
					{
						ULS.SendTraceTag(1831888745u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "User name isn't specified.");
					}
				}
				if (val3 != null)
				{
					password = GetStringFromCredential(val3);
				}
			}
			finally
			{
				((IDisposable)credentials)?.Dispose();
			}
		}
		catch (Exception ex3)
		{
			if (ex3 is SecureStoreException)
			{
				throw new SsoException(ex3);
			}
			throw;
		}
	}

	private static string GetStringFromCredential(ISecureStoreCredential credential)
	{
		using SecureString s = credential.Credential;
		IntPtr intPtr = Marshal.SecureStringToCoTaskMemUnicode(s);
		try
		{
			return Marshal.PtrToStringUni(intPtr);
		}
		finally
		{
			Marshal.ZeroFreeCoTaskMemUnicode(intPtr);
		}
	}

	internal static CredentialType MapCredentialTypeStringToEnum(string credentialType)
	{
		if (CultureInfo.InvariantCulture.CompareInfo.Compare(credentialType, "Sql", CompareOptions.IgnoreCase) == 0)
		{
			return CredentialType.Sql;
		}
		if (CultureInfo.InvariantCulture.CompareInfo.Compare(credentialType, "Ntlm", CompareOptions.IgnoreCase) == 0)
		{
			return CredentialType.Ntlm;
		}
		if (CultureInfo.InvariantCulture.CompareInfo.Compare(credentialType, "Negotiate", CompareOptions.IgnoreCase) == 0)
		{
			return CredentialType.Kerberos;
		}
		if (CultureInfo.InvariantCulture.CompareInfo.Compare(credentialType, "CD", CompareOptions.IgnoreCase) == 0)
		{
			return CredentialType.CD;
		}
		if (CultureInfo.InvariantCulture.CompareInfo.Compare(credentialType, "Basic", CompareOptions.IgnoreCase) == 0)
		{
			return CredentialType.Basic;
		}
		if (CultureInfo.InvariantCulture.CompareInfo.Compare(credentialType, "Digest", CompareOptions.IgnoreCase) == 0)
		{
			return CredentialType.Digest;
		}
		return CredentialType.None;
	}

	private static void RecordSsoSqmPoints(CredentialType credentialTypeEnum)
	{
		switch (credentialTypeEnum)
		{
		case CredentialType.Sql:
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFS_SOLUTIONOPENWITHCREDENTIALTYPE_SQL);
			break;
		case CredentialType.Ntlm:
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFS_SOLUTIONOPENWITHCREDENTIALTYPE_WINDOWS);
			break;
		case CredentialType.Kerberos:
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFS_SOLUTIONOPENWITHCREDENTIALTYPE_KERBEROS);
			break;
		case CredentialType.CD:
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFS_SOLUTIONOPENWITHCREDENTIALTYPE_CD);
			break;
		case CredentialType.Basic:
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFS_SOLUTIONOPENWITHCREDENTIALTYPE_BASIC);
			break;
		case CredentialType.Digest:
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFS_SOLUTIONOPENWITHCREDENTIALTYPE_DIGEST);
			break;
		default:
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFS_SOLUTIONOPENWITHCREDENTIALTYPE_UNKNOWN);
			break;
		}
	}
}
