using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D5D RID: 7517
	internal static class SPPackageUtility
	{
		// Token: 0x0601296D RID: 76141 RVA: 0x0072242C File Offset: 0x0072062C
		internal static void ExtractParts(List<PackagePart> parts, string absOutDirFullPath)
		{
			if (parts == null)
			{
				throw new ArgumentNullException("parts");
			}
			if (string.IsNullOrEmpty(absOutDirFullPath))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "absOutDirFullPath" }));
			}
			foreach (PackagePart packagePart in parts)
			{
				SPPackageUtility.ExtractPart(packagePart, absOutDirFullPath);
			}
		}

		// Token: 0x0601296E RID: 76142 RVA: 0x007224B8 File Offset: 0x007206B8
		internal static string ExtractPart(PackagePart part, string baseExtractDir)
		{
			return SPPackageUtility.ExtractPart(part.GetStream(), part.Uri, baseExtractDir);
		}

		// Token: 0x0601296F RID: 76143 RVA: 0x00722684 File Offset: 0x00720884
		internal static string ExtractPart(Stream partStream, Uri partUri, string baseExtractDir)
		{
			if (partStream == null)
			{
				throw new ArgumentNullException("partStream");
			}
			if (partUri == null)
			{
				throw new ArgumentNullException("partUri");
			}
			if (string.IsNullOrEmpty(baseExtractDir))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "baseExtractDir" }));
			}
			string text = partUri.OriginalString.TrimStart(new char[] { '/' });
			if (Path.IsPathRooted(text))
			{
				ULS.SendTraceTag(1053071U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPPackageUtility ExtractPart: The Part Uri '{0}' failed Path.IsPathRooted.", new object[] { partUri });
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "PartUriInvalid", new object[] { partUri }));
			}
			string text2 = Path.Combine(baseExtractDir, text);
			string finalExtractionPath = Path.GetFullPath(text2);
			if (!finalExtractionPath.StartsWith(baseExtractDir, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(1053072U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPPackageUtility ExtractPart: finalExtractionPath  '{0}' does not contain the base extraction directory '{1}'", new object[] { finalExtractionPath, baseExtractDir });
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "PartUriInvalid", new object[] { partUri }));
			}
			string absPartPathDir = Path.GetDirectoryName(finalExtractionPath);
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				if (!Directory.Exists(absPartPathDir))
				{
					ULS.SendTraceTag(1053074U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Creating directory '{0}'", new object[] { absPartPathDir });
					Directory.CreateDirectory(absPartPathDir);
				}
				ULS.SendTraceTag(1053075U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Creating file '{0}'", new object[] { finalExtractionPath });
				using (FileStream fileStream = File.Create(finalExtractionPath))
				{
					long num = 0L;
					try
					{
						num = partStream.Length;
						ULS.SendTraceTag(2371798U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Part stream length is '{0}'.", new object[] { partStream.Length });
					}
					catch
					{
						ULS.SendTraceTag(2371799U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Part stream length cannot be determined.");
						num = 9437185L;
					}
					if (num > 9437184L)
					{
						ULS.SendTraceTag(2371800U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Determined or estimated length is '{0}', locking before copying the stream.", new object[] { num });
						lock (SPPackageUtility.extractLock)
						{
							partStream.CopyTo(fileStream);
							goto IL_016E;
						}
					}
					ULS.SendTraceTag(2371801U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Length is '{0}', not locking before copying the stream.", new object[] { num });
					partStream.CopyTo(fileStream);
					IL_016E:;
				}
			});
			return finalExtractionPath;
		}

		// Token: 0x06012970 RID: 76144 RVA: 0x00722800 File Offset: 0x00720A00
		internal static PackagePart GetTargetPartOfRelationship(PackagePart sourcePart, string relationshipName, bool throwIfNotExists)
		{
			if (sourcePart == null)
			{
				throw new ArgumentNullException("sourcePart");
			}
			if (string.IsNullOrEmpty(relationshipName))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "relationship" }));
			}
			PackageRelationshipCollection relationshipsByType = sourcePart.GetRelationshipsByType(relationshipName);
			int num = relationshipsByType.Count<PackageRelationship>();
			if (num == 0)
			{
				if (throwIfNotExists)
				{
					throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "WrongNumberofRelationshipTypeForSourcePart", new object[] { relationshipName, sourcePart.Uri, 1, num }));
				}
				return null;
			}
			else
			{
				if (num != 1)
				{
					throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "WrongNumberofRelationshipTypeForSourcePart", new object[] { relationshipName, sourcePart.Uri, 1, num }));
				}
				PackageRelationship packageRelationship = relationshipsByType.First<PackageRelationship>();
				if (packageRelationship.TargetMode == TargetMode.External)
				{
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "WrongAppRelationshipTargetMode", new object[]
					{
						TargetMode.External.ToString(),
						packageRelationship.RelationshipType
					});
					throw new AppPackageValidationException(@string);
				}
				return sourcePart.Package.GetPart(packageRelationship.TargetUri);
			}
		}

		// Token: 0x06012971 RID: 76145 RVA: 0x0072294C File Offset: 0x00720B4C
		internal static IList<PackagePart> GetMultipleTargetPartsOfRelationship(PackagePart sourcePart, string relationshipName)
		{
			if (sourcePart == null)
			{
				throw new ArgumentNullException("sourcePart");
			}
			if (string.IsNullOrEmpty(relationshipName))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "relationship" }));
			}
			PackageRelationshipCollection relationshipsByType = sourcePart.GetRelationshipsByType(relationshipName);
			int num = relationshipsByType.Count<PackageRelationship>();
			if (num == 0)
			{
				return null;
			}
			List<PackagePart> list = new List<PackagePart>(num);
			foreach (PackageRelationship packageRelationship in relationshipsByType)
			{
				if (packageRelationship.TargetMode != TargetMode.Internal)
				{
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "WrongAppRelationshipTargetMode", new object[] { packageRelationship.TargetMode, packageRelationship.RelationshipType });
					throw new AppPackageValidationException(@string);
				}
				list.Add(sourcePart.Package.GetPart(packageRelationship.TargetUri));
			}
			return list;
		}

		// Token: 0x06012972 RID: 76146 RVA: 0x00722A48 File Offset: 0x00720C48
		internal static Guid XorGuids(Guid g1, Guid g2)
		{
			byte[] array = g1.ToByteArray();
			byte[] array2 = g2.ToByteArray();
			byte[] array3 = new byte[16];
			byte[] array4 = array3;
			for (int i = 0; i < 16; i++)
			{
				array4[i] ^= array[i];
				array4[i] ^= array2[i];
			}
			return new Guid(array4);
		}

		// Token: 0x06012973 RID: 76147 RVA: 0x00722A9C File Offset: 0x00720C9C
		internal static string GetLocalPathFromPathUri(Uri pathUri)
		{
			string text = pathUri.OriginalString.Replace('/', '\\');
			return text.TrimStart(new char[] { '\\' });
		}

		// Token: 0x06012974 RID: 76148 RVA: 0x00722AD0 File Offset: 0x00720CD0
		internal static void HashStreamUsingTransformBlock(HashAlgorithm hashAlgorithm, Stream stream)
		{
			if (hashAlgorithm == null)
			{
				throw new ArgumentNullException("hashAlgorithm");
			}
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			try
			{
				byte[] array = new byte[4096];
				int num;
				do
				{
					num = stream.Read(array, 0, 4096);
					if (num > 0)
					{
						hashAlgorithm.TransformBlock(array, 0, num, array, 0);
					}
				}
				while (num > 0);
			}
			finally
			{
				if (stream != null)
				{
					((IDisposable)stream).Dispose();
				}
			}
		}

		// Token: 0x0400C3C9 RID: 50121
		private const long packagingDeadlockThreshold = 9437184L;

		// Token: 0x0400C3CA RID: 50122
		private static object extractLock = new object();
	}
}
