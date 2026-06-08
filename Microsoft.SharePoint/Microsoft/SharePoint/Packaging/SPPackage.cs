using System;
using System.IO.Packaging;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D5B RID: 7515
	internal abstract class SPPackage : IDisposable
	{
		// Token: 0x06012962 RID: 76130 RVA: 0x00721ECA File Offset: 0x007200CA
		internal SPPackage(Package opcPackage, TemporaryDirectory tempDir)
		{
			if (opcPackage == null)
			{
				throw new ArgumentNullException("opcPackage");
			}
			if (tempDir == null)
			{
				throw new ArgumentNullException("tempDir");
			}
			this.tempDir = tempDir;
			this.opcPackage = opcPackage;
		}

		// Token: 0x06012963 RID: 76131 RVA: 0x00721EFC File Offset: 0x007200FC
		~SPPackage()
		{
			this.Dispose(false);
		}

		// Token: 0x17005A28 RID: 23080
		// (get) Token: 0x06012964 RID: 76132 RVA: 0x00721F2C File Offset: 0x0072012C
		internal string TempDirPath
		{
			get
			{
				return this.tempDir.FullPath;
			}
		}

		// Token: 0x17005A29 RID: 23081
		// (get) Token: 0x06012965 RID: 76133 RVA: 0x00721F39 File Offset: 0x00720139
		// (set) Token: 0x06012966 RID: 76134 RVA: 0x00721F41 File Offset: 0x00720141
		internal string PackageFileName { get; set; }

		// Token: 0x06012967 RID: 76135 RVA: 0x00721F4A File Offset: 0x0072014A
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06012968 RID: 76136 RVA: 0x00721F5C File Offset: 0x0072015C
		protected virtual void Dispose(bool isDisposing)
		{
			if (!this.hasBeenDisposed)
			{
				if (!isDisposing)
				{
					ULS.SendTraceTag(1439708U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Monitorable, "IDisposable.Dispose not called or Dispose failed on SPPackage.");
				}
				if (this.opcPackage != null)
				{
					this.opcPackage.Close();
				}
				if (this.tempDir != null)
				{
					SPAppFileSystemUtility.ElevateToDisposeTempDir(this.tempDir);
				}
			}
			this.hasBeenDisposed = true;
		}

		// Token: 0x0400C3C5 RID: 50117
		private bool hasBeenDisposed;

		// Token: 0x0400C3C6 RID: 50118
		protected TemporaryDirectory tempDir;

		// Token: 0x0400C3C7 RID: 50119
		private Package opcPackage;
	}
}
