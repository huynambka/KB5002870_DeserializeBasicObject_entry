using System;
using System.IO;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class FileWriter
{
	private BufferQueue m_WriteBuffers;

	private BufferQueue m_EmptyQueue;

	private ulong m_BytesWritten;

	private Thread m_WriterThread;

	private Exception m_E;

	private FileCopyProgressIndicator m_Progress;

	public Exception e => m_E;

	public ulong BytesWritten => m_BytesWritten;

	public FileWriter(int queueLen, FileCopyProgressIndicator progress)
	{
		m_Progress = progress;
		m_BytesWritten = 0uL;
		m_WriteBuffers = new BufferQueue(0);
		m_EmptyQueue = new BufferQueue(queueLen);
		m_WriterThread = new Thread(DoWrite);
		m_WriterThread.Start();
	}

	public bool PutBuffer(FileBuffer buff)
	{
		m_WriteBuffers.Put(buff);
		return true;
	}

	public FileBuffer GetBuffer()
	{
		FileBuffer fileBuffer = null;
		while (fileBuffer == null)
		{
			fileBuffer = m_EmptyQueue.Get(1000);
			if (m_E != null)
			{
				throw m_E;
			}
		}
		return fileBuffer;
	}

	public void DoWrite()
	{
		string text = null;
		ulong num = 0uL;
		int num2 = 0;
		bool flag = false;
		FileMode mode = FileMode.CreateNew;
		try
		{
			FileBuffer fileBuffer = m_WriteBuffers.Get(-1);
			while (!fileBuffer.IsInvalid)
			{
				if (fileBuffer.IsFirst)
				{
					text = fileBuffer.DstPath;
					mode = FileMode.CreateNew;
					num = 0uL;
				}
				while (true)
				{
					try
					{
						using FileStream fileStream = new FileStream(text, mode, FileAccess.Write, FileShare.None, FileCopier.FileStreamBufferSize);
						mode = FileMode.Open;
						fileStream.Seek((long)num, SeekOrigin.Begin);
						do
						{
							ulong num3 = fileBuffer.WriteBuffTo(fileStream);
							if (num3 < (ulong)FileCopier.FileStreamBufferSize)
							{
								fileStream.Flush();
							}
							m_BytesWritten += num3;
							num += num3;
							num2 = 0;
							if (m_Progress != null)
							{
								m_Progress.Processed = m_BytesWritten;
							}
							flag = fileBuffer.IsLast;
							fileBuffer.SetEmpty();
							m_EmptyQueue.Put(fileBuffer);
							fileBuffer = m_WriteBuffers.Get(-1);
						}
						while (!flag && !fileBuffer.IsInvalid);
					}
					catch (IOException ex)
					{
						if (num2 >= FileCopier.MaxRetries)
						{
							ULS.SendTraceTag(1684681843u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Maximum number of retries {0} reached while writing to file {1}: {2}", num2, text, ex.ToString());
							throw;
						}
						ULS.SendTraceTag(1684681844u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Retry #{0}. An exception occurred while writing to file {1}. Retrying: {2}", num2, text, ex.ToString());
						goto IL_0177;
					}
					break;
					IL_0177:
					num2++;
					Thread.Sleep(FileCopier.MsTimeBetweenRetries);
				}
			}
		}
		catch (Exception ex2)
		{
			Exception ex3 = (m_E = ex2);
			ULS.SendTraceTag(1684681845u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "An exception occurred while writing file: {0}", ex3.ToString());
		}
	}

	public void Finish()
	{
		FileBuffer buff = new FileBuffer(0);
		m_WriteBuffers.Put(buff);
		m_WriterThread.Join();
		if (m_E != null)
		{
			throw m_E;
		}
	}
}
