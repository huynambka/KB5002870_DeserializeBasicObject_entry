using System;
using AbsBlobStore;
using AbsBlobStore.SerializationElements;
using AzureJobs.Messaging;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Queue;

namespace AzureJobs.Configuration;

public class AzureMessageProviderConfig : IEquatable<AzureMessageProviderConfig>
{
	private object _logObject;

	public Uri QueueUri { get; set; }

	public Uri ContainerUri { get; set; }

	public Uri PoisonQueueUri { get; set; }

	public Uri PoisonContainerUri { get; set; }

	public MessageProviderSettings MessageProviderSettings { get; set; }

	public IMessageProvider Provider => new AzureMessageProvider(new CloudQueue(QueueUri), new CloudBlobContainer(ContainerUri), MessageProviderSettings);

	public IMessageProvider PoisonProvider => new AzureMessageProvider(new CloudQueue(PoisonQueueUri), new CloudBlobContainer(PoisonContainerUri), MessageProviderSettings);

	public object LogObject => _logObject ?? (_logObject = new
	{
		QueueUri = QueueUri.ForLog(),
		ContainerUri = ContainerUri.ForLog(),
		PoisonQueueUri = PoisonQueueUri.ForLog(),
		PoisonContainerUri = PoisonContainerUri.ForLog(),
		MessageProviderSettings = MessageProviderSettings
	});

	public AzureMessageProviderConfig(Uri queue, Uri container, Uri poisonQueue, Uri poisonContainer, MessageProviderSettings settings)
	{
		QueueUri = queue;
		ContainerUri = container;
		PoisonQueueUri = poisonQueue;
		PoisonContainerUri = poisonContainer;
		MessageProviderSettings = settings;
	}

	public bool Equals(AzureMessageProviderConfig other)
	{
		if (other != null && QueueUri.Equals(other.QueueUri) && ContainerUri.Equals(other.ContainerUri) && PoisonQueueUri.Equals(other.PoisonQueueUri) && PoisonContainerUri.Equals(other.PoisonContainerUri))
		{
			return MessageProviderSettings.Equals(other.MessageProviderSettings);
		}
		return false;
	}

	internal static AzureMessageProviderConfig Deserialize(AzureJobsProviderElement element)
	{
		MessageProviderSettings settings = null;
		foreach (SerializationElement child in element.Children)
		{
			if (child is AzureJobsMessageProviderSettingsElement element2)
			{
				settings = MessageProviderSettings.Deserialize(element2);
			}
		}
		return new AzureMessageProviderConfig(new Uri(element.QueueUri), new Uri(element.ContainerUri), new Uri(element.PoisonQueueUri), new Uri(element.PoisonContainerUri), settings);
	}

	public void Serialize(SerializationWriter writer)
	{
		AzureJobsProviderElement azureJobsProviderElement = new AzureJobsProviderElement();
		azureJobsProviderElement.QueueUri = QueueUri.AbsoluteUri;
		azureJobsProviderElement.ContainerUri = ContainerUri.AbsoluteUri;
		azureJobsProviderElement.PoisonQueueUri = PoisonQueueUri.AbsoluteUri;
		azureJobsProviderElement.PoisonContainerUri = PoisonContainerUri.AbsoluteUri;
		SerializationElement element = azureJobsProviderElement;
		writer.WriteStart(element);
		MessageProviderSettings.Serialize(writer);
		writer.WriteEnd(element);
	}
}
