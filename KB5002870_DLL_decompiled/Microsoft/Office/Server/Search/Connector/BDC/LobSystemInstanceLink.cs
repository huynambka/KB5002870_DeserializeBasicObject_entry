using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class LobSystemInstanceLink : IItemInfo, IInfo
{
	private ILobSystemInstance lobSystemInstance;

	private INamingContainer namingContainer;

	public string Description => ((IMetadataStruct)lobSystemInstance).Name;

	public DateTime? LastModifiedTime => DateTime.Now;

	public bool InheritSecurity => false;

	public bool UseChangeLog => false;

	public bool IsContainer => true;

	public Uri AccessUri => namingContainer.GetAccessUri(lobSystemInstance);

	public Uri DisplayUri => namingContainer.GetDisplayUri(lobSystemInstance);

	public string ItemId => string.Empty;

	internal LobSystemInstanceLink(ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		this.lobSystemInstance = lobSystemInstance;
		this.namingContainer = namingContainer;
	}
}
