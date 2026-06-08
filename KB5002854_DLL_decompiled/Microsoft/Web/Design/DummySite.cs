using System;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace Microsoft.Web.Design;

internal class DummySite : ISite, IServiceProvider
{
	private IComponent component;

	private IDesignerHost host;

	private string name;

	public IComponent Component => component;

	public IContainer Container => host.Container;

	public string Name
	{
		get
		{
			if (name == null)
			{
				return string.Empty;
			}
			return name;
		}
		set
		{
			name = value;
		}
	}

	public bool DesignMode => true;

	internal DummySite(IDesignerHost host, IComponent component)
	{
		this.host = host;
		this.component = component;
	}

	public object GetService(Type service)
	{
		return host.GetService(service);
	}
}
