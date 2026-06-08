using System;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml.XPath;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterListDataProviderHost : SharePointListRWQueryConnection
{
	private DataAdapterListDataProvider _dataAdapter;

	public override string Name => _dataAdapter.Name;

	public override Uri SiteUrl
	{
		get
		{
			string siteUrl = null;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
			{
				siteUrl = _dataAdapter.GetPublicSiteUrl();
			});
			if (string.IsNullOrEmpty(siteUrl))
			{
				return null;
			}
			return new Uri(siteUrl, UriKind.Absolute);
		}
		set
		{
			_dataAdapter.SiteUrl = value.ToString();
		}
	}

	public override string ListId
	{
		get
		{
			string listId = string.Empty;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
			{
				listId = _dataAdapter.GetPublicListId().ToString("D", CultureInfo.InvariantCulture);
			});
			return listId;
		}
		set
		{
			_dataAdapter.ListId = new Guid(value);
		}
	}

	public override string ContentTypeId
	{
		get
		{
			string contentTypeId = string.Empty;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
			{
				contentTypeId = _dataAdapter.GetPublicContentTypeId();
			});
			return contentTypeId;
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_dataAdapter.ContentTypeId = new SPContentTypeId(value);
		}
	}

	internal DataAdapterListDataProviderHost(DataAdapter dataAdapter)
	{
		_dataAdapter = (DataAdapterListDataProvider)dataAdapter;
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
