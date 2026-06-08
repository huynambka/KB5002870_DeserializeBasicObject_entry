using System;
using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.SharePoint.Client;

public sealed class ClientServiceOperationContext : IExtension<OperationContext>
{
	private OperationContext m_operationContext;

	private List<IDisposable> m_pendingDisposableObjects;

	private bool m_requireFormDigestValidationOnHttpGet = true;

	internal IList<IDisposable> PendingDisposableObjects => m_pendingDisposableObjects;

	public OperationContext OperationContext => m_operationContext;

	public static ClientServiceOperationContext Current
	{
		get
		{
			if (OperationContext.Current == null)
			{
				return null;
			}
			return OperationContext.Current.Extensions.Find<ClientServiceOperationContext>();
		}
	}

	public bool RequireFormDigestValidationOnHttpGet
	{
		get
		{
			return m_requireFormDigestValidationOnHttpGet;
		}
		internal set
		{
			m_requireFormDigestValidationOnHttpGet = value;
		}
	}

	internal ProxyContext ProxyContext { get; set; }

	internal ClientMethodsProcessor ClientMethodsProcessor { get; set; }

	private ClientServiceOperationContext(OperationContext operationContext)
	{
		if (operationContext == null)
		{
			throw new ArgumentNullException("operationContext");
		}
		m_operationContext = operationContext;
		m_pendingDisposableObjects = new List<IDisposable>();
		operationContext.OperationCompleted += OperationContext_OperationCompleted;
	}

	private void OperationContext_OperationCompleted(object sender, EventArgs e)
	{
		IList<IDisposable> list = ReleasePendingDisposableObjectsOwnership();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			IDisposable disposable = list[num];
			if (disposable != null)
			{
				try
				{
					disposable.Dispose();
				}
				catch (Exception e2)
				{
					if (Utility.FIsFatalException(e2))
					{
						throw;
					}
				}
			}
		}
	}

	internal IList<IDisposable> ReleasePendingDisposableObjectsOwnership()
	{
		List<IDisposable> result = new List<IDisposable>(m_pendingDisposableObjects);
		m_pendingDisposableObjects.Clear();
		return result;
	}

	public string GetObjectIdentity(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (ClientMethodsProcessor == null)
		{
			throw new InvalidOperationException();
		}
		return ClientMethodsProcessor.GetObjectIdentity(value);
	}

	public object GetObjectFromObjectIdentity(string identity)
	{
		if (string.IsNullOrEmpty("identity"))
		{
			throw new ArgumentNullException("identity");
		}
		if (ClientMethodsProcessor == null)
		{
			throw new InvalidOperationException();
		}
		return ClientMethodsProcessor.GetObjectFromObjectIdentity(identity);
	}

	internal static void InitCurrent()
	{
		OperationContext current = OperationContext.Current;
		if (current != null && current.Extensions.Find<ClientServiceOperationContext>() == null)
		{
			current.Extensions.Add(new ClientServiceOperationContext(current));
		}
	}

	void IExtension<OperationContext>.Attach(OperationContext owner)
	{
	}

	void IExtension<OperationContext>.Detach(OperationContext owner)
	{
	}
}
