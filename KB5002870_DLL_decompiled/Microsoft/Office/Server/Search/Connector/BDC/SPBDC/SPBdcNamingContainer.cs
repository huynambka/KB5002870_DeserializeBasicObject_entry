using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC.SPBDC;

internal class SPBdcNamingContainer : INamingContainer
{
	private static Guid propertySetGuid = new Guid("{2EDEBA9A-0FA8-4020-8A8B-30C3CDF34CCD}");

	private string applicationName;

	private Guid partitionId;

	public Guid PropertySet => propertySetGuid;

	public Guid PartitionId => partitionId;

	public void Initialize(Uri uri)
	{
		Util.EnsureNotNull("uri", uri);
		UriParser uriParser = new UriParser(uri);
		applicationName = uriParser.Authority;
		if (uriParser.Segments.Count > 1)
		{
			applicationName = uriParser.Segments[0];
			partitionId = new Guid(uriParser.Segments[1]);
			return;
		}
		throw new BadRequestException(uri);
	}

	public Uri GetAccessUri(ILobSystem lobSystem)
	{
		Util.EnsureNotNull("lobSystem", lobSystem);
		SPBdcUri sPBdcUri = new SPBdcUri(applicationName);
		sPBdcUri.PartitionId = partitionId;
		sPBdcUri.LobSystem = lobSystem;
		return sPBdcUri.ToUri();
	}

	public Uri GetDisplayUri(ILobSystem lobSystem)
	{
		return null;
	}

	public Uri GetAccessUri(ILobSystemInstance lobSystemInstance)
	{
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		SPBdcUri sPBdcUri = new SPBdcUri(applicationName);
		sPBdcUri.PartitionId = partitionId;
		sPBdcUri.LobSystemInstance = lobSystemInstance;
		return sPBdcUri.ToUri();
	}

	public Uri GetDisplayUri(ILobSystemInstance lobSystemInstance)
	{
		return null;
	}

	public Uri GetAccessUri(IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		Util.EnsureNotNull("entity", entity);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		SPBdcUri sPBdcUri = new SPBdcUri(applicationName);
		sPBdcUri.PartitionId = partitionId;
		sPBdcUri.Entity = entity;
		sPBdcUri.LobSystemInstance = lobSystemInstance;
		return sPBdcUri.ToUri();
	}

	public Uri GetDisplayUri(IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		return null;
	}

	public Uri GetAccessUri(IEntityInstance entityInstance)
	{
		Util.EnsureNotNull("entityInstance", entityInstance);
		SPBdcUri sPBdcUri = new SPBdcUri(applicationName);
		sPBdcUri.PartitionId = partitionId;
		sPBdcUri.Entity = entityInstance.Entity;
		sPBdcUri.LobSystemInstance = entityInstance.LobSystemInstance;
		sPBdcUri.Identity = entityInstance.GetIdentity();
		return sPBdcUri.ToUri();
	}

	public Uri GetDisplayUri(IEntityInstance entityInstance, string computedDisplayUri)
	{
		Util.EnsureNotNull("entityInstance", entityInstance);
		try
		{
			IDataClass dataClass = ((IInstance)entityInstance).DataClass;
			IEntity val = (IEntity)(object)((dataClass is IEntity) ? dataClass : null);
			if (val != null)
			{
				if (((IDataClass)val).ContainsDefaultAction())
				{
					IAction defaultAction = ((IDataClass)val).GetDefaultAction();
					return new Uri(((IInstance)entityInstance).GetActionUrl(defaultAction));
				}
				return new Uri(computedDisplayUri);
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public Uri GetAccessUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance)
	{
		return GetAccessUri(entityInstance);
	}

	public Uri GetDisplayUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance)
	{
		return GetDisplayUri(entityInstance, string.Empty);
	}
}
