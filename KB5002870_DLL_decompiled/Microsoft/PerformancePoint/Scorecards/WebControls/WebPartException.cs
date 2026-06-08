using System;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public static class WebPartException
{
	public static BpmWebPartException CreateException(Exception ex)
	{
		return new BpmWebPartException(ex);
	}

	public static BpmWebPartException UnknownTransformerConfigurationException()
	{
		return new BpmWebPartException(InternalHelper.GetString("WebPart_UnknownTransformerConfigurationException"));
	}

	public static BpmDevException UnknownProviderException()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		return new BpmDevException(InternalHelper.GetString("WebPart_UnknownProviderException"));
	}

	public static BpmDevException UnknownTransformerMessageId(string mappingId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		return new BpmDevException(string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("WebPart_UnknownTransformerMessageId"), new object[1] { mappingId }));
	}

	public static BpmWebPartException InvalidTransformConsumerParameter(string consumerParameterName)
	{
		return new BpmWebPartException(string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("WebPart_InvalidTransformConsumerParameter"), new object[1] { consumerParameterName }));
	}

	public static BpmWebPartException UnknownTransformProviderParameter(string providerParameterName)
	{
		return new BpmWebPartException(string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("WebPart_UnknownTransformProviderParameter"), new object[1] { providerParameterName }));
	}

	public static BpmWebPartException InvalidTransformConsumerParameterType(string parameterName, string transformFullName)
	{
		return new BpmWebPartException(string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("WebPart_InvalidTransformConsumerParameterType"), new object[2] { parameterName, transformFullName }));
	}

	public static BpmWebPartException InvalidTransformProviderParameterType(string parameterName, string transformFullName)
	{
		return new BpmWebPartException(string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("WebPart_InvalidTransformProviderParameterType"), new object[2] { transformFullName, transformFullName }));
	}

	public static BpmWebPartException NoProviderParametersDefined(string webpartName)
	{
		return new BpmWebPartException(string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("WebPart_NoProviderParametersDefined"), new object[1] { webpartName }));
	}

	public static BpmWebPartException BadClientParameterSelectionsSerialization()
	{
		return BadClientParameterSelectionsSerialization(null);
	}

	public static BpmWebPartException BadClientParameterSelectionsSerialization(Exception exception)
	{
		string message = InternalHelper.GetString("WebPart_BadClientParameterSelectionsSerialization");
		if (exception == null)
		{
			return new BpmWebPartException(message);
		}
		return new BpmWebPartException(message, exception);
	}

	public static BpmWebPartException BadClientViewStateSerialization()
	{
		return BadClientViewStateSerialization(null);
	}

	public static BpmWebPartException BadClientViewStateSerialization(Exception exception)
	{
		string message = InternalHelper.GetString("WebPart_BadClientViewStateSerialization");
		if (exception == null)
		{
			return new BpmWebPartException(message);
		}
		return new BpmWebPartException(message, exception);
	}

	public static BpmWebPartException MissingClientConnectableTransformer(string providerDisplayTitle, string consumerDisplayTitle)
	{
		string message = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("WebPart_MissingClientConnectableTransformer"), new object[2] { providerDisplayTitle, consumerDisplayTitle });
		return new BpmWebPartException(message);
	}

	public static BpmWebPartException InvalidTransformerConfigurationRecord()
	{
		string message = InternalHelper.GetString("WebPart_InvalidTransformerConfigurationRecord");
		return new BpmWebPartException(message);
	}

	public static BpmWebPartException MissingProviderParameter(string providerId, string parameterName)
	{
		string message = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("WebPart_MissingProviderParameter"), new object[2] { providerId, parameterName });
		return new BpmWebPartException(message);
	}

	public static BpmWebPartException MissingVisibilityConnectionTransformer(string providerDisplayTitle, string parameterName)
	{
		string message = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("WebPart_MissingVisibilityConnectionTransformer"), new object[2] { providerDisplayTitle, parameterName });
		return new BpmWebPartException(message);
	}
}
