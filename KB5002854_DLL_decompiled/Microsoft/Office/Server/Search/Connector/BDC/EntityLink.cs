using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class EntityLink : IItemInfo, IInfo
{
	private IEntity entity;

	private INamingContainer namingContainer;

	private ILobSystemInstance lobSystemInstance;

	public string Description
	{
		get
		{
			if (!((IMetadataObject)entity).ContainsLocalizedDisplayName())
			{
				return ((IMetadataObject)entity).GetDefaultDisplayName();
			}
			return ((IMetadataObject)entity).GetLocalizedDisplayName();
		}
	}

	public DateTime? LastModifiedTime => DateTime.Now;

	public bool InheritSecurity => false;

	public bool UseChangeLog => false;

	public bool IsContainer => true;

	public Uri AccessUri => namingContainer.GetAccessUri(entity, lobSystemInstance);

	public Uri DisplayUri => namingContainer.GetDisplayUri(entity, lobSystemInstance);

	public string ItemId => AccessUri.ToString();

	internal EntityLink(IEntity entity, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("entity", entity);
		Util.EnsureNotNull("uriProvider", namingContainer);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		this.entity = entity;
		this.namingContainer = namingContainer;
		this.lobSystemInstance = lobSystemInstance;
	}
}
