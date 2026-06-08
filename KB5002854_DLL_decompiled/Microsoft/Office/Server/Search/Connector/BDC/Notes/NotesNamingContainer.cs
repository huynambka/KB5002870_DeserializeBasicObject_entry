using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC.Notes;

internal class NotesNamingContainer : INamingContainer
{
	private static Guid propertySetGuid = new Guid("{A373E438-7A87-11D3-B1C1-00C04F68155C}");

	private Uri sourceUri;

	public Guid PropertySet => propertySetGuid;

	public Guid PartitionId => Guid.Empty;

	public void Initialize(Uri uri)
	{
		Util.EnsureNotNull("uri", uri);
		sourceUri = uri;
	}

	public Uri GetAccessUri(ILobSystem lobSystem)
	{
		throw new NotSupportedException();
	}

	public Uri GetDisplayUri(ILobSystem lobSystem)
	{
		return null;
	}

	public Uri GetAccessUri(ILobSystemInstance lobSystemInstance)
	{
		throw new NotSupportedException();
	}

	public Uri GetDisplayUri(ILobSystemInstance lobSystemInstance)
	{
		return sourceUri;
	}

	public Uri GetAccessUri(IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		throw new NotSupportedException();
	}

	public Uri GetDisplayUri(IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		throw new NotSupportedException();
	}

	public Uri GetAccessUri(IEntityInstance entityInstance)
	{
		object[] identifierValues = entityInstance.GetIdentity().GetIdentifierValues();
		string text = (string)identifierValues[0];
		text = text.Replace('\\', '/');
		string uriString = "notes://" + text;
		return new Uri(uriString);
	}

	public Uri GetDisplayUri(IEntityInstance entityInstance, string computedDisplayUri)
	{
		Uri result = null;
		if (!string.IsNullOrEmpty(computedDisplayUri))
		{
			try
			{
				result = new Uri(computedDisplayUri);
			}
			catch (UriFormatException)
			{
			}
		}
		return result;
	}

	public Uri GetAccessUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance)
	{
		return GetAccessUri(entityInstance);
	}

	public Uri GetDisplayUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance)
	{
		return null;
	}
}
