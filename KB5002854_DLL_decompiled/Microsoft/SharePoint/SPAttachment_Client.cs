using System.IO;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "Attachment", ServerTypeId = "abd102de-1731-4be2-ae7e-3515371cc5c7", ReadStreamMethodClientName = "OpenBinaryStream", WriteStreamMethodClientName = "SaveBinaryStream", DeleteMethodClientName = "DeleteObject", ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "Microsoft.SharePoint.SPObjectFactory.GetCanonicalId", FactoryType = typeof(SPObjectFactory), EntityKeyPropertyNames = "FileName", SampleUrl = "{apiroot}/web/lists({listid})/items({itemid})/attachmentfiles({filename})")]
internal sealed class SPAttachment_Client
{
	private SPListItem m_item;

	private SPResourcePath m_serverRelativeUrl;

	[ClientCallable]
	[PoundPercentUnsafe(ID = "16452162-ba05-46b1-acdb-edb2a9efb9fe", AlternateNotImplemented = false)]
	public string ServerRelativeUrl => SPResourcePath.GetDecodedUrlOrDefault(ServerRelativePath);

	[ClientCallable(IsBeta = true)]
	public SPResourcePath ServerRelativePath => m_serverRelativeUrl;

	[ClientCallable]
	public string FileName => SPResourcePath.GetDecodedUrlOrDefault(FileNameAsPath);

	[ClientCallable]
	public SPResourcePath FileNameAsPath
	{
		get
		{
			int num = m_serverRelativeUrl.DecodedUrl.LastIndexOf('/');
			if (num > 0)
			{
				return SPResourcePath.FromDecodedUrl(m_serverRelativeUrl.DecodedUrl.Substring(num + 1));
			}
			return m_serverRelativeUrl;
		}
	}

	internal SPListItem Item => m_item;

	internal SPAttachment_Client(SPListItem item, SPResourcePath serverRelativeUrl)
	{
		m_item = item;
		m_serverRelativeUrl = serverRelativeUrl;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal Stream OpenBinaryStream()
	{
		SPFile fileByServerRelativePath_Client = m_item.ParentList.Lists.Web.GetFileByServerRelativePath_Client(m_serverRelativeUrl);
		return fileByServerRelativePath_Client.OpenBinaryStream();
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void SaveBinaryStream(Stream stream)
	{
		SPFile fileByServerRelativePath_Client = m_item.ParentList.Lists.Web.GetFileByServerRelativePath_Client(m_serverRelativeUrl);
		fileByServerRelativePath_Client.SaveBinary(stream);
	}

	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	internal void Delete()
	{
		m_item.Attachments.DeleteNow(FileNameAsPath);
	}

	[ClientCallableMethod(Name = "RecycleObject", RemoveThisObjectFromParentCollection = true)]
	internal void Recycle()
	{
		m_item.Attachments.RecycleNow(FileNameAsPath);
	}
}
