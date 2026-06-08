using System;
using System.Linq;
using Cobalt;
using Cobalt.Base;
using Cobalt.Base.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Microsoft.SharePoint.Utilities;

internal class CobaltCoauthJsonHelper
{
	public class CobaltCoauthJsonContractResolver : DefaultContractResolver
	{
		private readonly Type[] _typesForToStringConverter;

		private readonly JsonConverter _stringEnumConverter;

		private readonly JsonConverter _toStringJsonConverter;

		public CobaltCoauthJsonContractResolver(JsonConverter stringEnumJsonConverter, JsonConverter toStringJsonConverter)
		{
			_stringEnumConverter = stringEnumJsonConverter;
			_toStringJsonConverter = toStringJsonConverter;
			_typesForToStringConverter = new Type[12]
			{
				typeof(ArrayGuid),
				typeof(Atom),
				typeof(BinaryId),
				typeof(CellId),
				typeof(DataElementId),
				typeof(DiffGram),
				typeof(LockId),
				typeof(Manifest),
				typeof(Range),
				typeof(RangeSet),
				typeof(SerialNumber),
				typeof(SerialNumberRange)
			};
		}

		protected override JsonContract CreateContract(Type objectType)
		{
			JsonContract val = ((DefaultContractResolver)this).CreateContract(objectType);
			if (_typesForToStringConverter.Any((Type t) => t == objectType) || (objectType != null && objectType.BaseType == typeof(Atom)))
			{
				val.Converter = _toStringJsonConverter;
			}
			else if (objectType != null && objectType.BaseType != null && objectType.BaseType.Name == "Enum")
			{
				val.Converter = _stringEnumConverter;
			}
			return val;
		}
	}

	public class ToStringJsonConverter : JsonConverter
	{
		public override bool CanRead => false;

		public override bool CanConvert(Type objectType)
		{
			return true;
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			throw new NotImplementedException("Unnecessary because CanRead is false. The type will skip the converter.");
		}

		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			serializer.Serialize(writer, (object)value.ToString());
		}
	}

	private static readonly JsonSerializerSettings JsonSerializerSettings;

	static CobaltCoauthJsonHelper()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		JsonSerializerSettings val = new JsonSerializerSettings();
		val.Formatting = (Formatting)0;
		val.ContractResolver = (IContractResolver)(object)new CobaltCoauthJsonContractResolver((JsonConverter)new StringEnumConverter(), (JsonConverter)(object)new ToStringJsonConverter());
		JsonSerializerSettings = val;
	}

	public string SerializeRequestInputData(InputData inputData)
	{
		return JsonConvert.SerializeObject((object)inputData, JsonSerializerSettings);
	}

	public string SerializeRequestOutputData(OutputData outputData)
	{
		return JsonConvert.SerializeObject((object)outputData, JsonSerializerSettings);
	}

	public string SerializeObjectData(object data)
	{
		return JsonConvert.SerializeObject(data, JsonSerializerSettings);
	}
}
