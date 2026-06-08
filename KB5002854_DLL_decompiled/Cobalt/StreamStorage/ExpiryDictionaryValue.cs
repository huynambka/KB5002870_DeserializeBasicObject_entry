using System;

namespace Cobalt.StreamStorage;

public struct ExpiryDictionaryValue : IDiagnosticDumpable
{
	public readonly IStorageObject Object;

	public readonly DateTime Time;

	public static readonly ExpiryDictionaryValue Nil = default(ExpiryDictionaryValue);

	public FormattedString DiagnosticDumpName => "ExpiryDictionaryValue";

	public ExpiryDictionaryValue(IStorageObject obj, DateTime time)
	{
		if (time.Kind != DateTimeKind.Utc)
		{
			throw new ArgumentException("time must be UTC");
		}
		Object = obj;
		Time = time;
	}

	public TStorageObject GetStorageObject<TStorageObject>(bool nullIfWrongType = false) where TStorageObject : class, IStorageObject
	{
		if (Object == null)
		{
			return null;
		}
		TStorageObject val = Object as TStorageObject;
		if (val == null && !nullIfWrongType)
		{
			throw new ErrorExceptionTag(33629143u, ErrorValue.UnexpectedStorageObject);
		}
		return val;
	}

	public bool Equals(ExpiryDictionaryValue other)
	{
		if (object.ReferenceEquals(Object, other.Object))
		{
			return Time == other.Time;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is ExpiryDictionaryValue)
		{
			return Equals((ExpiryDictionaryValue)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((Object != null) ? Object.GetHashCode() : 0) * 397) ^ Time.GetHashCode();
	}

	public static bool operator ==(ExpiryDictionaryValue a, ExpiryDictionaryValue b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(ExpiryDictionaryValue a, ExpiryDictionaryValue b)
	{
		return !a.Equals(b);
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Time", Time);
		diagnosticDumpTable.AddRow("Object", ObjectStorageDiagnosticDump.GetForObject(Object));
		return diagnosticDumpTable;
	}
}
