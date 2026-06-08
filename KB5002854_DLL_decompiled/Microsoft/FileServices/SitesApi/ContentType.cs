using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.Facets;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "contentType", RequiredRight = ResourceRight.None, ServerTypeId = "6a109c6f-d421-4ea5-a868-d343ac94e4dd", ClientLibraryTargets = ClientLibraryTargets.RESTful, DeleteMethodClientName = "Delete", EntityKeyPropertyNames = "Id", ObjectUrlPathPropertyName = "UrlPath", PatchUpdateMethodClientName = "Update")]
internal class ContentType
{
	private bool? m_hidden;

	private bool? m_readOnly;

	private bool? m_sealed;

	[ClientCallableProperty(Name = "columnLinks", RequiredRight = ResourceRight.None)]
	public ColumnLinkEntitySet ColumnLinks => new ColumnLinkEntitySet(this);

	[ClientCallableProperty(Name = "description", RequiredRight = ResourceRight.None)]
	public string Description { get; set; }

	[ClientCallableProperty(Name = "group", RequiredRight = ResourceRight.None)]
	public string Group { get; set; }

	[ClientCallableProperty(Name = "hidden", RequiredRight = ResourceRight.None)]
	public bool Hidden
	{
		get
		{
			return m_hidden == true;
		}
		set
		{
			m_hidden = value;
		}
	}

	[ClientCallableProperty(Name = "id", RequiredRight = ResourceRight.None)]
	public string Id { get; set; }

	[ClientCallableProperty(Name = "inheritedFrom", RequiredRight = ResourceRight.None, SetProperty = false)]
	public ItemReference InheritedFrom { get; private set; }

	[ClientCallableProperty(Name = "name", RequiredRight = ResourceRight.None)]
	public string Name { get; set; }

	[ClientCallableProperty(Name = "order", RequiredRight = ResourceRight.None)]
	public ContentTypeOrderFacet Order { get; set; }

	[ClientCallableProperty(Name = "parentId", RequiredRight = ResourceRight.None)]
	public string ParentId { get; set; }

	[ClientCallableProperty(Name = "readOnly", RequiredRight = ResourceRight.None)]
	public bool ReadOnly
	{
		get
		{
			return m_readOnly == true;
		}
		set
		{
			m_readOnly = value;
		}
	}

	[ClientCallableProperty(Name = "sealed", RequiredRight = ResourceRight.None)]
	public bool Sealed
	{
		get
		{
			return m_sealed == true;
		}
		set
		{
			m_sealed = value;
		}
	}

	public Uri UrlPath { get; private set; }

	internal ISPContentTypeWrapper ContentTypeWrapper { get; private set; }

	internal ISPFieldWrapperSource FieldWrapperSource { get; private set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ContentType()
	{
	}

	public ContentType(IDictionary<string, IClientValue> values)
		: this(new DictionaryAdapter<string, IClientValue, object>(values))
	{
	}

	public ContentType(IDictionary<string, object> values)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		Description = FileServiceHelper.GetValueOrNull<string>(values, "description");
		Group = FileServiceHelper.GetValueOrNull<string>(values, "group");
		m_hidden = FileServiceHelper.GetValueOrNullable<bool>(values, "hidden");
		Id = FileServiceHelper.GetValueOrNull<string>(values, "id");
		Name = FileServiceHelper.GetValueOrNull<string>(values, "name");
		ParentId = FileServiceHelper.GetValueOrNull<string>(values, "parentId");
		m_readOnly = FileServiceHelper.GetValueOrNullable<bool>(values, "readOnly");
		m_sealed = FileServiceHelper.GetValueOrNullable<bool>(values, "sealed");
	}

	public ContentType(Uri parentUrlPath, ISPContentTypeWrapper contentTypeWrapper, ISPFieldWrapperSource fieldWrapperSource)
	{
		if (contentTypeWrapper == null)
		{
			throw new ArgumentNullException("contentTypeWrapper");
		}
		if (fieldWrapperSource == null)
		{
			throw new ArgumentNullException("fieldWrapperSource");
		}
		Description = contentTypeWrapper.Description;
		Group = contentTypeWrapper.Group;
		Hidden = contentTypeWrapper.Hidden;
		Id = contentTypeWrapper.Id;
		Name = contentTypeWrapper.Name;
		ParentId = contentTypeWrapper.Parent.Id;
		ReadOnly = contentTypeWrapper.ReadOnly;
		Sealed = contentTypeWrapper.Sealed;
		ISPWebWrapper inheritedFromWeb = contentTypeWrapper.InheritedFromWeb;
		if (inheritedFromWeb != null)
		{
			ISPSiteWrapper site = inheritedFromWeb.Site;
			InheritedFrom = new ItemReference
			{
				SiteId = Site.GenerateId(site, inheritedFromWeb),
				SharepointIds = new SharepointIdFacet
				{
					SiteId = FileServiceHelper.EnsureConsistentGuidFormat(site.ID),
					WebId = FileServiceHelper.EnsureConsistentGuidFormat(inheritedFromWeb.ID)
				}
			};
		}
		if (fieldWrapperSource is ISPListWrapper { ContentTypeOrder: { } contentTypeOrder })
		{
			int position = 0;
			if (contentTypeOrder.FirstOrDefault(delegate(string x)
			{
				position++;
				return Id.Equals(x, StringComparison.OrdinalIgnoreCase);
			}) != null)
			{
				Order = new ContentTypeOrderFacet
				{
					Default = (position == 1),
					Position = position
				};
			}
		}
		if (parentUrlPath != null)
		{
			UrlPath = new Uri(SPUrlUtility.CombineUrl(new string[3] { parentUrlPath.OriginalString, "contentTypes", Id }), UriKind.Relative);
		}
		ContentTypeWrapper = contentTypeWrapper;
		FieldWrapperSource = fieldWrapperSource;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public void Delete()
	{
		ContentTypeWrapper.Delete();
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ContentType Update(ContentType contentType)
	{
		if (contentType.Order != null)
		{
			if (!(FieldWrapperSource is ISPListWrapper iSPListWrapper))
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Can only specify order for list content types");
			}
			List<string> list = iSPListWrapper.ContentTypeOrder.ToList();
			if (Order != null)
			{
				int num = ((Order != null) ? Order.Position : 0);
				int index = num - 1;
				list.RemoveAt(index);
			}
			if (contentType.Order.PositionSpecified)
			{
				int position = contentType.Order.Position;
				int num2 = position - 1;
				if (num2 < list.Count)
				{
					list.Insert(num2, Id);
				}
				else
				{
					list.Add(Id);
				}
			}
			iSPListWrapper.ContentTypeOrder = list;
			iSPListWrapper.Update();
		}
		if (ApplyUpdates(contentType, ContentTypeWrapper))
		{
			ContentTypeWrapper.Update();
			ContentType contentType2 = new ContentType(null, ContentTypeWrapper, FieldWrapperSource);
			contentType2.UrlPath = UrlPath;
			return contentType2;
		}
		return this;
	}

	internal static bool ApplyUpdates(ContentType contentType, ISPContentTypeWrapper contentTypeWrapper)
	{
		bool result = false;
		if (contentType.Description != null)
		{
			contentTypeWrapper.Description = contentType.Description;
			result = true;
		}
		if (contentType.Group != null)
		{
			contentTypeWrapper.Group = contentType.Group;
			result = true;
		}
		if (contentType.m_hidden.HasValue)
		{
			contentTypeWrapper.Hidden = contentType.Hidden;
			result = true;
		}
		if (contentType.Name != null)
		{
			contentTypeWrapper.Name = contentType.Name;
			result = true;
		}
		if (contentType.m_readOnly.HasValue)
		{
			contentTypeWrapper.ReadOnly = contentType.ReadOnly;
			result = true;
		}
		if (contentType.m_sealed.HasValue)
		{
			contentTypeWrapper.Sealed = contentType.Sealed;
			result = true;
		}
		return result;
	}
}
