using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F89 RID: 8073
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPSolutionFile
	{
		// Token: 0x06013E89 RID: 81545 RVA: 0x007B53DF File Offset: 0x007B35DF
		internal SPSolutionFile(string solutionLocation, string solutionFileDir, string solutionFileName)
		{
			if (solutionLocation == null || solutionFileName == null)
			{
				throw new ArgumentNullException();
			}
			this.solutionLocation = solutionLocation;
			this.solutionFilePath = (string.IsNullOrEmpty(solutionFileDir) ? solutionFileName : Path.Combine(solutionFileDir, solutionFileName));
		}

		// Token: 0x17006018 RID: 24600
		// (get) Token: 0x06013E8A RID: 81546 RVA: 0x007B5412 File Offset: 0x007B3612
		public string Location
		{
			get
			{
				return this.solutionFilePath;
			}
		}

		// Token: 0x06013E8B RID: 81547 RVA: 0x007B541C File Offset: 0x007B361C
		public ReadOnlyCollection<byte> OpenBinary()
		{
			if (this.binary == null)
			{
				string text = Path.Combine(this.solutionLocation, this.solutionFilePath);
				byte[] array;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, array.Length);
				}
				this.binary = new ReadOnlyCollection<byte>(array);
			}
			return this.binary;
		}

		// Token: 0x0400D101 RID: 53505
		private string solutionLocation;

		// Token: 0x0400D102 RID: 53506
		private string solutionFilePath;

		// Token: 0x0400D103 RID: 53507
		private ReadOnlyCollection<byte> binary;
	}
}
