using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FormCollection", ServerTypeId = "{078611ea-ce4d-45c0-9b7a-d4b1b46cc327}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPForm), SampleUrl = "{apiroot}/web/lists({listid})/forms")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFormCollection : SPBaseCollection
{
	private SPList m_List;

	private int m_iCount;

	private XmlDocument m_xdForms;

	private bool m_bOnlyFormAttributes = true;

	private bool isDirty;

	internal override bool IsDirty => isDirty;

	public SPList List => m_List;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			ThrowIfDirty();
			return m_iCount;
		}
	}

	public string SchemaXml
	{
		get
		{
			ThrowIfDirty();
			SPFormCollection sPFormCollection = new SPFormCollection(List);
			return sPFormCollection.m_xdForms.DocumentElement.OuterXml;
		}
	}

	public SPForm this[int iIndex]
	{
		get
		{
			if (iIndex < 0 || iIndex >= Count)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(859072306u, ULSCat.msoulscat_WSS_General, "iIndex", typeof(ArgumentOutOfRangeException));
			}
			return new SPForm(this, m_xdForms.DocumentElement.ChildNodes.Item(iIndex));
		}
	}

	[PoundPercentUnsafe(ID = "84f83502-8ddb-49c4-bef3-cb34efedf683", Message = "Use this[SPResourcePath] instead.")]
	public SPForm this[string url]
	{
		get
		{
			ThrowIfDirty();
			SPResourcePath path = SPResourcePath.FromLegacyUrl(List.ParentWeb.GetServerRelativeUrlFromUrl(url));
			return this[path];
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPForm this[SPResourcePath path]
	{
		get
		{
			SPForm sPForm = null;
			ThrowIfDirty();
			SPResourcePath serverRelativeUrlFromUrl = List.ParentWeb.GetServerRelativeUrlFromUrl(path, includeQueryString: true, canonicalizeUrl: false);
			if (SPResourcePath.IsNullOrEmpty(serverRelativeUrlFromUrl))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(21308230u, ULSCat.msoulscat_WSS_General, "path", typeof(ArgumentNullException));
			}
			foreach (XmlElement childNode in m_xdForms.DocumentElement.ChildNodes)
			{
				if (SPUtility.StsCompareStrings(childNode.GetAttribute("Url"), serverRelativeUrlFromUrl.DecodedUrl))
				{
					sPForm = new SPForm(this, childNode);
					break;
				}
			}
			if (sPForm == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(21308231u, ULSCat.msoulscat_WSS_General, "path", typeof(ArgumentException), "CantFindFormMathingUrl", SPResourcePath.ToDecodedUrl(path));
			}
			return sPForm;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.EnumParameter)]
	public SPForm this[PAGETYPE formType]
	{
		[ClientCallableMethod(Name = "GetByPageType", CacheReturnValue = true)]
		get
		{
			string text = null;
			int num = 0;
			int num2 = 0;
			ThrowIfDirty();
			text = FormType2String(formType);
			if (string.IsNullOrEmpty(text))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(859072309u, ULSCat.msoulscat_WSS_General, "formType", typeof(ArgumentNullException));
			}
			ULS.SendTraceTag(1953194606u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning to search for SPForm of PAGETYPE {0}.", text);
			XmlNode xmlNode = null;
			foreach (XmlElement childNode in m_xdForms.DocumentElement.ChildNodes)
			{
				num = string.Compare(childNode.GetAttribute("Type"), text, StringComparison.InvariantCultureIgnoreCase);
				num2 = string.Compare(childNode.GetAttribute("Default"), "True", StringComparison.InvariantCultureIgnoreCase);
				if (num == 0 && num2 == 0)
				{
					return new SPForm(this, childNode);
				}
				if (num == 0 && xmlNode == null)
				{
					xmlNode = childNode;
				}
			}
			if (xmlNode != null)
			{
				ULS.SendTraceTag(1953194608u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to find a default SPForm of type {0}.  So, returning the first SPForm at form schema xml {1}", text, xmlNode.OuterXml);
				return new SPForm(this, xmlNode);
			}
			ULS.SendTraceTag(1953194610u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Did not find an SPForm matching type {0}", text);
			return null;
		}
	}

	internal SPFormCollection(SPList list)
	{
		m_List = list;
		InitForms(m_bOnlyFormAttributes, bNeedInitAll: true);
	}

	internal SPFormCollection(SPList list, bool bNeedInitAll)
	{
		m_List = list;
		InitForms(m_bOnlyFormAttributes, bNeedInitAll);
	}

	internal static string FormType2String(PAGETYPE formType)
	{
		string result = null;
		switch (formType)
		{
		case PAGETYPE.PAGE_DISPLAYFORM:
			result = "DisplayForm";
			break;
		case PAGETYPE.PAGE_EDITFORM:
			result = "EditForm";
			break;
		case PAGETYPE.PAGE_NEWFORM:
			result = "NewForm";
			break;
		}
		return result;
	}

	internal static PAGETYPE FormString2Type(string strType)
	{
		PAGETYPE result = PAGETYPE.PAGE_INVALID;
		switch (strType)
		{
		case "DisplayForm":
			result = PAGETYPE.PAGE_DISPLAYFORM;
			break;
		case "EditForm":
			result = PAGETYPE.PAGE_EDITFORM;
			break;
		case "NewForm":
			result = PAGETYPE.PAGE_NEWFORM;
			break;
		}
		return result;
	}

	internal void InitForms(bool bOnlyFormAttributes, bool bNeedInitAll)
	{
		if (m_bOnlyFormAttributes && (m_xdForms == null || !bOnlyFormAttributes))
		{
			string text = null;
			SPSecurity.SetListInHttpContext(HttpContext.Current, m_List.InternalName);
			SPStringCallback sPStringCallback = new SPStringCallback();
			m_List.Lists.Web.Request.GetSchemaXML(m_List.Lists.Web.Url, m_List.InternalName, 2u, bOnlyFormAttributes, bExtendedFieldsProperties: false, bNeedInitAll, (ISPDataCallback)(object)sPStringCallback);
			text = sPStringCallback.StringResult;
			m_xdForms = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				m_xdForms.Load(xmlTextReader);
			}
			XmlElement documentElement = m_xdForms.DocumentElement;
			XmlNodeList childNodes = documentElement.ChildNodes;
			m_iCount = childNodes.Count;
			m_bOnlyFormAttributes = bOnlyFormAttributes;
			isDirty = false;
		}
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}

	[ClientCallableMethod(Name = "GetById", OperationType = OperationType.Read, CacheReturnValue = true)]
	internal SPForm GetById(Guid id)
	{
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPForm sPForm = (SPForm)enumerator.Current;
				if (sPForm.ID == id)
				{
					return sPForm;
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		throw new ArgumentOutOfRangeException("id");
	}

	internal SPForm GetFormFrom(int formId, PAGETYPE formType)
	{
		SPForm sPForm = null;
		string text = null;
		string text2 = null;
		int num = 0;
		int num2 = 0;
		ThrowIfDirty();
		text2 = formId.ToString(CultureInfo.InvariantCulture);
		text = FormType2String(formType);
		if (string.IsNullOrEmpty(text))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(859072310u, ULSCat.msoulscat_WSS_General, "formType", typeof(ArgumentException));
		}
		ULS.SendTraceTag(1953194612u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning to search for SPForm with form id {0}, form PAGETYPE {1}.", text2, text);
		foreach (XmlElement childNode in m_xdForms.DocumentElement.ChildNodes)
		{
			num2 = string.Compare(childNode.GetAttribute("FormID"), text2, StringComparison.CurrentCultureIgnoreCase);
			num = string.Compare(childNode.GetAttribute("Type"), text, StringComparison.CurrentCultureIgnoreCase);
			if (num2 == 0 && num == 0)
			{
				sPForm = new SPForm(this, childNode);
				break;
			}
		}
		if (sPForm == null)
		{
			ULS.SendTraceTag(2020434792u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Did not find an SPForm matching FormId {0}, PageType {1}", text2, text);
		}
		return sPForm;
	}

	internal void SetDirty()
	{
		ULS.SendTraceTag(2020434793u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Setting the SPFormCollection as dirty for list title {0}, list id {1}", (m_List == null) ? "<unknownlist>" : m_List.Title, (m_List == null) ? "<unknownlist>" : m_List.InternalName);
		isDirty = true;
	}

	internal void ThrowIfDirty()
	{
		if (isDirty)
		{
			ULS.SendTraceTag(2020434804u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPFormCollection is dirty for list title {0}, list id {1}", (m_List == null) ? "<unknownlist>" : m_List.Title, (m_List == null) ? "<unknownlist>" : m_List.InternalName);
			SPUtility.ThrowSPExceptionWithTraceTag(859072311u, ULSCat.msoulscat_WSS_General, "SPFormCollectionIsDirty");
		}
	}
}
