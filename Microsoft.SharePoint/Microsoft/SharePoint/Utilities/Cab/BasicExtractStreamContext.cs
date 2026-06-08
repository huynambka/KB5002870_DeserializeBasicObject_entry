using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x02003515 RID: 13589
	internal class BasicExtractStreamContext : ICabinetExtractStreamContext
	{
		// Token: 0x0601FA7F RID: 129663 RVA: 0x00AFAE8F File Offset: 0x00AF908F
		internal BasicExtractStreamContext(Stream cabStream)
		{
			this.cabStream = cabStream;
		}

		// Token: 0x1700A2E4 RID: 41700
		// (get) Token: 0x0601FA80 RID: 129664 RVA: 0x00AFAE9E File Offset: 0x00AF909E
		internal Stream FileStream
		{
			get
			{
				return this.fileStream;
			}
		}

		// Token: 0x0601FA81 RID: 129665 RVA: 0x00AFAEA6 File Offset: 0x00AF90A6
		public Stream OpenCabinetReadStream(int cabinetNumber, string cabinetName)
		{
			return new DuplicateStream(this.cabStream);
		}

		// Token: 0x0601FA82 RID: 129666 RVA: 0x00AFAEB3 File Offset: 0x00AF90B3
		public void CloseCabinetReadStream(int cabinetNumber, string cabinetName, Stream stream)
		{
		}

		// Token: 0x0601FA83 RID: 129667 RVA: 0x00AFAEB5 File Offset: 0x00AF90B5
		public Stream OpenFileWriteStream(string path, long fileSize, DateTime lastWriteTime)
		{
			this.fileStream = new MemoryStream(new byte[fileSize], 0, (int)fileSize, true, true);
			return this.fileStream;
		}

		// Token: 0x0601FA84 RID: 129668 RVA: 0x00AFAED4 File Offset: 0x00AF90D4
		public void CloseFileWriteStream(string path, Stream stream, FileAttributes attributes, DateTime lastWriteTime)
		{
		}

		// Token: 0x04019E41 RID: 106049
		private Stream cabStream;

		// Token: 0x04019E42 RID: 106050
		private MemoryStream fileStream;
	}
}
