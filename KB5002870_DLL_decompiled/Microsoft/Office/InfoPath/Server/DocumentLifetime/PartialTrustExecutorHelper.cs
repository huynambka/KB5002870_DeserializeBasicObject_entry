using System;
using System.IO;
using System.Reflection;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class PartialTrustExecutorHelper
{
	internal enum UserCodeServiceStatus
	{
		ExecutionAllowed,
		UserCodeServiceNotAvailable,
		SiteCollectionServiceQuotaExceeded,
		ExecutionDenied
	}

	private static readonly PartialTrustExecutorHelper _localInstance = new PartialTrustExecutorHelper();

	private static readonly Type _remoteHostType = GetRemoteTypeToActivate();

	private static bool _partialTrustAppDomain;

	private static bool _proxyAppDomain;

	internal static bool IsPartialTrustAppDomain
	{
		get
		{
			return _partialTrustAppDomain;
		}
		set
		{
			_partialTrustAppDomain = value;
		}
	}

	internal static bool IsProxyAppDomain
	{
		get
		{
			return _proxyAppDomain;
		}
		set
		{
			_proxyAppDomain = value;
		}
	}

	private PartialTrustExecutorHelper()
	{
	}

	internal static PartialTrustExecutorHelper GetLocal()
	{
		return _localInstance;
	}

	internal static RemoteExecutionResult PlayEventLogInRemote(SolutionInformation solutionInformation, string templateFingerprint, RemoteExecutionContext executionContext, Guid siteId)
	{
		RemoteExecutionResult remoteExecutionResult = null;
		SPSite site = SiteAndWebCache.Fetch().EnsureRequestSite();
		Guid guid = Guid.Empty;
		SPFile fileForNonAdminSolution = SolutionCache.GetFileForNonAdminSolution(site, solutionInformation.SolutionId);
		if (fileForNonAdminSolution != null)
		{
			guid = NonAdminSolution.GetWspSolutionId(fileForNonAdminSolution);
		}
		if (guid == Guid.Empty || !SolutionActivated(site, guid))
		{
			ULS.SendTraceTag(1831941485u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormServer Partial Trust - remote execution for site {0} solutionID={1} failed because user solution is not active", siteId.ToString(), guid);
			string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.UserSolutionNotEnabled);
			throw new UserCodeExecutionException(message);
		}
		EnsureMatchingWspFileName(solutionInformation, templateFingerprint, fileForNonAdminSolution);
		SecurityContext.RunAsProcess(delegate
		{
			ULS.SendTraceTag(1831941487u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormServer Partial Trust - begin remote execution for solution {0} from site {1}", ((SPUserCodeExecutionContext)executionContext).SolutionId, siteId.ToString());
			try
			{
				remoteExecutionResult = (RemoteExecutionResult)SPUserCodeExecutionManager.Current.Execute(_remoteHostType, site, (SPUserCodeExecutionContext)(object)executionContext);
				ULS.SendTraceTag(1831941488u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormServer Partial Trust - remote execution for solution {0} from site {1} ended successfully.", ((SPUserCodeExecutionContext)executionContext).SolutionId, siteId.ToString());
			}
			catch (Exception ex)
			{
				if (UserMessages.IsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(1831941489u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormServer Partial Trust - remote execution for solution {0} from site {1} failed with exception {2}, inner exception {3}.", ((SPUserCodeExecutionContext)executionContext).SolutionId, siteId.ToString(), ex.ToString(), (ex.InnerException != null) ? ex.InnerException.ToString() : "not available");
				throw new UserCodeExecutionException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.GenericExecuteFailure), ex);
			}
		});
		if (remoteExecutionResult == null)
		{
			ULS.SendTraceTag(1831941491u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormServer Partial Trust - null result from remote user code execution on site {1}.", siteId.ToString());
			throw new UserCodeExecutionException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.GenericExecuteFailure));
		}
		return remoteExecutionResult;
	}

	internal static RemoteConversionResult ExecuteConversionInRemote(RemoteConversionContext remoteContext, WspSolutionInfo wspSolution)
	{
		RemoteConversionResult conversionResult = null;
		SPSite site = SiteAndWebCache.Fetch().EnsureRequestSite();
		EnsureUserCodeServiceAvailability(site);
		SecurityContext.RunAsProcess(delegate
		{
			ULS.SendTraceTag(1831941492u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormServer Partial Trust - begin remote conversion for solution {0}({1}) from site {2}", remoteContext.SolutionInfo.DisplayValue, wspSolution.Name, wspSolution.SiteId.ToString());
			try
			{
				byte[] array = (byte[])SPUserCodeExecutionManager.Current.Execute(_remoteHostType, site, (SPUserCodeExecutionContext)(object)remoteContext);
				using (EnhancedBinaryReader reader = new EnhancedBinaryReader(new MemoryStream(array, 0, array.Length, writable: false)))
				{
					conversionResult = new RemoteConversionResult(reader);
				}
				ULS.SendTraceTag(1831941493u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormServer Partial Trust - end remote conversion for solution {0}({1}) from site {2}", remoteContext.SolutionInfo.DisplayValue, wspSolution.Name, wspSolution.SiteId.ToString());
			}
			catch (Exception ex)
			{
				if (UserMessages.IsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(1831941494u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormServer Partial Trust - remote conversion for solution {0}({1}) from site {2} failed with exception {3}", remoteContext.SolutionInfo.DisplayValue, wspSolution.Name, wspSolution.SiteId.ToString(), ex.Message);
				throw new UserCodeExecutionException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.GenericExecuteFailure), ex);
			}
		});
		return conversionResult;
	}

	private static Type GetRemoteTypeToActivate()
	{
		string fullName = Assembly.GetExecutingAssembly().FullName;
		string assemblyString = fullName.Replace("Microsoft.Office.InfoPath.Server", "Microsoft.Office.InfoPath.Server.Host");
		return Assembly.Load(assemblyString).GetType("Microsoft.Office.InfoPath.Server.Host.FormServerUserCodeWrapper");
	}

	internal static void EnsureUserCodeServiceAvailability(SPSite site)
	{
		UserCodeServiceStatus userCodeServiceStatus = GetUserCodeServiceStatus(site);
		if (userCodeServiceStatus != UserCodeServiceStatus.ExecutionAllowed)
		{
			string output = "FormServer Partial Trust - remote execution for site {0} failed";
			string message;
			switch (userCodeServiceStatus)
			{
			case UserCodeServiceStatus.UserCodeServiceNotAvailable:
				message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.UserCodeServiceDisabled);
				output = "FormServer Partial Trust - remote execution for site {0} failed because user code service is not running";
				break;
			case UserCodeServiceStatus.SiteCollectionServiceQuotaExceeded:
				message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SiteCollectionQuotaExceeded);
				output = "FormServer Partial Trust - remote execution for site {0} failed because site quota is exceeded";
				break;
			default:
				message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.UserCodeServiceDisabled);
				break;
			}
			ULS.SendTraceTag(1831941497u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, output, site.Url);
			throw new UserCodeExecutionException(message);
		}
	}

	internal static UserCodeServiceStatus GetUserCodeServiceStatus(SPSite site)
	{
		UserCodeServiceStatus result = UserCodeServiceStatus.ExecutionDenied;
		try
		{
			result = ((!((SPSecurableObject)site.RootWeb).DoesUserHavePermissions((SPBasePermissions)2048)) ? ((!UserCodeServiceRunning()) ? UserCodeServiceStatus.UserCodeServiceNotAvailable : UserCodeServiceStatus.ExecutionAllowed) : ((!site.UserCodeEnabled) ? ((!UserCodeServiceRunning()) ? UserCodeServiceStatus.UserCodeServiceNotAvailable : UserCodeServiceStatus.SiteCollectionServiceQuotaExceeded) : UserCodeServiceStatus.ExecutionAllowed));
		}
		catch (Exception ex)
		{
			if (UserMessages.IsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(1831941498u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormServer Partial Trust - caught exception {0} when getting user code execution status", ex.Message, site.Url);
		}
		return result;
	}

	internal static bool UserCodeServiceRunning()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		SPUserCodeService local = SPUserCodeService.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			foreach (SPUserCodeServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)local).Instances)
			{
				SPUserCodeServiceInstance val = item;
				if ((int)((SPPersistedObject)val).Status == 0)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal static bool SolutionActivated(SPSite site, Guid wspSolutionId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		bool result = false;
		SPUserSolutionCollection solutions = site.Solutions;
		if (solutions != null)
		{
			SPUserSolution val = solutions[wspSolutionId];
			if (val != null && (int)val.Status == 1)
			{
				result = true;
			}
		}
		else
		{
			ULS.SendTraceTag(1831941682u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormServer Partial Trust - could not find solutions gallery for site Url {0}", site.Url);
		}
		return result;
	}

	internal static void DataConnectionSettingsSupported(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter dataAdapter, DataAdapterCredentials credentials, bool isUriLocal, InfoPathResourceManager.Ids impersonationIds, InfoPathResourceManager.Ids nonLocalIds)
	{
		if (IsPartialTrustAppDomain)
		{
			if (!string.IsNullOrEmpty(credentials.SsoAppId) || !string.IsNullOrEmpty(credentials.UserName) || !string.IsNullOrEmpty(credentials.Password))
			{
				throw new DataAdapterException(dataAdapter, DataAdapterExceptionType.Internal, null, impersonationIds);
			}
			if (!isUriLocal)
			{
				throw new DataAdapterException(dataAdapter, DataAdapterExceptionType.Internal, null, nonLocalIds);
			}
		}
	}

	internal static void DataConnectionSettingsForDatabaseSupported(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter dataAdapter, DataAdapterCredentials credentials, string connectionString)
	{
		if (!IsPartialTrustAppDomain || !string.IsNullOrEmpty(credentials.SsoAppId) || credentials.CredentialTypeEnum == CredentialType.Sql || !string.IsNullOrEmpty(credentials.UserName))
		{
			return;
		}
		ConnectionStringParser connectionStringParser = new ConnectionStringParser(connectionString);
		if (connectionStringParser.ParseString())
		{
			if (!string.IsNullOrEmpty(ConnectionStringParser.ExtractUserId(connectionString)))
			{
				return;
			}
		}
		else
		{
			ULS.SendTraceTag(1831941683u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Connection string failed to parse.");
		}
		throw new DataAdapterException(dataAdapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.UserSolutionDatabaseQueryNotAllowed);
	}

	private static void EnsureMatchingWspFileName(SolutionInformation solutionInformation, string templateFingerprint, SPFile originalFile)
	{
		string wspSolutionName = NonAdminSolution.GetWspSolutionName(originalFile);
		string[] array = wspSolutionName.Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries);
		string b = array[array.Length - 2];
		string text = array[array.Length - 1];
		string text2 = NonAdminSolution.CreateFileNameSafeHash(templateFingerprint, 8);
		bool flag = true;
		if (text.IndexOf(solutionInformation.Version, 0, StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (!string.Equals(text2, b, StringComparison.OrdinalIgnoreCase))
			{
				string a = NonAdminSolution.CreateFileNameSafeHash(originalFile.ServerRelativeUrl.ToUpperInvariant(), 8);
				flag = string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
			}
		}
		else
		{
			flag = false;
		}
		if (!flag)
		{
			ULS.SendTraceTag(1831941684u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Monitorable, "FormServer Partial Trust - remote execution for user solution {0} was blocked because it does not match the .xsn information, id={1}, version={2}", wspSolutionName, text2, solutionInformation.Version);
			string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.UserSolutionNotEnabled);
			throw new UserCodeExecutionException(message);
		}
	}
}
