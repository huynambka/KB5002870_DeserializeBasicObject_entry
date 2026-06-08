using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocumentSetVersion
{
	private const int COMMENTS_MAX_LENGH = 1023;

	private DocumentSetVersionCollection m_parentCollection;

	private string m_strLabel;

	private bool m_isLastMajor;

	private DateTime m_dtCreated;

	private string m_strCreatedBy;

	private string m_comments;

	private List<DocumentSetVersionField> m_fields;

	private List<DocumentSetVersionItem> m_contents;

	public string VersionLabel => m_strLabel;

	public bool IsLastMajor => m_isLastMajor;

	public DateTime Created => m_dtCreated;

	public string CreatedBy => m_strCreatedBy;

	public string Comments => m_comments;

	public DocumentSetVersionCollection ParentCollection => m_parentCollection;

	internal List<DocumentSetVersionField> Fields
	{
		get
		{
			if (m_fields == null)
			{
				m_fields = new List<DocumentSetVersionField>();
			}
			return m_fields;
		}
		set
		{
			m_fields = value;
		}
	}

	internal List<DocumentSetVersionItem> Contents
	{
		get
		{
			if (m_contents == null)
			{
				m_contents = new List<DocumentSetVersionItem>();
			}
			return m_contents;
		}
		set
		{
			m_contents = value;
		}
	}

	internal DocumentSetVersion(DocumentSetVersionCollection parent, string label, string comments, bool isLastMajor, DateTime createdOn, string createdByUserName)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (string.IsNullOrEmpty(label))
		{
			throw new ArgumentNullException("label");
		}
		if (parent.Contains(label))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_DuplicateSnapshotException, CultureInfo.CurrentUICulture), new object[1] { label }), "label");
		}
		if (!string.IsNullOrEmpty(comments) && comments.Length > 1023)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_CommentsLengthException, CultureInfo.CurrentUICulture), new object[2] { comments.Length, 1023 }));
		}
		if (string.IsNullOrEmpty(createdByUserName))
		{
			throw new ArgumentNullException("createdByUserName");
		}
		m_parentCollection = parent;
		m_strLabel = label;
		m_comments = comments;
		m_isLastMajor = isLastMajor;
		if (createdOn.Kind == DateTimeKind.Local)
		{
			m_dtCreated = createdOn.ToUniversalTime();
		}
		else
		{
			m_dtCreated = createdOn;
		}
		m_strCreatedBy = createdByUserName;
	}

	public void Delete()
	{
		ParentCollection.Delete(VersionLabel);
		m_parentCollection = null;
		m_strLabel = null;
		m_isLastMajor = false;
		m_dtCreated = DateTime.MinValue;
		m_strCreatedBy = null;
		m_comments = null;
		m_fields = null;
		m_contents = null;
	}

	public List<DocumentSetVersionField> GetDisplayFields()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		SPField val = null;
		for (int i = 0; i < Fields.Count; i++)
		{
			DocumentSetVersionField value = Fields[i];
			if (value.IsFieldFound)
			{
				try
				{
					val = ((SPItem)ParentCollection.Folder.Item).Fields[value.Id];
					value.Title = val.Title;
					if ((int)val.Type == 4 && value.Value != null)
					{
						DateTime dateTime = DateTime.SpecifyKind((DateTime)value.Value, DateTimeKind.Local).ToUniversalTime();
						value.FormattedValue = val.GetFieldValueAsHtml((object)dateTime);
					}
					else
					{
						value.FormattedValue = val.GetFieldValueAsHtml(value.Value);
					}
				}
				catch (ArgumentException)
				{
					value.IsFieldFound = false;
				}
			}
			Fields[i] = value;
		}
		return Fields;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	public List<DocumentSetVersionItem> GetDisplayContents()
	{
		SPListItem val = null;
		for (int i = 0; i < Contents.Count; i++)
		{
			DocumentSetVersionItem value = Contents[i];
			ContentItem contentItem = ParentCollection.Items[value.InternalId];
			if (value.IsItemFound)
			{
				try
				{
					val = contentItem.Item;
					value.Title = Path.GetFileNameWithoutExtension(val.Name);
					value.ItemUrl = val.Url;
				}
				catch
				{
					value.IsItemFound = false;
				}
			}
			Contents[i] = value;
		}
		return Contents;
	}
}
