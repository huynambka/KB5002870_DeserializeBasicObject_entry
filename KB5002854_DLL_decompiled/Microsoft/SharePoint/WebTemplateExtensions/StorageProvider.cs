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

namespace Microsoft.SharePoint.WebTemplateExtensions;

internal class StorageProvider : IStorageProvider
{
	internal enum ItemType
	{
		SiteScript,
		SiteDesign
	}

	internal class DisposableObject<T> : IDisposable
	{
		private T _object;

		private IDisposable _disposable;

		internal T Object => _object;

		internal DisposableObject(T inputObject, IDisposable disposable)
		{
			_object = inputObject;
			_disposable = disposable;
		}

		public void Dispose()
		{
			if (_disposable != null)
			{
				_disposable.Dispose();
				_disposable = null;
			}
		}
	}

	private const string RECIPE_TITLE_FIELD_NAME = "RecipeTitle";

	private const string RECIPE_GUID_FIELD_NAME = "RecipeGuid";

	private const string RECIPE_VERSION_FIELD_NAME = "RecipeVersion";

	private const string RECIPE_DESCRIPTION_FIELD_NAME = "RecipeDescription";

	private const string FORMULA_TITLE_FIELD_NAME = "Title";

	private const string FORMULA_GUID_FIELD_NAME = "FormulaGuid";

	private const string FORMULA_DESCRIPTION_FIELD_NAME = "FormulaDescription";

	private const string FORMULA_WEB_TEMPLATE_FIELD_NAME = "FormulaWebTemplate";

	private const string FORMULA_RECIPES_FIELD_NAME = "FormulaRecipeGuids";

	private const string FORMULA_DESIGN_PACKAGE_FIELD_NAME = "FormulaDesignPackage";

	private const string FORMULA_PREVIEW_IMAGE_FIELD_NAME = "FormulaPreviewImage";

	private const string FORMULA_PICTURE_ALT_TEXT_FIELD_NAME = "FormulaPictureAltText";

	private const string FORMULA_VERSION_FIELD_NAME = "FormulaVersion";

	private const string FORMULA_TARGETS_FIELD_NAME = "FormulaTargets";

	private const string FORMULA_IS_DEFAULT_FIELD_NAME = "FormulaIsDefault";

	private const char GUID_DELIMITER = '#';

	private const int MAX_ROW_LIMIT = 5000;

	private const int MAX_SITE_SCRIPT_COUNT = 100;

	private const int MAX_SITE_DESIGN_COUNT = 100;

	private const int MAX_RECIPE_CHAR_COUNT = 30000;

	private const string DEFAULT_FORMULA_QUERY_STRING = "\r\n        <Where>\r\n            <Eq>\r\n                <FieldRef Name='FormulaIsDefault' />\r\n                <Value Type='Boolean'>1</Value>\r\n            </Eq>\r\n        </Where>\r\n        ";

	private static readonly Guid RECIPES_FEATURE_GUID = new Guid("C7EAC7CE-6F84-4FF4-B5BF-48BBB827568B");

	private static readonly Guid EnsureSiteScriptContentKillSwitch = new Guid("3ad23663-188a-4b84-a10b-afbfb70bfa6a");

	private static readonly Guid ResolvePrincipalNamesKillSwitch = new Guid("0fcbb8bf-a9f1-4ecd-81ea-f01c1be60b6a");

	private Guid SiteSubscriptionId { get; set; }

	public StorageProvider(Guid siteSubscriptionId)
	{
		SiteSubscriptionId = siteSubscriptionId;
	}

	private SiteScriptMetadata LoadSiteScriptInternal(Guid id, bool loadContents)
	{
		SiteScriptMetadata siteScriptMetadata = null;
		bool flag = false;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.LoadSiteScriptInternal", 23123921u, 23123922u, 23123923u);
		try
		{
			using DisposableObject<SPList> disposableObject = TryGetTable(ItemType.SiteScript);
			if (disposableObject.Object == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(23123985u, "StorageProvider.LoadSiteScriptInternal: Failed to load recipe library");
				flag = true;
				throw new InvalidOperationException();
			}
			SPListItem sPListItem = TryGetItemFromList(disposableObject.Object, id, ItemType.SiteScript);
			if (sPListItem == null)
			{
				sPReliabilityMonitor.ExpectedFailure(23123984u, "StorageProvider.LoadSiteScriptInternal: Failed to retrieve recipe list item");
				flag = true;
				throw new FileNotFoundException();
			}
			SPFile file = sPListItem.File;
			if (file == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(23123924u, "StorageProvider.LoadSiteScriptInternal: Failed to load recipe file");
				flag = true;
				throw new FileNotFoundException();
			}
			siteScriptMetadata = GetSiteScriptMetadataFromItem(sPListItem);
			if (loadContents)
			{
				using StreamReader streamReader = new StreamReader(file.OpenBinaryStream());
				siteScriptMetadata.Content = streamReader.ReadToEnd();
			}
			sPReliabilityMonitor.Success();
			return siteScriptMetadata;
		}
		catch (Exception ex)
		{
			if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(23123926u, ex);
			}
			throw;
		}
	}

	public SiteScriptMetadata GetSiteScriptMetadata(Guid id)
	{
		return LoadSiteScriptInternal(id, loadContents: true);
	}

	public SiteScriptMetadata CreateSiteScript(SiteScriptCreationInfo info)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.CreateSiteScript", 23123932u, 23123933u, 23123934u);
		if (info == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(23123935u, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Info is null");
			throw new ArgumentNullException("info");
		}
		if (string.IsNullOrEmpty(info.Title))
		{
			sPReliabilityMonitor.UnexpectedFailure(23123936u, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Info.Title is missing");
			throw new ArgumentNullException("info.Title");
		}
		if (info.ContentStream == null && info.Content == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(23123937u, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Info has no content");
			throw new ArgumentNullException("info.ContentStream");
		}
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(23123938u, "WebTemplateExtensions.StorageProvider.CreateSiteScript: SPContext.Current or SPContext.Current.Web is null");
			throw new InvalidOperationException();
		}
		bool scriptParseFailure = false;
		bool flag = false;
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
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36738846u), "WebTemplateExtensions.StorageProvider.CreateSiteScript: ContentStream resolved empty");
					throw new ArgumentException("info.ContentStream");
				}
			}
			if (!SPKillSwitch.IsActivated(EnsureSiteScriptContentKillSwitch, "1/5/2018", "EnsureSiteScriptContent"))
			{
				EnsureSiteScriptContent(text, out scriptParseFailure);
			}
			using DisposableObject<SPList> disposableObject = TryGetTable(ItemType.SiteScript);
			if (disposableObject.Object != null)
			{
				if (disposableObject.Object.ItemCount >= 100)
				{
					flag = true;
					sPReliabilityMonitor.ExpectedFailure(25248196u, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Exceeded site script limit");
					throw new ArgumentOutOfRangeException();
				}
				Guid guid = Guid.NewGuid();
				string siteScriptFileName = GetSiteScriptFileName(guid);
				SPFile sPFile;
				try
				{
					byte[] bytes = Encoding.UTF8.GetBytes(text);
					sPFile = disposableObject.Object.RootFolder.Files.Add(siteScriptFileName, bytes, overwrite: true);
				}
				catch (EncoderFallbackException)
				{
					sPReliabilityMonitor.UnexpectedFailure(23123939u, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Failed to convert info.Content to byte array");
					flag = true;
					throw new ArgumentException("info.Content");
				}
				if (sPFile != null)
				{
					if (sPFile.Exists)
					{
						SPListItem item = sPFile.Item;
						item["RecipeTitle"] = info.Title;
						item["RecipeGuid"] = guid;
						item["RecipeVersion"] = 1;
						item["RecipeDescription"] = ((info.Description == null) ? string.Empty : info.Description);
						try
						{
							item.Update();
							sPReliabilityMonitor.Success();
							return new SiteScriptMetadata(info.Title, 0, info.Description, guid);
						}
						catch (Exception ex2)
						{
							sPReliabilityMonitor.UnexpectedFailure(23123968u, ex2);
							flag = true;
							ULS.SendTraceTag(36738847u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.CreateSiteScript failed to update fields. Attempting to delete file.");
							sPFile.Delete();
							ULS.SendTraceTag(36738848u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.CreateSiteScript failed to update fields. File deleted.");
							throw new InvalidOperationException();
						}
					}
					sPReliabilityMonitor.UnexpectedFailure(23123971u, "WebTemplateExtensions.StorageProvider.CreateSiteScript: File did not exist");
					flag = true;
					throw new InvalidOperationException();
				}
				sPReliabilityMonitor.UnexpectedFailure(23123972u, "WebTemplateExtensions.StorageProvider.CreateSiteScript: File created was null");
				flag = true;
				throw new InvalidOperationException();
			}
			sPReliabilityMonitor.UnexpectedFailure(23123973u, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Library could not be retrieved");
			flag = true;
			throw new InvalidOperationException();
		}
		catch (Exception ex3)
		{
			if (scriptParseFailure)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36738849u), ex3);
			}
			else if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(23123974u, ex3);
			}
			ULS.SendTraceTag(36738850u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.CreateSiteScript: Unexpected exception thrown: {0}", ex3);
			throw;
		}
	}

	public SiteScriptMetadata UpdateSiteScript(SiteScriptMetadata updateInfo)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.UpdateSiteScript", 25745560u, 25745561u, 25745562u);
		if (updateInfo == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(25745563u, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: updateInfo is null");
			throw new ArgumentNullException("updateInfo");
		}
		if (updateInfo.Title == string.Empty)
		{
			sPReliabilityMonitor.UnexpectedFailure(25745564u, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: updateInfo.Title is missing");
			throw new ArgumentException("updateInfo.Title");
		}
		if (updateInfo.Content == string.Empty)
		{
			sPReliabilityMonitor.UnexpectedFailure(25745565u, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: updateInfo has no content");
			throw new ArgumentException("updateInfo.Content");
		}
		if (updateInfo.Id == Guid.Empty)
		{
			sPReliabilityMonitor.ExpectedFailure(25745566u, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: updateInfo.Id is empty");
			throw new ArgumentException("updateInfo.Id");
		}
		bool scriptParseFailure = false;
		bool flag = false;
		try
		{
			if (updateInfo.Content != null && !SPKillSwitch.IsActivated(EnsureSiteScriptContentKillSwitch, "1/5/2018", "EnsureSiteScriptContent"))
			{
				EnsureSiteScriptContent(updateInfo.Content, out scriptParseFailure);
			}
			using DisposableObject<SPList> disposableObject = TryGetTable(ItemType.SiteScript);
			if (disposableObject.Object != null)
			{
				SPListItem sPListItem = TryGetItemFromList(disposableObject.Object, updateInfo.Id, ItemType.SiteScript);
				SPFile sPFile = null;
				if (sPListItem == null)
				{
					sPReliabilityMonitor.ExpectedFailure(25745567u, "StorageProvider.UpdateSiteScript: Failed to retrieve recipe list item");
					flag = true;
					throw new FileNotFoundException();
				}
				if (updateInfo.Content != null)
				{
					sPFile = sPListItem.File;
					if (sPFile == null)
					{
						sPReliabilityMonitor.UnexpectedFailure(25745568u, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: File created was null");
						flag = true;
						throw new InvalidOperationException();
					}
					if (!sPFile.Exists)
					{
						sPReliabilityMonitor.UnexpectedFailure(25745569u, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: File did not exist");
						flag = true;
						throw new InvalidOperationException();
					}
					byte[] bytes;
					try
					{
						bytes = Encoding.UTF8.GetBytes(updateInfo.Content);
					}
					catch (EncoderFallbackException)
					{
						sPReliabilityMonitor.UnexpectedFailure(25745570u, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: Failed to convert info.Content to byte array");
						flag = true;
						throw new ArgumentException("updateInfo.Content");
					}
					sPFile.SaveBinary(bytes);
				}
				if (updateInfo.Title != null || updateInfo.Version > 0 || updateInfo.Description != null)
				{
					if (sPFile != null)
					{
						sPListItem = TryGetItemFromList(disposableObject.Object, updateInfo.Id, ItemType.SiteScript);
					}
					if (updateInfo.Title != null)
					{
						sPListItem["RecipeTitle"] = updateInfo.Title;
					}
					if (updateInfo.Version > 0)
					{
						sPListItem["RecipeVersion"] = updateInfo.Version;
					}
					if (updateInfo.Description != null)
					{
						sPListItem["RecipeDescription"] = updateInfo.Description;
					}
					try
					{
						sPListItem.Update();
					}
					catch (Exception ex2)
					{
						sPReliabilityMonitor.UnexpectedFailure(25745571u, ex2);
						flag = true;
						throw new InvalidOperationException();
					}
				}
				SiteScriptMetadata result = LoadSiteScriptInternal(updateInfo.Id, loadContents: true);
				sPReliabilityMonitor.Success();
				return result;
			}
			sPReliabilityMonitor.UnexpectedFailure(25745600u, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: Library could not be retrieved");
			flag = true;
			throw new InvalidOperationException();
		}
		catch (Exception ex3)
		{
			if (scriptParseFailure)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36738851u), ex3);
			}
			else if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(25745601u, ex3);
			}
			ULS.SendTraceTag(36738880u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.UpdateSiteScript: Unexpected exception thrown: {0}", ex3);
			throw;
		}
	}

	private static string GetSiteScriptFileName(Guid id)
	{
		return id.ToString() + ".txt";
	}

	public void DeleteSiteScript(Guid id)
	{
		ULS.SendTraceTag(36738881u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.DeleteSiteScript invoked");
		DeleteObject(id, ItemType.SiteScript);
	}

	public void DeleteSiteDesign(Guid id)
	{
		ULS.SendTraceTag(36738882u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.DeleteFormula invoked");
		DeleteObject(id, ItemType.SiteDesign);
	}

	private void DeleteObject(Guid id, ItemType itemType)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.DeleteObject", 23613892u, 23613893u, 23613894u);
		if (id == Guid.Empty)
		{
			sPReliabilityMonitor.UnexpectedFailure(23613895u, "WebTemplateExtensions.StorageProvider.DeleteObject: guid is empty");
			throw new ArgumentNullException("id");
		}
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(23613896u, "WebTemplateExtensions.StorageProvider.DeleteObject: SPContext.Current or SPContext.Current.Web is null");
			throw new InvalidOperationException();
		}
		bool flag = false;
		try
		{
			using DisposableObject<SPList> disposableObject = TryGetTable(itemType);
			if (disposableObject.Object == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(23613897u, "WebTemplateExtensions.StorageProvider.DeleteObject: list could not be retrieved");
				flag = true;
				throw new InvalidOperationException();
			}
			SPListItem sPListItem = TryGetItemFromList(disposableObject.Object, id, itemType);
			if (sPListItem == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(23613898u, "WebTemplateExtensions.StorageProvider.DeleteObject: item could not be retrieved");
				flag = true;
				throw new FileNotFoundException();
			}
			sPListItem.Delete();
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(23613899u, ex);
			}
			ULS.SendTraceTag(36738883u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.DeleteObject: Unexpected exception thrown: {0}", ex);
			throw;
		}
	}

	public SiteScriptMetadata[] GetSiteScripts()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.GetSiteScripts", 23123976u, 23123977u, 23123978u);
		bool flag = false;
		try
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				using DisposableObject<SPList> disposableObject = TryGetTable(ItemType.SiteScript);
				if (disposableObject.Object != null)
				{
					SPQuery sPQuery = new SPQuery();
					sPQuery.RowLimit = 5000u;
					SPListItemCollection items = disposableObject.Object.GetItems(sPQuery);
					SiteScriptMetadata[] array = new SiteScriptMetadata[items.Count];
					for (int i = 0; i < items.Count; i++)
					{
						array[i] = GetSiteScriptMetadataFromItem(items[i]);
					}
					sPReliabilityMonitor.Success();
					return array;
				}
				sPReliabilityMonitor.UnexpectedFailure(23123979u, "WebTemplateExtensions.StorageProvider.GetSiteScripts: Library could not be retrieved");
				flag = true;
				throw new InvalidOperationException();
			}
		}
		catch (Exception ex)
		{
			if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(23123980u, ex);
			}
			throw;
		}
	}

	private static SiteScriptMetadata GetSiteScriptMetadataFromItem(SPListItem item)
	{
		string title = item["RecipeTitle"] as string;
		Guid guidFromObject = GetGuidFromObject(item["RecipeGuid"]);
		int intFromObject = GetIntFromObject(item["RecipeVersion"]);
		string description = item["RecipeDescription"] as string;
		return new SiteScriptMetadata(title, intFromObject, description, guidFromObject);
	}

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
		}
		return 0;
	}

	private static bool GetBoolFromObject(object obj)
	{
		if (obj != null && bool.TryParse(obj.ToString(), out var result))
		{
			return result;
		}
		return false;
	}

	private static Guid GetGuidFromObject(object obj)
	{
		Guid result = Guid.Empty;
		if (obj != null && Guid.TryParse(obj.ToString(), out result))
		{
			return result;
		}
		return Guid.Empty;
	}

	public SiteDesignMetadata GetSiteDesignMetadata(Guid id)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.GetSiteDesignMetadata", 23123987u, 23123988u, 23123989u);
		bool flag = false;
		try
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				using DisposableObject<SPList> disposableObject = TryGetTable(ItemType.SiteDesign);
				if (disposableObject.Object == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(23124037u, "StorageProvider.GetSiteDesignMetadata: Failed to load table");
					flag = true;
					throw new InvalidOperationException();
				}
				SPListItem sPListItem = TryGetItemFromList(disposableObject.Object, id, ItemType.SiteDesign);
				if (sPListItem == null)
				{
					sPReliabilityMonitor.ExpectedFailure(23124036u, "StorageProvider.GetSiteDesignMetadata: Failed to retrieve list item");
					flag = true;
					throw new FileNotFoundException();
				}
				SiteDesignMetadata siteDesignMetadataFromItem = GetSiteDesignMetadataFromItem(sPListItem);
				sPReliabilityMonitor.Success();
				return siteDesignMetadataFromItem;
			}
		}
		catch (Exception ex)
		{
			if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(23123991u, ex);
			}
			throw;
		}
	}

	public void GrantSiteDesignRights(Guid id, IEnumerable<string> principalNames, SiteDesignPrincipalRights grantedRights)
	{
		ULS.SendTraceTag(36738884u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.GrantSiteDesignRights invoked");
		GetOrUpdateSiteDesignTargets(id, update: true, revoke: false, principalNames, grantedRights);
	}

	public void RevokeSiteDesignRights(Guid id, IEnumerable<string> principalNames)
	{
		ULS.SendTraceTag(36738885u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.RevokeSiteDesignRights invoked");
		GetOrUpdateSiteDesignTargets(id, update: true, revoke: true, principalNames, SiteDesignPrincipalRights.None);
	}

	public SiteDesignPrincipal[] GetSiteDesignRights(Guid id)
	{
		ULS.SendTraceTag(36738886u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.GetSiteDesignRights invoked");
		return GetOrUpdateSiteDesignTargets(id, update: false, revoke: false, null, SiteDesignPrincipalRights.None);
	}

	private SiteDesignPrincipal[] GetOrUpdateSiteDesignTargets(Guid id, bool update, bool revoke = false, IEnumerable<string> principalNames = null, SiteDesignPrincipalRights grantedRights = SiteDesignPrincipalRights.None)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.UpdateSiteDesignTargets", 25448536u, 25448537u, 25448538u);
		bool flag = false;
		try
		{
			using DisposableObject<SPList> disposableObject = TryGetTable(ItemType.SiteDesign);
			if (disposableObject.Object == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(25448539u, "StorageProvider.UpdateSiteDesignTargets: Failed to load table");
				flag = true;
				throw new InvalidOperationException();
			}
			SPListItem sPListItem = TryGetItemFromList(disposableObject.Object, id, ItemType.SiteDesign);
			if (sPListItem == null)
			{
				sPReliabilityMonitor.ExpectedFailure(25448540u, "StorageProvider.UpdateSiteDesignTargets: Failed to retrieve list item");
				flag = true;
				throw new FileNotFoundException();
			}
			SPAcl<SiteDesignPrincipalRights> sPAcl = DeserializeTargetsAcl(sPListItem["FormulaTargets"] as string);
			if (sPAcl == null)
			{
				sPAcl = new SPAcl<SiteDesignPrincipalRights>();
			}
			if (update)
			{
				if (principalNames != null)
				{
					IEnumerable<SPPrincipalInfo> enumerable;
					try
					{
						enumerable = ResolvePrincipals(principalNames);
					}
					catch (Exception ex)
					{
						sPReliabilityMonitor.ExpectedFailure(25523352u, ex);
						throw;
					}
					foreach (SPPrincipalInfo item in enumerable)
					{
						if (revoke)
						{
							sPAcl.Remove(item.LoginName);
						}
						else
						{
							sPAcl.Add(item.LoginName, item.DisplayName, null, grantedRights, SiteDesignPrincipalRights.None);
						}
					}
					sPListItem["FormulaTargets"] = SerializeTargetsAcl(sPAcl);
					sPListItem.Update();
				}
				sPReliabilityMonitor.Success();
				return null;
			}
			SiteDesignPrincipal[] array = new SiteDesignPrincipal[sPAcl.Count];
			for (int i = 0; i < sPAcl.Count; i++)
			{
				SPAce<SiteDesignPrincipalRights> sPAce = sPAcl[i];
				array[i] = new SiteDesignPrincipal(sPAce.PrincipalName, sPAce.m_DisplayName, sPAce.GrantRightsMask);
			}
			sPReliabilityMonitor.Success();
			return array;
		}
		catch (Exception ex2)
		{
			if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(25448541u, ex2);
			}
			throw;
		}
	}

	private static IEnumerable<SPPrincipalInfo> ResolvePrincipals(IEnumerable<string> principalNames)
	{
		List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
		foreach (string principalName in principalNames)
		{
			SPPrincipalInfo sPPrincipalInfo = ResolvePrincipal(SPContext.Current.Web, principalName);
			if (sPPrincipalInfo == null)
			{
				throw new SPException(SPResource.GetString("CannotFindGroup"));
			}
			list.Add(sPPrincipalInfo);
		}
		return list;
	}

	internal static SPPrincipalInfo ResolvePrincipal(SPWeb web, string identifier)
	{
		SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolvePrincipal(web, identifier, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.All, null, inputIsEmailOnly: false);
		if (sPPrincipalInfo == null)
		{
			sPPrincipalInfo = SPUtility.ResolvePrincipal(web, identifier, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.All, null, inputIsEmailOnly: true);
		}
		return sPPrincipalInfo;
	}

	private static SPAcl<SiteDesignPrincipalRights> DeserializeTargetsAcl(string serializedAcl)
	{
		SPAcl<SiteDesignPrincipalRights> result = null;
		if (!string.IsNullOrEmpty(serializedAcl))
		{
			try
			{
				result = new SPAcl<SiteDesignPrincipalRights>(serializedAcl);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36738887u, GetULSCat(), ULSTraceLevel.Unexpected, "WebTemplateExtensions.StorageProvider.DeserializeTargetsAcl threw {0}", ex.ToString());
			}
		}
		return result;
	}

	private static string SerializeTargetsAcl(SPAcl<SiteDesignPrincipalRights> acl)
	{
		string result = null;
		if (acl != null && acl.Count > 0)
		{
			result = acl.Serialize();
		}
		return result;
	}

	private static bool UserHasSiteDesignRights(string serializedAcl, SiteDesignPrincipalRights expectedRights)
	{
		SPAcl<SiteDesignPrincipalRights> sPAcl = DeserializeTargetsAcl(serializedAcl);
		if (sPAcl != null && sPAcl.Count != 0)
		{
			return sPAcl.DoesUserHavePermissions(expectedRights);
		}
		return true;
	}

	public SiteDesignMetadata GetDefaultSiteDesign(SPWeb web)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.GetDefaultSiteDesign", 24446946u, 24446947u, 24446976u))
		{
			try
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					using DisposableObject<SPList> disposableObject = TryGetTable(ItemType.SiteDesign);
					if (disposableObject.Object == null)
					{
						sPReliabilityMonitor.UnexpectedFailure(24446977u, "StorageProvider.GetDefaultSiteDesign: Failed to load list");
						return null;
					}
					string text = web.WebTemplateId.ToString();
					SPQuery sPQuery = new SPQuery();
					sPQuery.Query = "\r\n        <Where>\r\n            <Eq>\r\n                <FieldRef Name='FormulaIsDefault' />\r\n                <Value Type='Boolean'>1</Value>\r\n            </Eq>\r\n        </Where>\r\n        ";
					SPListItemCollection items = disposableObject.Object.GetItems(sPQuery);
					for (int i = 0; i < items.Count; i++)
					{
						string text2 = (items[i]["FormulaWebTemplate"] as string) ?? string.Empty;
						if (text2 == text)
						{
							SiteDesignMetadata siteDesignMetadataFromItem = GetSiteDesignMetadataFromItem(items[i]);
							sPReliabilityMonitor.Success();
							return siteDesignMetadataFromItem;
						}
					}
					sPReliabilityMonitor.Success();
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(24446978u, ex);
			}
		}
		return null;
	}

	private void SetSiteDesignIsDefault(SPList siteDesignsTable, SPListItem item, Guid itemId, bool isDefault, string webTemplate, out SPListItem previousDefault)
	{
		previousDefault = null;
		webTemplate = webTemplate ?? string.Empty;
		if (!isDefault)
		{
			item["FormulaIsDefault"] = false;
			return;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "\r\n        <Where>\r\n            <Eq>\r\n                <FieldRef Name='FormulaIsDefault' />\r\n                <Value Type='Boolean'>1</Value>\r\n            </Eq>\r\n        </Where>\r\n        ";
		SPListItemCollection items = siteDesignsTable.GetItems(sPQuery);
		foreach (SPListItem item2 in items)
		{
			string text = (item2["FormulaWebTemplate"] as string) ?? string.Empty;
			if (text == webTemplate && GetGuidFromObject(item2["FormulaGuid"]) != itemId)
			{
				item2["FormulaIsDefault"] = false;
				previousDefault = item2;
				item2.Update();
			}
		}
		item["FormulaIsDefault"] = true;
	}

	public SiteDesignMetadata CreateSiteDesign(SiteDesignCreationInfo info)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.CreateSiteDesign", 23123992u, 23123993u, 23123994u))
		{
			if (info == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(23123995u, "WebTemplateExtensions.StorageProvider.CreateSiteDesign: Info is null");
				throw new ArgumentNullException("info");
			}
			if (string.IsNullOrEmpty(info.Title))
			{
				sPReliabilityMonitor.UnexpectedFailure(23123996u, "WebTemplateExtensions.StorageProvider.CreateSiteDesign: Info.Title is missing");
				throw new ArgumentNullException("info.Title");
			}
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(23123997u, "WebTemplateExtensions.StorageProvider.CreateSiteDesign: SPContext.Current or SPContext.Current.Web is null");
				throw new InvalidOperationException();
			}
			SPListItem previousDefault = null;
			bool flag = false;
			try
			{
				using DisposableObject<SPList> disposableObject = TryGetTable(ItemType.SiteDesign);
				if (disposableObject.Object != null)
				{
					if (disposableObject.Object.ItemCount >= 100)
					{
						flag = true;
						sPReliabilityMonitor.ExpectedFailure(25248197u, "WebTemplateExtensions.StorageProvider.CreateSiteDesign: Exceeded site design limit");
						throw new ArgumentOutOfRangeException();
					}
					Guid guid = Guid.NewGuid();
					SPListItem sPListItem = disposableObject.Object.Items.Add();
					sPListItem["Title"] = info.Title;
					sPListItem["FormulaGuid"] = guid;
					sPListItem["FormulaWebTemplate"] = info.WebTemplate;
					sPListItem["FormulaDescription"] = info.Description;
					sPListItem["FormulaRecipeGuids"] = SerializeGuidArray(info.SiteScriptIds);
					sPListItem["FormulaPreviewImage"] = info.PreviewImageUrl;
					sPListItem["FormulaPictureAltText"] = info.PreviewImageAltText;
					sPListItem["FormulaVersion"] = 1;
					try
					{
						SetSiteDesignIsDefault(disposableObject.Object, sPListItem, guid, info.IsDefault, info.WebTemplate, out previousDefault);
						sPListItem.Update();
					}
					catch (Exception)
					{
						if (previousDefault != null)
						{
							try
							{
								previousDefault["FormulaIsDefault"] = true;
								previousDefault.Update();
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(36738888u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.CreateSiteDesign failed restore Default to item: {0}", ex2.ToString());
							}
						}
						throw;
					}
					sPReliabilityMonitor.Success();
					SiteDesignMetadata siteDesignMetadata = new SiteDesignMetadata();
					siteDesignMetadata.Title = info.Title;
					siteDesignMetadata.Id = guid;
					siteDesignMetadata.WebTemplate = info.WebTemplate;
					siteDesignMetadata.Description = info.Description;
					siteDesignMetadata.SiteScriptIds = info.SiteScriptIds;
					siteDesignMetadata.PreviewImageUrl = info.PreviewImageUrl;
					siteDesignMetadata.PreviewImageAltText = info.PreviewImageAltText;
					siteDesignMetadata.Version = 1;
					siteDesignMetadata.IsDefault = info.IsDefault;
					return siteDesignMetadata;
				}
				sPReliabilityMonitor.UnexpectedFailure(23123998u, "WebTemplateExtensions.StorageProvider.CreateSiteDesign: table could not be retrieved");
			}
			catch (Exception ex3)
			{
				if (!flag)
				{
					sPReliabilityMonitor.UnexpectedFailure(23123999u, ex3);
				}
				throw;
			}
		}
		throw new InvalidOperationException();
	}

	public SiteDesignMetadata UpdateSiteDesign(SiteDesignMetadata updateInfo)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.UpdateSiteDesign", 25745603u, 25745604u, 25745605u))
		{
			if (updateInfo == null)
			{
				sPReliabilityMonitor.ExpectedFailure(25745606u, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign: updateInfo is null");
				throw new ArgumentNullException("updateInfo");
			}
			if (updateInfo.Title == string.Empty)
			{
				sPReliabilityMonitor.ExpectedFailure(25745607u, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign: updateInfo.Title is empty");
				throw new ArgumentException("updateInfo.Title");
			}
			if (updateInfo.WebTemplate == string.Empty)
			{
				sPReliabilityMonitor.ExpectedFailure(25745608u, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign: updateInfo.WebTemplate is empty");
				throw new ArgumentException("updateInfo.WebTemplate");
			}
			if (updateInfo.Id == Guid.Empty)
			{
				sPReliabilityMonitor.ExpectedFailure(25745609u, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign: updateInfo.Id is empty");
				throw new ArgumentException("updateInfo.Id");
			}
			SPListItem previousDefault = null;
			bool flag = false;
			try
			{
				using DisposableObject<SPList> disposableObject = TryGetTable(ItemType.SiteDesign);
				if (disposableObject.Object != null)
				{
					SPListItem sPListItem = TryGetItemFromList(disposableObject.Object, updateInfo.Id, ItemType.SiteDesign);
					if (sPListItem == null)
					{
						sPReliabilityMonitor.ExpectedFailure(25745610u, "StorageProvider.UpdateSiteDesign: Failed to retrieve list item");
						flag = true;
						throw new FileNotFoundException();
					}
					if (updateInfo.Title != null)
					{
						sPListItem["Title"] = updateInfo.Title;
					}
					if (updateInfo.WebTemplate != null)
					{
						sPListItem["FormulaWebTemplate"] = updateInfo.WebTemplate;
					}
					if (updateInfo.Description != null)
					{
						sPListItem["FormulaDescription"] = updateInfo.Description;
					}
					if (updateInfo.SiteScriptIds != null)
					{
						sPListItem["FormulaRecipeGuids"] = SerializeGuidArray(updateInfo.SiteScriptIds);
					}
					if (updateInfo.PreviewImageUrl != null)
					{
						sPListItem["FormulaPreviewImage"] = updateInfo.PreviewImageUrl;
					}
					if (updateInfo.PreviewImageAltText != null)
					{
						sPListItem["FormulaPictureAltText"] = updateInfo.PreviewImageAltText;
					}
					if (updateInfo.Version > 0)
					{
						sPListItem["FormulaVersion"] = updateInfo.Version;
					}
					try
					{
						SetSiteDesignIsDefault(disposableObject.Object, sPListItem, updateInfo.Id, updateInfo.IsDefault, sPListItem["FormulaWebTemplate"] as string, out previousDefault);
						sPListItem.Update();
					}
					catch (Exception)
					{
						if (previousDefault != null)
						{
							try
							{
								previousDefault["FormulaIsDefault"] = true;
								previousDefault.Update();
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(36738889u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign failed restore Default to item: {0}", ex2.ToString());
							}
						}
						throw;
					}
					SPListItem sPListItem2 = TryGetItemFromList(disposableObject.Object, updateInfo.Id, ItemType.SiteDesign);
					if (sPListItem2 == null)
					{
						sPReliabilityMonitor.ExpectedFailure(25745612u, "StorageProvider.UpdateSiteDesign: Failed to retrieve list item after update");
						flag = true;
						throw new FileNotFoundException();
					}
					SiteDesignMetadata siteDesignMetadataFromItem = GetSiteDesignMetadataFromItem(sPListItem2);
					sPReliabilityMonitor.Success();
					return siteDesignMetadataFromItem;
				}
				sPReliabilityMonitor.UnexpectedFailure(25745613u, "WebTemplateExtensions.StorageProvider.UpdateSiteDesign: table could not be retrieved");
			}
			catch (Exception ex3)
			{
				if (!flag)
				{
					sPReliabilityMonitor.UnexpectedFailure(25745614u, ex3);
				}
				throw;
			}
		}
		throw new InvalidOperationException();
	}

	private static string SerializeGuidArray(Guid[] guids)
	{
		if (guids != null && guids.Length != 0)
		{
			return string.Join('#'.ToString(), guids);
		}
		return null;
	}

	public SiteDesignMetadata[] GetSiteDesigns()
	{
		ULS.SendTraceTag(36738890u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.GetSiteDesigns invoked");
		return GetSiteDesignsInternal(filter: false);
	}

	public SiteDesignMetadata[] GetFilteredSiteDesigns()
	{
		ULS.SendTraceTag(36738891u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.GetFilteredSiteDesigns invoked");
		return GetSiteDesignsInternal(filter: true);
	}

	public SiteDesignMetadata[] GetSiteDesignsInternal(bool filter)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.GetSiteDesignsInternal", 23124000u, 23124001u, 23124002u))
		{
			try
			{
				using DisposableObject<SPList> disposableObject = TryGetTable(ItemType.SiteDesign);
				if (disposableObject.Object != null)
				{
					SPQuery sPQuery = new SPQuery();
					sPQuery.RowLimit = 5000u;
					SPListItemCollection items = disposableObject.Object.GetItems(sPQuery);
					List<SiteDesignMetadata> list = new List<SiteDesignMetadata>(items.Count);
					if (filter)
					{
						bool flag = false;
						bool flag2 = false;
						for (int i = 0; i < items.Count; i++)
						{
							string text = items[i]["FormulaTargets"] as string;
							if (!string.IsNullOrEmpty(text))
							{
								if (!flag2)
								{
									flag = SPHubSite.IsCurrentUserAdministrator();
									flag2 = true;
								}
								if (!flag && !UserHasSiteDesignRights(text, SiteDesignPrincipalRights.View))
								{
									continue;
								}
							}
							list.Add(GetSiteDesignMetadataFromItem(items[i]));
						}
					}
					else
					{
						for (int j = 0; j < items.Count; j++)
						{
							list.Add(GetSiteDesignMetadataFromItem(items[j]));
						}
					}
					sPReliabilityMonitor.Success();
					return list.ToArray();
				}
				sPReliabilityMonitor.UnexpectedFailure(23124003u, "WebTemplateExtensions.StorageProvider.GetSiteDesignsInternal: table could not be retrieved");
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(23124032u, ex);
				throw;
			}
		}
		throw new InvalidOperationException();
	}

	private DisposableObject<SPList> TryGetTable(ItemType itemType)
	{
		IDisposable disposable = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.TryGetTable", 23124039u, 23124040u, 23124041u);
		try
		{
			string text = ((itemType != ItemType.SiteScript) ? "FormulasTable" : (text = "RecipesTable"));
			ULS.SendTraceTag(36738892u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.TryGetTable attempt to retrieve table {0}", text);
			SPWeb sPWeb = null;
			if (!SPGlobal.IsSPO)
			{
				sPReliabilityMonitor.UnexpectedFailure(0u, "StorageProvider.TryGetTable: Attempted use from non-SPO");
				return new DisposableObject<SPList>(null, null);
			}
			SPTenantStore sPTenantStore = null;
			sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(SiteSubscriptionId, useTenantStoreCache: false);
			disposable = sPTenantStore;
			if (sPTenantStore == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(23124046u, "StorageProvider.TryGetTable: Failed to load Tenant Store");
				return new DisposableObject<SPList>(null, disposable);
			}
			sPWeb = sPTenantStore.FundamentalWeb;
			if (sPWeb == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(23124045u, "StorageProvider.TryGetTable: Failed to retrieve Fundamental Web");
				return new DisposableObject<SPList>(null, disposable);
			}
			if (EnsureSiteFeatureActivated(sPWeb.Site, RECIPES_FEATURE_GUID))
			{
				SPList sPList = sPWeb.Lists.TryGetList(text);
				if (sPList != null)
				{
					sPReliabilityMonitor.Success();
					return new DisposableObject<SPList>(sPList, disposable);
				}
				sPReliabilityMonitor.UnexpectedFailure(23124043u, "StorageProvider.TryGetTable: Failed to retrieve table");
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(23124044u, "StorageProvider.TryGetTable: Failed to activate Recipes feature");
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(23124047u, ex);
		}
		return new DisposableObject<SPList>(null, disposable);
	}

	private static SiteDesignMetadata GetSiteDesignMetadataFromItem(SPListItem item)
	{
		SiteDesignMetadata siteDesignMetadata = new SiteDesignMetadata();
		siteDesignMetadata.Title = item.Title;
		siteDesignMetadata.Id = GetGuidFromObject(item["FormulaGuid"]);
		siteDesignMetadata.WebTemplate = item["FormulaWebTemplate"] as string;
		siteDesignMetadata.Description = item["FormulaDescription"] as string;
		siteDesignMetadata.SiteScriptIds = DeserializeGuidArray(item["FormulaRecipeGuids"] as string);
		siteDesignMetadata.PreviewImageUrl = item["FormulaPreviewImage"] as string;
		siteDesignMetadata.PreviewImageAltText = item["FormulaPictureAltText"] as string;
		siteDesignMetadata.Version = GetIntFromObject(item["FormulaVersion"]);
		siteDesignMetadata.IsDefault = GetBoolFromObject(item["FormulaIsDefault"]);
		return siteDesignMetadata;
	}

	private static Guid[] DeserializeGuidArray(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		string[] array = str.Split('#');
		List<Guid> list = new List<Guid>();
		Guid result = Guid.Empty;
		string[] array2 = array;
		foreach (string input in array2)
		{
			if (Guid.TryParse(input, out result) && result != Guid.Empty)
			{
				list.Add(result);
			}
		}
		return list.ToArray();
	}

	private static SPListItem TryGetItemFromList(SPList list, Guid itemGuid, ItemType itemType)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.TryGetItemFromList", 23124048u, 23124049u, 23124050u);
		try
		{
			string text = ((itemType == ItemType.SiteScript) ? "RecipeGuid" : "FormulaGuid");
			ULS.SendTraceTag(36738893u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.TryGetItemFromList attempt to retrieve with {0}={1}", text, itemGuid);
			SPListItemCollection items = list.GetItems(new SPQuery
			{
				Query = string.Format(CultureInfo.InvariantCulture, "\r\n            <Where>\r\n                <Eq>\r\n                    <FieldRef Name='{0}' />\r\n                    <Value Type='Guid'>{1}</Value>\r\n                </Eq>\r\n            </Where>\r\n            ", new object[2] { text, itemGuid })
			});
			if (items.Count > 0)
			{
				SPListItem result = items[0];
				if (items.Count > 1)
				{
					sPReliabilityMonitor.UnexpectedFailure(23124052u, string.Format(CultureInfo.InvariantCulture, "TryGetItemFromList: Too many items returned in query. Count: {0}, itemGuid: {1}", new object[2] { items.Count, itemGuid }));
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
				return result;
			}
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36738894u), "TryGetItemFromList: Item not found");
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(23124053u, ex);
		}
		return null;
	}

	private static ULSCat GetULSCat()
	{
		return ULSCat.msoulscat_WSS_General;
	}

	private static CultureInfo GetUICulture()
	{
		if (SPContext.Current == null)
		{
			return CultureInfo.InvariantCulture;
		}
		return SPContext.Current.Web.UICulture;
	}

	private static void EnsureSiteScriptContent(string content, out bool scriptParseFailure)
	{
		scriptParseFailure = true;
		CultureInfo uICulture = GetUICulture();
		if (content.Length > 30000)
		{
			throw new SPException(SPUtility.GetLocalizedString("$Resources:core,WebTemplateExtensionsFeature_Script_TooLong;", "core", (uint)uICulture.LCID));
		}
		ActionHandlerParameters actionHandlerParameters = new ActionHandlerParameters(null, uICulture, ActionTrigger.Default);
		SiteScript siteScript = SiteScriptManager.ConstructSiteScript(content, null, ActionRegistry.GetDefaultActionRegistry(actionHandlerParameters), bThrow: true);
		if (siteScript.actions.Count == 0)
		{
			throw new SPException(SPUtility.GetLocalizedString("$Resources:core,WebTemplateExtensionsFeature_Script_NoActions;", "core", (uint)uICulture.LCID));
		}
		if (siteScript.actions.Count > 30)
		{
			throw new SPException(SPUtility.GetLocalizedString("$Resources:core,WebTemplateExtensionsFeature_Script_TooManyActions;", "core", (uint)uICulture.LCID));
		}
		scriptParseFailure = false;
	}

	private static bool EnsureSiteFeatureActivated(SPSite spSite, Guid featureId)
	{
		SPFeature sPFeature = spSite.Features[featureId];
		if (sPFeature != null)
		{
			ULS.SendTraceTag(36738895u, GetULSCat(), ULSTraceLevel.Medium, "SPUtility.EnsureSiteFeatureActivated: Feature '{0}' is already enabled on SPSite '{1}. No action is taken here.", featureId.ToString("D"), spSite.Url);
			return true;
		}
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebTemplateExtensions.StorageProvider.EnsureSiteFeatureActivated", 23124055u, 23124056u, 23124057u))
		{
			bool allowUnsafeUpdates = spSite.RootWeb.AllowUnsafeUpdates;
			try
			{
				ULS.SendTraceTag(36738896u, GetULSCat(), ULSTraceLevel.Medium, "WebTemplateExtensions.StorageProvider.EnsureSiteFeatureActivated: Feature '{0}' is not enabled on SPSite '{1}. Enable it now.", featureId.ToString("D"), spSite.Url);
				spSite.RootWeb.AllowUnsafeUpdates = true;
				spSite.Features.Add(featureId);
				sPReliabilityMonitor.Success();
				return true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36738897u, GetULSCat(), ULSTraceLevel.Unexpected, "WebTemplateExtensions.StorageProvider.EnsureSiteFeatureActivatedd: Failed to enable feature {0} on SPSite {1}. Ex: {2}", featureId.ToString("D"), spSite.Url, ex);
				sPReliabilityMonitor.UnexpectedFailure(23124060u, ex);
			}
			finally
			{
				spSite.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
		return false;
	}
}
