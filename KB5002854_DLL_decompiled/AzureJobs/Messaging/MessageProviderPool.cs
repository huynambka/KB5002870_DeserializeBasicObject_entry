using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AzureJobs.Logging;
using Microsoft.Azure.Storage;

namespace AzureJobs.Messaging;

public class MessageProviderPool : IMessageProvider
{
	private readonly IList<IMessageProvider> m_providers;

	private MessageProviderSettings m_settings;

	private static readonly Random m_random = new Random();

	public MessageProviderSettings Settings
	{
		get
		{
			return m_settings;
		}
		set
		{
			m_settings = value;
			foreach (IMessageProvider provider in m_providers)
			{
				provider.Settings = m_settings;
			}
		}
	}

	public string Name => "MessageProviderPool";

	public MessageProviderPool(IEnumerable<IMessageProvider> providers)
	{
		m_providers = providers.ToList();
	}

	public MessageProviderPool(IEnumerable<IMessageProvider> providers, MessageProviderSettings settings)
	{
		m_providers = providers.ToList();
		m_settings = settings;
	}

	public async Task<bool> ClearAsync(AzureJobsRequestInfo info)
	{
		List<Exception> exceptions = new List<Exception>();
		foreach (IMessageProvider provider in m_providers)
		{
			try
			{
				await provider.ClearAsync(info).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception item)
			{
				exceptions.Add(item);
			}
		}
		if (exceptions.Count == 0)
		{
			AzureJobsLog.LogInformational("[ClearPool] {0} [Result={1}] {2}", this, true, info);
			return true;
		}
		AggregateException ex = new AggregateException(exceptions);
		AzureJobsLog.LogException(ex);
		AzureJobsLog.LogCritical("[ClearPool] {0} [Result={1}] {2}", this, false, info);
		throw ex;
	}

	public async Task<int> MessageCountAsync(AzureJobsRequestInfo info)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			int i = 0;
			foreach (IMessageProvider provider in m_providers)
			{
				int num2 = checked(i + await provider.MessageCountAsync(info));
				i = num2;
			}
			AzureJobsLog.LogInformational("[Pool Message Count Request] {0} [MessageCount={1}] {2}", this, i, info);
			return i;
		}
		catch (StorageException ex)
		{
			StorageException exception = ex;
			AzureJobsLog.LogCritical("[Pool Message Count Failed] {0} {1}", this, info);
			AzureJobsLog.LogException((Exception)(object)exception);
			throw;
		}
	}

	public async Task<bool> AddMessageAsync(AbstractMessage message, AzureJobsRequestInfo azureJobsRequestInfo, TimeSpan? initialVisibilityDelay)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			IMessageProvider provider = GetRandomProviderFromPool().Item1;
			await provider.AddMessageAsync(message, azureJobsRequestInfo, initialVisibilityDelay).ConfigureAwait(continueOnCapturedContext: false);
			AzureJobsLog.LogInformational("[AddMessage] {0} [Message={1}] [Result={2}] {3}", this, string.Empty, true, azureJobsRequestInfo);
			return true;
		}
		catch (Exception exception)
		{
			AzureJobsLog.LogCritical("[AddMessage] {0} [Message={1}] [Result={2}] {3}", this, message.Content, false, azureJobsRequestInfo);
			AzureJobsLog.LogException(exception);
			throw;
		}
	}

	public async Task<AbstractMessage> LeaseMessageAsync(AzureJobsRequestInfo azureJobsRequestInfo, TimeSpan? checkoutTime)
	{
		foreach (int i in from x in Enumerable.Range(0, m_providers.Count)
			orderby m_random.Next()
			select x)
		{
			IMessageProvider provider = GetProviderFromPool(i);
			try
			{
				AbstractMessage message = await provider.LeaseMessageAsync(azureJobsRequestInfo, checkoutTime).ConfigureAwait(continueOnCapturedContext: false);
				if (message == null)
				{
					AzureJobsLog.LogInformational("[GetMessage] {0} [Result={1}] {2}", this, false, azureJobsRequestInfo);
					continue;
				}
				TransformMessageWithProviderIndex(message, i);
				AzureJobsLog.LogInformational("[GetMessage] {0} [Result={1}] {2}", this, true, azureJobsRequestInfo);
				return message;
			}
			catch (Exception exception)
			{
				AzureJobsLog.LogCritical("[GetMessage] {0} [Result={1}] {2}", this, false, azureJobsRequestInfo);
				AzureJobsLog.LogException(exception);
			}
		}
		return null;
	}

	public async Task<bool> DeleteMessageAsync(AbstractMessage message, AzureJobsRequestInfo azureJobsRequestInfo)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			IMessageProvider provider = GetProviderFromMessageId(message);
			await provider.DeleteMessageAsync(message, azureJobsRequestInfo).ConfigureAwait(continueOnCapturedContext: false);
			AzureJobsLog.LogInformational("[DeleteMessage] {0} [Message={1}] [Result={2}] {3}", this, string.Empty, true, azureJobsRequestInfo);
			return true;
		}
		catch (Exception exception)
		{
			AzureJobsLog.LogCritical("[DeleteMessage] {0} [Message={1}] [Result={2}] {3}", this, message.Content, false, azureJobsRequestInfo);
			AzureJobsLog.LogException(exception);
			return false;
		}
	}

	public async Task CreateAsync(AzureJobsRequestInfo info)
	{
		List<Exception> exceptions = new List<Exception>();
		foreach (IMessageProvider provider in m_providers)
		{
			try
			{
				await provider.CreateAsync(info).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception item)
			{
				exceptions.Add(item);
			}
		}
		if (exceptions.Count > 0)
		{
			AggregateException exception = new AggregateException(exceptions);
			AzureJobsLog.LogCritical("[Pool Provisioning Failure] Failed to provision pool {0} {1}", this, info);
			AzureJobsLog.LogException(exception);
		}
		AzureJobsLog.LogInformational("[Pool Provisioning Success] Provisioned Pool {0} {1}", this, info);
	}

	public async Task DeleteAsync(AzureJobsRequestInfo info)
	{
		List<Exception> exceptions = new List<Exception>();
		foreach (IMessageProvider provider in m_providers)
		{
			try
			{
				await provider.DeleteAsync(info).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception item)
			{
				exceptions.Add(item);
			}
		}
		if (exceptions.Count > 0)
		{
			AggregateException exception = new AggregateException(exceptions);
			AzureJobsLog.LogCritical("[Pool Delete Failure] Failed to delete pool {0} {1}", this, info);
			AzureJobsLog.LogException(exception);
		}
		AzureJobsLog.LogInformational("[Pool Delete Success] Deleted Pool {0} {1}", this, info);
	}

	public async Task<bool> ExistsAsync(AzureJobsRequestInfo info)
	{
		List<Exception> exceptions = new List<Exception>();
		foreach (IMessageProvider provider in m_providers)
		{
			try
			{
				if (!(await provider.ExistsAsync(info).ConfigureAwait(continueOnCapturedContext: false)))
				{
					AzureJobsLog.LogInformational("[Pool Exists Success] {0} [Exists=false] {1}", this, info);
					return false;
				}
			}
			catch (Exception item)
			{
				exceptions.Add(item);
			}
		}
		if (exceptions.Count > 0)
		{
			AggregateException exception = new AggregateException(exceptions);
			AzureJobsLog.LogCritical("[Pool Exists Failure] Failed to check pool existence {0} {1}", this, info);
			AzureJobsLog.LogException(exception);
		}
		AzureJobsLog.LogInformational("[Pool Exists Success] {0} [Exists=true] {1}", this, info);
		return true;
	}

	private void TransformMessageWithProviderIndex(AbstractMessage message, int index)
	{
		message.MessageId = string.Join(";", index, message.MessageId);
	}

	private IMessageProvider GetProviderFromMessageId(AbstractMessage message)
	{
		string[] array = message.MessageId.Split(";".ToCharArray(), 2);
		message.MessageId = array[1];
		return GetProviderFromPool(Convert.ToInt32(array[0]));
	}

	private Tuple<IMessageProvider, int> GetRandomProviderFromPool()
	{
		try
		{
			int num = m_random.Next(m_providers.Count);
			return new Tuple<IMessageProvider, int>(m_providers[num], num);
		}
		catch (Exception exception)
		{
			AzureJobsLog.LogException(exception);
			throw;
		}
	}

	private IMessageProvider GetProviderFromPool(int index)
	{
		try
		{
			return m_providers[index];
		}
		catch (Exception exception)
		{
			AzureJobsLog.LogException(exception);
			throw;
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[ProviderPool] [ProviderCount={0}]", new object[1] { m_providers.Count });
	}
}
