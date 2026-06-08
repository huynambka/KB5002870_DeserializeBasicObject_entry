using System;
using System.Reflection;
using System.Runtime.Remoting;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class O12BusinessDataContentSource : ContentSource
{
	private static string[] bdcProtocols = new string[1] { "bdc" };

	private static IBdcSearchOmHelper _bdcHelper = null;

	private static IBdcSearchOmHelper BdcHelper
	{
		get
		{
			if (_bdcHelper == null)
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				AssemblyName assemblyName = executingAssembly.GetName();
				AssemblyName assemblyName2 = new AssemblyName();
				assemblyName2.Name = "Microsoft.SharePoint.Portal";
				assemblyName2.Version = assemblyName.Version;
				assemblyName2.SetPublicKey(assemblyName.GetPublicKey());
				assemblyName2.CultureInfo = assemblyName.CultureInfo;
				Assembly assembly = Assembly.Load(assemblyName2);
				ObjectHandle objectHandle = Activator.CreateInstanceFrom(assembly.Location, "Microsoft.Office.Server.ApplicationRegistry.MetadataModel.BdcSearchHelper");
				_bdcHelper = (IBdcSearchOmHelper)objectHandle.Unwrap();
			}
			return _bdcHelper;
		}
	}

	public override ContentSourceType Type => ContentSourceType.O12Business;

	internal O12BusinessDataContentSource(ContentSourceCollection parent, string name)
		: base(parent, name)
	{
		base.AllowedProtocols = bdcProtocols;
	}

	internal O12BusinessDataContentSource(ContentSourceCollection parent, ContentSourceInternal settings)
		: base(parent, settings.name)
	{
		RestoreState(settings);
		base.AllowedProtocols = bdcProtocols;
	}

	internal new void RestoreState(ContentSourceInternal settings)
	{
		base.RestoreState(settings);
	}

	internal static void SetBdcThreadContext(string searchAppName)
	{
		BdcHelper.SetBdcThreadContext(searchAppName);
	}

	public static Uri ConstructStartAddress(string sspId, string bdcAppName)
	{
		Uri uri = BdcHelper.BuildStartAddress(sspId, bdcAppName);
		if (uri == null)
		{
			throw new ArgumentException("'" + bdcAppName + "' is not a valid BDC application name.");
		}
		return uri;
	}

	public static void ParseStartAddress(Uri startAddress, out string searchAppName, out string bdcAppName)
	{
		searchAppName = string.Empty;
		bdcAppName = string.Empty;
		BdcHelper.ParseStartAddress(startAddress, out searchAppName, out bdcAppName);
		if (string.IsNullOrEmpty(searchAppName))
		{
			throw new ArgumentException(string.Concat("'", startAddress, "' is not a valid BDC start address."));
		}
	}

	public override void Update()
	{
		base.Parent.Parent.SearchApplication.SearchApi.EditContentSource(base.Id, base.Name, base.Tag, int.MaxValue, int.MaxValue, followDirectories: true, base.StartAddresses.GetStartSeeds(), (base.FullCrawlSchedule == null) ? null : base.FullCrawlSchedule.GetTriggerBytes(), (base.IncrementalCrawlSchedule == null) ? null : base.IncrementalCrawlSchedule.GetTriggerBytes(), (int)base.CrawlPriority, (uint)base.HttpProtocol);
	}
}
