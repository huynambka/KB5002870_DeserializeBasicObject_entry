using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x0200351D RID: 13597
	[Serializable]
	internal sealed class CabinetInfo : FileSystemInfo
	{
		// Token: 0x0601FB0B RID: 129803 RVA: 0x00AFDAF7 File Offset: 0x00AFBCF7
		internal CabinetInfo(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			this.OriginalPath = path;
			this.FullPath = Path.GetFullPath(path);
		}

		// Token: 0x0601FB0C RID: 129804 RVA: 0x00AFDB20 File Offset: 0x00AFBD20
		private CabinetInfo(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x1700A303 RID: 41731
		// (get) Token: 0x0601FB0D RID: 129805 RVA: 0x00AFDB2A File Offset: 0x00AFBD2A
		internal DirectoryInfo Directory
		{
			get
			{
				return new DirectoryInfo(Path.GetDirectoryName(this.FullName));
			}
		}

		// Token: 0x1700A304 RID: 41732
		// (get) Token: 0x0601FB0E RID: 129806 RVA: 0x00AFDB3C File Offset: 0x00AFBD3C
		internal string DirectoryName
		{
			get
			{
				return Path.GetDirectoryName(this.FullName);
			}
		}

		// Token: 0x1700A305 RID: 41733
		// (get) Token: 0x0601FB0F RID: 129807 RVA: 0x00AFDB49 File Offset: 0x00AFBD49
		internal long Length
		{
			get
			{
				return new FileInfo(this.FullName).Length;
			}
		}

		// Token: 0x1700A306 RID: 41734
		// (get) Token: 0x0601FB10 RID: 129808 RVA: 0x00AFDB5B File Offset: 0x00AFBD5B
		public override string Name
		{
			get
			{
				return Path.GetFileName(this.FullName);
			}
		}

		// Token: 0x1700A307 RID: 41735
		// (get) Token: 0x0601FB11 RID: 129809 RVA: 0x00AFDB68 File Offset: 0x00AFBD68
		public override bool Exists
		{
			get
			{
				return File.Exists(this.FullName);
			}
		}

		// Token: 0x0601FB12 RID: 129810 RVA: 0x00AFDB75 File Offset: 0x00AFBD75
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x0601FB13 RID: 129811 RVA: 0x00AFDB7D File Offset: 0x00AFBD7D
		public override void Delete()
		{
			File.Delete(this.FullName);
		}

		// Token: 0x0601FB14 RID: 129812 RVA: 0x00AFDB8A File Offset: 0x00AFBD8A
		internal void CopyTo(string destFileName)
		{
			File.Copy(this.FullName, destFileName);
		}

		// Token: 0x0601FB15 RID: 129813 RVA: 0x00AFDB98 File Offset: 0x00AFBD98
		internal void CopyTo(string destFileName, bool overwrite)
		{
			File.Copy(this.FullName, destFileName, overwrite);
		}

		// Token: 0x0601FB16 RID: 129814 RVA: 0x00AFDBA7 File Offset: 0x00AFBDA7
		internal void MoveTo(string destFileName)
		{
			File.Move(this.FullName, destFileName);
			this.FullPath = Path.GetFullPath(destFileName);
		}

		// Token: 0x0601FB17 RID: 129815 RVA: 0x00AFDBC4 File Offset: 0x00AFBDC4
		internal bool IsValid()
		{
			bool flag;
			using (Stream stream = File.OpenRead(this.FullName))
			{
				using (CabinetExtractor cabinetExtractor = new CabinetExtractor())
				{
					flag = cabinetExtractor.FindCabinetOffset(stream) >= 0L;
				}
			}
			return flag;
		}

		// Token: 0x0601FB18 RID: 129816 RVA: 0x00AFDC28 File Offset: 0x00AFBE28
		internal IList<CabinetFileInfo> GetFiles()
		{
			return this.InternalGetFiles(null);
		}

		// Token: 0x0601FB19 RID: 129817 RVA: 0x00AFDC31 File Offset: 0x00AFBE31
		internal void ExtractAll(string destDirectory)
		{
			this.ExtractAll(destDirectory, null);
		}

		// Token: 0x0601FB1A RID: 129818 RVA: 0x00AFDC74 File Offset: 0x00AFBE74
		internal void ExtractAll(string destDirectory, EventHandler<CabinetProgressEventArgs> progressHandler)
		{
			using (CabinetExtractor cabinetExtractor = new CabinetExtractor())
			{
				cabinetExtractor.Progress += progressHandler;
				CabinetFileStreamContext cabinetFileStreamContext = new CabinetFileStreamContext(this.FullName, destDirectory, null);
				cabinetFileStreamContext.EnableOffsetOpen = true;
				Predicate<string> predicate = delegate(string file)
				{
					string text = Path.Combine(destDirectory, file);
					string fullPath = Path.GetFullPath(text);
					return fullPath.StartsWith(destDirectory, StringComparison.OrdinalIgnoreCase);
				};
				cabinetExtractor.Extract(cabinetFileStreamContext, false, predicate);
			}
		}

		// Token: 0x0601FB1B RID: 129819 RVA: 0x00AFDCF4 File Offset: 0x00AFBEF4
		internal void ExtractFile(string fileName, string destFileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			if (destFileName == null)
			{
				throw new ArgumentNullException("destFileName");
			}
			this.ExtractFiles(new string[] { fileName }, null, new string[] { destFileName });
		}

		// Token: 0x0601FB1C RID: 129820 RVA: 0x00AFDD3C File Offset: 0x00AFBF3C
		internal void ExtractFiles(IList<string> fileNames, string destDirectory, IList<string> destFileNames)
		{
			this.ExtractFiles(fileNames, destDirectory, destFileNames, null);
		}

		// Token: 0x0601FB1D RID: 129821 RVA: 0x00AFDD48 File Offset: 0x00AFBF48
		internal void ExtractFiles(IList<string> fileNames, string destDirectory, IList<string> destFileNames, EventHandler<CabinetProgressEventArgs> progressHandler)
		{
			if (fileNames == null)
			{
				throw new ArgumentNullException("fileNames");
			}
			if (destFileNames == null)
			{
				if (destDirectory == null)
				{
					throw new ArgumentNullException("destFileNames");
				}
				destFileNames = fileNames;
			}
			if (destFileNames.Count != fileNames.Count)
			{
				throw new ArgumentOutOfRangeException("destFileNames");
			}
			IDictionary<string, string> dictionary = CabinetInfo.CreateStringDictionary(fileNames, destFileNames);
			this.ExtractFileSet(dictionary, destDirectory, progressHandler);
		}

		// Token: 0x0601FB1E RID: 129822 RVA: 0x00AFDDA2 File Offset: 0x00AFBFA2
		internal void ExtractFileSet(IDictionary<string, string> fileNames, string destDirectory)
		{
			this.ExtractFileSet(fileNames, destDirectory, null);
		}

		// Token: 0x0601FB1F RID: 129823 RVA: 0x00AFDDC4 File Offset: 0x00AFBFC4
		internal void ExtractFileSet(IDictionary<string, string> fileNames, string destDirectory, EventHandler<CabinetProgressEventArgs> progressHandler)
		{
			if (fileNames == null)
			{
				throw new ArgumentNullException("fileNames");
			}
			using (CabinetExtractor cabinetExtractor = new CabinetExtractor())
			{
				cabinetExtractor.Progress += progressHandler;
				CabinetFileStreamContext cabinetFileStreamContext = new CabinetFileStreamContext(this.FullName, destDirectory, fileNames);
				cabinetFileStreamContext.EnableOffsetOpen = true;
				cabinetExtractor.Extract(cabinetFileStreamContext, false, (string match) => fileNames.ContainsKey(match));
			}
		}

		// Token: 0x0601FB20 RID: 129824 RVA: 0x00AFDE50 File Offset: 0x00AFC050
		internal void CompressDirectory(string sourceDirectory)
		{
			this.CompressDirectory(sourceDirectory, false, CabinetCompressionLevel.MsZip, null);
		}

		// Token: 0x0601FB21 RID: 129825 RVA: 0x00AFDE5C File Offset: 0x00AFC05C
		internal void CompressDirectory(string sourceDirectory, bool includeSubdirectories, CabinetCompressionLevel compLevel, EventHandler<CabinetProgressEventArgs> progressHandler)
		{
			IList<string> relativeFilePathsInDirectoryTree = this.GetRelativeFilePathsInDirectoryTree(sourceDirectory, includeSubdirectories);
			this.CompressFiles(sourceDirectory, relativeFilePathsInDirectoryTree, relativeFilePathsInDirectoryTree, compLevel, progressHandler);
		}

		// Token: 0x0601FB22 RID: 129826 RVA: 0x00AFDE7E File Offset: 0x00AFC07E
		internal void CompressFiles(string sourceDirectory, IList<string> sourceFileNames, IList<string> fileNames)
		{
			this.CompressFiles(sourceDirectory, sourceFileNames, fileNames, CabinetCompressionLevel.MsZip, null);
		}

		// Token: 0x0601FB23 RID: 129827 RVA: 0x00AFDE8C File Offset: 0x00AFC08C
		internal void CompressFiles(string sourceDirectory, IList<string> sourceFileNames, IList<string> fileNames, CabinetCompressionLevel compLevel, EventHandler<CabinetProgressEventArgs> progressHandler)
		{
			if (sourceFileNames == null)
			{
				throw new ArgumentNullException("sourceFileNames");
			}
			if (fileNames == null)
			{
				string[] array = new string[sourceFileNames.Count];
				for (int i = 0; i < sourceFileNames.Count; i++)
				{
					array[i] = Path.GetFileName(sourceFileNames[i]);
				}
				fileNames = array;
			}
			else if (fileNames.Count != sourceFileNames.Count)
			{
				throw new ArgumentOutOfRangeException("fileNames");
			}
			using (CabinetCreator cabinetCreator = new CabinetCreator())
			{
				cabinetCreator.Progress += progressHandler;
				IDictionary<string, string> dictionary = CabinetInfo.CreateStringDictionary(fileNames, sourceFileNames);
				CabinetFileStreamContext cabinetFileStreamContext = new CabinetFileStreamContext(this.FullName, sourceDirectory, dictionary);
				cabinetFileStreamContext.EnableOffsetOpen = true;
				cabinetCreator.CompressionLevel = compLevel;
				cabinetCreator.Create(cabinetFileStreamContext, fileNames);
			}
		}

		// Token: 0x0601FB24 RID: 129828 RVA: 0x00AFDF50 File Offset: 0x00AFC150
		internal void CompressFileSet(string sourceDirectory, IDictionary<string, string> fileNames)
		{
			this.CompressFileSet(sourceDirectory, fileNames, CabinetCompressionLevel.MsZip, null);
		}

		// Token: 0x0601FB25 RID: 129829 RVA: 0x00AFDF5C File Offset: 0x00AFC15C
		internal void CompressFileSet(string sourceDirectory, IDictionary<string, string> fileNames, CabinetCompressionLevel compLevel, EventHandler<CabinetProgressEventArgs> progressHandler)
		{
			if (fileNames == null || fileNames.Keys == null)
			{
				throw new ArgumentNullException("fileNames");
			}
			string[] array = new string[fileNames.Count];
			fileNames.Keys.CopyTo(array, 0);
			using (CabinetCreator cabinetCreator = new CabinetCreator())
			{
				cabinetCreator.Progress += progressHandler;
				CabinetFileStreamContext cabinetFileStreamContext = new CabinetFileStreamContext(this.FullName, sourceDirectory, fileNames);
				cabinetFileStreamContext.EnableOffsetOpen = true;
				cabinetCreator.CompressionLevel = compLevel;
				cabinetCreator.Create(cabinetFileStreamContext, array);
			}
		}

		// Token: 0x0601FB26 RID: 129830 RVA: 0x00AFDFE8 File Offset: 0x00AFC1E8
		internal IList<string> GetRelativeFilePathsInDirectoryTree(string dir, bool includeSubdirectories)
		{
			IList<string> list = new List<string>();
			this.RecursiveGetRelativeFilePathsInDirectoryTree(dir, string.Empty, includeSubdirectories, list);
			return list;
		}

		// Token: 0x0601FB27 RID: 129831 RVA: 0x00AFE024 File Offset: 0x00AFC224
		internal CabinetFileInfo GetFile(string path)
		{
			IList<CabinetFileInfo> list = this.InternalGetFiles((string match) => string.Compare(match, path, StringComparison.OrdinalIgnoreCase) == 0);
			if (list == null || list.Count <= 0)
			{
				return null;
			}
			return list[0];
		}

		// Token: 0x0601FB28 RID: 129832 RVA: 0x00AFE068 File Offset: 0x00AFC268
		private static IDictionary<string, string> CreateStringDictionary(IList<string> keys, IList<string> values)
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < keys.Count; i++)
			{
				dictionary.Add(keys[i], values[i]);
			}
			return dictionary;
		}

		// Token: 0x0601FB29 RID: 129833 RVA: 0x00AFE0A8 File Offset: 0x00AFC2A8
		private void RecursiveGetRelativeFilePathsInDirectoryTree(string dir, string relativeDir, bool includeSubdirectories, IList<string> fileList)
		{
			foreach (string text in global::System.IO.Directory.GetFiles(dir))
			{
				string fileName = Path.GetFileName(text);
				fileList.Add(Path.Combine(relativeDir, fileName));
			}
			if (includeSubdirectories)
			{
				foreach (string text2 in global::System.IO.Directory.GetDirectories(dir))
				{
					string fileName2 = Path.GetFileName(text2);
					this.RecursiveGetRelativeFilePathsInDirectoryTree(Path.Combine(dir, fileName2), Path.Combine(relativeDir, fileName2), includeSubdirectories, fileList);
				}
			}
		}

		// Token: 0x0601FB2A RID: 129834 RVA: 0x00AFE130 File Offset: 0x00AFC330
		private IList<CabinetFileInfo> InternalGetFiles(Predicate<string> fileFilter)
		{
			IList<CabinetFileInfo> list;
			using (CabinetExtractor cabinetExtractor = new CabinetExtractor())
			{
				CabinetFileStreamContext cabinetFileStreamContext = new CabinetFileStreamContext(this.FullName, null, null);
				IList<CabinetFileInfo> fileInfo = cabinetExtractor.GetFileInfo(cabinetFileStreamContext, false, fileFilter);
				for (int i = 0; i < fileInfo.Count; i++)
				{
					fileInfo[i].Cabinet = this;
				}
				list = fileInfo;
			}
			return list;
		}
	}
}
