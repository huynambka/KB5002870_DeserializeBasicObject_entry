using System;
using Microsoft.Office.Project.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class WebProjIProjectServerDataReader : WebProjDataReader
{
	private IProjectServerDataReader _reader;

	public int FieldCount => _reader.FieldCount;

	public WebProjIProjectServerDataReader(IProjectServerDataReader reader)
	{
		_reader = reader;
	}

	public bool Read()
	{
		bool flag = _reader.Read();
		if (flag)
		{
			_reader.GetValues(((WebProjGenericDataReader)this)._values);
		}
		return flag;
	}

	public void Close()
	{
		_reader.Close();
	}

	public void CreateValues(int count)
	{
		((WebProjGenericDataReader)this)._values = new object[count];
	}

	public bool NextResult()
	{
		return _reader.NextResult();
	}

	public DateTime GetDateTime(int i)
	{
		DateTime result = DateTime.MinValue;
		if (((WebProjGenericDataReader)this).IsValidData(i))
		{
			result = _reader.GetDateTime(i);
		}
		return result;
	}

	public string GetName(int i)
	{
		return _reader.GetName(i);
	}

	public int GetOrdinal(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return SchedulingDal._invalidOrdinal;
		}
		return _reader.GetOrdinal(name);
	}
}
