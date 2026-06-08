using System;
using System.Collections;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

public class NumericFormatsHashtable : ICloneable
{
	private readonly Hashtable _ht = new Hashtable();

	public int Count => _ht.Count;

	[XmlIgnore]
	public NumericFormat this[string memberName] => (NumericFormat)_ht[memberName];

	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[XmlElement("NumericFormat")]
	public NumericFormat[] FormatsArray
	{
		get
		{
			NumericFormat[] array = new NumericFormat[_ht.Count];
			_ht.Values.CopyTo(array, 0);
			return array;
		}
		set
		{
			if (value == null)
			{
				return;
			}
			foreach (NumericFormat numericFormat in value)
			{
				if (numericFormat.MemberName == null)
				{
					numericFormat.MemberName = "default";
				}
				if (!_ht.ContainsKey(numericFormat.MemberName))
				{
					_ht.Add(numericFormat.MemberName, numericFormat);
				}
			}
		}
	}

	public NumericFormat GetOrCreate(string memberName)
	{
		NumericFormat numericFormat = this[memberName];
		if (numericFormat == null)
		{
			numericFormat = new NumericFormat();
			numericFormat.MemberName = memberName;
			Add(numericFormat);
		}
		return numericFormat;
	}

	public void Add(NumericFormat format)
	{
		if (format == null)
		{
			throw new ArgumentNullException("format");
		}
		_ht.Add(format.MemberName, format);
	}

	public void Remove(string memberName)
	{
		_ht.Remove(memberName);
	}

	public bool Exists(string memberName)
	{
		return _ht.ContainsKey(memberName);
	}

	public object Clone()
	{
		NumericFormat[] formatsArray = FormatsArray;
		NumericFormat[] array = new NumericFormat[formatsArray.Length];
		for (int i = 0; i < formatsArray.Length; i++)
		{
			array[i] = (NumericFormat)formatsArray[i].Clone();
		}
		NumericFormatsHashtable numericFormatsHashtable = new NumericFormatsHashtable();
		numericFormatsHashtable.FormatsArray = array;
		return numericFormatsHashtable;
	}
}
