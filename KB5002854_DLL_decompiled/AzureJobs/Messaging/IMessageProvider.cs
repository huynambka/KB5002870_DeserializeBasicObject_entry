using System;
using System.Threading.Tasks;

namespace AzureJobs.Messaging;

public interface IMessageProvider
{
	string Name { get; }

	MessageProviderSettings Settings { get; set; }

	Task<bool> AddMessageAsync(AbstractMessage message, AzureJobsRequestInfo info, TimeSpan? initialVisibilityDelay);

	Task<AbstractMessage> LeaseMessageAsync(AzureJobsRequestInfo info, TimeSpan? checkoutTime);

	Task<bool> DeleteMessageAsync(AbstractMessage message, AzureJobsRequestInfo info);

	Task<bool> ClearAsync(AzureJobsRequestInfo info);

	Task<int> MessageCountAsync(AzureJobsRequestInfo info);

	Task CreateAsync(AzureJobsRequestInfo info);

	Task DeleteAsync(AzureJobsRequestInfo info);

	Task<bool> ExistsAsync(AzureJobsRequestInfo info);
}
