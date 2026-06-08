using System;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001239 RID: 4665
	internal class SPUserSolutionFile
	{
		// Token: 0x0600B8C5 RID: 47301 RVA: 0x004AF93E File Offset: 0x004ADB3E
		internal SPUserSolutionFile(Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel, string solutionFilePath, SPUserSolutionFileFlags flags, DateTime lastModifiedTime, Guid? featureId)
		{
			this.m_solutionId = solutionId;
			this.m_solutionWebId = solutionWebId;
			this.m_solutionLevel = solutionLevel;
			this.m_solutionFilePath = solutionFilePath;
			this.m_flags = flags;
			this.m_lastModifiedTime = lastModifiedTime;
			this.m_featureId = featureId;
		}

		// Token: 0x0600B8C6 RID: 47302 RVA: 0x004AF97B File Offset: 0x004ADB7B
		internal void SetContent(byte[] content)
		{
			this.m_content = content;
		}

		// Token: 0x0600B8C7 RID: 47303 RVA: 0x004AF984 File Offset: 0x004ADB84
		internal void SetContent(string fileFullPath)
		{
			this.m_fileFullPath = fileFullPath;
		}

		// Token: 0x17003753 RID: 14163
		// (get) Token: 0x0600B8C8 RID: 47304 RVA: 0x004AF98D File Offset: 0x004ADB8D
		internal Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
		}

		// Token: 0x17003754 RID: 14164
		// (get) Token: 0x0600B8C9 RID: 47305 RVA: 0x004AF995 File Offset: 0x004ADB95
		internal Guid? SolutionWebId
		{
			get
			{
				return this.m_solutionWebId;
			}
		}

		// Token: 0x17003755 RID: 14165
		// (get) Token: 0x0600B8CA RID: 47306 RVA: 0x004AF99D File Offset: 0x004ADB9D
		internal SPSolutionLevel SolutionLevel
		{
			get
			{
				return this.m_solutionLevel;
			}
		}

		// Token: 0x17003756 RID: 14166
		// (get) Token: 0x0600B8CB RID: 47307 RVA: 0x004AF9A5 File Offset: 0x004ADBA5
		internal string SolutionFilePath
		{
			get
			{
				return this.m_solutionFilePath;
			}
		}

		// Token: 0x17003757 RID: 14167
		// (get) Token: 0x0600B8CC RID: 47308 RVA: 0x004AF9AD File Offset: 0x004ADBAD
		internal SPUserSolutionFileFlags Flags
		{
			get
			{
				return this.m_flags;
			}
		}

		// Token: 0x17003758 RID: 14168
		// (get) Token: 0x0600B8CD RID: 47309 RVA: 0x004AF9B5 File Offset: 0x004ADBB5
		internal DateTime LastModifiedTime
		{
			get
			{
				return this.m_lastModifiedTime;
			}
		}

		// Token: 0x17003759 RID: 14169
		// (get) Token: 0x0600B8CE RID: 47310 RVA: 0x004AF9BD File Offset: 0x004ADBBD
		internal Guid? FeatureId
		{
			get
			{
				return this.m_featureId;
			}
		}

		// Token: 0x0600B8CF RID: 47311 RVA: 0x004AF9C8 File Offset: 0x004ADBC8
		internal static SPUserSolutionFile GetSolutionFileFromDataReader(SqlDataReader dr)
		{
			Guid guid = dr.GetGuid(0);
			Guid? guid2 = (dr.IsDBNull(1) ? null : new Guid?(dr.GetGuid(1)));
			SPSolutionLevel @int = (SPSolutionLevel)dr.GetInt32(2);
			string @string = dr.GetString(3);
			SPUserSolutionFileFlags int2 = (SPUserSolutionFileFlags)dr.GetInt32(4);
			DateTime dateTime = dr.GetDateTime(5);
			byte[] array = null;
			if (!dr.IsDBNull(7))
			{
				long num = dr.GetBytes(7, 0L, null, 0, 0);
				if (0L <= num)
				{
					array = new byte[num];
					num = dr.GetBytes(7, 0L, array, 0, (int)num);
				}
			}
			Guid? guid3 = (dr.IsDBNull(8) ? null : new Guid?(dr.GetGuid(8)));
			SPUserSolutionFile spuserSolutionFile = new SPUserSolutionFile(guid, guid2, @int, @string, int2, dateTime, guid3);
			spuserSolutionFile.SetContent(array);
			return spuserSolutionFile;
		}

		// Token: 0x0600B8D0 RID: 47312 RVA: 0x004AFA9C File Offset: 0x004ADC9C
		internal Stream LoadFileContent()
		{
			if (this.m_content != null)
			{
				return new MemoryStream(this.m_content);
			}
			if (this.m_fileFullPath != null)
			{
				return File.OpenRead(this.m_fileFullPath);
			}
			ULS.SendTraceTag(2369669U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "No content set for solution file {0} in solution {1}.", new object[] { this.SolutionFilePath, this.SolutionId });
			throw new FileNotFoundException(this.SolutionFilePath);
		}

		// Token: 0x04006D5A RID: 27994
		private Guid m_solutionId;

		// Token: 0x04006D5B RID: 27995
		private Guid? m_solutionWebId;

		// Token: 0x04006D5C RID: 27996
		private SPSolutionLevel m_solutionLevel;

		// Token: 0x04006D5D RID: 27997
		private string m_solutionFilePath;

		// Token: 0x04006D5E RID: 27998
		private SPUserSolutionFileFlags m_flags;

		// Token: 0x04006D5F RID: 27999
		private DateTime m_lastModifiedTime;

		// Token: 0x04006D60 RID: 28000
		private Guid? m_featureId;

		// Token: 0x04006D61 RID: 28001
		private byte[] m_content;

		// Token: 0x04006D62 RID: 28002
		private string m_fileFullPath;
	}
}
