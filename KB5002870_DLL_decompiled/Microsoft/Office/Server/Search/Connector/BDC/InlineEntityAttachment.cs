using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class InlineEntityAttachment : IAttachment
{
	private Identity entityInstanceId;

	private IEntity entity;

	private ILobSystemInstance lobSystemInstance;

	private INamingContainer namingContainer;

	private IEntityInstance entityInstance;

	private IMethodInstance methodInstance;

	internal string EntityInstanceId => entityInstanceId.Serialize();

	internal string EntityName => ((IMetadataStruct)entity).Name;

	internal string EntityNamespace => ((IDataClass)entity).Namespace;

	internal InlineEntityAttachment(ITypeDescriptor rootTypeDescriptor, object rootValue, IEntity attachmentEntity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		Util.EnsureNotNull("rootTypeDescriptor", rootTypeDescriptor);
		Util.EnsureNotNull("rootValue", rootValue);
		Util.EnsureNotNull("attachmentEntity", attachmentEntity);
		Util.EnsureNotNull("namingContainer", namingContainer);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		this.namingContainer = namingContainer;
		this.lobSystemInstance = lobSystemInstance;
		entity = attachmentEntity;
		object[] array = new object[attachmentEntity.GetIdentifierCount()];
		HarvestIds(attachmentEntity, rootTypeDescriptor, rootValue, array);
		entityInstanceId = new Identity(array);
		entityInstance = null;
		methodInstance = null;
	}

	internal InlineEntityAttachment(SerializedAttachment attachment, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("attachment", attachment);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		this.lobSystemInstance = lobSystemInstance;
		this.namingContainer = namingContainer;
		entity = ((IReadOnlyDictionary<string, IEntity>)(object)((IReadOnlyDictionary<string, INamedEntityDictionary>)(object)this.lobSystemInstance.GetEntities())[attachment.EntityNamespace])[attachment.EntityName];
		entityInstanceId = Identity.Deserialize(attachment.EntityInstanceId);
		entityInstance = null;
		methodInstance = null;
	}

	internal InlineEntityAttachment(Identity entityInstanceId, IEntity attachmentEntity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("entityInstanceId", entityInstanceId);
		Util.EnsureNotNull("attachmentEntity", attachmentEntity);
		Util.EnsureNotNull("namingContainer", namingContainer);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		this.namingContainer = namingContainer;
		this.lobSystemInstance = lobSystemInstance;
		entity = attachmentEntity;
		this.entityInstanceId = entityInstanceId;
		entityInstance = null;
		methodInstance = null;
	}

	internal InlineEntityAttachment(IEntityInstance entityInstance, IMethodInstance methodInstance, IEntity attachmentEntity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("entityInstanceId", entityInstanceId);
		Util.EnsureNotNull("attachmentEntity", attachmentEntity);
		Util.EnsureNotNull("namingContainer", namingContainer);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		this.namingContainer = namingContainer;
		this.lobSystemInstance = lobSystemInstance;
		entity = attachmentEntity;
		this.entityInstance = entityInstance;
		entityInstanceId = entityInstance.GetIdentity();
		this.methodInstance = methodInstance;
	}

	public IDocument Open()
	{
		if (entityInstance == null)
		{
			return new Document(entityInstanceId, entity, lobSystemInstance, namingContainer);
		}
		return new Document(entityInstanceId, entity, lobSystemInstance, namingContainer, new EntityInstanceContent(entityInstance, methodInstance, namingContainer));
	}

	private static void HarvestIds(IEntity entity, ITypeDescriptor rootTypeDescriptor, object rootValue, object[] ids)
	{
		IParameter parameter = rootTypeDescriptor.GetParameter();
		if (rootTypeDescriptor.IsCollection || rootValue == null)
		{
			return;
		}
		if (rootTypeDescriptor.IsIdentifierSet)
		{
			IIdentifier identifier = rootTypeDescriptor.GetIdentifier();
			IEntity entity2 = identifier.GetEntity();
			if (Util.CompareEntity(entity, entity2))
			{
				ids[identifier.OrdinalNumber] = rootValue;
			}
		}
		else
		{
			if (!rootTypeDescriptor.ContainsIdentifier)
			{
				return;
			}
			foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)rootTypeDescriptor.GetChildTypeDescriptors())
			{
				object rootValue2 = parameter.TypeReflector.Get(item, rootTypeDescriptor, rootValue);
				HarvestIds(entity, item, rootValue2, ids);
			}
		}
	}
}
