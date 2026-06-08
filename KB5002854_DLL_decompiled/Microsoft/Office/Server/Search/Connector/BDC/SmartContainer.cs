using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class SmartContainer : Container, ISmartContainer, IContainer, IIndexableItem, IDisposable
{
	internal SmartContainer(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
		: base(entityInstanceId, entity, lobSystemInstance, namingContainer)
	{
	}

	internal SmartContainer(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer, EntityInstanceContent content)
		: base(entityInstanceId, entity, lobSystemInstance, namingContainer, content)
	{
	}

	public long GetDeletedCount()
	{
		EnsureContent();
		if (!content.DeletedCount.HasValue)
		{
			return 0L;
		}
		return content.DeletedCount.Value + 1;
	}

	public IEnumerator<IItemInfo> EnumerateFolders()
	{
		EnsureContent();
		foreach (IAssociation association in containerAssociations)
		{
			using EntityInstanceAsLinkEnumerator enumerator2 = new EntityInstanceAsLinkEnumerator(association, entityInstance, lobSystemInstance, namingContainer);
			enumerator2.SetIdsOnlyCriterea(idsOnly: false);
			while (enumerator2.MoveNext())
			{
				yield return enumerator2.Current;
			}
		}
	}

	public IEnumerator<IItemInfo> EnumerateChangedItems(DateTime modifiedSince, bool idsOnly)
	{
		EnsureContent();
		foreach (IAssociation association in documentAssociations)
		{
			using EntityInstanceAsLinkEnumerator enumerator2 = new EntityInstanceAsLinkEnumerator(association, entityInstance, lobSystemInstance, namingContainer);
			enumerator2.SetIdsOnlyCriterea(idsOnly);
			enumerator2.SetLastModifiedTimestampCriterea(modifiedSince);
			while (enumerator2.MoveNext())
			{
				yield return enumerator2.Current;
			}
		}
	}
}
