using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

internal class ExchangeNamingContainer : INamingContainer
{
	private static Guid propertySetGuid = new Guid("{00020386-0000-0000-C000-000000000046}");

	private Uri sourceUri;

	public Uri SourceUri
	{
		get
		{
			return sourceUri;
		}
		set
		{
			sourceUri = value;
		}
	}

	public Guid PropertySet => propertySetGuid;

	public Guid PartitionId => Guid.Empty;

	public void Initialize(Uri uri)
	{
		UriParser uriParser = new UriParser(uri);
		string text = uriParser.QueryStringParameters["s_p"];
		if (!string.IsNullOrEmpty(text))
		{
			uriParser.Scheme = text;
			uriParser.QueryStringParameters.Remove("s_p");
		}
		else
		{
			uriParser.Scheme = "http";
		}
		string value = uriParser.QueryStringParameters["s_id"];
		if (!string.IsNullOrEmpty(value))
		{
			uriParser.QueryStringParameters.Remove("s_id");
		}
		sourceUri = uriParser.ToUri(encodeCase: false);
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
		ExchangeServerUri exchangeServerUri = null;
		exchangeServerUri = ((!string.Equals("Mail", ((IMetadataStruct)entityInstance.Entity).Name, StringComparison.OrdinalIgnoreCase)) ? ((ExchangeServerObjectUri)new FolderUri()) : ((ExchangeServerObjectUri)new MailUri()));
		exchangeServerUri.SourceUri = sourceUri;
		exchangeServerUri.Identity = entityInstance.GetIdentity();
		return exchangeServerUri.ToUri();
	}

	public Uri GetDisplayUri(IEntityInstance entityInstance, string computedDisplayUri)
	{
		return new Uri(sourceUri, computedDisplayUri);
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
