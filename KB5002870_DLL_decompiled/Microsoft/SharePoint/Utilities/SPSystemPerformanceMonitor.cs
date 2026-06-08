using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSystemPerformanceMonitor : ISPPerformanceMonitor
{
	private Dictionary<Type, SPDiagnosticDataProvider> m_DiagnosticDataProviders = new Dictionary<Type, SPDiagnosticDataProvider>();

	public abstract string Computer { get; }

	public abstract string DiagnosticData { get; }

	public abstract string Name { get; }

	public abstract string Description { get; }

	public abstract object Value { get; }

	public abstract object LastValue { get; }

	public abstract bool ValueIsExcessive { get; }

	public abstract string RenderValueForWeb();

	internal T GetDiagnosticDataProvider<T>() where T : SPDiagnosticDataProvider
	{
		return m_DiagnosticDataProviders[typeof(T)] as T;
	}

	internal void AddDiagnosticDataProvider(SPDiagnosticDataProvider provider)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider is null");
		}
		m_DiagnosticDataProviders[provider.GetType()] = provider;
	}
}
