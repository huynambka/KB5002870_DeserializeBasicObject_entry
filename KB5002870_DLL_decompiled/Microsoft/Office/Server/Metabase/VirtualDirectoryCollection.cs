using System.Collections;
using System.Collections.Generic;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Server.Metabase;

internal class VirtualDirectoryCollection<T> : IEnumerable<T>, IEnumerable where T : VirtualDirectory, new()
{
	private ApplicationCollection m_Applications;

	public T this[string path]
	{
		get
		{
			T result = null;
			Application val = m_Applications[path];
			if (val != null)
			{
				result = new T
				{
					InternalApplication = val
				};
			}
			return result;
		}
	}

	internal VirtualDirectoryCollection(ApplicationCollection applications)
	{
		m_Applications = applications;
	}

	public virtual IEnumerator<T> GetEnumerator()
	{
		foreach (Application currentApplication in (ConfigurationElementCollectionBase<Application>)(object)m_Applications)
		{
			yield return new T
			{
				InternalApplication = currentApplication
			};
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<T>)this).GetEnumerator();
	}
}
