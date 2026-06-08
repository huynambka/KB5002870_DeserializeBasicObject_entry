using System.Reflection;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

internal class WebDeploymentWrapper
{
	public static string WebDeployAssemblyName = "Microsoft.Web.Deployment";

	public static string WebDeployFullAssemblyName = "Microsoft.Web.Deployment, Version=8.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, processorArchitecture=MSIL";

	private static Assembly _webDeployAssembly;

	public static Assembly WebDeployAssembly
	{
		get
		{
			if (_webDeployAssembly == null)
			{
				_webDeployAssembly = Assembly.Load(WebDeployFullAssemblyName);
			}
			return _webDeployAssembly;
		}
	}
}
