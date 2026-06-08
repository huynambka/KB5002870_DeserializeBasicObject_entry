using System;
using System.ServiceModel;

namespace Microsoft.Office.Web.Common.RequestPipe;

public sealed class SingletonServiceHost : ServiceHost
{
	[ThreadStatic]
	private static string ConfigurationName;

	public static SingletonServiceHost Create(string config, object singleton, params Uri[] addresses)
	{
		ConfigurationName = config;
		return new SingletonServiceHost(singleton, addresses);
	}

	private SingletonServiceHost(object singleton, params Uri[] addresses)
		: base(singleton, addresses)
	{
	}

	protected override void ApplyConfiguration()
	{
		base.Description.ConfigurationName = ConfigurationName;
		base.ApplyConfiguration();
	}
}
