using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.RequestPipe;

[DataContract]
public struct OutputFormat
{
	[DataMember]
	private Guid _variation;

	public Guid Variation => _variation;

	public OutputFormat(Guid variation)
	{
		_variation = variation;
	}

	public override int GetHashCode()
	{
		return _variation.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		return ((OutputFormat)obj)._variation == _variation;
	}

	public static bool operator ==(OutputFormat left, OutputFormat right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(OutputFormat left, OutputFormat right)
	{
		return !object.Equals(left, right);
	}

	public override string ToString()
	{
		return "_v" + _variation.ToString();
	}
}
