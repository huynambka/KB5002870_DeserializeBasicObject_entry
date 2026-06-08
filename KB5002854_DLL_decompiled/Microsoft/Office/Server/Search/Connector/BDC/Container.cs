using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class Container : EntityInstance, IContainer, IIndexableItem, IDisposable
{
	protected IList<IAssociation> documentAssociations;

	protected IList<IAssociation> containerAssociations;

	internal Container(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
		: base(entityInstanceId, entity, lobSystemInstance, namingContainer)
	{
		InitializeAssociations(entity);
	}

	internal Container(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer, EntityInstanceContent content)
		: base(entityInstanceId, entity, lobSystemInstance, namingContainer, content)
	{
		IMethodInstance stereoType = Util.GetStereoType(entity, (MethodInstanceType)2, throwIfNotFound: true);
		entityInstance = entity.FindSpecific(entityInstanceId, ((IMetadataStruct)stereoType).Name, lobSystemInstance, false);
		InitializeAssociations(entity);
	}

	private void InitializeAssociations(IEntity entity)
	{
		documentAssociations = new List<IAssociation>();
		containerAssociations = new List<IAssociation>();
		foreach (KeyValuePair<string, IAssociation> item in (IEnumerable<KeyValuePair<string, IAssociation>>)entity.GetSourceAssociations())
		{
			IAssociation value = item.Value;
			IEntity destination = value.GetDestination();
			if (Util.HasProperty("DirectoryLink", (IMetadataObject)(object)value))
			{
				if (Util.IsContainer(destination))
				{
					containerAssociations.Add(value);
				}
				else
				{
					documentAssociations.Add(value);
				}
			}
		}
	}

	public IList<IField> GetFields()
	{
		EnsureContent();
		return content.Fields;
	}

	public virtual IEnumerator<IItemInfo> Enumerate(bool idsOnly)
	{
		foreach (IAssociation association in documentAssociations)
		{
			using EntityInstanceAsLinkEnumerator enumerator2 = new EntityInstanceAsLinkEnumerator(association, entityInstance, lobSystemInstance, namingContainer);
			enumerator2.SetIdsOnlyCriterea(idsOnly);
			while (enumerator2.MoveNext())
			{
				yield return enumerator2.Current;
			}
		}
		foreach (IAssociation association2 in containerAssociations)
		{
			using EntityInstanceAsLinkEnumerator enumerator4 = new EntityInstanceAsLinkEnumerator(association2, entityInstance, lobSystemInstance, namingContainer);
			while (enumerator4.MoveNext())
			{
				yield return enumerator4.Current;
			}
		}
	}

	internal static ISynchronizableContainer PromoteToSyncContainer(Container c)
	{
		return new SynchronizableContainer(c.entityInstanceId, c.entity, c.lobSystemInstance, c.namingContainer, c.content);
	}
}
