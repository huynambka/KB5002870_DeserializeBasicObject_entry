using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020015B0 RID: 5552
	[SubsetCallableType]
	[ClientCallableType(Name = "ResourcePath", ServerTypeId = "{a265a356-274b-4e6c-b0ef-bbc22bd0969a}", IsBeta = true, ValueObject = true, ConstraintTargetPropertyName = "DecodedUrl")]
	[Serializable]
	public class SPResourcePath
	{
		// Token: 0x17004511 RID: 17681
		// (get) Token: 0x0600E277 RID: 57975 RVA: 0x00593F2F File Offset: 0x0059212F
		[ClientCallable(IsBeta = true)]
		public string DecodedUrl
		{
			get
			{
				return this.m_path;
			}
		}

		// Token: 0x0600E278 RID: 57976 RVA: 0x00593F37 File Offset: 0x00592137
		public override string ToString()
		{
			return this.m_path;
		}

		// Token: 0x0600E279 RID: 57977 RVA: 0x00593F3F File Offset: 0x0059213F
		public Uri ToUri()
		{
			return SPResourcePath.ToUri(this);
		}

		// Token: 0x0600E27A RID: 57978 RVA: 0x00593F47 File Offset: 0x00592147
		public Uri ToUri(UriKind uriKind)
		{
			return SPResourcePath.ToUri(this, uriKind);
		}

		// Token: 0x0600E27B RID: 57979 RVA: 0x00593F50 File Offset: 0x00592150
		public static bool operator ==(SPResourcePath path1, SPResourcePath path2)
		{
			return SPResourcePath.Equals(path1, path2);
		}

		// Token: 0x0600E27C RID: 57980 RVA: 0x00593F59 File Offset: 0x00592159
		public static bool operator !=(SPResourcePath path1, SPResourcePath path2)
		{
			return !SPResourcePath.Equals(path1, path2);
		}

		// Token: 0x0600E27D RID: 57981 RVA: 0x00593F65 File Offset: 0x00592165
		public static bool Equals(SPResourcePath path1, SPResourcePath path2)
		{
			return SPResourcePath.Equals(path1, path2, StringComparison.Ordinal);
		}

		// Token: 0x0600E27E RID: 57982 RVA: 0x00593F6F File Offset: 0x0059216F
		public static bool Equals(SPResourcePath path1, SPResourcePath path2, StringComparison comparison)
		{
			return object.ReferenceEquals(path1, path2) || (!object.ReferenceEquals(path1, null) && !object.ReferenceEquals(path2, null) && string.Equals(path1.m_path, path2.m_path, comparison));
		}

		// Token: 0x0600E27F RID: 57983 RVA: 0x00593FA2 File Offset: 0x005921A2
		public override int GetHashCode()
		{
			if (this.m_path == null)
			{
				return 0;
			}
			return this.m_path.GetHashCode();
		}

		// Token: 0x0600E280 RID: 57984 RVA: 0x00593FBC File Offset: 0x005921BC
		public override bool Equals(object other)
		{
			SPResourcePath spresourcePath = other as SPResourcePath;
			return !object.ReferenceEquals(spresourcePath, null) && SPResourcePath.Equals(this, spresourcePath);
		}

		// Token: 0x0600E281 RID: 57985 RVA: 0x00593FE2 File Offset: 0x005921E2
		public bool Equals(SPResourcePath other)
		{
			return SPResourcePath.Equals(this, other);
		}

		// Token: 0x0600E282 RID: 57986 RVA: 0x00593FEB File Offset: 0x005921EB
		public bool Equals(SPResourcePath other, StringComparison comparison)
		{
			return SPResourcePath.Equals(this, other, comparison);
		}

		// Token: 0x0600E283 RID: 57987 RVA: 0x00593FF5 File Offset: 0x005921F5
		internal static SPResourcePath Concat(SPResourcePath path1, SPResourcePath path2)
		{
			return new SPResourcePath(SPResourcePath.GetDecodedUrlOrDefault(path1) + SPResourcePath.GetDecodedUrlOrDefault(path2));
		}

		// Token: 0x0600E284 RID: 57988 RVA: 0x0059400D File Offset: 0x0059220D
		internal static SPResourcePath Concat(SPResourcePath path1, SPResourcePath path2, SPResourcePath path3)
		{
			return new SPResourcePath(SPResourcePath.GetDecodedUrlOrDefault(path1) + SPResourcePath.GetDecodedUrlOrDefault(path2) + SPResourcePath.GetDecodedUrlOrDefault(path3));
		}

		// Token: 0x0600E285 RID: 57989 RVA: 0x0059402B File Offset: 0x0059222B
		internal static SPResourcePath Concat(SPResourcePath path1, SPResourcePath path2, SPResourcePath path3, SPResourcePath path4)
		{
			return new SPResourcePath(SPResourcePath.GetDecodedUrlOrDefault(path1) + SPResourcePath.GetDecodedUrlOrDefault(path2) + SPResourcePath.GetDecodedUrlOrDefault(path3) + SPResourcePath.GetDecodedUrlOrDefault(path4));
		}

		// Token: 0x0600E286 RID: 57990 RVA: 0x0059404F File Offset: 0x0059224F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static SPResourcePath FromDecodedUrl(string path)
		{
			if (path == null)
			{
				return null;
			}
			return new SPResourcePath(path);
		}

		// Token: 0x0600E287 RID: 57991 RVA: 0x0059405C File Offset: 0x0059225C
		internal static SPResourcePath FromDecodedUrlUnsafe(string path, bool bNoTrace = false)
		{
			if (path == null)
			{
				return null;
			}
			return new SPResourcePath(path);
		}

		// Token: 0x0600E288 RID: 57992 RVA: 0x00594069 File Offset: 0x00592269
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static SPResourcePath FromLegacyUrl(string url)
		{
			return SPResourcePath.FromNonCanonicalUrl(url);
		}

		// Token: 0x0600E289 RID: 57993 RVA: 0x00594071 File Offset: 0x00592271
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static SPResourcePath FromUri(Uri uri)
		{
			return SPResourcePath.FromUriToString(uri);
		}

		// Token: 0x0600E28A RID: 57994 RVA: 0x00594079 File Offset: 0x00592279
		internal static SPResourcePath FromNonCanonicalUrl(string url)
		{
			if (url == null)
			{
				return null;
			}
			return SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathDecode(Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(url, false), false));
		}

		// Token: 0x0600E28B RID: 57995 RVA: 0x00594094 File Offset: 0x00592294
		internal static SPResourcePath FromNonCanonicalDecodedUrl(string url)
		{
			if (url == null)
			{
				return null;
			}
			if (!string.Equals(url, "/", StringComparison.Ordinal))
			{
				url = url.TrimEnd(new char[] { '/' });
			}
			return SPResourcePath.FromDecodedUrl(url);
		}

		// Token: 0x0600E28C RID: 57996 RVA: 0x005940CF File Offset: 0x005922CF
		internal static SPResourcePath FromStorePath(StorePath sp)
		{
			if (sp.strPath == null)
			{
				return null;
			}
			return new SPResourcePath(sp.strPath);
		}

		// Token: 0x0600E28D RID: 57997 RVA: 0x005940E8 File Offset: 0x005922E8
		internal static string GetDecodedUrlOrDefault(SPResourcePath path)
		{
			if (!(path != null))
			{
				return null;
			}
			return path.DecodedUrl;
		}

		// Token: 0x0600E28E RID: 57998 RVA: 0x005940FB File Offset: 0x005922FB
		public static string ToDecodedUrl(SPResourcePath path)
		{
			if (!(path != null))
			{
				return null;
			}
			return path.DecodedUrl;
		}

		// Token: 0x0600E28F RID: 57999 RVA: 0x0059410E File Offset: 0x0059230E
		internal static SPResourcePath FromUriToString(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			return SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathDecode(uri.ToString(), false));
		}

		// Token: 0x0600E290 RID: 58000 RVA: 0x00594138 File Offset: 0x00592338
		internal static StorePath ToStorePath(SPResourcePath path)
		{
			StorePath storePath = default(StorePath);
			if (path != null)
			{
				storePath.strPath = path.m_path;
			}
			return storePath;
		}

		// Token: 0x0600E291 RID: 58001 RVA: 0x00594164 File Offset: 0x00592364
		internal static Uri ToUri(SPResourcePath path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			string text = SPHttpUtility.UrlPathEncode(path.DecodedUrl, false);
			return new Uri(text);
		}

		// Token: 0x0600E292 RID: 58002 RVA: 0x00594198 File Offset: 0x00592398
		internal static Uri ToUri(SPResourcePath path, UriKind uriKind)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			string text = SPHttpUtility.UrlPathEncode(path.DecodedUrl, false);
			return new Uri(text, uriKind);
		}

		// Token: 0x0600E293 RID: 58003 RVA: 0x005941CD File Offset: 0x005923CD
		public static bool IsNullOrEmpty(SPResourcePath path)
		{
			return path == null || string.IsNullOrEmpty(path.DecodedUrl);
		}

		// Token: 0x0600E294 RID: 58004 RVA: 0x005941E5 File Offset: 0x005923E5
		private SPResourcePath(string path)
		{
			SPResourcePath.InspectInputChars(path);
			this.m_path = path;
		}

		// Token: 0x0600E295 RID: 58005 RVA: 0x005941FC File Offset: 0x005923FC
		private static void InspectInputChars(string path)
		{
			int num;
			if (SPFarm.CheckFlag(ServerDebugFlags.LogPoundPercentInPath) && path != null && (num = path.IndexOfAny(SPResourcePath.InspectChars)) >= 0)
			{
				foreach (string text in SPResourcePath.ExcludedPaths)
				{
					int num2 = path.IndexOf(text, StringComparison.OrdinalIgnoreCase);
					if (num2 >= 0 && num2 < num)
					{
						return;
					}
				}
				ULS.SendTraceTag(19207619U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Path contains inspectable characters [BadChar:{0}][CallStack:{1}]", new object[]
				{
					path[num],
					Environment.StackTrace
				});
			}
		}

		// Token: 0x04008E92 RID: 36498
		private static readonly char[] InspectChars = new char[] { '%', '#', '?' };

		// Token: 0x04008E93 RID: 36499
		internal static readonly SPResourcePath EmptyPath = new SPResourcePath(string.Empty);

		// Token: 0x04008E94 RID: 36500
		internal static readonly SPResourcePath DirectorySeparator = new SPResourcePath("/");

		// Token: 0x04008E95 RID: 36501
		private static string[] ExcludedPaths = new string[] { "/_api/", "/_layouts/", "/_vti_bin/" };

		// Token: 0x04008E96 RID: 36502
		private string m_path;
	}
}
