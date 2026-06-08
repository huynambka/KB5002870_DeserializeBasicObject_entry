using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CC2 RID: 3266
	internal class SPFileNameGenerator
	{
		// Token: 0x06008C6C RID: 35948 RVA: 0x003DAA16 File Offset: 0x003D8C16
		internal SPFileNameGenerator()
			: this(".bak")
		{
		}

		// Token: 0x06008C6D RID: 35949 RVA: 0x003DAA23 File Offset: 0x003D8C23
		internal SPFileNameGenerator(string fileExtension)
		{
			this.m_CurrentFileName = this.GenerateFileName();
			this.m_FileExtension = fileExtension;
		}

		// Token: 0x06008C6E RID: 35950 RVA: 0x003DAA3E File Offset: 0x003D8C3E
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal string NextFileName()
		{
			this.CheckFileNumber();
			this.m_CurrentFileName = this.GenerateFileName();
			this.m_CurrentFileNumber += 1U;
			return this.m_CurrentFileName;
		}

		// Token: 0x06008C6F RID: 35951 RVA: 0x003DAA66 File Offset: 0x003D8C66
		private void CheckFileNumber()
		{
			if (this.m_CurrentFileNumber == 4294967295U)
			{
				throw new FileNotFoundException();
			}
		}

		// Token: 0x06008C70 RID: 35952 RVA: 0x003DAA78 File Offset: 0x003D8C78
		private string GenerateFileName()
		{
			StringBuilder stringBuilder = new StringBuilder(12, 12);
			uint num = this.m_CurrentFileNumber;
			uint num2 = (uint)SPFileNameGenerator.MAPPING.Length;
			for (int i = 0; i < 8; i++)
			{
				stringBuilder.Insert(0, SPFileNameGenerator.MAPPING[(int)((UIntPtr)(num % num2))]);
				num /= num2;
			}
			stringBuilder.Append(this.m_FileExtension);
			return stringBuilder.ToString();
		}

		// Token: 0x04004E88 RID: 20104
		internal const string DEPLOYMENT_EXTENSION = ".dat";

		// Token: 0x04004E89 RID: 20105
		internal static readonly char[] MAPPING = new char[]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F'
		};

		// Token: 0x04004E8A RID: 20106
		private uint m_CurrentFileNumber;

		// Token: 0x04004E8B RID: 20107
		private string m_CurrentFileName;

		// Token: 0x04004E8C RID: 20108
		private string m_FileExtension;
	}
}
