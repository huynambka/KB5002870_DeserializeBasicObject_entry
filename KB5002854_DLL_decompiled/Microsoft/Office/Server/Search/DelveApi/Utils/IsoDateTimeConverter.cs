using System;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.Office.Server.Search.DelveApi.Utils;

internal sealed class IsoDateTimeConverter : DateTimeConverterBase
{
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if ((int)reader.TokenType == 11)
		{
			return default(DateTime);
		}
		try
		{
			if ((int)reader.TokenType == 9)
			{
				return DateTime.Parse((string)reader.Value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
			}
			if ((int)reader.TokenType == 7)
			{
				return new DateTime((long)reader.Value, DateTimeKind.Utc);
			}
			if ((int)reader.TokenType == 16)
			{
				return (DateTime)reader.Value;
			}
		}
		catch (Exception ex)
		{
			throw new JsonSerializationException($"Error converting value {reader.Value} to DateTime", ex);
		}
		throw new JsonSerializationException($"Invalid token type {reader.TokenType} for DateTime");
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (value == null)
		{
			writer.WriteNull();
			return;
		}
		DateFormatHandling dateFormatHandling = writer.DateFormatHandling;
		writer.DateFormatHandling = (DateFormatHandling)0;
		DateTime value2 = (DateTime)value;
		DateTime dateTime = DateTime.SpecifyKind(value2, DateTimeKind.Utc);
		writer.WriteValue(dateTime);
		writer.DateFormatHandling = dateFormatHandling;
	}
}
