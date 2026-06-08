using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "AppBdcCatalog", ServerTypeId = "{8D36B2B8-5B9A-49a8-892B-5E9539FAF4E8}", ScriptClientNamespace = "SP.BusinessData", ManagedClientNamespace = "Microsoft.BusinessData.MetadataModel")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPAppBdcCatalog
{
	private SPWeb m_appWeb;

	public SPAppBdcCatalog(SPWeb installWeb, Guid appInstanceId)
	{
		SPAppInstance appInstance = SPAppCatalog.GetAppInstance(installWeb, appInstanceId);
		if (appInstance.AppWebRelativeUrl == null)
		{
			throw new InvalidOperationException(SPResource.GetString("AppWebDoesNotExistForBdcApp", appInstanceId));
		}
		m_appWeb = installWeb.Site.OpenWeb(appInstance.AppWebRelativeUrl.ToString().Trim('/'));
	}

	public SPAppBdcCatalog(SPWeb appWeb)
	{
		if (!appWeb.IsAppWeb)
		{
			throw new InvalidOperationException(SPResource.GetString("ContextWebIsNotAppWeb", appWeb.Url));
		}
		m_appWeb = appWeb;
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
	[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "Entity with the given parameters cannot be found.")]
	[ClientCallableMethod]
	internal Entity GetEntity([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string @namespace, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string name)
	{
		IMetadataCatalog val = null;
		IEntity val2 = null;
		try
		{
			val = BdcClientUtil.GetFileBackedMetadataCatalog(m_appWeb);
			val2 = val.GetEntity(@namespace, name);
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(m_appWeb, ex.Message);
			throw;
		}
		return new Entity(val2);
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "LobSystem does not exist in the business data metadata catalog file.")]
	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
	[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
	[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Tried to read a property which is not in the list of properties whose value can be read.")]
	[ClientCallableMethod]
	internal string GetLobSystemProperty([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "allowedproperties", Value = "The allowed properties whose value can be read are WcfMexDocumentUrl, ODataServiceMetadataUrl and ODataConnectionSettingsId.")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string propertyName)
	{
		if (string.IsNullOrEmpty(lobSystemName))
		{
			throw new ArgumentNullException("lobSystemName");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		try
		{
			return BdcModelFileUtil.GetProperty(m_appWeb, lobSystemName, null, propertyName);
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(m_appWeb, ex.Message);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "LobSystem does not exist in the business data metadata catalog file.")]
	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
	[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
	[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Tried to set a property which is not in the list of properties whose value can be set.")]
	[ClientCallableMethod]
	internal void SetLobSystemProperty([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "allowedproperties", Value = "The allowed properties whose value can be set are WcfMexDocumentUrl, ODataServiceMetadataUrl and ODataConnectionSettingsId.")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string propertyName, string propertyValue)
	{
		if (string.IsNullOrEmpty(lobSystemName))
		{
			throw new ArgumentNullException("lobSystemName");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		try
		{
			BdcModelFileUtil.SetProperty(m_appWeb, lobSystemName, null, propertyName, propertyValue);
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(m_appWeb, ex.Message);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "Either the LobSystem or LobSystemInstance does not exist in the business data metadata catalog file.")]
	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
	[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
	[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Tried to read a property which is not in the list of properties whose value can be read.")]
	[ClientCallableMethod]
	internal string GetLobSystemInstanceProperty([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemInstanceName, [ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "allowedproperties", Value = "The allowed properties whose value can be read are WcfEndpointAddress, ODataServiceUrl, RdbConnection Data Source and ODataConnectionSettingsId.")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string propertyName)
	{
		if (string.IsNullOrEmpty(lobSystemName))
		{
			throw new ArgumentNullException("lobSystemName");
		}
		if (string.IsNullOrEmpty(lobSystemInstanceName))
		{
			throw new ArgumentNullException("lobSystemInstanceName");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		try
		{
			return BdcModelFileUtil.GetProperty(m_appWeb, lobSystemName, lobSystemInstanceName, propertyName);
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(m_appWeb, ex.Message);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "Either the LobSystem or LobSystemInstance does not exist in the business data metadata catalog file.")]
	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
	[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
	[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Tried to set a property which is not in the list of properties whose value can be set.")]
	[ClientCallableMethod]
	internal void SetLobSystemInstanceProperty([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemInstanceName, [ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "allowedproperties", Value = "The allowed properties whose value can be set are WcfEndpointAddress, ODataServiceUrl, RdbConnection Data Source and ODataConnectionSettingsId.")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string propertyName, string propertyValue)
	{
		if (string.IsNullOrEmpty(lobSystemName))
		{
			throw new ArgumentNullException("lobSystemName");
		}
		if (string.IsNullOrEmpty(lobSystemInstanceName))
		{
			throw new ArgumentNullException("lobSystemInstanceName");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		try
		{
			BdcModelFileUtil.SetProperty(m_appWeb, lobSystemName, lobSystemInstanceName, propertyName, propertyValue);
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(m_appWeb, ex.Message);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "Either the LobSystem or LobSystemInstance does not exist in the business data metadata catalog file.")]
	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
	[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
	[ClientCallableMethod]
	internal string GetConnectionId([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemInstanceName)
	{
		if (string.IsNullOrEmpty(lobSystemName))
		{
			throw new ArgumentNullException("lobSystemName");
		}
		if (string.IsNullOrEmpty(lobSystemInstanceName))
		{
			throw new ArgumentNullException("lobSystemInstanceName");
		}
		try
		{
			return BdcModelFileUtil.GetProperty(m_appWeb, lobSystemName, lobSystemInstanceName, "ODataConnectionSettingsId");
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(m_appWeb, ex.Message);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "Either the LobSystem or LobSystemInstance does not exist in the business data metadata catalog file or an external connection with the name connectionId does not exist.")]
	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
	[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
	[ClientCallableExceptionConstraint(FixedId = "connectionsnotreadable", ErrorType = typeof(SPException), Condition = "The list of external connections could not be retrieved.")]
	[ClientCallableMethod]
	internal void SetConnectionId([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemInstanceName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string connectionId)
	{
		if (string.IsNullOrEmpty(lobSystemName))
		{
			throw new ArgumentNullException("lobSystemName");
		}
		if (string.IsNullOrEmpty(lobSystemInstanceName))
		{
			throw new ArgumentNullException("lobSystemInstanceName");
		}
		if (string.IsNullOrEmpty(connectionId))
		{
			throw new ArgumentNullException("connectionId");
		}
		if (!SPBdcConnectionAppPermissionProvider.IsBdcConnectionExist(connectionId))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2183957u, ULSCat.msoulscat_WSS_General, "connectionId", typeof(ArgumentException), "BdcConnectionNotExists", connectionId);
		}
		try
		{
			BdcModelFileUtil.SetProperty(m_appWeb, lobSystemName, lobSystemInstanceName, "ODataConnectionSettingsId", connectionId);
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(m_appWeb, ex.Message);
			throw;
		}
		if (SPBdcConnectionAppPermissionProvider.IsBdcMetadataConnectionExist(connectionId))
		{
			try
			{
				BdcModelFileUtil.SetProperty(m_appWeb, lobSystemName, null, "ODataConnectionSettingsId", connectionId);
			}
			catch (Exception ex2)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(m_appWeb, ex2.Message);
				throw;
			}
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "connectionsnotreadable", ErrorType = typeof(SPException), Condition = "The list of external connections which the App has permissions to could not be retrieved.")]
	[ClientCallableMethod]
	internal string[] GetPermissibleConnections()
	{
		string empty = string.Empty;
		empty = ((SPAppRequestContext.Current == null) ? m_appWeb.OAuthAppId : SPAppRequestContext.Current.AppIdentifier);
		try
		{
			return SPBdcConnectionAppPermissionProvider.GetPermissibleConnectionsForApp(SPServiceContext.GetContext(m_appWeb.Site), empty);
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(m_appWeb, ex.Message);
			throw;
		}
	}
}
