using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DAD RID: 7597
	internal sealed class SPStreamBackedAppManifest : SPAppManifest
	{
		// Token: 0x06012C6B RID: 76907 RVA: 0x007312D0 File Offset: 0x0072F4D0
		internal SPStreamBackedAppManifest(Stream manifestStream)
		{
			SPStreamBackedAppManifest <>4__this = this;
			if (manifestStream == null)
			{
				throw new ArgumentNullException("manifestStream");
			}
			using (new SPMonitoredScope("SPStreamBackedAppManifest: Validating the App manifest"))
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					<>4__this.appManifestXDoc = <>4__this.ValidateAndLoadManifest(manifestStream);
				});
			}
			using (new SPMonitoredScope("SPStreamBackedAppManifest: Parsing the App manifest"))
			{
				base.ParseManifest();
			}
		}

		// Token: 0x06012C6C RID: 76908 RVA: 0x00731374 File Offset: 0x0072F574
		internal override Stream GetStream()
		{
			MemoryStream memoryStream = null;
			Stream stream;
			try
			{
				memoryStream = new MemoryStream();
				this.appManifestXDoc.Save(memoryStream);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				stream = memoryStream;
			}
			catch
			{
				if (memoryStream != null)
				{
					memoryStream.Close();
				}
				throw;
			}
			return stream;
		}

		// Token: 0x06012C6D RID: 76909 RVA: 0x007313C0 File Offset: 0x0072F5C0
		internal override Uri GetExtractRelativeUri()
		{
			return new Uri("/appManifest.xml", UriKind.Relative);
		}

		// Token: 0x17005AD6 RID: 23254
		// (get) Token: 0x06012C6E RID: 76910 RVA: 0x007313CD File Offset: 0x0072F5CD
		internal override PackagePart DefaultResources
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17005AD7 RID: 23255
		// (get) Token: 0x06012C6F RID: 76911 RVA: 0x007313D4 File Offset: 0x0072F5D4
		internal override Dictionary<int, PackagePart> ResourcesFiles
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06012C70 RID: 76912 RVA: 0x007313DB File Offset: 0x0072F5DB
		internal override IEnumerable<AppResourceEntry> GetResourceEntries()
		{
			throw new NotSupportedException();
		}
	}
}
