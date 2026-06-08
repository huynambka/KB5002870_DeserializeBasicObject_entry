using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartTypeInfo
{
	private Guid m_webPartTypeId;

	private string m_assemblyFullName;

	private string m_typeFullName;

	private Guid m_solutionId;

	private Guid? m_solutionWebId;

	private bool m_validatedTpField;

	private string m_tpAssembly;

	private string m_tpClass;

	private static Dictionary<Guid, Type> s_wellKnownWebPartTypeIds;

	internal Guid WebPartTypeId => m_webPartTypeId;

	internal Guid SolutionId => m_solutionId;

	internal Guid? SolutionWebId => m_solutionWebId;

	internal string TpWebPartTypeId
	{
		get
		{
			EnsureValidatedTpFields();
			string result = null;
			if (!Guid.Empty.Equals(m_webPartTypeId))
			{
				result = m_webPartTypeId.ToString().ToUpper(CultureInfo.InvariantCulture);
			}
			return result;
		}
	}

	internal string TpSolutionId
	{
		get
		{
			EnsureValidatedTpFields();
			string result = null;
			if (!Guid.Empty.Equals(SolutionId))
			{
				result = SolutionId.ToString().ToUpper(CultureInfo.InvariantCulture);
			}
			return result;
		}
	}

	internal string TpSolutionWebId
	{
		get
		{
			EnsureValidatedTpFields();
			if (!SolutionWebId.HasValue)
			{
				return null;
			}
			return SolutionWebId.ToString().ToUpper(CultureInfo.InvariantCulture);
		}
	}

	internal string TpAssembly
	{
		get
		{
			EnsureValidatedTpFields();
			return m_tpAssembly;
		}
	}

	internal string TpClass
	{
		get
		{
			EnsureValidatedTpFields();
			return m_tpClass;
		}
	}

	internal string TypeFullName => m_typeFullName;

	internal WebPartTypeInfo(Guid webPartTypeId, string assemblyFullName, string typeFullName, Guid solutionId, Guid? solutionWebId)
	{
		if (solutionWebId.HasValue && Guid.Empty.Equals(solutionWebId))
		{
			throw SPUtility.GetStandardArgumentException("solutionWebId");
		}
		m_webPartTypeId = webPartTypeId;
		m_assemblyFullName = assemblyFullName;
		m_typeFullName = typeFullName;
		m_solutionId = solutionId;
		m_solutionWebId = solutionWebId;
	}

	internal static WebPartTypeInfo GetWebPartTypeInfo(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		if (part is SPUserCodeWebPart sPUserCodeWebPart)
		{
			return sPUserCodeWebPart.GetWebPartTypeID();
		}
		Guid? solutionWebId = null;
		Guid solutionId = Guid.Empty;
		if (part is ClientWebPart { AppInstanceId: not null } clientWebPart)
		{
			solutionWebId = clientWebPart.ProductWebId;
			solutionId = clientWebPart.ProductId;
		}
		Type type = part.GetType();
		Guid webPartTypeID = SPWebPartReflectionHelper.GetWebPartTypeID(part.GetType());
		return new WebPartTypeInfo(webPartTypeID, type.Assembly.FullName, type.FullName, solutionId, solutionWebId);
	}

	internal static WebPartTypeInfo GetWellKnownWebPartTypeInfo(Guid webPartTypeId)
	{
		if (!TryGetWellKnownTypeId(webPartTypeId, out var type))
		{
			throw SPUtility.GetStandardArgumentException("type");
		}
		return new WebPartTypeInfo(webPartTypeId, type.Assembly.FullName, type.FullName, Guid.Empty, null);
	}

	internal static string GetListViewPartWebPartTpTypeId(Type type)
	{
		Guid webPartTypeID = SPWebPartReflectionHelper.GetWebPartTypeID(type);
		if (!TryGetWellKnownTypeId(webPartTypeID, out type))
		{
			throw SPUtility.GetStandardArgumentException("type");
		}
		return webPartTypeID.ToString().ToUpper(CultureInfo.InvariantCulture);
	}

	private void EnsureValidatedTpFields()
	{
		if (m_validatedTpField)
		{
			return;
		}
		if (TryGetWellKnownTypeId(m_webPartTypeId, out var type))
		{
			if (type.Equals(typeof(SPUserCodeWebPart)))
			{
				throw SPUtility.GetStandardArgumentException("webPartTypeId");
			}
			m_tpAssembly = null;
			m_tpClass = null;
		}
		else
		{
			m_tpAssembly = m_assemblyFullName;
			m_tpClass = m_typeFullName;
		}
		m_validatedTpField = true;
	}

	internal static bool TryGetWellKnownTypeId(Guid webPartTypeId, out Type type)
	{
		type = null;
		Dictionary<Guid, Type> wellKnownTypeIdDictionary = GetWellKnownTypeIdDictionary();
		return wellKnownTypeIdDictionary.TryGetValue(webPartTypeId, out type);
	}

	private static Dictionary<Guid, Type> GetWellKnownTypeIdDictionary()
	{
		if (s_wellKnownWebPartTypeIds == null)
		{
			Dictionary<Guid, Type> wellKnownWebPartTypedIds = new Dictionary<Guid, Type>(25);
			using (MD5HashProvider md5Provider = new MD5HashProvider())
			{
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(ImageWebPart));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(DataFormWebPart));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(DataViewWebPart));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(ListFormWebPart));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(ListViewWebPart));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(XsltListFormWebPart));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(XsltListViewWebPart));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(BlogAdminWebPart));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(BlogMonthQuickLaunch));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(ContentEditorWebPart));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(TitleBarWebPart));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(SilverlightWebPart));
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(ErrorWebPart), addPreviousVersions: true);
				AddWellKnownWebPartEntry(md5Provider, wellKnownWebPartTypedIds, typeof(SPUserCodeWebPart));
			}
			s_wellKnownWebPartTypeIds = wellKnownWebPartTypedIds;
		}
		return s_wellKnownWebPartTypeIds;
	}

	private static void AddWellKnownWebPartEntry(MD5HashProvider md5Provider, Dictionary<Guid, Type> wellKnownWebPartTypedIds, Type type, bool addPreviousVersions = false)
	{
		Guid typeIdUnsafe = SafeControls.GetTypeIdUnsafe(md5Provider, type.FullName, type.Assembly.FullName);
		wellKnownWebPartTypedIds.Add(typeIdUnsafe, type);
		if (!addPreviousVersions)
		{
			return;
		}
		int num = 16;
		int num2 = 11;
		AssemblyName assemblyName = new AssemblyName(type.Assembly.FullName);
		if (num > num2)
		{
			for (int num3 = num - 1; num3 >= num2; num3--)
			{
				ULS.SendTraceTag(2762764u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Adding typeId for Previous Version {0} for WebPart {1}", num3, type.FullName);
				assemblyName.Version = new Version(num3, 0, 0, 0);
				typeIdUnsafe = SafeControls.GetTypeIdUnsafe(md5Provider, type.FullName, assemblyName.ToString());
				wellKnownWebPartTypedIds.Add(typeIdUnsafe, type);
			}
		}
	}
}
