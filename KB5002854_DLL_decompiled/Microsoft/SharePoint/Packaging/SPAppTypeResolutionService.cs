using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging;

internal class SPAppTypeResolutionService : ITypeResolutionService
{
	private Type comparisonComparer;

	public SPAppTypeResolutionService()
	{
		comparisonComparer = Type.GetType("System.Collections.Generic.ComparisonComparer`1[[System.String]]");
	}

	public Assembly GetAssembly(AssemblyName name)
	{
		ThrowNYIException();
		return null;
	}

	public Assembly GetAssembly(AssemblyName name, bool throwOnError)
	{
		ThrowNYIException();
		return null;
	}

	private static void ThrowNYIException()
	{
		ULS.SendTraceTag(35727107u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Method not implemented, this should never be hit.");
		throw new NotImplementedException();
	}

	public string GetPathOfAssembly(AssemblyName name)
	{
		ThrowNYIException();
		return null;
	}

	public Type GetType(string name)
	{
		return GetType(name, throwOnError: true);
	}

	public Type GetType(string name, bool throwOnError)
	{
		if (string.IsNullOrEmpty(name))
		{
			if (throwOnError)
			{
				throw new TypeLoadException("name is null");
			}
			return null;
		}
		Type typeFromHandle = typeof(string);
		if (name == typeFromHandle.AssemblyQualifiedName)
		{
			return typeFromHandle;
		}
		Type typeFromHandle2 = typeof(SortedSet<string>);
		if (name == typeFromHandle2.AssemblyQualifiedName)
		{
			return typeFromHandle2;
		}
		if (comparisonComparer != null && comparisonComparer.AssemblyQualifiedName == name)
		{
			return comparisonComparer;
		}
		if (throwOnError)
		{
			throw new TypeLoadException($"Assembly of type {name} not supported");
		}
		return null;
	}

	public Type GetType(string name, bool throwOnError, bool ignoreCase)
	{
		ThrowNYIException();
		return null;
	}

	public void ReferenceAssembly(AssemblyName name)
	{
		ThrowNYIException();
	}
}
