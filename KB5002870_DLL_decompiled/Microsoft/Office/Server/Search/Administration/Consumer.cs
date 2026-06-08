using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class Consumer
{
	internal const string SharedConsumerName = "shared";

	private string name;

	private ConsumerCollection owningCollection;

	private ScopesManager scopesManager;

	internal string Name => name;

	internal SPSite SPSite
	{
		get
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected O, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			if (name == "shared")
			{
				return null;
			}
			Guid guid = new Guid(name);
			SPContext current = SPContext.Current;
			SPUrlZone val = ((current == null || current.Site == null || !object.Equals(current.Site.ID, guid)) ? ((SPUrlZone)0) : current.Site.Zone);
			try
			{
				return new SPSite(guid, val);
			}
			catch (FileNotFoundException)
			{
				throw new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
				{
					StringResourceManager.GetString(LocStringId.SiteCollection_Name),
					guid.ToString("B", CultureInfo.CurrentCulture)
				}));
			}
		}
	}

	internal Uri Url
	{
		get
		{
			SPSite sPSite = SPSite;
			try
			{
				Uri result = null;
				if (sPSite != null)
				{
					result = new Uri(sPSite.Url);
				}
				return result;
			}
			finally
			{
				((IDisposable)sPSite)?.Dispose();
			}
		}
	}

	internal void Delete()
	{
		scopesManager.DeleteConsumer(this);
		owningCollection.Remove(this);
	}

	internal Consumer(string name, ConsumerCollection owningCollection, ScopesManager scopesManager)
	{
		this.name = name;
		this.owningCollection = owningCollection;
		this.scopesManager = scopesManager;
	}

	internal static string GetAsConsumerName(Uri url)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		if (null == url)
		{
			return "shared";
		}
		SPSite val = new SPSite(url.ToString());
		try
		{
			return val.ID.ToString("D");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static string GetAsConsumerName(SPSite site)
	{
		if (site == null)
		{
			return "shared";
		}
		return site.ID.ToString("D");
	}

	internal static SPSite GetAsSite(string consumerName)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		if ("shared" == consumerName)
		{
			return null;
		}
		Guid guid = new Guid(consumerName);
		try
		{
			return new SPSite(guid);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}
}
