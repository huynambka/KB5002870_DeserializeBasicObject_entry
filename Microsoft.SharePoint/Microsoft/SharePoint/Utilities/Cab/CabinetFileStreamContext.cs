using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x0200351C RID: 13596
	internal class CabinetFileStreamContext : ICabinetCreateStreamContext, ICabinetExtractStreamContext
	{
		// Token: 0x0601FAF4 RID: 129780 RVA: 0x00AFD73F File Offset: 0x00AFB93F
		internal CabinetFileStreamContext(string cabinetFile)
			: this(cabinetFile, null, null)
		{
		}

		// Token: 0x0601FAF5 RID: 129781 RVA: 0x00AFD74C File Offset: 0x00AFB94C
		internal CabinetFileStreamContext(string cabinetFile, string directory, IDictionary<string, string> files)
			: this(new string[] { cabinetFile }, directory, files)
		{
			if (cabinetFile == null)
			{
				throw new ArgumentNullException("cabinetFile");
			}
		}

		// Token: 0x0601FAF6 RID: 129782 RVA: 0x00AFD77B File Offset: 0x00AFB97B
		internal CabinetFileStreamContext(IList<string> cabinetFiles, string directory, IDictionary<string, string> files)
		{
			if (cabinetFiles == null || cabinetFiles.Count == 0)
			{
				throw new ArgumentNullException("cabinetFiles");
			}
			this.cabinetFiles = cabinetFiles;
			this.directory = directory;
			this.files = files;
		}

		// Token: 0x1700A2FE RID: 41726
		// (get) Token: 0x0601FAF7 RID: 129783 RVA: 0x00AFD7AE File Offset: 0x00AFB9AE
		// (set) Token: 0x0601FAF8 RID: 129784 RVA: 0x00AFD7B6 File Offset: 0x00AFB9B6
		internal IList<string> CabinetFiles
		{
			get
			{
				return this.cabinetFiles;
			}
			set
			{
				if (value == null || value.Count == 0)
				{
					throw new ArgumentNullException("value");
				}
				this.cabinetFiles = value;
			}
		}

		// Token: 0x1700A2FF RID: 41727
		// (get) Token: 0x0601FAF9 RID: 129785 RVA: 0x00AFD7D5 File Offset: 0x00AFB9D5
		// (set) Token: 0x0601FAFA RID: 129786 RVA: 0x00AFD7DD File Offset: 0x00AFB9DD
		internal string Directory
		{
			get
			{
				return this.directory;
			}
			set
			{
				this.directory = value;
			}
		}

		// Token: 0x1700A300 RID: 41728
		// (get) Token: 0x0601FAFB RID: 129787 RVA: 0x00AFD7E6 File Offset: 0x00AFB9E6
		// (set) Token: 0x0601FAFC RID: 129788 RVA: 0x00AFD7EE File Offset: 0x00AFB9EE
		internal IDictionary<string, string> Files
		{
			get
			{
				return this.files;
			}
			set
			{
				this.files = value;
			}
		}

		// Token: 0x1700A301 RID: 41729
		// (get) Token: 0x0601FAFD RID: 129789 RVA: 0x00AFD7F7 File Offset: 0x00AFB9F7
		// (set) Token: 0x0601FAFE RID: 129790 RVA: 0x00AFD7FF File Offset: 0x00AFB9FF
		internal bool ExtractOnlyNewerFiles
		{
			get
			{
				return this.extractOnlyNewerFiles;
			}
			set
			{
				this.extractOnlyNewerFiles = value;
			}
		}

		// Token: 0x1700A302 RID: 41730
		// (get) Token: 0x0601FAFF RID: 129791 RVA: 0x00AFD808 File Offset: 0x00AFBA08
		// (set) Token: 0x0601FB00 RID: 129792 RVA: 0x00AFD810 File Offset: 0x00AFBA10
		internal bool EnableOffsetOpen
		{
			get
			{
				return this.enableOffsetOpen;
			}
			set
			{
				this.enableOffsetOpen = value;
			}
		}

		// Token: 0x0601FB01 RID: 129793 RVA: 0x00AFD819 File Offset: 0x00AFBA19
		public virtual string GetCabinetName(int cabinetNumber)
		{
			if (cabinetNumber < this.cabinetFiles.Count)
			{
				return Path.GetFileName(this.cabinetFiles[cabinetNumber]);
			}
			return string.Empty;
		}

		// Token: 0x0601FB02 RID: 129794 RVA: 0x00AFD840 File Offset: 0x00AFBA40
		public virtual Stream OpenCabinetWriteStream(int cabinetNumber, string cabinetName)
		{
			if (cabinetNumber >= this.cabinetFiles.Count)
			{
				return null;
			}
			string text = this.cabinetFiles[cabinetNumber];
			Stream stream = File.Open(text, FileMode.OpenOrCreate, FileAccess.ReadWrite);
			if (this.enableOffsetOpen)
			{
				using (CabinetExtractor cabinetExtractor = new CabinetExtractor())
				{
					long num = cabinetExtractor.FindCabinetOffset(new DuplicateStream(stream));
					if (num < 0L)
					{
						num = stream.Length;
					}
					if (num > 0L)
					{
						stream = new OffsetStream(stream, num);
					}
				}
			}
			stream.SetLength(0L);
			return stream;
		}

		// Token: 0x0601FB03 RID: 129795 RVA: 0x00AFD8CC File Offset: 0x00AFBACC
		public virtual void CloseCabinetWriteStream(int cabinetNumber, string cabinetName, Stream stream)
		{
			if (stream != null)
			{
				stream.Close();
			}
		}

		// Token: 0x0601FB04 RID: 129796 RVA: 0x00AFD8D8 File Offset: 0x00AFBAD8
		public virtual Stream OpenFileReadStream(string path, out FileAttributes attributes, out DateTime lastWriteTime)
		{
			string text = this.TranslateFilePath(path);
			if (text == null)
			{
				attributes = FileAttributes.Normal;
				lastWriteTime = DateTime.Now;
				return null;
			}
			attributes = File.GetAttributes(text);
			lastWriteTime = File.GetLastWriteTime(text);
			return File.Open(text, FileMode.Open, FileAccess.Read, FileShare.Read);
		}

		// Token: 0x0601FB05 RID: 129797 RVA: 0x00AFD921 File Offset: 0x00AFBB21
		public virtual void CloseFileReadStream(string path, Stream stream)
		{
			if (stream != null)
			{
				stream.Close();
			}
		}

		// Token: 0x0601FB06 RID: 129798 RVA: 0x00AFD92C File Offset: 0x00AFBB2C
		public virtual Stream OpenCabinetReadStream(int cabinetNumber, string cabinetName)
		{
			if (cabinetNumber >= this.cabinetFiles.Count)
			{
				return null;
			}
			string text = this.cabinetFiles[cabinetNumber];
			Stream stream = File.Open(text, FileMode.Open, FileAccess.Read, FileShare.Read);
			if (this.enableOffsetOpen)
			{
				using (CabinetExtractor cabinetExtractor = new CabinetExtractor())
				{
					long num = cabinetExtractor.FindCabinetOffset(new DuplicateStream(stream));
					if (num > 0L)
					{
						stream = new OffsetStream(stream, num);
					}
				}
			}
			return stream;
		}

		// Token: 0x0601FB07 RID: 129799 RVA: 0x00AFD9A8 File Offset: 0x00AFBBA8
		public virtual void CloseCabinetReadStream(int cabinetNumber, string cabinetName, Stream stream)
		{
			if (stream != null)
			{
				stream.Close();
			}
		}

		// Token: 0x0601FB08 RID: 129800 RVA: 0x00AFD9B4 File Offset: 0x00AFBBB4
		public virtual Stream OpenFileWriteStream(string path, long fileSize, DateTime lastWriteTime)
		{
			string text = this.TranslateFilePath(path);
			if (text == null)
			{
				return null;
			}
			FileInfo fileInfo = new FileInfo(text);
			if (fileInfo.Exists)
			{
				if (this.extractOnlyNewerFiles && lastWriteTime != DateTime.MinValue && fileInfo.LastWriteTime >= lastWriteTime)
				{
					return null;
				}
				if ((fileInfo.Attributes & FileAttributes.ReadOnly) != (FileAttributes)0)
				{
					fileInfo.Attributes &= ~FileAttributes.ReadOnly;
				}
			}
			if (!fileInfo.Directory.Exists)
			{
				fileInfo.Directory.Create();
			}
			return File.Open(text, FileMode.Create, FileAccess.Write, FileShare.None);
		}

		// Token: 0x0601FB09 RID: 129801 RVA: 0x00AFDA3C File Offset: 0x00AFBC3C
		public virtual void CloseFileWriteStream(string path, Stream stream, FileAttributes attributes, DateTime lastWriteTime)
		{
			if (stream != null)
			{
				stream.Close();
			}
			string text = this.TranslateFilePath(path);
			if (text != null)
			{
				FileInfo fileInfo = new FileInfo(text);
				if (lastWriteTime != DateTime.MinValue)
				{
					try
					{
						fileInfo.LastWriteTime = lastWriteTime;
					}
					catch (ArgumentException)
					{
					}
					catch (IOException)
					{
					}
				}
				try
				{
					fileInfo.Attributes = attributes;
				}
				catch (IOException)
				{
				}
			}
		}

		// Token: 0x0601FB0A RID: 129802 RVA: 0x00AFDAB8 File Offset: 0x00AFBCB8
		private string TranslateFilePath(string path)
		{
			string text;
			if (this.files != null)
			{
				text = this.files[path];
			}
			else
			{
				text = path;
			}
			if (text != null && this.directory != null)
			{
				text = Path.Combine(this.directory, text);
			}
			return text;
		}

		// Token: 0x04019E81 RID: 106113
		private IList<string> cabinetFiles;

		// Token: 0x04019E82 RID: 106114
		private string directory;

		// Token: 0x04019E83 RID: 106115
		private IDictionary<string, string> files;

		// Token: 0x04019E84 RID: 106116
		private bool extractOnlyNewerFiles;

		// Token: 0x04019E85 RID: 106117
		private bool enableOffsetOpen;
	}
}
