using System;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

internal static class PowerShellUtilities
{
	public static ErrorRecord ValidateDatabaseServer(DatabaseServerConfiguration databaseServerConfiguration, object targetObject)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		return (ErrorRecord)(ServiceDatabase.ValidateDatabaseServer(databaseServerConfiguration) switch
		{
			DatabaseValidationCheckError.UnsupportedVersion => (object)new ErrorRecord((Exception)new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_ApplicationDatabase_UnsupportedVersion)), string.Empty, (ErrorCategory)7, targetObject), 
			DatabaseValidationCheckError.InsufficientAccess => (object)new ErrorRecord((Exception)new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_ApplicationDatabase_InsufficientAccess)), string.Empty, (ErrorCategory)19, targetObject), 
			DatabaseValidationCheckError.ServerNotFound => (object)new ErrorRecord((Exception)new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_ApplicationDatabase_ServerNotFound)), string.Empty, (ErrorCategory)13, targetObject), 
			DatabaseValidationCheckError.SqlAuthDisabled => (object)new ErrorRecord((Exception)new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_ApplicationDatabase_SqlAuthDisabled)), string.Empty, (ErrorCategory)13, targetObject), 
			DatabaseValidationCheckError.FtsNotInstalled => (object)new ErrorRecord((Exception)new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_ApplicationDatabase_FtsNotInstalled)), string.Empty, (ErrorCategory)13, targetObject), 
			_ => null, 
		});
	}

	public static SPServiceContext Resolve(this SPServiceContextPipeBind pipeBind)
	{
		if (pipeBind == null)
		{
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_SPServiceContextPipeBind_ServiceContext_NotSupplied, StringManager.EncodingType.NoEncoding));
		}
		SPServiceContext val = pipeBind.Read();
		if (val == (SPServiceContext)null)
		{
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_SPServiceContextPipeBind_ServiceContext_NotFound, StringManager.EncodingType.NoEncoding));
		}
		AccessServicesWebServiceApplicationProxy accessServicesWebServiceApplicationProxy = val.GetDefaultProxy(typeof(AccessServicesWebServiceApplicationProxy)) as AccessServicesWebServiceApplicationProxy;
		if ((SPPersistedObject)(object)accessServicesWebServiceApplicationProxy == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_SPServiceContextPipeBind_ServiceContext_NoAccessServicesProxy, StringManager.EncodingType.NoEncoding));
		}
		AccessServicesWebServiceApplication application = accessServicesWebServiceApplicationProxy.Application;
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_SPServiceContextPipeBind_ServiceContext_NoAccessServicesApplication, StringManager.EncodingType.NoEncoding));
		}
		return val;
	}

	public static AccessServicesWebServiceApplication Resolve(this SPServiceApplicationPipeBind pipeBind)
	{
		AccessServicesWebServiceApplication accessServicesWebServiceApplication = null;
		if (pipeBind == null)
		{
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_AccessServicesWebServiceApplicationPipeBind_ApplicationServer_NotSupplied, StringManager.EncodingType.NoEncoding));
		}
		accessServicesWebServiceApplication = pipeBind.Read() as AccessServicesWebServiceApplication;
		if ((SPPersistedObject)(object)accessServicesWebServiceApplication == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.Powershell_AccessServicesWebServiceApplicationPipeBind_ApplicationServer_NotFound, StringManager.EncodingType.NoEncoding));
		}
		return accessServicesWebServiceApplication;
	}

	public static SPServiceContextScope GetServiceContextScope(AccessServicesWebServiceApplication serviceApplication, SPSiteSubscriptionIdentifier siteSubscriptionId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		return new SPServiceContextScope(SPServiceContext.GetContext(((SPServiceApplication)serviceApplication).ServiceApplicationProxyGroup, siteSubscriptionId));
	}

	public static SPServiceContextScope GetServiceContextScope(AccessServicesWebServiceApplication serviceApplication)
	{
		return GetServiceContextScope(serviceApplication, SPSiteSubscriptionIdentifier.Default);
	}

	public static bool IsNullOrEmpty(this PSCredential psCredential)
	{
		if (psCredential != null)
		{
			return psCredential == PSCredential.Empty;
		}
		return true;
	}
}
