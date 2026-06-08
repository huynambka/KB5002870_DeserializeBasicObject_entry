using System;
using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.WebControls;

internal class SourceIdentifier
{
	private string id;

	private string name;

	private string level;

	public string Id => id;

	public string Name => name;

	public string Level => level;

	private SourceIdentifier(string id, string name, string level)
	{
		this.id = id;
		this.name = name;
		this.level = level;
	}

	public static SourceIdentifier Create(string id, string name, string level)
	{
		return new SourceIdentifier(id, name, level);
	}

	public static SourceIdentifier CreateDefaultForCurrentContext()
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		try
		{
			SPServiceContext current = SPServiceContext.Current;
			if (current == (SPServiceContext)null)
			{
				text = "8413CD39-2156-4E00-B54D-11EFD9ABDB89";
			}
			else
			{
				SearchServiceApplicationProxy app = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(current);
				FederationManager federationManager = new FederationManager(app);
				Source defaultSource = federationManager.GetDefaultSource(new SearchObjectOwner(SearchObjectLevel.SPWeb));
				text = defaultSource.Id.ToString();
				text2 = defaultSource.Name;
				text3 = defaultSource.Owner.Level.ToString();
			}
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(2233611u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Setting default result source failed expectedly, fall back to local sharepoint. Exception : {0}", ex.GetType());
			text = "8413CD39-2156-4E00-B54D-11EFD9ABDB89";
			text2 = null;
			text3 = null;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2233612u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Getting default result source failed, fallback to local sharepoint: {0}", ex2.GetType());
			text = "8413CD39-2156-4E00-B54D-11EFD9ABDB89";
			text2 = null;
			text3 = null;
		}
		return new SourceIdentifier(text, text2, text3);
	}
}
