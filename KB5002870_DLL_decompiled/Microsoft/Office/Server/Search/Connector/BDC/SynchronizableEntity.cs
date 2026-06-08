using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class SynchronizableEntity : Entity, ISynchronizableContainer, IContainer, IIndexableItem, IDisposable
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

	internal SynchronizableEntity(IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
		: base(entity, lobSystemInstance, namingContainer)
	{
		cookies = new SynchronizationCookieContainer();
	}

	public override IEnumerator<IItemInfo> Enumerate(bool idsOnly)
	{
		using (EntityInstanceAsChangeLinkEnumerator entityInstanceAsChangeLinkEnumerator = new EntityInstanceAsChangeLinkEnumerator(entity, namingContainer, lobSystemInstance, deletes: false))
		{
			entityInstanceAsChangeLinkEnumerator.SetIdsOnlyCriterea(idsOnly);
			entityInstanceAsChangeLinkEnumerator.Cookies = cookies;
			while (entityInstanceAsChangeLinkEnumerator.MoveNext())
			{
			}
		}
		using (EntityInstanceAsChangeLinkEnumerator entityInstanceAsChangeLinkEnumerator2 = new EntityInstanceAsChangeLinkEnumerator(entity, namingContainer, lobSystemInstance, deletes: true))
		{
			entityInstanceAsChangeLinkEnumerator2.SetIdsOnlyCriterea(idsOnly);
			entityInstanceAsChangeLinkEnumerator2.Cookies = cookies;
			while (entityInstanceAsChangeLinkEnumerator2.MoveNext())
			{
			}
		}
		return base.Enumerate(idsOnly);
	}

	public IEnumerator<IItemChangeInfo> EnumerateChanges()
	{
		using (EntityInstanceAsChangeLinkEnumerator changeEnumerator = new EntityInstanceAsChangeLinkEnumerator(entity, namingContainer, lobSystemInstance, deletes: false))
		{
			changeEnumerator.Cookies = cookies;
			while (changeEnumerator.MoveNext())
			{
				yield return changeEnumerator.Current;
			}
		}
		using EntityInstanceAsChangeLinkEnumerator deleteEnumerator = new EntityInstanceAsChangeLinkEnumerator(entity, namingContainer, lobSystemInstance, deletes: true);
		deleteEnumerator.Cookies = cookies;
		while (deleteEnumerator.MoveNext())
		{
			yield return deleteEnumerator.Current;
		}
	}
}
