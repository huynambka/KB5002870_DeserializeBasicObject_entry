using System;
using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Portal;

internal sealed class MicroBlogCtrlFeatureReceiver : SPFeatureReceiver
{
	private const int MySiteHostWebTemplateID = 54;

	private const int MySitePersonalSiteWebTemplateID = 21;

	private const string SpsMySiteMicroBlogCtrlFeatureId = "DFA42479-9531-4BAF-8873-FC65B22C9BD4";

	private const string SpsMySiteMicroBlogListFeatureId = "EA23650B-0340-4708-B465-441A41C37AF7";

	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		Log.InfoTag(2467935u, "FeatureActivated: MicroBlogCtrlFeatureReceiver...");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		try
		{
			if (val == null)
			{
				Log.InfoTag(2467936u, "FeatureActivated: MicroBlogFeatureCtrlReceiver could not resolve the site scope of the activated feature.");
				throw new InvalidOperationException("MicroBlogCtrlFeatureReceiver: Site not found.");
			}
			SPWeb rootWeb = val.RootWeb;
			if (rootWeb == null)
			{
				Log.InfoTag(2467937u, "FeatureActivated: MicroBlogCtrlFeatureReceiver could not resolve the scope of the activated feature to a web.");
				throw new InvalidOperationException("MicroBlogCtrlFeatureReceiver: Web not found.");
			}
			Log.InfoTag(2467938u, "FeatureActivated: MicroBlogCtrlFeatureReceiver Processing request on Site = [" + val.Url.ToString() + "]");
			if (rootWeb.WebTemplateId != 54 && rootWeb.WebTemplateId != 21)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureUnsupportedInCurrentCompatibilityLevel", new object[0]));
			}
			if (rootWeb.WebTemplateId == 54)
			{
				Log.InfoTag(2467939u, "FeatureActivated: MicroBlogCtrlFeatureReceiver activation request on MySiteHostWebTemplateID");
			}
			if (rootWeb.WebTemplateId == 21)
			{
				Log.InfoTag(2467968u, "FeatureActivated: MicroBlogCtrlFeatureReceiver activation request on MySitePersonalSiteWebTemplateID");
			}
			Log.InfoTag(2467969u, "FeatureActivated: MicroBlogCtrlFeatureReceiver Feature Activation on Site = [" + rootWeb.Url.ToString() + "]");
		}
		catch
		{
			Log.InfoTag(2467970u, "FeatureActivated: MicroBlogCtrlFeatureReceiver - Error My Site MicroBlog Control FeatureActivated failed.");
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		Log.InfoTag(2467971u, "FeatureDeactivating: MicroBlogCtrlFeatureReceiver Processing...");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		try
		{
			if (val == null)
			{
				Log.InfoTag(2467972u, "FeatureDeactivating: MicroBlogCtrlFeatureReceiver could not resolve the site scope of the activated feature.");
				throw new InvalidOperationException("MicroBlogCtrlFeatureReceiver: Site not found.");
			}
			SPWeb rootWeb = val.RootWeb;
			if (rootWeb == null)
			{
				Log.InfoTag(2467973u, "FeatureDeactivating: MicroBlogCtrlFeatureReceiver could not resolve the scope of the activated feature to a web or a site.");
				throw new InvalidOperationException("MicroBlogCtrlFeatureReceiver: Web not found.");
			}
			Log.InfoTag(2467974u, "FeatureDeactivating MicroBlogCtrlFeatureReceiver - My Site MicroBlogCtrl Feature DeActivation on Site = [" + rootWeb.Url.ToString() + "]");
		}
		catch
		{
			Log.InfoTag(2467975u, "FeatureDeactivating MicroBlogCtrlFeatureReceiver - Error: My Site MicroBlog Control Feature DeActivation.");
			throw;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
