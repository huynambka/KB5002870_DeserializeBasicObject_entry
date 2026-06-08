using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal class SqlAzureBdcConnectionUtility
{
	private const string s_SqlAzureLobSystemName = "SQLAZURE";

	private static readonly string s_SsoProviderImplementationName = string.Format(CultureInfo.InvariantCulture, "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version={0}.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new object[1] { "16" });

	internal static void FixupBdcModelWithSqlAzureConnectionProperties(Guid appInstanceId, SPWeb web, string sqlAzureConnString, string sqlAzureSsoApplicationId)
	{
		SPFile bdcModelFile = BdcModelFileUtil.GetBdcModelFile(web);
		if (bdcModelFile == null || !bdcModelFile.Exists)
		{
			return;
		}
		SPList metadataCatalogDocLib = bdcModelFile.DocumentLibrary;
		SqlConnectionStringBuilder connectionString = new SqlConnectionStringBuilder(sqlAzureConnString);
		TemporaryDirectory tempBdcFileDirectory = new TemporaryDirectory();
		try
		{
			tempBdcFileDirectory.EnsureDirectoryExists();
			SecurityContext.RunAsProcess(delegate
			{
				using Stream bdcModelFileStream = bdcModelFile.OpenBinaryStream(SPOpenBinaryOptions.None);
				using Stream stream = File.Open(Path.Combine(tempBdcFileDirectory.FullPath, "BDCMetadata.bdcm"), FileMode.Create, FileAccess.ReadWrite);
				if (FixupSqlAzureLobSystemInstance(bdcModelFileStream, connectionString.DataSource, connectionString.InitialCatalog, sqlAzureSsoApplicationId, stream))
				{
					SPFileCollectionAddParameters parameters = new SPFileCollectionAddParameters
					{
						Overwrite = true
					};
					metadataCatalogDocLib.RootFolder.Files.Add(SPResourcePath.FromDecodedUrl("BDCMetadata.bdcm"), stream, parameters);
					ULS.SendTraceTag(1622684u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully updated the SQL Azure connection properties in the BDC model provisioned on the web {0} for App instance {1}", web.Url, appInstanceId);
					SPBdcConnectionAppPermissionProvider.GrantAppPermissionsOnTargetApplication(web, web.OAuthAppId, sqlAzureSsoApplicationId);
					ULS.SendTraceTag(1667097u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully granted permissions to App {0} on the Target Application {1} storing SQL Azure Db credentials.", web.OAuthAppId, sqlAzureSsoApplicationId);
					AllowAccessToTargetApplication(web, sqlAzureSsoApplicationId);
					ULS.SendTraceTag(1667098u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully updated the group claims on the Target Application {0} to include AllAuthenticatedUsers for App instance {1}.", sqlAzureSsoApplicationId, appInstanceId);
				}
			});
		}
		finally
		{
			if (tempBdcFileDirectory != null)
			{
				((IDisposable)tempBdcFileDirectory).Dispose();
			}
		}
	}

	private static bool FixupSqlAzureLobSystemInstance(Stream bdcModelFileStream, string sqlAzureServerName, string sqlAzureDbName, string sqlAzureSsoApplicationId, Stream outputFileStream)
	{
		XmlDocument xmlDocument = null;
		XmlNamespaceManager nsmgr = null;
		xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(bdcModelFileStream, out nsmgr);
		XmlNode sqlAzureLobSystemInstance = GetSqlAzureLobSystemInstance(xmlDocument, nsmgr);
		if (sqlAzureLobSystemInstance != null)
		{
			string lobSystemInstanceName = SPUtility.XmlGetAttrVal(sqlAzureLobSystemInstance, "Name");
			BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, "SQLAZURE", lobSystemInstanceName, "RdbConnection Data Source", sqlAzureServerName, nsmgr);
			BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, "SQLAZURE", lobSystemInstanceName, "RdbConnection Initial Catalog", sqlAzureDbName, nsmgr);
			BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, "SQLAZURE", lobSystemInstanceName, "SsoApplicationId", sqlAzureSsoApplicationId, nsmgr);
			BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, "SQLAZURE", lobSystemInstanceName, "SsoProviderImplementation", s_SsoProviderImplementationName, nsmgr);
			xmlDocument.Save(outputFileStream);
			return true;
		}
		return false;
	}

	private static void AllowAccessToTargetApplication(SPWeb web, string sqlAzureSsoApplicationId)
	{
		//IL_0049: Expected O, but got Unknown
		SecureStoreHelper secureStoreHelper = new SecureStoreHelper(web.Site);
		IList<SPClaim> adminClaims = null;
		IList<SPClaim> groupClaims = null;
		bool hasSystemClaim = false;
		Exception ex = null;
		try
		{
			secureStoreHelper.GetTargetApplicationClaims(sqlAzureSsoApplicationId, out adminClaims, out groupClaims, out hasSystemClaim);
			SPClaim allAuthUsersClaim = GetAllAuthUsersClaim();
			if (!groupClaims.Contains(allAuthUsersClaim))
			{
				groupClaims.Add(allAuthUsersClaim);
				secureStoreHelper.UpdateTargetApplicationClaims(sqlAzureSsoApplicationId, adminClaims, groupClaims, hasSystemClaim);
			}
		}
		catch (SecureStoreException ex2)
		{
			SecureStoreException ex3 = ex2;
			ex = (Exception)(object)ex3;
		}
		catch (SPEndpointAddressNotFoundException ex4)
		{
			ex = ex4;
		}
		if (ex != null)
		{
			ULS.SendTraceTag(1667099u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to update group claims for Target Application '{0}' in Secure Store. {1}", sqlAzureSsoApplicationId, ex.ToString());
			throw new SPException(string.Format(CultureInfo.CurrentCulture, "Failed to update group claims for Target Application '{0}' in Secure Store. {1}", new object[2] { sqlAzureSsoApplicationId, ex.Message }), ex);
		}
	}

	private static XmlNode GetSqlAzureLobSystemInstance(XmlDocument bdcXmlDoc, XmlNamespaceManager nsmgr)
	{
		return bdcXmlDoc.DocumentElement.SelectSingleNode("/ns:Model/ns:LobSystems/ns:LobSystem[@Name='SQLAZURE']/ns:LobSystemInstances/ns:LobSystemInstance[1]", nsmgr);
	}

	private static SPClaim GetAllAuthUsersClaim()
	{
		return SPAllUserClaimProvider.CreateAuthenticatedUserClaim(authenticated: true);
	}
}
