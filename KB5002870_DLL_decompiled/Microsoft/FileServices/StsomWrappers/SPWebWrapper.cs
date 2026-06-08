using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPWebWrapper : ISPWebWrapper, IDisposable, ISPFieldWrapperSource
{
	private readonly SPWeb m_web;

	private ISPWebWrapper m_parentWebWrapper;

	private static readonly Guid UseBaseTypeForDocumentLibraryFilterKillSwitch = Guid.Parse("15d4de25-0494-42c3-a077-6b9d2ca3f02d");

	public IEnumerable<ISPContentTypeWrapper> AvailableContentTypes => from x in ((IEnumerable)m_web.AvailableContentTypes).OfType<SPContentType>()
		select new SPContentTypeWrapper(x);

	public DateTime Created => FileServiceHelper.EnsureUtc(m_web.Created);

	public string Description
	{
		get
		{
			return m_web.Description;
		}
		set
		{
			m_web.Description = value;
		}
	}

	public IEnumerable<ISPFieldWrapper> Fields => SPFieldWrapper.GetFields(m_web.Fields);

	public Guid ID => m_web.ID;

	public bool IncludeStorageMetrics
	{
		get
		{
			return m_web.IncludeStorageMetrics;
		}
		set
		{
			m_web.IncludeStorageMetrics = value;
		}
	}

	public IEnumerable<ISPListWrapper> Lists
	{
		get
		{
			List<ISPListWrapper> list = new List<ISPListWrapper>();
			IEnumerator<SPList> typedEnumerator = ((SPBaseCollection)m_web.Lists).GetTypedEnumerator<SPList>();
			while (typedEnumerator.MoveNext())
			{
				SPList current = typedEnumerator.Current;
				try
				{
					_ = (string)current.Properties["vti_modifiedby"];
					list.Add(new SPListWrapper(current));
				}
				catch (UnauthorizedAccessException)
				{
					SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(20015255u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Hit access issue while enumerating trimmed list collection (ListId={0})", current.ID);
				}
			}
			return list;
		}
	}

	public DateTime Modified => FileServiceHelper.EnsureUtc(m_web.LastItemModifiedDate);

	public string Name
	{
		get
		{
			string text = m_web.Name;
			if (string.IsNullOrEmpty(text))
			{
				text = m_web.ServerRelativeUrl;
			}
			int num = text.LastIndexOf('/');
			if (num >= 0)
			{
				text = text.Substring(num + 1);
			}
			return text;
		}
		set
		{
			m_web.Name = value;
		}
	}

	public ISPWebWrapper ParentWeb
	{
		get
		{
			if (m_parentWebWrapper == null)
			{
				m_parentWebWrapper = new SPWebWrapper(m_web.ParentWeb);
				FileServiceHelper.EnqueueForDisposalOnRequestEnd(m_parentWebWrapper, "ParentWeb");
			}
			return m_parentWebWrapper;
		}
	}

	public ISPSiteWrapper Site => new SPSiteWrapper(m_web.Site);

	public int TemplateId => m_web.WebTemplateId;

	public string Title
	{
		get
		{
			return m_web.Title;
		}
		set
		{
			m_web.Title = value;
		}
	}

	public string Url => m_web.Url;

	public IEnumerable<ISPWebWrapper> Webs => (from x in ((IEnumerable<SPWeb>)m_web.GetSubwebsForCurrentUser()).Select(delegate(SPWeb x)
		{
			try
			{
				return new SPWebWrapper(x)
				{
					m_parentWebWrapper = this
				};
			}
			catch (UnauthorizedAccessException)
			{
				SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(20015256u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Hit access issue while enumerating trimmed web collection");
				return (SPWebWrapper)null;
			}
		})
		where x != null
		select x).ToArray();

	public int WebTemplateId => m_web.WebTemplateId;

	internal SPWeb WrappedWeb => m_web;

	public SPWebWrapper(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_web = web;
	}

	public void Dispose()
	{
		m_web.Dispose();
	}

	public ISPContentTypeWrapper AddContentType(ISPContentTypeWrapper parentContentType, string name)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		SPContentType val = null;
		if (parentContentType is SPContentTypeWrapper sPContentTypeWrapper)
		{
			val = sPContentTypeWrapper.WrappedContentType;
		}
		SPContentType contentType = new SPContentType(val, m_web.ContentTypes, name);
		return new SPContentTypeWrapper(contentType);
	}

	public ISPFieldWrapper AddField(ISPFieldWrapper field)
	{
		throw new InvalidOperationException("Do not expect to add an existing field to a web");
	}

	public ISPFieldWrapper AddField(string name, SPFieldType type, bool isRequired)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		string internalName = m_web.Fields.Add(name, type, isRequired);
		return FinalizeAddField(internalName);
	}

	public ISPFieldWrapper AddLookupField(string name, Guid lookupListId, bool isRequired)
	{
		string internalName = m_web.Fields.AddLookup(name, lookupListId, isRequired);
		return FinalizeAddField(internalName);
	}

	public ISPListWrapper AddList(string title, string description, SPListTemplateType templateType)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Guid id = m_web.Lists.Add(title, description, templateType);
		return GetList(id);
	}

	public IEnumerable<ISPListWrapper> GetAllDocumentLibraries()
	{
		try
		{
			if (!FeatureHelper.Instance.IsKilled(UseBaseTypeForDocumentLibraryFilterKillSwitch, "20171107", "UseBaseTypeForDocumentLibraryFilterKillSwitch"))
			{
				return (from x in ((IEnumerable)m_web.GetListsOfType((SPBaseType)1)).OfType<SPDocumentLibrary>()
					select new SPListWrapper((SPList)(object)x)).ToArray();
			}
			return (from x in ((IEnumerable)m_web.GetListsOfTemplate((SPListTemplateType)101)).OfType<SPDocumentLibrary>()
				select new SPListWrapper((SPList)(object)x)).ToArray();
		}
		catch (SPException)
		{
			return Enumerable.Empty<ISPListWrapper>();
		}
	}

	public ISPContentTypeWrapper GetContentType(string id)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = null;
		SPContentTypeCollection[] array = (SPContentTypeCollection[])(object)new SPContentTypeCollection[2] { m_web.ContentTypes, m_web.AvailableContentTypes };
		SPContentTypeId empty = SPContentTypeId.Empty;
		if (id.StartsWith("0x"))
		{
			((SPContentTypeId)(ref empty))._002Ector(id);
		}
		SPContentTypeCollection[] array2 = array;
		foreach (SPContentTypeCollection val2 in array2)
		{
			if (empty != SPContentTypeId.Empty)
			{
				val = val2[empty];
			}
			if (val == null)
			{
				val = val2[id];
			}
			if (val != null)
			{
				break;
			}
		}
		if (val == null)
		{
			return null;
		}
		return new SPContentTypeWrapper(val);
	}

	public ISPListWrapper GetDefaultDocumentLibrary()
	{
		try
		{
			return new SPListWrapper(m_web.DefaultDocumentLibrary());
		}
		catch (SPException)
		{
			return null;
		}
	}

	public ISPFieldWrapper GetAvailableField(Guid id)
	{
		SPField fieldById = m_web.AvailableFields.GetFieldById(id, false);
		if (fieldById == null)
		{
			return null;
		}
		return SPFieldWrapper.GetField(fieldById);
	}

	public ISPFieldWrapper GetAvailableField(string name)
	{
		SPField fieldByInternalName = m_web.AvailableFields.GetFieldByInternalName(name, false);
		if (fieldByInternalName == null)
		{
			return null;
		}
		return SPFieldWrapper.GetField(fieldByInternalName);
	}

	public ISPFieldWrapper GetField(Guid id)
	{
		SPField fieldById = m_web.Fields.GetFieldById(id, false);
		if (fieldById == null)
		{
			return null;
		}
		return SPFieldWrapper.GetField(fieldById);
	}

	public ISPFieldWrapper GetField(string name)
	{
		SPField fieldByInternalName = m_web.Fields.GetFieldByInternalName(name, false);
		if (fieldByInternalName == null)
		{
			return null;
		}
		return SPFieldWrapper.GetField(fieldByInternalName);
	}

	public ISPListWrapper GetList(Guid id)
	{
		SPList val = null;
		try
		{
			val = m_web.Lists.GetList(id, false);
		}
		catch (ArgumentException)
		{
		}
		catch (SPException)
		{
		}
		catch (FileNotFoundException)
		{
		}
		if (val == null)
		{
			return null;
		}
		return new SPListWrapper(val);
	}

	public ISPListWrapper GetList(string url)
	{
		SPList val = m_web.TryGetListByUrl(url);
		if (val == null)
		{
			return null;
		}
		return new SPListWrapper(val);
	}

	public ISPListWrapper GetListByTitle(string title)
	{
		SPList listByName = m_web.Lists.GetListByName(title, false);
		if (listByName == null)
		{
			return null;
		}
		return new SPListWrapper(listByName);
	}

	public ISPListItemWrapper GetListItem(Guid uniqueId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		SPListItem val = null;
		try
		{
			SPFile file = m_web.GetFile(uniqueId);
			if (file != null)
			{
				try
				{
					val = file.Web.GetItem(file.ServerRelativePath, true, false, true, new string[0]);
				}
				catch (SPException)
				{
					if (file.ServerRelativePath != (SPResourcePath)null)
					{
						return new RootFolderListItemWrapper(new SPFolder(m_web, file.ServerRelativePath, true, uniqueId));
					}
					throw;
				}
			}
		}
		catch (ArgumentException)
		{
		}
		catch (SPException)
		{
		}
		catch (FileNotFoundException)
		{
		}
		if (val == null)
		{
			return null;
		}
		return new SPListItemWrapper(val);
	}

	public ISPListItemWrapper GetListItem(string url)
	{
		SPListItem val = m_web.TryGetListItemByUrl(url);
		if (val == null)
		{
			return null;
		}
		return new SPListItemWrapper(val);
	}

	public void CheckPermissions(SPBasePermissions permissionMask)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((SPSecurableObject)m_web).CheckPermissions(permissionMask);
	}

	public void Update()
	{
		m_web.Update();
	}

	private ISPFieldWrapper FinalizeAddField(string internalName)
	{
		SPField fieldByInternalName = m_web.Fields.GetFieldByInternalName(internalName);
		return SPFieldWrapper.GetField(fieldByInternalName);
	}
}
