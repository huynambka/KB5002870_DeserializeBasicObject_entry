using System;
using System.Globalization;
using System.IO;
using Microsoft.Web.Design;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartMarkupDataSet : WebPartDataSet
{
	internal enum WebPartMarkupFields
	{
		StorageKey,
		ID,
		ZoneID,
		PartOrder,
		Source,
		IsVSAttributeMarkup,
		ListName,
		Flags,
		Type,
		BaseViewId
	}

	private object[,] webPartDataList;

	private object[] allUsersPropertiesList;

	private object[] perUserPropertiesList;

	private string allRegisterDirectives;

	public IServerDocumentDesigner documentDesigner;

	public IntPtr pWebPartUpdater;

	private int m_count;

	private int m_index;

	public string ListName => (string)webPartDataList[6, m_index];

	public int Flags => (int)webPartDataList[7, m_index];

	public int Type => (int)webPartDataList[8, m_index];

	public int BaseViewId
	{
		get
		{
			if (IsFieldNull(WebPartMarkupFields.BaseViewId))
			{
				return 0;
			}
			return Convert.ToInt32(webPartDataList[9, m_index], CultureInfo.InvariantCulture);
		}
	}

	public override int Count => m_count;

	public override int Index
	{
		get
		{
			return m_index;
		}
		set
		{
			m_index = value;
		}
	}

	public override Guid StorageKey => new Guid((string)webPartDataList[0, m_index]);

	public override string ID => (string)webPartDataList[1, m_index];

	public override string ZoneId => (string)webPartDataList[2, m_index];

	public override int PartOrder => (int)webPartDataList[3, m_index];

	public override WebPartType WebPartType
	{
		get
		{
			return WebPartType.Shared;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override string Source => (string)webPartDataList[4, m_index];

	public string AllRegisterDirectives
	{
		get
		{
			if (string.IsNullOrEmpty(allRegisterDirectives))
			{
				using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				if (documentDesigner != null)
				{
					RegisterDirectiveManager registerDirectiveManager = documentDesigner.GetRegisterDirectiveManager();
					if (registerDirectiveManager != null)
					{
						registerDirectiveManager.AllDirectives.GetHtml((TextWriter)stringWriter, false, false);
						allRegisterDirectives = stringWriter.ToString();
					}
				}
			}
			return allRegisterDirectives;
		}
	}

	public override WebPartDataOrigin DataOrigin => WebPartDataOrigin.FromMarkup;

	public bool IsVSAttributeMarkup => Convert.ToBoolean((int)webPartDataList[5, m_index]);

	public override byte[] AllUsersProperties
	{
		get
		{
			return (byte[])allUsersPropertiesList[m_index];
		}
		set
		{
			allUsersPropertiesList[m_index] = value;
		}
	}

	public override byte[] PerUserProperties
	{
		get
		{
			return (byte[])perUserPropertiesList[m_index];
		}
		set
		{
			perUserPropertiesList[m_index] = value;
		}
	}

	public bool IsFieldNull(WebPartMarkupFields field)
	{
		return null == webPartDataList[(int)field, m_index];
	}

	public WebPartMarkupDataSet(object[,] _webPartDataList, IServerDocumentDesigner _documentDesigner, IntPtr _pWebPartUpdater)
	{
		webPartDataList = _webPartDataList;
		m_count = 1 + _webPartDataList.GetUpperBound(1);
		documentDesigner = _documentDesigner;
		pWebPartUpdater = _pWebPartUpdater;
		allUsersPropertiesList = new object[m_count];
		perUserPropertiesList = new object[m_count];
	}
}
