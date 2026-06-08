using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Use SPWebApplication or SPIisSettings instead.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPVirtualServerConfig
{
	private class SPVirtualServerPropertyBagger : SPWebApplicationPropertyBagger
	{
		public SPVirtualServerPropertyBagger(SPVirtualServerConfig config)
			: base(config.GetApplication())
		{
		}

		protected override void UpdateProperties(StringDictionary data)
		{
			base.UpdateProperties(data);
		}
	}

	private SPVirtualServer m_VirtualServer;

	private SPPropertyBag m_Properties;

	public SPVirtualServer VirtualServer => m_VirtualServer;

	public bool SelfServiceSiteCreationEnabled
	{
		get
		{
			string text = Properties["ssc"];
			if (text == null)
			{
				return false;
			}
			return string.Compare(text, "yes", ignoreCase: true, CultureInfo.InvariantCulture) == 0;
		}
		set
		{
			SPSite sPSite = VirtualServer.Sites["/"];
			bool flag = sPSite != null;
			if (value)
			{
				if (!flag)
				{
					throw new SPException(SPResource.GetString("NoRootSiteToEnableSsc"));
				}
				sPSite.ConfirmUsage(fDisableDeadSiteCheck: true);
			}
			else if (flag)
			{
				try
				{
					sPSite.ConfirmUsage(fDisableDeadSiteCheck: false);
				}
				catch (Exception)
				{
				}
			}
			Properties["ssc"] = (value ? "yes" : "no");
		}
	}

	public bool SelfServiceSiteCreationRequireContact
	{
		get
		{
			string text = Properties["ssc-contact"];
			if (text == null)
			{
				return false;
			}
			return string.Compare(text, "yes", ignoreCase: true, CultureInfo.InvariantCulture) == 0;
		}
		set
		{
			Properties["ssc-contact"] = (value ? "yes" : "no");
		}
	}

	[Obsolete("E-Mail Inserts have been removed from WSS V3.")]
	public bool EmailInsertsEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete("E-Mail Inserts have been removed from WSS V3.")]
	public string JobEmailInserts
	{
		get
		{
			return string.Empty;
		}
		set
		{
		}
	}

	[Obsolete("The V2 E-Mail Inserts feature has been removed in V3.  This property always returns an empty string.  Setting this property has no effect.", true)]
	public string PublicFolderUrl
	{
		get
		{
			return string.Empty;
		}
		set
		{
		}
	}

	public string DefaultZoneOutgoingUrl
	{
		get
		{
			return AlternateUrls.GetResponseUrl(SPUrlZone.Default).IncomingUrl;
		}
		set
		{
			if (string.IsNullOrEmpty(value) || !SPAlternateUrl.IsValidUrl(new Uri(value)))
			{
				throw new ArgumentException();
			}
			AlternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Default));
		}
	}

	public string IntranetZoneOutgoingUrl
	{
		get
		{
			return AlternateUrls.GetResponseUrl(SPUrlZone.Intranet).IncomingUrl;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				AlternateUrls.UnsetResponseUrl(SPUrlZone.Intranet);
				return;
			}
			if (!SPAlternateUrl.IsValidUrl(new Uri(value)))
			{
				throw new ArgumentException();
			}
			AlternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Intranet));
		}
	}

	public string InternetZoneOutgoingUrl
	{
		get
		{
			return AlternateUrls.GetResponseUrl(SPUrlZone.Internet).IncomingUrl;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				AlternateUrls.UnsetResponseUrl(SPUrlZone.Internet);
				return;
			}
			if (!SPAlternateUrl.IsValidUrl(new Uri(value)))
			{
				throw new ArgumentException();
			}
			AlternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Internet));
		}
	}

	public string ExtranetZoneOutgoingUrl
	{
		get
		{
			return AlternateUrls.GetResponseUrl(SPUrlZone.Extranet).IncomingUrl;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				AlternateUrls.UnsetResponseUrl(SPUrlZone.Extranet);
				return;
			}
			if (!SPAlternateUrl.IsValidUrl(new Uri(value)))
			{
				throw new ArgumentException();
			}
			AlternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Extranet));
		}
	}

	public string CustomZoneOutgoingUrl
	{
		get
		{
			return AlternateUrls.GetResponseUrl(SPUrlZone.Custom).IncomingUrl;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				AlternateUrls.UnsetResponseUrl(SPUrlZone.Custom);
				return;
			}
			if (!SPAlternateUrl.IsValidUrl(new Uri(value)))
			{
				throw new ArgumentException();
			}
			AlternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Custom));
		}
	}

	[Obsolete("Use V3 style events")]
	public bool EventHandlersEnabled
	{
		get
		{
			string text = Properties["eventhandlersenabled"];
			if (text != null)
			{
				return string.Compare(text, bool.TrueString, ignoreCase: true, CultureInfo.InvariantCulture) == 0;
			}
			return false;
		}
		set
		{
			Properties["eventhandlersenabled"] = (value ? bool.TrueString : bool.FalseString);
		}
	}

	public SPAlternateUrlCollection AlternateUrls => GetApplication().AlternateUrls;

	public SPPrefixCollection Prefixes => GetApplication().Prefixes;

	public SPPropertyBag Properties
	{
		get
		{
			if (m_Properties == null)
			{
				m_Properties = new SPVirtualServerPropertyBagger(this).PropertyBag;
			}
			return m_Properties;
		}
	}

	internal SPVirtualServerConfig(SPVirtualServer virtualServer)
	{
		m_VirtualServer = virtualServer;
	}

	[Obsolete("This method is obsolete.  Please use properties directly.", true)]
	public string ToXmlString()
	{
		return null;
	}

	private SPWebApplication GetApplication()
	{
		return VirtualServer.WebApplication;
	}
}
