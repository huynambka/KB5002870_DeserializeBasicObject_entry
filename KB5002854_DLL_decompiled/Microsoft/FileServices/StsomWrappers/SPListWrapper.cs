using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPListWrapper : ISPListWrapper, ISPFieldWrapperSource
{
	private readonly SPList m_spList;

	private Hashtable m_cachedProperties;

	private static readonly Guid DoNotUseIsSystemKillSwitch = Guid.Parse("4cb5f4f7-aea3-47f8-b8e2-18e85d5973d7");

	public SPListTemplateType BaseTemplate => m_spList.BaseTemplate;

	public SPBaseType BaseType => m_spList.BaseType;

	public IEnumerable<string> ContentTypeOrder
	{
		get
		{
			IList<SPContentTypeId> list = m_spList.RootFolder.UniqueContentTypeOrder_Client;
			if (list == null)
			{
				list = m_spList.RootFolder.ContentTypeOrder_Client;
			}
			return list.Select((SPContentTypeId x) => ((SPContentTypeId)(ref x)).StringValue);
		}
		set
		{
			IList<SPContentTypeId> uniqueContentTypeOrder_Client = null;
			if (value != null)
			{
				uniqueContentTypeOrder_Client = value.Select((Func<string, SPContentTypeId>)((string x) => new SPContentTypeId(x))).ToList();
			}
			m_spList.RootFolder.UniqueContentTypeOrder_Client = uniqueContentTypeOrder_Client;
		}
	}

	public IEnumerable<ISPContentTypeWrapper> ContentTypes => from x in ((IEnumerable)m_spList.ContentTypes).OfType<SPContentType>()
		select new SPContentTypeWrapper(x);

	public bool ContentTypesEnabled
	{
		get
		{
			return m_spList.ContentTypesEnabled;
		}
		set
		{
			m_spList.ContentTypesEnabled = value;
		}
	}

	public DateTime Created => DateTime.SpecifyKind(m_spList.Created, DateTimeKind.Utc);

	public ISPUserWrapper Creator
	{
		get
		{
			SPUserWrapper result = null;
			try
			{
				SPUser author = m_spList.Author;
				if (author != null)
				{
					result = SPUserWrapper.Get(author);
				}
			}
			catch (Exception ex)
			{
				SPTracer.Instance.SendTraceTag(22418577u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to resolve list creator to an SPUser (Exception = {0})\r\n{1}", ex.GetType().Name, ex.Message);
			}
			return result;
		}
	}

	public SPChangeToken CurrentChangeToken => m_spList.CurrentChangeToken;

	public string Description
	{
		get
		{
			return m_spList.Description;
		}
		set
		{
			m_spList.Description = value;
		}
	}

	public string ETag => "\"" + m_spList.ID.ToString() + "," + m_spList.Version + "\"";

	public IEnumerable<ISPFieldWrapper> Fields => SPFieldWrapper.GetFields(m_spList.Fields);

	public bool Hidden
	{
		get
		{
			return m_spList.Hidden;
		}
		set
		{
			m_spList.Hidden = value;
		}
	}

	public Guid Id => m_spList.ID;

	public string ImageUrl => m_spList.ImageUrl;

	public bool IsSystemList
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Invalid comparison between Unknown and I4
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			string text = string.Empty;
			string item = string.Empty;
			string text2 = FileServiceHelper.ToLowerCamelCase(((object)BaseTemplate).ToString() ?? string.Empty);
			SPBaseType baseType = BaseType;
			SPFolder rootFolder = m_spList.RootFolder;
			if (rootFolder != null)
			{
				SPResourcePath path = rootFolder.Path;
				if (path != (SPResourcePath)null)
				{
					text = path.DecodedUrl;
					item = FileServiceHelper.GetDecodedLastSegment(text);
				}
			}
			if (!FeatureHelper.Instance.IsKilled(DoNotUseIsSystemKillSwitch, "20180510", "DoNotUseIsSystemKillSwitch"))
			{
				bool flag = m_spList.ExemptFromBlockDownloadOfNonViewableFiles || m_spList.IsCatalogLibrary;
				bool flag2 = text2.EndsWith("Catalog", StringComparison.OrdinalIgnoreCase) || ((int)baseType == 1 && VroomSPConstants.SystemDocumentLibraryWebRelativePaths.Contains(text)) || ((int)baseType == 0 && VroomSPConstants.SystemGenericListNames.Contains(item));
				if (flag2 && !flag)
				{
					SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(36779589u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Flag heuristic did not match name heuristic ({0},{1})", text2, text);
				}
				if (!flag)
				{
					return flag2;
				}
				return true;
			}
			if (m_spList.IsCatalogLibrary != text2.EndsWith("Catalog", StringComparison.OrdinalIgnoreCase))
			{
				SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(36779589u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Mismatch between IsCatalogLibrary ({0}) and BaseTemplate check ({1})", m_spList.IsCatalogLibrary, text2);
			}
			if (!m_spList.IsCatalogLibrary && !m_spList.IsSystemList && !text2.EndsWith("Catalog", StringComparison.OrdinalIgnoreCase) && (!(text2 == "documentLibrary") || !VroomSPConstants.SystemDocumentLibraryWebRelativePaths.Contains(text)))
			{
				if (text2 == "genericList")
				{
					return VroomSPConstants.SystemGenericListNames.Contains(item);
				}
				return false;
			}
			return true;
		}
	}

	public DateTime Modified
	{
		get
		{
			object obj = Properties["vti_timelastmodified"];
			if (obj == null)
			{
				return Created;
			}
			return DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc);
		}
	}

	public ISPUserWrapper Modifier
	{
		get
		{
			string text = null;
			ISPUserWrapper result = null;
			try
			{
				text = (string)Properties["vti_modifiedby"];
				if (text != null)
				{
					result = SPUserWrapper.Get(m_spList.ParentWeb, text);
				}
			}
			catch (Exception ex)
			{
				SPTracer.Instance.SendTraceTag(22381708u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to resolve list modifier '{0}' to an SPUser (Exception = {0})\r\n{1}", text ?? "<null>", ex.GetType().Name, ex.Message);
			}
			return result;
		}
	}

	public string PeekTitle => m_spList.PeekTitle;

	public Hashtable Properties
	{
		get
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected O, but got Unknown
			CodeToRunElevated val = null;
			if (m_cachedProperties == null)
			{
				try
				{
					m_cachedProperties = m_spList.Properties;
				}
				catch (UnauthorizedAccessException)
				{
					if (((SPSecurableObject)m_spList).DoesUserHavePermissions((SPBasePermissions)1))
					{
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								//IL_0015: Unknown result type (might be due to invalid IL or missing references)
								//IL_001b: Expected O, but got Unknown
								//IL_0086: Unknown result type (might be due to invalid IL or missing references)
								//IL_008c: Expected O, but got Unknown
								SPSite val2 = new SPSite(m_spList.ParentWeb.Site.ID);
								try
								{
									SPWeb val3 = val2.OpenWeb(m_spList.ParentWeb.ID);
									try
									{
										SPFolder val4 = null;
										SPFarm local = SPFarmWrapper.Instance.Local;
										val4 = (SPFolder)((!((SPPersistedObject)(object)local != (SPPersistedObject)null) || !local.ServerDebugFlags.Contains(1043)) ? ((object)new SPFolder(val3, m_spList.RootFolderUrl, true, m_spList.RootFolderUniqueId)) : ((object)val3.GetFolder(m_spList.RootFolderUrl)));
										m_cachedProperties = val4.Properties;
									}
									finally
									{
										((IDisposable)val3)?.Dispose();
									}
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
					}
				}
			}
			if (m_cachedProperties == null)
			{
				m_cachedProperties = new Hashtable();
			}
			return m_cachedProperties;
		}
	}

	public SPResourcePath WebRelativePath
	{
		get
		{
			SPResourcePath result = null;
			if (m_spList.RootFolder != null)
			{
				result = m_spList.RootFolder.Path;
			}
			return result;
		}
	}

	public string Title
	{
		get
		{
			return m_spList.Title;
		}
		set
		{
			m_spList.Title = value;
		}
	}

	public string Url
	{
		get
		{
			string text = m_spList.ParentWeb.Site.MakeFullUrl(m_spList.RootFolder.ServerRelativeUrl);
			if (SPUtility.NeedsClientFileRestore(text))
			{
				text = SPUtility.GetOriginalClientFilename(text, false);
			}
			return SPHttpUtility.UrlPathEncode(text, false, true, true);
		}
	}

	public ISPWebWrapper Web => new SPWebWrapper(m_spList.ParentWeb);

	internal SPList WrappedList => m_spList;

	public SPListWrapper(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		m_spList = list;
	}

	public ISPContentTypeWrapper AddContentType(ISPContentTypeWrapper contentType)
	{
		SPContentType wrappedContentType = ((SPContentTypeWrapper)contentType).WrappedContentType;
		SPContentType contentType2 = m_spList.ContentTypes.Add(wrappedContentType);
		return new SPContentTypeWrapper(contentType2);
	}

	public ISPFieldWrapper AddField(ISPFieldWrapper field)
	{
		string internalName = m_spList.Fields.Add(((SPFieldWrapper)field).WrappedField);
		return FinalizeAddField(internalName);
	}

	public ISPFieldWrapper AddField(string name, SPFieldType type, bool isRequired)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		string internalName = m_spList.Fields.Add(name, type, isRequired);
		return FinalizeAddField(internalName);
	}

	public ISPFieldWrapper AddLookupField(string name, Guid lookupListId, bool isRequired)
	{
		string internalName = m_spList.Fields.AddLookup(name, lookupListId, isRequired);
		return FinalizeAddField(internalName);
	}

	public ISPListItemWrapper AddListItem(IEnumerable<KeyValuePair<string, object>> columnValues)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)m_spList.BaseType == 1)
		{
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Files and folders should only be added to a DocumentLibrary via the OneDrive API");
		}
		SPListItem val = m_spList.AddItem();
		foreach (KeyValuePair<string, object> columnValue in columnValues)
		{
			((SPItem)val)[columnValue.Key] = columnValue.Value;
		}
		((SPItem)val).Update();
		return new SPListItemWrapper(val);
	}

	public void Delete()
	{
		m_spList.Delete();
	}

	public ISPContentTypeWrapper GetContentType(string id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = null;
		SPContentTypeId empty = SPContentTypeId.Empty;
		if (id.StartsWith("0x"))
		{
			((SPContentTypeId)(ref empty))._002Ector(id);
		}
		if (empty != SPContentTypeId.Empty)
		{
			val = m_spList.ContentTypes[empty];
		}
		if (val == null)
		{
			val = m_spList.ContentTypes[id];
		}
		if (val == null)
		{
			return null;
		}
		return new SPContentTypeWrapper(val);
	}

	public ISPFieldWrapper GetAvailableField(Guid id)
	{
		SPField fieldById = m_spList.ParentWeb.AvailableFields.GetFieldById(id, false);
		if (fieldById == null)
		{
			return null;
		}
		return SPFieldWrapper.GetField(fieldById);
	}

	public ISPFieldWrapper GetAvailableField(string name)
	{
		SPField fieldByInternalName = m_spList.ParentWeb.AvailableFields.GetFieldByInternalName(name, false);
		if (fieldByInternalName == null)
		{
			return null;
		}
		return SPFieldWrapper.GetField(fieldByInternalName);
	}

	public ISPFieldWrapper GetField(Guid id)
	{
		SPField fieldById = m_spList.Fields.GetFieldById(id, false);
		if (fieldById == null)
		{
			return null;
		}
		return SPFieldWrapper.GetField(fieldById);
	}

	public ISPFieldWrapper GetField(string name)
	{
		SPField fieldByInternalName = m_spList.Fields.GetFieldByInternalName(name, false);
		if (fieldByInternalName == null)
		{
			return null;
		}
		return SPFieldWrapper.GetField(fieldByInternalName);
	}

	public ISPListItemWrapper GetListItem(Guid id)
	{
		SPListItem val = null;
		try
		{
			if (id == m_spList.RootFolderUniqueId)
			{
				return new RootFolderListItemWrapper(m_spList.RootFolder);
			}
			SPQuery val2 = CamlQueryBuilder.BuildCamlQueryForListItem(id);
			SPListItemCollection items = m_spList.GetItems(val2);
			if (((SPBaseCollection)items).Count > 0)
			{
				val = items[0];
			}
		}
		catch (ArgumentException)
		{
		}
		if (val == null)
		{
			return null;
		}
		return new SPListItemWrapper(val);
	}

	public ISPListItemWrapper GetListItem(int id)
	{
		SPListItem val = null;
		try
		{
			SPQuery val2 = CamlQueryBuilder.BuildCamlQueryForListItem(id);
			SPListItemCollection items = m_spList.GetItems(val2);
			if (((SPBaseCollection)items).Count > 0)
			{
				val = items[0];
			}
		}
		catch (ArgumentException)
		{
		}
		if (val == null)
		{
			return null;
		}
		return new SPListItemWrapper(val);
	}

	public PagedResult<ISPListItemWrapper> GetListItems(RESTfulQuery restfulQuery)
	{
		if (restfulQuery == null)
		{
			throw new ArgumentNullException("restfulQuery");
		}
		CamlQueryBuilderForListItems camlQueryBuilderForListItems = new CamlQueryBuilderForListItems(m_spList, restfulQuery);
		SPQuery camlQuery = camlQueryBuilderForListItems.CamlQuery;
		SPListItemCollection items = m_spList.GetItems(camlQuery);
		string pagingInfo = null;
		if (items.ListItemCollectionPosition != null && !string.IsNullOrEmpty(items.ListItemCollectionPosition.PagingInfo))
		{
			pagingInfo = (FeatureHelper.Instance.IsKilled(FileServiceConstants.UseCamlQueryBuilderToEncodePagingTokenKillSwitch, "20180116", "UseCamlQueryBuilderToEncodePagingTokenKillSwitch") ? items.ListItemCollectionPosition.PagingInfo : CamlQueryBuilder.EncodePagingToken(items.ListItemCollectionPosition));
		}
		return new PagedResult<ISPListItemWrapper>(from SPListItem listItem in (IEnumerable)items
			select new SPListItemWrapper(listItem), pagingInfo);
	}

	public void Update()
	{
		m_spList.Update();
	}

	private ISPFieldWrapper FinalizeAddField(string internalName)
	{
		SPView defaultView = m_spList.DefaultView;
		defaultView.ViewFields.Add(internalName);
		defaultView.Update();
		SPField fieldByInternalName = m_spList.Fields.GetFieldByInternalName(internalName);
		return SPFieldWrapper.GetField(fieldByInternalName);
	}
}
