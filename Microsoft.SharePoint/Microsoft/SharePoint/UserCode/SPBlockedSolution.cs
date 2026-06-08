using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F41 RID: 8001
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBlockedSolution : SPAutoSerializingObject
	{
		// Token: 0x17005F89 RID: 24457
		// (get) Token: 0x06013CDE RID: 81118 RVA: 0x007AE413 File Offset: 0x007AC613
		public string FileName
		{
			get
			{
				return this.fileName;
			}
		}

		// Token: 0x17005F8A RID: 24458
		// (get) Token: 0x06013CDF RID: 81119 RVA: 0x007AE41B File Offset: 0x007AC61B
		public string Signature
		{
			get
			{
				return this.signature;
			}
		}

		// Token: 0x17005F8B RID: 24459
		// (get) Token: 0x06013CE0 RID: 81120 RVA: 0x007AE423 File Offset: 0x007AC623
		public string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x06013CE1 RID: 81121 RVA: 0x007AE42B File Offset: 0x007AC62B
		public SPBlockedSolution()
		{
		}

		// Token: 0x06013CE2 RID: 81122 RVA: 0x007AE434 File Offset: 0x007AC634
		public SPBlockedSolution(string fileName, string signature, string message)
		{
			fileName = Path.GetFileName(fileName);
			if (string.IsNullOrEmpty(fileName))
			{
				throw new ArgumentNullException("fileName");
			}
			string extension = Path.GetExtension(fileName);
			if (!SPUtility.StsCompareStrings(extension, ".wsp"))
			{
				throw new ArgumentException(SPResource.GetString("UserSolutionsFileExtension", new object[] { fileName }));
			}
			if (string.IsNullOrEmpty(signature))
			{
				throw new ArgumentNullException("signature");
			}
			this.fileName = fileName;
			this.signature = signature;
			this.message = message;
		}

		// Token: 0x0400CF51 RID: 53073
		[Persisted]
		private string fileName;

		// Token: 0x0400CF52 RID: 53074
		[Persisted]
		private string signature;

		// Token: 0x0400CF53 RID: 53075
		[Persisted]
		private string message;
	}
}
