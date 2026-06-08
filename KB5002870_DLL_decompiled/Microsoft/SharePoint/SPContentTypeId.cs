using System;
using System.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ContentTypeId", ValueObject = true, ServerTypeId = "{DA0F1E90-296F-480e-BC27-CEFE51EFF241}")]
[Serializable]
[SubsetCallableTreatAsExternalType]
public struct SPContentTypeId : IComparable
{
	private const int c_cbGuid = 16;

	private static readonly SPContentTypeId m_emptyId = new SPContentTypeId("0x00C2208B8CE6E1422CADC1C521EAB2A68B");

	private static readonly byte[] m_nullByteArray = null;

	private static readonly SPContentTypeId m_rootId = new SPContentTypeId(m_nullByteArray);

	private byte[] m_rgb;

	private int m_iHash;

	public static SPContentTypeId Empty => m_emptyId;

	internal static SPContentTypeId Root => m_rootId;

	public SPContentTypeId Parent
	{
		get
		{
			int num = 0;
			for (int i = 0; i < Length; i++)
			{
				num = i;
				if (m_rgb[i] == 0)
				{
					i += 16;
				}
			}
			byte[] array = null;
			if (num > 0)
			{
				array = new byte[num];
				Array.Copy(m_rgb, array, num);
			}
			return new SPContentTypeId(array);
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty]
	internal string StringValue => ToString();

	internal int Length
	{
		get
		{
			if (m_rgb != null)
			{
				return m_rgb.Length;
			}
			return 0;
		}
	}

	internal int Generations
	{
		get
		{
			if (m_rgb == null)
			{
				return 0;
			}
			int num = 0;
			int num2 = 0;
			while (num < m_rgb.Length)
			{
				num = ((m_rgb[num] == 0) ? (num + 17) : (num + 1));
				num2++;
			}
			return num2;
		}
	}

	internal bool IsFile => IsChildOf(SPBuiltInContentTypeId.Document);

	internal bool IsFolder => IsChildOf(SPBuiltInContentTypeId.Folder);

	internal bool IsNonDiscussionFolder
	{
		get
		{
			if (IsFolder)
			{
				return !IsChildOf(SPBuiltInContentTypeId.Discussion);
			}
			return false;
		}
	}

	internal bool IsItem
	{
		get
		{
			if (!IsFile)
			{
				return !IsFolder;
			}
			return false;
		}
	}

	internal bool CanBeFileOrFolder
	{
		get
		{
			int length = Parent.Length;
			if (length == 0 || IsChildOf(SPBuiltInContentTypeId.Document) || IsChildOf(SPBuiltInContentTypeId.Folder))
			{
				return true;
			}
			if (length % 17 == 0)
			{
				return Parent.CanBeFileOrFolder;
			}
			return false;
		}
	}

	internal SPContentTypeId(byte[] rgb)
	{
		m_rgb = rgb;
		m_iHash = SPUtility.HexStringFromBytes(m_rgb).GetHashCode();
	}

	public SPContentTypeId(string id)
	{
		if (id == null)
		{
			throw new ArgumentException();
		}
		if (id.Length % 2 != 0)
		{
			throw new ArgumentException();
		}
		char[] array = id.ToCharArray();
		if (array.Length < 2 || array[0] != '0' || array[1] != 'x')
		{
			throw new ArgumentException();
		}
		int num = 2;
		int num2 = (array.Length - num) / 2;
		byte[] array2 = null;
		if (num2 > 0)
		{
			int num3 = 0;
			array2 = new byte[num2];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = (byte)((SPUtility.Hex(array[num]) << 4) | SPUtility.Hex(array[num + 1]));
				num += 2;
				if (num3 > 0)
				{
					num3--;
				}
				else if (array2[i] == 0)
				{
					num3 = 16;
				}
			}
			if (num3 > 0)
			{
				throw new ArgumentException();
			}
		}
		else
		{
			array2 = new byte[0];
		}
		m_rgb = array2;
		m_iHash = SPUtility.HexStringFromBytes(m_rgb).GetHashCode();
	}

	internal SPContentTypeId CreateChild(byte b)
	{
		if (b == 0)
		{
			return CreateChildFromGuid(Guid.NewGuid());
		}
		byte[] array = new byte[Length + 1];
		if (m_rgb != null)
		{
			Array.Copy(m_rgb, array, Length);
		}
		array[Length] = b;
		return new SPContentTypeId(array);
	}

	internal SPContentTypeId CreateChildFromGuid(Guid g)
	{
		byte[] array = new byte[Length + 1 + 16];
		if (m_rgb != null)
		{
			Array.Copy(m_rgb, array, Length);
		}
		array[Length] = 0;
		Array.Copy(g.ToByteArray(), 0, array, Length + 1, 16);
		return new SPContentTypeId(array);
	}

	public bool IsChildOf(SPContentTypeId id)
	{
		if (Length < id.Length)
		{
			return false;
		}
		for (int i = 0; i < id.Length; i++)
		{
			if (id.m_rgb[i] != m_rgb[i])
			{
				return false;
			}
		}
		return true;
	}

	public bool IsParentOf(SPContentTypeId id)
	{
		return id.IsChildOf(this);
	}

	public static SPContentTypeId FindCommonParent(SPContentTypeId id1, SPContentTypeId id2)
	{
		int num = Math.Min(id1.Length, id2.Length);
		for (int i = 0; i < num; i++)
		{
			if (id1.m_rgb[i] != id2.m_rgb[i])
			{
				num = i;
				break;
			}
			if (id1.m_rgb[i] != 0)
			{
				continue;
			}
			int num2 = Math.Min(i + 16 + 1, num);
			for (int j = i + 1; j < num2; j++)
			{
				if (id1.m_rgb[j] != id2.m_rgb[j])
				{
					num = i;
					break;
				}
			}
			i += 16;
		}
		byte[] array = null;
		if (num > 0)
		{
			array = new byte[num];
			Array.Copy(id1.m_rgb, array, num);
		}
		return new SPContentTypeId(array);
	}

	public override string ToString()
	{
		return SPUtility.HexStringFromBytes(m_rgb);
	}

	public override int GetHashCode()
	{
		return m_iHash;
	}

	public int CompareTo(SPContentTypeId id)
	{
		if (object.ReferenceEquals(null, id))
		{
			return 1;
		}
		int num = Math.Min(Length, id.Length);
		for (int i = 0; i < num; i++)
		{
			int num2 = m_rgb[i] - id.m_rgb[i];
			if (num2 != 0)
			{
				return num2;
			}
		}
		return Length - id.Length;
	}

	public override bool Equals(object o)
	{
		if (o == null)
		{
			return false;
		}
		if (!(o is SPContentTypeId))
		{
			return false;
		}
		return CompareTo((SPContentTypeId)o) == 0;
	}

	int IComparable.CompareTo(object o)
	{
		if (!(o is SPContentTypeId))
		{
			throw new ArgumentException();
		}
		return CompareTo((SPContentTypeId)o);
	}

	public static bool operator ==(SPContentTypeId id1, SPContentTypeId id2)
	{
		if (object.ReferenceEquals(null, id1))
		{
			return object.ReferenceEquals(null, id2);
		}
		return id1.CompareTo(id2) == 0;
	}

	public static bool operator <=(SPContentTypeId id1, SPContentTypeId id2)
	{
		if (object.ReferenceEquals(null, id1))
		{
			return true;
		}
		return id1.CompareTo(id2) <= 0;
	}

	public static bool operator >=(SPContentTypeId id1, SPContentTypeId id2)
	{
		if (object.ReferenceEquals(null, id1))
		{
			return object.ReferenceEquals(null, id2);
		}
		return id1.CompareTo(id2) >= 0;
	}

	public static bool operator !=(SPContentTypeId id1, SPContentTypeId id2)
	{
		return !(id1 == id2);
	}

	public static bool operator <(SPContentTypeId id1, SPContentTypeId id2)
	{
		return !(id1 >= id2);
	}

	public static bool operator >(SPContentTypeId id1, SPContentTypeId id2)
	{
		return !(id1 <= id2);
	}

	internal byte[] ToByteArray()
	{
		return m_rgb;
	}

	internal int CountCommonBytes(SPContentTypeId id)
	{
		byte[] rgb = m_rgb;
		byte[] rgb2 = id.m_rgb;
		int i;
		for (i = 0; i < Length && i < id.Length && rgb[i] == rgb2[i]; i++)
		{
		}
		return i;
	}

	public static SPContentTypeId BestMatch(SPContentTypeId contentTypeId, IEnumerable contentTypeIdCollection)
	{
		SPContentTypeId result = Root;
		int num = 0;
		foreach (SPContentTypeId item in contentTypeIdCollection)
		{
			int num2 = item.CountCommonBytes(contentTypeId);
			if (num2 > num)
			{
				result = item;
				num = num2;
			}
			else if (num2 == num && item.Length < result.Length)
			{
				result = item;
			}
		}
		return result;
	}
}
