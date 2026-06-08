using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Linq.Provider;

namespace Microsoft.SharePoint.Linq;

internal struct FieldRef
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct FieldRefEqualityComparer : IEqualityComparer<FieldRef>
	{
		public bool Equals(FieldRef x, FieldRef y)
		{
			return x.Equals(y);
		}

		public int GetHashCode(FieldRef obj)
		{
			return obj.GetHashCode();
		}
	}

	public static readonly FieldRefEqualityComparer Comparer = default(FieldRefEqualityComparer);

	public string FullyQualifiedName
	{
		get
		{
			if (Path != null)
			{
				return Path + InternalName;
			}
			return InternalName;
		}
	}

	public string Path
	{
		get
		{
			if (!(null != JoinPath))
			{
				return null;
			}
			return JoinPath.Path;
		}
	}

	public JoinPath JoinPath { get; private set; }

	public string InternalName { get; private set; }

	public SPDataFieldType FieldType { get; private set; }

	public bool IsLookupId { get; private set; }

	public FieldRef(JoinPath joinPath, string internalName, SPDataFieldType fieldType, bool isLookupId)
	{
		this = default(FieldRef);
		JoinPath = joinPath;
		InternalName = internalName;
		FieldType = fieldType;
		IsLookupId = isLookupId;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is FieldRef fieldRef))
		{
			return false;
		}
		if (InternalName == fieldRef.InternalName && FieldType == fieldRef.FieldType && IsLookupId == fieldRef.IsLookupId)
		{
			return JoinPath == fieldRef.JoinPath;
		}
		return false;
	}

	public static bool operator ==(FieldRef field1, FieldRef field2)
	{
		if ((object)field1 == null)
		{
			return null == (object)field2;
		}
		return field1.Equals(field2);
	}

	public static bool operator !=(FieldRef field1, FieldRef field2)
	{
		return !(field1 == field2);
	}

	public override int GetHashCode()
	{
		return InternalName.GetHashCode() ^ FieldType.GetHashCode() ^ IsLookupId.GetHashCode() ^ ((!(null == JoinPath)) ? JoinPath.GetHashCode() : 0);
	}

	public override string ToString()
	{
		return FullyQualifiedName;
	}
}
