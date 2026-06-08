using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPFolderHierarchy : IEnumerable<SPListItem>, IEnumerable<SPFolder>, IEnumerable
{
	private SPFolderHierarchy m_hierarchyParent;

	private SPList m_list;

	private bool m_fIncludeDocsets;

	private bool m_fMeetingWorkspace;

	private string m_strViewFields;

	private bool m_fViewFieldsOnly;

	private SPResourcePath m_rpFolderPath;

	private SPResourcePath m_rpFolderWebRelativePath;

	private bool m_recursive;

	private SPFolderHierarchy m_hierarchyRoot;

	private SortedList<string, SPListItem> m_folders;

	private int m_folderStartIndex;

	private int m_folderEndIndex;

	private SPQueryThrottledException m_throttledEx;

	private SPFolderCollection m_foldersThrottledFallback;

	private static readonly string QueryForFolders = "<Where><Eq><FieldRef Name='FSObjType'/><Value Type='Integer'>" + 1.ToString(CultureInfo.InvariantCulture) + "</Value></Eq></Where>" + ContentIterator.ItemEnumerationOrderByID;

	private static readonly Guid ResourcePathKillSwitch = new Guid("27306FA0-9C87-4A67-AE93-D3F92CE3185F");

	public SPList List => m_list;

	[PoundPercentUnsafe(Message = "Use this[SPResourcePath] instead", ID = "5a7f883d-08e3-4bd2-8c39-a5231b816223")]
	public string FolderUrl
	{
		get
		{
			if (!(FolderPath != (SPResourcePath)null))
			{
				return null;
			}
			return FolderPath.DecodedUrl;
		}
	}

	public SPResourcePath FolderPath => m_rpFolderPath;

	internal SPResourcePath FolderWebRelativePath => m_rpFolderWebRelativePath;

	internal bool Recursive => m_recursive;

	public bool IncludeDocsets => m_fIncludeDocsets;

	public SPFolderHierarchy ParentHierarchy => m_hierarchyParent;

	public SPFolderHierarchy RootHierarchy => m_hierarchyRoot;

	public int Count
	{
		get
		{
			ThrowIfRecursiveThrottledMode();
			checked
			{
				if (Recursive || ThrottledMode)
				{
					return EndIndex - StartIndex;
				}
				int num = 0;
				foreach (SPListItem item in (IEnumerable<SPListItem>)this)
				{
					_ = item;
					num++;
				}
				return num;
			}
		}
	}

	[PoundPercentUnsafe(Message = "Use this[SPResourcePath] instead", ID = "471e145e-5d7a-40b4-8881-67adc4c2c9f7")]
	public SPListItem this[string strFolderUrl] => this[SPResourcePath.FromLegacyUrl(strFolderUrl)];

	public SPListItem this[SPResourcePath folderPath]
	{
		get
		{
			if (folderPath == (SPResourcePath)null)
			{
				throw new ArgumentNullException("folderPath");
			}
			if (!TryGetFolderItem(folderPath, out var folderItem))
			{
				throw new DirectoryNotFoundException(folderPath.DecodedUrl);
			}
			return folderItem;
		}
	}

	internal SPListItem this[int iFolder]
	{
		get
		{
			ThrowIfRecursiveThrottledMode();
			if (ThrottledMode)
			{
				return ThrottledFolders[iFolder].Item;
			}
			return Folders[Folders.Keys[iFolder]];
		}
	}

	private SortedList<string, SPListItem> Folders
	{
		get
		{
			ThrowIfThrottledMode();
			return m_folders;
		}
	}

	internal SPFolderCollection ThrottledFolders
	{
		get
		{
			ThrowIfRecursiveThrottledMode();
			if (!ThrottledMode)
			{
				throw new InvalidOperationException();
			}
			return m_foldersThrottledFallback;
		}
	}

	internal int StartIndex
	{
		get
		{
			ThrowIfRecursiveThrottledMode();
			return m_folderStartIndex;
		}
	}

	internal int EndIndex
	{
		get
		{
			ThrowIfRecursiveThrottledMode();
			return m_folderEndIndex;
		}
	}

	public bool ThrottledMode
	{
		get
		{
			EnsureFolderHierarchy();
			return m_throttledEx != null;
		}
	}

	public SPFolderHierarchy(SPList list)
		: this(list, fIncludeDocsets: false)
	{
	}

	public SPFolderHierarchy(SPList list, bool fIncludeDocsets)
		: this(list, fIncludeDocsets, ContentIterator.FolderCoreViewFields, fViewFieldsOnly: true)
	{
	}

	public SPFolderHierarchy(SPList list, string strViewFields, bool fViewFieldsOnly)
		: this(list, fIncludeDocsets: false, strViewFields, fViewFieldsOnly)
	{
	}

	public SPFolderHierarchy(SPList list, bool fIncludeDocsets, string strViewFields, bool fViewFieldsOnly)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		m_list = list;
		m_fIncludeDocsets = fIncludeDocsets;
		m_fMeetingWorkspace = SPMeeting.IsMeetingWorkspaceWeb(list.ParentWeb);
		m_strViewFields = strViewFields;
		m_fViewFieldsOnly = fViewFieldsOnly;
		m_rpFolderPath = List.RootFolder.ServerRelativePath;
		m_rpFolderWebRelativePath = List.RootFolder.Path;
		m_recursive = true;
		m_hierarchyRoot = this;
	}

	private SPFolderHierarchy(SPFolderHierarchy hierarchyParent, SPResourcePath folder, bool recursive)
	{
		if (hierarchyParent == null)
		{
			throw new ArgumentNullException("hierarchyParent");
		}
		m_hierarchyParent = hierarchyParent;
		m_list = ParentHierarchy.List;
		m_rpFolderPath = folder;
		m_recursive = recursive;
		m_hierarchyRoot = ParentHierarchy.RootHierarchy;
	}

	internal void ThrowIfThrottledMode()
	{
		if (ThrottledMode)
		{
			ThrowThrottledException(FolderUrl, (Exception)(object)m_throttledEx);
		}
	}

	internal void ThrowIfRecursiveThrottledMode()
	{
		if (ThrottledMode && Recursive)
		{
			ThrowThrottledException(FolderUrl, (Exception)(object)m_throttledEx);
		}
	}

	internal static void ThrowThrottledException(string folderUrl, Exception exInner)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1651863858u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "Throttling exception enumerating folders for {0}", folderUrl);
		throw new SPQueryThrottledException(StringResourceManager.GetString("Exception_FoldersQueryThrottledException"), exInner);
	}

	[PoundPercentUnsafe(Message = "Use GetSubFolders(SPResourcePath, bool) instead", ID = "75965572-97e2-44ae-8932-93e61f5c3d8e")]
	[SuppressPoundPercentUnsafeRef(new string[] { "588f5763-a7e9-4395-ab64-65bbf04ec56b" })]
	public SPFolderHierarchy GetSubFolders(string strFolderUrl)
	{
		return GetSubFolders(strFolderUrl, recursive: false);
	}

	[PoundPercentUnsafe(Message = "Use GetSubFolders(SPResourcePath, bool) instead", ID = "588f5763-a7e9-4395-ab64-65bbf04ec56b")]
	public SPFolderHierarchy GetSubFolders(string strFolderUrl, bool recursive)
	{
		return GetSubFolders(SPResourcePath.FromLegacyUrl(strFolderUrl), recursive);
	}

	public SPFolderHierarchy GetSubFolders(SPResourcePath folderPath)
	{
		return GetSubFolders(folderPath, recursive: false);
	}

	public SPFolderHierarchy GetSubFolders(SPResourcePath folderPath, bool recursive)
	{
		return new SPFolderHierarchy(this, folderPath, recursive);
	}

	[PoundPercentUnsafe(Message = "Use TryGetFolderItem(SPResourcePath, out SPListItem) instead", ID = "bda44e8c-0a4c-45f9-9e23-713f8c64c8b2")]
	public bool TryGetFolderItem(string strFolderUrl, out SPListItem folderItem)
	{
		return TryGetFolderItem(SPResourcePath.FromLegacyUrl(strFolderUrl), out folderItem);
	}

	public bool TryGetFolderItem(SPResourcePath folderPath, out SPListItem folderItem)
	{
		if (folderPath == (SPResourcePath)null)
		{
			throw new ArgumentNullException("folderPath");
		}
		folderItem = null;
		if (ThrottledMode)
		{
			if (TryGetFolder(folderPath, out var folder))
			{
				folderItem = folder.Item;
			}
		}
		else if (!Folders.TryGetValue(folderPath.DecodedUrl + "/", out folderItem))
		{
			folderItem = null;
		}
		return folderItem != null;
	}

	[PoundPercentUnsafe(Message = "Use TryGetFolder(SPResourcePath, out SPFolder) instead", ID = "99ab9486-5e07-486d-8a4b-0cdf3669256a")]
	public bool TryGetFolder(string strFolderUrl, out SPFolder folder)
	{
		return TryGetFolder(SPResourcePath.FromLegacyUrl(strFolderUrl), out folder);
	}

	public bool TryGetFolder(SPResourcePath folderPath, out SPFolder folder)
	{
		if (folderPath == (SPResourcePath)null)
		{
			throw new ArgumentNullException("folderPath");
		}
		if (ThrottledMode)
		{
			if (Recursive)
			{
				if (!TryGetFolderByPath(List.ParentWeb, folderPath, out folder))
				{
					folder = null;
				}
			}
			else
			{
				try
				{
					if (UseResourcePath())
					{
						folder = ThrottledFolders[folderPath];
					}
					else
					{
						folder = ThrottledFolders[folderPath.DecodedUrl];
					}
				}
				catch
				{
					folder = null;
				}
			}
		}
		else
		{
			folder = null;
			if (TryGetFolderItem(folderPath, out var folderItem))
			{
				folder = folderItem.Folder;
			}
			else if (UseResourcePath() ? RootHierarchy.FolderPath.Equals(folderPath, StringComparison.OrdinalIgnoreCase) : RootHierarchy.FolderUrl.Equals(folderPath.DecodedUrl, StringComparison.OrdinalIgnoreCase))
			{
				folder = RootHierarchy.List.RootFolder;
			}
		}
		return folder != null;
	}

	[PoundPercentUnsafe(Message = "Use TryGetFolderByPath(SPWeb, SPResourcePath, out SPFolder) instead", ID = "47d58d60-f5bb-4f0d-bc43-5911d2e45ae5")]
	public static bool TryGetFolderByUrl(SPWeb web, string folderUrl, out SPFolder folder)
	{
		return TryGetFolderByUrl(web, folderUrl, fCheckIfExists: false, out folder);
	}

	[PoundPercentUnsafe(Message = "Use TryGetFolderByPath(SPWeb, SPResourcePath, bool, out SPFolder) instead", ID = "3dbc863b-c6a9-4fcb-b5ee-8fc431bc8cf8")]
	public static bool TryGetFolderByUrl(SPWeb web, string folderUrl, bool fCheckIfExists, out SPFolder folder)
	{
		return TryGetFolderByPath(web, SPResourcePath.FromLegacyUrl(folderUrl), fCheckIfExists, out folder);
	}

	public static bool TryGetFolderByPath(SPWeb web, SPResourcePath folderPath, out SPFolder folder)
	{
		return TryGetFolderByPath(web, folderPath, fCheckIfExists: false, out folder);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
	public static bool TryGetFolderByPath(SPWeb web, SPResourcePath folderPath, bool fCheckIfExists, out SPFolder folder)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (SPResourcePath.IsNullOrEmpty(folderPath))
		{
			throw new ArgumentNullException("folderPath");
		}
		try
		{
			folder = (UseResourcePath() ? web.GetFolder(folderPath) : web.GetFolder(folderPath.DecodedUrl));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963933050u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "TryGetFolderByUrl: Exception get folder from url {0} {1}", folderPath.DecodedUrl, ex.Message);
			folder = null;
		}
		if (fCheckIfExists && folder != null && !folder.Exists)
		{
			folder = null;
		}
		return folder != null;
	}

	[PoundPercentUnsafe(Message = "Use GetSiteCollectionResourceFolder(SPSite, SPResourcePath, bool) instead", ID = "a734975b-7598-44d6-b521-958b9fc159a9")]
	public static SPFolder GetSiteCollectionResourceFolder(SPSite site, string strFolderName, bool fEnsure)
	{
		return GetSiteCollectionResourceFolder(site, SPResourcePath.FromLegacyUrl(strFolderName), fEnsure);
	}

	public static SPFolder GetSiteCollectionResourceFolder(SPSite site, SPResourcePath folderName, bool fEnsure)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return GetSubFolder(site.RootWeb.RootFolder, folderName, fEnsure);
	}

	[PoundPercentUnsafe(Message = "Use GetSubFodler(SPFolder, SPResourcePath, bool) instead", ID = "d9eb95cd-79ea-4582-bf2f-5bed580ed3b6")]
	public static SPFolder GetSubFolder(SPFolder parentFolder, string strFolderName, bool fEnsure)
	{
		return GetSubFolder(parentFolder, SPResourcePath.FromLegacyUrl(strFolderName), fEnsure);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "d874fd62-9113-478a-8779-38c4cd6387de" })]
	public static SPFolder GetSubFolder(SPFolder parentFolder, SPResourcePath folderName, bool fEnsure)
	{
		if (parentFolder == null)
		{
			throw new ArgumentNullException("parentFolder");
		}
		if (SPResourcePath.IsNullOrEmpty(folderName))
		{
			throw new ArgumentNullException("folderName");
		}
		SPFolder folder = null;
		SPWeb parentWeb = parentFolder.ParentWeb;
		if (!TryGetFolderByPath(parentWeb, SPUrlUtility.CombineUrl(parentFolder.ServerRelativePath, folderName), fCheckIfExists: true, out folder) && fEnsure)
		{
			SecurityUtilities.RunWithAllowUnsafeUpdates(parentWeb, delegate
			{
				if (UseResourcePath())
				{
					folder = parentFolder.SubFolders.Add(folderName, (SPFolderCreationInformation)null);
				}
				else
				{
					folder = parentFolder.SubFolders.Add(folderName.DecodedUrl);
				}
			});
		}
		return folder;
	}

	public static int GetFolderSubFolderCount(SPFolder folder)
	{
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		return (int)folder.Properties["vti_foldersubfolderitemcount"];
	}

	public static bool ListHasFolders(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (list.HasExternalDataSource)
		{
			return false;
		}
		return GetFolderSubFolderCount(list.RootFolder) > 0;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new SPFolderEnumerator(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<SPFolder> IEnumerable<SPFolder>.GetEnumerator()
	{
		return new SPFolderEnumerator(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPListItem> GetEnumerator()
	{
		return new SPFolderEnumerator(this);
	}

	private void GatherFolderItemsFromQuery(ContentIterator ci, string strQuery, bool filterDocumentSets)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = strQuery;
		val.RowLimit = (string.IsNullOrEmpty(m_strViewFields) ? 200u : 2000u);
		val.ViewAttributes = "Scope=\"RecursiveAll\"";
		val.ViewFields = m_strViewFields;
		val.ViewFieldsOnly = m_fViewFieldsOnly;
		if (m_fMeetingWorkspace)
		{
			val.MeetingInstanceId = -2;
		}
		ci.ProcessListItems(List, val, delegate(SPListItemCollection items)
		{
			ci.ProcessItems(items, fIncludeFolderItems: true, delegate(SPListItem item)
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				if (filterDocumentSets)
				{
					SPContentTypeId contentTypeId = item.ContentTypeId;
					if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeIds.DocumentSet))
					{
						return;
					}
				}
				SPContentTypeId contentTypeId2 = item.ContentTypeId;
				if (!((SPContentTypeId)(ref contentTypeId2)).IsChildOf(ContentTypeIds.VideoSet))
				{
					SPContentTypeId contentTypeId3 = item.ContentTypeId;
					if (!((SPContentTypeId)(ref contentTypeId3)).IsChildOf(ContentTypeIds.EduFolder))
					{
						SPResourcePath val2 = SPUrlUtility.CombineUrl(item.Web.ServerRelativePath, item.Path);
						m_folders[val2.DecodedUrl + "/"] = item;
					}
				}
			}, null);
		}, null);
	}

	private void EnsureFolderHierarchy()
	{
		//IL_00ef: Expected O, but got Unknown
		//IL_01f1: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (m_folders != null || m_throttledEx != null)
		{
			return;
		}
		if (m_hierarchyParent == null)
		{
			m_folders = new SortedList<string, SPListItem>(50, StringComparer.OrdinalIgnoreCase);
			ContentIterator ci = new ContentIterator();
			if (!m_fMeetingWorkspace && ContentIterator.ListHasIndexedContentType(List))
			{
				foreach (SPContentType item in (SPBaseCollection)List.ContentTypes)
				{
					SPContentType val = item;
					SPContentTypeId id = val.Id;
					if (!((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.Folder))
					{
						continue;
					}
					if (!m_fIncludeDocsets)
					{
						SPContentTypeId id2 = val.Id;
						if (((SPContentTypeId)(ref id2)).IsChildOf(ContentTypeIds.DocumentSet))
						{
							continue;
						}
					}
					GatherFolderItemsFromQuery(ci, ContentIterator.ItemsOfContentTypeQuery(val.Name), filterDocumentSets: false);
				}
			}
			else
			{
				try
				{
					GatherFolderItemsFromQuery(ci, QueryForFolders, !m_fIncludeDocsets);
				}
				catch (SPQueryThrottledException ex)
				{
					SPQueryThrottledException throttledEx = ex;
					ULS.SendTraceTag(1651863859u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "SPFolderHierarchy.EnsureFolderHierarchy: Throttling exception gathering folders for {0}", FolderUrl);
					m_throttledEx = throttledEx;
				}
			}
			m_folderEndIndex = m_folders.Count;
			return;
		}
		RootHierarchy.EnsureFolderHierarchy();
		m_throttledEx = RootHierarchy.m_throttledEx;
		if (m_throttledEx != null)
		{
			if (!TryGetFolderByPath(List.ParentWeb, FolderPath, out var folder))
			{
				throw new DirectoryNotFoundException(FolderUrl);
			}
			try
			{
				m_foldersThrottledFallback = folder.SubFolders;
				m_rpFolderWebRelativePath = folder.Path;
				m_folderStartIndex = 0;
				m_folderEndIndex = ((SPBaseCollection)m_foldersThrottledFallback).Count;
				ULS.SendTraceTag(1651863860u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "SPFolderHierarchy.EnsureFolderHierarchy: Fetched {0} folders via throttled fallback for folder {1}", m_folderEndIndex, FolderUrl);
				return;
			}
			catch (SPQueryThrottledException ex2)
			{
				SPQueryThrottledException exInner = ex2;
				ThrowThrottledException(FolderUrl, (Exception)(object)exInner);
				return;
			}
		}
		bool flag = (UseResourcePath() ? FolderPath.Equals(RootHierarchy.FolderPath, StringComparison.OrdinalIgnoreCase) : (string.Compare(FolderUrl, RootHierarchy.FolderUrl, StringComparison.OrdinalIgnoreCase) == 0));
		m_folders = RootHierarchy.Folders;
		IList<string> keys = m_folders.Keys;
		int count = keys.Count;
		if (flag)
		{
			m_rpFolderWebRelativePath = RootHierarchy.FolderWebRelativePath;
			m_folderStartIndex = 0;
			m_folderEndIndex = count;
			return;
		}
		string text = FolderUrl + "/";
		int num = m_folders.IndexOfKey(text);
		if (num < 0)
		{
			throw new DirectoryNotFoundException(FolderUrl);
		}
		m_rpFolderWebRelativePath = m_folders[text].Path;
		checked
		{
			m_folderStartIndex = num + 1;
			m_folderEndIndex = m_folderStartIndex;
			while (m_folderEndIndex < count && keys[m_folderEndIndex].StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				m_folderEndIndex++;
			}
		}
	}

	internal static bool IsInsideDocSetOrChildContentType(SPFolder parentFolder, SPList currentList, out bool isInsideVideoSet, out SPFolder docSetRootFolder)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (parentFolder == null)
		{
			throw new ArgumentNullException("parentFolder");
		}
		if (currentList == null)
		{
			throw new ArgumentNullException("currentList");
		}
		SPResourcePath serverRelativePath = currentList.RootFolder.ServerRelativePath;
		SPFolder val = parentFolder;
		bool result = false;
		isInsideVideoSet = false;
		docSetRootFolder = null;
		while (val != null && !SPResourcePath.IsNullOrEmpty(val.ServerRelativePath) && !FolderServerRelativePathEquals(val, serverRelativePath))
		{
			if (val.Item != null)
			{
				SPContentTypeId contentTypeId = val.Item.ContentTypeId;
				if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeIds.DocumentSet))
				{
					docSetRootFolder = val;
					result = true;
					SPContentTypeId contentTypeId2 = val.Item.ContentTypeId;
					isInsideVideoSet = ((SPContentTypeId)(ref contentTypeId2)).IsChildOf(ContentTypeIds.VideoSet);
					break;
				}
			}
			val = val.ParentFolder;
		}
		return result;
	}

	private static bool FolderServerRelativePathEquals(SPFolder folder, SPResourcePath folderPath)
	{
		if (!UseResourcePath())
		{
			return folder.ServerRelativeUrl.Equals(folderPath.DecodedUrl, StringComparison.OrdinalIgnoreCase);
		}
		return folder.ServerRelativePath.Equals(folderPath, StringComparison.OrdinalIgnoreCase);
	}

	private static bool UseResourcePath()
	{
		return !SPKillSwitch.IsActivated(ResourcePathKillSwitch, "10/18/2016", "SPFolderHierarchyResourcePath");
	}
}
