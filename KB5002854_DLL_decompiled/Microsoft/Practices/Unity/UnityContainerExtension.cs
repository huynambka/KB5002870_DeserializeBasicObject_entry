using System;

namespace Microsoft.Practices.Unity;

public abstract class UnityContainerExtension : IUnityContainerExtensionConfigurator
{
	private IUnityContainer container;

	private ExtensionContext context;

	public IUnityContainer Container => container;

	protected ExtensionContext Context => context;

	public void InitializeExtension(ExtensionContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		container = context.Container;
		this.context = context;
		Initialize();
	}

	protected abstract void Initialize();

	public virtual void Remove()
	{
	}
}
