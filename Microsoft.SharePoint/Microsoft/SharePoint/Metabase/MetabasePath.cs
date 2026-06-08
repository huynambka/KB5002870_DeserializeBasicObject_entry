using System;
using System.Text;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C2F RID: 11311
	internal sealed class MetabasePath
	{
		// Token: 0x0601B440 RID: 111680 RVA: 0x0095ECDC File Offset: 0x0095CEDC
		public MetabasePath(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (path.Length == 0)
			{
				this.m_Path = "IIS://localhost";
			}
			else if ('/' == path[0])
			{
				if (1 < path.Length && '/' == path[1])
				{
					this.m_Path = MetabasePath.Canonicalize("IIS" + path);
				}
				else
				{
					this.m_Path = MetabasePath.Canonicalize("IIS://localhost" + path);
				}
			}
			else
			{
				this.m_Path = MetabasePath.Canonicalize("IIS://localhost/" + path);
			}
			if (!path.StartsWith("IIS://localhost", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentOutOfRangeException("path");
			}
			this.m_Path = MetabasePath.Canonicalize(path);
		}

		// Token: 0x0601B441 RID: 111681 RVA: 0x0095ED9C File Offset: 0x0095CF9C
		public MetabasePath(MetabasePath basePath, string relativePath)
		{
			if (basePath == null)
			{
				throw new ArgumentNullException("basePath");
			}
			if (relativePath == null || relativePath.Length == 0)
			{
				this.m_Path = basePath.ToString();
				return;
			}
			if ('/' == relativePath[0])
			{
				throw new ArgumentOutOfRangeException(relativePath);
			}
			if (relativePath.Contains("://"))
			{
				throw new ArgumentOutOfRangeException(relativePath);
			}
			StringBuilder stringBuilder = new StringBuilder(basePath.ToString());
			if ('/' != stringBuilder[stringBuilder.Length - 1])
			{
				stringBuilder.Append('/');
			}
			stringBuilder.Append(relativePath);
			this.m_Path = MetabasePath.Canonicalize(stringBuilder.ToString());
		}

		// Token: 0x0601B442 RID: 111682 RVA: 0x0095EE3C File Offset: 0x0095D03C
		public string GetRelativePath()
		{
			int num = this.m_Path.IndexOf('/', "IIS://".Length);
			if (0 >= num)
			{
				return string.Empty;
			}
			return this.m_Path.Substring(num);
		}

		// Token: 0x17008A72 RID: 35442
		// (get) Token: 0x0601B443 RID: 111683 RVA: 0x0095EE77 File Offset: 0x0095D077
		public bool IsLocalhost
		{
			get
			{
				return this.m_Path.StartsWith("IIS://localhost/", StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x0601B444 RID: 111684 RVA: 0x0095EE8A File Offset: 0x0095D08A
		public override string ToString()
		{
			return this.m_Path;
		}

		// Token: 0x0601B445 RID: 111685 RVA: 0x0095EE94 File Offset: 0x0095D094
		private static string Canonicalize(string path)
		{
			return path.TrimEnd(new char[] { '/' });
		}

		// Token: 0x04011F40 RID: 73536
		private const string Scheme = "IIS";

		// Token: 0x04011F41 RID: 73537
		private const string SchemeDelimiter = "://";

		// Token: 0x04011F42 RID: 73538
		private const string AbsolutePrefix = "IIS://";

		// Token: 0x04011F43 RID: 73539
		private const string LocalHost = "localhost";

		// Token: 0x04011F44 RID: 73540
		private const string LocalRootPath = "IIS://localhost";

		// Token: 0x04011F45 RID: 73541
		private const string LocalRootBasePath = "IIS://localhost/";

		// Token: 0x04011F46 RID: 73542
		public static readonly MetabasePath LocalRoot = new MetabasePath("IIS://localhost");

		// Token: 0x04011F47 RID: 73543
		private string m_Path;
	}
}
