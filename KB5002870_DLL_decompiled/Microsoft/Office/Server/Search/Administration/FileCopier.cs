using System.IO;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class FileCopier
{
	private const int maxRetries = 20;

	private const int msTimeBetweenRetries = 5000;

	private const int fileStreamBufferSize = 8;

	private FileWriter m_Writer;

	public static int MaxRetries => 20;

	public static int MsTimeBetweenRetries => 5000;

	public static int FileStreamBufferSize => 8;

	public ulong BytesCopied => m_Writer.BytesWritten;

	public FileCopier(FileCopyProgressIndicator progress)
	{
		m_Writer = new FileWriter(8, progress);
	}

	public void Copy(string srcPath, string dstPath)
	{
		ULS.SendTraceTag(1684681846u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Copy file {0} to {1}", srcPath, dstPath);
		FileBuffer fileBuffer = m_Writer.GetBuffer();
		fileBuffer.DstPath = dstPath;
		long num = 0L;
		int num2 = 0;
		while (true)
		{
			try
			{
				using FileStream fileStream = new FileStream(srcPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, FileStreamBufferSize, FileOptions.SequentialScan);
				fileStream.Seek(num, SeekOrigin.Begin);
				while (true)
				{
					num += fileBuffer.ReadBuffFrom(fileStream);
					num2 = 0;
					bool isLast = fileBuffer.IsLast;
					m_Writer.PutBuffer(fileBuffer);
					if (isLast)
					{
						break;
					}
					fileBuffer = null;
					fileBuffer = m_Writer.GetBuffer();
				}
				break;
			}
			catch (IOException ex)
			{
				if (num2 >= MaxRetries)
				{
					ULS.SendTraceTag(1684681847u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Maximum number of retries {0} reached for reading file {1}: {2}", num2, srcPath, ex.ToString());
					throw;
				}
				if (fileBuffer == null)
				{
					ULS.SendTraceTag(1684681848u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "No buffer available for reading file {0}: {1}", srcPath, ex.ToString());
					throw;
				}
				ULS.SendTraceTag(1684681849u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Retry #{0}. An exception occurred while reading file {1}. Retrying: {2}", num2, srcPath, ex.ToString());
			}
			num2++;
			Thread.Sleep(MsTimeBetweenRetries);
		}
	}

	public void Finish()
	{
		m_Writer.Finish();
	}
}
