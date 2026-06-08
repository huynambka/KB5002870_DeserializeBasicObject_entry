using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

public abstract class SPClientSideThirdPartyComponentProvider : IClientSideThirdPartyComponentProvider
{
	private const uint MaxItemsPerQuery = 200u;

	private const uint MaxItemLimitForFullCacheLoad = 200u;

	internal const string ComponentManifestRelativeUrl = "Lists/ComponentManifests";

	private static readonly Guid FixPagingKillSwitch = new Guid("{0AAF63CD-133F-4791-80FC-24ED3788BC35}");

	private static readonly Guid AddAssetPackagingEngagementLogKillSwitch = new Guid("{F81C3651-DB66-4E1B-8144-FB94F24B1290}");

	private static readonly Guid EmptyComponentsKillSwitch = new Guid("{471CEF22-BEF6-4F9F-A732-9172F8B7213A}");

	internal static readonly Guid ReturnNullListInsteadOfThrowingKillSwitch = new Guid("{7D0D5B1E-16A4-4C1E-85C5-84AAF14613E8}");

	private static SPResourcePath ClientSideAssetLibraryRelativePath = SPResourcePath.FromDecodedUrl("ClientSideAssets");

	private static readonly Guid ClientSideAssetsLoggingKillSwitch = new Guid("{DD6D8C15-D073-471D-A445-1589F2A5997C}");

	private static readonly Guid GetAllFieldsInViewKillSwitch = new Guid("{2A8AE9AE-EC2F-4227-9B03-5DD0EBEA48A7}");

	private static string ClientSideAssetLibraryBareUrlPlaceholder = "HTTPS://SPCLIENTSIDEASSETLIBRARY/";

	private SPWeb currentWeb;

	protected internal SPCorporateCatalogUtils CorporateCatalogUtils { protected get; set; }

	internal IFeatureMetadataBuilder FeatureMetadataBuilder { private get; set; }

	internal IClientSideComponentMetadataExtractorInternal ClientSideComponentMetadataExtractor { private get; set; }

	protected SPWeb Web
	{
		get
		{
			return currentWeb;
		}
		private set
		{
			currentWeb = value;
		}
	}

	protected abstract bool IsSiteCollectionScoped { get; }

	public SPClientSideThirdPartyComponentProvider()
	{
	}

	internal SPClientSideThirdPartyComponentProvider(SPWeb web)
	{
		Initialize(web);
	}

	public void Initialize(SPWeb web)
	{
		Web = web;
		CorporateCatalogUtils = new SPCorporateCatalogUtils();
		FeatureMetadataBuilder = new SPFeatureMetadataBuilder();
		ClientSideComponentMetadataExtractor = new SPClientSideComponentMetadataExtractor();
	}

	internal int GetNotFoundComponents(SPClientSideComponentQueryResultCollection requests)
	{
		int num = 0;
		if (requests.HasNotFoundComponents && FeatureEnabled())
		{
			SPQuery query = BuildQuery(requests.NotFoundComponents, includeView: true);
			List<SPClientSideComponentQueryResult> list = QueryComponentManifestList(query);
			foreach (SPClientSideComponentQueryResult item in list)
			{
				if (!string.IsNullOrEmpty(item.Manifest))
				{
					ULS.SendTraceTag(18974089u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Manifest length: {0}", item.Manifest.Length);
				}
				if (requests.SetQueryResult(item))
				{
					num++;
					SPUserEngagement.WriteLog("ThirdPartyGetComponentManifest", new Dictionary<string, object> { { "ComponentId", item.IdGuid } });
				}
			}
		}
		return num;
	}

	protected abstract bool FeatureEnabled();

	protected abstract SPList ComponentManifestList();

	private void AddToCache(SPClientSideComponentQueryResult manifest)
	{
		if (Web.Site.SafeSubScriptionId != Guid.Empty)
		{
			SPClientSideCachedThirdPartyComponentProvider.AddQueryResultToCache(manifest, Web.Site.SafeSubScriptionId, Web.Site.ID, IsSiteCollectionScoped);
		}
	}

	internal IEnumerable<SPClientSideComponentQueryResult> GetComponents(SPClientSideComponentType componentType)
	{
		IEnumerable<SPClientSideComponentQueryResult> result = Enumerable.Empty<SPClientSideComponentQueryResult>();
		if (FeatureEnabled())
		{
			SPQuery query = BuildQuery(componentType);
			List<SPClientSideComponentQueryResult> list = QueryComponentManifestList(query);
			List<SPClientSideComponentQueryResult> list2 = new List<SPClientSideComponentQueryResult>();
			foreach (SPClientSideComponentQueryResult item in list)
			{
				if (item.ComponentType == componentType)
				{
					list2.Add(item);
				}
			}
			result = list2;
		}
		return result;
	}

	private List<SPClientSideComponentQueryResult> QueryComponentManifestList(SPQuery query)
	{
		List<SPClientSideComponentQueryResult> list = new List<SPClientSideComponentQueryResult>();
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems | SPBasePermissions.Open | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseRemoteAPIs))
		{
			SPList sPList = ComponentManifestList();
			if (sPList != null)
			{
				SPQuery sPQuery;
				if ((long)sPList.ItemCount < 200L)
				{
					sPQuery = new SPQuery();
					sPQuery.RowLimit = 200u;
					if (!SPKillSwitch.IsActivated(GetAllFieldsInViewKillSwitch, "3/17/2018", "Use views when querying component manifest") && query.ViewFieldsOnly)
					{
						sPQuery.ViewFieldsOnly = true;
						sPQuery.ViewFields = query.ViewFields;
					}
				}
				else
				{
					sPQuery = query;
					SPUserEngagement.WriteLog("SPFxCacheSingleLoad", new Dictionary<string, object> { { "NumberOfComponents", sPList.ItemCount } });
				}
				do
				{
					SPListItemCollection items = sPList.GetItems(sPQuery);
					foreach (SPListItem item in items)
					{
						string text = item[Constants.ClientComponentIdFieldId] as string;
						if (!Guid.TryParse(text, out var _))
						{
							continue;
						}
						SPClientSideComponentQueryResult sPClientSideComponentQueryResult = new SPClientSideComponentQueryResult();
						sPClientSideComponentQueryResult.Id = text;
						try
						{
							if (item[Constants.DisabledFieldId] == null || !(bool)item[Constants.DisabledFieldId])
							{
								if (Enum.TryParse<SPClientSideComponentType>(item[Constants.ClientComponentTypeFieldId] as string, out var result2))
								{
									sPClientSideComponentQueryResult.ComponentType = result2;
								}
								else
								{
									ULS.SendTraceTag(17694870u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to parse the component type");
								}
								sPClientSideComponentQueryResult.Manifest = item[Constants.ClientComponentManifestFieldId] as string;
								sPClientSideComponentQueryResult.Name = item[Constants.ClientComponentNameFieldId] as string;
								if (Guid.TryParse(item[Constants.FeatureIdFieldId] as string, out var result3))
								{
									sPClientSideComponentQueryResult.FeatureId = result3;
								}
								else
								{
									ULS.SendTraceTag(19443867u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "FeatureId field does not contain a valid guid.");
								}
								sPClientSideComponentQueryResult.ManifestObject.IsInternal = false;
								if (!item.Fields.Contains(Constants.ReturnIfCustomScriptDisabledFieldId) || item[Constants.ReturnIfCustomScriptDisabledFieldId] == null)
								{
									sPClientSideComponentQueryResult.ReturnIfCustomScriptDisabled = true;
								}
								else
								{
									sPClientSideComponentQueryResult.ReturnIfCustomScriptDisabled = (bool)item[Constants.ReturnIfCustomScriptDisabledFieldId];
								}
								if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature"))
								{
									if (!item.Fields.Contains(Constants.SkipFeatureDeploymentFieldId) || item[Constants.SkipFeatureDeploymentFieldId] == null)
									{
										sPClientSideComponentQueryResult.SkipFeatureDeployment = false;
									}
									else
									{
										sPClientSideComponentQueryResult.SkipFeatureDeployment = (bool)item[Constants.SkipFeatureDeploymentFieldId];
									}
									if (!item.Fields.Contains(Constants.PreviouslySetSkipFeatureDeploymentFieldId) || item[Constants.PreviouslySetSkipFeatureDeploymentFieldId] == null)
									{
										sPClientSideComponentQueryResult.PreviouslySetSkipFeatureDeployment = false;
									}
									else
									{
										sPClientSideComponentQueryResult.PreviouslySetSkipFeatureDeployment = (bool)item[Constants.PreviouslySetSkipFeatureDeploymentFieldId];
									}
								}
								sPClientSideComponentQueryResult.SolutionIdString = item[Constants.SolutionIdFieldId] as string;
								ReplaceManifestBaseUrlWithClientSideAssetLibaryUrl(sPClientSideComponentQueryResult, sPList);
								sPClientSideComponentQueryResult.Status = SPClientSideQueryStatus.Success;
							}
							else
							{
								sPClientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorDisabled;
							}
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(22304647u, ULSCat.msoulscat_WSS_General, ex, "Exception while reading manifest for ID {0}", text);
							sPClientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorInvalidManifest;
						}
						list.Add(sPClientSideComponentQueryResult);
						AddToCache(sPClientSideComponentQueryResult);
					}
					if (SPKillSwitch.IsActivated(FixPagingKillSwitch, "6/29/2017", "Paging of component manifests is not done correctly"))
					{
						sPQuery.ListItemCollectionPosition = sPQuery.ListItemCollectionPosition;
					}
					else
					{
						sPQuery.ListItemCollectionPosition = items.ListItemCollectionPosition;
					}
				}
				while (sPQuery.ListItemCollectionPosition != null);
				if (sPList.ParentWeb != null)
				{
					sPList.ParentWeb.Dispose();
				}
				if (sPList.ParentWeb.Site != null)
				{
					sPList.ParentWeb.Site.Dispose();
				}
			}
		}
		return list;
	}

	public void WriteComponents(SPListItem itemPackage)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WriteComponentsReliability", TaggingUtilities.ReserveTag(18903944u), TaggingUtilities.ReserveTag(18903945u), TaggingUtilities.ReserveTag(18903946u), SPLogType.Diagnostic);
		try
		{
			if (itemPackage == null)
			{
				throw new ArgumentNullException("itemPackage");
			}
			bool isEnabled = (bool)itemPackage[GuidConstants.StatusFieldID];
			bool skipFeatureDeployment = itemPackage[GuidConstants.SkipFeatureDeploymentFieldID] != null && (bool)itemPackage[GuidConstants.SkipFeatureDeploymentFieldID];
			using (Stream stream = itemPackage.File.OpenBinaryStream())
			{
				using SPAppPackage package = (SPAppPackage)SPPackageFactory.CreatePackage(stream);
				WriteComponents(package, isEnabled, skipFeatureDeployment);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	internal void WriteComponents(SPAppPackage package)
	{
		WriteComponents(package, isEnabled: true, skipFeatureDeployment: false);
	}

	private void WriteComponents(SPAppPackage package, bool isEnabled, bool skipFeatureDeployment)
	{
		if (package == null)
		{
			throw new ArgumentNullException("package");
		}
		if (!package.AppManifest.IsClientSideSolution)
		{
			return;
		}
		SPAppManifest appManifest = package.AppManifest;
		string name = appManifest.Name;
		string text = appManifest.ProductID.ToString();
		string solutionVersion = appManifest.Version.ToString();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		IEnumerable<SPAppPart> appParts = package.GetAppParts("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature");
		SPListItemCollection componentsOfSolution;
		if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.EnforceUniquePackagesKillSwitch, "6/29/2017", "Ensure that packages can only be uploaded once for client side solutions"))
		{
			new List<SPFeatureMetadata>();
			List<KeyValuePair<SPFeatureMetadata, List<SPClientSideComponentMetadata>>> list = new List<KeyValuePair<SPFeatureMetadata, List<SPClientSideComponentMetadata>>>();
			foreach (SPFeatureAppPart item in appParts)
			{
				SPFeatureMetadata key = FeatureMetadataBuilder.BuildFromAppPart(item);
				List<SPClientSideComponentMetadata> list2 = ClientSideComponentMetadataExtractor.ExtractComponents(item);
				list.Add(new KeyValuePair<SPFeatureMetadata, List<SPClientSideComponentMetadata>>(key, list2));
				foreach (SPClientSideComponentMetadata item2 in list2)
				{
					hashSet.Add(item2.Id);
				}
			}
			EnsureComponentsDoNotExistInOtherPackages(hashSet, text);
			componentsOfSolution = GetComponentsOfSolution(text);
			foreach (KeyValuePair<SPFeatureMetadata, List<SPClientSideComponentMetadata>> item3 in list)
			{
				SPUserEngagement.WriteLog("WriteComponents", new Dictionary<string, object>
				{
					{ "ProductId", text },
					{
						"NumberComponents",
						item3.Value.Count
					}
				});
				foreach (SPClientSideComponentMetadata item4 in item3.Value)
				{
					WriteComponentInformation(name, text, solutionVersion, item3.Key.Name, item3.Key.Description, item3.Key.Id, item3.Key.Scope, item4.Name, item4.Type, item4.Id, item4.Manifest, componentsOfSolution, isEnabled, item4.ReturnIfCustomScriptDisabled, skipFeatureDeployment);
				}
			}
		}
		else
		{
			componentsOfSolution = GetComponentsOfSolution(text);
			foreach (SPFeatureAppPart item5 in appParts)
			{
				SPFeatureMetadata sPFeatureMetadata = FeatureMetadataBuilder.BuildFromAppPart(item5);
				List<SPClientSideComponentMetadata> list3 = ClientSideComponentMetadataExtractor.ExtractComponents(item5);
				SPUserEngagement.WriteLog("WriteComponents", new Dictionary<string, object>
				{
					{ "ProductId", text },
					{ "NumberComponents", list3.Count }
				});
				foreach (SPClientSideComponentMetadata item6 in list3)
				{
					hashSet.Add(item6.Id);
					WriteComponentInformation(name, text, solutionVersion, sPFeatureMetadata.Name, sPFeatureMetadata.Description, sPFeatureMetadata.Id, sPFeatureMetadata.Scope, item6.Name, item6.Type, item6.Id, item6.Manifest, componentsOfSolution, isEnabled, item6.ReturnIfCustomScriptDisabled, skipFeatureDeployment);
				}
			}
		}
		if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideAssetUploadKillSwitch, "9/8/2017", "Kill switch for the turn on the client side asset upload to app catalog."))
		{
			IEnumerable<SPAppPart> appParts2 = package.GetAppParts("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-clientsideasset");
			bool flag = SPKillSwitch.IsActivated(ClientSideAssetsLoggingKillSwitch, "3/9/2018", "Kill switch logging client side asset info");
			if (!SPKillSwitch.IsActivated(AddAssetPackagingEngagementLogKillSwitch, "11/13/2017", "Add client side asset kill switch."))
			{
				int num = appParts2.Count();
				SPUserEngagement.WriteLog("WriteComponents", new Dictionary<string, object>
				{
					{ "ProductId", text },
					{ "NumberComponents", num },
					{
						"ClientSideAssets",
						num > 0
					}
				});
				if (!flag)
				{
					ULS.SendTraceTag(36501022u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Entering deployment of client side assets.  Will deploy {0} client side assets.", num);
				}
			}
			SPFolder sPFolder = null;
			foreach (SPClientSideAssetAppPart item7 in appParts2)
			{
				if (sPFolder == null)
				{
					sPFolder = GetClientSideAssetLibrary(currentWeb);
				}
				if (sPFolder != null)
				{
					DeleteSolutionAssetFolder(currentWeb, text);
					SPFolder solutionFolder = CreateSolutionAssetFolder(sPFolder, text);
					int num2 = 0;
					foreach (PackagePart clientSideAssetPart in item7.ClientSideAssetParts)
					{
						num2++;
						string fileName = Path.GetFileName(clientSideAssetPart.Uri.OriginalString);
						Stream stream = clientSideAssetPart.GetStream();
						WriteFileToSolutionAssetFolder(solutionFolder, fileName, stream);
					}
					if (!flag)
					{
						ULS.SendTraceTag(36501023u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Wrote {0} client side assets", num2);
					}
					continue;
				}
				if (!flag)
				{
					ULS.SendTraceTag(36501024u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Client side assets library not found");
				}
				break;
			}
		}
		DeleteComponentsNotFound(componentsOfSolution, hashSet);
	}

	private void EnsureComponentsDoNotExistInOtherPackages(IEnumerable<Guid> componentIds, string solutionId)
	{
		if (!SPKillSwitch.IsActivated(EmptyComponentsKillSwitch, "1/22/2018", "Don't fail on empty components") && (componentIds == null || componentIds.Count() <= 0))
		{
			return;
		}
		SPQuery sPQuery = BuildQuery(componentIds, includeView: false);
		sPQuery.RowLimit = 200u;
		SPList sPList = ComponentManifestList();
		if (sPList != null)
		{
			do
			{
				SPListItemCollection items = sPList.GetItems(sPQuery);
				foreach (SPListItem item in items)
				{
					string text = (string)item[Constants.SolutionIdFieldId];
					if (text != solutionId)
					{
						string text2 = item[Constants.ClientComponentIdFieldId] as string;
						ULS.SendTraceTag(23951062u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Component ID {0} exists in solution {1}.  Please remove the other solution or remove this component from the package", text2, text);
						throw new AppPackageDuplicateComponentException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPDuplicateComponentExceptionMessage", text2, text));
					}
				}
				sPQuery.ListItemCollectionPosition = items.ListItemCollectionPosition;
			}
			while (sPQuery.ListItemCollectionPosition != null);
		}
		else if (!SPKillSwitch.IsActivated(ReturnNullListInsteadOfThrowingKillSwitch, "2/23/2018", "Component manifest no longer throws, so we should throw here"))
		{
			ULS.SendTraceTag(36476550u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not find component manifest list");
			throw new InvalidOperationException("Cannot find Client Component Manifest List");
		}
	}

	private void WriteComponentInformation(string solutionName, string solutionId, string solutionVersion, string featureName, string featureDescription, string featureId, SPFeatureScope featureScope, string clientComponentName, SPClientSideComponentType clientComponentType, Guid clientComponentId, string clientComponentManifest, SPListItemCollection previousComponents, bool isEnabled, bool returnIfCustomScriptDisabled, bool skipFeatureDeployment)
	{
		if (string.IsNullOrEmpty(solutionName))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "solutionName"), "solutionName");
		}
		if (string.IsNullOrEmpty(solutionId))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "solutionId"), "solutionId");
		}
		if (string.IsNullOrEmpty(solutionVersion))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "solutionVersion"), "solutionVersion");
		}
		if (string.IsNullOrEmpty(featureName))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "featureName"), "featureName");
		}
		if (string.IsNullOrEmpty(featureDescription))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "featureDescription"), "featureDescription");
		}
		if (string.IsNullOrEmpty(featureId))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "featureId"), "featureId");
		}
		if (string.IsNullOrEmpty(clientComponentName))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "clientComponentName"), "clientComponentName");
		}
		if (Guid.Empty.CompareTo(clientComponentId) == 0)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "clientComponentId"), "clientComponentId");
		}
		if (string.IsNullOrEmpty(clientComponentManifest))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "clientComponentManifest"), "clientComponentManifest");
		}
		if (previousComponents == null)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ArgumentNullText", "previousComponents"), "previousComponents");
		}
		SPList componentList = GetComponentList(currentWeb);
		if (componentList == null)
		{
			throw new InvalidOperationException("Cannot find Client Component Manifest List");
		}
		bool flag = true;
		SPListItem sPListItem = null;
		if (previousComponents.Count > 0)
		{
			foreach (SPListItem previousComponent in previousComponents)
			{
				Guid guid = Guid.Parse(previousComponent[Constants.ClientComponentIdFieldId].ToString());
				if (guid == clientComponentId)
				{
					flag = false;
					sPListItem = previousComponent;
					SPUserEngagement.WriteLog("UpdateComponent", new Dictionary<string, object>
					{
						{ "ProductId", solutionId },
						{ "ClientComponentId", clientComponentId }
					});
					break;
				}
			}
		}
		if (!flag || IsSiteCollectionScoped)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideManifestCacheManagementRefactorKillSwitch, "10/25/2017", "Kill switch for client side component manifest cache management refactor."))
			{
				SPClientSideManifestCacheManager.Instance.ExpireManifestCache(currentWeb.Site.SiteSubscription);
			}
			else
			{
				SPClientSideCachedThirdPartyComponentProvider.UpdateTenantComponentUpdatedTime(currentWeb.Site.SiteSubscription);
			}
		}
		if (flag)
		{
			sPListItem = componentList.Items.Add();
			sPListItem[Constants.SolutionIdFieldId] = solutionId;
			sPListItem[Constants.FeatureIdFieldId] = featureId;
			sPListItem[Constants.ClientComponentIdFieldId] = clientComponentId;
			sPListItem[Constants.FeatureScopeFieldId] = (int)featureScope;
			SPUserEngagement.WriteLog("NewComponent", new Dictionary<string, object>
			{
				{ "ProductId", solutionId },
				{ "ClientComponentId", clientComponentId }
			});
		}
		sPListItem[Constants.DisabledFieldId] = !isEnabled;
		sPListItem[Constants.SolutionNameFieldId] = solutionName;
		sPListItem[Constants.SolutionVersionFieldId] = solutionVersion;
		sPListItem[Constants.FeatureNameFieldId] = featureName;
		sPListItem[Constants.FeatureDescriptionFieldId] = featureDescription;
		sPListItem[Constants.ClientComponentNameFieldId] = clientComponentName;
		sPListItem[Constants.ClientComponentTypeFieldId] = clientComponentType.ToString();
		sPListItem[Constants.ClientComponentManifestFieldId] = clientComponentManifest;
		if (componentList.Fields.Contains(Constants.ReturnIfCustomScriptDisabledFieldId))
		{
			sPListItem[Constants.ReturnIfCustomScriptDisabledFieldId] = returnIfCustomScriptDisabled;
		}
		if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature"))
		{
			if (componentList.Fields.Contains(Constants.PreviouslySetSkipFeatureDeploymentFieldId) && (flag || skipFeatureDeployment))
			{
				sPListItem[Constants.PreviouslySetSkipFeatureDeploymentFieldId] = skipFeatureDeployment;
			}
			if (componentList.Fields.Contains(Constants.SkipFeatureDeploymentFieldId))
			{
				sPListItem[Constants.SkipFeatureDeploymentFieldId] = skipFeatureDeployment;
			}
		}
		sPListItem.Update();
	}

	public void RemoveTenantClientComponents(string solutionId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DeleteComponentsReliability", TaggingUtilities.ReserveTag(18903947u), TaggingUtilities.ReserveTag(18903948u), TaggingUtilities.ReserveTag(18903949u), SPLogType.Diagnostic);
		try
		{
			SPList componentList = GetComponentList(currentWeb);
			if (componentList == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903950u), "Cannot find Client Component Manifest List");
				throw new InvalidOperationException("Cannot find Client Component Manifest List");
			}
			SPListItemCollection componentsOfSolution = GetComponentsOfSolution(solutionId);
			int count = componentsOfSolution.Count;
			SPUserEngagement.WriteLog("DeleteComponents", new Dictionary<string, object>
			{
				{ "ProductId", solutionId },
				{ "NumberComponents", count }
			});
			for (int i = 0; i < count; i++)
			{
				componentsOfSolution.Delete(0);
			}
			if (count > 0)
			{
				if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideManifestCacheManagementRefactorKillSwitch, "10/25/2017", "Kill switch for client side component manifest cache management refactor."))
				{
					SPClientSideManifestCacheManager.Instance.ExpireManifestCache(currentWeb.Site.SiteSubscription);
				}
				else
				{
					SPClientSideCachedThirdPartyComponentProvider.UpdateTenantComponentUpdatedTime(currentWeb.Site.SiteSubscription);
				}
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	public void EnableSolutionComponents(Guid solutionId)
	{
		EnableOrDisableSolutionComponents(solutionId, enable: true);
	}

	public void DisableSolutionComponents(Guid solutiondId)
	{
		EnableOrDisableSolutionComponents(solutiondId, enable: false);
	}

	private void EnableOrDisableSolutionComponents(Guid solutionId, bool enable)
	{
		SPListItemCollection componentsOfSolution = GetComponentsOfSolution(solutionId.ToString());
		foreach (SPListItem item in componentsOfSolution)
		{
			item[Constants.DisabledFieldId] = !enable;
			item.Update();
		}
	}

	private SPQuery BuildQuery(IEnumerable<Guid> componentIds, bool includeView)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where><In><FieldRef ID='");
		stringBuilder.Append(Constants.ClientComponentIdFieldId.ToString());
		stringBuilder.Append("' Type='Guid' /><Values>");
		foreach (Guid componentId in componentIds)
		{
			stringBuilder.Append("<Value Type='Guid'>");
			stringBuilder.Append(componentId.ToString());
			stringBuilder.Append("</Value>");
		}
		stringBuilder.Append("</Values></In></Where>");
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = stringBuilder.ToString();
		if (includeView)
		{
			if (!SPKillSwitch.IsActivated(GetAllFieldsInViewKillSwitch, "3/17/2018", "Use views when querying component manifest"))
			{
				sPQuery.ViewFields = $"<FieldRef ID='{Constants.ClientComponentIdFieldId.ToString()}' /><FieldRef ID='{Constants.DisabledFieldId.ToString()}' /><FieldRef ID='{Constants.ClientComponentManifestFieldId.ToString()}' /><FieldRef ID='{Constants.ClientComponentNameFieldId.ToString()}' /><FieldRef ID='{Constants.ClientComponentTypeFieldId.ToString()}' /><FieldRef ID='{Constants.ReturnIfCustomScriptDisabledFieldId.ToString()}' /><FieldRef ID='{Constants.FeatureIdFieldId.ToString()}' /><FieldRef ID='{Constants.SolutionIdFieldId.ToString()}' /><FieldRef ID='{Constants.SkipFeatureDeploymentFieldId.ToString()}' /><FieldRef ID='{Constants.PreviouslySetSkipFeatureDeploymentFieldId.ToString()}' /><FieldRef ID='{Constants.FeatureScopeFieldId.ToString()}' /><FieldRef ID='{Constants.FeatureDescriptionFieldId.ToString()}' /><FieldRef ID='{Constants.FeatureNameFieldId.ToString()}' /><FieldRef ID='{Constants.SolutionVersionFieldId.ToString()}' /><FieldRef ID='{Constants.SolutionNameFieldId.ToString()}' />";
			}
			else
			{
				sPQuery.ViewFields = $"<FieldRef ID='{Constants.ClientComponentIdFieldId.ToString()}' /><FieldRef ID='{Constants.DisabledFieldId.ToString()}' /><FieldRef ID='{Constants.ClientComponentManifestFieldId.ToString()}' /><FieldRef ID='{Constants.ClientComponentNameFieldId.ToString()}' /><FieldRef ID='{Constants.ClientComponentTypeFieldId.ToString()}' /><FieldRef ID='{Constants.ReturnIfCustomScriptDisabledFieldId.ToString()}' /><FieldRef ID='{Constants.FeatureIdFieldId.ToString()}' /><FieldRef ID='{Constants.SolutionIdFieldId.ToString()}' />";
			}
			sPQuery.ViewFieldsOnly = true;
		}
		sPQuery.RowLimit = 200u;
		return sPQuery;
	}

	private SPQuery BuildQuery(SPClientSideComponentType componentType)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where><Eq><FieldRef ID='");
		stringBuilder.Append(Constants.ClientComponentTypeFieldId.ToString());
		stringBuilder.Append("' Type='Text' /><Value Type='Text'>");
		stringBuilder.Append(componentType.ToString());
		stringBuilder.Append("</Value></Eq></Where>");
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = stringBuilder.ToString();
		sPQuery.RowLimit = 200u;
		return sPQuery;
	}

	private SPQuery BuildSolutionQuery(string solutionId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where><Eq><FieldRef ID='");
		stringBuilder.Append(Constants.SolutionIdFieldId.ToString());
		stringBuilder.Append("' Type='Text' />");
		stringBuilder.Append("<Value Type='Text'>");
		stringBuilder.Append(solutionId.ToString());
		stringBuilder.Append("</Value>");
		stringBuilder.Append("</Eq></Where>");
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = stringBuilder.ToString();
		sPQuery.RowLimit = 200u;
		return sPQuery;
	}

	private SPListItemCollection GetComponentsOfSolution(string solutionId)
	{
		SPQuery query = BuildSolutionQuery(solutionId);
		SPList componentList = GetComponentList(currentWeb);
		if (componentList == null)
		{
			throw new InvalidOperationException("Cannot find Client Component Manifest List");
		}
		return componentList.GetItems(query);
	}

	private void DeleteComponentsNotFound(SPListItemCollection previousSolutionComponents, HashSet<Guid> currentSolutionComponents)
	{
		for (int num = previousSolutionComponents.Count - 1; num > -1; num--)
		{
			Guid guid = Guid.Parse(previousSolutionComponents[num][Constants.ClientComponentIdFieldId].ToString());
			if (!currentSolutionComponents.Contains(guid))
			{
				SPUserEngagement.WriteLog("DeleteComponentPackageUpdate", new Dictionary<string, object> { { "ClientComponentId", guid } });
				previousSolutionComponents.Delete(num);
			}
		}
	}

	public SPList GetComponentList(SPWeb web)
	{
		string url = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "Lists/ComponentManifests");
		SPList sPList = web.TryGetListByUrl(url);
		if (sPList == null)
		{
			ULS.SendTraceTag(17694871u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to retrieve the App Catalog Component Manifests List");
		}
		return sPList;
	}

	public void DeleteSolutionAssetFolder(SPWeb web, string clientSideSolutionId)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrWhiteSpace(clientSideSolutionId))
		{
			throw new ArgumentNullException("clientSideSolutionId");
		}
		SPResourcePath path = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(web.ServerRelativePath, ClientSideAssetLibraryRelativePath), SPResourcePath.FromDecodedUrl(clientSideSolutionId));
		SPFolder folder = web.GetFolder(path);
		if (folder != null && folder.Exists)
		{
			folder.Delete();
			return;
		}
		ULS.SendTraceTag(24920083u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Client side asset folder solution id {0} does not exist.", clientSideSolutionId);
	}

	private SPResourcePath GetClientSideAssetLibraryPath(SPWeb web, bool relative)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return SPUrlUtility.CombineUrl(relative ? web.ServerRelativePath : SPResourcePath.FromDecodedUrl(web.Url), ClientSideAssetLibraryRelativePath);
	}

	private SPFolder GetClientSideAssetLibrary(SPWeb web)
	{
		SPResourcePath clientSideAssetLibraryPath = GetClientSideAssetLibraryPath(web, relative: true);
		SPFolder folder = web.GetFolder(clientSideAssetLibraryPath);
		if (folder == null || !folder.Exists)
		{
			ULS.SendTraceTag(24920084u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to retrieve the client side asset library.");
			return null;
		}
		return folder;
	}

	private SPFolder CreateSolutionAssetFolder(SPFolder clientAssetLibrary, string clientSideSolutionId)
	{
		return clientAssetLibrary.SubFolders.Add(clientSideSolutionId);
	}

	private void WriteFileToSolutionAssetFolder(SPFolder solutionFolder, string fileName, Stream fileStream)
	{
		solutionFolder.Files.Add(fileName, fileStream, overwrite: true);
	}

	private void ReplaceManifestBaseUrlWithClientSideAssetLibaryUrl(SPClientSideComponentQueryResult manifest, SPList componentList)
	{
		_ = string.Empty;
		string text = string.Empty;
		string[] internalModuleBaseUrls = manifest.ManifestObject.LoaderConfig.InternalModuleBaseUrls;
		for (int i = 0; i < internalModuleBaseUrls.Length; i++)
		{
			string text2 = internalModuleBaseUrls[i];
			if (string.IsNullOrEmpty(text2) || !text2.ToUpperInvariant().Equals(ClientSideAssetLibraryBareUrlPlaceholder))
			{
				continue;
			}
			if (string.IsNullOrEmpty(text))
			{
				SPResourcePath sPResourcePath = SPUrlUtility.CombineUrl(GetClientSideAssetLibraryPath(componentList.ParentWeb, relative: false), SPResourcePath.FromDecodedUrl(manifest.SolutionIdString));
				text = sPResourcePath.ToString();
				bool flag = false;
				string value = "Unknown";
				if (!SPKillSwitch.IsActivated(AddAssetPackagingEngagementLogKillSwitch, "11/21/2017", "Add client side asset kill switch."))
				{
					SPUserEngagement.WriteLog("TranslateThirdPartyManifestBaseUrl", new Dictionary<string, object>
					{
						{ "ProductId", manifest.SolutionIdString },
						{ "PublicCDNEnabled", flag },
						{ "TranslationResult", value }
					});
				}
			}
			internalModuleBaseUrls[i] = text;
		}
		manifest.Manifest = manifest.Manifest.Replace(ClientSideAssetLibraryBareUrlPlaceholder, text);
	}
}
