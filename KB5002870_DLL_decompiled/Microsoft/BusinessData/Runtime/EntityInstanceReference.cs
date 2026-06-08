using System;
using System.Globalization;
using System.Text;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public sealed class EntityInstanceReference : MarshalByRefObject
{
	private const string LooselyEncodedString = "{0}:{1}";

	private string specificFinderName;

	private string entityNamespace;

	private string entityName;

	private string lobSystemInstanceName;

	private Identity identity;

	private IMetadataCatalog catalog;

	public Identity Identity => identity;

	public EntityInstanceReference(IEntityInstance instance)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		specificFinderName = instance.RelatedSpecificFinderName;
		if (string.IsNullOrEmpty(specificFinderName))
		{
			throw new InvalidOperationException();
		}
		if (instance.Entity != null)
		{
			entityNamespace = instance.Entity.Namespace;
			entityName = instance.Entity.Name;
			catalog = instance.Entity.Catalog;
		}
		else
		{
			entityNamespace = string.Empty;
			entityName = string.Empty;
		}
		if (instance.LobSystemInstance != null)
		{
			lobSystemInstanceName = instance.LobSystemInstance.Name;
		}
		else
		{
			lobSystemInstanceName = string.Empty;
		}
		identity = instance.GetIdentity();
	}

	private EntityInstanceReference(EntityInstanceReference copy)
	{
		specificFinderName = copy.specificFinderName;
		entityNamespace = copy.entityNamespace;
		entityName = copy.entityName;
		catalog = copy.catalog;
		lobSystemInstanceName = copy.lobSystemInstanceName;
		identity = copy.identity;
	}

	private EntityInstanceReference(IMetadataCatalog catalog, string serializedReference)
	{
		int num = 0;
		int num2 = serializedReference.IndexOf(':', num);
		int num3 = int.Parse(serializedReference.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		entityNamespace = serializedReference.Substring(num2 + 1, num3);
		num = num2 + 1 + num3;
		num2 = serializedReference.IndexOf(':', num);
		num3 = int.Parse(serializedReference.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		entityName = serializedReference.Substring(num2 + 1, num3);
		num = num2 + 1 + num3;
		num2 = serializedReference.IndexOf(':', num);
		num3 = int.Parse(serializedReference.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		specificFinderName = serializedReference.Substring(num2 + 1, num3);
		num = num2 + 1 + num3;
		num2 = serializedReference.IndexOf(':', num);
		num3 = int.Parse(serializedReference.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		lobSystemInstanceName = serializedReference.Substring(num2 + 1, num3);
		num = num2 + 1 + num3;
		string serializedIdentity = serializedReference.Substring(num);
		identity = Identity.Deserialize(serializedIdentity);
		this.catalog = catalog;
	}

	public static EntityInstanceReference Deserialize(string serializedReference, IMetadataCatalog catalog)
	{
		if (string.IsNullOrEmpty(serializedReference))
		{
			throw new ArgumentNullException("serializedReference");
		}
		if (catalog == null)
		{
			throw new ArgumentNullException("catalog");
		}
		return new EntityInstanceReference(catalog, serializedReference);
	}

	public string Serialize()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { entityNamespace.Length, entityNamespace }));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { entityName.Length, entityName }));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { specificFinderName.Length, specificFinderName }));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { lobSystemInstanceName.Length, lobSystemInstanceName }));
		stringBuilder.Append(identity.Serialize());
		return stringBuilder.ToString();
	}

	public override bool Equals(object obj)
	{
		EntityInstanceReference entityInstanceReference = obj as EntityInstanceReference;
		bool result = false;
		if (entityInstanceReference != null)
		{
			result = entityNamespace == entityInstanceReference.entityNamespace && entityName == entityInstanceReference.entityName && lobSystemInstanceName == entityInstanceReference.lobSystemInstanceName && specificFinderName == entityInstanceReference.specificFinderName && identity == entityInstanceReference.identity;
		}
		return result;
	}

	public override int GetHashCode()
	{
		return entityName.GetHashCode() ^ entityNamespace.GetHashCode() ^ specificFinderName.GetHashCode() ^ lobSystemInstanceName.GetHashCode() ^ identity.GetHashCode();
	}

	public IEntityInstance Materialize()
	{
		return Materialize(readNow: true);
	}

	public IEntityInstance Materialize(OperationMode mode)
	{
		return Materialize(mode, readNow: true);
	}

	public IEntityInstance Materialize(bool readNow)
	{
		IEntity entity = GetEntity();
		ILobSystem lobSystem = entity.GetLobSystem();
		ILobSystemInstance lobSystemInstance = lobSystem.GetLobSystemInstances()[lobSystemInstanceName];
		return entity.FindSpecific(identity, specificFinderName, lobSystemInstance, readNow);
	}

	public IEntityInstance Materialize(OperationMode mode, bool readNow)
	{
		IEntity entity = GetEntity();
		ILobSystem lobSystem = entity.GetLobSystem();
		ILobSystemInstance lobSystemInstance = lobSystem.GetLobSystemInstances()[lobSystemInstanceName];
		return entity.FindSpecific(identity, specificFinderName, lobSystemInstance, mode, readNow);
	}

	public EntityInstanceReference ReferenceToView(string targetSpecificFinderName)
	{
		if (string.IsNullOrEmpty(targetSpecificFinderName))
		{
			throw new ArgumentNullException(targetSpecificFinderName);
		}
		IEntity entity = GetEntity();
		entity.GetMethodInstance(targetSpecificFinderName, MethodInstanceType.SpecificFinder);
		EntityInstanceReference entityInstanceReference = new EntityInstanceReference(this);
		entityInstanceReference.specificFinderName = targetSpecificFinderName;
		return entityInstanceReference;
	}

	private IEntity GetEntity()
	{
		return catalog.GetEntity(entityNamespace, entityName);
	}
}
