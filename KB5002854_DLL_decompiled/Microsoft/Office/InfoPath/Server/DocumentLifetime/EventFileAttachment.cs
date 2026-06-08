using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventFileAttachment : Event
{
	private enum Arguments
	{
		ControlId,
		unused1,
		unused2,
		ArgumentCount
	}

	internal const string FileUploadControlId = "FileAttachmentUpload";

	protected string _controlId;

	private static SqmBucketData<InfoPathSqmId>[] FileSizeSqmBucket = new SqmBucketData<InfoPathSqmId>[8]
	{
		new SqmBucketData<InfoPathSqmId>(InfoPathSqmId.DATAID_IPFSFILEATTACHMENTSIZE0_100KB, 0uL),
		new SqmBucketData<InfoPathSqmId>(InfoPathSqmId.DATAID_IPFSFILEATTACHMENTSIZE100_500KB, 100uL),
		new SqmBucketData<InfoPathSqmId>(InfoPathSqmId.DATAID_IPFSFILEATTACHMENTSIZE500_1024KB, 500uL),
		new SqmBucketData<InfoPathSqmId>(InfoPathSqmId.DATAID_IPFSFILEATTACHMENTSIZE1024_3072KB, 1024uL),
		new SqmBucketData<InfoPathSqmId>(InfoPathSqmId.DATAID_IPFSFILEATTACHMENTSIZE3072_5120KB, 3072uL),
		new SqmBucketData<InfoPathSqmId>(InfoPathSqmId.DATAID_IPFSFILEATTACHMENTSIZE5120_10240KB, 5120uL),
		new SqmBucketData<InfoPathSqmId>(InfoPathSqmId.DATAID_IPFSFILEATTACHMENTSIZE10240_20480KB, 10240uL),
		new SqmBucketData<InfoPathSqmId>(InfoPathSqmId.DATAID_IPFSFILEATTACHMENTSIZEMORETHAN20480KB, 20480uL)
	};

	private static StringDictionary _infoPathBlockedExtensionList = new StringDictionary();

	protected EventType _Type;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => _Type;

	internal override bool ChangesDocument => true;

	internal string ControlId => _controlId;

	internal EventFileAttachment(EventType fileAttachmentType)
	{
		_Type = fileAttachmentType;
	}

	internal override List<EventBindingInfo> GetEventBindingInfo(BindingServices bindingServices, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments)
	{
		return Event.GetEventBindingInfoFromControl(bindingServices, dataObjectDocuments, _controlId);
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		if (argumentIndex == 0)
		{
			_controlId = argument;
		}
		return true;
	}

	private void SetAttachmentFullTrust(Document document, BindingServices bindingServices, HttpPostedFile file)
	{
		if (ValidateUploadedFile(file.FileName, document))
		{
			byte[] array = new byte[file.ContentLength];
			file.InputStream.Read(array, 0, file.ContentLength);
			string fileName = Path.GetFileName(file.FileName);
			SetAttachmentHelper(bindingServices, array, fileName);
		}
	}

	private void SetAttachmentHelper(BindingServices bindingServices, byte[] fileStream, string fileName)
	{
		XPathNavigator node = null;
		BaseControl baseControl = PrepareControlForAttachment(bindingServices, out node);
		if (baseControl != null && node != null)
		{
			baseControl.SetAttachment(fileStream, fileName, node);
		}
	}

	private BaseControl PrepareControlForAttachment(BindingServices bindingServices, out XPathNavigator node)
	{
		node = bindingServices.GetNodeById(_controlId);
		BaseControl baseControl = bindingServices.GetSnippetElementById(_controlId)?.BaseControl;
		if (node == null || baseControl == null)
		{
			ULS.SendTraceTag(1831892338u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Invalid control: {0}", (HttpContext.Current != null) ? HttpContext.Current.Request.Url.ToString() : "PTC process");
			return null;
		}
		XmlUtils.RemoveXsiNil(node);
		return baseControl;
	}

	internal static bool ValidateUploadedFile(string fileName, Document document)
	{
		if (IsInvalidExtension(fileName, out var extension))
		{
			string message = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentBlockedFileTypeUpload), new object[1] { SPHttpUtility.HtmlEncode(extension) });
			document.UserMessages.AddWarningMessage(message);
			return false;
		}
		return true;
	}

	internal static bool IsInvalidExtension(string fileName, out string extension)
	{
		extension = "";
		try
		{
			string pattern = "(\\s*\\.+\\s*)+$";
			Match match = Regex.Match(fileName, pattern);
			fileName = Regex.Replace(fileName, pattern, "");
			extension = Path.GetExtension(fileName);
			if (match.Success)
			{
				extension += match.Value;
				return true;
			}
			extension = extension.Trim();
			if (string.IsNullOrEmpty(extension))
			{
				return false;
			}
			string text = extension.Substring(1);
			if (IsInInfoPathBlockedExtensionList(text))
			{
				return true;
			}
			SPWebApplication webApplication = SPContext.Current.Site.WebApplication;
			if ((SPPersistedObject)(object)webApplication != (SPPersistedObject)null && webApplication.BlockedFileExtensions.Contains(text))
			{
				return true;
			}
			return false;
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1831892339u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Unknown file extension found in file attachment extension");
			return true;
		}
	}

	private static bool IsInInfoPathBlockedExtensionList(string extension)
	{
		if (_infoPathBlockedExtensionList.Count == 0)
		{
			lock (_infoPathBlockedExtensionList)
			{
				if (_infoPathBlockedExtensionList.Count == 0)
				{
					string text = "ADE,ADP,APP,ASP,BAS,BAT,CER,CHM,CMD,CNT,COM,CPL,CRT,CSH,EXE,FXP,GADGET,HLP,HPJ,HTA,INF,INS,ISP,ITS,JS,JSE,KSH,LNK,MAD,MAF,MAG,MAM,MAQ,MAR,MAS,MAT,MAU,MAV,MAW,MDA,MDB,MDE,MDT,MDW,MDZ,MSC,MSI,MSP,MST,OPS,PCD,PIF,PRF,PRG,PS1,PS1XML,PS2,PS2XML,PSC1,PSC2,PST,REG,SCF,SCR,SCT,SHB,SHS,TMP,URL,VB,VBE,VBS,VSMACROS,VSS,VST,VSW,WS,WSC,WSF,WSH";
					string[] array = text.Split(',');
					string[] array2 = array;
					foreach (string text2 in array2)
					{
						_infoPathBlockedExtensionList.Add(text2, text2);
					}
				}
			}
		}
		return _infoPathBlockedExtensionList.ContainsKey(extension.ToUpperInvariant());
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		if ((HttpContext.Current == null || HttpContext.Current.Request == null) && !PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			return;
		}
		if (Type == EventType.FileAttachment && !document.IsFileAttachmentPresent)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FileAttachmentUploadError);
		}
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			GlobalPTCContext item = GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData);
			item.TryGetFileAttachmentData(_controlId, out var fileData, out var fileName);
			if (fileData != null && !string.IsNullOrEmpty(fileName))
			{
				SetAttachmentHelper(bindingServices, fileData, fileName);
			}
			return;
		}
		HttpRequest request = HttpContext.Current.Request;
		if (request.Files == null || request.Files.Count == 0 || request.Files["FileAttachmentUpload"] == null)
		{
			document.UserMessages.AddAlert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentUploadFileMissingError));
			return;
		}
		HttpPostedFile file = request.Files["FileAttachmentUpload"];
		if (ValidateFileSize(document, file))
		{
			SetAttachmentFullTrust(document, bindingServices, file);
		}
	}

	internal static bool ValidateFileSize(Document document, HttpPostedFile file)
	{
		if (file == null || file.ContentLength <= 0)
		{
			document.UserMessages.AddAlert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentUploadFileMissingOrZeroByteError));
			return false;
		}
		InfoPathSqm.IncrementInfoPathSqmBucketCounter(FileSizeSqmBucket, (ulong)(file.ContentLength / 1024));
		int sessionThresholdForFileAttachment = GetSessionThresholdForFileAttachment();
		int estimatedSessionSize = document.GetEstimatedSessionSize();
		if (estimatedSessionSize + file.ContentLength >= sessionThresholdForFileAttachment)
		{
			document.UserMessages.AddAlert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentUploadFileSizeError));
			return false;
		}
		return true;
	}

	private static int GetSessionThresholdForFileAttachment()
	{
		try
		{
			int maxSizeOfUserFormState = FormsServiceHelper.MaxSizeOfUserFormState;
			return maxSizeOfUserFormState + ThresholdForFileAttachment(maxSizeOfUserFormState);
		}
		catch (OverflowException)
		{
			ULS.ShipAssertTag(1831892341u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected overflow getting file attachment session state threshold");
			return int.MaxValue;
		}
	}

	internal static int ThresholdForFileAttachment(int sessionThreshold)
	{
		return (int)((double)sessionThreshold * 0.5);
	}

	internal virtual byte[] GetAttachmentStream(HttpPostedFile file, Document document, out string fileName)
	{
		byte[] array = null;
		fileName = string.Empty;
		if (ValidateFileSize(document, file) && ValidateUploadedFile(file.FileName, document))
		{
			fileName = Path.GetFileName(file.FileName);
			array = new byte[file.ContentLength];
			file.InputStream.Read(array, 0, array.Length);
		}
		else
		{
			ULS.SendTraceTag(1831892343u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Attachment {0} failed validation", file.FileName);
		}
		return array;
	}
}
