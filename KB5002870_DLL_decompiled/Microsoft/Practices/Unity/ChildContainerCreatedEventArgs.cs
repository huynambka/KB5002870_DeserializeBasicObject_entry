using System;

namespace Microsoft.Practices.Unity;

public class ChildContainerCreatedEventArgs : EventArgs
{
	public IUnityContainer ChildContainer => ChildContext.Container;

	public ExtensionContext ChildContext { get; private set; }

	public ChildContainerCreatedEventArgs(ExtensionContext childContext)
	{
		ChildContext = childContext;
	}
}
