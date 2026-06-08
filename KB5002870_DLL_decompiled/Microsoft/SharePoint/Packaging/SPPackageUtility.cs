using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging;

internal static class SPPackageUtility
{
	private const long packagingDeadlockThreshold = 9437184L;

	private static object extractLock = new object();

	internal static void ExtractParts(List<PackagePart> parts, string absOutDirFullPath)
	{
		if (parts == null)
		{
			throw new ArgumentNullException("parts");
		}
		if (string.IsNullOrEmpty(absOutDirFullPath))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "absOutDirFullPath"));
		}
		foreach (PackagePart part in parts)
		{
			ExtractPart(part, absOutDirFullPath);
		}
	}

	internal static string ExtractPart(PackagePart part, string baseExtractDir)
	{
		return ExtractPart(part.GetStream(), part.Uri, baseExtractDir);
	}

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
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "baseExtractDir"));
		}
		string text = partUri.OriginalString.TrimStart('/');
		if (Path.IsPathRooted(text))
		{
			ULS.SendTraceTag(1053071u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPPackageUtility ExtractPart: The Part Uri '{0}' failed Path.IsPathRooted.", partUri);
			throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "PartUriInvalid", partUri));
		}
		string path = Path.Combine(baseExtractDir, text);
		string finalExtractionPath = Path.GetFullPath(path);
		if (!finalExtractionPath.StartsWith(baseExtractDir, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1053072u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPPackageUtility ExtractPart: finalExtractionPath  '{0}' does not contain the base extraction directory '{1}'", finalExtractionPath, baseExtractDir);
			throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "PartUriInvalid", partUri));
		}
		string absPartPathDir = Path.GetDirectoryName(finalExtractionPath);
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			if (!Directory.Exists(absPartPathDir))
			{
				ULS.SendTraceTag(1053074u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Creating directory '{0}'", absPartPathDir);
				Directory.CreateDirectory(absPartPathDir);
			}
			ULS.SendTraceTag(1053075u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Creating file '{0}'", finalExtractionPath);
			using FileStream destination = File.Create(finalExtractionPath);
			long num = 0L;
			try
			{
				num = partStream.Length;
				ULS.SendTraceTag(2371798u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Part stream length is '{0}'.", partStream.Length);
			}
			catch
			{
				ULS.SendTraceTag(2371799u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Part stream length cannot be determined.");
				num = 9437185L;
			}
			if (num > 9437184)
			{
				ULS.SendTraceTag(2371800u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Determined or estimated length is '{0}', locking before copying the stream.", num);
				lock (extractLock)
				{
					partStream.CopyTo(destination);
					return;
				}
			}
			ULS.SendTraceTag(2371801u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPPackageUtility: ExtractPart: Length is '{0}', not locking before copying the stream.", num);
			partStream.CopyTo(destination);
		});
		return finalExtractionPath;
	}

	internal static PackagePart GetTargetPartOfRelationship(PackagePart sourcePart, string relationshipName, bool throwIfNotExists)
	{
		if (sourcePart == null)
		{
			throw new ArgumentNullException("sourcePart");
		}
		if (string.IsNullOrEmpty(relationshipName))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "relationship"));
		}
		PackageRelationshipCollection relationshipsByType = sourcePart.GetRelationshipsByType(relationshipName);
		int num = relationshipsByType.Count();
		switch (num)
		{
		case 0:
			if (throwIfNotExists)
			{
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "WrongNumberofRelationshipTypeForSourcePart", relationshipName, sourcePart.Uri, 1, num));
			}
			return null;
		case 1:
		{
			PackageRelationship packageRelationship = relationshipsByType.First();
			if (packageRelationship.TargetMode == TargetMode.External)
			{
				string message = SPResource.GetString(CultureInfo.CurrentUICulture, "WrongAppRelationshipTargetMode", TargetMode.External.ToString(), packageRelationship.RelationshipType);
				throw new AppPackageValidationException(message);
			}
			return sourcePart.Package.GetPart(packageRelationship.TargetUri);
		}
		default:
			throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "WrongNumberofRelationshipTypeForSourcePart", relationshipName, sourcePart.Uri, 1, num));
		}
	}

	internal static IList<PackagePart> GetMultipleTargetPartsOfRelationship(PackagePart sourcePart, string relationshipName)
	{
		if (sourcePart == null)
		{
			throw new ArgumentNullException("sourcePart");
		}
		if (string.IsNullOrEmpty(relationshipName))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "relationship"));
		}
		PackageRelationshipCollection relationshipsByType = sourcePart.GetRelationshipsByType(relationshipName);
		int num = relationshipsByType.Count();
		if (num == 0)
		{
			return null;
		}
		List<PackagePart> list = new List<PackagePart>(num);
		foreach (PackageRelationship item in relationshipsByType)
		{
			if (item.TargetMode != TargetMode.Internal)
			{
				string message = SPResource.GetString(CultureInfo.CurrentUICulture, "WrongAppRelationshipTargetMode", item.TargetMode, item.RelationshipType);
				throw new AppPackageValidationException(message);
			}
			list.Add(sourcePart.Package.GetPart(item.TargetUri));
		}
		return list;
	}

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

	internal static string GetLocalPathFromPathUri(Uri pathUri)
	{
		string text = pathUri.OriginalString.Replace('/', '\\');
		return text.TrimStart('\\');
	}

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
		using (stream)
		{
			byte[] array = new byte[4096];
			int num = 0;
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
	}
}
