using System;
using System.IO;

namespace Microsoft.Office.Web.Common.RequestPipe;

public class ValidateOutputUtil
{
	private static readonly byte[] _pdfSignature = new byte[5] { 37, 80, 68, 70, 45 };

	private static readonly byte[] _pngSignature = new byte[8] { 137, 80, 78, 71, 13, 10, 26, 10 };

	private static readonly byte[] _jpgSignature = new byte[2] { 255, 216 };

	private static bool IsPrefixArray(byte[] source, byte[] prefix)
	{
		if (source.Length < prefix.Length)
		{
			return false;
		}
		for (int i = 0; i < prefix.Length; i = checked(i + 1))
		{
			if (source[i] != prefix[i])
			{
				return false;
			}
		}
		return true;
	}

	public static ValidationResult IsValidImage(Stream fs)
	{
		if (fs == null)
		{
			return ValidationResult.Failure;
		}
		byte[] array = new byte[Math.Max(_pngSignature.Length, _jpgSignature.Length)];
		fs.Seek(0L, SeekOrigin.Begin);
		if (fs.Length >= Math.Min(_pngSignature.Length, _jpgSignature.Length))
		{
			fs.Read(array, 0, array.Length);
			if (IsPrefixArray(array, _pngSignature) || IsPrefixArray(array, _jpgSignature))
			{
				return ValidationResult.Success;
			}
		}
		return ValidationResult.Failure;
	}

	public static ValidationResult IsValidImage(FileItem fileItem)
	{
		if (fileItem == null)
		{
			throw new ArgumentNullException("fileItem");
		}
		ValidationResult validationResult = ValidationResult.Failure;
		try
		{
			using FileStream fs = fileItem.GetFileStream();
			validationResult = IsValidImage(fs);
		}
		catch (IOException ex)
		{
			Log.TraceTag(1664379763u, (LogCategory)684, Log.Level.Info, "IO exception while validating images {0}", ex);
		}
		if (validationResult == ValidationResult.Failure)
		{
			Log.TraceTag(1664379764u, (LogCategory)684, Log.Level.Warning, "Image validation failed");
		}
		return validationResult;
	}

	public static ValidationResult IsValidPdfDocument(FileItem fileItem)
	{
		if (fileItem == null)
		{
			throw new ArgumentNullException("fileItem");
		}
		ValidationResult result = ValidationResult.Failure;
		byte[] array = new byte[_pdfSignature.Length];
		try
		{
			using FileStream fileStream = fileItem.GetFileStream();
			fileStream.Seek(0L, SeekOrigin.Begin);
			if (fileStream.Length >= _pdfSignature.Length)
			{
				fileStream.Read(array, 0, array.Length);
				if (IsPrefixArray(array, _pdfSignature))
				{
					result = ValidationResult.Success;
				}
			}
		}
		catch (IOException ex)
		{
			Log.TraceTag(1668101240u, (LogCategory)684, Log.Level.Warning, "IO exception while validating pdf {0}", ex);
		}
		return result;
	}
}
