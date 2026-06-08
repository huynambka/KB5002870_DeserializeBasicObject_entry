using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "f24e3676-fda1-4c3f-93a0-57dcefaf1d34", ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful), CollectionChildItemType = typeof(EntityLink), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/EntityLinks")]
public abstract class EntityLinksCollection : PJClientCallable, IEnumerable<EntityLink>, IEnumerable
{
	internal const string UrlSegment = "EntityLinks";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/EntityLinks";

	private Lazy<EntityLinksDataSet> _entityLinkData;

	private Lazy<IDictionary<Guid, EntityLink>> _entityLinks;

	private Uri _urlPath;

	protected IEntityLinkable Parent { get; set; }

	internal Uri UrlPath
	{
		get
		{
			if (_urlPath == null)
			{
				_urlPath = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { Parent.UrlPath, "EntityLinks" }), UriKind.Relative);
			}
			return _urlPath;
		}
	}

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(Parent.GetType(), Parent.ObjectId);

	protected EntityLinksCollection(IEntityLinkable parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		Parent = parent;
		_entityLinkData = new Lazy<EntityLinksDataSet>(() => RetrieveEntityLinkData());
		_entityLinks = new Lazy<IDictionary<Guid, EntityLink>>(() => (from row in _entityLinkData.Value.EntityLinks.OfType<EntityLinksDataSet.EntityLinksRow>()
			select MakeEntityLink(row)).ToDictionary((EntityLink entLink) => entLink.ClientId));
	}

	[ClientCallableMethod]
	public void Update()
	{
		if (_entityLinkData.IsValueCreated)
		{
			Update(_entityLinkData.Value);
		}
	}

	[ClientCallableMethod]
	public EntityLink Add(EntityLinkCreationInformation parameters)
	{
		EntityLinksDataSet.EntityLinksRow entityLinksRow = _entityLinkData.Value.EntityLinks.NewEntityLinksRow();
		entityLinksRow.ENTITY_LINK_UID = ((parameters.Id == default(Guid)) ? PSUtility.NewSequentialUid() : parameters.Id);
		entityLinksRow.ENTITY_UID = Parent.Id;
		entityLinksRow.PROPERTY_TYPE = (short)parameters.EntityLinkType;
		if (parameters.Url == null)
		{
			throw new PJClientCallableException(PSErrorID.GeneralParameterCannotBeNull);
		}
		if (parameters.Label != null)
		{
			entityLinksRow.ENTITY_LINK_LABEL = parameters.Label;
		}
		entityLinksRow.PROPERTY_VALUE = parameters.Url;
		_entityLinkData.Value.EntityLinks.AddEntityLinksRow(entityLinksRow);
		EntityLink entityLink = MakeEntityLink(entityLinksRow);
		if (_entityLinks.IsValueCreated)
		{
			_entityLinks.Value.Add(entityLink.ClientId, entityLink);
		}
		if (RESTfulOperationContext.Current != null)
		{
			Update();
		}
		return entityLink;
	}

	internal bool Remove(EntityLink link)
	{
		EntityLinksDataSet.EntityLinksRow entityLinksRow = _entityLinkData.Value.EntityLinks.FindByENTITY_LINK_UID(link.Id);
		if (entityLinksRow != null)
		{
			entityLinksRow.Delete();
			if (_entityLinks.IsValueCreated)
			{
				_entityLinks.Value.Remove(link.Id);
			}
		}
		return entityLinksRow != null;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public EntityLink GetById(string id)
	{
		if (!Guid.TryParse(id, out var result))
		{
			throw new ArgumentException("Value provided is not a valid Guid", "id");
		}
		return GetByGuid(result);
	}

	[ClientCallableMethod]
	public EntityLink GetByGuid(Guid id)
	{
		if (_entityLinks.Value.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	protected virtual EntityLinksDataSet RetrieveEntityLinkData()
	{
		return CallPSITag(19519444u, (PSI psi) => psi.CSOMWebService.ReadEntityLinksForEntities(new Guid[1] { Parent.Id }));
	}

	protected abstract void Update(EntityLinksDataSet dataset);

	private EntityLink MakeEntityLink(EntityLinksDataSet.EntityLinksRow entityLinkRow)
	{
		EntityLink entityLink = new EntityLink();
		entityLink.Collection = this;
		entityLink.EntityLinkRow = entityLinkRow;
		entityLink.ClientId = entityLinkRow.ENTITY_LINK_UID;
		return entityLink;
	}

	public IEnumerator<EntityLink> GetEnumerator()
	{
		return _entityLinks.Value.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
