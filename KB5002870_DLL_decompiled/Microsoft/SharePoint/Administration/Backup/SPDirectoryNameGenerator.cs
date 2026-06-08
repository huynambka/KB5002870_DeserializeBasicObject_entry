using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPDirectoryNameGenerator
{
	private ushort m_CurrentDirectoryNumber;

	private string m_CurrentDirectoryName;

	internal string CurrentDirectoryName
	{
		get
		{
			CheckDirectoryNumber();
			return m_CurrentDirectoryName;
		}
	}

	internal ushort CurrentDirectoryNumber
	{
		get
		{
			if (m_CurrentDirectoryNumber == 0)
			{
				return 0;
			}
			return (ushort)(m_CurrentDirectoryNumber - 1);
		}
	}

	internal SPDirectoryNameGenerator()
	{
		m_CurrentDirectoryName = GenerateDirectoryName();
	}

	internal SPDirectoryNameGenerator(ushort currentNumber)
	{
		m_CurrentDirectoryNumber = currentNumber;
		m_CurrentDirectoryName = GenerateDirectoryName();
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	internal string NextDirectoryName()
	{
		CheckDirectoryNumber();
		m_CurrentDirectoryName = GenerateDirectoryName();
		m_CurrentDirectoryNumber++;
		return m_CurrentDirectoryName;
	}

	private void CheckDirectoryNumber()
	{
		if (m_CurrentDirectoryNumber == ushort.MaxValue)
		{
			throw new DirectoryNotFoundException();
		}
	}

	private string GenerateDirectoryName()
	{
		StringBuilder stringBuilder = new StringBuilder(8, 8);
		ushort num = m_CurrentDirectoryNumber;
		ushort num2 = (ushort)SPFileNameGenerator.MAPPING.Length;
		for (int i = 0; i < 4; i++)
		{
			stringBuilder.Insert(0, SPFileNameGenerator.MAPPING[num % num2]);
			num /= num2;
		}
		stringBuilder.Insert(0, "spbr");
		return stringBuilder.ToString();
	}
}
