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

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001045 RID: 4165
	public abstract class SPClientSideThirdPartyComponentProvider : IClientSideThirdPartyComponentProvider
	{
		// Token: 0x17003344 RID: 13124
		// (get) Token: 0x0600A8EC RID: 43244 RVA: 0x00444B4A File Offset: 0x00442D4A
		// (set) Token: 0x0600A8ED RID: 43245 RVA: 0x00444B52 File Offset: 0x00442D52
		protected internal SPCorporateCatalogUtils CorporateCatalogUtils { protected get; set; }

		// Token: 0x17003345 RID: 13125
		// (get) Token: 0x0600A8EE RID: 43246 RVA: 0x00444B5B File Offset: 0x00442D5B
		// (set) Token: 0x0600A8EF RID: 43247 RVA: 0x00444B63 File Offset: 0x00442D63
		internal IFeatureMetadataBuilder FeatureMetadataBuilder { private get; set; }

		// Token: 0x17003346 RID: 13126
		// (get) Token: 0x0600A8F0 RID: 43248 RVA: 0x00444B6C File Offset: 0x00442D6C
		// (set) Token: 0x0600A8F1 RID: 43249 RVA: 0x00444B74 File Offset: 0x00442D74
		internal IClientSideComponentMetadataExtractorInternal ClientSideComponentMetadataExtractor { private get; set; }

		// Token: 0x0600A8F2 RID: 43250 RVA: 0x00444B7D File Offset: 0x00442D7D
		public SPClientSideThirdPartyComponentProvider()
		{
		}

		// Token: 0x0600A8F3 RID: 43251 RVA: 0x00444B85 File Offset: 0x00442D85
		internal SPClientSideThirdPartyComponentProvider(SPWeb web)
		{
			this.Initialize(web);
		}

		// Token: 0x0600A8F4 RID: 43252 RVA: 0x00444B94 File Offset: 0x00442D94
		public void Initialize(SPWeb web)
		{
			this.Web = web;
			this.CorporateCatalogUtils = new SPCorporateCatalogUtils();
			this.FeatureMetadataBuilder = new SPFeatureMetadataBuilder();
			this.ClientSideComponentMetadataExtractor = new SPClientSideComponentMetadataExtractor();
		}

		// Token: 0x0600A8F5 RID: 43253 RVA: 0x00444BC0 File Offset: 0x00442DC0
		internal int GetNotFoundComponents(SPClientSideComponentQueryResultCollection requests)
		{
			int num = 0;
			if (requests.HasNotFoundComponents && this.FeatureEnabled())
			{
				SPQuery spquery = this.BuildQuery(requests.NotFoundComponents, true);
				List<SPClientSideComponentQueryResult> list = this.QueryComponentManifestList(spquery);
				foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in list)
				{
					if (!string.IsNullOrEmpty(spclientSideComponentQueryResult.Manifest))
					{
						ULS.SendTraceTag(18974089U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Manifest length: {0}", new object[] { spclientSideComponentQueryResult.Manifest.Length });
					}
					bool flag = requests.SetQueryResult(spclientSideComponentQueryResult);
					if (flag)
					{
						num++;
						SPUserEngagement.WriteLog("ThirdPartyGetComponentManifest", new Dictionary<string, object> { { "ComponentId", spclientSideComponentQueryResult.IdGuid } });
					}
				}
			}
			return num;
		}

		// Token: 0x17003347 RID: 13127
		// (get) Token: 0x0600A8F6 RID: 43254 RVA: 0x00444CBC File Offset: 0x00442EBC
		// (set) Token: 0x0600A8F7 RID: 43255 RVA: 0x00444CC4 File Offset: 0x00442EC4
		private protected SPWeb Web
		{
			protected get
			{
				return this.currentWeb;
			}
			private set
			{
				this.currentWeb = value;
			}
		}

		// Token: 0x0600A8F8 RID: 43256
		protected abstract bool FeatureEnabled();

		// Token: 0x17003348 RID: 13128
		// (get) Token: 0x0600A8F9 RID: 43257
		protected abstract bool IsSiteCollectionScoped { get; }

		// Token: 0x0600A8FA RID: 43258
		protected abstract SPList ComponentManifestList();

		// Token: 0x0600A8FB RID: 43259 RVA: 0x00444CD0 File Offset: 0x00442ED0
		private void AddToCache(SPClientSideComponentQueryResult manifest)
		{
			if (this.Web.Site.SafeSubScriptionId != Guid.Empty)
			{
				SPClientSideCachedThirdPartyComponentProvider.AddQueryResultToCache(manifest, this.Web.Site.SafeSubScriptionId, this.Web.Site.ID, this.IsSiteCollectionScoped);
			}
		}

		// Token: 0x0600A8FC RID: 43260 RVA: 0x00444D28 File Offset: 0x00442F28
		internal IEnumerable<SPClientSideComponentQueryResult> GetComponents(SPClientSideComponentType componentType)
		{
			IEnumerable<SPClientSideComponentQueryResult> enumerable = Enumerable.Empty<SPClientSideComponentQueryResult>();
			if (this.FeatureEnabled())
			{
				SPQuery spquery = this.BuildQuery(componentType);
				List<SPClientSideComponentQueryResult> list = this.QueryComponentManifestList(spquery);
				List<SPClientSideComponentQueryResult> list2 = new List<SPClientSideComponentQueryResult>();
				foreach (SPClientSideComponentQueryResult spclientSideComponentQueryResult in list)
				{
					if (spclientSideComponentQueryResult.ComponentType == componentType)
					{
						list2.Add(spclientSideComponentQueryResult);
					}
				}
				enumerable = list2;
			}
			return enumerable;
		}

		// Token: 0x0600A8FD RID: 43261 RVA: 0x00444DAC File Offset: 0x00442FAC
		private List<SPClientSideComponentQueryResult> QueryComponentManifestList(SPQuery query)
		{
			List<SPClientSideComponentQueryResult> list = new List<SPClientSideComponentQueryResult>();
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems | SPBasePermissions.Open | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseRemoteAPIs))
			{
				SPList splist = this.ComponentManifestList();
				if (splist != null)
				{
					SPQuery spquery;
					if ((long)splist.ItemCount < 200L)
					{
						spquery = new SPQuery();
						spquery.RowLimit = 200U;
						if (!SPKillSwitch.IsActivated(SPClientSideThirdPartyComponentProvider.GetAllFieldsInViewKillSwitch, "3/17/2018", "Use views when querying component manifest") && query.ViewFieldsOnly)
						{
							spquery.ViewFieldsOnly = true;
							spquery.ViewFields = query.ViewFields;
						}
					}
					else
					{
						spquery = query;
						SPUserEngagement.WriteLog("SPFxCacheSingleLoad", new Dictionary<string, object> { { "NumberOfComponents", splist.ItemCount } });
					}
					do
					{
						SPListItemCollection items = splist.GetItems(spquery);
						foreach (object obj in items)
						{
							SPListItem splistItem = (SPListItem)obj;
							string text = splistItem[Constants.ClientComponentIdFieldId] as string;
							Guid guid;
							if (Guid.TryParse(text, out guid))
							{
								SPClientSideComponentQueryResult spclientSideComponentQueryResult = new SPClientSideComponentQueryResult();
								spclientSideComponentQueryResult.Id = text;
								try
								{
									if (splistItem[Constants.DisabledFieldId] == null || !(bool)splistItem[Constants.DisabledFieldId])
									{
										SPClientSideComponentType spclientSideComponentType;
										if (Enum.TryParse<SPClientSideComponentType>(splistItem[Constants.ClientComponentTypeFieldId] as string, out spclientSideComponentType))
										{
											spclientSideComponentQueryResult.ComponentType = spclientSideComponentType;
										}
										else
										{
											ULS.SendTraceTag(17694870U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to parse the component type");
										}
										spclientSideComponentQueryResult.Manifest = splistItem[Constants.ClientComponentManifestFieldId] as string;
										spclientSideComponentQueryResult.Name = splistItem[Constants.ClientComponentNameFieldId] as string;
										Guid guid2;
										if (Guid.TryParse(splistItem[Constants.FeatureIdFieldId] as string, out guid2))
										{
											spclientSideComponentQueryResult.FeatureId = guid2;
										}
										else
										{
											ULS.SendTraceTag(19443867U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "FeatureId field does not contain a valid guid.");
										}
										spclientSideComponentQueryResult.ManifestObject.IsInternal = false;
										if (!splistItem.Fields.Contains(Constants.ReturnIfCustomScriptDisabledFieldId) || splistItem[Constants.ReturnIfCustomScriptDisabledFieldId] == null)
										{
											spclientSideComponentQueryResult.ReturnIfCustomScriptDisabled = true;
										}
										else
										{
											spclientSideComponentQueryResult.ReturnIfCustomScriptDisabled = (bool)splistItem[Constants.ReturnIfCustomScriptDisabledFieldId];
										}
										if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature"))
										{
											if (!splistItem.Fields.Contains(Constants.SkipFeatureDeploymentFieldId) || splistItem[Constants.SkipFeatureDeploymentFieldId] == null)
											{
												spclientSideComponentQueryResult.SkipFeatureDeployment = false;
											}
											else
											{
												spclientSideComponentQueryResult.SkipFeatureDeployment = (bool)splistItem[Constants.SkipFeatureDeploymentFieldId];
											}
											if (!splistItem.Fields.Contains(Constants.PreviouslySetSkipFeatureDeploymentFieldId) || splistItem[Constants.PreviouslySetSkipFeatureDeploymentFieldId] == null)
											{
												spclientSideComponentQueryResult.PreviouslySetSkipFeatureDeployment = false;
											}
											else
											{
												spclientSideComponentQueryResult.PreviouslySetSkipFeatureDeployment = (bool)splistItem[Constants.PreviouslySetSkipFeatureDeploymentFieldId];
											}
										}
										spclientSideComponentQueryResult.SolutionIdString = splistItem[Constants.SolutionIdFieldId] as string;
										this.ReplaceManifestBaseUrlWithClientSideAssetLibaryUrl(spclientSideComponentQueryResult, splist);
										spclientSideComponentQueryResult.Status = SPClientSideQueryStatus.Success;
									}
									else
									{
										spclientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorDisabled;
									}
								}
								catch (Exception ex)
								{
									ULS.SendExceptionTag(22304647U, ULSCat.msoulscat_WSS_General, ex, "Exception while reading manifest for ID {0}", new object[] { text });
									spclientSideComponentQueryResult.Status = SPClientSideQueryStatus.ErrorInvalidManifest;
								}
								list.Add(spclientSideComponentQueryResult);
								this.AddToCache(spclientSideComponentQueryResult);
							}
						}
						if (SPKillSwitch.IsActivated(SPClientSideThirdPartyComponentProvider.FixPagingKillSwitch, "6/29/2017", "Paging of component manifests is not done correctly"))
						{
							spquery.ListItemCollectionPosition = spquery.ListItemCollectionPosition;
						}
						else
						{
							spquery.ListItemCollectionPosition = items.ListItemCollectionPosition;
						}
					}
					while (spquery.ListItemCollectionPosition != null);
					if (splist.ParentWeb != null)
					{
						splist.ParentWeb.Dispose();
					}
					if (splist.ParentWeb.Site != null)
					{
						splist.ParentWeb.Site.Dispose();
					}
				}
			}
			return list;
		}

		// Token: 0x0600A8FE RID: 43262 RVA: 0x004451C8 File Offset: 0x004433C8
		public void WriteComponents(SPListItem itemPackage)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WriteComponentsReliability", TaggingUtilities.ReserveTag(18903944U), TaggingUtilities.ReserveTag(18903945U), TaggingUtilities.ReserveTag(18903946U), SPLogType.Diagnostic, null))
			{
				try
				{
					if (itemPackage == null)
					{
						throw new ArgumentNullException("itemPackage");
					}
					bool flag = (bool)itemPackage[GuidConstants.StatusFieldID];
					bool flag2 = itemPackage[GuidConstants.SkipFeatureDeploymentFieldID] != null && (bool)itemPackage[GuidConstants.SkipFeatureDeploymentFieldID];
					using (Stream stream = itemPackage.File.OpenBinaryStream())
					{
						using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(stream))
						{
							this.WriteComponents(spappPackage, flag, flag2);
						}
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
		}

		// Token: 0x0600A8FF RID: 43263 RVA: 0x004452D4 File Offset: 0x004434D4
		internal void WriteComponents(SPAppPackage package)
		{
			this.WriteComponents(package, true, false);
		}

		// Token: 0x0600A900 RID: 43264 RVA: 0x004452E0 File Offset: 0x004434E0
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
			string text2 = appManifest.Version.ToString();
			HashSet<Guid> hashSet = new HashSet<Guid>();
			IEnumerable<SPAppPart> appParts = package.GetAppParts("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature");
			SPListItemCollection splistItemCollection;
			if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.EnforceUniquePackagesKillSwitch, "6/29/2017", "Ensure that packages can only be uploaded once for client side solutions"))
			{
				new List<SPFeatureMetadata>();
				List<KeyValuePair<SPFeatureMetadata, List<SPClientSideComponentMetadata>>> list = new List<KeyValuePair<SPFeatureMetadata, List<SPClientSideComponentMetadata>>>();
				foreach (SPAppPart spappPart in appParts)
				{
					SPFeatureAppPart spfeatureAppPart = (SPFeatureAppPart)spappPart;
					SPFeatureMetadata spfeatureMetadata = this.FeatureMetadataBuilder.BuildFromAppPart(spfeatureAppPart);
					List<SPClientSideComponentMetadata> list2 = this.ClientSideComponentMetadataExtractor.ExtractComponents(spfeatureAppPart);
					list.Add(new KeyValuePair<SPFeatureMetadata, List<SPClientSideComponentMetadata>>(spfeatureMetadata, list2));
					foreach (SPClientSideComponentMetadata spclientSideComponentMetadata in list2)
					{
						hashSet.Add(spclientSideComponentMetadata.Id);
					}
				}
				this.EnsureComponentsDoNotExistInOtherPackages(hashSet, text);
				splistItemCollection = this.GetComponentsOfSolution(text);
				using (List<KeyValuePair<SPFeatureMetadata, List<SPClientSideComponentMetadata>>>.Enumerator enumerator3 = list.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						KeyValuePair<SPFeatureMetadata, List<SPClientSideComponentMetadata>> keyValuePair = enumerator3.Current;
						SPUserEngagement.WriteLog("WriteComponents", new Dictionary<string, object>
						{
							{ "ProductId", text },
							{
								"NumberComponents",
								keyValuePair.Value.Count
							}
						});
						foreach (SPClientSideComponentMetadata spclientSideComponentMetadata2 in keyValuePair.Value)
						{
							this.WriteComponentInformation(name, text, text2, keyValuePair.Key.Name, keyValuePair.Key.Description, keyValuePair.Key.Id, keyValuePair.Key.Scope, spclientSideComponentMetadata2.Name, spclientSideComponentMetadata2.Type, spclientSideComponentMetadata2.Id, spclientSideComponentMetadata2.Manifest, splistItemCollection, isEnabled, spclientSideComponentMetadata2.ReturnIfCustomScriptDisabled, skipFeatureDeployment);
						}
					}
					goto IL_0357;
				}
			}
			splistItemCollection = this.GetComponentsOfSolution(text);
			foreach (SPAppPart spappPart2 in appParts)
			{
				SPFeatureAppPart spfeatureAppPart2 = (SPFeatureAppPart)spappPart2;
				SPFeatureMetadata spfeatureMetadata2 = this.FeatureMetadataBuilder.BuildFromAppPart(spfeatureAppPart2);
				List<SPClientSideComponentMetadata> list3 = this.ClientSideComponentMetadataExtractor.ExtractComponents(spfeatureAppPart2);
				SPUserEngagement.WriteLog("WriteComponents", new Dictionary<string, object>
				{
					{ "ProductId", text },
					{ "NumberComponents", list3.Count }
				});
				foreach (SPClientSideComponentMetadata spclientSideComponentMetadata3 in list3)
				{
					hashSet.Add(spclientSideComponentMetadata3.Id);
					this.WriteComponentInformation(name, text, text2, spfeatureMetadata2.Name, spfeatureMetadata2.Description, spfeatureMetadata2.Id, spfeatureMetadata2.Scope, spclientSideComponentMetadata3.Name, spclientSideComponentMetadata3.Type, spclientSideComponentMetadata3.Id, spclientSideComponentMetadata3.Manifest, splistItemCollection, isEnabled, spclientSideComponentMetadata3.ReturnIfCustomScriptDisabled, skipFeatureDeployment);
				}
			}
			IL_0357:
			if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideAssetUploadKillSwitch, "9/8/2017", "Kill switch for the turn on the client side asset upload to app catalog."))
			{
				IEnumerable<SPAppPart> appParts2 = package.GetAppParts("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-clientsideasset");
				bool flag = SPKillSwitch.IsActivated(SPClientSideThirdPartyComponentProvider.ClientSideAssetsLoggingKillSwitch, "3/9/2018", "Kill switch logging client side asset info");
				if (!SPKillSwitch.IsActivated(SPClientSideThirdPartyComponentProvider.AddAssetPackagingEngagementLogKillSwitch, "11/13/2017", "Add client side asset kill switch."))
				{
					int num = appParts2.Count<SPAppPart>();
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
						ULS.SendTraceTag(36501022U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Entering deployment of client side assets.  Will deploy {0} client side assets.", new object[] { num });
					}
				}
				SPFolder spfolder = null;
				foreach (SPAppPart spappPart3 in appParts2)
				{
					SPClientSideAssetAppPart spclientSideAssetAppPart = (SPClientSideAssetAppPart)spappPart3;
					if (spfolder == null)
					{
						spfolder = this.GetClientSideAssetLibrary(this.currentWeb);
					}
					if (spfolder != null)
					{
						this.DeleteSolutionAssetFolder(this.currentWeb, text);
						SPFolder spfolder2 = this.CreateSolutionAssetFolder(spfolder, text);
						int num2 = 0;
						foreach (PackagePart packagePart in spclientSideAssetAppPart.ClientSideAssetParts)
						{
							num2++;
							string fileName = Path.GetFileName(packagePart.Uri.OriginalString);
							Stream stream = packagePart.GetStream();
							this.WriteFileToSolutionAssetFolder(spfolder2, fileName, stream);
						}
						if (!flag)
						{
							ULS.SendTraceTag(36501023U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Wrote {0} client side assets", new object[] { num2 });
						}
					}
					else
					{
						if (!flag)
						{
							ULS.SendTraceTag(36501024U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Client side assets library not found");
							break;
						}
						break;
					}
				}
			}
			this.DeleteComponentsNotFound(splistItemCollection, hashSet);
		}

		// Token: 0x0600A901 RID: 43265 RVA: 0x00445900 File Offset: 0x00443B00
		private void EnsureComponentsDoNotExistInOtherPackages(IEnumerable<Guid> componentIds, string solutionId)
		{
			if (SPKillSwitch.IsActivated(SPClientSideThirdPartyComponentProvider.EmptyComponentsKillSwitch, "1/22/2018", "Don't fail on empty components") || (componentIds != null && componentIds.Count<Guid>() > 0))
			{
				SPQuery spquery = this.BuildQuery(componentIds, false);
				spquery.RowLimit = 200U;
				SPList splist = this.ComponentManifestList();
				if (splist != null)
				{
					do
					{
						SPListItemCollection items = splist.GetItems(spquery);
						foreach (object obj in items)
						{
							SPListItem splistItem = (SPListItem)obj;
							string text = (string)splistItem[Constants.SolutionIdFieldId];
							if (text != solutionId)
							{
								string text2 = splistItem[Constants.ClientComponentIdFieldId] as string;
								ULS.SendTraceTag(23951062U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Component ID {0} exists in solution {1}.  Please remove the other solution or remove this component from the package", new object[] { text2, text });
								throw new AppPackageDuplicateComponentException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPDuplicateComponentExceptionMessage", new object[] { text2, text }));
							}
						}
						spquery.ListItemCollectionPosition = items.ListItemCollectionPosition;
					}
					while (spquery.ListItemCollectionPosition != null);
					return;
				}
				if (!SPKillSwitch.IsActivated(SPClientSideThirdPartyComponentProvider.ReturnNullListInsteadOfThrowingKillSwitch, "2/23/2018", "Component manifest no longer throws, so we should throw here"))
				{
					ULS.SendTraceTag(36476550U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not find component manifest list");
					throw new InvalidOperationException("Cannot find Client Component Manifest List");
				}
			}
		}

		// Token: 0x0600A902 RID: 43266 RVA: 0x00445A80 File Offset: 0x00443C80
		private void WriteComponentInformation(string solutionName, string solutionId, string solutionVersion, string featureName, string featureDescription, string featureId, SPFeatureScope featureScope, string clientComponentName, SPClientSideComponentType clientComponentType, Guid clientComponentId, string clientComponentManifest, SPListItemCollection previousComponents, bool isEnabled, bool returnIfCustomScriptDisabled, bool skipFeatureDeployment)
		{
			if (string.IsNullOrEmpty(solutionName))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "solutionName" }), "solutionName");
			}
			if (string.IsNullOrEmpty(solutionId))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "solutionId" }), "solutionId");
			}
			if (string.IsNullOrEmpty(solutionVersion))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "solutionVersion" }), "solutionVersion");
			}
			if (string.IsNullOrEmpty(featureName))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "featureName" }), "featureName");
			}
			if (string.IsNullOrEmpty(featureDescription))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "featureDescription" }), "featureDescription");
			}
			if (string.IsNullOrEmpty(featureId))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "featureId" }), "featureId");
			}
			if (string.IsNullOrEmpty(clientComponentName))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "clientComponentName" }), "clientComponentName");
			}
			if (Guid.Empty.CompareTo(clientComponentId) == 0)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "clientComponentId" }), "clientComponentId");
			}
			if (string.IsNullOrEmpty(clientComponentManifest))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "clientComponentManifest" }), "clientComponentManifest");
			}
			if (previousComponents == null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ArgumentNullText", new object[] { "previousComponents" }), "previousComponents");
			}
			SPList componentList = this.GetComponentList(this.currentWeb);
			if (componentList == null)
			{
				throw new InvalidOperationException("Cannot find Client Component Manifest List");
			}
			bool flag = true;
			SPListItem splistItem = null;
			if (previousComponents.Count > 0)
			{
				foreach (object obj in previousComponents)
				{
					SPListItem splistItem2 = (SPListItem)obj;
					Guid guid = Guid.Parse(splistItem2[Constants.ClientComponentIdFieldId].ToString());
					if (guid == clientComponentId)
					{
						flag = false;
						splistItem = splistItem2;
						SPUserEngagement.WriteLog("UpdateComponent", new Dictionary<string, object>
						{
							{ "ProductId", solutionId },
							{ "ClientComponentId", clientComponentId }
						});
						break;
					}
				}
			}
			if (!flag || this.IsSiteCollectionScoped)
			{
				if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideManifestCacheManagementRefactorKillSwitch, "10/25/2017", "Kill switch for client side component manifest cache management refactor."))
				{
					SPClientSideManifestCacheManager.Instance.ExpireManifestCache(this.currentWeb.Site.SiteSubscription);
				}
				else
				{
					SPClientSideCachedThirdPartyComponentProvider.UpdateTenantComponentUpdatedTime(this.currentWeb.Site.SiteSubscription);
				}
			}
			if (flag)
			{
				splistItem = componentList.Items.Add();
				splistItem[Constants.SolutionIdFieldId] = solutionId;
				splistItem[Constants.FeatureIdFieldId] = featureId;
				splistItem[Constants.ClientComponentIdFieldId] = clientComponentId;
				splistItem[Constants.FeatureScopeFieldId] = (int)featureScope;
				SPUserEngagement.WriteLog("NewComponent", new Dictionary<string, object>
				{
					{ "ProductId", solutionId },
					{ "ClientComponentId", clientComponentId }
				});
			}
			splistItem[Constants.DisabledFieldId] = !isEnabled;
			splistItem[Constants.SolutionNameFieldId] = solutionName;
			splistItem[Constants.SolutionVersionFieldId] = solutionVersion;
			splistItem[Constants.FeatureNameFieldId] = featureName;
			splistItem[Constants.FeatureDescriptionFieldId] = featureDescription;
			splistItem[Constants.ClientComponentNameFieldId] = clientComponentName;
			splistItem[Constants.ClientComponentTypeFieldId] = clientComponentType.ToString();
			splistItem[Constants.ClientComponentManifestFieldId] = clientComponentManifest;
			if (componentList.Fields.Contains(Constants.ReturnIfCustomScriptDisabledFieldId))
			{
				splistItem[Constants.ReturnIfCustomScriptDisabledFieldId] = returnIfCustomScriptDisabled;
			}
			if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature"))
			{
				if (componentList.Fields.Contains(Constants.PreviouslySetSkipFeatureDeploymentFieldId) && (flag || skipFeatureDeployment))
				{
					splistItem[Constants.PreviouslySetSkipFeatureDeploymentFieldId] = skipFeatureDeployment;
				}
				if (componentList.Fields.Contains(Constants.SkipFeatureDeploymentFieldId))
				{
					splistItem[Constants.SkipFeatureDeploymentFieldId] = skipFeatureDeployment;
				}
			}
			splistItem.Update();
		}

		// Token: 0x0600A903 RID: 43267 RVA: 0x00445F54 File Offset: 0x00444154
		public void RemoveTenantClientComponents(string solutionId)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DeleteComponentsReliability", TaggingUtilities.ReserveTag(18903947U), TaggingUtilities.ReserveTag(18903948U), TaggingUtilities.ReserveTag(18903949U), SPLogType.Diagnostic, null))
			{
				try
				{
					if (this.GetComponentList(this.currentWeb) == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903950U), "Cannot find Client Component Manifest List", null);
						throw new InvalidOperationException("Cannot find Client Component Manifest List");
					}
					SPListItemCollection componentsOfSolution = this.GetComponentsOfSolution(solutionId);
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
							SPClientSideManifestCacheManager.Instance.ExpireManifestCache(this.currentWeb.Site.SiteSubscription);
						}
						else
						{
							SPClientSideCachedThirdPartyComponentProvider.UpdateTenantComponentUpdatedTime(this.currentWeb.Site.SiteSubscription);
						}
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
		}

		// Token: 0x0600A904 RID: 43268 RVA: 0x004460A0 File Offset: 0x004442A0
		public void EnableSolutionComponents(Guid solutionId)
		{
			this.EnableOrDisableSolutionComponents(solutionId, true);
		}

		// Token: 0x0600A905 RID: 43269 RVA: 0x004460AA File Offset: 0x004442AA
		public void DisableSolutionComponents(Guid solutiondId)
		{
			this.EnableOrDisableSolutionComponents(solutiondId, false);
		}

		// Token: 0x0600A906 RID: 43270 RVA: 0x004460B4 File Offset: 0x004442B4
		private void EnableOrDisableSolutionComponents(Guid solutionId, bool enable)
		{
			SPListItemCollection componentsOfSolution = this.GetComponentsOfSolution(solutionId.ToString());
			foreach (object obj in componentsOfSolution)
			{
				SPListItem splistItem = (SPListItem)obj;
				splistItem[Constants.DisabledFieldId] = !enable;
				splistItem.Update();
			}
		}

		// Token: 0x0600A907 RID: 43271 RVA: 0x00446130 File Offset: 0x00444330
		private SPQuery BuildQuery(IEnumerable<Guid> componentIds, bool includeView)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where><In><FieldRef ID='");
			stringBuilder.Append(Constants.ClientComponentIdFieldId.ToString());
			stringBuilder.Append("' Type='Guid' /><Values>");
			foreach (Guid guid in componentIds)
			{
				stringBuilder.Append("<Value Type='Guid'>");
				stringBuilder.Append(guid.ToString());
				stringBuilder.Append("</Value>");
			}
			stringBuilder.Append("</Values></In></Where>");
			SPQuery spquery = new SPQuery();
			spquery.Query = stringBuilder.ToString();
			if (includeView)
			{
				if (!SPKillSwitch.IsActivated(SPClientSideThirdPartyComponentProvider.GetAllFieldsInViewKillSwitch, "3/17/2018", "Use views when querying component manifest"))
				{
					spquery.ViewFields = string.Format("<FieldRef ID='{0}' /><FieldRef ID='{1}' /><FieldRef ID='{2}' /><FieldRef ID='{3}' /><FieldRef ID='{4}' /><FieldRef ID='{5}' /><FieldRef ID='{6}' /><FieldRef ID='{7}' /><FieldRef ID='{8}' /><FieldRef ID='{9}' /><FieldRef ID='{10}' /><FieldRef ID='{11}' /><FieldRef ID='{12}' /><FieldRef ID='{13}' /><FieldRef ID='{14}' />", new object[]
					{
						Constants.ClientComponentIdFieldId.ToString(),
						Constants.DisabledFieldId.ToString(),
						Constants.ClientComponentManifestFieldId.ToString(),
						Constants.ClientComponentNameFieldId.ToString(),
						Constants.ClientComponentTypeFieldId.ToString(),
						Constants.ReturnIfCustomScriptDisabledFieldId.ToString(),
						Constants.FeatureIdFieldId.ToString(),
						Constants.SolutionIdFieldId.ToString(),
						Constants.SkipFeatureDeploymentFieldId.ToString(),
						Constants.PreviouslySetSkipFeatureDeploymentFieldId.ToString(),
						Constants.FeatureScopeFieldId.ToString(),
						Constants.FeatureDescriptionFieldId.ToString(),
						Constants.FeatureNameFieldId.ToString(),
						Constants.SolutionVersionFieldId.ToString(),
						Constants.SolutionNameFieldId.ToString()
					});
				}
				else
				{
					spquery.ViewFields = string.Format("<FieldRef ID='{0}' /><FieldRef ID='{1}' /><FieldRef ID='{2}' /><FieldRef ID='{3}' /><FieldRef ID='{4}' /><FieldRef ID='{5}' /><FieldRef ID='{6}' /><FieldRef ID='{7}' />", new object[]
					{
						Constants.ClientComponentIdFieldId.ToString(),
						Constants.DisabledFieldId.ToString(),
						Constants.ClientComponentManifestFieldId.ToString(),
						Constants.ClientComponentNameFieldId.ToString(),
						Constants.ClientComponentTypeFieldId.ToString(),
						Constants.ReturnIfCustomScriptDisabledFieldId.ToString(),
						Constants.FeatureIdFieldId.ToString(),
						Constants.SolutionIdFieldId.ToString()
					});
				}
				spquery.ViewFieldsOnly = true;
			}
			spquery.RowLimit = 200U;
			return spquery;
		}

		// Token: 0x0600A908 RID: 43272 RVA: 0x00446494 File Offset: 0x00444694
		private SPQuery BuildQuery(SPClientSideComponentType componentType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where><Eq><FieldRef ID='");
			stringBuilder.Append(Constants.ClientComponentTypeFieldId.ToString());
			stringBuilder.Append("' Type='Text' /><Value Type='Text'>");
			stringBuilder.Append(componentType.ToString());
			stringBuilder.Append("</Value></Eq></Where>");
			return new SPQuery
			{
				Query = stringBuilder.ToString(),
				RowLimit = 200U
			};
		}

		// Token: 0x0600A909 RID: 43273 RVA: 0x00446518 File Offset: 0x00444718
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
			return new SPQuery
			{
				Query = stringBuilder.ToString(),
				RowLimit = 200U
			};
		}

		// Token: 0x0600A90A RID: 43274 RVA: 0x004465AC File Offset: 0x004447AC
		private SPListItemCollection GetComponentsOfSolution(string solutionId)
		{
			SPQuery spquery = this.BuildSolutionQuery(solutionId);
			SPList componentList = this.GetComponentList(this.currentWeb);
			if (componentList == null)
			{
				throw new InvalidOperationException("Cannot find Client Component Manifest List");
			}
			return componentList.GetItems(spquery);
		}

		// Token: 0x0600A90B RID: 43275 RVA: 0x004465E8 File Offset: 0x004447E8
		private void DeleteComponentsNotFound(SPListItemCollection previousSolutionComponents, HashSet<Guid> currentSolutionComponents)
		{
			for (int i = previousSolutionComponents.Count - 1; i > -1; i--)
			{
				Guid guid = Guid.Parse(previousSolutionComponents[i][Constants.ClientComponentIdFieldId].ToString());
				if (!currentSolutionComponents.Contains(guid))
				{
					SPUserEngagement.WriteLog("DeleteComponentPackageUpdate", new Dictionary<string, object> { { "ClientComponentId", guid } });
					previousSolutionComponents.Delete(i);
				}
			}
		}

		// Token: 0x0600A90C RID: 43276 RVA: 0x00446658 File Offset: 0x00444858
		public SPList GetComponentList(SPWeb web)
		{
			string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "Lists/ComponentManifests");
			SPList splist = web.TryGetListByUrl(text);
			if (splist == null)
			{
				ULS.SendTraceTag(17694871U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to retrieve the App Catalog Component Manifests List");
			}
			return splist;
		}

		// Token: 0x0600A90D RID: 43277 RVA: 0x00446698 File Offset: 0x00444898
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
			SPResourcePath spresourcePath = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(web.ServerRelativePath, SPClientSideThirdPartyComponentProvider.ClientSideAssetLibraryRelativePath), SPResourcePath.FromDecodedUrl(clientSideSolutionId));
			SPFolder folder = web.GetFolder(spresourcePath);
			if (folder != null && folder.Exists)
			{
				folder.Delete();
				return;
			}
			ULS.SendTraceTag(24920083U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Client side asset folder solution id {0} does not exist.", new object[] { clientSideSolutionId });
		}

		// Token: 0x0600A90E RID: 43278 RVA: 0x0044671E File Offset: 0x0044491E
		private SPResourcePath GetClientSideAssetLibraryPath(SPWeb web, bool relative)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return SPUrlUtility.CombineUrl(relative ? web.ServerRelativePath : SPResourcePath.FromDecodedUrl(web.Url), SPClientSideThirdPartyComponentProvider.ClientSideAssetLibraryRelativePath);
		}

		// Token: 0x0600A90F RID: 43279 RVA: 0x00446750 File Offset: 0x00444950
		private SPFolder GetClientSideAssetLibrary(SPWeb web)
		{
			SPResourcePath clientSideAssetLibraryPath = this.GetClientSideAssetLibraryPath(web, true);
			SPFolder folder = web.GetFolder(clientSideAssetLibraryPath);
			if (folder == null || !folder.Exists)
			{
				ULS.SendTraceTag(24920084U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to retrieve the client side asset library.");
				return null;
			}
			return folder;
		}

		// Token: 0x0600A910 RID: 43280 RVA: 0x00446792 File Offset: 0x00444992
		private SPFolder CreateSolutionAssetFolder(SPFolder clientAssetLibrary, string clientSideSolutionId)
		{
			return clientAssetLibrary.SubFolders.Add(clientSideSolutionId);
		}

		// Token: 0x0600A911 RID: 43281 RVA: 0x004467A0 File Offset: 0x004449A0
		private void WriteFileToSolutionAssetFolder(SPFolder solutionFolder, string fileName, Stream fileStream)
		{
			solutionFolder.Files.Add(fileName, fileStream, true);
		}

		// Token: 0x0600A912 RID: 43282 RVA: 0x004467B4 File Offset: 0x004449B4
		private void ReplaceManifestBaseUrlWithClientSideAssetLibaryUrl(SPClientSideComponentQueryResult manifest, SPList componentList)
		{
			string empty = string.Empty;
			string text = string.Empty;
			string[] internalModuleBaseUrls = manifest.ManifestObject.LoaderConfig.InternalModuleBaseUrls;
			for (int i = 0; i < internalModuleBaseUrls.Length; i++)
			{
				string text2 = internalModuleBaseUrls[i];
				if (!string.IsNullOrEmpty(text2) && text2.ToUpperInvariant().Equals(SPClientSideThirdPartyComponentProvider.ClientSideAssetLibraryBareUrlPlaceholder))
				{
					if (string.IsNullOrEmpty(text))
					{
						SPResourcePath spresourcePath = SPUrlUtility.CombineUrl(this.GetClientSideAssetLibraryPath(componentList.ParentWeb, false), SPResourcePath.FromDecodedUrl(manifest.SolutionIdString));
						text = spresourcePath.ToString();
						bool flag = false;
						string text3 = "Unknown";
						if (!SPKillSwitch.IsActivated(SPClientSideThirdPartyComponentProvider.AddAssetPackagingEngagementLogKillSwitch, "11/21/2017", "Add client side asset kill switch."))
						{
							SPUserEngagement.WriteLog("TranslateThirdPartyManifestBaseUrl", new Dictionary<string, object>
							{
								{ "ProductId", manifest.SolutionIdString },
								{ "PublicCDNEnabled", flag },
								{ "TranslationResult", text3 }
							});
						}
					}
					internalModuleBaseUrls[i] = text;
				}
			}
			manifest.Manifest = manifest.Manifest.Replace(SPClientSideThirdPartyComponentProvider.ClientSideAssetLibraryBareUrlPlaceholder, text);
		}

		// Token: 0x0400610B RID: 24843
		private const uint MaxItemsPerQuery = 200U;

		// Token: 0x0400610C RID: 24844
		private const uint MaxItemLimitForFullCacheLoad = 200U;

		// Token: 0x0400610D RID: 24845
		internal const string ComponentManifestRelativeUrl = "Lists/ComponentManifests";

		// Token: 0x0400610E RID: 24846
		private static readonly Guid FixPagingKillSwitch = new Guid("{0AAF63CD-133F-4791-80FC-24ED3788BC35}");

		// Token: 0x0400610F RID: 24847
		private static readonly Guid AddAssetPackagingEngagementLogKillSwitch = new Guid("{F81C3651-DB66-4E1B-8144-FB94F24B1290}");

		// Token: 0x04006110 RID: 24848
		private static readonly Guid EmptyComponentsKillSwitch = new Guid("{471CEF22-BEF6-4F9F-A732-9172F8B7213A}");

		// Token: 0x04006111 RID: 24849
		internal static readonly Guid ReturnNullListInsteadOfThrowingKillSwitch = new Guid("{7D0D5B1E-16A4-4C1E-85C5-84AAF14613E8}");

		// Token: 0x04006112 RID: 24850
		private static SPResourcePath ClientSideAssetLibraryRelativePath = SPResourcePath.FromDecodedUrl("ClientSideAssets");

		// Token: 0x04006113 RID: 24851
		private static readonly Guid ClientSideAssetsLoggingKillSwitch = new Guid("{DD6D8C15-D073-471D-A445-1589F2A5997C}");

		// Token: 0x04006114 RID: 24852
		private static readonly Guid GetAllFieldsInViewKillSwitch = new Guid("{2A8AE9AE-EC2F-4227-9B03-5DD0EBEA48A7}");

		// Token: 0x04006115 RID: 24853
		private static string ClientSideAssetLibraryBareUrlPlaceholder = "HTTPS://SPCLIENTSIDEASSETLIBRARY/";

		// Token: 0x04006116 RID: 24854
		private SPWeb currentWeb;
	}
}
