using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid.Cmdlet;

[Cmdlet("Copy", "SPContentTypes")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class SPCmdletMigrateSPContentTypes : SPCmdlet
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public Uri LocalSiteUrl { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public string LocalTermStoreName { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public Uri RemoteSiteUrl { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public string[] ContentTypeNames { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public PSCredential Credential { get; set; }

	[Parameter(Mandatory = false)]
	public string AuthEndpoint { get; set; }

	[Parameter(Mandatory = false)]
	public string GraphApiEndPoint { get; set; }

	protected override void InternalValidate()
	{
	}

	protected override void InternalProcessRecord()
	{
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected O, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected O, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Expected O, but got Unknown
		TermStore localTermStore = TermStoreFactory.GetLocalTermStore(LocalSiteUrl, LocalTermStoreName);
		CommonUtilities.ConfirmNotNull(localTermStore, "localTermStore");
		Uri uri = null;
		uri = ((!RemoteSiteUrl.AbsolutePath.StartsWith("/sites/contentTypeHub/", StringComparison.InvariantCultureIgnoreCase)) ? new Uri(new Uri(RemoteSiteUrl.Scheme + "://" + RemoteSiteUrl.Host), "/sites/contentTypeHub/") : RemoteSiteUrl);
		ClientContext clientContext = TermStoreFactory.GetRemoteClientContext(uri, Credential.UserName, Credential.Password, isReplication: false, "ContentTypeMigration");
		CommonUtilities.ConfirmNotNull(clientContext, "clientContext");
		TermStore remoteTermStore = TermStoreFactory.GetRemoteTermStore((ClientRuntimeContext)(object)clientContext);
		CommonUtilities.ConfirmNotNull(remoteTermStore, "remoteTermStore");
		TaxonomyUserPrincipalNameMapper taxonomyUserPrincipalNameMapper = new TaxonomyUserPrincipalNameMapper(LocalSiteUrl, new UserCredential
		{
			UserName = Credential.UserName,
			Password = Credential.Password
		}, AuthEndpoint, GraphApiEndPoint);
		CommonUtilities.ConfirmNotNull(taxonomyUserPrincipalNameMapper, "principalNameMapper");
		try
		{
			Uri endPointUrl = new Uri(RemoteSiteUrl, "/_layouts/15/WsaUpload.ashx");
			ManagedWsaClient client = new ManagedWsaClient(endPointUrl);
			TaxonomyUserEngagement.Client = client;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22902407u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "[Hybrid Content Type] Failed to initial the SLAPI client before migration: {0}", ex);
		}
		DateTime utcNow = DateTime.UtcNow;
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		List<SPContentType> list = new List<SPContentType>();
		try
		{
			ULS.SendTraceTag(22902408u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[Hybrid Content Type] Start to check the selected content types.");
			Console.WriteLine(Resources.GetString("ContentTypeMigrationBeginCheck"));
			SPSite val = new SPSite(LocalSiteUrl.AbsoluteUri);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				foreach (SPContentType item in (SPBaseCollection)rootWeb.ContentTypes)
				{
					SPContentType val2 = item;
					if (val2.Group != "_Hidden")
					{
						dictionary[val2.Name] = ((object)val2.Id/*cast due to .constrained prefix*/).ToString();
					}
				}
				string[] contentTypeNames = ContentTypeNames;
				foreach (string text in contentTypeNames)
				{
					dictionary.TryGetValue(text, out var value);
					if (value != null)
					{
						dictionary2[text] = value;
						continue;
					}
					Console.WriteLine(Resources.GetString("ContentTypeMigrationInvalidInput"), text);
					throw new InvalidOperationException();
				}
				foreach (KeyValuePair<string, string> item2 in dictionary2)
				{
					dictionary3[item2.Value] = item2.Key;
				}
				ContentTypeCollection remoteCSOMContentTypes = null;
				CommonUtilities.RunCsomQueryWithRetries(delegate
				{
					remoteCSOMContentTypes = clientContext.Web.ContentTypes;
					((ClientRuntimeContext)clientContext).Load<ContentTypeCollection>(remoteCSOMContentTypes, new Expression<Func<ContentTypeCollection, object>>[1]
					{
						(ContentTypeCollection cts) => ClientObjectQueryableExtension.Include<ContentType>((IQueryable<ContentType>)cts, new Expression<Func<ContentType, object>>[2]
						{
							(ContentType ct) => ct.StringId,
							(ContentType ct) => ct.Name
						})
					});
					((ClientRuntimeContext)clientContext).ExecuteQuery();
				}, 3);
				foreach (ContentType item3 in (ClientObjectCollection<ContentType>)(object)remoteCSOMContentTypes)
				{
					if (dictionary2.Keys.Contains(item3.Name) || dictionary2.Values.Contains(item3.StringId))
					{
						ULS.SendTraceTag(22902409u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[Hybrid Content Type] Conflict encountered: SPO Content Type Name: {0}. SPO Content Type Id: {1}", item3.Name, item3.StringId);
						throw new SPException(Resources.GetFormattedString("ContentTypeMigrationSameNameOrIdError", item3.Name));
					}
				}
				foreach (SPContentType item4 in (SPBaseCollection)rootWeb.ContentTypes)
				{
					SPContentType val3 = item4;
					if (dictionary2.Keys.Contains(val3.Name))
					{
						list.Add(val3);
					}
				}
				ULS.SendTraceTag(22902410u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[Hybrid Content Type] Finished checking the selected content types. {0} content types are ready to be migrated.", list.Count);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			MigrateContentTypes(localTermStore, remoteTermStore, list, clientContext, taxonomyUserPrincipalNameMapper);
			Console.WriteLine(Resources.GetString("ContentTypeMigrationFinish"));
			TaxonomyUserEngagement.WriteLog("SharePointHybridContentType_MigrationSucceeded", null, (DateTime.UtcNow - utcNow).TotalMilliseconds);
		}
		catch (Exception exception)
		{
			TaxonomyUserEngagement.WriteException("SharePointHybridContentType_MigrationFailed", exception, null, (DateTime.UtcNow - utcNow).TotalMilliseconds);
			throw;
		}
		finally
		{
			TaxonomyUserEngagement.Flush();
		}
	}

	private void MigrateContentTypes(TermStore localTermStore, TermStore remoteTermStore, List<SPContentType> contentTypes, ClientContext clientContext, TaxonomyUserPrincipalNameMapper principalNameMapper)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(contentTypes, "contentTypes");
		_ = DateTime.UtcNow;
		TaxonomyUserEngagement.WriteLog("SharePointHybridContentType_MigrationStarted");
		Console.WriteLine(Resources.GetString("ContentTypeMigrationBegin"));
		string text = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		ExportHelper exportHelper = null;
		ULS.SendTraceTag(22902411u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[Hybrid Content Type]: Start to migrate {0} contentTypes under {1}", contentTypes.Count, text);
		try
		{
			SPSite val = new SPSite(LocalSiteUrl.AbsoluteUri);
			try
			{
				exportHelper = new ExportHelper(localTermStore.SharedServiceProxy, val, text);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			foreach (SPContentType contentType in contentTypes)
			{
				dictionary.Add(exportHelper.Export(contentType), ((object)contentType.Id/*cast due to .constrained prefix*/).ToString());
			}
			ULS.SendTraceTag(22902412u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[Hybrid Content Type]: Start to modify the term store id and user identity of the packages");
			ContentTypeReplicationStatus replicationStatus = ContentTypeReplicationStatus.Successful;
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				string key = HybridContentTypeUtility.ModifyContentTypePackage(text, item.Key, remoteTermStore.Id, localTermStore.Id, principalNameMapper, ref replicationStatus, isReplicate: false, isMigrate: true);
				dictionary2.Add(key, item.Value);
			}
			if ((replicationStatus & ContentTypeReplicationStatus.IdMappingFailure) == ContentTypeReplicationStatus.IdMappingFailure)
			{
				Console.WriteLine(Resources.GetString("ContentTypeMigrationIDMappingFailure").Replace("\\n", "\n"));
				while (true)
				{
					string text2 = Console.ReadLine();
					if (text2 != null)
					{
						string a = text2.Trim();
						if (string.Equals(a, "Y", StringComparison.OrdinalIgnoreCase))
						{
							break;
						}
						if (string.Equals(a, "N", StringComparison.OrdinalIgnoreCase))
						{
							TaxonomyUserEngagement.WriteLog("SharePointHybridContentType_MigrationAbortedAsIdMappingFailure");
							return;
						}
						Console.WriteLine(Resources.GetString("ContentTypeMigrationIDMappingFailure").Replace("\\n", "\n"));
					}
				}
				TaxonomyUserEngagement.WriteLog("SharePointHybridContentType_MigrationIgnoreIdMappingFailure");
			}
			ULS.SendTraceTag(22902413u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[Hybrid Content Type]: Succeeded modifying the packages to be migrated");
			foreach (KeyValuePair<string, string> keyValuePair in dictionary2)
			{
				ULSCat msoulscat_OSRV_Taxonomy = ULSCat.msoulscat_OSRV_Taxonomy;
				object[] array = new object[2];
				KeyValuePair<string, string> keyValuePair2 = keyValuePair;
				array[0] = keyValuePair2.Value;
				KeyValuePair<string, string> keyValuePair3 = keyValuePair;
				array[1] = keyValuePair3.Key;
				ULS.SendTraceTag(22902414u, msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[Hybrid Content Type]: Uploading package: {0} under {1}", array);
				Action codeToRunWithRetries = delegate
				{
					KeyValuePair<string, string> keyValuePair4 = keyValuePair;
					using FileStream fileStream = File.OpenRead(keyValuePair4.Key);
					TermStore obj = remoteTermStore;
					KeyValuePair<string, string> keyValuePair5 = keyValuePair;
					obj.UploadPackages(keyValuePair5.Value, (Stream)fileStream, string.Empty, 0);
					((ClientObject)remoteTermStore).Context.ExecuteQuery();
				};
				CommonUtilities.RunCsomQueryWithRetries(codeToRunWithRetries, 3);
			}
			ULS.SendTraceTag(22902415u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[Hybrid Content Type]: Succeeded uploading all the package");
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(22902416u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "[Hybrid Content Type]: Failed to upload all the package");
			throw;
		}
		finally
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			if (directoryInfo.Exists)
			{
				directoryInfo.Delete(recursive: true);
			}
		}
	}
}
