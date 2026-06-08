using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPObjectFactory : ISPObjectFactory
{
	internal static readonly Guid VroomXGeoKillSwitch_SPObjectFactory;

	public static ISPObjectFactory Instance { get; internal set; }

	public ProxyContext CurrentProxyContext
	{
		get
		{
			if (RESTfulOperationContext.Current == null)
			{
				return null;
			}
			return RESTfulOperationContext.Current.ProxyContext;
		}
	}

	public RESTfulQuery CurrentQuery
	{
		get
		{
			if (RESTfulOperationContext.Current == null)
			{
				return null;
			}
			return RESTfulOperationContext.Current.Query;
		}
	}

	public RESTfulQuery CurrentRelativeQuery
	{
		get
		{
			if (RESTfulOperationContext.Current == null)
			{
				return null;
			}
			return RESTfulOperationContext.Current.RelativeQuery;
		}
	}

	public IRestRequestProcessor CurrentRestRequestProcessor
	{
		get
		{
			if (RESTfulOperationContext.Current == null)
			{
				return null;
			}
			return RESTfulOperationContext.Current.RequestProcessor as IRestRequestProcessor;
		}
	}

	public ISPSiteWrapper CurrentSite => new SPSiteWrapper(SPContext.Current.Site);

	public ISPWebWrapper CurrentWeb => new SPWebWrapper(SPContext.Current.Web);

	static SPObjectFactory()
	{
		VroomXGeoKillSwitch_SPObjectFactory = Guid.Parse("1AD69335-5A01-4D24-B40F-2885C0E2A2A7");
		Instance = new SPObjectFactory();
	}

	public IAzureTelemetryMonitoredScope GetAzureTelemetryMonitoredScope(string stage)
	{
		return new AzureTelemetryMonitoredScope(stage);
	}

	public ISPReliabilityMonitorWrapper GetReliabilityMonitor(string scenario, uint startTag, uint successTag, uint unexpectedFailureTag)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new SPReliabilityMonitorWrapper(new SPReliabilityMonitor(scenario, startTag, successTag, unexpectedFailureTag, (SPLogType)0, (Dictionary<string, object>)null));
	}

	public ISPSiteWrapper GetSite(Guid id)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		try
		{
			if (!FeatureHelper.Instance.IsKilled(VroomXGeoKillSwitch_SPObjectFactory, "10/20/2017", "VroomXGeoKillSwitch_SPObjectFactory"))
			{
				return new SPSiteWrapper(id);
			}
			return new SPSiteWrapper(new SPSite(id));
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	public ISPSiteWrapper GetSite(string url)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		try
		{
			if (!FeatureHelper.Instance.IsKilled(VroomXGeoKillSwitch_SPObjectFactory, "10/20/2017", "VroomXGeoKillSwitch_SPObjectFactory"))
			{
				return new SPSiteWrapper(url);
			}
			return new SPSiteWrapper(new SPSite(url));
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}
}
