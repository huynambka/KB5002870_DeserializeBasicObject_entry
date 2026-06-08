using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPFileNameGenerator
{
	internal const string DEPLOYMENT_EXTENSION = ".dat";

	internal static readonly char[] MAPPING = new char[16]
	{
		'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
		'A', 'B', 'C', 'D', 'E', 'F'
	};

	private uint m_CurrentFileNumber;

	private string m_CurrentFileName;

	private string m_FileExtension;

	internal SPFileNameGenerator()
		: this(".bak")
	{
	}

	internal SPFileNameGenerator(string fileExtension)
	{
		m_CurrentFileName = GenerateFileName();
		m_FileExtension = fileExtension;
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	internal string NextFileName()
	{
		CheckFileNumber();
		m_CurrentFileName = GenerateFileName();
		m_CurrentFileNumber++;
		return m_CurrentFileName;
	}

	private void CheckFileNumber()
	{
		if (m_CurrentFileNumber == uint.MaxValue)
		{
			throw new FileNotFoundException();
		}
	}

	private string GenerateFileName()
	{
		StringBuilder stringBuilder = new StringBuilder(12, 12);
		uint num = m_CurrentFileNumber;
		uint num2 = (uint)MAPPING.Length;
		for (int i = 0; i < 8; i++)
		{
			stringBuilder.Insert(0, MAPPING[num % num2]);
			num /= num2;
		}
		stringBuilder.Append(m_FileExtension);
		return stringBuilder.ToString();
	}
}
