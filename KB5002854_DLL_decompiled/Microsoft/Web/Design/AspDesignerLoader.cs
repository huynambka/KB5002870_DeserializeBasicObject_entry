using System.ComponentModel.Design.Serialization;

namespace Microsoft.Web.Design;

internal class AspDesignerLoader : DesignerLoader
{
	private IDesignerLoaderHost _host;

	public override void BeginLoad(IDesignerLoaderHost host)
	{
		_host = host;
	}

	public override void Dispose()
	{
		_host = null;
	}

	public void OnLoadComplete()
	{
		_host.EndLoad(null, successful: true, null);
	}
}
