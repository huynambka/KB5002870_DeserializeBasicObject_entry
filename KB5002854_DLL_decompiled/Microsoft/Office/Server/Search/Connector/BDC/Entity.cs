using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class Entity : IContainer, IIndexableItem, IDisposable
{
	protected IEntity entity;

	protected ILobSystemInstance lobSystemInstance;

	protected INamingContainer namingContainer;

	protected IDisposable entityInstanceEnumerator;

	protected IList<IField> fields;

	private bool isDisposed;

	public string Title => string.Empty;

	public string Author => null;

	public Uri DisplayUri => namingContainer.GetDisplayUri(entity, lobSystemInstance);

	public DateTime? LastModifiedTime => DateTime.Now;

	public bool UsesPluggableAuthentication => false;

	public Guid? PropertySet => namingContainer.PropertySet;

	internal Entity(IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("entity", entity);
		Util.EnsureNotNull("namingContainer", namingContainer);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		this.entity = entity;
		this.lobSystemInstance = lobSystemInstance;
		this.namingContainer = namingContainer;
		fields = null;
		if (Util.HasProperty("NoIndex", (IMetadataObject)(object)entity))
		{
			CrawledProperty item = new CrawledProperty("ROBOTS", "noindex", null, new Guid("{d1b5d3f0-c0b3-11cf-9a92-00a0c908dbf1}"));
			fields = new List<IField>();
			fields.Add(item);
		}
	}

	~Entity()
	{
		Dispose(isDisposing: false);
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
	}

	private void Dispose(bool isDisposing)
	{
		if (!isDisposed)
		{
			isDisposed = true;
			if (entityInstanceEnumerator != null)
			{
				entityInstanceEnumerator.Dispose();
			}
			if (isDisposing)
			{
				GC.SuppressFinalize(this);
			}
		}
	}

	public byte[] GetSecurityDescriptor()
	{
		return null;
	}

	public IList<IField> GetFields()
	{
		return fields;
	}

	public virtual IEnumerator<IItemInfo> Enumerate(bool idsOnly)
	{
		EntityInstanceAsLinkEnumerator entityInstanceAsLinkEnumerator = null;
		bool flag = false;
		foreach (KeyValuePair<string, IMethodInstance> item in (IEnumerable<KeyValuePair<string, IMethodInstance>>)((IDataClass)entity).GetMethodInstances((MethodInstanceType)1))
		{
			if (Util.HasProperty("RootFinder", (IMetadataObject)(object)item.Value))
			{
				entityInstanceAsLinkEnumerator = new EntityInstanceAsLinkEnumerator(item.Value, lobSystemInstance, namingContainer);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			entityInstanceAsLinkEnumerator = new EntityInstanceAsLinkEnumerator(entity, lobSystemInstance, namingContainer);
		}
		entityInstanceAsLinkEnumerator.SetIdsOnlyCriterea(idsOnly);
		entityInstanceEnumerator = entityInstanceAsLinkEnumerator;
		return entityInstanceAsLinkEnumerator;
	}
}
