using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class SynchronizableContainer : Container, ISynchronizableContainer, IContainer, IIndexableItem, IDisposable
{
	private SynchronizationCookieContainer cookies;

	public byte[] SynchronizationCookie
	{
		get
		{
			return Util.Serialize(cookies, compress: true);
		}
		set
		{
			if (value == null)
			{
				cookies = new SynchronizationCookieContainer();
			}
			else
			{
				cookies = Util.Deserialize<SynchronizationCookieContainer>(value, decompress: true);
			}
		}
	}

	internal SynchronizableContainer(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
		: base(entityInstanceId, entity, lobSystemInstance, namingContainer)
	{
		cookies = new SynchronizationCookieContainer();
	}

	internal SynchronizableContainer(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer, EntityInstanceContent content)
		: base(entityInstanceId, entity, lobSystemInstance, namingContainer, content)
	{
		cookies = new SynchronizationCookieContainer();
	}

	public override IEnumerator<IItemInfo> Enumerate(bool idsOnly)
	{
		foreach (IAssociation association in documentAssociations)
		{
			using EntityInstanceAsLinkEnumerator enumerator2 = new EntityInstanceAsLinkEnumerator(association, entityInstance, lobSystemInstance, namingContainer);
			enumerator2.SetIdsOnlyCriterea(idsOnly);
			enumerator2.Cookies = cookies;
			while (enumerator2.MoveNext())
			{
				yield return enumerator2.Current;
			}
		}
		foreach (IAssociation association2 in containerAssociations)
		{
			using EntityInstanceAsLinkEnumerator enumerator4 = new EntityInstanceAsLinkEnumerator(association2, entityInstance, lobSystemInstance, namingContainer);
			enumerator4.Cookies = cookies;
			while (enumerator4.MoveNext())
			{
				yield return enumerator4.Current;
			}
		}
	}

	public IEnumerator<IItemChangeInfo> EnumerateChanges()
	{
		foreach (IAssociation association in documentAssociations)
		{
			using EntityInstanceAsChangeLinkEnumerator enumerator2 = new EntityInstanceAsChangeLinkEnumerator(association, entityInstance, lobSystemInstance, namingContainer);
			enumerator2.Cookies = cookies;
			while (enumerator2.MoveNext())
			{
				if (enumerator2.Current.Change != ChangeTypes.UpdateSecurity && enumerator2.Current.Change != ChangeTypes.MoveRename)
				{
					yield return enumerator2.Current;
				}
			}
		}
		foreach (IAssociation association2 in containerAssociations)
		{
			using EntityInstanceAsChangeLinkEnumerator enumerator4 = new EntityInstanceAsChangeLinkEnumerator(association2, entityInstance, lobSystemInstance, namingContainer);
			enumerator4.Cookies = cookies;
			while (enumerator4.MoveNext())
			{
				if (enumerator4.Current.Change != ChangeTypes.UpdateSecurity && enumerator4.Current.Change != ChangeTypes.MoveRename)
				{
					yield return enumerator4.Current;
				}
			}
		}
	}
}
