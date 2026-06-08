using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.Office.Audit.Common;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x02000293 RID: 659
	public class RecordSerializer : DisposableBase, IRecordSerializer
	{
		// Token: 0x0600209D RID: 8349 RVA: 0x001D6BFC File Offset: 0x001D4DFC
		static RecordSerializer()
		{
			using (Process currentProcess = Process.GetCurrentProcess())
			{
				RecordSerializer.CurrentProcessId = currentProcess.Id.ToString(CultureInfo.InvariantCulture);
				RecordSerializer.CurrentApplicationName = ((currentProcess.StartInfo != null && currentProcess.StartInfo.EnvironmentVariables != null && currentProcess.StartInfo.EnvironmentVariables.ContainsKey("APP_POOL_ID")) ? string.Join("_", new string[]
				{
					currentProcess.ProcessName,
					currentProcess.StartInfo.EnvironmentVariables["APP_POOL_ID"]
				}) : currentProcess.ProcessName).ToLowerInvariant();
			}
		}

		// Token: 0x0600209E RID: 8350 RVA: 0x001D6CF8 File Offset: 0x001D4EF8
		public RecordSerializer()
			: this(DefaultRecordTypeResolver.Instance)
		{
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x001D6D08 File Offset: 0x001D4F08
		public RecordSerializer(IRecordTypeResolver typeResolver)
		{
			this.typeResolver = typeResolver;
			using (DisposeGuard disposeGuard = default(DisposeGuard))
			{
				this.memoryStream = new MemoryStream();
				disposeGuard.Add<MemoryStream>(this.memoryStream);
				this.streamWriter = new StreamWriter(this.memoryStream);
				disposeGuard.Add<StreamWriter>(this.streamWriter);
				this.streamReader = new StreamReader(this.memoryStream);
				disposeGuard.Add<StreamReader>(this.streamReader);
				disposeGuard.Success();
			}
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x001D6DB4 File Offset: 0x001D4FB4
		public string Write(BaseAuditRecord record)
		{
			record.Validate();
			DataContractJsonSerializer serializer = this.GetSerializer(record.GetType());
			this.streamReader.DiscardBufferedData();
			this.memoryStream.Seek(0L, SeekOrigin.Begin);
			this.memoryStream.SetLength(0L);
			serializer.WriteObject(this.memoryStream, record);
			this.memoryStream.Flush();
			this.memoryStream.Seek(0L, SeekOrigin.Begin);
			return this.streamReader.ReadToEnd();
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x001D6E30 File Offset: 0x001D5030
		internal string SerializeObjectToJson(object serializableObject)
		{
			if (serializableObject == null)
			{
				return null;
			}
			char[] array = new char[1];
			char[] array2 = array;
			DateTimeFormat dateTimeFormat = new DateTimeFormat("yyyyMMdd-HHmmss.fff", CultureInfo.InvariantCulture);
			dateTimeFormat.DateTimeStyles = DateTimeStyles.AdjustToUniversal;
			DataContractJsonSerializerSettings dataContractJsonSerializerSettings = new DataContractJsonSerializerSettings();
			dataContractJsonSerializerSettings.DateTimeFormat = dateTimeFormat;
			dataContractJsonSerializerSettings.UseSimpleDictionaryFormat = true;
			Type type = serializableObject.GetType();
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(type, dataContractJsonSerializerSettings);
			string text = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				dataContractJsonSerializer.WriteObject(memoryStream, serializableObject);
				if (memoryStream.Length > 2147483647L)
				{
					text = Encoding.UTF8.GetString(memoryStream.GetBuffer()).TrimEnd(array2);
				}
				else
				{
					text = Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
				}
			}
			return text;
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x001D6F04 File Offset: 0x001D5104
		public TObject Read<TObject>(string json)
		{
			DataContractJsonSerializer serializer = this.GetSerializer(typeof(TObject));
			return (TObject)((object)this.Read(json, serializer));
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x001D6F30 File Offset: 0x001D5130
		public BaseAuditRecord Read(string json, AuditLogRecordType recordType)
		{
			DataContractJsonSerializer serializer = this.GetSerializer(recordType);
			return (BaseAuditRecord)this.Read(json, serializer);
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x001D6F52 File Offset: 0x001D5152
		protected override void InternalDispose(bool calledFromDispose)
		{
			if (!calledFromDispose)
			{
				return;
			}
			if (this.streamReader != null)
			{
				this.streamReader.Dispose();
			}
			if (this.streamWriter != null)
			{
				this.streamWriter.Dispose();
			}
			if (this.memoryStream != null)
			{
				this.memoryStream.Dispose();
			}
		}

		// Token: 0x060020A5 RID: 8357 RVA: 0x001D6F94 File Offset: 0x001D5194
		private object Read(string json, DataContractJsonSerializer serializer)
		{
			this.streamReader.DiscardBufferedData();
			this.memoryStream.Seek(0L, SeekOrigin.Begin);
			this.memoryStream.SetLength(0L);
			this.streamWriter.Write(json);
			this.streamWriter.Flush();
			this.memoryStream.Seek(0L, SeekOrigin.Begin);
			return serializer.ReadObject(this.memoryStream);
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x001D6FFC File Offset: 0x001D51FC
		private DataContractJsonSerializer GetSerializer(Type recordType)
		{
			DataContractJsonSerializer dataContractJsonSerializer;
			if (!this.serializers.TryGetValue(recordType, out dataContractJsonSerializer))
			{
				dataContractJsonSerializer = new DataContractJsonSerializer(recordType, RecordSerializer.dataContractJsonSerializerSettings);
				this.serializers.Add(recordType, dataContractJsonSerializer);
			}
			return dataContractJsonSerializer;
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x001D7034 File Offset: 0x001D5234
		private DataContractJsonSerializer GetSerializer(AuditLogRecordType recordTypeId)
		{
			Type auditRecordType = this.typeResolver.GetAuditRecordType(recordTypeId);
			return this.GetSerializer(auditRecordType);
		}

		// Token: 0x0400161A RID: 5658
		private static readonly string CurrentProcessId;

		// Token: 0x0400161B RID: 5659
		private static readonly string CurrentApplicationName;

		// Token: 0x0400161C RID: 5660
		private static readonly DataContractJsonSerializerSettings dataContractJsonSerializerSettings = new DataContractJsonSerializerSettings
		{
			IgnoreExtensionDataObject = false,
			MaxItemsInObjectGraph = 1000,
			EmitTypeInformation = EmitTypeInformation.Never,
			DateTimeFormat = new DateTimeFormat("s")
			{
				DateTimeStyles = (DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.AssumeUniversal)
			}
		};

		// Token: 0x0400161D RID: 5661
		private readonly IRecordTypeResolver typeResolver;

		// Token: 0x0400161E RID: 5662
		private readonly MemoryStream memoryStream;

		// Token: 0x0400161F RID: 5663
		private readonly StreamWriter streamWriter;

		// Token: 0x04001620 RID: 5664
		private readonly StreamReader streamReader;

		// Token: 0x04001621 RID: 5665
		private readonly Dictionary<Type, DataContractJsonSerializer> serializers = new Dictionary<Type, DataContractJsonSerializer>(3);
	}
}
