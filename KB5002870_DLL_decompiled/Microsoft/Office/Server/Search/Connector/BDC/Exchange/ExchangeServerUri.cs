using System;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

internal class ExchangeServerUri : ILobUri
{
	internal const string PFROOTSCHEME = "pfroot";

	internal const string FOLDERSCHEME = "pf";

	internal const string MAILSCHEME = "mail";

	internal const string EWSLOBSYSTEMNAME = "ExchangeConnector";

	internal const string EWSNS = "Exchange";

	internal const string FOLDERENTITYNAME = "Folder";

	internal const string MAILENTITYNAME = "Mail";

	internal const string ATTACHMENTENTITYNAME = "Attachment";

	private const string MODELPATH = "Config\\SearchConnectors\\Exchange\\Model.xml";

	private Uri sourceUri;

	private static IMetadataCatalog catalog;

	private static object syncRoot = 1;

	private Identity identity;

	private ILobSystem lobSystem;

	private ILobSystemInstance lobSystemInstance;

	protected IEntity entity;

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

	protected virtual string Scheme => "pfroot";

	public Identity Identity
	{
		get
		{
			return identity;
		}
		set
		{
			identity = value;
		}
	}

	public Guid PartitionId => Guid.Empty;

	public IMetadataCatalog Catalog
	{
		get
		{
			EnsureCatalog();
			return catalog;
		}
	}

	public ILobSystem LobSystem => lobSystem;

	public ILobSystemInstance LobSystemInstance => lobSystemInstance;

	public virtual IEntity Entity => entity;

	private static void EnsureCatalog()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		lock (syncRoot)
		{
			if (catalog == null)
			{
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					catalog = StructuredRepository.LoadCatalog("Config\\SearchConnectors\\Exchange\\Model.xml");
				});
			}
		}
	}

	public ExchangeServerUri()
	{
		lobSystem = Catalog.GetLobSystem("ExchangeConnector");
		lobSystemInstance = ((IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>)(object)lobSystem.GetLobSystemInstances())[0].Value;
	}

	internal ExchangeServerUri(Uri sourceUri)
		: this()
	{
		Util.EnsureNotNull("sourceUri", sourceUri);
		this.sourceUri = sourceUri;
	}

	internal virtual Uri ToUri()
	{
		UriParser uriParser = new UriParser(sourceUri);
		uriParser.Scheme = Scheme;
		uriParser.QueryStringParameters.Add("s_p", sourceUri.Scheme);
		if (identity != null)
		{
			uriParser.QueryStringParameters.Add("s_id", identity.Serialize());
		}
		return uriParser.ToUri(encodeCase: true);
	}

	public void Initialize(IConnectionContext context)
	{
		Util.EnsureNotNull("context", context);
		Uri path = context.Path;
		UriParser uriParser = new UriParser(path);
		string text = uriParser.QueryStringParameters["s_p"];
		if (!string.IsNullOrEmpty(text))
		{
			uriParser.Scheme = text;
			uriParser.QueryStringParameters.Remove("s_p");
		}
		else
		{
			uriParser.Scheme = Scheme;
		}
		string text2 = uriParser.QueryStringParameters["s_id"];
		if (!string.IsNullOrEmpty(text2))
		{
			uriParser.QueryStringParameters.Remove("s_id");
			identity = Identity.Deserialize(text2);
		}
		sourceUri = uriParser.ToUri(encodeCase: false);
	}
}
