using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal sealed class InfoPathNameTable : XmlNameTable
{
	private XmlNameTable _readWriteNameTable;

	private XmlNameTable _readOnlyNameTable;

	internal InfoPathNameTable(XmlNameTable readOnly)
	{
		_readOnlyNameTable = readOnly;
		_readWriteNameTable = new NameTable();
	}

	public override string Add(string array)
	{
		string text = _readOnlyNameTable.Get(array);
		if (text == null)
		{
			text = _readWriteNameTable.Add(array);
		}
		return text;
	}

	public override string Add(char[] array, int offset, int length)
	{
		string text = _readOnlyNameTable.Get(array, offset, length);
		if (text == null)
		{
			text = _readWriteNameTable.Add(array, offset, length);
		}
		return text;
	}

	public override string Get(string array)
	{
		string text = _readOnlyNameTable.Get(array);
		if (text == null)
		{
			text = _readWriteNameTable.Get(array);
		}
		return text;
	}

	public override string Get(char[] array, int offset, int length)
	{
		string text = _readOnlyNameTable.Get(array, offset, length);
		if (text == null)
		{
			text = _readWriteNameTable.Get(array, offset, length);
		}
		return text;
	}
}
