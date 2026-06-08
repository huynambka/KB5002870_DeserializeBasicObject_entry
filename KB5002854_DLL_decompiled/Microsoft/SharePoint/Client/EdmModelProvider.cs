using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.SharePoint.Client.Rest;

namespace Microsoft.SharePoint.Client;

public abstract class EdmModelProvider
{
	private ProxyContext m_proxyContext;

	private EdmModelUsage m_usage;

	private object m_target;

	internal void Init(ProxyContext proxyContext, EdmModelUsage usage, object target)
	{
		m_proxyContext = proxyContext;
		m_usage = usage;
		m_target = target;
	}

	protected internal abstract IEdmModel GetEdmModel(ProxyContext proxyContext, EdmModelUsage usage);

	protected internal virtual IEdmModel GetEdmModel(ProxyContext proxyContext, EdmModelUsage usage, object target)
	{
		return null;
	}

	protected internal abstract IEnumerable<TypeInformation> GetTypes(ProxyContext proxyContext);

	protected internal virtual IEnumerable<TypeInformation> GetTypes(ProxyContext proxyContext, EdmModelUsage usage, object target)
	{
		return GetTypes(proxyContext);
	}

	protected internal virtual RESTfulODataServiceDocument GetServiceDocument(ProxyContext proxyContext)
	{
		return null;
	}

	protected internal virtual bool TryResolveResource(ProxyContext proxyContext, string pathSegment, out object value)
	{
		value = null;
		return false;
	}

	public static bool TryResolveResourceTypeFromDefaultProvider(ProxyContext proxyContext, Type type, out IEdmType edmType)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		using (proxyContext.ServiceHost.CreateSuppressBlockedServerStubAssemblyCheckScope())
		{
			string text = null;
			ServerStub serverStub = ProxyMap.GetServerStub(type, proxyContext.ServiceHost);
			if (serverStub != null)
			{
				text = serverStub.TargetTypeScriptClientFullName;
			}
			else
			{
				ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(type, proxyContext.ServiceHost);
				if (valueTypeConverter != null)
				{
					text = valueTypeConverter.TargetTypeScriptClientFullName;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				edmType = null;
				return false;
			}
			IEdmModel edmModel = ClientCallableEdmModelBuilder.GetInstance(proxyContext).EdmModel;
			edmType = (IEdmType)(object)ExtensionMethods.FindType(edmModel, text);
			return edmType != null;
		}
	}

	public static bool TryResolveTypeInformationFromDefaultProvider(ProxyContext proxyContext, Type type, out TypeInformation typeInformation)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		using (proxyContext.ServiceHost.CreateSuppressBlockedServerStubAssemblyCheckScope())
		{
			ServerStub serverStub = ProxyMap.GetServerStub(type, proxyContext.ServiceHost);
			if (serverStub != null)
			{
				typeInformation = ApiMetadataBuilder.GetInstance(proxyContext).GetTypeInformation(serverStub);
				return true;
			}
			ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(type, proxyContext.ServiceHost);
			if (valueTypeConverter != null)
			{
				typeInformation = ApiMetadataBuilder.GetInstance(proxyContext).GetTypeInformation(valueTypeConverter);
				return true;
			}
		}
		typeInformation = null;
		return false;
	}
}
