using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x02003765 RID: 14181
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class DbDataStreamServer : DataStreamServer
	{
		// Token: 0x06020D90 RID: 134544 RVA: 0x00B6001E File Offset: 0x00B5E21E
		public DbDataStreamServer()
		{
			this.sw = new StreamWriter(this, Encoding.UTF8);
		}

		// Token: 0x06020D91 RID: 134545 RVA: 0x00B60038 File Offset: 0x00B5E238
		protected override void CheckBuffer()
		{
			if (!this.eos)
			{
				if (this.reader.Read())
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (DbDataStreamServer.ReaderColumn readerColumn in this.columns)
					{
						if (this.reader.IsDBNull(readerColumn.Ordinal))
						{
							stringBuilder.AppendLine("null");
						}
						else if (readerColumn.Type == typeof(string))
						{
							string @string = this.reader.GetString(readerColumn.Ordinal);
							stringBuilder.AppendLine(@string.Length.ToString(CultureInfo.InvariantCulture));
							stringBuilder.Append(@string);
						}
						else if (readerColumn.Type == typeof(byte[]))
						{
							byte[] array2 = this.reader.GetValue(readerColumn.Ordinal) as byte[];
							stringBuilder.AppendLine(Convert.ToBase64String(array2));
						}
						else
						{
							stringBuilder.AppendLine(this.reader.GetValue(readerColumn.Ordinal).ToString());
						}
					}
					this.sw.Write(stringBuilder.ToString());
					this.sw.Flush();
					return;
				}
				this.sw.Write("eos");
				this.eos = true;
				this.sw.Flush();
			}
		}

		// Token: 0x06020D92 RID: 134546 RVA: 0x00B601A8 File Offset: 0x00B5E3A8
		public override void SetStreamData(object[] data, IParameterCollection pc)
		{
			this.eos = false;
			int num = 0;
			foreach (IParameter parameter in pc)
			{
				if (parameter.Direction != DirectionType.In && typeof(IDataReader).IsAssignableFrom(parameter.TypeReflector.GetDotNetType(parameter.GetRootTypeDescriptor())))
				{
					this.reader = data[num] as IDataReader;
					break;
				}
				num++;
			}
			StringBuilder stringBuilder = new StringBuilder();
			this.columns = new DbDataStreamServer.ReaderColumn[this.reader.FieldCount];
			stringBuilder.AppendLine(this.reader.FieldCount.ToString(CultureInfo.InvariantCulture));
			for (int i = 0; i < this.columns.Length; i++)
			{
				this.columns[i].Name = this.reader.GetName(i);
				stringBuilder.AppendLine(this.columns[i].Name.Length.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(this.columns[i].Name);
				this.columns[i].Ordinal = i;
				this.columns[i].Type = this.reader.GetFieldType(i);
				stringBuilder.AppendLine(this.columns[i].Type.FullName.Length.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(this.columns[i].Type.FullName);
			}
			this.sw.Write(stringBuilder.ToString());
			this.sw.Flush();
		}

		// Token: 0x0401AB14 RID: 109332
		private IDataReader reader;

		// Token: 0x0401AB15 RID: 109333
		private StreamWriter sw;

		// Token: 0x0401AB16 RID: 109334
		private DbDataStreamServer.ReaderColumn[] columns;

		// Token: 0x0401AB17 RID: 109335
		private bool eos;

		// Token: 0x02003766 RID: 14182
		internal struct ReaderColumn
		{
			// Token: 0x0401AB18 RID: 109336
			public string Name;

			// Token: 0x0401AB19 RID: 109337
			public int Ordinal;

			// Token: 0x0401AB1A RID: 109338
			public Type Type;
		}
	}
}
