using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

public class XmlTempFilePackageInstruction : PackageInstruction
{
	private bool createNew;

	private string[] tempFilePaths;

	private int totalBytesRead;

	public override bool CreateNew => createNew;

	public string[] TempFilePaths => tempFilePaths;

	public int TotalBytesRead => totalBytesRead;

	public XmlTempFilePackageInstruction(string[] tempFilePaths)
		: this(tempFilePaths, null, createNew: false)
	{
	}

	public XmlTempFilePackageInstruction(string[] tempFilePaths, string contentType, bool createNew)
	{
		this.tempFilePaths = tempFilePaths;
		base.ContentType = contentType;
		this.createNew = createNew;
	}

	public override void Save(Stream stream)
	{
		string text = null;
		try
		{
			text = ExportHelper.GetTranslatedTempFolderPath(Guid.NewGuid().ToString("n"));
			FileStream fileStream = new FileStream(text, FileMode.Append, FileAccess.Write);
			totalBytesRead = 0;
			string[] array = tempFilePaths;
			foreach (string path in array)
			{
				FileStream fileStream2 = new FileStream(path, FileMode.Open);
				byte[] buffer = new byte[4096];
				int num = 0;
				while ((num = fileStream2.Read(buffer, 0, 4096)) > 0)
				{
					fileStream.Write(buffer, 0, num);
					totalBytesRead += num;
				}
				fileStream2.Close();
			}
			fileStream.SetLength(totalBytesRead);
			fileStream.Flush();
			fileStream.Close();
			FileStream fileStream3 = new FileStream(text, FileMode.Open, FileAccess.Read);
			PackageInstruction.CopyStream(fileStream3, stream);
			fileStream3.Close();
		}
		finally
		{
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					List<string> list = new List<string>();
					list.AddRange(tempFilePaths);
					list.Add(text);
					tempFilePaths = list.ToArray();
				}
				catch
				{
				}
			}
		}
	}
}
