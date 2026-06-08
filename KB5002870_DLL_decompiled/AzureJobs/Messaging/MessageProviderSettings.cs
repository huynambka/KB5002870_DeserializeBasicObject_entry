using System;
using AbsBlobStore;
using AbsBlobStore.SerializationElements;

namespace AzureJobs.Messaging;

public class MessageProviderSettings : IEquatable<MessageProviderSettings>
{
	private object _logObject;

	public bool UseCompressionForSending { get; set; }

	public object LogObject => _logObject ?? (_logObject = new { UseCompressionForSending });

	internal static MessageProviderSettings Deserialize(AzureJobsMessageProviderSettingsElement element)
	{
		MessageProviderSettings messageProviderSettings = new MessageProviderSettings();
		messageProviderSettings.UseCompressionForSending = element.UseCompressionForSending == 1;
		return messageProviderSettings;
	}

	public void Serialize(SerializationWriter writer)
	{
		writer.Write(new AzureJobsMessageProviderSettingsElement
		{
			UseCompressionForSending = (UseCompressionForSending ? 1u : 0u)
		});
	}

	public bool Equals(MessageProviderSettings other)
	{
		if (other != null)
		{
			return UseCompressionForSending.Equals(other.UseCompressionForSending);
		}
		return false;
	}
}
