using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Client;

[ClientCallableType(ServerTypeId = "96723ea8-45d5-47b6-909b-8f0a9f6dc98c", CollectionChildItemType = typeof(TypeInformation), CollectionIndexerMethodClientName = "GetByName", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
public sealed class TypeInformationCollection : IEnumerable<TypeInformation>, IEnumerable
{
	private IEnumerable<TypeInformation> m_types;

	private IEnumerable<EdmModelProvider> m_providers;

	private ProxyContext m_proxyContext;

	internal TypeInformationCollection(IEnumerable<TypeInformation> types)
	{
		if (types == null)
		{
			throw new ArgumentNullException("types");
		}
		m_types = types;
	}

	internal TypeInformationCollection(IEnumerable<EdmModelProvider> providers, ProxyContext proxyContext)
	{
		if (providers == null)
		{
			throw new ArgumentNullException("providers");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		m_providers = providers;
		m_proxyContext = proxyContext;
	}

	IEnumerator<TypeInformation> IEnumerable<TypeInformation>.GetEnumerator()
	{
		if (m_types != null)
		{
			foreach (TypeInformation type in m_types)
			{
				yield return type;
			}
			yield break;
		}
		foreach (EdmModelProvider provider in m_providers)
		{
			IEnumerable<TypeInformation> types = provider.GetTypes(m_proxyContext);
			if (types == null)
			{
				continue;
			}
			foreach (TypeInformation item in types)
			{
				yield return item;
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<TypeInformation>)this).GetEnumerator();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public TypeInformation GetByName(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		TypeInformation typeInformation = null;
		if (m_types != null)
		{
			typeInformation = m_types.FirstOrDefault((TypeInformation type) => type.FullName == name);
		}
		else
		{
			foreach (EdmModelProvider provider in m_providers)
			{
				IEnumerable<TypeInformation> types = provider.GetTypes(m_proxyContext);
				if (types != null)
				{
					typeInformation = types.FirstOrDefault((TypeInformation type) => type.FullName == name);
					if (typeInformation != null)
					{
						break;
					}
				}
			}
		}
		if (typeInformation == null)
		{
			throw new ArgumentOutOfRangeException("name");
		}
		return typeInformation;
	}
}
