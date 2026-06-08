using System;
using System.Linq;
using Cobalt;
using Cobalt.Base;
using Cobalt.Base.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010F9 RID: 4345
	internal class CobaltCoauthJsonHelper
	{
		// Token: 0x0600AF00 RID: 44800 RVA: 0x004677C9 File Offset: 0x004659C9
		public string SerializeRequestInputData(InputData inputData)
		{
			return JsonConvert.SerializeObject(inputData, CobaltCoauthJsonHelper.JsonSerializerSettings);
		}

		// Token: 0x0600AF01 RID: 44801 RVA: 0x004677D6 File Offset: 0x004659D6
		public string SerializeRequestOutputData(OutputData outputData)
		{
			return JsonConvert.SerializeObject(outputData, CobaltCoauthJsonHelper.JsonSerializerSettings);
		}

		// Token: 0x0600AF02 RID: 44802 RVA: 0x004677E3 File Offset: 0x004659E3
		public string SerializeObjectData(object data)
		{
			return JsonConvert.SerializeObject(data, CobaltCoauthJsonHelper.JsonSerializerSettings);
		}

		// Token: 0x04006444 RID: 25668
		private static readonly JsonSerializerSettings JsonSerializerSettings = new JsonSerializerSettings
		{
			Formatting = Formatting.None,
			ContractResolver = new CobaltCoauthJsonHelper.CobaltCoauthJsonContractResolver(new StringEnumConverter(), new CobaltCoauthJsonHelper.ToStringJsonConverter())
		};

		// Token: 0x020010FA RID: 4346
		public class CobaltCoauthJsonContractResolver : DefaultContractResolver
		{
			// Token: 0x0600AF04 RID: 44804 RVA: 0x004677F8 File Offset: 0x004659F8
			public CobaltCoauthJsonContractResolver(JsonConverter stringEnumJsonConverter, JsonConverter toStringJsonConverter)
			{
				this._stringEnumConverter = stringEnumJsonConverter;
				this._toStringJsonConverter = toStringJsonConverter;
				this._typesForToStringConverter = new Type[]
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

			// Token: 0x0600AF05 RID: 44805 RVA: 0x004678E0 File Offset: 0x00465AE0
			protected override JsonContract CreateContract(Type objectType)
			{
				JsonContract jsonContract = base.CreateContract(objectType);
				if (this._typesForToStringConverter.Any<Type>((Type t) => t == objectType) || (objectType != null && objectType.BaseType == typeof(Atom)))
				{
					jsonContract.Converter = this._toStringJsonConverter;
				}
				else if (objectType != null && objectType.BaseType != null && objectType.BaseType.Name == "Enum")
				{
					jsonContract.Converter = this._stringEnumConverter;
				}
				return jsonContract;
			}

			// Token: 0x04006445 RID: 25669
			private readonly Type[] _typesForToStringConverter;

			// Token: 0x04006446 RID: 25670
			private readonly JsonConverter _stringEnumConverter;

			// Token: 0x04006447 RID: 25671
			private readonly JsonConverter _toStringJsonConverter;
		}

		// Token: 0x020010FB RID: 4347
		public class ToStringJsonConverter : JsonConverter
		{
			// Token: 0x170034D3 RID: 13523
			// (get) Token: 0x0600AF06 RID: 44806 RVA: 0x004679A2 File Offset: 0x00465BA2
			public override bool CanRead
			{
				get
				{
					return false;
				}
			}

			// Token: 0x0600AF07 RID: 44807 RVA: 0x004679A5 File Offset: 0x00465BA5
			public override bool CanConvert(Type objectType)
			{
				return true;
			}

			// Token: 0x0600AF08 RID: 44808 RVA: 0x004679A8 File Offset: 0x00465BA8
			public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
			{
				throw new NotImplementedException("Unnecessary because CanRead is false. The type will skip the converter.");
			}

			// Token: 0x0600AF09 RID: 44809 RVA: 0x004679B4 File Offset: 0x00465BB4
			public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
			{
				serializer.Serialize(writer, value.ToString());
			}
		}
	}
}
