using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.WebTemplateExtensions.Actions;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x02003909 RID: 14601
	internal class StorageProvider : IStorageProvider
	{
		// Token: 0x1700A994 RID: 43412
		// (get) Token: 0x06021C64 RID: 138340 RVA: 0x00BC7CD5 File Offset: 0x00BC5ED5
		// (set) Token: 0x06021C65 RID: 138341 RVA: 0x00BC7CDD File Offset: 0x00BC5EDD
		private Guid SiteSubscriptionId { get; set; }

		// Token: 0x06021C66 RID: 138342 RVA: 0x00BC7CE6 File Offset: 0x00BC5EE6
		public StorageProvider(Guid siteSubscriptionId)
		{
			this.SiteSubscriptionId = siteSubscriptionId;
		}

		// Token: 0x06021C67 RID: 138343 RVA: 0x00BC7CF8 File Offset: 0x00BC5EF8
		private SiteScriptMetadata LoadSiteScriptInternal(Guid id, bool loadContents)
		{
			SiteScriptMetadata siteScriptMetadata = null;
			bool flag = false;
			SiteScriptMetadata siteScriptMetadata2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.LoadSiteScriptInternal", 23123921U, 23123922U, 23123923U, SPLogType.Engagement, null))
			{
				try
				{
					using (StorageProvider.DisposableObject<SPList> disposableObject = this.TryGetTable(StorageProvider.ItemType.SiteScript))
					{
						if (disposableObject.Object == null)
						{
							spreliabilityMonitor.UnexpectedFailure(23123985U, "StorageProvider.LoadSiteScriptInternal: Failed to load recipe library", null);
							flag = true;
							throw new InvalidOperationException();
						}
						SPListItem splistItem = StorageProvider.TryGetItemFromList(disposableObject.Object, id, StorageProvider.ItemType.SiteScript);
						if (splistItem == null)
						{
							spreliabilityMonitor.ExpectedFailure(23123984U, "StorageProvider.LoadSiteScriptInternal: Failed to retrieve recipe list item", null);
							flag = true;
							throw new FileNotFoundException();
						}
						SPFile file = splistItem.File;
						if (file == null)
						{
							spreliabilityMonitor.UnexpectedFailure(23123924U, "StorageProvider.LoadSiteScriptInternal: Failed to load recipe file", null);
							flag = true;
							throw new FileNotFoundException();
						}
						siteScriptMetadata = StorageProvider.GetSiteScriptMetadataFromItem(splistItem);
						if (loadContents)
						{
							using (StreamReader streamReader = new StreamReader(file.OpenBinaryStream()))
							{
								siteScriptMetadata.Content = streamReader.ReadToEnd();
							}
						}
						spreliabilityMonitor.Success(null);
						siteScriptMetadata2 = siteScriptMetadata;
					}
				}
				catch (Exception ex)
				{
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(23123926U, ex, null);
					}
					throw;
				}
			}
			return siteScriptMetadata2;
		}

		// Token: 0x06021C68 RID: 138344 RVA: 0x00BC7E40 File Offset: 0x00BC6040
		public SiteScriptMetadata GetSiteScriptMetadata(Guid id)
		{
			return this.LoadSiteScriptInternal(id, true);
		}

		// Token: 0x06021C69 RID: 138345 RVA: 0x00BC7E4C File Offset: 0x00BC604C
		public SiteScriptMetadata CreateSiteScript(SiteScriptCreationInfo info)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.CreateSiteScript", 23123932U, 23123933U, 23123934U, SPLogType.Engagement, null))
			{
				if (info == null)
				{
					spreliabilityMonitor.UnexpectedFailure(23123935U, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Info is null", null);
					throw new ArgumentNullException("info");
				}
				if (string.IsNullOrEmpty(info.Title))
				{
					spreliabilityMonitor.UnexpectedFailure(23123936U, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Info.Title is missing", null);
					throw new ArgumentNullException("info.Title");
				}
				if (info.ContentStream == null && info.Content == null)
				{
					spreliabilityMonitor.UnexpectedFailure(23123937U, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Info has no content", null);
					throw new ArgumentNullException("info.ContentStream");
				}
				if (SPContext.Current == null || SPContext.Current.Web == null)
				{
					spreliabilityMonitor.UnexpectedFailure(23123938U, "WebTemplateExtensions.StorageProvider.CreateSiteScript: SPContext.Current or SPContext.Current.Web is null", null);
					throw new InvalidOperationException();
				}
				bool flag = false;
				bool flag2 = false;
				try
				{
					string text;
					if (!string.IsNullOrEmpty(info.Content))
					{
						text = info.Content;
					}
					else
					{
						using (StreamReader streamReader = new StreamReader(info.ContentStream))
						{
							text = streamReader.ReadToEnd();
						}
						if (string.IsNullOrEmpty(text))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36738846U), "WebTemplateExtensions.StorageProvider.CreateSiteScript: ContentStream resolved empty", null);
							throw new ArgumentException("info.ContentStream");
						}
					}
					if (!SPKillSwitch.IsActivated(StorageProvider.EnsureSiteScriptContentKillSwitch, "1/5/2018", "EnsureSiteScriptContent"))
					{
						StorageProvider.EnsureSiteScriptContent(text, out flag);
					}
					using (StorageProvider.DisposableObject<SPList> disposableObject = this.TryGetTable(StorageProvider.ItemType.SiteScript))
					{
						if (disposableObject.Object == null)
						{
							spreliabilityMonitor.UnexpectedFailure(23123973U, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Library could not be retrieved", null);
							flag2 = true;
							throw new InvalidOperationException();
						}
						if (disposableObject.Object.ItemCount >= 100)
						{
							flag2 = true;
							spreliabilityMonitor.ExpectedFailure(25248196U, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Exceeded site script limit", null);
							throw new ArgumentOutOfRangeException();
						}
						Guid guid = Guid.NewGuid();
						string siteScriptFileName = StorageProvider.GetSiteScriptFileName(guid);
						SPFile spfile;
						try
						{
							byte[] bytes = Encoding.UTF8.GetBytes(text);
							spfile = disposableObject.Object.RootFolder.Files.Add(siteScriptFileName, bytes, true);
						}
						catch (EncoderFallbackException)
						{
							spreliabilityMonitor.UnexpectedFailure(23123939U, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Failed to convert info.Content to byte array", null);
							flag2 = true;
							throw new ArgumentException("info.Content");
						}
						if (spfile != null)
						{
							if (spfile.Exists)
							{
								SPListItem item = spfile.Item;
								item["RecipeTitle"] = info.Title;
								item["RecipeGuid"] = guid;
								item["RecipeVersion"] = 1;
								item["RecipeDescription"] = ((info.Description == null) ? string.Empty : info.Description);
								try
								{
									item.Update();
									spreliabilityMonitor.Success(null);
									return new SiteScriptMetadata(info.Title, 0, info.Description, guid, null);
								}
								catch (Exception ex)
								{
									spreliabilityMonitor.UnexpectedFailure(23123968U, ex, null);
									flag2 = true;
									ULS.SendTraceTag(36738847U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.CreateSiteScript failed to update fields. Attempting to delete file.");
									spfile.Delete();
									ULS.SendTraceTag(36738848U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.CreateSiteScript failed to update fields. File deleted.");
									throw new InvalidOperationException();
								}
							}
							spreliabilityMonitor.UnexpectedFailure(23123971U, "WebTemplateExtensions.StorageProvider.CreateSiteScript: File did not exist", null);
							flag2 = true;
							throw new InvalidOperationException();
						}
						spreliabilityMonitor.UnexpectedFailure(23123972U, "WebTemplateExtensions.StorageProvider.CreateSiteScript: File created was null", null);
						flag2 = true;
						throw new InvalidOperationException();
					}
				}
				catch (Exception ex2)
				{
					if (flag)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36738849U), ex2, null);
					}
					else if (!flag2)
					{
						spreliabilityMonitor.UnexpectedFailure(23123974U, ex2, null);
					}
					ULS.SendTraceTag(36738850U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Unexpected exception thrown: {0}", new object[] { ex2 });
					throw;
				}
			}
			SiteScriptMetadata siteScriptMetadata;
			return siteScriptMetadata;
		}

		// Token: 0x06021C6A RID: 138346 RVA: 0x00BC8264 File Offset: 0x00BC6464
		public SiteScriptMetadata UpdateSiteScript(SiteScriptMetadata updateInfo)
		{
			SiteScriptMetadata siteScriptMetadata2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.UpdateSiteScript", 25745560U, 25745561U, 25745562U, SPLogType.Engagement, null))
			{
				if (updateInfo == null)
				{
					spreliabilityMonitor.UnexpectedFailure(25745563U, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: updateInfo is null", null);
					throw new ArgumentNullException("updateInfo");
				}
				if (updateInfo.Title == string.Empty)
				{
					spreliabilityMonitor.UnexpectedFailure(25745564U, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: updateInfo.Title is missing", null);
					throw new ArgumentException("updateInfo.Title");
				}
				if (updateInfo.Content == string.Empty)
				{
					spreliabilityMonitor.UnexpectedFailure(25745565U, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: updateInfo has no content", null);
					throw new ArgumentException("updateInfo.Content");
				}
				if (updateInfo.Id == Guid.Empty)
				{
					spreliabilityMonitor.ExpectedFailure(25745566U, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: updateInfo.Id is empty", null);
					throw new ArgumentException("updateInfo.Id");
				}
				bool flag = false;
				bool flag2 = false;
				try
				{
					if (updateInfo.Content != null && !SPKillSwitch.IsActivated(StorageProvider.EnsureSiteScriptContentKillSwitch, "1/5/2018", "EnsureSiteScriptContent"))
					{
						StorageProvider.EnsureSiteScriptContent(updateInfo.Content, out flag);
					}
					using (StorageProvider.DisposableObject<SPList> disposableObject = this.TryGetTable(StorageProvider.ItemType.SiteScript))
					{
						if (disposableObject.Object == null)
						{
							spreliabilityMonitor.UnexpectedFailure(25745600U, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: Library could not be retrieved", null);
							flag2 = true;
							throw new InvalidOperationException();
						}
						SPListItem splistItem = StorageProvider.TryGetItemFromList(disposableObject.Object, updateInfo.Id, StorageProvider.ItemType.SiteScript);
						SPFile spfile = null;
						if (splistItem == null)
						{
							spreliabilityMonitor.ExpectedFailure(25745567U, "StorageProvider.UpdateSiteScript: Failed to retrieve recipe list item", null);
							flag2 = true;
							throw new FileNotFoundException();
						}
						if (updateInfo.Content != null)
						{
							spfile = splistItem.File;
							if (spfile == null)
							{
								spreliabilityMonitor.UnexpectedFailure(25745568U, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: File created was null", null);
								flag2 = true;
								throw new InvalidOperationException();
							}
							if (!spfile.Exists)
							{
								spreliabilityMonitor.UnexpectedFailure(25745569U, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: File did not exist", null);
								flag2 = true;
								throw new InvalidOperationException();
							}
							byte[] bytes;
							try
							{
								bytes = Encoding.UTF8.GetBytes(updateInfo.Content);
							}
							catch (EncoderFallbackException)
							{
								spreliabilityMonitor.UnexpectedFailure(25745570U, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: Failed to convert info.Content to byte array", null);
								flag2 = true;
								throw new ArgumentException("updateInfo.Content");
							}
							spfile.SaveBinary(bytes);
						}
						if (updateInfo.Title != null || updateInfo.Version > 0 || updateInfo.Description != null)
						{
							if (spfile != null)
							{
								splistItem = StorageProvider.TryGetItemFromList(disposableObject.Object, updateInfo.Id, StorageProvider.ItemType.SiteScript);
							}
							if (updateInfo.Title != null)
							{
								splistItem["RecipeTitle"] = updateInfo.Title;
							}
							if (updateInfo.Version > 0)
							{
								splistItem["RecipeVersion"] = updateInfo.Version;
							}
							if (updateInfo.Description != null)
							{
								splistItem["RecipeDescription"] = updateInfo.Description;
							}
							try
							{
								splistItem.Update();
							}
							catch (Exception ex)
							{
								spreliabilityMonitor.UnexpectedFailure(25745571U, ex, null);
								flag2 = true;
								throw new InvalidOperationException();
							}
						}
						SiteScriptMetadata siteScriptMetadata = this.LoadSiteScriptInternal(updateInfo.Id, true);
						spreliabilityMonitor.Success(null);
						siteScriptMetadata2 = siteScriptMetadata;
					}
				}
				catch (Exception ex2)
				{
					if (flag)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36738851U), ex2, null);
					}
					else if (!flag2)
					{
						spreliabilityMonitor.UnexpectedFailure(25745601U, ex2, null);
					}
					ULS.SendTraceTag(36738880U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: Unexpected exception thrown: {0}", new object[] { ex2 });
					throw;
				}
			}
			return siteScriptMetadata2;
		}

		// Token: 0x06021C6B RID: 138347 RVA: 0x00BC8604 File Offset: 0x00BC6804
		private static string GetSiteScriptFileName(Guid id)
		{
			return id.ToString() + ".txt";
		}

		// Token: 0x06021C6C RID: 138348 RVA: 0x00BC861D File Offset: 0x00BC681D
		public void DeleteSiteScript(Guid id)
		{
			ULS.SendTraceTag(36738881U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.DeleteSiteScript invoked");
			this.DeleteObject(id, StorageProvider.ItemType.SiteScript);
		}

		// Token: 0x06021C6D RID: 138349 RVA: 0x00BC863D File Offset: 0x00BC683D
		public void DeleteSiteDesign(Guid id)
		{
			ULS.SendTraceTag(36738882U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.DeleteFormula invoked");
			this.DeleteObject(id, StorageProvider.ItemType.SiteDesign);
		}

		// Token: 0x06021C6E RID: 138350 RVA: 0x00BC8660 File Offset: 0x00BC6860
		private void DeleteObject(Guid id, StorageProvider.ItemType itemType)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.DeleteObject", 23613892U, 23613893U, 23613894U, SPLogType.Engagement, null))
			{
				if (id == Guid.Empty)
				{
					spreliabilityMonitor.UnexpectedFailure(23613895U, "WebTemplateExtensions.StorageProvider.DeleteObject: guid is empty", null);
					throw new ArgumentNullException("id");
				}
				if (SPContext.Current == null || SPContext.Current.Web == null)
				{
					spreliabilityMonitor.UnexpectedFailure(23613896U, "WebTemplateExtensions.StorageProvider.DeleteObject: SPContext.Current or SPContext.Current.Web is null", null);
					throw new InvalidOperationException();
				}
				bool flag = false;
				try
				{
					using (StorageProvider.DisposableObject<SPList> disposableObject = this.TryGetTable(itemType))
					{
						if (disposableObject.Object == null)
						{
							spreliabilityMonitor.UnexpectedFailure(23613897U, "WebTemplateExtensions.StorageProvider.DeleteObject: list could not be retrieved", null);
							flag = true;
							throw new InvalidOperationException();
						}
						SPListItem splistItem = StorageProvider.TryGetItemFromList(disposableObject.Object, id, itemType);
						if (splistItem == null)
						{
							spreliabilityMonitor.UnexpectedFailure(23613898U, "WebTemplateExtensions.StorageProvider.DeleteObject: item could not be retrieved", null);
							flag = true;
							throw new FileNotFoundException();
						}
						splistItem.Delete();
						spreliabilityMonitor.Success(null);
					}
				}
				catch (Exception ex)
				{
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(23613899U, ex, null);
					}
					ULS.SendTraceTag(36738883U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.DeleteObject: Unexpected exception thrown: {0}", new object[] { ex });
					throw;
				}
			}
		}

		// Token: 0x06021C6F RID: 138351 RVA: 0x00BC87E0 File Offset: 0x00BC69E0
		public SiteScriptMetadata[] GetSiteScripts()
		{
			SiteScriptMetadata[] array2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.GetSiteScripts", 23123976U, 23123977U, 23123978U, SPLogType.Engagement, null))
			{
				bool flag = false;
				try
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						using (StorageProvider.DisposableObject<SPList> disposableObject = this.TryGetTable(StorageProvider.ItemType.SiteScript))
						{
							if (disposableObject.Object == null)
							{
								spreliabilityMonitor.UnexpectedFailure(23123979U, "WebTemplateExtensions.StorageProvider.GetSiteScripts: Library could not be retrieved", null);
								flag = true;
								throw new InvalidOperationException();
							}
							SPQuery spquery = new SPQuery();
							spquery.RowLimit = 5000U;
							SPListItemCollection items = disposableObject.Object.GetItems(spquery);
							SiteScriptMetadata[] array = new SiteScriptMetadata[items.Count];
							for (int i = 0; i < items.Count; i++)
							{
								array[i] = StorageProvider.GetSiteScriptMetadataFromItem(items[i]);
							}
							spreliabilityMonitor.Success(null);
							array2 = array;
						}
					}
				}
				catch (Exception ex)
				{
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(23123980U, ex, null);
					}
					throw;
				}
			}
			return array2;
		}

		// Token: 0x06021C70 RID: 138352 RVA: 0x00BC8914 File Offset: 0x00BC6B14
		private static SiteScriptMetadata GetSiteScriptMetadataFromItem(SPListItem item)
		{
			string text = item["RecipeTitle"] as string;
			Guid guidFromObject = StorageProvider.GetGuidFromObject(item["RecipeGuid"]);
			int intFromObject = StorageProvider.GetIntFromObject(item["RecipeVersion"]);
			string text2 = item["RecipeDescription"] as string;
			return new SiteScriptMetadata(text, intFromObject, text2, guidFromObject, null);
		}

		// Token: 0x06021C71 RID: 138353 RVA: 0x00BC8970 File Offset: 0x00BC6B70
		private static int GetIntFromObject(object obj)
		{
			if (obj != null)
			{
				try
				{
					return int.Parse(obj.ToString(), CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
					return 0;
				}
				catch (OverflowException)
				{
					return 0;
				}
				return 0;
			}
			return 0;
		}

		// Token: 0x06021C72 RID: 138354 RVA: 0x00BC89BC File Offset: 0x00BC6BBC
		private static bool GetBoolFromObject(object obj)
		{
			bool flag;
			return obj != null && bool.TryParse(obj.ToString(), out flag) && flag;
		}

		// Token: 0x06021C73 RID: 138355 RVA: 0x00BC89E0 File Offset: 0x00BC6BE0
		private static Guid GetGuidFromObject(object obj)
		{
			Guid empty = Guid.Empty;
			if (obj != null && Guid.TryParse(obj.ToString(), out empty))
			{
				return empty;
			}
			return Guid.Empty;
		}

		// Token: 0x06021C74 RID: 138356 RVA: 0x00BC8A0C File Offset: 0x00BC6C0C
		public SiteDesignMetadata GetSiteDesignMetadata(Guid id)
		{
			SiteDesignMetadata siteDesignMetadata;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.GetSiteDesignMetadata", 23123987U, 23123988U, 23123989U, SPLogType.Engagement, null))
			{
				bool flag = false;
				try
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						using (StorageProvider.DisposableObject<SPList> disposableObject = this.TryGetTable(StorageProvider.ItemType.SiteDesign))
						{
							if (disposableObject.Object == null)
							{
								spreliabilityMonitor.UnexpectedFailure(23124037U, "StorageProvider.GetSiteDesignMetadata: Failed to load table", null);
								flag = true;
								throw new InvalidOperationException();
							}
							SPListItem splistItem = StorageProvider.TryGetItemFromList(disposableObject.Object, id, StorageProvider.ItemType.SiteDesign);
							if (splistItem == null)
							{
								spreliabilityMonitor.ExpectedFailure(23124036U, "StorageProvider.GetSiteDesignMetadata: Failed to retrieve list item", null);
								flag = true;
								throw new FileNotFoundException();
							}
							SiteDesignMetadata siteDesignMetadataFromItem = StorageProvider.GetSiteDesignMetadataFromItem(splistItem);
							spreliabilityMonitor.Success(null);
							siteDesignMetadata = siteDesignMetadataFromItem;
						}
					}
				}
				catch (Exception ex)
				{
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(23123991U, ex, null);
					}
					throw;
				}
			}
			return siteDesignMetadata;
		}

		// Token: 0x06021C75 RID: 138357 RVA: 0x00BC8B1C File Offset: 0x00BC6D1C
		public void GrantSiteDesignRights(Guid id, IEnumerable<string> principalNames, SiteDesignPrincipalRights grantedRights)
		{
			ULS.SendTraceTag(36738884U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.GrantSiteDesignRights invoked");
			this.GetOrUpdateSiteDesignTargets(id, true, false, principalNames, grantedRights);
		}

		// Token: 0x06021C76 RID: 138358 RVA: 0x00BC8B40 File Offset: 0x00BC6D40
		public void RevokeSiteDesignRights(Guid id, IEnumerable<string> principalNames)
		{
			ULS.SendTraceTag(36738885U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.RevokeSiteDesignRights invoked");
			this.GetOrUpdateSiteDesignTargets(id, true, true, principalNames, SiteDesignPrincipalRights.None);
		}

		// Token: 0x06021C77 RID: 138359 RVA: 0x00BC8B65 File Offset: 0x00BC6D65
		public SiteDesignPrincipal[] GetSiteDesignRights(Guid id)
		{
			ULS.SendTraceTag(36738886U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.GetSiteDesignRights invoked");
			return this.GetOrUpdateSiteDesignTargets(id, false, false, null, SiteDesignPrincipalRights.None);
		}

		// Token: 0x06021C78 RID: 138360 RVA: 0x00BC8B8C File Offset: 0x00BC6D8C
		private SiteDesignPrincipal[] GetOrUpdateSiteDesignTargets(Guid id, bool update, bool revoke = false, IEnumerable<string> principalNames = null, SiteDesignPrincipalRights grantedRights = SiteDesignPrincipalRights.None)
		{
			SiteDesignPrincipal[] array;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.UpdateSiteDesignTargets", 25448536U, 25448537U, 25448538U, SPLogType.Engagement, null))
			{
				bool flag = false;
				try
				{
					using (StorageProvider.DisposableObject<SPList> disposableObject = this.TryGetTable(StorageProvider.ItemType.SiteDesign))
					{
						if (disposableObject.Object == null)
						{
							spreliabilityMonitor.UnexpectedFailure(25448539U, "StorageProvider.UpdateSiteDesignTargets: Failed to load table", null);
							flag = true;
							throw new InvalidOperationException();
						}
						SPListItem splistItem = StorageProvider.TryGetItemFromList(disposableObject.Object, id, StorageProvider.ItemType.SiteDesign);
						if (splistItem == null)
						{
							spreliabilityMonitor.ExpectedFailure(25448540U, "StorageProvider.UpdateSiteDesignTargets: Failed to retrieve list item", null);
							flag = true;
							throw new FileNotFoundException();
						}
						SPAcl<SiteDesignPrincipalRights> spacl = StorageProvider.DeserializeTargetsAcl(splistItem["FormulaTargets"] as string);
						if (spacl == null)
						{
							spacl = new SPAcl<SiteDesignPrincipalRights>();
						}
						if (update)
						{
							if (principalNames != null)
							{
								IEnumerable<SPPrincipalInfo> enumerable;
								try
								{
									enumerable = StorageProvider.ResolvePrincipals(principalNames);
								}
								catch (Exception ex)
								{
									spreliabilityMonitor.ExpectedFailure(25523352U, ex, null);
									throw;
								}
								foreach (SPPrincipalInfo spprincipalInfo in enumerable)
								{
									if (revoke)
									{
										spacl.Remove(spprincipalInfo.LoginName);
									}
									else
									{
										spacl.Add(spprincipalInfo.LoginName, spprincipalInfo.DisplayName, null, grantedRights, SiteDesignPrincipalRights.None);
									}
								}
								splistItem["FormulaTargets"] = StorageProvider.SerializeTargetsAcl(spacl);
								splistItem.Update();
							}
							spreliabilityMonitor.Success(null);
							array = null;
						}
						else
						{
							SiteDesignPrincipal[] array2 = new SiteDesignPrincipal[spacl.Count];
							for (int i = 0; i < spacl.Count; i++)
							{
								SPAce<SiteDesignPrincipalRights> space = spacl[i];
								array2[i] = new SiteDesignPrincipal(space.PrincipalName, space.m_DisplayName, space.GrantRightsMask);
							}
							spreliabilityMonitor.Success(null);
							array = array2;
						}
					}
				}
				catch (Exception ex2)
				{
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(25448541U, ex2, null);
					}
					throw;
				}
			}
			return array;
		}

		// Token: 0x06021C79 RID: 138361 RVA: 0x00BC8DD8 File Offset: 0x00BC6FD8
		private static IEnumerable<SPPrincipalInfo> ResolvePrincipals(IEnumerable<string> principalNames)
		{
			List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			foreach (string text in principalNames)
			{
				SPPrincipalInfo spprincipalInfo = StorageProvider.ResolvePrincipal(SPContext.Current.Web, text);
				if (spprincipalInfo == null)
				{
					throw new SPException(SPResource.GetString("CannotFindGroup", new object[0]));
				}
				list.Add(spprincipalInfo);
			}
			return list;
		}

		// Token: 0x06021C7A RID: 138362 RVA: 0x00BC8E54 File Offset: 0x00BC7054
		internal static SPPrincipalInfo ResolvePrincipal(SPWeb web, string identifier)
		{
			SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(web, identifier, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.All, null, false);
			if (spprincipalInfo == null)
			{
				spprincipalInfo = SPUtility.ResolvePrincipal(web, identifier, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.All, null, true);
			}
			return spprincipalInfo;
		}

		// Token: 0x06021C7B RID: 138363 RVA: 0x00BC8E80 File Offset: 0x00BC7080
		private static SPAcl<SiteDesignPrincipalRights> DeserializeTargetsAcl(string serializedAcl)
		{
			SPAcl<SiteDesignPrincipalRights> spacl = null;
			if (!string.IsNullOrEmpty(serializedAcl))
			{
				try
				{
					spacl = new SPAcl<SiteDesignPrincipalRights>(serializedAcl);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36738887U, StorageProvider.GetULSCat(), ULSTraceLevel.Unexpected, "WebTemplateExtensions.StorageProvider.DeserializeTargetsAcl threw {0}", new object[] { ex.ToString() });
				}
			}
			return spacl;
		}

		// Token: 0x06021C7C RID: 138364 RVA: 0x00BC8EDC File Offset: 0x00BC70DC
		private static string SerializeTargetsAcl(SPAcl<SiteDesignPrincipalRights> acl)
		{
			string text = null;
			if (acl != null && acl.Count > 0)
			{
				text = acl.Serialize();
			}
			return text;
		}

		// Token: 0x06021C7D RID: 138365 RVA: 0x00BC8F00 File Offset: 0x00BC7100
		private static bool UserHasSiteDesignRights(string serializedAcl, SiteDesignPrincipalRights expectedRights)
		{
			SPAcl<SiteDesignPrincipalRights> spacl = StorageProvider.DeserializeTargetsAcl(serializedAcl);
			return spacl == null || spacl.Count == 0 || spacl.DoesUserHavePermissions(expectedRights);
		}

		// Token: 0x06021C7E RID: 138366 RVA: 0x00BC8F28 File Offset: 0x00BC7128
		public SiteDesignMetadata GetDefaultSiteDesign(SPWeb web)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.GetDefaultSiteDesign", 24446946U, 24446947U, 24446976U, SPLogType.Engagement, null))
			{
				try
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						using (StorageProvider.DisposableObject<SPList> disposableObject = this.TryGetTable(StorageProvider.ItemType.SiteDesign))
						{
							if (disposableObject.Object == null)
							{
								spreliabilityMonitor.UnexpectedFailure(24446977U, "StorageProvider.GetDefaultSiteDesign: Failed to load list", null);
								return null;
							}
							string text = web.WebTemplateId.ToString();
							SPQuery spquery = new SPQuery();
							spquery.Query = "\r\n        <Where>\r\n            <Eq>\r\n                <FieldRef Name='FormulaIsDefault' />\r\n                <Value Type='Boolean'>1</Value>\r\n            </Eq>\r\n        </Where>\r\n        ";
							SPListItemCollection items = disposableObject.Object.GetItems(spquery);
							for (int i = 0; i < items.Count; i++)
							{
								string text2 = (items[i]["FormulaWebTemplate"] as string) ?? string.Empty;
								if (text2 == text)
								{
									SiteDesignMetadata siteDesignMetadataFromItem = StorageProvider.GetSiteDesignMetadataFromItem(items[i]);
									spreliabilityMonitor.Success(null);
									return siteDesignMetadataFromItem;
								}
							}
							spreliabilityMonitor.Success(null);
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(24446978U, ex, null);
				}
			}
			return null;
		}

		// Token: 0x06021C7F RID: 138367 RVA: 0x00BC9094 File Offset: 0x00BC7294
		private void SetSiteDesignIsDefault(SPList siteDesignsTable, SPListItem item, Guid itemId, bool isDefault, string webTemplate, out SPListItem previousDefault)
		{
			previousDefault = null;
			webTemplate = webTemplate ?? string.Empty;
			if (!isDefault)
			{
				item["FormulaIsDefault"] = false;
				return;
			}
			SPListItemCollection items = siteDesignsTable.GetItems(new SPQuery
			{
				Query = "\r\n        <Where>\r\n            <Eq>\r\n                <FieldRef Name='FormulaIsDefault' />\r\n                <Value Type='Boolean'>1</Value>\r\n            </Eq>\r\n        </Where>\r\n        "
			});
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				string text = (splistItem["FormulaWebTemplate"] as string) ?? string.Empty;
				if (text == webTemplate && StorageProvider.GetGuidFromObject(splistItem["FormulaGuid"]) != itemId)
				{
					splistItem["FormulaIsDefault"] = false;
					previousDefault = splistItem;
					splistItem.Update();
				}
			}
			item["FormulaIsDefault"] = true;
		}

		// Token: 0x06021C80 RID: 138368 RVA: 0x00BC9190 File Offset: 0x00BC7390
		public SiteDesignMetadata CreateSiteDesign(SiteDesignCreationInfo info)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.CreateSiteDesign", 23123992U, 23123993U, 23123994U, SPLogType.Engagement, null))
			{
				if (info == null)
				{
					spreliabilityMonitor.UnexpectedFailure(23123995U, "WebTemplateExtensions.StorageProvider.CreateSiteDesign: Info is null", null);
					throw new ArgumentNullException("info");
				}
				if (string.IsNullOrEmpty(info.Title))
				{
					spreliabilityMonitor.UnexpectedFailure(23123996U, "WebTemplateExtensions.StorageProvider.CreateSiteDesign: Info.Title is missing", null);
					throw new ArgumentNullException("info.Title");
				}
				if (SPContext.Current == null || SPContext.Current.Web == null)
				{
					spreliabilityMonitor.UnexpectedFailure(23123997U, "WebTemplateExtensions.StorageProvider.CreateSiteDesign: SPContext.Current or SPContext.Current.Web is null", null);
					throw new InvalidOperationException();
				}
				SPListItem splistItem = null;
				bool flag = false;
				try
				{
					using (StorageProvider.DisposableObject<SPList> disposableObject = this.TryGetTable(StorageProvider.ItemType.SiteDesign))
					{
						if (disposableObject.Object != null)
						{
							if (disposableObject.Object.ItemCount >= 100)
							{
								flag = true;
								spreliabilityMonitor.ExpectedFailure(25248197U, "WebTemplateExtensions.StorageProvider.CreateSiteDesign: Exceeded site design limit", null);
								throw new ArgumentOutOfRangeException();
							}
							Guid guid = Guid.NewGuid();
							SPListItem splistItem2 = disposableObject.Object.Items.Add();
							splistItem2["Title"] = info.Title;
							splistItem2["FormulaGuid"] = guid;
							splistItem2["FormulaWebTemplate"] = info.WebTemplate;
							splistItem2["FormulaDescription"] = info.Description;
							splistItem2["FormulaRecipeGuids"] = StorageProvider.SerializeGuidArray(info.SiteScriptIds);
							splistItem2["FormulaPreviewImage"] = info.PreviewImageUrl;
							splistItem2["FormulaPictureAltText"] = info.PreviewImageAltText;
							splistItem2["FormulaVersion"] = 1;
							try
							{
								this.SetSiteDesignIsDefault(disposableObject.Object, splistItem2, guid, info.IsDefault, info.WebTemplate, out splistItem);
								splistItem2.Update();
							}
							catch (Exception)
							{
								if (splistItem != null)
								{
									try
									{
										splistItem["FormulaIsDefault"] = true;
										splistItem.Update();
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(36738888U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.CreateSiteDesign failed restore Default to item: {0}", new object[] { ex.ToString() });
									}
								}
								throw;
							}
							spreliabilityMonitor.Success(null);
							return new SiteDesignMetadata
							{
								Title = info.Title,
								Id = guid,
								WebTemplate = info.WebTemplate,
								Description = info.Description,
								SiteScriptIds = info.SiteScriptIds,
								PreviewImageUrl = info.PreviewImageUrl,
								PreviewImageAltText = info.PreviewImageAltText,
								Version = 1,
								IsDefault = info.IsDefault
							};
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(23123998U, "WebTemplateExtensions.StorageProvider.CreateSiteDesign: table could not be retrieved", null);
						}
					}
				}
				catch (Exception ex2)
				{
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(23123999U, ex2, null);
					}
					throw;
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06021C81 RID: 138369 RVA: 0x00BC94D4 File Offset: 0x00BC76D4
		public SiteDesignMetadata UpdateSiteDesign(SiteDesignMetadata updateInfo)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.UpdateSiteDesign", 25745603U, 25745604U, 25745605U, SPLogType.Engagement, null))
			{
				if (updateInfo == null)
				{
					spreliabilityMonitor.ExpectedFailure(25745606U, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign: updateInfo is null", null);
					throw new ArgumentNullException("updateInfo");
				}
				if (updateInfo.Title == string.Empty)
				{
					spreliabilityMonitor.ExpectedFailure(25745607U, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign: updateInfo.Title is empty", null);
					throw new ArgumentException("updateInfo.Title");
				}
				if (updateInfo.WebTemplate == string.Empty)
				{
					spreliabilityMonitor.ExpectedFailure(25745608U, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign: updateInfo.WebTemplate is empty", null);
					throw new ArgumentException("updateInfo.WebTemplate");
				}
				if (updateInfo.Id == Guid.Empty)
				{
					spreliabilityMonitor.ExpectedFailure(25745609U, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign: updateInfo.Id is empty", null);
					throw new ArgumentException("updateInfo.Id");
				}
				SPListItem splistItem = null;
				bool flag = false;
				try
				{
					using (StorageProvider.DisposableObject<SPList> disposableObject = this.TryGetTable(StorageProvider.ItemType.SiteDesign))
					{
						if (disposableObject.Object != null)
						{
							SPListItem splistItem2 = StorageProvider.TryGetItemFromList(disposableObject.Object, updateInfo.Id, StorageProvider.ItemType.SiteDesign);
							if (splistItem2 == null)
							{
								spreliabilityMonitor.ExpectedFailure(25745610U, "StorageProvider.UpdateSiteDesign: Failed to retrieve list item", null);
								flag = true;
								throw new FileNotFoundException();
							}
							if (updateInfo.Title != null)
							{
								splistItem2["Title"] = updateInfo.Title;
							}
							if (updateInfo.WebTemplate != null)
							{
								splistItem2["FormulaWebTemplate"] = updateInfo.WebTemplate;
							}
							if (updateInfo.Description != null)
							{
								splistItem2["FormulaDescription"] = updateInfo.Description;
							}
							if (updateInfo.SiteScriptIds != null)
							{
								splistItem2["FormulaRecipeGuids"] = StorageProvider.SerializeGuidArray(updateInfo.SiteScriptIds);
							}
							if (updateInfo.PreviewImageUrl != null)
							{
								splistItem2["FormulaPreviewImage"] = updateInfo.PreviewImageUrl;
							}
							if (updateInfo.PreviewImageAltText != null)
							{
								splistItem2["FormulaPictureAltText"] = updateInfo.PreviewImageAltText;
							}
							if (updateInfo.Version > 0)
							{
								splistItem2["FormulaVersion"] = updateInfo.Version;
							}
							try
							{
								this.SetSiteDesignIsDefault(disposableObject.Object, splistItem2, updateInfo.Id, updateInfo.IsDefault, splistItem2["FormulaWebTemplate"] as string, out splistItem);
								splistItem2.Update();
							}
							catch (Exception)
							{
								if (splistItem != null)
								{
									try
									{
										splistItem["FormulaIsDefault"] = true;
										splistItem.Update();
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(36738889U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign failed restore Default to item: {0}", new object[] { ex.ToString() });
									}
								}
								throw;
							}
							SPListItem splistItem3 = StorageProvider.TryGetItemFromList(disposableObject.Object, updateInfo.Id, StorageProvider.ItemType.SiteDesign);
							if (splistItem3 == null)
							{
								spreliabilityMonitor.ExpectedFailure(25745612U, "StorageProvider.UpdateSiteDesign: Failed to retrieve list item after update", null);
								flag = true;
								throw new FileNotFoundException();
							}
							SiteDesignMetadata siteDesignMetadataFromItem = StorageProvider.GetSiteDesignMetadataFromItem(splistItem3);
							spreliabilityMonitor.Success(null);
							return siteDesignMetadataFromItem;
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(25745613U, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign: table could not be retrieved", null);
						}
					}
				}
				catch (Exception ex2)
				{
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(25745614U, ex2, null);
					}
					throw;
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06021C82 RID: 138370 RVA: 0x00BC9840 File Offset: 0x00BC7A40
		private static string SerializeGuidArray(Guid[] guids)
		{
			if (guids != null && guids.Length != 0)
			{
				return string.Join<Guid>('#'.ToString(), guids);
			}
			return null;
		}

		// Token: 0x06021C83 RID: 138371 RVA: 0x00BC9867 File Offset: 0x00BC7A67
		public SiteDesignMetadata[] GetSiteDesigns()
		{
			ULS.SendTraceTag(36738890U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.GetSiteDesigns invoked");
			return this.GetSiteDesignsInternal(false);
		}

		// Token: 0x06021C84 RID: 138372 RVA: 0x00BC9886 File Offset: 0x00BC7A86
		public SiteDesignMetadata[] GetFilteredSiteDesigns()
		{
			ULS.SendTraceTag(36738891U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.GetFilteredSiteDesigns invoked");
			return this.GetSiteDesignsInternal(true);
		}

		// Token: 0x06021C85 RID: 138373 RVA: 0x00BC98A8 File Offset: 0x00BC7AA8
		public SiteDesignMetadata[] GetSiteDesignsInternal(bool filter)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.GetSiteDesignsInternal", 23124000U, 23124001U, 23124002U, SPLogType.Engagement, null))
			{
				try
				{
					using (StorageProvider.DisposableObject<SPList> disposableObject = this.TryGetTable(StorageProvider.ItemType.SiteDesign))
					{
						if (disposableObject.Object != null)
						{
							SPQuery spquery = new SPQuery();
							spquery.RowLimit = 5000U;
							SPListItemCollection items = disposableObject.Object.GetItems(spquery);
							List<SiteDesignMetadata> list = new List<SiteDesignMetadata>(items.Count);
							if (filter)
							{
								bool flag = false;
								bool flag2 = false;
								int i = 0;
								while (i < items.Count)
								{
									string text = items[i]["FormulaTargets"] as string;
									if (string.IsNullOrEmpty(text))
									{
										goto IL_00A7;
									}
									if (!flag2)
									{
										flag = SPHubSite.IsCurrentUserAdministrator();
										flag2 = true;
									}
									if (flag || StorageProvider.UserHasSiteDesignRights(text, SiteDesignPrincipalRights.View))
									{
										goto IL_00A7;
									}
									IL_00BB:
									i++;
									continue;
									IL_00A7:
									list.Add(StorageProvider.GetSiteDesignMetadataFromItem(items[i]));
									goto IL_00BB;
								}
							}
							else
							{
								for (int j = 0; j < items.Count; j++)
								{
									list.Add(StorageProvider.GetSiteDesignMetadataFromItem(items[j]));
								}
							}
							spreliabilityMonitor.Success(null);
							return list.ToArray();
						}
						spreliabilityMonitor.UnexpectedFailure(23124003U, "WebTemplateExtensions.StorageProvider.GetSiteDesignsInternal: table could not be retrieved", null);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(23124032U, ex, null);
					throw;
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06021C86 RID: 138374 RVA: 0x00BC9A50 File Offset: 0x00BC7C50
		private StorageProvider.DisposableObject<SPList> TryGetTable(StorageProvider.ItemType itemType)
		{
			IDisposable disposable = null;
			StorageProvider.DisposableObject<SPList> disposableObject;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.TryGetTable", 23124039U, 23124040U, 23124041U, SPLogType.Engagement, null))
			{
				try
				{
					string text = ((itemType == StorageProvider.ItemType.SiteScript) ? "RecipesTable" : "FormulasTable");
					ULS.SendTraceTag(36738892U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.TryGetTable attempt to retrieve table {0}", new object[] { text });
					if (!SPGlobal.IsSPO)
					{
						spreliabilityMonitor.UnexpectedFailure(0U, "StorageProvider.TryGetTable: Attempted use from non-SPO", null);
						return new StorageProvider.DisposableObject<SPList>(null, null);
					}
					SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(this.SiteSubscriptionId, false);
					disposable = sptenantStore;
					if (sptenantStore == null)
					{
						spreliabilityMonitor.UnexpectedFailure(23124046U, "StorageProvider.TryGetTable: Failed to load Tenant Store", null);
						return new StorageProvider.DisposableObject<SPList>(null, disposable);
					}
					SPWeb fundamentalWeb = sptenantStore.FundamentalWeb;
					if (fundamentalWeb == null)
					{
						spreliabilityMonitor.UnexpectedFailure(23124045U, "StorageProvider.TryGetTable: Failed to retrieve Fundamental Web", null);
						return new StorageProvider.DisposableObject<SPList>(null, disposable);
					}
					if (StorageProvider.EnsureSiteFeatureActivated(fundamentalWeb.Site, StorageProvider.RECIPES_FEATURE_GUID))
					{
						SPList splist = fundamentalWeb.Lists.TryGetList(text);
						if (splist != null)
						{
							spreliabilityMonitor.Success(null);
							return new StorageProvider.DisposableObject<SPList>(splist, disposable);
						}
						spreliabilityMonitor.UnexpectedFailure(23124043U, "StorageProvider.TryGetTable: Failed to retrieve table", null);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(23124044U, "StorageProvider.TryGetTable: Failed to activate Recipes feature", null);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(23124047U, ex, null);
				}
				disposableObject = new StorageProvider.DisposableObject<SPList>(null, disposable);
			}
			return disposableObject;
		}

		// Token: 0x06021C87 RID: 138375 RVA: 0x00BC9BF4 File Offset: 0x00BC7DF4
		private static SiteDesignMetadata GetSiteDesignMetadataFromItem(SPListItem item)
		{
			return new SiteDesignMetadata
			{
				Title = item.Title,
				Id = StorageProvider.GetGuidFromObject(item["FormulaGuid"]),
				WebTemplate = (item["FormulaWebTemplate"] as string),
				Description = (item["FormulaDescription"] as string),
				SiteScriptIds = StorageProvider.DeserializeGuidArray(item["FormulaRecipeGuids"] as string),
				PreviewImageUrl = (item["FormulaPreviewImage"] as string),
				PreviewImageAltText = (item["FormulaPictureAltText"] as string),
				Version = StorageProvider.GetIntFromObject(item["FormulaVersion"]),
				IsDefault = StorageProvider.GetBoolFromObject(item["FormulaIsDefault"])
			};
		}

		// Token: 0x06021C88 RID: 138376 RVA: 0x00BC9CCC File Offset: 0x00BC7ECC
		private static Guid[] DeserializeGuidArray(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return null;
			}
			string[] array = str.Split(new char[] { '#' });
			List<Guid> list = new List<Guid>();
			Guid empty = Guid.Empty;
			foreach (string text in array)
			{
				if (Guid.TryParse(text, out empty) && empty != Guid.Empty)
				{
					list.Add(empty);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06021C89 RID: 138377 RVA: 0x00BC9D48 File Offset: 0x00BC7F48
		private static SPListItem TryGetItemFromList(SPList list, Guid itemGuid, StorageProvider.ItemType itemType)
		{
			SPListItem splistItem2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.TryGetItemFromList", 23124048U, 23124049U, 23124050U, SPLogType.Engagement, null))
			{
				try
				{
					string text = ((itemType == StorageProvider.ItemType.SiteScript) ? "RecipeGuid" : "FormulaGuid");
					ULS.SendTraceTag(36738893U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.TryGetItemFromList attempt to retrieve with {0}={1}", new object[] { text, itemGuid });
					SPListItemCollection items = list.GetItems(new SPQuery
					{
						Query = string.Format(CultureInfo.InvariantCulture, "\r\n            <Where>\r\n                <Eq>\r\n                    <FieldRef Name='{0}' />\r\n                    <Value Type='Guid'>{1}</Value>\r\n                </Eq>\r\n            </Where>\r\n            ", new object[] { text, itemGuid })
					});
					if (items.Count > 0)
					{
						SPListItem splistItem = items[0];
						if (items.Count > 1)
						{
							spreliabilityMonitor.UnexpectedFailure(23124052U, string.Format(CultureInfo.InvariantCulture, "TryGetItemFromList: Too many items returned in query. Count: {0}, itemGuid: {1}", new object[] { items.Count, itemGuid }), null);
						}
						else
						{
							spreliabilityMonitor.Success(null);
						}
						return splistItem;
					}
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36738894U), "TryGetItemFromList: Item not found", null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(23124053U, ex, null);
				}
				splistItem2 = null;
			}
			return splistItem2;
		}

		// Token: 0x06021C8A RID: 138378 RVA: 0x00BC9EC4 File Offset: 0x00BC80C4
		private static ULSCat GetULSCat()
		{
			return ULSCat.msoulscat_WSS_General;
		}

		// Token: 0x06021C8B RID: 138379 RVA: 0x00BC9ECB File Offset: 0x00BC80CB
		private static CultureInfo GetUICulture()
		{
			if (SPContext.Current == null)
			{
				return CultureInfo.InvariantCulture;
			}
			return SPContext.Current.Web.UICulture;
		}

		// Token: 0x06021C8C RID: 138380 RVA: 0x00BC9EEC File Offset: 0x00BC80EC
		private static void EnsureSiteScriptContent(string content, out bool scriptParseFailure)
		{
			scriptParseFailure = true;
			CultureInfo uiculture = StorageProvider.GetUICulture();
			if (content.Length > 30000)
			{
				throw new SPException(SPUtility.GetLocalizedString("$Resources:core,WebTemplateExtensionsFeature_Script_TooLong;", "core", (uint)uiculture.LCID));
			}
			ActionHandlerParameters actionHandlerParameters = new ActionHandlerParameters(null, uiculture, ActionTrigger.Default);
			SiteScript siteScript = SiteScriptManager.ConstructSiteScript(content, null, ActionRegistry.GetDefaultActionRegistry(actionHandlerParameters), true);
			if (siteScript.actions.Count == 0)
			{
				throw new SPException(SPUtility.GetLocalizedString("$Resources:core,WebTemplateExtensionsFeature_Script_NoActions;", "core", (uint)uiculture.LCID));
			}
			if (siteScript.actions.Count > 30)
			{
				throw new SPException(SPUtility.GetLocalizedString("$Resources:core,WebTemplateExtensionsFeature_Script_TooManyActions;", "core", (uint)uiculture.LCID));
			}
			scriptParseFailure = false;
		}

		// Token: 0x06021C8D RID: 138381 RVA: 0x00BC9F98 File Offset: 0x00BC8198
		private static bool EnsureSiteFeatureActivated(SPSite spSite, Guid featureId)
		{
			SPFeature spfeature = spSite.Features[featureId];
			if (spfeature != null)
			{
				ULS.SendTraceTag(36738895U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "SPUtility.EnsureSiteFeatureActivated: Feature '{0}' is already enabled on SPSite '{1}. No action is taken here.", new object[]
				{
					featureId.ToString("D"),
					spSite.Url
				});
				return true;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.EnsureSiteFeatureActivated", 23124055U, 23124056U, 23124057U, SPLogType.Engagement, null))
			{
				bool allowUnsafeUpdates = spSite.RootWeb.AllowUnsafeUpdates;
				try
				{
					ULS.SendTraceTag(36738896U, StorageProvider.GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.EnsureSiteFeatureActivated: Feature '{0}' is not enabled on SPSite '{1}. Enable it now.", new object[]
					{
						featureId.ToString("D"),
						spSite.Url
					});
					spSite.RootWeb.AllowUnsafeUpdates = true;
					spSite.Features.Add(featureId);
					spreliabilityMonitor.Success(null);
					return true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36738897U, StorageProvider.GetULSCat(), ULSTraceLevel.Unexpected, "WebTemplateExtensions.StorageProvider.EnsureSiteFeatureActivatedd: Failed to enable feature {0} on SPSite {1}. Ex: {2}", new object[]
					{
						featureId.ToString("D"),
						spSite.Url,
						ex
					});
					spreliabilityMonitor.UnexpectedFailure(23124060U, ex, null);
				}
				finally
				{
					spSite.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
			return false;
		}

		// Token: 0x0401B28D RID: 111245
		private const string RECIPE_TITLE_FIELD_NAME = "RecipeTitle";

		// Token: 0x0401B28E RID: 111246
		private const string RECIPE_GUID_FIELD_NAME = "RecipeGuid";

		// Token: 0x0401B28F RID: 111247
		private const string RECIPE_VERSION_FIELD_NAME = "RecipeVersion";

		// Token: 0x0401B290 RID: 111248
		private const string RECIPE_DESCRIPTION_FIELD_NAME = "RecipeDescription";

		// Token: 0x0401B291 RID: 111249
		private const string FORMULA_TITLE_FIELD_NAME = "Title";

		// Token: 0x0401B292 RID: 111250
		private const string FORMULA_GUID_FIELD_NAME = "FormulaGuid";

		// Token: 0x0401B293 RID: 111251
		private const string FORMULA_DESCRIPTION_FIELD_NAME = "FormulaDescription";

		// Token: 0x0401B294 RID: 111252
		private const string FORMULA_WEB_TEMPLATE_FIELD_NAME = "FormulaWebTemplate";

		// Token: 0x0401B295 RID: 111253
		private const string FORMULA_RECIPES_FIELD_NAME = "FormulaRecipeGuids";

		// Token: 0x0401B296 RID: 111254
		private const string FORMULA_DESIGN_PACKAGE_FIELD_NAME = "FormulaDesignPackage";

		// Token: 0x0401B297 RID: 111255
		private const string FORMULA_PREVIEW_IMAGE_FIELD_NAME = "FormulaPreviewImage";

		// Token: 0x0401B298 RID: 111256
		private const string FORMULA_PICTURE_ALT_TEXT_FIELD_NAME = "FormulaPictureAltText";

		// Token: 0x0401B299 RID: 111257
		private const string FORMULA_VERSION_FIELD_NAME = "FormulaVersion";

		// Token: 0x0401B29A RID: 111258
		private const string FORMULA_TARGETS_FIELD_NAME = "FormulaTargets";

		// Token: 0x0401B29B RID: 111259
		private const string FORMULA_IS_DEFAULT_FIELD_NAME = "FormulaIsDefault";

		// Token: 0x0401B29C RID: 111260
		private const char GUID_DELIMITER = '#';

		// Token: 0x0401B29D RID: 111261
		private const int MAX_ROW_LIMIT = 5000;

		// Token: 0x0401B29E RID: 111262
		private const int MAX_SITE_SCRIPT_COUNT = 100;

		// Token: 0x0401B29F RID: 111263
		private const int MAX_SITE_DESIGN_COUNT = 100;

		// Token: 0x0401B2A0 RID: 111264
		private const int MAX_RECIPE_CHAR_COUNT = 30000;

		// Token: 0x0401B2A1 RID: 111265
		private const string DEFAULT_FORMULA_QUERY_STRING = "\r\n        <Where>\r\n            <Eq>\r\n                <FieldRef Name='FormulaIsDefault' />\r\n                <Value Type='Boolean'>1</Value>\r\n            </Eq>\r\n        </Where>\r\n        ";

		// Token: 0x0401B2A2 RID: 111266
		private static readonly Guid RECIPES_FEATURE_GUID = new Guid("C7EAC7CE-6F84-4FF4-B5BF-48BBB827568B");

		// Token: 0x0401B2A3 RID: 111267
		private static readonly Guid EnsureSiteScriptContentKillSwitch = new Guid("3ad23663-188a-4b84-a10b-afbfb70bfa6a");

		// Token: 0x0401B2A4 RID: 111268
		private static readonly Guid ResolvePrincipalNamesKillSwitch = new Guid("0fcbb8bf-a9f1-4ecd-81ea-f01c1be60b6a");

		// Token: 0x0200390A RID: 14602
		internal enum ItemType
		{
			// Token: 0x0401B2A7 RID: 111271
			SiteScript,
			// Token: 0x0401B2A8 RID: 111272
			SiteDesign
		}

		// Token: 0x0200390B RID: 14603
		internal class DisposableObject<T> : IDisposable
		{
			// Token: 0x1700A995 RID: 43413
			// (get) Token: 0x06021C8F RID: 138383 RVA: 0x00BCA13F File Offset: 0x00BC833F
			internal T Object
			{
				get
				{
					return this._object;
				}
			}

			// Token: 0x06021C90 RID: 138384 RVA: 0x00BCA147 File Offset: 0x00BC8347
			internal DisposableObject(T inputObject, IDisposable disposable)
			{
				this._object = inputObject;
				this._disposable = disposable;
			}

			// Token: 0x06021C91 RID: 138385 RVA: 0x00BCA15D File Offset: 0x00BC835D
			public void Dispose()
			{
				if (this._disposable != null)
				{
					this._disposable.Dispose();
					this._disposable = null;
				}
			}

			// Token: 0x0401B2A9 RID: 111273
			private T _object;

			// Token: 0x0401B2AA RID: 111274
			private IDisposable _disposable;
		}
	}
}
