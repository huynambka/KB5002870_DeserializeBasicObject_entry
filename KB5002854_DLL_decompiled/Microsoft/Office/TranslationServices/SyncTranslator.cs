using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Conversions;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Word.Server;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.TranslationServices;

[ClientCallableType(ServerTypeId = "5286F36C-929C-49D8-BF42-39EFFC672AAF", SampleUrl = "{apiroot}/SyncTranslator({targetLanguage})")]
[Obsolete("This API is deprecated. Please use an alternative translation service going forward.", false)]
public class SyncTranslator : SyncConverter
{
	[Obsolete("This API is deprecated. Please use an alternative translation service going forward.", false)]
	public CultureInfo TargetLanguage => CultureInfo.GetCultureInfo(m_settings.TargetLanguage);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[Obsolete("This API is deprecated. Please use an alternative translation service going forward.", false)]
	public SaveBehavior OutputSaveBehavior
	{
		get
		{
			return m_settings.OutputSaveBehavior;
		}
		set
		{
			m_settings.OutputSaveBehavior = value;
		}
	}

	[Obsolete("This API is deprecated. Please use an alternative translation service going forward.", false)]
	public SyncTranslator(SPServiceContext context, CultureInfo targetLanguage)
		: base(TranslationJob.GetProxy(context), new TranslationJobSettings())
	{
		TranslationJob.SetTargetLanguage((TranslationServiceApplicationProxy)m_serviceAppProxy, m_settings, targetLanguage);
		m_subscriptionId = TranslationJob.GetSubscriptionId(context);
	}

	[ClientCallableMethod]
	[Obsolete("This API is deprecated. Please use an alternative translation service going forward.", false)]
	internal SyncTranslator(string targetLanguage)
		: this(SPServiceContext.Current, CultureInfo.GetCultureInfo(targetLanguage))
	{
	}

	[Obsolete("This API is deprecated. Please use an alternative translation service going forward.", false)]
	public TranslationItemInfo Translate(string inputFile, string outputFile)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		if (!TranslationJob.ValidateFileExtensions((TranslationServiceApplicationProxy)m_serviceAppProxy, inputFile, outputFile, out var blocked))
		{
			return GetFileUnsupportedResult(inputFile, outputFile, blocked);
		}
		SPSite val = new SPSite(inputFile);
		TranslationItemInfo translationItemInfo;
		try
		{
			SPSite val2 = new SPSite(outputFile);
			try
			{
				SPWeb val3 = val.OpenWeb();
				try
				{
					SPWeb val4 = val2.OpenWeb();
					try
					{
						SPFile file = val3.GetFile(inputFile);
						SPFile file2 = val4.GetFile(outputFile);
						SPList inputList = val3.Lists[file.ParentFolder.ParentListId];
						SPList outputList = val4.Lists[file2.ParentFolder.ParentListId];
						string text = Path.GetExtension(inputFile).TrimStart('.').ToLowerInvariant();
						bool flag = string.CompareOrdinal(text, "aspx") == 0;
						FolderIterator folderIterator = new FolderIterator(inputList, file.ParentFolder, outputList, file2.ParentFolder, recurse: false, m_settings);
						folderIterator.CheckSingleItem(file, file2, checkFileSize: false);
						List<byte[]> inputStream;
						if (flag)
						{
							inputStream = WikiPageUtilities.LoadWikiPage(file);
						}
						else
						{
							using Stream stream = file.OpenBinaryStream();
							inputStream = StreamUtil.LoadStreamIntoByteChunks(stream);
						}
						translationItemInfo = Translate(inputStream, out var outputStreamInBytes, text);
						if (translationItemInfo.Succeeded)
						{
							if (flag)
							{
								WikiPageUtilities.SaveWikiPage(file, file2, outputStreamInBytes, m_settings.OutputSaveBehavior != SaveBehavior.NeverOverwrite);
							}
							else
							{
								val4.Files.Add(outputFile, (Stream)new MemoryStream(outputStreamInBytes), m_settings.OutputSaveBehavior != SaveBehavior.NeverOverwrite);
							}
						}
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		translationItemInfo.InputFile = inputFile;
		translationItemInfo.OutputFile = outputFile;
		return translationItemInfo;
	}

	[ClientCallableMethod(Name = "Translate")]
	[Obsolete("This API is deprecated. Please use an alternative translation service going forward.", false)]
	internal TranslationItemInfo TranslateClient(string inputFile, string outputFile)
	{
		return Translate(TranslationJob.GetFileAbsoluteUrl(inputFile), TranslationJob.GetFileAbsoluteUrl(outputFile));
	}

	[Obsolete("This API is deprecated. Please use an alternative translation service going forward.", false)]
	public TranslationItemInfo Translate(byte[] inputStreamInBytes, out byte[] outputStreamInBytes, string fileExtension)
	{
		if (inputStreamInBytes == null)
		{
			throw new ArgumentNullException("inputStreamInBytes");
		}
		if (!TranslationJob.ValidateFileExtension((TranslationServiceApplicationProxy)m_serviceAppProxy, fileExtension, out var blocked))
		{
			outputStreamInBytes = null;
			return GetFileUnsupportedResult(null, null, blocked);
		}
		List<byte[]> list = StreamUtil.LoadByteArrayIntoByteChunks(inputStreamInBytes);
		if (list == null)
		{
			throw new ArgumentException(ResourceHelper.FormatString(LocStringId.InvalidInputFile, "inputStreamInBytes"));
		}
		return Translate(list, out outputStreamInBytes, fileExtension);
	}

	[Obsolete("This API is deprecated. Please use an alternative translation service going forward.", false)]
	public TranslationItemInfo Translate(Stream inputStream, Stream outputStream, string fileExtension)
	{
		if (outputStream == null)
		{
			throw new ArgumentNullException("outputStream");
		}
		byte[] outputStreamInBytes;
		TranslationItemInfo translationItemInfo = Translate(inputStream, out outputStreamInBytes, fileExtension);
		if (translationItemInfo.Succeeded)
		{
			outputStream.Write(outputStreamInBytes, 0, outputStreamInBytes.Length);
		}
		return translationItemInfo;
	}

	[Obsolete("This API is deprecated. Please use an alternative translation service going forward.", false)]
	internal TranslationItemInfo Translate(Stream inputStream, out byte[] outputStreamInBytes, string fileExtension)
	{
		if (inputStream == null)
		{
			throw new ArgumentNullException("inputStream");
		}
		outputStreamInBytes = null;
		if (!TranslationJob.ValidateFileExtension((TranslationServiceApplicationProxy)m_serviceAppProxy, fileExtension, out var blocked))
		{
			return GetFileUnsupportedResult(null, null, blocked);
		}
		List<byte[]> list = StreamUtil.LoadStreamIntoByteChunks(inputStream);
		if (list == null)
		{
			throw new ArgumentException(ResourceHelper.FormatString(LocStringId.InvalidInputFile, "inputStream"));
		}
		return Translate(list, out outputStreamInBytes, fileExtension);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonJavaScript)]
	[Obsolete("This API is deprecated. Please use an alternative translation service going forward.", false)]
	internal Stream TranslateStream(Stream inputFile, string fileExtension)
	{
		if (!((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)6))
		{
			throw new UnauthorizedAccessException();
		}
		byte[] outputStreamInBytes;
		TranslationItemInfo translationItemInfo = Translate(inputFile, out outputStreamInBytes, fileExtension);
		if (!translationItemInfo.Succeeded)
		{
			throw new ApplicationException(translationItemInfo.ErrorMessage);
		}
		return new MemoryStream(outputStreamInBytes);
	}

	private TranslationItemInfo Translate(List<byte[]> inputStream, out byte[] outputStreamInBytes, string fileExtension)
	{
		if (!SPKillSwitch.IsActivated(new Guid("{247DFA70-34E7-452E-9B67-2B16B59A8190}"), "1/31/2018", "UserEngagement for all Translation requests"))
		{
			SPUserEngagement.WriteLog("SyncTranslate", new Dictionary<string, object> { { "FileExtension", fileExtension } });
		}
		int num = 0;
		foreach (byte[] item in inputStream)
		{
			num = checked(num + item.Length);
		}
		TranslationItemInfo translationItemInfo = new TranslationItemInfo();
		translationItemInfo.StartTime = DateTime.Now;
		if (num > ((TranslationServiceApplicationProxy)m_serviceAppProxy).GetMaxFileSize(fileExtension))
		{
			outputStreamInBytes = null;
			translationItemInfo.CompleteTime = translationItemInfo.StartTime;
			translationItemInfo.Canceled = true;
			translationItemInfo.ErrorCode = 14;
			return translationItemInfo;
		}
		Result? result = Convert(inputStream, out outputStreamInBytes, fileExtension);
		if (result.HasValue)
		{
			translationItemInfo.ErrorCode = (int)result.Value;
			if (result.Value == Result.SyncConversionNotAllowed || result.Value == Result.ItemExceededMaxSyncConversion)
			{
				translationItemInfo.Canceled = true;
			}
		}
		translationItemInfo.CompleteTime = DateTime.Now;
		return translationItemInfo;
	}

	private TranslationItemInfo GetFileUnsupportedResult(string inputFile, string outputFile, bool blocked)
	{
		TranslationItemInfo translationItemInfo = new TranslationItemInfo();
		DateTime? startTime = (translationItemInfo.CompleteTime = DateTime.Now);
		translationItemInfo.StartTime = startTime;
		translationItemInfo.InputFile = inputFile;
		translationItemInfo.OutputFile = outputFile;
		translationItemInfo.Canceled = true;
		translationItemInfo.ErrorCode = (blocked ? 19 : 20);
		return translationItemInfo;
	}
}
