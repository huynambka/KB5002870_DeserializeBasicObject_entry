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

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CD3 RID: 3283
	internal class SqlAzureBdcConnectionUtility
	{
		// Token: 0x06008D1D RID: 36125 RVA: 0x003DF74C File Offset: 0x003DD94C
		internal static void FixupBdcModelWithSqlAzureConnectionProperties(Guid appInstanceId, SPWeb web, string sqlAzureConnString, string sqlAzureSsoApplicationId)
		{
			SqlAzureBdcConnectionUtility.<>c__DisplayClass1 CS$<>8__locals1 = new SqlAzureBdcConnectionUtility.<>c__DisplayClass1();
			CS$<>8__locals1.appInstanceId = appInstanceId;
			CS$<>8__locals1.web = web;
			CS$<>8__locals1.sqlAzureSsoApplicationId = sqlAzureSsoApplicationId;
			CS$<>8__locals1.bdcModelFile = BdcModelFileUtil.GetBdcModelFile(CS$<>8__locals1.web);
			if (CS$<>8__locals1.bdcModelFile == null || !CS$<>8__locals1.bdcModelFile.Exists)
			{
				return;
			}
			CS$<>8__locals1.metadataCatalogDocLib = CS$<>8__locals1.bdcModelFile.DocumentLibrary;
			CS$<>8__locals1.connectionString = new SqlConnectionStringBuilder(sqlAzureConnString);
			using (TemporaryDirectory tempBdcFileDirectory = new TemporaryDirectory())
			{
				tempBdcFileDirectory.EnsureDirectoryExists();
				SecurityContext.RunAsProcess(delegate
				{
					using (Stream stream = CS$<>8__locals1.bdcModelFile.OpenBinaryStream(SPOpenBinaryOptions.None))
					{
						using (Stream stream2 = File.Open(Path.Combine(tempBdcFileDirectory.FullPath, "BDCMetadata.bdcm"), FileMode.Create, FileAccess.ReadWrite))
						{
							bool flag = SqlAzureBdcConnectionUtility.FixupSqlAzureLobSystemInstance(stream, CS$<>8__locals1.connectionString.DataSource, CS$<>8__locals1.connectionString.InitialCatalog, CS$<>8__locals1.sqlAzureSsoApplicationId, stream2);
							if (flag)
							{
								SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters();
								spfileCollectionAddParameters.Overwrite = true;
								CS$<>8__locals1.metadataCatalogDocLib.RootFolder.Files.Add(SPResourcePath.FromDecodedUrl("BDCMetadata.bdcm"), stream2, spfileCollectionAddParameters);
								ULS.SendTraceTag(1622684U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully updated the SQL Azure connection properties in the BDC model provisioned on the web {0} for App instance {1}", new object[]
								{
									CS$<>8__locals1.web.Url,
									CS$<>8__locals1.appInstanceId
								});
								SPBdcConnectionAppPermissionProvider.GrantAppPermissionsOnTargetApplication(CS$<>8__locals1.web, CS$<>8__locals1.web.OAuthAppId, CS$<>8__locals1.sqlAzureSsoApplicationId);
								ULS.SendTraceTag(1667097U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully granted permissions to App {0} on the Target Application {1} storing SQL Azure Db credentials.", new object[]
								{
									CS$<>8__locals1.web.OAuthAppId,
									CS$<>8__locals1.sqlAzureSsoApplicationId
								});
								SqlAzureBdcConnectionUtility.AllowAccessToTargetApplication(CS$<>8__locals1.web, CS$<>8__locals1.sqlAzureSsoApplicationId);
								ULS.SendTraceTag(1667098U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully updated the group claims on the Target Application {0} to include AllAuthenticatedUsers for App instance {1}.", new object[] { CS$<>8__locals1.sqlAzureSsoApplicationId, CS$<>8__locals1.appInstanceId });
							}
						}
					}
				});
			}
		}

		// Token: 0x06008D1E RID: 36126 RVA: 0x003DF81C File Offset: 0x003DDA1C
		private static bool FixupSqlAzureLobSystemInstance(Stream bdcModelFileStream, string sqlAzureServerName, string sqlAzureDbName, string sqlAzureSsoApplicationId, Stream outputFileStream)
		{
			XmlNamespaceManager xmlNamespaceManager = null;
			XmlDocument xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(bdcModelFileStream, out xmlNamespaceManager);
			XmlNode sqlAzureLobSystemInstance = SqlAzureBdcConnectionUtility.GetSqlAzureLobSystemInstance(xmlDocument, xmlNamespaceManager);
			if (sqlAzureLobSystemInstance != null)
			{
				string text = SPUtility.XmlGetAttrVal(sqlAzureLobSystemInstance, "Name");
				BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, "SQLAZURE", text, "RdbConnection Data Source", sqlAzureServerName, xmlNamespaceManager);
				BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, "SQLAZURE", text, "RdbConnection Initial Catalog", sqlAzureDbName, xmlNamespaceManager);
				BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, "SQLAZURE", text, "SsoApplicationId", sqlAzureSsoApplicationId, xmlNamespaceManager);
				BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, "SQLAZURE", text, "SsoProviderImplementation", SqlAzureBdcConnectionUtility.s_SsoProviderImplementationName, xmlNamespaceManager);
				xmlDocument.Save(outputFileStream);
				return true;
			}
			return false;
		}

		// Token: 0x06008D1F RID: 36127 RVA: 0x003DF8A8 File Offset: 0x003DDAA8
		private static void AllowAccessToTargetApplication(SPWeb web, string sqlAzureSsoApplicationId)
		{
			SecureStoreHelper secureStoreHelper = new SecureStoreHelper(web.Site);
			IList<SPClaim> list = null;
			IList<SPClaim> list2 = null;
			bool flag = false;
			Exception ex = null;
			try
			{
				secureStoreHelper.GetTargetApplicationClaims(sqlAzureSsoApplicationId, out list, out list2, out flag);
				SPClaim allAuthUsersClaim = SqlAzureBdcConnectionUtility.GetAllAuthUsersClaim();
				if (!list2.Contains(allAuthUsersClaim))
				{
					list2.Add(allAuthUsersClaim);
					secureStoreHelper.UpdateTargetApplicationClaims(sqlAzureSsoApplicationId, list, list2, flag);
				}
			}
			catch (SecureStoreException ex2)
			{
				ex = ex2;
			}
			catch (SPEndpointAddressNotFoundException ex3)
			{
				ex = ex3;
			}
			if (ex != null)
			{
				ULS.SendTraceTag(1667099U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to update group claims for Target Application '{0}' in Secure Store. {1}", new object[]
				{
					sqlAzureSsoApplicationId,
					ex.ToString()
				});
				throw new SPException(string.Format(CultureInfo.CurrentCulture, "Failed to update group claims for Target Application '{0}' in Secure Store. {1}", new object[] { sqlAzureSsoApplicationId, ex.Message }), ex);
			}
		}

		// Token: 0x06008D20 RID: 36128 RVA: 0x003DF990 File Offset: 0x003DDB90
		private static XmlNode GetSqlAzureLobSystemInstance(XmlDocument bdcXmlDoc, XmlNamespaceManager nsmgr)
		{
			return bdcXmlDoc.DocumentElement.SelectSingleNode("/ns:Model/ns:LobSystems/ns:LobSystem[@Name='SQLAZURE']/ns:LobSystemInstances/ns:LobSystemInstance[1]", nsmgr);
		}

		// Token: 0x06008D21 RID: 36129 RVA: 0x003DF9B0 File Offset: 0x003DDBB0
		private static SPClaim GetAllAuthUsersClaim()
		{
			return SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true);
		}

		// Token: 0x04004EFE RID: 20222
		private const string s_SqlAzureLobSystemName = "SQLAZURE";

		// Token: 0x04004EFF RID: 20223
		private static readonly string s_SsoProviderImplementationName = string.Format(CultureInfo.InvariantCulture, "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version={0}.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new object[] { "16" });
	}
}
