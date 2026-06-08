using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000672 RID: 1650
	[ClientCallableType(Name = "AppBdcCatalog", ServerTypeId = "{8D36B2B8-5B9A-49a8-892B-5E9539FAF4E8}", ScriptClientNamespace = "SP.BusinessData", ManagedClientNamespace = "Microsoft.BusinessData.MetadataModel")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPAppBdcCatalog
	{
		// Token: 0x06004110 RID: 16656 RVA: 0x002089E0 File Offset: 0x00206BE0
		public SPAppBdcCatalog(SPWeb installWeb, Guid appInstanceId)
		{
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(installWeb, appInstanceId);
			if (appInstance.AppWebRelativeUrl == null)
			{
				throw new InvalidOperationException(SPResource.GetString("AppWebDoesNotExistForBdcApp", new object[] { appInstanceId }));
			}
			this.m_appWeb = installWeb.Site.OpenWeb(appInstance.AppWebRelativeUrl.ToString().Trim(new char[] { '/' }));
		}

		// Token: 0x06004111 RID: 16657 RVA: 0x00208A58 File Offset: 0x00206C58
		public SPAppBdcCatalog(SPWeb appWeb)
		{
			if (!appWeb.IsAppWeb)
			{
				throw new InvalidOperationException(SPResource.GetString("ContextWebIsNotAppWeb", new object[] { appWeb.Url }));
			}
			this.m_appWeb = appWeb;
		}

		// Token: 0x06004112 RID: 16658 RVA: 0x00208A9C File Offset: 0x00206C9C
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "Entity with the given parameters cannot be found.")]
		[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
		internal Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.Entity GetEntity([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string @namespace, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string name)
		{
			IEntity entity = null;
			try
			{
				IMetadataCatalog fileBackedMetadataCatalog = BdcClientUtil.GetFileBackedMetadataCatalog(this.m_appWeb, null);
				entity = fileBackedMetadataCatalog.GetEntity(@namespace, name);
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_appWeb, ex.Message);
				throw;
			}
			return new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.Entity(entity);
		}

		// Token: 0x06004113 RID: 16659 RVA: 0x00208AF0 File Offset: 0x00206CF0
		[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "LobSystem does not exist in the business data metadata catalog file.")]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Tried to read a property which is not in the list of properties whose value can be read.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
		internal string GetLobSystemProperty([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "allowedproperties", Value = "The allowed properties whose value can be read are WcfMexDocumentUrl, ODataServiceMetadataUrl and ODataConnectionSettingsId.")] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string propertyName)
		{
			if (string.IsNullOrEmpty(lobSystemName))
			{
				throw new ArgumentNullException("lobSystemName");
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException("propertyName");
			}
			string property;
			try
			{
				property = BdcModelFileUtil.GetProperty(this.m_appWeb, lobSystemName, null, propertyName);
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_appWeb, ex.Message);
				throw;
			}
			return property;
		}

		// Token: 0x06004114 RID: 16660 RVA: 0x00208B5C File Offset: 0x00206D5C
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Tried to set a property which is not in the list of properties whose value can be set.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
		[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
		[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "LobSystem does not exist in the business data metadata catalog file.")]
		internal void SetLobSystemProperty([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "allowedproperties", Value = "The allowed properties whose value can be set are WcfMexDocumentUrl, ODataServiceMetadataUrl and ODataConnectionSettingsId.")] string propertyName, string propertyValue)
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
				BdcModelFileUtil.SetProperty(this.m_appWeb, lobSystemName, null, propertyName, propertyValue);
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_appWeb, ex.Message);
				throw;
			}
		}

		// Token: 0x06004115 RID: 16661 RVA: 0x00208BC4 File Offset: 0x00206DC4
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "Either the LobSystem or LobSystemInstance does not exist in the business data metadata catalog file.")]
		[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Tried to read a property which is not in the list of properties whose value can be read.")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
		internal string GetLobSystemInstanceProperty([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemInstanceName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "allowedproperties", Value = "The allowed properties whose value can be read are WcfEndpointAddress, ODataServiceUrl, RdbConnection Data Source and ODataConnectionSettingsId.")] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string propertyName)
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
			string property;
			try
			{
				property = BdcModelFileUtil.GetProperty(this.m_appWeb, lobSystemName, lobSystemInstanceName, propertyName);
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_appWeb, ex.Message);
				throw;
			}
			return property;
		}

		// Token: 0x06004116 RID: 16662 RVA: 0x00208C40 File Offset: 0x00206E40
		[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Tried to set a property which is not in the list of properties whose value can be set.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
		[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "Either the LobSystem or LobSystemInstance does not exist in the business data metadata catalog file.")]
		internal void SetLobSystemInstanceProperty([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string lobSystemInstanceName, [ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "allowedproperties", Value = "The allowed properties whose value can be set are WcfEndpointAddress, ODataServiceUrl, RdbConnection Data Source and ODataConnectionSettingsId.")] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string propertyName, string propertyValue)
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
				BdcModelFileUtil.SetProperty(this.m_appWeb, lobSystemName, lobSystemInstanceName, propertyName, propertyValue);
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_appWeb, ex.Message);
				throw;
			}
		}

		// Token: 0x06004117 RID: 16663 RVA: 0x00208CBC File Offset: 0x00206EBC
		[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "Either the LobSystem or LobSystemInstance does not exist in the business data metadata catalog file.")]
		[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
		[ClientCallableMethod]
		internal string GetConnectionId([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string lobSystemInstanceName)
		{
			if (string.IsNullOrEmpty(lobSystemName))
			{
				throw new ArgumentNullException("lobSystemName");
			}
			if (string.IsNullOrEmpty(lobSystemInstanceName))
			{
				throw new ArgumentNullException("lobSystemInstanceName");
			}
			string property;
			try
			{
				property = BdcModelFileUtil.GetProperty(this.m_appWeb, lobSystemName, lobSystemInstanceName, "ODataConnectionSettingsId");
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_appWeb, ex.Message);
				throw;
			}
			return property;
		}

		// Token: 0x06004118 RID: 16664 RVA: 0x00208D2C File Offset: 0x00206F2C
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "connectionsnotreadable", ErrorType = typeof(SPException), Condition = "The list of external connections could not be retrieved.")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
		[ClientCallableExceptionConstraint(FixedId = "argumentinvalid", ErrorType = typeof(ArgumentException), Condition = "Either the LobSystem or LobSystemInstance does not exist in the business data metadata catalog file or an external connection with the name connectionId does not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "bdcmodelfilenotfound", ErrorType = typeof(FileNotFoundException), Condition = "Business data metadata catalog file not found.")]
		internal void SetConnectionId([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string lobSystemName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string lobSystemInstanceName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string connectionId)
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
				SPUtility.ThrowArgumentExceptionWithTraceTag(2183957U, ULSCat.msoulscat_WSS_General, "connectionId", typeof(ArgumentException), "BdcConnectionNotExists", new object[] { connectionId });
			}
			try
			{
				BdcModelFileUtil.SetProperty(this.m_appWeb, lobSystemName, lobSystemInstanceName, "ODataConnectionSettingsId", connectionId);
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_appWeb, ex.Message);
				throw;
			}
			bool flag = SPBdcConnectionAppPermissionProvider.IsBdcMetadataConnectionExist(connectionId);
			if (flag)
			{
				try
				{
					BdcModelFileUtil.SetProperty(this.m_appWeb, lobSystemName, null, "ODataConnectionSettingsId", connectionId);
				}
				catch (Exception ex2)
				{
					BdcClientUtil.LogBcsErrorToUsageProvider(this.m_appWeb, ex2.Message);
					throw;
				}
			}
		}

		// Token: 0x06004119 RID: 16665 RVA: 0x00208E28 File Offset: 0x00207028
		[ClientCallableExceptionConstraint(FixedId = "connectionsnotreadable", ErrorType = typeof(SPException), Condition = "The list of external connections which the App has permissions to could not be retrieved.")]
		[ClientCallableMethod]
		internal string[] GetPermissibleConnections()
		{
			string text = string.Empty;
			if (SPAppRequestContext.Current != null)
			{
				text = SPAppRequestContext.Current.AppIdentifier;
			}
			else
			{
				text = this.m_appWeb.OAuthAppId;
			}
			string[] permissibleConnectionsForApp;
			try
			{
				permissibleConnectionsForApp = SPBdcConnectionAppPermissionProvider.GetPermissibleConnectionsForApp(SPServiceContext.GetContext(this.m_appWeb.Site), text, true);
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.m_appWeb, ex.Message);
				throw;
			}
			return permissibleConnectionsForApp;
		}

		// Token: 0x040029D8 RID: 10712
		private SPWeb m_appWeb;
	}
}
