using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal abstract class EntityInstance : IIndexableItem, IDisposable
{
	protected IEntity entity;

	protected IEntityInstance entityInstance;

	protected Identity entityInstanceId;

	protected INamingContainer namingContainer;

	protected EntityInstanceContent content;

	protected ILobSystemInstance lobSystemInstance;

	private byte[] securityDescriptor;

	public ChangeLogCrawlRole ChangeLogCrawlRole
	{
		get
		{
			EnsureContent();
			return content.ChangeLogCrawlRole;
		}
	}

	public string Title
	{
		get
		{
			EnsureContent();
			return content.Title;
		}
	}

	public bool UsesPluggableAuthentication
	{
		get
		{
			EnsureContent();
			return content.UsesPluggableAuthentication;
		}
	}

	public Uri DisplayUri
	{
		get
		{
			EnsureContent();
			return content.DisplayUri;
		}
	}

	public string Author
	{
		get
		{
			EnsureContent();
			return content.Author;
		}
	}

	public DateTime? LastModifiedTime
	{
		get
		{
			EnsureContent();
			return content.LastModifiedTime;
		}
	}

	public Guid? PropertySet => namingContainer.PropertySet;

	protected EntityInstance(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer, EntityInstanceContent content)
		: this(entityInstanceId, entity, lobSystemInstance, namingContainer)
	{
		Util.EnsureNotNull("content", content);
		this.content = content;
		this.content.InitializeStreamableFields(entityInstance);
	}

	protected EntityInstance(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("entityInstanceId", entityInstanceId);
		Util.EnsureNotNull("entity", entity);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		this.entity = entity;
		this.namingContainer = namingContainer;
		this.entityInstanceId = entityInstanceId;
		this.lobSystemInstance = lobSystemInstance;
		IMethodInstance stereoType = Util.GetStereoType(this.entity, (MethodInstanceType)2, throwIfNotFound: true);
		entityInstance = this.entity.FindSpecific(this.entityInstanceId, ((IMetadataStruct)stereoType).Name, this.lobSystemInstance, false);
	}

	public void Dispose()
	{
	}

	public byte[] GetSecurityDescriptor()
	{
		EnsureSecurityDescriptor();
		return securityDescriptor;
	}

	protected void EnsureContent()
	{
		if (content == null)
		{
			IMethodInstance stereoType = Util.GetStereoType(entity, (MethodInstanceType)2, throwIfNotFound: true);
			content = new EntityInstanceContent(entityInstance, stereoType, namingContainer);
		}
	}

	private void EnsureSecurityDescriptor()
	{
		if (securityDescriptor == null)
		{
			IMethodInstance stereoType = Util.GetStereoType(entity, (MethodInstanceType)17, throwIfNotFound: false);
			if (stereoType != null)
			{
				securityDescriptor = entity.GetSecurityDescriptor(entityInstanceId, lobSystemInstance);
				return;
			}
			EnsureContent();
			securityDescriptor = content.SecurityDescriptor;
		}
	}
}
