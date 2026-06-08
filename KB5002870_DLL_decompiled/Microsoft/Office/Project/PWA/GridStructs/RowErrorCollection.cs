using System.Collections.Generic;

namespace Microsoft.Office.Project.PWA.GridStructs;

public struct RowErrorCollection
{
	private Dictionary<string, XmlGridError> _colerrors;

	public XmlGridError this[string colid]
	{
		get
		{
			if (_colerrors.ContainsKey(colid))
			{
				return _colerrors[colid];
			}
			return null;
		}
		set
		{
			if (_colerrors.ContainsKey(colid))
			{
				_colerrors[colid] = value;
			}
			else
			{
				_colerrors.Add(colid, value);
			}
		}
	}

	public RowErrorCollection(string colid, XmlGridError err)
	{
		_colerrors = new Dictionary<string, XmlGridError>();
		_colerrors.Add(colid, err);
	}

	public bool Remove(string colid)
	{
		return _colerrors.Remove(colid);
	}

	public Dictionary<string, XmlGridError>.Enumerator GetEnumerator()
	{
		return _colerrors.GetEnumerator();
	}
}
