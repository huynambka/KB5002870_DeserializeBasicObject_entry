using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class BulkWorkflowWorkItem
{
	private static char[] s_rgstrEqualSplit = new char[1] { '=' };

	private static char[] s_rgstrAndSplit = new char[1] { '&' };

	private string m_strQueryString;

	private string m_strFormData;

	private string m_strUsersToNotify;

	private Guid m_gWorkflowTemplateId;

	private int m_nTaskType;

	public string QueryString
	{
		get
		{
			return m_strQueryString;
		}
		set
		{
			m_strQueryString = value;
		}
	}

	public string FormData
	{
		get
		{
			return m_strFormData;
		}
		set
		{
			m_strFormData = value;
		}
	}

	public string UsersToNotify
	{
		get
		{
			return m_strUsersToNotify;
		}
		set
		{
			m_strUsersToNotify = value;
		}
	}

	public Guid WorkflowTemplateId
	{
		get
		{
			return m_gWorkflowTemplateId;
		}
		set
		{
			m_gWorkflowTemplateId = value;
		}
	}

	public int TaskType
	{
		get
		{
			return m_nTaskType;
		}
		set
		{
			m_nTaskType = value;
		}
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public Guid Add(SPWeb web, DateTime schedule, Guid gParentId, int nItemId, bool fRememberWebId, Guid gItemUniqueId, Guid gBatchId, int nUserId)
	{
		if (!FHaveRequiredArgs() || web == null || gParentId == Guid.Empty)
		{
			throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJD_MissingProps));
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(BulkWorkflowWorkItem));
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		xmlSerializer.Serialize(stringWriter, this);
		SPSite site = web.Site;
		string text = stringWriter.ToString();
		stringWriter.Dispose();
		return site.AddWorkItem(Guid.NewGuid(), schedule, BulkWorkflowWIJD.BulkWorkflowWIType, web.ID, gParentId, nItemId, fRememberWebId, gItemUniqueId, gBatchId, nUserId, (byte[])null, text, Guid.Empty);
	}

	public NameValueCollection GetQueryString()
	{
		if (string.IsNullOrEmpty(m_strQueryString))
		{
			return null;
		}
		NameValueCollection nameValueCollection = new NameValueCollection();
		string[] array = m_strQueryString.Split(s_rgstrAndSplit);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(s_rgstrEqualSplit);
			if (array3.Length == 2)
			{
				if (array3[0].ToLower(CultureInfo.InvariantCulture).Equals("source"))
				{
					nameValueCollection.Add(array3[0], SPHttpUtility.UrlKeyValueDecode(array3[1]));
				}
				else
				{
					nameValueCollection.Add(array3[0], array3[1]);
				}
			}
		}
		return nameValueCollection;
	}

	public static BulkWorkflowWorkItem Deserialize(string strSerialization)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(BulkWorkflowWorkItem));
		BulkWorkflowWorkItem bulkWorkflowWorkItem = null;
		using StringReader input = new StringReader(strSerialization);
		using XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
		{
			XmlResolver = null
		});
		return (BulkWorkflowWorkItem)xmlSerializer.Deserialize(xmlReader);
	}

	private bool FHaveRequiredArgs()
	{
		if (!string.IsNullOrEmpty(m_strQueryString) && !string.IsNullOrEmpty(m_strFormData))
		{
			return m_gWorkflowTemplateId != Guid.Empty;
		}
		return false;
	}

	public BulkWorkflowWorkItem()
	{
	}

	public BulkWorkflowWorkItem(string strFormData, NameValueCollection nvcQueryString, Guid gWorkflowTemplateId, int nTaskType)
	{
		m_strFormData = strFormData;
		m_strQueryString = ((nvcQueryString == null) ? string.Empty : nvcQueryString.ToString());
		m_gWorkflowTemplateId = gWorkflowTemplateId;
		m_nTaskType = nTaskType;
	}
}
