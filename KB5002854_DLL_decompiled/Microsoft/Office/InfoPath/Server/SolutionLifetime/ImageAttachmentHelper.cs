using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Net.Mime;
using System.Reflection;
using System.Resources;
using System.Text;
using Microsoft.SharePoint.Email;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ImageAttachmentHelper
{
	private const string _datePickerGif = "DatePicker.gif";

	private Solution _solution;

	private string _imageAttachmentTemplate;

	private string _boundaryDelimiter;

	private string _resourceStreamName;

	private StringBuilder _messagePartBuilder;

	private bool _handleLinkedImages;

	private string _datePickerMhtImg;

	private StringDictionary _processedImageName;

	private bool _cacheAttachmentDefinitions;

	private string _imageContentType;

	private TransferEncoding _imageContentTransferEncoding;

	private List<EmbeddedEmailResourceDefinition> _imageAttachmentDefinitions = new List<EmbeddedEmailResourceDefinition>();

	internal string ImageAttachments
	{
		get
		{
			if (_messagePartBuilder != null)
			{
				return _messagePartBuilder.ToString();
			}
			return string.Empty;
		}
	}

	internal List<EmbeddedEmailResourceDefinition> ImageAttachmentDefinitions => _imageAttachmentDefinitions;

	internal ImageAttachmentHelper(Solution solution, string imageAttachmentTemplate, string boundaryDelimiter, string resourceStreamName, bool handleLinkedImages)
		: this(solution, imageAttachmentTemplate, boundaryDelimiter, resourceStreamName, handleLinkedImages, cacheAttachmentDefinitions: false, null, TransferEncoding.Unknown)
	{
	}

	internal ImageAttachmentHelper(Solution solution, string imageAttachmentTemplate, string boundaryDelimiter, string resourceStreamName, bool handleLinkedImages, bool cacheAttachmentDefinitions, string imageContentType, TransferEncoding imageContentTransferEncoding)
	{
		_solution = solution;
		_imageAttachmentTemplate = imageAttachmentTemplate;
		_boundaryDelimiter = boundaryDelimiter;
		_handleLinkedImages = handleLinkedImages;
		_resourceStreamName = resourceStreamName;
		_processedImageName = new StringDictionary();
		_cacheAttachmentDefinitions = cacheAttachmentDefinitions;
		_imageContentType = imageContentType;
		_imageContentTransferEncoding = imageContentTransferEncoding;
	}

	internal static string EncodeStreamToBase64(Stream stream)
	{
		byte[] array = new byte[stream.Length];
		int num = stream.Read(array, 0, array.Length);
		if (num > 0)
		{
			return Convert.ToBase64String(array, 0, num, Base64FormattingOptions.InsertLineBreaks);
		}
		return string.Empty;
	}

	internal string OnImageFound(string srvValue)
	{
		string text = srvValue;
		if (_solution.Files.ContainsKey(srvValue))
		{
			if (_processedImageName.ContainsKey(srvValue))
			{
				text = _processedImageName[srvValue];
			}
			else
			{
				SolutionFile solutionFile = _solution.Files[srvValue];
				string base64ImageString;
				if (_cacheAttachmentDefinitions)
				{
					Stream imageStream = solutionFile.ReadFile();
					AddImageAttachmentDefinition(imageStream, srvValue);
					base64ImageString = string.Empty;
				}
				else
				{
					using Stream stream = solutionFile.ReadFile();
					base64ImageString = EncodeStreamToBase64(stream);
				}
				text = ProcessBase64ImageString(base64ImageString, srvValue);
				_processedImageName.Add(srvValue, text);
			}
		}
		else if (_handleLinkedImages)
		{
			byte[] array = null;
			bool flag = false;
			if (string.Compare(srvValue, "res://infopath.exe/calendar.gif", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (string.IsNullOrEmpty(_datePickerMhtImg))
				{
					Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(_resourceStreamName);
					if (manifestResourceStream != null)
					{
						ResourceReader resourceReader = new ResourceReader(manifestResourceStream);
						IDictionaryEnumerator enumerator = resourceReader.GetEnumerator();
						while (enumerator.MoveNext())
						{
							if (enumerator.Key.ToString() == "DatePicker.gif")
							{
								array = enumerator.Value as byte[];
								srvValue = Guid.NewGuid().ToString("N") + ".gif";
								flag = true;
								break;
							}
						}
					}
				}
				else
				{
					text = _datePickerMhtImg;
				}
			}
			else
			{
				try
				{
					WebClient webClient = new WebClient();
					array = webClient.DownloadData(srvValue);
					srvValue = Guid.NewGuid().ToString("N") + Path.GetExtension(srvValue);
				}
				catch (WebException)
				{
					text = string.Empty;
				}
			}
			if (array != null && array.Length > 0)
			{
				if (_cacheAttachmentDefinitions)
				{
					MemoryStream imageStream2 = new MemoryStream(array);
					AddImageAttachmentDefinition(imageStream2, srvValue);
				}
				text = ProcessBase64ImageString(Convert.ToBase64String(array, 0, array.Length), srvValue);
				if (flag)
				{
					_datePickerMhtImg = text;
				}
			}
		}
		return text;
	}

	internal string ProcessBase64ImageString(string base64ImageString, string srvValue)
	{
		string[] args = new string[4] { _boundaryDelimiter, srvValue, srvValue, base64ImageString };
		if (_messagePartBuilder == null)
		{
			_messagePartBuilder = new StringBuilder();
		}
		_messagePartBuilder.AppendFormat(_imageAttachmentTemplate, args);
		return "cid_" + srvValue;
	}

	private void AddImageAttachmentDefinition(Stream imageStream, string imageName)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		ContentType contentType = new ContentType(_imageContentType);
		contentType.Name = imageName;
		EmbeddedEmailResourceDefinition item = new EmbeddedEmailResourceDefinition(imageStream, imageName, contentType, _imageContentTransferEncoding);
		_imageAttachmentDefinitions.Add(item);
	}
}
