using System;
using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public class ContextExtension : IExtension<InstanceContext>
{
	private readonly IList<RequestLocation> requestItemsNotInTrustedLocations;

	private readonly Dictionary<string, object> _items;

	private Dictionary<string, IDisposable> _disposables = new Dictionary<string, IDisposable>();

	public IList<RequestLocation> RequestItemsNotInTrustedLocations => requestItemsNotInTrustedLocations;

	public Dictionary<string, object> Items => _items;

	public Dictionary<string, IDisposable> Disposables => _disposables;

	public static ContextExtension Current
	{
		get
		{
			if (OperationContext.Current != null)
			{
				ContextExtension contextExtension = OperationContext.Current.InstanceContext.Extensions.Find<ContextExtension>();
				if (contextExtension == null)
				{
					contextExtension = new ContextExtension();
					OperationContext.Current.InstanceContext.Extensions.Add(contextExtension);
				}
				return contextExtension;
			}
			return null;
		}
	}

	private ContextExtension()
	{
		requestItemsNotInTrustedLocations = new SynchronizedCollection<RequestLocation>();
		_items = new Dictionary<string, object>();
	}

	public void Attach(InstanceContext owner)
	{
		if (owner != null)
		{
			owner.Closed += delegate(object sender, EventArgs args)
			{
				Detach((InstanceContext)sender);
			};
		}
	}

	public void Detach(InstanceContext owner)
	{
		foreach (KeyValuePair<string, IDisposable> disposable in _disposables)
		{
			disposable.Value.Dispose();
		}
	}
}
