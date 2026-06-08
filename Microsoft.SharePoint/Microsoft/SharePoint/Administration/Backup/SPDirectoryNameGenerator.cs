using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CC1 RID: 3265
	internal class SPDirectoryNameGenerator
	{
		// Token: 0x06008C65 RID: 35941 RVA: 0x003DA92C File Offset: 0x003D8B2C
		internal SPDirectoryNameGenerator()
		{
			this.m_CurrentDirectoryName = this.GenerateDirectoryName();
		}

		// Token: 0x06008C66 RID: 35942 RVA: 0x003DA940 File Offset: 0x003D8B40
		internal SPDirectoryNameGenerator(ushort currentNumber)
		{
			this.m_CurrentDirectoryNumber = currentNumber;
			this.m_CurrentDirectoryName = this.GenerateDirectoryName();
		}

		// Token: 0x06008C67 RID: 35943 RVA: 0x003DA95B File Offset: 0x003D8B5B
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal string NextDirectoryName()
		{
			this.CheckDirectoryNumber();
			this.m_CurrentDirectoryName = this.GenerateDirectoryName();
			this.m_CurrentDirectoryNumber += 1;
			return this.m_CurrentDirectoryName;
		}

		// Token: 0x17002A1A RID: 10778
		// (get) Token: 0x06008C68 RID: 35944 RVA: 0x003DA984 File Offset: 0x003D8B84
		internal string CurrentDirectoryName
		{
			get
			{
				this.CheckDirectoryNumber();
				return this.m_CurrentDirectoryName;
			}
		}

		// Token: 0x17002A1B RID: 10779
		// (get) Token: 0x06008C69 RID: 35945 RVA: 0x003DA992 File Offset: 0x003D8B92
		internal ushort CurrentDirectoryNumber
		{
			get
			{
				if (this.m_CurrentDirectoryNumber == 0)
				{
					return 0;
				}
				return this.m_CurrentDirectoryNumber - 1;
			}
		}

		// Token: 0x06008C6A RID: 35946 RVA: 0x003DA9A7 File Offset: 0x003D8BA7
		private void CheckDirectoryNumber()
		{
			if (this.m_CurrentDirectoryNumber == 65535)
			{
				throw new DirectoryNotFoundException();
			}
		}

		// Token: 0x06008C6B RID: 35947 RVA: 0x003DA9BC File Offset: 0x003D8BBC
		private string GenerateDirectoryName()
		{
			StringBuilder stringBuilder = new StringBuilder(8, 8);
			ushort num = this.m_CurrentDirectoryNumber;
			ushort num2 = (ushort)SPFileNameGenerator.MAPPING.Length;
			for (int i = 0; i < 4; i++)
			{
				stringBuilder.Insert(0, SPFileNameGenerator.MAPPING[(int)(num % num2)]);
				num /= num2;
			}
			stringBuilder.Insert(0, "spbr");
			return stringBuilder.ToString();
		}

		// Token: 0x04004E86 RID: 20102
		private ushort m_CurrentDirectoryNumber;

		// Token: 0x04004E87 RID: 20103
		private string m_CurrentDirectoryName;
	}
}
