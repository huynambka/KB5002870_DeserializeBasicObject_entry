using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

public class ExchangeProxy : IDisposable
{
	internal const string PR_NT_SECURITY_DESCRIPTOR = "0xE27";

	internal const string PR_LOCAL_COMMIT_TIME = "0x6709";

	internal const string PR_DELETED_COUNT_TOTAL = "0x670B";

	private ExchangeServiceBinding exchangeServiceBinding;

	private DistinguishedFolderIdNameType rootFolderId;

	private bool isDisposed;

	public string Url
	{
		set
		{
			Uri baseUri = new Uri(value);
			exchangeServiceBinding.Url = new Uri(baseUri, "/ews/exchange.asmx").ToString();
		}
	}

	public X509CertificateCollection Certificates
	{
		set
		{
			if (value == null)
			{
				return;
			}
			foreach (X509Certificate item in value)
			{
				exchangeServiceBinding.ClientCertificates.Add(item);
			}
		}
	}

	public CookieContainer Cookies
	{
		set
		{
			exchangeServiceBinding.CookieContainer = value;
		}
	}

	public NetworkCredential Credential
	{
		set
		{
			exchangeServiceBinding.Credentials = value;
		}
	}

	public ExchangeProxy()
	{
		exchangeServiceBinding = new ExchangeServiceBinding();
		exchangeServiceBinding.RequestServerVersionValue = new RequestServerVersion();
		exchangeServiceBinding.RequestServerVersionValue.Version = ExchangeVersionType.Exchange2007_SP1;
		exchangeServiceBinding.Credentials = CredentialCache.DefaultNetworkCredentials;
		rootFolderId = DistinguishedFolderIdNameType.publicfoldersroot;
	}

	~ExchangeProxy()
	{
		Dispose(isDisposing: false);
	}

	public void SetProxyServerInfo(string proxyServerName, string bypassList, bool bypassProxyForLocalAddress)
	{
		Util.EnsureNotNullOrEmpty("proxyServerName", proxyServerName);
		string[] source = new string[0];
		if (!string.IsNullOrEmpty(bypassList))
		{
			source = bypassList.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		}
		source = source.Select((string pattern) => string.Join(".*", pattern.Split('*').Select(Regex.Escape))).ToArray();
		exchangeServiceBinding.Proxy = new WebProxy(proxyServerName, bypassProxyForLocalAddress, source);
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
	}

	private void Dispose(bool isDisposing)
	{
		if (isDisposed)
		{
			isDisposed = true;
			exchangeServiceBinding.Dispose();
			if (isDisposing)
			{
				GC.SuppressFinalize(this);
			}
		}
	}

	[Browsable(true)]
	public FolderBatch FindRootFolders(int offSet)
	{
		DistinguishedFolderIdType distinguishedFolderIdType = new DistinguishedFolderIdType();
		distinguishedFolderIdType.Id = rootFolderId;
		return EnumerateSubFolders(distinguishedFolderIdType, offSet);
	}

	[Browsable(true)]
	public Folder GetFolder(string folderId)
	{
		FolderIdType folderIdType = new FolderIdType();
		folderIdType.Id = folderId;
		return GetFolder(folderIdType);
	}

	[Browsable(true)]
	public byte[] GetFolderSecurity(string folderId)
	{
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		byte[] folderSecurity = FolderSecurityCache.GetFolderSecurity(exchangeServiceBinding.Url, folderId);
		if (folderSecurity != null)
		{
			return folderSecurity;
		}
		FolderIdType folderIdType = new FolderIdType();
		folderIdType.Id = folderId;
		GetFolderType getFolderType = new GetFolderType();
		getFolderType.FolderIds = new BaseFolderIdType[1] { folderIdType };
		getFolderType.FolderShape = new FolderResponseShapeType();
		getFolderType.FolderShape.BaseShape = DefaultShapeNamesType.IdOnly;
		PathToExtendedFieldType pathToExtendedFieldType = new PathToExtendedFieldType();
		pathToExtendedFieldType.PropertyTag = "0xE27";
		pathToExtendedFieldType.PropertyType = MapiPropertyTypeType.Binary;
		getFolderType.FolderShape.AdditionalProperties = new BasePathToElementType[1] { pathToExtendedFieldType };
		GetFolderResponseType folder = exchangeServiceBinding.GetFolder(getFolderType);
		ResponseMessageType[] items = folder.ResponseMessages.Items;
		foreach (ResponseMessageType responseMessageType in items)
		{
			if (responseMessageType.ResponseClass == ResponseClassType.Success)
			{
				FolderInfoResponseMessageType folderInfoResponseMessageType = (FolderInfoResponseMessageType)responseMessageType;
				if (folderInfoResponseMessageType.Folders == null)
				{
					continue;
				}
				BaseFolderType[] folders = folderInfoResponseMessageType.Folders;
				foreach (BaseFolderType baseFolderType in folders)
				{
					ExtendedPropertyType[] extendedProperty = baseFolderType.ExtendedProperty;
					foreach (ExtendedPropertyType extendedPropertyType in extendedProperty)
					{
						if (extendedPropertyType.ExtendedFieldURI != null && string.Equals(extendedPropertyType.ExtendedFieldURI.PropertyTag, "0xE27", StringComparison.OrdinalIgnoreCase))
						{
							string s = (string)extendedPropertyType.Item;
							byte[] array = Convert.FromBase64String(s);
							if (array.Length > 8)
							{
								byte[] array2 = new byte[array.Length - 8];
								Array.Copy(array, 8, array2, 0, array2.Length);
								FolderSecurityCache.CacheFolderSecurity(exchangeServiceBinding.Url, folderId, array2);
								return array2;
							}
							return null;
						}
					}
				}
				continue;
			}
			if (responseMessageType.ResponseCodeSpecified && responseMessageType.ResponseCode == ResponseCodeType.ErrorAccessDenied)
			{
				throw new AccessDeniedException(responseMessageType.MessageText);
			}
			throw new InvalidOperationException(responseMessageType.MessageText);
		}
		throw new ObjectNotFoundException();
	}

	[Browsable(true)]
	public FolderBatch EnumerateSubFolders(string parentFolderId, int offSet)
	{
		Util.EnsureNotNullOrEmpty("parentFolderId", parentFolderId);
		FolderIdType folderIdType = new FolderIdType();
		folderIdType.Id = parentFolderId;
		return EnumerateSubFolders(folderIdType, offSet);
	}

	private FolderBatch EnumerateSubFolders(BaseFolderIdType parentFolderId, int offSet)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		FindFolderType findFolderType = new FindFolderType();
		findFolderType.ParentFolderIds = new BaseFolderIdType[1] { parentFolderId };
		findFolderType.Traversal = FolderQueryTraversalType.Shallow;
		findFolderType.FolderShape = new FolderResponseShapeType();
		findFolderType.FolderShape.BaseShape = DefaultShapeNamesType.Default;
		PathToExtendedFieldType pathToExtendedFieldType = new PathToExtendedFieldType();
		pathToExtendedFieldType.PropertyTag = "0x6709";
		pathToExtendedFieldType.PropertyType = MapiPropertyTypeType.SystemTime;
		PathToExtendedFieldType pathToExtendedFieldType2 = new PathToExtendedFieldType();
		pathToExtendedFieldType2.PropertyTag = "0x670B";
		pathToExtendedFieldType2.PropertyType = MapiPropertyTypeType.Integer;
		findFolderType.FolderShape.AdditionalProperties = new BasePathToElementType[2] { pathToExtendedFieldType, pathToExtendedFieldType2 };
		IndexedPageViewType indexedPageViewType = (IndexedPageViewType)(findFolderType.Item = new IndexedPageViewType());
		indexedPageViewType.MaxEntriesReturned = 512;
		indexedPageViewType.MaxEntriesReturnedSpecified = true;
		indexedPageViewType.BasePoint = IndexBasePointType.Beginning;
		indexedPageViewType.Offset = offSet;
		FindFolderResponseType findFolderResponseType = exchangeServiceBinding.FindFolder(findFolderType);
		ResponseMessageType[] items = findFolderResponseType.ResponseMessages.Items;
		int num = 0;
		if (num < items.Length)
		{
			ResponseMessageType responseMessageType = items[num];
			if (responseMessageType.ResponseClass == ResponseClassType.Success)
			{
				return new FolderBatch((FindFolderResponseMessageType)responseMessageType, exchangeServiceBinding);
			}
			if (responseMessageType.ResponseCodeSpecified && responseMessageType.ResponseCode == ResponseCodeType.ErrorAccessDenied)
			{
				throw new AccessDeniedException(responseMessageType.MessageText);
			}
			throw new InvalidOperationException(responseMessageType.MessageText);
		}
		throw new ObjectNotFoundException();
	}

	private Folder GetFolder(BaseFolderIdType folderId)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		GetFolderType getFolderType = new GetFolderType();
		getFolderType.FolderIds = new BaseFolderIdType[1] { folderId };
		getFolderType.FolderShape = new FolderResponseShapeType();
		getFolderType.FolderShape.BaseShape = DefaultShapeNamesType.Default;
		PathToExtendedFieldType pathToExtendedFieldType = new PathToExtendedFieldType();
		pathToExtendedFieldType.PropertyTag = "0x6709";
		pathToExtendedFieldType.PropertyType = MapiPropertyTypeType.SystemTime;
		PathToExtendedFieldType pathToExtendedFieldType2 = new PathToExtendedFieldType();
		pathToExtendedFieldType2.PropertyTag = "0x670B";
		pathToExtendedFieldType2.PropertyType = MapiPropertyTypeType.Integer;
		getFolderType.FolderShape.AdditionalProperties = new BasePathToElementType[2] { pathToExtendedFieldType, pathToExtendedFieldType2 };
		GetFolderResponseType folder = exchangeServiceBinding.GetFolder(getFolderType);
		ResponseMessageType[] items = folder.ResponseMessages.Items;
		foreach (ResponseMessageType responseMessageType in items)
		{
			if (responseMessageType.ResponseClass == ResponseClassType.Success)
			{
				FolderInfoResponseMessageType folderInfoResponseMessageType = (FolderInfoResponseMessageType)responseMessageType;
				if (folderInfoResponseMessageType.Folders != null)
				{
					BaseFolderType[] folders = folderInfoResponseMessageType.Folders;
					int num = 0;
					if (num < folders.Length)
					{
						BaseFolderType folderType = folders[num];
						FolderBatch folderBatch = new FolderBatch(folderType, exchangeServiceBinding);
						return folderBatch.Folders[0];
					}
				}
				continue;
			}
			if (responseMessageType.ResponseCodeSpecified && responseMessageType.ResponseCode == ResponseCodeType.ErrorAccessDenied)
			{
				throw new AccessDeniedException(responseMessageType.MessageText);
			}
			throw new InvalidOperationException(responseMessageType.MessageText);
		}
		throw new ObjectNotFoundException();
	}

	[Browsable(true)]
	public MailBatch GetMails(string folderId, bool idsOnly, int offset, DateTime modifiedSince)
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		FolderIdType folderIdType = new FolderIdType();
		folderIdType.Id = folderId;
		FindItemType findItemType = new FindItemType();
		findItemType.ParentFolderIds = new BaseFolderIdType[1] { folderIdType };
		findItemType.ItemShape = new ItemResponseShapeType();
		if (idsOnly)
		{
			findItemType.ItemShape.BaseShape = DefaultShapeNamesType.IdOnly;
		}
		else
		{
			findItemType.ItemShape.BaseShape = DefaultShapeNamesType.Default;
			findItemType.ItemShape.BodyType = BodyTypeResponseType.Best;
			findItemType.ItemShape.BodyTypeSpecified = true;
		}
		IndexedPageViewType indexedPageViewType = (IndexedPageViewType)(findItemType.Item = new IndexedPageViewType());
		indexedPageViewType.MaxEntriesReturned = (idsOnly ? 2000 : 256);
		indexedPageViewType.MaxEntriesReturnedSpecified = true;
		indexedPageViewType.BasePoint = IndexBasePointType.Beginning;
		indexedPageViewType.Offset = offset;
		if (!idsOnly)
		{
			PathToUnindexedFieldType pathToUnindexedFieldType = new PathToUnindexedFieldType();
			pathToUnindexedFieldType.FieldURI = UnindexedFieldURIType.itemLastModifiedTime;
			findItemType.ItemShape.AdditionalProperties = new BasePathToElementType[1] { pathToUnindexedFieldType };
			findItemType.Restriction = new RestrictionType();
			IsGreaterThanType isGreaterThanType = new IsGreaterThanType();
			findItemType.Restriction.Item = isGreaterThanType;
			isGreaterThanType.FieldURIOrConstant = new FieldURIOrConstantType();
			ConstantValueType constantValueType = new ConstantValueType();
			constantValueType.Value = modifiedSince.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
			isGreaterThanType.FieldURIOrConstant.Item = constantValueType;
			PathToUnindexedFieldType pathToUnindexedFieldType2 = (PathToUnindexedFieldType)(isGreaterThanType.Item = new PathToUnindexedFieldType());
			pathToUnindexedFieldType2.FieldURI = UnindexedFieldURIType.itemLastModifiedTime;
		}
		FindItemResponseType findItemResponseType = exchangeServiceBinding.FindItem(findItemType);
		ResponseMessageType[] items = findItemResponseType.ResponseMessages.Items;
		int num = 0;
		if (num < items.Length)
		{
			ResponseMessageType responseMessageType = items[num];
			if (responseMessageType.ResponseClass == ResponseClassType.Success)
			{
				FindItemResponseMessageType fiResponseMessage = (FindItemResponseMessageType)responseMessageType;
				if (idsOnly)
				{
					return new MailBatch(folderId, fiResponseMessage);
				}
				return new MailBatch(folderId, fiResponseMessage, exchangeServiceBinding);
			}
			if (responseMessageType.ResponseCodeSpecified && responseMessageType.ResponseCode == ResponseCodeType.ErrorAccessDenied)
			{
				throw new AccessDeniedException(responseMessageType.MessageText);
			}
			throw new InvalidOperationException(responseMessageType.MessageText);
		}
		throw new ObjectNotFoundException();
	}

	[Browsable(true)]
	public ExchangeMail GetMail(string folderId, string mailId)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		ItemIdType itemIdType = new ItemIdType();
		itemIdType.Id = mailId;
		GetItemType getItemType = new GetItemType();
		getItemType.ItemIds = new BaseItemIdType[1] { itemIdType };
		getItemType.ItemShape = new ItemResponseShapeType();
		getItemType.ItemShape.BodyTypeSpecified = true;
		getItemType.ItemShape.BodyType = BodyTypeResponseType.Best;
		getItemType.ItemShape.BaseShape = DefaultShapeNamesType.AllProperties;
		GetItemResponseType item = exchangeServiceBinding.GetItem(getItemType);
		ResponseMessageType[] items = item.ResponseMessages.Items;
		foreach (ResponseMessageType responseMessageType in items)
		{
			if (responseMessageType.ResponseClass == ResponseClassType.Success)
			{
				ItemInfoResponseMessageType itemInfoResponseMessageType = (ItemInfoResponseMessageType)responseMessageType;
				ItemType[] items2 = itemInfoResponseMessageType.Items.Items;
				int num = 0;
				if (num < items2.Length)
				{
					ItemType itemType = items2[num];
					MailBatch mailBatch = new MailBatch(folderId, itemType, exchangeServiceBinding);
					return mailBatch.Mails[0];
				}
				continue;
			}
			if (responseMessageType.ResponseCodeSpecified && responseMessageType.ResponseCode == ResponseCodeType.ErrorAccessDenied)
			{
				throw new AccessDeniedException(responseMessageType.MessageText);
			}
			throw new InvalidOperationException(responseMessageType.MessageText);
		}
		throw new ObjectNotFoundException();
	}

	[Browsable(true)]
	public byte[] GetMailSecurity(string folderId, string mailId)
	{
		byte[] mailItemSecurity = FolderSecurityCache.GetMailItemSecurity(exchangeServiceBinding.Url, folderId);
		if (mailItemSecurity == null)
		{
			GetFolderSecurity(folderId);
			mailItemSecurity = FolderSecurityCache.GetMailItemSecurity(exchangeServiceBinding.Url, folderId);
		}
		return mailItemSecurity;
	}

	[Browsable(true)]
	public Attachment GetAttachment(string attachmentId)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		AttachmentIdType attachmentIdType = new AttachmentIdType();
		attachmentIdType.Id = attachmentId;
		GetAttachmentType getAttachmentType = new GetAttachmentType();
		getAttachmentType.AttachmentIds = new RequestAttachmentIdType[1] { attachmentIdType };
		getAttachmentType.AttachmentShape = new AttachmentResponseShapeType();
		getAttachmentType.AttachmentShape.IncludeMimeContent = true;
		getAttachmentType.AttachmentShape.IncludeMimeContentSpecified = true;
		getAttachmentType.AttachmentShape.BodyType = BodyTypeResponseType.Text;
		getAttachmentType.AttachmentShape.BodyTypeSpecified = true;
		GetAttachmentResponseType attachment = exchangeServiceBinding.GetAttachment(getAttachmentType);
		ResponseMessageType[] items = attachment.ResponseMessages.Items;
		int num = 0;
		if (num < items.Length)
		{
			ResponseMessageType responseMessageType = items[num];
			if (responseMessageType.ResponseClass == ResponseClassType.Success)
			{
				AttachmentInfoResponseMessageType attachmentInfoResponseMessageType = (AttachmentInfoResponseMessageType)responseMessageType;
				return new Attachment(attachmentInfoResponseMessageType.Attachments[0]);
			}
			if (responseMessageType.ResponseCodeSpecified && responseMessageType.ResponseCode == ResponseCodeType.ErrorAccessDenied)
			{
				throw new AccessDeniedException(responseMessageType.MessageText);
			}
			throw new InvalidOperationException(responseMessageType.MessageText);
		}
		throw new ObjectNotFoundException();
	}

	public string GetFolderEWSId(string owaId)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(owaId))
		{
			throw new ArgumentNullException(owaId, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_NoOWAID, CultureInfo.InvariantCulture));
		}
		ConvertIdType convertIdType = new ConvertIdType();
		convertIdType.DestinationFormat = IdFormatType.EwsId;
		convertIdType.SourceIds = new AlternateIdBaseType[1];
		AlternatePublicFolderIdType alternatePublicFolderIdType = new AlternatePublicFolderIdType();
		alternatePublicFolderIdType.Format = IdFormatType.OwaId;
		alternatePublicFolderIdType.FolderId = owaId;
		convertIdType.SourceIds[0] = alternatePublicFolderIdType;
		ConvertIdResponseType convertIdResponseType = exchangeServiceBinding.ConvertId(convertIdType);
		ResponseMessageType[] items = convertIdResponseType.ResponseMessages.Items;
		if (items.Length != 1)
		{
			throw new ObjectNotFoundException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_CommunicationError, CultureInfo.InvariantCulture));
		}
		if (items[0].ResponseClass == ResponseClassType.Success)
		{
			ConvertIdResponseMessageType convertIdResponseMessageType = (ConvertIdResponseMessageType)items[0];
			AlternatePublicFolderIdType alternatePublicFolderIdType2 = (AlternatePublicFolderIdType)convertIdResponseMessageType.AlternateId;
			return alternatePublicFolderIdType2.FolderId;
		}
		throw new InvalidOperationException(items[0].MessageText);
	}

	public string GetItemEWSId(string owaId)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(owaId))
		{
			throw new ArgumentNullException(owaId, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_NoOWAID, CultureInfo.InvariantCulture));
		}
		ConvertIdType convertIdType = new ConvertIdType();
		convertIdType.DestinationFormat = IdFormatType.EwsId;
		convertIdType.SourceIds = new AlternateIdBaseType[1];
		AlternatePublicFolderItemIdType alternatePublicFolderItemIdType = new AlternatePublicFolderItemIdType();
		alternatePublicFolderItemIdType.Format = IdFormatType.OwaId;
		alternatePublicFolderItemIdType.FolderId = owaId;
		alternatePublicFolderItemIdType.ItemId = owaId;
		convertIdType.SourceIds[0] = alternatePublicFolderItemIdType;
		ConvertIdResponseType convertIdResponseType = exchangeServiceBinding.ConvertId(convertIdType);
		ResponseMessageType[] items = convertIdResponseType.ResponseMessages.Items;
		if (items.Length != 1)
		{
			throw new ObjectNotFoundException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_CommunicationError, CultureInfo.InvariantCulture));
		}
		if (items[0].ResponseClass == ResponseClassType.Success)
		{
			ConvertIdResponseMessageType convertIdResponseMessageType = (ConvertIdResponseMessageType)items[0];
			AlternatePublicFolderItemIdType alternatePublicFolderItemIdType2 = (AlternatePublicFolderItemIdType)convertIdResponseMessageType.AlternateId;
			return alternatePublicFolderItemIdType2.ItemId;
		}
		throw new InvalidOperationException(items[0].MessageText);
	}
}
