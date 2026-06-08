using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

internal class TopicPagesNamingContainer : INamingContainer
{
	private Uri sourceUri;

	private Uri accessUri;

	internal static Guid PropertySetGuid = new Guid("{00130329-0000-0130-C000-000000131346}");

	public Guid PartitionId => Guid.Empty;

	public Guid PropertySet => PropertySetGuid;

	public void Initialize(Uri uri)
	{
		sourceUri = uri;
	}

	public Uri GetAccessUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance)
	{
		return GetAccessUri(entityInstance);
	}

	public Uri GetAccessUri(IEntityInstance entityInstance)
	{
		object[] identifierValues = entityInstance.GetIdentity().GetIdentifierValues();
		string url = identifierValues[0].ToString();
		accessUri = ConnectorUrlMapper.GetAccessUri(url, ((IMetadataStruct)entityInstance.Entity).Name);
		return accessUri;
	}

	public Uri GetAccessUri(IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		throw new NotImplementedException();
	}

	public Uri GetAccessUri(ILobSystemInstance lobSystemInstance)
	{
		throw new NotImplementedException();
	}

	public Uri GetAccessUri(ILobSystem lobSystem)
	{
		throw new NotImplementedException();
	}

	public Uri GetDisplayUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance)
	{
		return sourceUri;
	}

	public Uri GetDisplayUri(IEntityInstance entityInstance, string computedDisplayUri)
	{
		if (string.IsNullOrEmpty(computedDisplayUri))
		{
			Uri uri = GetAccessUri(entityInstance);
			return new Uri(ConnectorUrlMapper.GetDisplayUrl(uri.ToString()));
		}
		return new Uri(computedDisplayUri);
	}

	public Uri GetDisplayUri(IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		if (accessUri != null)
		{
			return new Uri(ConnectorUrlMapper.GetDisplayUrl(accessUri.ToString()));
		}
		return accessUri;
	}

	public Uri GetDisplayUri(ILobSystemInstance lobSystemInstance)
	{
		throw new NotImplementedException();
	}

	public Uri GetDisplayUri(ILobSystem lobSystem)
	{
		return sourceUri;
	}
}
