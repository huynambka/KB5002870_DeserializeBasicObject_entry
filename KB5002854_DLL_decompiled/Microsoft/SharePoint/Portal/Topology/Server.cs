using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Server : TopologyObjectBase
{
	private static readonly DateTime EmptyDateTime = DateTime.MaxValue;

	internal SPServer SPServer => (SPServer)PersistedObject;

	public string Name
	{
		get
		{
			return ((SPPersistedObject)SPServer).Name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			try
			{
				new Uri("http://" + value);
			}
			catch (UriFormatException)
			{
				throw new ArgumentException("Format is not valid", "value");
			}
			((SPPersistedObject)SPServer).Name = value;
			IsDirty = true;
		}
	}

	public string Address
	{
		get
		{
			return SPServer.Address;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			try
			{
				new Uri("http://" + value);
			}
			catch (UriFormatException)
			{
				throw new ArgumentException("Format is not valid", "value");
			}
			SPServer.Address = value;
			IsDirty = true;
		}
	}

	public DateTime Expiration
	{
		get
		{
			return DateTime.MaxValue;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public static Server Current
	{
		get
		{
			Server result = null;
			TopologyManager topologyManager = TopologyManager.Open();
			if (topologyManager != null)
			{
				result = topologyManager.Servers.Current;
			}
			return result;
		}
	}

	public bool IsJobServer => false;

	public DatabaseServiceCollection DatabaseServices => new DatabaseServiceCollection(base.TopologyManager, this);

	public WebServiceCollection WebServices => new WebServiceCollection(base.TopologyManager, this);

	public TeamWebServiceCollection TeamWebServices => new TeamWebServiceCollection(base.TopologyManager, this);

	public UserProfileServiceCollection UserProfileServices => new UserProfileServiceCollection(base.TopologyManager, this);

	public SearchServiceCollection SearchServices => new SearchServiceCollection(base.TopologyManager, this);

	public IndexServiceCollection IndexServices => new IndexServiceCollection(base.TopologyManager, this);

	public DocumentServiceCollection DocumentServices => new DocumentServiceCollection(base.TopologyManager, this);

	public SmtpServiceCollection SmtpServices => new SmtpServiceCollection(base.TopologyManager, this);

	public static DateTime LocalExpiration => DateTime.MaxValue;

	public Server(string address)
		: this(address, address, EmptyDateTime)
	{
	}

	public Server(string name, string address)
		: this(name, address, EmptyDateTime)
	{
	}

	public Server(string name, string address, DateTime licenseExpirationDate)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrEmpty(address))
		{
			throw new ArgumentNullException("address");
		}
		try
		{
			new Uri("http://" + name);
		}
		catch (UriFormatException innerException)
		{
			throw new ArgumentException("Invalid server name.", "name", innerException);
		}
		try
		{
			new Uri("http://" + address);
		}
		catch (UriFormatException innerException2)
		{
			throw new ArgumentException("Invalid server address.", "address", innerException2);
		}
		SPServer val = new SPServer(address);
		((SPPersistedObject)val).Name = name;
		Initialize((SPPersistedObject)(object)val);
		Expiration = licenseExpirationDate;
	}

	protected internal Server(TopologyManager tm, SPServer server)
		: base(tm)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)server)
		{
			throw new ArgumentNullException("server");
		}
		Initialize((SPPersistedObject)(object)server);
	}

	public bool IsServiceActive(Guid serviceClass)
	{
		bool result = false;
		TopologyManager topologyManager = base.TopologyManager;
		if (topologyManager != null && Status == TopologyStatus.Online)
		{
			foreach (Service item in Services(serviceClass))
			{
				if (item.Status == TopologyStatus.Online)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public ServiceCollection Services(Guid serviceClass)
	{
		return new ServiceCollection(base.TopologyManager, serviceClass, this);
	}

	internal static bool IsExpired()
	{
		return Licensing.HasExpired;
	}
}
