using System;

namespace Microsoft.SharePoint.Client;

internal class ClientObjectListServerStub<T> : ServerStub
{
	protected internal override string TargetTypeScriptClientFullName => "SP.ClientObjectList";

	protected internal override Type CollectionChildItemType => typeof(T);

	protected internal override bool IsClientObjectCollection => true;

	protected override void OnChildItemEnumerated(object obj, object objChild, ProxyContext proxyContext)
	{
		if (objChild is IDisposable disposable)
		{
			disposable.Dispose();
		}
	}
}
