using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[DataContract]
internal struct TermStoreReference
{
	[DataMember]
	internal Guid Id;

	internal TermStoreReference(Guid id)
	{
		Id = id;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj.GetType() != typeof(TermStoreReference))
		{
			return false;
		}
		return Equals((TermStoreReference)obj);
	}

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}

	public bool Equals(TermStoreReference other)
	{
		return other.Id.Equals(Id);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "TermStoreReference: {0}", new object[1] { Id });
	}
}
