using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class LobSystemLink : IItemInfo, IInfo
{
	private ILobSystem lobSystem;

	private INamingContainer namingContainer;

	public string Description => ((IMetadataStruct)lobSystem).Name;

	public DateTime? LastModifiedTime => DateTime.Now;

	public bool InheritSecurity => false;

	public bool UseChangeLog => false;

	public bool IsContainer => true;

	public Uri AccessUri => namingContainer.GetAccessUri(lobSystem);

	public Uri DisplayUri => namingContainer.GetDisplayUri(lobSystem);

	public string ItemId => string.Empty;

	internal LobSystemLink(ILobSystem lobSystem, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("lobSystem", lobSystem);
		Util.EnsureNotNull("namingContainer", namingContainer);
		this.lobSystem = lobSystem;
		this.namingContainer = namingContainer;
	}
}
