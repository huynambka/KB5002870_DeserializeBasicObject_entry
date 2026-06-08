using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal sealed class ElementProxyAssemblySink : IRemoteProxyAssemblySink
{
	private IWebElement _element;

	private IDictionary _requestedAssemblies;

	private string _completeErrorMessage;

	private IRemoteAuthoringService _remoteAuthoringService;

	internal ElementProxyAssemblySink(IWebElement element, IRemoteAuthoringService service)
	{
		_element = element;
		_remoteAuthoringService = service;
		_requestedAssemblies = new Hashtable(AssemblyNameKeyComparer.Comparer);
	}

	internal void AddRequestedAssembly(string assemblyName, string typeName)
	{
		object obj = _requestedAssemblies[assemblyName];
		if (obj == null)
		{
			_requestedAssemblies[assemblyName] = typeName;
			_remoteAuthoringService.RequestProxyAssembly(assemblyName, this);
			return;
		}
		ArrayList arrayList = obj as ArrayList;
		if (arrayList == null)
		{
			arrayList = new ArrayList();
			if (obj is string)
			{
				arrayList.Add(obj);
			}
		}
		arrayList.Add(typeName);
	}

	private void RemoveRequestedAssembly(string assemblyName, string errorMessage)
	{
		_requestedAssemblies.Remove(assemblyName);
		if (_requestedAssemblies.Keys.Count == 0)
		{
			if (errorMessage != null)
			{
				if (_completeErrorMessage != null)
				{
					_completeErrorMessage += string.Format(CultureInfo.InvariantCulture, "{0}: {1}\n", new object[2] { assemblyName, errorMessage });
				}
				else
				{
					_completeErrorMessage = errorMessage;
				}
			}
			if (_completeErrorMessage == null)
			{
				errorMessage = "No assembly found that matches this tag";
			}
		}
		else if (errorMessage != null)
		{
			_completeErrorMessage += string.Format(CultureInfo.InvariantCulture, "{0}: {1}\n", new object[2] { assemblyName, errorMessage });
		}
	}

	private bool CheckAssemblyForType(IRemoteProxyAssembly assembly, string typeName)
	{
		if (assembly.HasProxyType(typeName, ignoreCase: true))
		{
			try
			{
				_element.SetAttribute("__designer:DontRefetch", "true");
				_element.RecreateElementDesigner(keepDesignTimeHtml: true);
			}
			catch (COMException)
			{
			}
			_requestedAssemblies.Clear();
			return true;
		}
		return false;
	}

	void IRemoteProxyAssemblySink.OnAssemblyReady(string assemblyName, IRemoteProxyAssembly assembly)
	{
		IEnumerable enumerable = _requestedAssemblies[assemblyName] as ArrayList;
		if (enumerable != null)
		{
			foreach (string item in enumerable)
			{
				if (CheckAssemblyForType(assembly, item))
				{
					return;
				}
			}
			RemoveRequestedAssembly(assemblyName, null);
		}
		else if (_requestedAssemblies[assemblyName] is string typeName2 && !CheckAssemblyForType(assembly, typeName2))
		{
			RemoveRequestedAssembly(assemblyName, null);
		}
	}

	void IRemoteProxyAssemblySink.OnCreateFailed(string assemblyName, string errorMessage)
	{
		RemoveRequestedAssembly(assemblyName, errorMessage);
	}
}
