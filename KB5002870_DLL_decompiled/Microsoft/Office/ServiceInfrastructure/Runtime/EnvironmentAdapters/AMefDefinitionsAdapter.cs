using System.Collections.Generic;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Primitives;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public abstract class AMefDefinitionsAdapter : DefinitionsAdapterBase
{
	private class TypeEqualityComparer<T> : IEqualityComparer<T>
	{
		public bool Equals(T x, T y)
		{
			if ((object)x == (object)y)
			{
				return true;
			}
			if (x == null || y == null)
			{
				return false;
			}
			return x.GetType() == y.GetType();
		}

		public int GetHashCode(T obj)
		{
			return obj?.GetType().GetHashCode() ?? 0;
		}
	}

	protected OsiDefinitions _osiDefinitions;

	private object _loadingInProgressLock = new object();

	protected virtual IEnumerable<ComposablePartCatalog> GetCatalogs()
	{
		return Enumerable.Empty<ComposablePartCatalog>();
	}

	protected virtual IEnumerable<ComposablePartCatalog> GetCatalogs(OfficeServiceType agentType)
	{
		return Enumerable.Empty<ComposablePartCatalog>();
	}

	protected virtual IEnumerable<ComposablePartCatalog> GetCatalogs(DirectoryInfo directory)
	{
		return Enumerable.Empty<ComposablePartCatalog>();
	}

	public override OsiDefinitions GetOsiDefinitions()
	{
		EnsureDefinitionsAreLoaded();
		return _osiDefinitions;
	}

	public override OsiDefinitions GetOsiDefinitions(OfficeServiceType agentType)
	{
		return ReadOsiDefinitions(GetCatalogs(agentType));
	}

	public override OsiDefinitions GetOsiDefinitions(DirectoryInfo directory)
	{
		return ReadOsiDefinitions(GetCatalogs(directory));
	}

	private void EnsureDefinitionsAreLoaded()
	{
		if (_osiDefinitions != null)
		{
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		lock (_loadingInProgressLock)
		{
			if (_osiDefinitions != null)
			{
				return;
			}
			Log.TraceTag(7214942u, (LogCategory)502, Log.Level.Info, "AMefDefinitionsAdapter loading all OsiDefinitions");
			_osiDefinitions = ReadOsiDefinitions(GetCatalogs());
		}
		stopwatch.Stop();
		Log.TraceTag(7477468u, (LogCategory)502, Log.Level.Info, "AMefDefinitionsAdapter EnsureDefinitionsAreLoaded took: {0}", stopwatch.Elapsed);
	}

	private OsiDefinitions ReadOsiDefinitions(IEnumerable<ComposablePartCatalog> catalogs)
	{
		using AggregateCatalog aggregateCatalog = new AggregateCatalog();
		using CompositionContainer container = new CompositionContainer(aggregateCatalog);
		foreach (ComposablePartCatalog catalog in catalogs)
		{
			aggregateCatalog.Catalogs.Add(catalog);
		}
		return ReadOsiDefinitions(container);
	}

	private OsiDefinitions ReadOsiDefinitions(CompositionContainer container)
	{
		List<IOsiPerfCountersDefinition> list = container.GetExportedValues<IOsiPerfCountersDefinition>().Distinct(new TypeEqualityComparer<IOsiPerfCountersDefinition>()).ToList();
		Log.TraceTag(7214944u, (LogCategory)502, Log.Level.Verbose, "AMefDefinitionsAdapter loaded {0} IOsiPerfCountersDefinition types: {1}", list.Count(), string.Join(" ", list.Select((IOsiPerfCountersDefinition x) => x.GetType().Name)));
		List<Microsoft.Office.ServiceInfrastructure.Runtime.Settings.IOsiSettings> list2 = container.GetExportedValues<Microsoft.Office.ServiceInfrastructure.Runtime.Settings.IOsiSettings>().Distinct(new TypeEqualityComparer<Microsoft.Office.ServiceInfrastructure.Runtime.Settings.IOsiSettings>()).ToList();
		Log.TraceTag(7214945u, (LogCategory)502, Log.Level.Verbose, "AMefDefinitionsAdapter loaded {0} IOsiSettings types: {1}", list2.Count(), string.Join(" ", list2.Select((Microsoft.Office.ServiceInfrastructure.Runtime.Settings.IOsiSettings x) => x.GetType().Name)));
		List<IOsiUlsCategoriesDefinition> list3 = container.GetExportedValues<IOsiUlsCategoriesDefinition>().Distinct(new TypeEqualityComparer<IOsiUlsCategoriesDefinition>()).ToList();
		Log.TraceTag(7619141u, (LogCategory)502, Log.Level.Verbose, "AMefDefinitionsAdapter loaded {0} IOsiUlsCategoryDefinition types: {1}", list3.Count(), string.Join(" ", list3.Select((IOsiUlsCategoriesDefinition x) => x.GetType().Name)));
		List<IOsiActivitiesDefinition> list4 = container.GetExportedValues<IOsiActivitiesDefinition>().Distinct(new TypeEqualityComparer<IOsiActivitiesDefinition>()).ToList();
		Log.TraceTag(19019035u, (LogCategory)502, Log.Level.Verbose, "AMefDefinitionsAdapter loaded {0} IOsiActivitiesDefinition types: {1}", list4.Count(), string.Join(" ", list4.Select((IOsiActivitiesDefinition x) => x.GetType().Name)));
		IEnumerable<Assembly> enumerable = list.Select((IOsiPerfCountersDefinition x) => x.GetType().Assembly).Concat(list2.Select((Microsoft.Office.ServiceInfrastructure.Runtime.Settings.IOsiSettings x) => x.GetType().Assembly)).Concat(list3.Select((IOsiUlsCategoriesDefinition x) => x.GetType().Assembly))
			.Concat(list4.Select((IOsiActivitiesDefinition x) => x.GetType().Assembly))
			.Distinct();
		Log.TraceTag(7214946u, (LogCategory)502, Log.Level.Verbose, "AMefDefinitionsAdapter loaded {0} total OsiDefinitions dlls", enumerable.Count());
		return new OsiDefinitions(enumerable, list, list2, list3, list4);
	}
}
