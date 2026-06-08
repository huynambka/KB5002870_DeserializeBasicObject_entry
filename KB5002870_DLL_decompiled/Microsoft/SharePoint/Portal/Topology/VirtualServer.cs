using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class VirtualServer : TopologyObjectBase
{
	private const string IISADRoot = "IIS://localhost/W3SVC/";

	internal SPWebApplication WebApplication => (SPWebApplication)PersistedObject;

	public string Name
	{
		get
		{
			return ((SPPersistedObject)WebApplication).Name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			((SPPersistedObject)WebApplication).Name = value;
			base.IsDirty = true;
		}
	}

	public SmtpService SmtpService
	{
		get
		{
			if (base.TopologyManager == null)
			{
				throw new InvalidOperationException();
			}
			if ((SPPersistedObject)null == (SPPersistedObject)(object)WebApplication.OutboundMailServiceInstance)
			{
				return null;
			}
			return new SmtpService(base.TopologyManager, WebApplication.OutboundMailServiceInstance);
		}
		set
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			if (value != null)
			{
				WebApplication.OutboundMailServiceInstance = (SPOutboundMailServiceInstance)value.ServiceInstance;
			}
			else
			{
				WebApplication.OutboundMailServiceInstance = null;
			}
			IsDirty = true;
		}
	}

	public Encoding MailEncoding
	{
		get
		{
			Encoding uTF = Encoding.UTF8;
			try
			{
				return Encoding.GetEncoding(WebApplication.OutboundMailCodePage);
			}
			catch (Exception)
			{
				PortalLog.LogStringTag(929593393u, ULSCat.msoulscat_SPS_AdministrationV2, "Invalid e-mail encoding codepage for virtual server {1}. Using utf-8.", base.ID);
				return Encoding.UTF8;
			}
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			WebApplication.OutboundMailCodePage = value.CodePage;
			IsDirty = true;
		}
	}

	public string FromAddress
	{
		get
		{
			return WebApplication.OutboundMailSenderAddress;
		}
		set
		{
			WebApplication.OutboundMailSenderAddress = value;
			base.IsDirty = true;
		}
	}

	public string ReplyToAddress
	{
		get
		{
			return WebApplication.OutboundMailReplyToAddress;
		}
		set
		{
			WebApplication.OutboundMailReplyToAddress = value;
			base.IsDirty = true;
		}
	}

	public DatabaseCollection Databases => new DatabaseCollection(base.TopologyManager, this);

	public PortalSiteCollection PortalSites => new PortalSiteCollection(base.TopologyManager, this);

	public VirtualServer(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		throw new NotSupportedException();
	}

	protected internal VirtualServer(TopologyManager topologyManager, SPWebApplication webApplication)
		: base(topologyManager)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)webApplication)
		{
			throw new ArgumentNullException("webApplication");
		}
		Initialize((SPPersistedObject)(object)webApplication);
	}

	public static Uri GetVirtualServerUrl(string instanceId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		if (instanceId == null)
		{
			throw new ArgumentNullException("instanceId");
		}
		string text = Uri.UriSchemeHttp;
		string text2 = null;
		Uri result = null;
		try
		{
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				ServerManager val = new ServerManager();
				try
				{
					long iisInstanceId = Convert.ToInt64(instanceId);
					Site val2 = ((IEnumerable<Site>)val.Sites).First((Site s) => s.Id == iisInstanceId);
					foreach (Binding item in (ConfigurationElementCollectionBase<Binding>)(object)val2.Bindings)
					{
						if ("http".Equals(item.Protocol))
						{
							text2 = item.BindingInformation;
							text = Uri.UriSchemeHttp;
							break;
						}
						if ("https".Equals(item.Protocol))
						{
							text2 = item.BindingInformation;
							text = Uri.UriSchemeHttps;
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		catch
		{
			throw;
		}
		if (!string.IsNullOrEmpty(text2))
		{
			if (!SPServerBinding.TryParseBinding(text2, out var ipAddress, out var port, out var hostHeader))
			{
				PortalLog.LogStringTag(24499104u, ULSCat.msoulscat_SPS_AdministrationV2, "The IIS server binding can't be parsed, binding: {0}.", text2);
				return null;
			}
			string text3 = hostHeader;
			if (string.IsNullOrEmpty(text3))
			{
				text3 = ipAddress;
				if (string.IsNullOrEmpty(text3))
				{
					text3 = Environment.MachineName;
				}
			}
			result = new Uri(text + Uri.SchemeDelimiter + text3 + ":" + port);
		}
		return result;
	}

	public SPVirtualServer GetSPVirtualServer()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		SPVirtualServer result = null;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)WebApplication)
		{
			result = new SPVirtualServer(WebApplication, (SPUrlZone)0);
		}
		return result;
	}

	internal static ApplicationPool GetApplicationPool(int instanceId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		ApplicationPool applicationPool = null;
		try
		{
			ServerManager val = new ServerManager();
			try
			{
				Site val2 = ((IEnumerable<Site>)val.Sites).First((Site s) => s.Id == instanceId);
				Application val3 = ((ConfigurationElementCollectionBase<Application>)(object)val2.Applications)[0];
				string applicationPoolName = val3.ApplicationPoolName;
				return new ApplicationPool(applicationPoolName);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			PortalLog.LogStringTag(36832800u, ULSCat.msoulscat_SPS_AdministrationV2, "Exception getting the ApplicationPool of the virtual root for IIS_InstanceId={0}. Exception={1}", instanceId, ex.ToString());
			throw;
		}
	}
}
