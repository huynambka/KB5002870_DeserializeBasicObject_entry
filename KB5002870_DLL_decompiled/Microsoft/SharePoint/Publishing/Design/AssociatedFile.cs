using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Design;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class AssociatedFile : FileWithStatus
{
	internal delegate void SaveBinary(MemoryStream stream);

	private enum AssociatedFileType
	{
		EditableFile,
		NonEditableFile
	}

	private const string AssociatedFileMessagePropertyBagKey = "AssociatedFileMessages";

	internal const string HtmlDesignFullExtension = ".html";

	internal const string HtmlDesignShortExtension = ".htm";

	private bool nonEditableListItemIsSet;

	private SPListItem nonEditableListItem;

	private SPFile nonEditableSharePointFile;

	private XDocument documentXml;

	internal bool documentXmlIsSet;

	internal bool preserveWhitespace = true;

	private Encoding editableXmlFileEncoding;

	private bool nonEditableListItemNeedsUpdate;

	private bool nonEditableListItemIsStale;

	private List<FileMessage> conversionMessages = new List<FileMessage>();

	private List<FileMessage> messages;

	protected bool shouldConvert;

	private Dictionary<string, XElement> documentLookup = new Dictionary<string, XElement>();

	internal SPListItem NonEditableListItem
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (!nonEditableListItemIsSet)
			{
				nonEditableListItem = DesignUtilities.GetFileAtUrlIfExist(base.Web, GetNonEditablePath());
				nonEditableListItemIsSet = true;
			}
			return nonEditableListItem;
		}
		set
		{
			nonEditableListItemIsSet = true;
			nonEditableListItem = value;
		}
	}

	internal bool NonEditableExist
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return NonEditableListItem != null;
		}
	}

	internal SPFile NonEditableSharePointFile
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (NonEditableListItem != null && nonEditableSharePointFile == null)
			{
				nonEditableSharePointFile = NonEditableListItem.File;
			}
			return nonEditableSharePointFile;
		}
		private set
		{
			nonEditableSharePointFile = value;
		}
	}

	internal XDocument DocumentXml
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (!documentXmlIsSet)
			{
				documentXml = ParseEditableXmlFile();
				documentXmlIsSet = true;
			}
			return documentXml;
		}
		set
		{
			documentXmlIsSet = true;
			documentXml = value;
		}
	}

	internal bool ParseError { get; set; }

	internal bool PreserveWhitespace
	{
		get
		{
			return preserveWhitespace;
		}
		set
		{
			if (documentXmlIsSet && preserveWhitespace != value)
			{
				throw new InvalidOperationException("Can't request preserve whitespace after any operation that loads the document");
			}
			preserveWhitespace = value;
		}
	}

	internal bool conversionSucceeded => !Messages().Any((FileMessage message) => message.MessageType != FileMessageType.None);

	internal Encoding EditableXmlFileEncoding
	{
		get
		{
			if (editableXmlFileEncoding == null)
			{
				using Stream input = base.EditableSharePointFile.OpenBinaryStream();
				using DesignReader designReader = new DesignReader(input);
				editableXmlFileEncoding = designReader.CurrentEncoding;
			}
			return editableXmlFileEncoding;
		}
	}

	internal string SpecifiedPreviewUrl
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			SPFieldUrlValue val = new SPFieldUrlValue((string)base.EditableListItem[FieldId.PreviewUrl]);
			if (!string.IsNullOrEmpty(val.Url))
			{
				return val.Url;
			}
			return null;
		}
		set
		{
			base.EditableListItem[FieldId.PreviewUrl] = value;
			((SPItem)base.EditableListItem).Update();
		}
	}

	internal virtual XmlSerializer Serializer => new XmlSerializer(typeof(List<FileMessage>));

	private bool IsAssociatedFileXmlFixEnabled
	{
		get
		{
			if (SPContext.IsCurrentContextInitialized)
			{
				return SPContext.Current.Web != null;
			}
			return false;
		}
	}

	internal bool IsAssociated
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			bool? flag = (bool?)base.EditableListItem[FieldId.Associated];
			if (flag.HasValue)
			{
				return flag.Value;
			}
			return false;
		}
	}

	internal bool IsDisassociated
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			bool? flag = (bool?)base.EditableListItem[FieldId.Associated];
			if (flag.HasValue)
			{
				return !flag.Value;
			}
			return false;
		}
	}

	internal abstract string GetNonEditablePath(string editablePath);

	internal abstract string GetEditablePath(string nonEditablePath);

	internal string GetNonEditablePath()
	{
		return GetNonEditablePath(EditablePathFromEditableListItem);
	}

	internal string GetServerRelativeNonEditablePath()
	{
		return GetNonEditablePath(SPUtility.ConcatUrls(base.Web.Site.ServerRelativeUrl, base.EditableListItem.Url));
	}

	internal AssociatedFile(SPWeb web, SPListItem editableListItem)
		: base(web, editableListItem)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual XDocument ParseEditableXmlFile()
	{
		using (Stream input = base.EditableSharePointFile.OpenBinaryStream())
		{
			using DesignReader designReader = new DesignReader(input);
			ParseError = false;
			if (editableXmlFileEncoding == null)
			{
				editableXmlFileEncoding = designReader.CurrentEncoding;
			}
			try
			{
				LoadOptions loadOptions = LoadOptions.SetLineInfo;
				if (preserveWhitespace)
				{
					loadOptions |= LoadOptions.PreserveWhitespace;
				}
				return XDocument.Load(designReader, loadOptions);
			}
			catch (XmlException ex)
			{
				ParseError = true;
				AddConversionMessage(new ParseMessage(FileMessageType.Error, "HtmlDesignNotXmlCompliant", ex.Message.ToString()));
			}
		}
		return null;
	}

	internal void UpdateSnippetGalleryCommentAndSave()
	{
		if (DocumentXml != null && UpdateSnippetGalleryComment(GetNonEditablePath()))
		{
			SaveDocumentXmlToEditableFile();
		}
	}

	internal virtual string GetExpectedSnippedGalleryComment(string newEditablePath)
	{
		return string.Empty;
	}

	internal bool UpdateSnippetGalleryComment(string newEditablePath)
	{
		if (DocumentXml != null)
		{
			string expectedSnippedGalleryComment = GetExpectedSnippedGalleryComment(newEditablePath);
			string value = SPHttpUtility.UrlKeyValueEncode(newEditablePath);
			if (string.IsNullOrEmpty(expectedSnippedGalleryComment))
			{
				return false;
			}
			XComment snippetGalleryComment = GetSnippetGalleryComment();
			if (snippetGalleryComment == null)
			{
				snippetGalleryComment = new XComment(expectedSnippedGalleryComment);
				AddSnippetGalleryComment(snippetGalleryComment);
				return true;
			}
			if (snippetGalleryComment.Value.IndexOf(newEditablePath, StringComparison.OrdinalIgnoreCase) == -1 && snippetGalleryComment.Value.IndexOf(value, StringComparison.OrdinalIgnoreCase) == -1)
			{
				snippetGalleryComment.Value = expectedSnippedGalleryComment;
				return true;
			}
			return false;
		}
		return false;
	}

	private void AddSnippetGalleryComment(XComment snippetGalleryComment)
	{
		DocumentXml.AddFirst(snippetGalleryComment);
	}

	private XComment GetSnippetGalleryComment()
	{
		foreach (XNode item in DocumentXml.Nodes())
		{
			if (item is XComment xComment && DesignUtilities.IsSnippetGalleryComment(xComment))
			{
				return xComment;
			}
		}
		return null;
	}

	internal void RemoveSnippetGalleryComment()
	{
		GetSnippetGalleryComment()?.Remove();
	}

	internal virtual bool ConvertUrlReferences(bool shouldProcessRelativeRef, bool shouldProcessAbsoluteRef)
	{
		bool flag = false;
		IEnumerable<XAttribute> attributes = from item in DocumentXml.Descendants().Attributes().AsParallel()
			where item.Name.LocalName.Equals("href", StringComparison.OrdinalIgnoreCase)
			select item;
		flag |= ConvertPathReferencesOnAttributes(attributes, shouldProcessRelativeRef, shouldProcessAbsoluteRef);
		IEnumerable<XAttribute> attributes2 = from item in DocumentXml.Descendants().Attributes().AsParallel()
			where item.Name.LocalName.Equals("src", StringComparison.OrdinalIgnoreCase)
			select item;
		return flag | ConvertPathReferencesOnAttributes(attributes2, shouldProcessRelativeRef, shouldProcessAbsoluteRef);
	}

	internal string ConvertReferenceRelativeToAbsolute(string reference, bool useSiteCollectionToken)
	{
		Uri uri = new Uri(EditablePathFromEditableListItem);
		string result = null;
		if (Uri.TryCreate(reference, UriKind.Relative, out var result2) && Uri.TryCreate(uri, result2, out var result3) && result3.Host == uri.Host && result3.Port == uri.Port)
		{
			if (uri.AbsolutePath != result3.AbsolutePath)
			{
				result = result3.PathAndQuery + result3.Fragment;
				if (useSiteCollectionToken)
				{
					if (result.Length < base.Web.Site.ServerRelativeUrl.Length)
					{
						return null;
					}
					result = string.Format(CultureInfo.InstalledUICulture, "<% $SPUrl:{0} %>", new object[1] { SPUrlUtility.CombineUrl(SPUtility.SiteRelativeUrlPrefix, result.Substring(base.Web.Site.ServerRelativeUrl.Length)) });
				}
			}
			else
			{
				result = result3.Query + result3.Fragment;
			}
			result = Uri.UnescapeDataString(result);
		}
		return result;
	}

	internal bool ConvertPathReferencesOnAttributes(IEnumerable<XAttribute> attributes, bool shouldProcessRelativeRef, bool shouldProcessAbsoluteRef)
	{
		bool result = false;
		string editablePathFromEditableListItem = EditablePathFromEditableListItem;
		ULS.SendTraceTag(824584u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Editable Design Path: {0}", editablePathFromEditableListItem);
		foreach (XAttribute attribute in attributes)
		{
			string value = attribute.Value;
			if (string.IsNullOrEmpty(value))
			{
				continue;
			}
			ULS.SendTraceTag(824585u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Processing Design Path: {0}", value);
			if (value.StartsWith("#", StringComparison.OrdinalIgnoreCase) || value.StartsWith("?", StringComparison.OrdinalIgnoreCase) || value.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(824587u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Skipping Design Path: {0}, link is absolute, local or javascript", value);
				continue;
			}
			try
			{
				if (shouldProcessAbsoluteRef && value.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					if (!DesignUtilities.CheckAndRemoveConversionAttribute(attribute.Parent, "ms-design-conversion"))
					{
						if (value.StartsWith("/_catalogs", StringComparison.OrdinalIgnoreCase))
						{
							attribute.Value = CommonUtilities.ConcatUrls(base.Web.Url, value);
						}
						else
						{
							attribute.Value = CommonUtilities.ConcatUrls(CommonUtilities.GetServerUrlForSite(base.Web.Site), value);
						}
						result = true;
						ULS.SendTraceTag(1906374u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "New Design Path: {0}", attribute.Value);
					}
				}
				else if (shouldProcessRelativeRef && !value.StartsWith("/", StringComparison.OrdinalIgnoreCase) && !DesignUtilities.CheckAndRemoveConversionAttribute(attribute.Parent, "ms-design-conversion"))
				{
					string text = ConvertReferenceRelativeToAbsolute(value, useSiteCollectionToken: false);
					if (text != null)
					{
						attribute.Value = text;
						result = true;
						ULS.SendTraceTag(824588u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "New Design Path: {0}", attribute.Value);
					}
				}
			}
			catch (ArgumentNullException)
			{
				ULS.SendTraceTag(824589u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Could not convert design link {0}", value);
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(824590u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Could not convert design link {0}, invalid format", value);
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void ConvertEditableFileToNonEditableFile()
	{
		ConvertUrlReferences(shouldProcessRelativeRef: true, shouldProcessAbsoluteRef: false);
		SaveDocumentXmlToNonEditableFile();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal void SaveDocumentXmlToEditableFile()
	{
		ProcessDocumentXmlStream(shouldIndent: true, shouldEmitNamespaces: true, (SaveBinary)base.EditableSharePointFile.SaveBinary);
		base.EditableListItemIsStale = true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal void SaveDocumentXmlToNonEditableFile()
	{
		ProcessDocumentXmlStream(shouldIndent: false, shouldEmitNamespaces: false, SaveBinaryToNonEditableFile);
	}

	internal void ProcessDocumentXmlStream(bool shouldIndent, bool shouldEmitNamespaces, SaveBinary processStreamDelegate)
	{
		CommonUtilities.ConfirmNotNull(DocumentXml, "DocumentXml");
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.NewLineHandling = NewLineHandling.Replace;
		using MemoryStream stream = new MemoryStream();
		using StreamWriter writer = new StreamWriter(stream);
		using MarkupXmlWriter output = new MarkupXmlWriter(writer, shouldIndent, shouldEmitNamespaces);
		using XmlWriter xmlWriter = XmlWriter.Create(output, xmlWriterSettings);
		DocumentXml.Save(xmlWriter);
		xmlWriter.Flush();
		processStreamDelegate(stream);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal void SaveBinaryToNonEditableFile(MemoryStream nonEditableFileStream)
	{
		nonEditableListItemNeedsUpdate = false;
		nonEditableListItemIsStale = false;
		if (!NonEditableExist)
		{
			NonEditableSharePointFile = base.Web.Files.Add(GetNonEditablePath(), (Stream)nonEditableFileStream);
			NonEditableListItem = nonEditableSharePointFile.Item;
		}
		else
		{
			NonEditableSharePointFile = NonEditableSharePointFile;
			NonEditableSharePointFile.SaveBinary((Stream)nonEditableFileStream);
			nonEditableListItemIsStale = true;
		}
		SyncListItemProperties();
		if (!DesignUtilities.IsFileLocked(NonEditableListItem))
		{
			DesignUtilities.LockFile(NonEditableListItem);
			nonEditableListItemNeedsUpdate = true;
		}
		SaveConversionMessagesToNonEditableListItem();
		if (nonEditableListItemNeedsUpdate)
		{
			((SPItem)NonEditableListItem).Update();
			nonEditableListItemNeedsUpdate = false;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual void SyncListItemProperties()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		foreach (SPField item in (SPBaseCollection)((SPItem)base.EditableListItem).Fields)
		{
			SPField val = item;
			if (((SPItem)NonEditableListItem).Fields.Contains(val.Id) && !val.ReadOnlyField && !val.Hidden && val.Id != SPBuiltInFieldId.FileLeafRef && val.Id != SPBuiltInFieldId.ContentType)
			{
				UpdateListItemField(val.Id, base.EditableListItem[val.Id]);
			}
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal void UpdateListItemProperty(string property, object newValue)
	{
		object currentValue = NonEditableListItem.Properties[property];
		if (!DesignUtilities.IsSameValue(currentValue, newValue))
		{
			NonEditableListItem = DesignUtilities.RefetchItemIfStale(ref nonEditableListItemIsStale, NonEditableListItem, nonEditableSharePointFile);
			NonEditableListItem.Properties[property] = newValue;
			nonEditableListItemNeedsUpdate = true;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal void UpdateListItemField(Guid fieldId, object newValue)
	{
		object currentValue = NonEditableListItem[fieldId];
		if (!DesignUtilities.IsSameValue(currentValue, newValue))
		{
			NonEditableListItem = DesignUtilities.RefetchItemIfStale(ref nonEditableListItemIsStale, NonEditableListItem, nonEditableSharePointFile);
			NonEditableListItem[fieldId] = newValue;
			nonEditableListItemNeedsUpdate = true;
		}
	}

	internal virtual string GetDefaultPreviewPath()
	{
		return GetNonEditablePath();
	}

	internal virtual string GetPreviewPath()
	{
		return GetDefaultPreviewPath();
	}

	internal bool HasANoPreviewMessages()
	{
		List<FileMessage> list = Messages();
		foreach (FileMessage item in list)
		{
			if (item is ParseMessage || item is NoPreviewMessage)
			{
				return true;
			}
		}
		return false;
	}

	private void SaveConversionMessagesToNonEditableListItem()
	{
		string text = null;
		List<FileMessage> list = ConversionMessages();
		if (list.Count > 0)
		{
			text = SerializeMessages();
		}
		if (text != (string)NonEditableListItem.Properties["AssociatedFileMessages"])
		{
			NonEditableListItem = DesignUtilities.RefetchItemIfStale(ref nonEditableListItemIsStale, NonEditableListItem, nonEditableSharePointFile);
			NonEditableListItem.Properties["AssociatedFileMessages"] = text;
			nonEditableListItemNeedsUpdate = true;
		}
	}

	internal void LoadConversionMessagesFromNonEditableListItem()
	{
		if (NonEditableListItem == null)
		{
			string messageText = Resources.GetString("HtmlDesignNotConverted");
			conversionMessages.Add(new NoPreviewMessage(FileMessageType.Error, messageText));
			return;
		}
		object obj = NonEditableListItem.Properties["AssociatedFileMessages"];
		if (obj != null)
		{
			DeserializeMessages((string)obj);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal virtual List<FileMessage> ConversionMessages()
	{
		return conversionMessages;
	}

	internal virtual void AddConversionMessage(FileMessage messageToAdd)
	{
		conversionMessages.Add(messageToAdd);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override List<FileMessage> Messages()
	{
		if (messages == null)
		{
			messages = new List<FileMessage>(conversionMessages.Concat(base.Messages()));
			if (IsDisassociated)
			{
				messages.Add(new GenericMessage(FileMessageType.Warning, Resources.GetString("HtmlDesignPreviewNotAssociated")));
			}
		}
		return messages;
	}

	internal string SerializeMessages()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using XmlTextWriter xmlWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
		XmlSerializer serializer = Serializer;
		serializer.Serialize(xmlWriter, conversionMessages);
		memoryStream.Flush();
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	internal void DeserializeMessages(string data)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(data);
		using MemoryStream memoryStream = new MemoryStream(bytes);
		XmlSerializer serializer = Serializer;
		if (IsAssociatedFileXmlFixEnabled)
		{
			ULS.SendTraceTag(591971010u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AssociatedFile::DeserializeMessages - Running safe serialization code.");
			XmlReader xmlReader = XmlReader.Create(memoryStream, new XmlReaderSettings
			{
				XmlResolver = null
			});
			conversionMessages = (List<FileMessage>)serializer.Deserialize(xmlReader);
		}
		else
		{
			conversionMessages = (List<FileMessage>)serializer.Deserialize(memoryStream);
		}
	}

	private AssociatedFileType GetFileTypeForEvent(SPItemEventProperties properties)
	{
		if (properties.ListItem == base.EditableListItem)
		{
			return AssociatedFileType.EditableFile;
		}
		return AssociatedFileType.NonEditableFile;
	}

	internal void Disassociate()
	{
		if (IsAssociated)
		{
			base.EditableListItem[FieldId.Associated] = false;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal SPListItem GetCounterPartListItem(SPListItem item)
	{
		if (item == base.EditableListItem)
		{
			return NonEditableListItem;
		}
		return base.EditableListItem;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override void OnEditLockedItem(SPItemEventProperties properties)
	{
		if (IsAssociated)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = Resources.GetString("ErrorSharePointFileLocked");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal void CallBaseEnsureAssociatedThenDoWork(SPItemEventProperties properties, Action<SPItemEventProperties> baseMethod, Action<SPItemEventProperties> action)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		baseMethod(properties);
		if ((int)((SPEventPropertiesBase)properties).Status == 0 && !IsDisassociated)
		{
			action(properties);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override void OnItemDeleting(SPItemEventProperties eventProperties)
	{
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemDeleting, delegate(SPItemEventProperties properties)
		{
			try
			{
				SPListItem counterPartListItem = GetCounterPartListItem(properties.ListItem);
				if (counterPartListItem != null)
				{
					((SPItem)counterPartListItem).Delete();
				}
			}
			catch (Exception ex)
			{
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = ex.Message;
			}
		});
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override void OnItemUncheckingOut(SPItemEventProperties eventProperties)
	{
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemUncheckingOut, delegate(SPItemEventProperties properties)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Invalid comparison between Unknown and I4
			SPListItem counterPartListItem = GetCounterPartListItem(properties.ListItem);
			if (counterPartListItem != null && (int)counterPartListItem.Level == 255)
			{
				counterPartListItem.File.UndoCheckOut();
			}
		});
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override void OnItemCheckingOut(SPItemEventProperties eventProperties)
	{
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemCheckingOut, delegate(SPItemEventProperties properties)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Invalid comparison between Unknown and I4
			if (!DesignUtilities.IsNoConversionEnabled(properties.ListItem) && !properties.Site.Upgrading)
			{
				SPListItem counterPartListItem = GetCounterPartListItem(properties.ListItem);
				if (counterPartListItem != null && (int)counterPartListItem.Level != 255)
				{
					counterPartListItem.File.CheckOut();
				}
			}
		});
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override void OnItemFileMoving(SPItemEventProperties eventProperties)
	{
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemFileMoving, delegate(SPItemEventProperties properties)
		{
			//IL_004a: Expected O, but got Unknown
			SPListItem counterPartListItem = GetCounterPartListItem(properties.ListItem);
			if (counterPartListItem != null)
			{
				string text = ((GetFileTypeForEvent(properties) != AssociatedFileType.EditableFile) ? GetEditablePath(properties.AfterUrl) : GetNonEditablePath(properties.AfterUrl));
				try
				{
					counterPartListItem.File.MoveTo(text);
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
					((SPEventPropertiesBase)properties).ErrorMessage = Resources.GetString("ErrorCantMoveAssociated");
					string text2 = string.Format(CultureInfo.InvariantCulture, "ERROR: [{0}]->[{1}] move associated with OnItemFileMoving event [{2}]->[{3}]\n  Exception: {4}", counterPartListItem.Url, text, properties.BeforeUrl, properties.AfterUrl, ((object)ex2).ToString());
					ULS.SendTraceTag(659546u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "HtmlDesign: Exception during SPFile.MoveTo of associated file.\n  {0}", text2);
				}
				UpdateStatusColumn(properties.AfterUrl);
				UpdateEditableListItemIfNeeded();
			}
		});
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override void OnItemUpdating(SPItemEventProperties eventProperties)
	{
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemUpdating, delegate(SPItemEventProperties properties)
		{
			string[] array = new string[5] { "HtmlDesignFromMaster", "HtmlDesignStatusAndPreview", "ContentTypeId", "ContentType", "HtmlDesignAssociated" };
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (properties.BeforeProperties[text] != null && properties.AfterProperties[text] == null)
				{
					properties.AfterProperties[text] = properties.BeforeProperties[text];
				}
			}
		});
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override void OnItemAdding(SPItemEventProperties eventProperties)
	{
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemAdding, delegate(SPItemEventProperties properties)
		{
			properties.AfterProperties["HtmlDesignStatusAndPreview"] = CommonUtilities.ConcatUrls(base.Web.ServerRelativeUrl, properties.AfterUrl);
		});
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override void OnItemAdded(SPItemEventProperties eventProperties)
	{
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemAdded, delegate(SPItemEventProperties properties)
		{
			UpdateAssociatedItem(properties);
		});
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override void OnItemUpdated(SPItemEventProperties eventProperties)
	{
		if (IsDisassociated && DesignUtilities.IsFileLocked(NonEditableListItem))
		{
			DesignUtilities.UnLockFile(NonEditableListItem);
			((SPItem)nonEditableListItem).Update();
		}
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemUpdated, delegate(SPItemEventProperties properties)
		{
			shouldConvert = !DesignUtilities.IsNoConversionEnabled(base.EditableListItem) && !properties.Site.Upgrading;
			if (!shouldConvert)
			{
				DesignUtilities.RemoveNoConversionEnabled(base.EditableListItem);
				editableListItemNeedsUpdate = true;
				if (NonEditableListItem != null)
				{
					try
					{
						DesignUtilities.LockFile(NonEditableListItem);
						NonEditableListItem.SystemUpdate();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2451423u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Can not add the lock bit into the masterfile '{0}' with exception '{1}'", NonEditableListItem.Url, ex);
					}
				}
			}
			UpdateAssociatedItem(properties);
			UpdateStatusColumn();
			UpdateEditableListItemIfNeeded();
		});
	}

	private void UpdateAssociatedItem(SPItemEventProperties properties)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		SPListItem listItem = properties.ListItem;
		if (base.Web.Site.Upgrading || (!DesignUtilities.IsFileLocked(properties.ListItem) && ((int)listItem.Level == 255 || (((int)listItem.Level == 2 || !properties.List.EnableMinorVersions) && !properties.List.ForceCheckout))))
		{
			ConvertEditableFileToNonEditableFile();
		}
		if (shouldConvert)
		{
			MakeNonEditableFileMatchLevel(properties);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal override void OnItemCheckedIn(SPItemEventProperties eventProperties)
	{
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemCheckedIn, delegate(SPItemEventProperties properties)
		{
			if (!properties.Site.Upgrading)
			{
				MakeNonEditableFileMatchLevel(properties);
			}
		});
	}

	internal void MakeNonEditableFileMatchLevel(SPItemEventProperties properties)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Invalid comparison between Unknown and I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Invalid comparison between Unknown and I4
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Invalid comparison between Unknown and I4
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Invalid comparison between Unknown and I4
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Invalid comparison between Unknown and I4
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Invalid comparison between Unknown and I4
		SPListItem listItem = properties.ListItem;
		SPList list = properties.List;
		SPListItem counterPartListItem = GetCounterPartListItem(listItem);
		if (counterPartListItem == null)
		{
			return;
		}
		if (listItem.ModerationInformation != null && (int)listItem.ModerationInformation.Status == 2)
		{
			if ((int)counterPartListItem.Level == 2)
			{
				counterPartListItem.File.CheckOut();
			}
			counterPartListItem.File.CheckIn(listItem.File.CheckInComment, (SPCheckinType)1);
		}
		else if (listItem.ModerationInformation != null && (int)listItem.ModerationInformation.Status == 1)
		{
			if ((int)counterPartListItem.ModerationInformation.Status != 1)
			{
				counterPartListItem.File.Deny(listItem.ModerationInformation.Comment);
			}
		}
		else
		{
			if (listItem.ModerationInformation != null && (int)listItem.ModerationInformation.Status == 4)
			{
				return;
			}
			if ((int)listItem.Level == 2 && (int)counterPartListItem.Level != 2)
			{
				if ((int)counterPartListItem.Level == 255)
				{
					counterPartListItem.File.CheckIn(listItem.File.CheckInComment, (SPCheckinType)0);
				}
				else
				{
					counterPartListItem.File.UnPublish(listItem.File.CheckInComment);
				}
			}
			else if ((int)listItem.Level == 1 && (int)counterPartListItem.Level != 1)
			{
				if (list.EnableModeration)
				{
					if ((int)counterPartListItem.Level == 255)
					{
						counterPartListItem.File.CheckIn(listItem.File.CheckInComment);
					}
					counterPartListItem.File.Approve(listItem.ModerationInformation.Comment);
				}
				else if (list.EnableMinorVersions)
				{
					if ((int)counterPartListItem.Level == 255)
					{
						counterPartListItem.File.CheckIn(listItem.File.CheckInComment);
					}
					counterPartListItem.File.Publish(listItem.File.CheckInComment);
				}
				else
				{
					counterPartListItem.File.CheckIn(listItem.File.CheckInComment);
				}
			}
			else if ((int)listItem.Level == 255 && (int)counterPartListItem.Level != 255)
			{
				counterPartListItem.File.CheckOut();
			}
		}
	}

	internal static string GetEditableHtmlUrl(string nonEditablePath)
	{
		return GetEditableHtmlFullUrl(nonEditablePath);
	}

	private static string ReplaceExtension(string urlOrFilename, string newExtension)
	{
		string text = urlOrFilename;
		if (string.IsNullOrEmpty(urlOrFilename))
		{
			return text;
		}
		int num = urlOrFilename.LastIndexOf('.');
		if (-1 == num)
		{
			return text + "." + newExtension;
		}
		return urlOrFilename.Substring(0, num) + newExtension;
	}

	internal static string GetEditableHtmlFullUrl(string url)
	{
		return ReplaceExtension(url, ".html");
	}

	internal static string GetEditableHtmlShortUrl(string url)
	{
		return ReplaceExtension(url, ".htm");
	}

	internal static SPListItem GetEditableListItem(SPWeb web, string nonEditablePath)
	{
		string editableHtmlFullUrl = GetEditableHtmlFullUrl(nonEditablePath);
		string editableHtmlShortUrl = GetEditableHtmlShortUrl(nonEditablePath);
		SPListItem fileAtUrlIfExist = DesignUtilities.GetFileAtUrlIfExist(web, editableHtmlFullUrl);
		if (fileAtUrlIfExist != null)
		{
			return fileAtUrlIfExist;
		}
		SPListItem fileAtUrlIfExist2 = DesignUtilities.GetFileAtUrlIfExist(web, editableHtmlShortUrl);
		if (fileAtUrlIfExist2 != null)
		{
			return fileAtUrlIfExist2;
		}
		return null;
	}

	internal bool GetChildElementOrCreateUsingLookup(XElement parent, string name, XNamespace nameSpace, out XElement element)
	{
		if (documentLookup.Keys.Contains(name))
		{
			element = documentLookup[name];
			return false;
		}
		bool singleElementOrCreate = DesignUtilities.GetSingleElementOrCreate(parent, name, nameSpace, out element);
		documentLookup[name] = element;
		return singleElementOrCreate;
	}

	internal void ClearLookup()
	{
		documentLookup = new Dictionary<string, XElement>();
	}

	internal SPFieldUrlValue GetStatusColumnValue()
	{
		return GetStatusColumnValue(null);
	}

	internal virtual SPFieldUrlValue GetStatusColumnValue(string overwriteWithUrl)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		string description = ((!conversionSucceeded) ? Resources.GetString("HtmlDesignStatusPreviewFieldValueErrors") : Resources.GetString("HtmlDesignStatusPreviewFieldValueOK"));
		string secondPart = overwriteWithUrl ?? base.EditableListItem.Url;
		SPFieldUrlValue val = new SPFieldUrlValue();
		val.Url = CommonUtilities.ConcatUrls(base.Web.ServerRelativeUrl, secondPart);
		val.Description = description;
		return val;
	}

	internal void UpdateStatusColumn()
	{
		UpdateStatusColumn(null);
	}

	private void UpdateStatusColumn(string overwriteWithUrl)
	{
		SPFieldUrlValue statusColumnValue = GetStatusColumnValue(overwriteWithUrl);
		UpdateEditableListItemField(FieldId.StatusAndPreview, ((object)statusColumnValue).ToString());
		UpdateEditableListItemProp("HtmlDesignConversionSucceeded", conversionSucceeded ? true.ToString() : null);
	}
}
