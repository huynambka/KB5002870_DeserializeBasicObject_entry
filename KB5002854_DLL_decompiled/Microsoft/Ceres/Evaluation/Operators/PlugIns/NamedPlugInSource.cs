using System;
using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

public abstract class NamedPlugInSource<T> : AbstractContainerManaged where T : NamedPlugIn
{
	private sealed class NamedPlugInRegistration<TPlugin> : INamedPlugInRegistration<TPlugin> where TPlugin : NamedPlugIn
	{
		private readonly IList<Pair<Type, Func<TPlugin>>> builders = new List<Pair<Type, Func<TPlugin>>>(1);

		public IEnumerable<Pair<Type, Func<TPlugin>>> PlugIns => builders;

		internal void Add(Type type, Func<TPlugin> builder)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			builders.Add(Pair.Of<Type, Func<TPlugin>>(type, builder));
		}
	}

	private NamedPlugInRegistration<T> plugInRegistration;

	private readonly object builderLock = new object();

	[Exposed]
	public INamedPlugInRegistration<T> PlugInRegistration
	{
		get
		{
			lock (builderLock)
			{
				if (plugInRegistration == null)
				{
					plugInRegistration = new NamedPlugInRegistration<T>();
					AddPlugIns();
				}
				return plugInRegistration;
			}
		}
	}

	protected abstract void AddPlugIns();

	protected void Add(Type type, Func<T> builder)
	{
		plugInRegistration.Add(type, builder);
	}
}
