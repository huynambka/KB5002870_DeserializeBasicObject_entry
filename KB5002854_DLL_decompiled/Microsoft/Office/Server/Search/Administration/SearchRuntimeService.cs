using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.Common.Utils.Registry;
using Microsoft.Ceres.Common.WcfUtils;
using Microsoft.Ceres.HostController.WcfClient;
using Microsoft.Ceres.HostController.WcfTypes;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("91DFFED6-F204-459A-923C-EBA0C214A8EA")]
[LaunchOnBehalfOfPrivilege]
public sealed class SearchRuntimeService : SPWindowsService
{
	internal const string HostControllerNetTcpWcfUrl = "net.tcp://{0}/ceres/hostcontroller/nettcp";

	private const string HostControllerServiceName = "SPSearchHostController";

	[Persisted]
	private string primaryHostURL;

	[Persisted]
	private long primaryRepositoryVersion;

	public override string TypeName => StringResourceManager.GetString(LocStringId.SearchRuntimeService_TypeName_Text);

	public override string Description => StringResourceManager.GetString(LocStringId.SearchRuntimeService_Description_Text);

	public override string DisplayName => StringResourceManager.GetString(LocStringId.SearchRuntimeService_DisplayName_Text);

	public override bool Required => true;

	public string PrimaryHostURL
	{
		get
		{
			if (Uri.TryCreate(primaryHostURL, UriKind.Absolute, out var result))
			{
				SPServer sPServer = SearchAdminUtils.GetSPServer(Guid.Parse(result.Host));
				if ((SPPersistedObject)(object)sPServer != (SPPersistedObject)null)
				{
					UriBuilder uriBuilder = new UriBuilder(result.Scheme, sPServer.Address);
					uriBuilder.Path = result.AbsolutePath;
					return uriBuilder.ToString();
				}
				return null;
			}
			return null;
		}
		set
		{
			Uri uri = new Uri(value);
			SPServer sPServer = SearchAdminUtils.GetSPServer(uri.Host);
			if ((SPPersistedObject)(object)sPServer != (SPPersistedObject)null)
			{
				primaryHostURL = uri.ToString().Replace(uri.Host, ((SPPersistedObject)sPServer).Id.ToString());
				return;
			}
			throw new InvalidOperationException("Unable to find host:" + uri.Host);
		}
	}

	public long PrimaryRepositoryVersion
	{
		get
		{
			return primaryRepositoryVersion;
		}
		internal set
		{
			primaryRepositoryVersion = value;
		}
	}

	static SearchRuntimeService()
	{
		RegistryUtils.ProductName = "Office Server\\16.0\\Search";
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SearchRuntimeService()
	{
	}

	public SearchRuntimeService(string name, SPFarm farm)
		: base(name, farm)
	{
		((SPWindowsService)this).ProcessIdentity.ManagedAccount = null;
		((SPWindowsService)this).ProcessIdentity.CurrentIdentityType = (IdentityType)2;
		SearchSystemConfiguration.ConfigurePortSharingService();
		SearchRuntimeServiceInstance.CreateFirewallRules();
	}

	public override void Unprovision()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		((SPPersistedObject)this).Unprovision();
		if ((int)((SPPersistedObject)this).Status != 1)
		{
			((SPPersistedObject)this).Status = (SPObjectStatus)1;
		}
		((SPPersistedObject)this).Update();
	}

	public override void Delete()
	{
		((SPPersistedObject)this).Unprovision();
		((SPService)this).Delete();
	}

	internal static SearchRuntimeService GetService(SPFarm farm)
	{
		if ((SPPersistedObject)(object)farm == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("farm");
		}
		return ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SearchRuntimeService>("SPSearchHostController");
	}

	internal static bool CompareHostControllerUrls(string url1, string url2)
	{
		return string.Equals(url1, url2, StringComparison.OrdinalIgnoreCase);
	}

	internal WcfHostControllerClient GetHostController(SearchServiceApplication searchApp)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		Uri uri = new Uri(PrimaryHostURL);
		DuplexChannelFactory<IHostController> duplexChannelFactory = WcfClientConfiguration.CreateDefaultChannelFactory(uri, true);
		SharePointServiceConfigurator sharePointServiceConfigurator = new SharePointServiceConfigurator();
		EndpointAddress endpointAddress = ((!((SPPersistedObject)(object)((SPWindowsService)this).ProcessIdentity != (SPPersistedObject)null) || ((SPWindowsService)this).ProcessIdentity.Username == null) ? new EndpointAddress(uri) : new EndpointAddress(uri, EndpointIdentity.CreateUpnIdentity(((SPWindowsService)this).ProcessIdentity.Username)));
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (true)
		{
			WcfHostControllerClient val = null;
			bool flag = true;
			try
			{
				val = new WcfHostControllerClient(duplexChannelFactory, (WcfServiceConfigurator)(object)sharePointServiceConfigurator, endpointAddress, TimeSpan.FromMinutes(1.0));
				IHostController hostController = val.HostController;
				hostController.GetHostInformation();
				flag = false;
				return val;
			}
			catch (CommunicationException)
			{
				if (stopwatch.ElapsedMilliseconds > 60000)
				{
					throw;
				}
				Thread.Sleep(5000);
			}
			finally
			{
				if (val != null && flag)
				{
					val.Dispose();
				}
			}
		}
	}
}
