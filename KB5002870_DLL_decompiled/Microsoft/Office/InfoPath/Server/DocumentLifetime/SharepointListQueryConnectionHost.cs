using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class SharepointListQueryConnectionHost : SharepointListQueryConnection
{
	private DataAdapterSharepointListQuery _dataAdapter;

	public override string Name => _dataAdapter.Name;

	public override Uri SiteUrl
	{
		get
		{
			Uri siteUrl = null;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
			{
				siteUrl = _dataAdapter.SiteUrl;
			});
			return siteUrl;
		}
	}

	public override bool QueryThisFormOnly => _dataAdapter.QueryThisFormOnly;

	internal SharepointListQueryConnectionHost(DataAdapter dataAdapter)
	{
		_dataAdapter = (DataAdapterSharepointListQuery)dataAdapter;
	}

	public override void Execute()
	{
		OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			_dataAdapter.Execute();
		});
	}

	public override void Execute(XPathNavigator output)
	{
		OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			_dataAdapter.Execute(XPathNavigatorHost.UnWrap(output));
		});
	}
}
