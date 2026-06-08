using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class DbDataStreamClient : IDataStreamClient, IDisposable
{
	internal struct ReaderColumn
	{
		public string Name;

		public int Ordinal;

		public Type Type;
	}

	private class StreamDataReader : IDataReader, IDisposable, IDataRecord
	{
		private StreamReader sr;

		private ReaderColumn[] columns;

		private object[] values;

		private bool didRead;

		private bool didEnd;

		public int Depth
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		public bool IsClosed => didEnd;

		public int RecordsAffected
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		public int FieldCount => columns.Length;

		public object this[string name] => GetValue(GetOrdinal(name));

		public object this[int i] => GetValue(i);

		internal StreamDataReader(StreamReader sr)
		{
			this.sr = sr;
			didRead = false;
			didEnd = false;
			columns = new ReaderColumn[int.Parse(sr.ReadLine(), CultureInfo.InvariantCulture)];
			for (int i = 0; i < columns.Length; i++)
			{
				columns[i].Ordinal = i;
				int num = int.Parse(sr.ReadLine(), CultureInfo.InvariantCulture);
				char[] array = new char[num];
				sr.ReadBlock(array, 0, num);
				columns[i].Name = new string(array);
				num = int.Parse(sr.ReadLine(), CultureInfo.InvariantCulture);
				array = new char[num];
				sr.ReadBlock(array, 0, num);
				columns[i].Type = Type.GetType(new string(array));
			}
			values = new object[columns.Length];
		}

		public void Close()
		{
			sr.Close();
			didEnd = true;
		}

		public DataTable GetSchemaTable()
		{
			throw new NotSupportedException();
		}

		public bool NextResult()
		{
			throw new NotSupportedException();
		}

		public bool Read()
		{
			if (didEnd)
			{
				return false;
			}
			didRead = true;
			ReaderColumn[] array = columns;
			for (int i = 0; i < array.Length; i++)
			{
				ReaderColumn readerColumn = array[i];
				string text = sr.ReadLine();
				if (text == "eos")
				{
					didEnd = true;
					sr.Close();
					return false;
				}
				if (text == "null")
				{
					values[readerColumn.Ordinal] = null;
				}
				else if (readerColumn.Type == typeof(string))
				{
					int num = int.Parse(text, CultureInfo.InvariantCulture);
					char[] array2 = new char[num];
					sr.ReadBlock(array2, 0, num);
					values[readerColumn.Ordinal] = new string(array2);
				}
				else if (readerColumn.Type == typeof(byte[]))
				{
					values[readerColumn.Ordinal] = Convert.FromBase64String(text);
				}
				else
				{
					values[readerColumn.Ordinal] = Convert.ChangeType(text, readerColumn.Type, CultureInfo.InvariantCulture);
				}
			}
			return true;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		public bool GetBoolean(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (bool)values[i];
		}

		public byte GetByte(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (byte)values[i];
		}

		public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			throw new NotSupportedException();
		}

		public char GetChar(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (char)values[i];
		}

		public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
		{
			throw new NotSupportedException();
		}

		public IDataReader GetData(int i)
		{
			throw new NotSupportedException();
		}

		public string GetDataTypeName(int i)
		{
			throw new NotSupportedException();
		}

		public DateTime GetDateTime(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (DateTime)values[i];
		}

		public decimal GetDecimal(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (decimal)values[i];
		}

		public double GetDouble(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (double)values[i];
		}

		public Type GetFieldType(int i)
		{
			return columns[i].Type;
		}

		public float GetFloat(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (float)values[i];
		}

		public Guid GetGuid(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (Guid)values[i];
		}

		public short GetInt16(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (short)values[i];
		}

		public int GetInt32(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (int)values[i];
		}

		public long GetInt64(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (long)values[i];
		}

		public string GetName(int i)
		{
			return columns[i].Name;
		}

		public int GetOrdinal(string name)
		{
			ReaderColumn[] array = columns;
			for (int i = 0; i < array.Length; i++)
			{
				ReaderColumn readerColumn = array[i];
				if (readerColumn.Name == name)
				{
					return readerColumn.Ordinal;
				}
			}
			return -1;
		}

		public string GetString(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return (string)values[i];
		}

		public object GetValue(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return values[i];
		}

		public int GetValues(object[] valuesArray)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			if (valuesArray == null)
			{
				throw new ArgumentNullException("valuesArray");
			}
			Array.Copy(values, valuesArray, values.Length);
			return values.Length;
		}

		public bool IsDBNull(int i)
		{
			if (!didRead || didEnd)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			return values[i] == null;
		}

		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				sr.Dispose();
			}
		}
	}

	private StreamReader sr;

	void IDataStreamClient.SetStream(Stream s)
	{
		sr = new StreamReader(s);
	}

	object[] IDataStreamClient.GetStreamData(IParameterCollection pc)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		object[] array = new object[((IReadOnlyCollection<IParameter>)(object)pc).Count];
		int num = 0;
		foreach (IParameter item in (IEnumerable<IParameter>)pc)
		{
			if ((int)item.Direction != 1 && typeof(IDataReader).IsAssignableFrom(item.TypeReflector.GetDotNetType(item.GetRootTypeDescriptor())))
			{
				array[num] = new StreamDataReader(sr);
				break;
			}
			num++;
		}
		return array;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && sr != null)
		{
			sr.Dispose();
		}
	}
}
