using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

[Guid("E48E680B-4DAE-44ec-9DEA-6BDDD137E2D0")]
internal class LinkReplaceTimerJob : SPAllSitesJobDefinition
{
	private const string IsSiteCollectionLocked = "IsSiteCollectionLocked";

	[Persisted]
	private Guid _replaceId;

	private SharePointLinkReplace _spReplace;

	private static readonly ULSCat UlsCategory = ULSCat.msoulscat_WSS_General;

	public override string DisplayName => SPResource.GetString("LinkReplaceTimerJobName");

	public override string Description => SPResource.GetString("LinkReplaceTimerJobDescription");

	public LinkReplaceTimerJob()
	{
	}

	public LinkReplaceTimerJob(string name, SPWebApplication webApp, Guid replaceId)
		: base(name, webApp)
	{
		_replaceId = replaceId;
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		_spReplace = (SharePointLinkReplace)SPFarm.Local.GetObject(_replaceId);
		if (!_spReplace.ShouldSkipContentDatabase(contentDatabase))
		{
			base.Execute(contentDatabase, jobState);
			string strA = jobState["IsSiteCollectionLocked"] as string;
			if (string.Compare(strA, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0)
			{
				throw new SPException(SPResource.GetString("LinkReplaceSiteCollectionLocked"));
			}
		}
	}

	public override void ProcessSite(SPSite site, SPJobState jobState)
	{
		if (site == null)
		{
			return;
		}
		bool flag = true;
		try
		{
			if (site.ReadOnly)
			{
				jobState["IsSiteCollectionLocked"] = bool.TrueString;
				ULS.SendTraceTag(1685206836u, UlsCategory, ULSTraceLevel.Medium, "Skipping Site Collection {0} since it is currently locked.", site.Url);
			}
			flag = site.ReadOnly || _spReplace.ShouldSkipSite(site);
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(1668428664u, UlsCategory, ULSTraceLevel.Verbose, "Skipping site collection {0} due to insufficient permissions.", site.Url);
		}
		catch (SPException ex2)
		{
			ULS.SendTraceTag(1681207925u, UlsCategory, ULSTraceLevel.Verbose, "Skipping site collection {0} due to exception: {1}", site.Url, ex2.Message);
		}
		if (!flag)
		{
			_spReplace.DoReplaceInternal(site);
		}
	}

	public override void Delete()
	{
		if (_spReplace != null)
		{
			_spReplace.Delete();
		}
		base.Delete();
	}
}
