using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Connector.BDC.Notes;

internal class NotesUri : ILobUri
{
	internal const string NOTESSCHEME = "notes";

	private const string MODELPATH = "Config\\SearchConnectors\\Notes\\Model.xml";

	private const string NOTESLOBSYSTEMNAME = "LotusNotes";

	private const string NOTESNAMESPACE = "LotusNotes";

	private const string SERVERENTITYNAME = "Server";

	private const string DATABASEENTITYNAME = "Database";

	private const string ITEMENTITYNAME = "Item";

	private const string ATTACHMENTENTITYNAME = "Attachment";

	internal const string NOTESPREFIX = "notes://";

	private static IMetadataCatalog catalog;

	private static object syncRoot = 1;

	private ILobSystem lobSystem;

	private ILobSystemInstance lobSystemInstance;

	private IEntity entity;

	private Identity identity;

	private Uri sourceUri;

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

	public IEntity Entity => entity;

	public Identity Identity => identity;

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
					catalog = StructuredRepository.LoadCatalog("Config\\SearchConnectors\\Notes\\Model.xml");
				});
			}
		}
	}

	public NotesUri()
	{
		lobSystem = Catalog.GetLobSystem("LotusNotes");
	}

	public void Initialize(IConnectionContext context)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		Util.EnsureNotNull("context", context);
		UriParser uriParser = new UriParser(context.Path);
		uriParser.ToUri(encodeCase: false);
		lobSystemInstance = ((IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>)(object)lobSystem.GetLobSystemInstances())[0].Value;
		if (uriParser.Segments.Count == 0)
		{
			entity = Catalog.GetEntity("LotusNotes", "Server");
		}
		else
		{
			string text = uriParser.Segments[uriParser.Segments.Count - 1].Trim();
			if (text.EndsWith(".nsf", StringComparison.OrdinalIgnoreCase))
			{
				entity = Catalog.GetEntity("LotusNotes", "Database");
			}
			else
			{
				entity = Catalog.GetEntity("LotusNotes", "Item");
			}
		}
		StringBuilder stringBuilder = new StringBuilder("");
		stringBuilder.Append(uriParser.Authority);
		StringEnumerator enumerator = uriParser.Segments.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				stringBuilder.Append('\\');
				stringBuilder.Append(current);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		identity = new Identity((object)stringBuilder.ToString());
	}
}
