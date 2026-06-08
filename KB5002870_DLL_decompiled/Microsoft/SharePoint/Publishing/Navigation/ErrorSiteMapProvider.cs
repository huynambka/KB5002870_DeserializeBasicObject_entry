using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ErrorSiteMapProvider : SiteMapProvider
{
	protected class SiteMapProviderErrorInfo
	{
		private SiteMapNode rootNode;

		private SiteMapNode errorNode;

		public SiteMapNode RootNode => rootNode;

		public SiteMapNode ErrorNode => errorNode;

		public SiteMapProviderErrorInfo(SiteMapNode rootNode, SiteMapNode errorNode)
		{
			this.rootNode = rootNode;
			this.errorNode = errorNode;
		}
	}

	private const string HttpContextKeyPrefix = "SiteMapProviderErrorInfo.";

	private readonly long instanceId;

	private static long nextInstanceId = 1000L;

	private SiteMapProviderErrorInfo permanentErrorInfo;

	public long InstanceId => instanceId;

	public bool ShowingErrorNode => GetCurrentErrorInfo() != null;

	public override SiteMapNode CurrentNode
	{
		get
		{
			SiteMapProviderErrorInfo currentErrorInfo = GetCurrentErrorInfo();
			if (currentErrorInfo != null)
			{
				return currentErrorInfo.ErrorNode;
			}
			return base.CurrentNode;
		}
	}

	public override SiteMapNode RootNode
	{
		get
		{
			SiteMapProviderErrorInfo currentErrorInfo = GetCurrentErrorInfo();
			if (currentErrorInfo != null)
			{
				return currentErrorInfo.RootNode;
			}
			return base.RootNode;
		}
	}

	public ErrorSiteMapProvider()
	{
		instanceId = Interlocked.Increment(ref nextInstanceId);
	}

	private static Guid GetCorrelationId()
	{
		SPMonitoredScope current = SPMonitoredScope.Current;
		if (current != null)
		{
			return current.Id;
		}
		return Guid.Empty;
	}

	protected virtual SiteMapProviderErrorInfo ConstructErrorInfoObject(string fullMessage)
	{
		SiteMapNode siteMapNode = new SiteMapNode(this, "error-node");
		siteMapNode.Title = fullMessage;
		siteMapNode.ChildNodes = new SiteMapNodeCollection(0);
		SiteMapNode siteMapNode2 = new SiteMapNode(this, "root-node");
		siteMapNode2.Title = "";
		siteMapNode2.ChildNodes = new SiteMapNodeCollection(1);
		siteMapNode2.ChildNodes.Add(siteMapNode);
		siteMapNode.ParentNode = siteMapNode2;
		return new SiteMapProviderErrorInfo(siteMapNode2, siteMapNode);
	}

	protected SiteMapProviderErrorInfo GetCurrentErrorInfo()
	{
		if (permanentErrorInfo != null)
		{
			return permanentErrorInfo;
		}
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return null;
		}
		string httpContextKey = GetHttpContextKey();
		return current.Items[httpContextKey] as SiteMapProviderErrorInfo;
	}

	public SiteMapNode GetShownErrorNode()
	{
		return GetCurrentErrorInfo()?.ErrorNode;
	}

	public void ShowErrorNodeForThisRequest(string errorMessage)
	{
		ShowErrorNodeInternal(errorMessage, permanent: false);
	}

	public void ShowErrorNodePermanently(string errorMessage)
	{
		ShowErrorNodeInternal(errorMessage, permanent: true);
	}

	private void ShowErrorNodeInternal(string errorMessage, bool permanent)
	{
		if (errorMessage == null)
		{
			throw new ArgumentNullException("errorMessage");
		}
		if (ShowingErrorNode)
		{
			ULS.SendTraceTag(98435u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "ErrorSiteMapProvider: DisplayError() failed because an error has already been registered for the current HTTP request");
			return;
		}
		HttpContext current = HttpContext.Current;
		if (!permanent && current == null)
		{
			ULS.SendTraceTag(98436u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "ErrorSiteMapProvider: Cannot enter the error state because there is no active HTTP context");
			return;
		}
		string text = errorMessage;
		SPWeb val = CommonUtility.TryGetCurrentContextWeb();
		if (val != null && ((SPSecurableObject)val).DoesUserHavePermissions((SPBasePermissions)2))
		{
			text = Resources.GetFormattedString("TaxonomyNavMenuErrorCorrelation", text, GetCorrelationId().ToString());
		}
		SiteMapProviderErrorInfo siteMapProviderErrorInfo = ConstructErrorInfoObject(text);
		ULS.ShipAssertTag(98437u, ULSCat.msoulscat_CMS_Publishing, siteMapProviderErrorInfo != null);
		if (permanent)
		{
			permanentErrorInfo = siteMapProviderErrorInfo;
			return;
		}
		string httpContextKey = GetHttpContextKey();
		current.Items.Add(httpContextKey, siteMapProviderErrorInfo);
	}

	private string GetHttpContextKey()
	{
		return "SiteMapProviderErrorInfo." + instanceId.ToString(CultureInfo.InvariantCulture);
	}

	public override SiteMapNode FindSiteMapNode(string rawUrl)
	{
		return GetCurrentErrorInfo()?.ErrorNode;
	}

	public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
	{
		return null;
	}

	public override SiteMapNode GetParentNode(SiteMapNode node)
	{
		return null;
	}

	protected override SiteMapNode GetRootNodeCore()
	{
		return GetCurrentErrorInfo()?.RootNode;
	}
}
