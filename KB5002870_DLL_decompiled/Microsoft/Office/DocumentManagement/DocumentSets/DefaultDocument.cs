using System;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

[ClientCallableType(ServerTypeId = "3857FB61-5135-4F22-91AE-F5DD7BF7A3A9", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public class DefaultDocument
{
	private SPContentType m_ctDocSet;

	private SPResourcePath m_docPath;

	private SPContentTypeId m_contentTypeId;

	private static Guid s_guidUseSPResourcePath = new Guid("{74CA6D28-818D-4FA5-BA0E-F24EB4E7AC8F}");

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[PoundPercentUnsafe("Use DocumentPath instead", "54f8f5ef-a689-4fe9-a51c-15d08dab5377")]
	public string Name
	{
		get
		{
			int num = m_docPath.DecodedUrl.LastIndexOf('/');
			return m_docPath.DecodedUrl.Substring(num + 1);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[SuppressPoundPercentUnsafeRef(new string[] { "54f8f5ef-a689-4fe9-a51c-15d08dab5377" })]
	public SPResourcePath DocumentPath => SPResourcePath.FromDecodedUrl(Name);

	internal SPResourcePath FolderPath
	{
		get
		{
			int num = m_docPath.DecodedUrl.LastIndexOf('/');
			string text = m_docPath.DecodedUrl.Substring(0, num + 1);
			return SPResourcePath.FromDecodedUrl(text);
		}
	}

	internal SPResourcePath FullPath => m_docPath;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SPContentTypeId ContentTypeId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_contentTypeId;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_contentTypeId = value;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "37849ab3-cb4c-41d7-9972-fc8caa3318bf" })]
	public SPFile File
	{
		get
		{
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "ContentIterator.ProvisionDefaultDocuments"))
			{
				return ContentIterator.GetFileInFolder(m_ctDocSet.ResourceFolder, m_docPath);
			}
			return ContentIterator.GetFileInFolder(m_ctDocSet.ResourceFolder, m_docPath.DecodedUrl);
		}
	}

	internal DefaultDocument(SPContentType ctDocSet, string name, SPContentTypeId ctId)
		: this(ctDocSet, SPResourcePath.FromLegacyUrl(name), ctId)
	{
	}//IL_0008: Unknown result type (might be due to invalid IL or missing references)


	internal DefaultDocument(SPContentType ctDocSet, SPResourcePath path, SPContentTypeId ctId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		m_ctDocSet = ctDocSet;
		m_docPath = path;
		m_contentTypeId = ctId;
	}
}
