using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class DbDataStreamServer : DataStreamServer
{
	internal struct ReaderColumn
	{
		public string Name;

		public int Ordinal;

		public Type Type;
	}

	private IDataReader reader;

	private StreamWriter sw;

	private ReaderColumn[] columns;

	private bool eos;

	public DbDataStreamServer()
	{
		sw = new StreamWriter(this, Encoding.UTF8);
	}

	protected override void CheckBuffer()
	{
		if (eos)
		{
			return;
		}
		if (reader.Read())
		{
			StringBuilder stringBuilder = new StringBuilder();
			ReaderColumn[] array = columns;
			for (int i = 0; i < array.Length; i++)
			{
				ReaderColumn readerColumn = array[i];
				if (reader.IsDBNull(readerColumn.Ordinal))
				{
					stringBuilder.AppendLine("null");
				}
				else if (readerColumn.Type == typeof(string))
				{
					string text = reader.GetString(readerColumn.Ordinal);
					stringBuilder.AppendLine(text.Length.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(text);
				}
				else if (readerColumn.Type == typeof(byte[]))
				{
					byte[] inArray = reader.GetValue(readerColumn.Ordinal) as byte[];
					stringBuilder.AppendLine(Convert.ToBase64String(inArray));
				}
				else
				{
					stringBuilder.AppendLine(reader.GetValue(readerColumn.Ordinal).ToString());
				}
			}
			sw.Write(stringBuilder.ToString());
			sw.Flush();
		}
		else
		{
			sw.Write("eos");
			eos = true;
			sw.Flush();
		}
	}

	public override void SetStreamData(object[] data, IParameterCollection pc)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		eos = false;
		int num = 0;
		foreach (IParameter item in (IEnumerable<IParameter>)pc)
		{
			if ((int)item.Direction != 1 && typeof(IDataReader).IsAssignableFrom(item.TypeReflector.GetDotNetType(item.GetRootTypeDescriptor())))
			{
				reader = data[num] as IDataReader;
				break;
			}
			num++;
		}
		StringBuilder stringBuilder = new StringBuilder();
		columns = new ReaderColumn[reader.FieldCount];
		stringBuilder.AppendLine(reader.FieldCount.ToString(CultureInfo.InvariantCulture));
		for (int i = 0; i < columns.Length; i++)
		{
			columns[i].Name = reader.GetName(i);
			stringBuilder.AppendLine(columns[i].Name.Length.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(columns[i].Name);
			columns[i].Ordinal = i;
			columns[i].Type = reader.GetFieldType(i);
			stringBuilder.AppendLine(columns[i].Type.FullName.Length.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(columns[i].Type.FullName);
		}
		sw.Write(stringBuilder.ToString());
		sw.Flush();
	}
}
