using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class LobSystem : IContainer, IIndexableItem, IDisposable
{
	private INamingContainer namingContainer;

	private ILobSystem lobSystem;

	public string Title => string.Empty;

	public string Author => null;

	public Uri DisplayUri => namingContainer.GetDisplayUri(lobSystem);

	public DateTime? LastModifiedTime => DateTime.Now;

	public bool UsesPluggableAuthentication => false;

	public Guid? PropertySet => namingContainer.PropertySet;

	internal LobSystem(ILobSystem lobSystem, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("namingContainer", namingContainer);
		Util.EnsureNotNull("lobSystem", lobSystem);
		this.lobSystem = lobSystem;
		this.namingContainer = namingContainer;
	}

	public IList<IField> GetFields()
	{
		return null;
	}

	public IEnumerator<IItemInfo> Enumerate(bool idsOnly)
	{
		foreach (KeyValuePair<string, ILobSystemInstance> lsiPair in (IEnumerable<KeyValuePair<string, ILobSystemInstance>>)lobSystem.GetLobSystemInstances())
		{
			KeyValuePair<string, ILobSystemInstance> keyValuePair = lsiPair;
			if (Util.HasProperty("ShowInSearchUI", (IMetadataObject)(object)keyValuePair.Value))
			{
				KeyValuePair<string, ILobSystemInstance> keyValuePair2 = lsiPair;
				yield return new LobSystemInstanceLink(keyValuePair2.Value, namingContainer);
			}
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
