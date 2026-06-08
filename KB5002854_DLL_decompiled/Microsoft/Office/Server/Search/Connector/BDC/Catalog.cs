using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class Catalog : IContainer, IIndexableItem, IDisposable
{
	private IMetadataCatalog catalog;

	private INamingContainer namingContainer;

	public string Title => string.Empty;

	public Uri DisplayUri => null;

	public string Author => null;

	public DateTime? LastModifiedTime => DateTime.Now;

	public bool UsesPluggableAuthentication => false;

	public Guid? PropertySet => namingContainer.PropertySet;

	internal Catalog(IMetadataCatalog catalog, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("catalog", catalog);
		Util.EnsureNotNull("namingContainer", namingContainer);
		this.catalog = catalog;
		this.namingContainer = namingContainer;
	}

	public IList<IField> GetFields()
	{
		return null;
	}

	public IEnumerator<IItemInfo> Enumerate(bool idsOnly)
	{
		foreach (KeyValuePair<string, ILobSystem> lsPair in (IEnumerable<KeyValuePair<string, ILobSystem>>)catalog.GetLobSystems("*"))
		{
			KeyValuePair<string, ILobSystem> keyValuePair = lsPair;
			yield return new LobSystemLink(keyValuePair.Value, namingContainer);
		}
	}

	public byte[] GetSecurityDescriptor()
	{
		return null;
	}

	public void Dispose()
	{
	}
}
