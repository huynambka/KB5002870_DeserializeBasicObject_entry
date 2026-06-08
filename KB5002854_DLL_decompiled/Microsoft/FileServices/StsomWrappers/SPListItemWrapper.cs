using System;
using System.Collections;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPListItemWrapper : ISPListItemWrapper, ISPFieldWrapperValueSource
{
	private readonly SPListItem m_listItem;

	private MediaServiceMetadata m_mediaServiceFastMetadata;

	public string ContentType => (string)m_listItem.GetValue("ContentType", false);

	public string ContentTypeId
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			SPContentTypeId contentTypeId = m_listItem.ContentTypeId;
			return ((SPContentTypeId)(ref contentTypeId)).StringValue;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			SPContentTypeId empty = SPContentTypeId.Empty;
			if (value != null)
			{
				((SPContentTypeId)(ref empty))._002Ector(value);
			}
			((SPItem)m_listItem)["ContentTypeId"] = empty;
		}
	}

	public DateTime Created => DateTime.SpecifyKind((DateTime)((SPItem)m_listItem)["Created"], DateTimeKind.Utc);

	public ISPUserWrapper Creator
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			string text = null;
			ISPUserWrapper result = null;
			try
			{
				text = (string)m_listItem.GetValue("Author", false);
				if (text != null)
				{
					SPFieldUserValue val = new SPFieldUserValue(m_listItem.Web, text);
					result = SPUserWrapper.Get(m_listItem.Web, ((SPFieldLookupValue)val).LookupId);
				}
			}
			catch (Exception ex)
			{
				SPTracer.Instance.SendTraceTag(22381708u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to resolve list item creator '{0}' to an SPUser (Exception = {0})\r\n{1}", text ?? "<null>", ex.GetType().Name, ex.Message);
			}
			return result;
		}
	}

	public string ETag => $"\"{m_listItem.UniqueId},{m_listItem.OwsHiddenVersion}\"";

	public int Id => ((SPItem)m_listItem).ID;

	public ISPListWrapper List => new SPListWrapper(m_listItem.ParentList);

	public MediaServiceMetadata MediaServiceFastMetadata
	{
		get
		{
			if (m_mediaServiceFastMetadata == null && m_listItem.GetValue("MediaServiceFastMetadata", false) is string fieldValue)
			{
				m_mediaServiceFastMetadata = MediaServiceMetadata.DeserializeMetadata(fieldValue);
			}
			return m_mediaServiceFastMetadata;
		}
	}

	public DateTime Modified => DateTime.SpecifyKind((DateTime)((SPItem)m_listItem)["Modified"], DateTimeKind.Utc);

	public ISPUserWrapper Modifier
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			string text = null;
			ISPUserWrapper result = null;
			try
			{
				text = (string)m_listItem.GetValue("Editor", false);
				if (text != null)
				{
					SPFieldUserValue val = new SPFieldUserValue(m_listItem.Web, text);
					result = SPUserWrapper.Get(m_listItem.Web, ((SPFieldLookupValue)val).LookupId);
				}
			}
			catch (Exception ex)
			{
				SPTracer.Instance.SendTraceTag(22381708u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to resolve list item modifier '{0}' to an SPUser (Exception = {0})\r\n{1}", text ?? "<null>", ex.GetType().Name, ex.Message);
			}
			return result;
		}
	}

	public string Name => m_listItem.Name;

	public Guid ParentUniqueId
	{
		get
		{
			Guid result = Guid.Empty;
			string text = (string)m_listItem.GetValue("ParentUniqueId", false);
			if (!string.IsNullOrEmpty(text))
			{
				result = Guid.Parse(text);
			}
			return result;
		}
	}

	public Hashtable Properties => m_listItem.Properties;

	public Guid UniqueId => m_listItem.UniqueId;

	public string Url
	{
		get
		{
			string text = SPUrlUtility.CombineUrl(m_listItem.Web.Url, m_listItem.Url);
			if (SPUtility.NeedsClientFileRestore(text))
			{
				text = SPUtility.GetOriginalClientFilename(text, false);
			}
			return SPHttpUtility.UrlPathEncode(text, false, true, true);
		}
	}

	public ISPListItemVersionsWrapper Versions => new SPListItemVersionsWrapper(m_listItem);

	public int VersionId => (int)((SPItem)m_listItem)["_UIVersion"];

	internal SPListItem WrappedListItem => m_listItem;

	public SPFileLevel Level => m_listItem.Level;

	public SPListItemWrapper(SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		m_listItem = listItem;
	}

	public void Delete()
	{
		((SPItem)m_listItem).Delete();
	}

	public object GetFieldValue(string fieldName)
	{
		if (fieldName == null)
		{
			throw new ArgumentNullException("fieldName");
		}
		return m_listItem.GetValue(fieldName);
	}

	public object GetFieldValue(ISPFieldWrapper spFieldWrapper)
	{
		if (spFieldWrapper == null)
		{
			throw new ArgumentNullException("spFieldWrapper");
		}
		if (!(spFieldWrapper is SPFieldWrapper { WrappedField: var wrappedField } sPFieldWrapper))
		{
			throw new InvalidOperationException("Wrapper contract violation");
		}
		object value = m_listItem.GetValue(wrappedField, -1, false, false);
		return SPFieldWrapperValueSourceHelper.NormalizeFieldValue(sPFieldWrapper, value);
	}

	public void Update(NamedClientValueCollection fieldValues = null)
	{
		if (fieldValues != null)
		{
			m_listItem.SetFieldValuesFromRequestValues(m_listItem.ParentList, fieldValues, false, false);
		}
		((SPItem)m_listItem).Update();
	}
}
