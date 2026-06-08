using System;
using System.IO;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class LobConnector<K, V> : IConnector where K : ILobUri, new() where V : INamingContainer, new()
{
	public IIndexableItem FetchItem(IConnectionContext context)
	{
		Util.EnsureNotNull("context", context);
		ILobUri lobUri = new K();
		lobUri.Initialize(context);
		INamingContainer namingContainer = new V();
		namingContainer.Initialize(context.Path);
		if (lobUri.Catalog.CurrentExecutionContext == null)
		{
			lobUri.Catalog.CreateExecutionContext();
		}
		else
		{
			((IDisposable)lobUri.Catalog.CurrentExecutionContext).Dispose();
			lobUri.Catalog.CreateExecutionContext();
		}
		IConnectionContext connectionContext = new ConnectionContextWrapper(context, lobUri.SourceUri);
		lobUri.Catalog.CurrentExecutionContext["ConnectionContext"] = connectionContext;
		if (lobUri.LobSystem == null)
		{
			return new Catalog(lobUri.Catalog, namingContainer);
		}
		if (lobUri.LobSystemInstance == null)
		{
			return new LobSystem(lobUri.LobSystem, namingContainer);
		}
		if (lobUri.Entity == null)
		{
			return new LobSystemInstance(lobUri.LobSystemInstance, namingContainer);
		}
		if (lobUri.Identity == null)
		{
			return EntityFactory.Create(lobUri.Entity, lobUri.LobSystemInstance, namingContainer);
		}
		if (lobUri.Identity != null)
		{
			Stream cachedContent = context.GetCachedContent();
			if (cachedContent != null)
			{
				return EntityInstanceFactory.Create(lobUri.Identity, lobUri.Entity, lobUri.LobSystemInstance, namingContainer, cachedContent);
			}
			return EntityInstanceFactory.Create(lobUri.Identity, lobUri.Entity, lobUri.LobSystemInstance, namingContainer);
		}
		throw new BadRequestException(context.Path);
	}
}
