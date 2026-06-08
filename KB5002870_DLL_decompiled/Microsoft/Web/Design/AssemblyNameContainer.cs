using System;
using System.Globalization;
using System.Reflection;

namespace Microsoft.Web.Design;

internal class AssemblyNameContainer
{
	private AssemblyName _assemblyName;

	private static readonly Version emptyVersion = new Version(65535, 65535, 65535, 65535);

	internal AssemblyName Name => _assemblyName;

	internal AssemblyNameContainer(AssemblyName assemblyName)
	{
		if (assemblyName.Name.IndexOf(',') != -1)
		{
			_assemblyName = ParseAssemblyName(assemblyName.Name);
			return;
		}
		_assemblyName = (AssemblyName)assemblyName.Clone();
		_assemblyName.CodeBase = null;
	}

	internal AssemblyNameContainer(string name)
	{
		_assemblyName = ParseAssemblyName(name);
	}

	public override bool Equals(object obj)
	{
		if (obj == this)
		{
			return true;
		}
		AssemblyName assemblyName = null;
		AssemblyName assemblyName2 = _assemblyName;
		assemblyName = ((!(obj is AssemblyNameContainer assemblyNameContainer)) ? (obj as AssemblyName) : assemblyNameContainer.Name);
		if (!Equals(assemblyName2, assemblyName))
		{
			return Equals(assemblyName, assemblyName2);
		}
		return true;
	}

	internal static bool Equals(AssemblyName thisName, AssemblyName thatName)
	{
		if (thatName == null || thisName == null)
		{
			return false;
		}
		if (thatName.Name == null || thisName.Name == null)
		{
			return false;
		}
		if (string.Compare(thatName.Name, thisName.Name, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
		{
			return false;
		}
		Version version = thatName.Version;
		if (version != null && version != emptyVersion)
		{
			Version version2 = thisName.Version;
			if (version2 == null)
			{
				return false;
			}
			if (version.Major != version2.Major)
			{
				return false;
			}
			if (version.Minor != version2.Minor)
			{
				return false;
			}
			if (version.Build != version2.Build)
			{
				return false;
			}
		}
		CultureInfo cultureInfo = thatName.CultureInfo;
		if (cultureInfo != null && cultureInfo.Equals(CultureInfo.InvariantCulture))
		{
			CultureInfo cultureInfo2 = thisName.CultureInfo;
			if (cultureInfo2 == null)
			{
				return false;
			}
			while (!cultureInfo.Equals(cultureInfo2))
			{
				cultureInfo2 = cultureInfo2.Parent;
				if (cultureInfo2.Equals(CultureInfo.InvariantCulture))
				{
					return false;
				}
			}
		}
		byte[] publicKeyToken = thatName.GetPublicKeyToken();
		if (publicKeyToken != null && publicKeyToken.Length != 0)
		{
			byte[] publicKeyToken2 = thisName.GetPublicKeyToken();
			if (publicKeyToken2 == null)
			{
				return false;
			}
			if (publicKeyToken.Length != publicKeyToken2.Length)
			{
				return false;
			}
			for (int i = 0; i < publicKeyToken.Length; i++)
			{
				if (publicKeyToken[i] != publicKeyToken2[i])
				{
					return false;
				}
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		return _assemblyName.Name.ToLower(CultureInfo.InvariantCulture).GetHashCode();
	}

	private AssemblyName ParseAssemblyName(string name)
	{
		char[] separator = new char[1] { ',' };
		char[] separator2 = new char[1] { '=' };
		char[] separator3 = new char[1] { '.' };
		string[] array = name.Split(separator);
		AssemblyName assemblyName = new AssemblyName();
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(separator2);
			if (array3.Length == 1)
			{
				assemblyName.Name = array3[0].Trim();
				continue;
			}
			string text2 = array3[0].Trim().ToLower(CultureInfo.InvariantCulture);
			if (text2.Equals("version"))
			{
				string[] array4 = array3[1].Split(separator3);
				int[] array5 = new int[4];
				for (int j = 0; j < array4.Length && j < array5.Length; j++)
				{
					array5[j] = int.Parse(array4[j].Trim(), CultureInfo.InvariantCulture);
				}
				assemblyName.Version = new Version(array5[0], array5[1], array5[2], array5[3]);
			}
			else if (text2.Equals("culture"))
			{
				string text3 = array3[1].Trim();
				if (string.Compare(text3, "neutral", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
				{
					assemblyName.CultureInfo = CultureInfo.InvariantCulture;
				}
				else
				{
					assemblyName.CultureInfo = new CultureInfo(text3);
				}
			}
			else
			{
				if (!text2.Equals("publickeytoken"))
				{
					continue;
				}
				byte[] array6 = new byte[8];
				string text4 = array3[1].Trim();
				if (text4.Length == array6.Length * 2)
				{
					for (int k = 0; k < array6.Length; k++)
					{
						string s = text4.Substring(k * 2, 2);
						array6[k] = byte.Parse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
					}
					assemblyName.SetPublicKeyToken(array6);
				}
			}
		}
		return assemblyName;
	}

	public override string ToString()
	{
		return _assemblyName.FullName;
	}
}
