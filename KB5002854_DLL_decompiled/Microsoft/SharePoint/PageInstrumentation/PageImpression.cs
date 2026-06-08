using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.PageInstrumentation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PageImpression
{
	private PageImpressionManager piMgr;

	private List<PageImpressionWebPart> webParts;

	public Guid PageCorrelationId => ULS.CorrelationGetVisibleID();

	public Guid BasePageCorrelationId { get; protected set; }

	public string ServerUrl { get; set; }

	public string DocumentPath { get; set; }

	public Guid SessionId { get; set; }

	public Guid SiteId { get; set; }

	public Guid WebId { get; set; }

	public DateTime AccessTime { get; set; }

	public List<PageImpressionWebPart> WebParts
	{
		get
		{
			if (webParts == null)
			{
				webParts = new List<PageImpressionWebPart>();
			}
			return webParts;
		}
	}

	internal PageImpression(PageImpressionManager mgr)
	{
		piMgr = mgr;
		AccessTime = DateTime.UtcNow;
		BasePageCorrelationId = ULS.CorrelationGetVisibleID();
	}

	internal PageImpression(PageImpressionManager mgr, Guid basePageCorrelationId)
	{
		piMgr = mgr;
		BasePageCorrelationId = basePageCorrelationId;
		AccessTime = DateTime.UtcNow;
	}

	public bool IsPaging()
	{
		return !object.Equals(BasePageCorrelationId, PageCorrelationId);
	}

	public bool IsLoggingNeeded()
	{
		return WebParts.Count > 0;
	}

	public PageImpressionWebPart AddWebPart(string Id, string webPartType)
	{
		PageImpressionWebPart pageImpressionWebPart = piMgr.CreateWebPart(Id, webPartType);
		WebParts.Add(pageImpressionWebPart);
		return pageImpressionWebPart;
	}

	public void WriteUsage()
	{
	}
}
