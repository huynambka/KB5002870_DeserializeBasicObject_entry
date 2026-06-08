using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.FileSync;

internal abstract class SyncViewBase : ISyncView
{
	private List<string> m_fieldRefs = new List<string>();

	private List<SyncRecordField> m_viewFields = new List<SyncRecordField>();

	private string m_viewFieldsXml;

	public string Name { get; private set; }

	public virtual ISyncView SummaryView => this;

	public IEnumerable<string> FieldRefs => m_fieldRefs;

	public IEnumerable<SyncRecordField> ViewFields => m_viewFields;

	public string ViewFieldsXml
	{
		get
		{
			if (m_viewFieldsXml == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string fieldRef in m_fieldRefs)
				{
					stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", fieldRef);
				}
				m_viewFieldsXml = stringBuilder.ToString();
			}
			return m_viewFieldsXml;
		}
	}

	protected SyncViewBase(string name, params ViewFieldInfo[] fieldList)
	{
		Name = name;
		foreach (ViewFieldInfo fieldInfo in fieldList)
		{
			AddField(fieldInfo);
		}
		AddRequiredFields();
	}

	private void AddRequiredFields()
	{
		AddField(ViewFieldInfo.ID);
	}

	public void AddField(ViewFieldInfo fieldInfo)
	{
		if (!m_viewFields.Contains(fieldInfo.Field))
		{
			m_viewFields.Add(fieldInfo.Field);
		}
		string[] fieldNames = fieldInfo.FieldNames;
		foreach (string item in fieldNames)
		{
			if (!m_fieldRefs.Contains(item))
			{
				m_fieldRefs.Add(item);
			}
		}
	}

	public bool HasField(ViewFieldInfo fieldInfo)
	{
		return m_viewFields.Contains(fieldInfo.Field);
	}
}
