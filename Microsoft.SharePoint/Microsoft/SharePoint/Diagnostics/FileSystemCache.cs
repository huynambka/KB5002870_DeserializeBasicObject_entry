using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BCC RID: 11212
	internal sealed class FileSystemCache
	{
		// Token: 0x0601B1E2 RID: 111074 RVA: 0x0095443C File Offset: 0x0095263C
		public FileSystemCache(string name, long maxSize)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			this.maxSize = maxSize;
			try
			{
				this.directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft\\SharePoint", name);
				if (Directory.Exists(this.directoryPath))
				{
					Directory.Delete(this.directoryPath, true);
				}
				Directory.CreateDirectory(this.directoryPath);
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(1079261U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Failed to clear the Plan cache: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0601B1E3 RID: 111075 RVA: 0x009544F0 File Offset: 0x009526F0
		public bool TryGet(string key, out string value)
		{
			bool flag = false;
			value = null;
			if (string.IsNullOrEmpty(key) || !this.keys.Contains(key))
			{
				return flag;
			}
			string text = Path.Combine(this.directoryPath, key + ".sqlplan");
			if (File.Exists(text))
			{
				try
				{
					using (StreamReader streamReader = new StreamReader(text))
					{
						value = streamReader.ReadToEnd();
					}
					flag = true;
				}
				catch (IOException ex)
				{
					ULS.SendTraceTag(1079262U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Failed to clear the Plan cache: {0}", new object[] { ex.Message });
				}
			}
			return flag;
		}

		// Token: 0x0601B1E4 RID: 111076 RVA: 0x009545A4 File Offset: 0x009527A4
		public bool TryAdd(string key, string plan)
		{
			bool flag = false;
			if (this.isFull)
			{
				return flag;
			}
			if (this.keys.Contains(key))
			{
				return true;
			}
			string text = Path.Combine(this.directoryPath, key + ".sqlplan");
			if (!File.Exists(text))
			{
				try
				{
					using (StreamWriter streamWriter = new StreamWriter(text))
					{
						streamWriter.Write(plan);
					}
					flag = true;
					this.keys.Add(key);
					this.currentSize += plan.Length;
					this.isFull = (long)this.currentSize > this.maxSize;
				}
				catch (IOException ex)
				{
					ULS.SendTraceTag(1079263U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Failed to clear the Plan cache: {0}", new object[] { ex.Message });
				}
			}
			return flag;
		}

		// Token: 0x04011E1F RID: 73247
		private long maxSize;

		// Token: 0x04011E20 RID: 73248
		private int currentSize;

		// Token: 0x04011E21 RID: 73249
		private HashSet<string> keys = new HashSet<string>();

		// Token: 0x04011E22 RID: 73250
		private bool isFull;

		// Token: 0x04011E23 RID: 73251
		private string directoryPath;
	}
}
