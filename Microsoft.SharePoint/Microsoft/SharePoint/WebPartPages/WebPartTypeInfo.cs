using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200302A RID: 12330
	internal class WebPartTypeInfo
	{
		// Token: 0x0601DDAF RID: 122287 RVA: 0x00A4F92C File Offset: 0x00A4DB2C
		internal WebPartTypeInfo(Guid webPartTypeId, string assemblyFullName, string typeFullName, Guid solutionId, Guid? solutionWebId)
		{
			if (solutionWebId != null && Guid.Empty.Equals(solutionWebId))
			{
				throw SPUtility.GetStandardArgumentException("solutionWebId");
			}
			this.m_webPartTypeId = webPartTypeId;
			this.m_assemblyFullName = assemblyFullName;
			this.m_typeFullName = typeFullName;
			this.m_solutionId = solutionId;
			this.m_solutionWebId = solutionWebId;
		}

		// Token: 0x0601DDB0 RID: 122288 RVA: 0x00A4F994 File Offset: 0x00A4DB94
		internal static WebPartTypeInfo GetWebPartTypeInfo(WebPart part)
		{
			SPUserCodeWebPart spuserCodeWebPart = part as SPUserCodeWebPart;
			WebPartTypeInfo webPartTypeInfo;
			if (spuserCodeWebPart != null)
			{
				webPartTypeInfo = spuserCodeWebPart.GetWebPartTypeID();
			}
			else
			{
				Guid? guid = null;
				Guid guid2 = Guid.Empty;
				ClientWebPart clientWebPart = part as ClientWebPart;
				if (clientWebPart != null && clientWebPart.AppInstanceId != null)
				{
					guid = new Guid?(clientWebPart.ProductWebId);
					guid2 = clientWebPart.ProductId;
				}
				Type type = part.GetType();
				Guid webPartTypeID = SPWebPartReflectionHelper.GetWebPartTypeID(part.GetType());
				webPartTypeInfo = new WebPartTypeInfo(webPartTypeID, type.Assembly.FullName, type.FullName, guid2, guid);
			}
			return webPartTypeInfo;
		}

		// Token: 0x0601DDB1 RID: 122289 RVA: 0x00A4FA2C File Offset: 0x00A4DC2C
		internal static WebPartTypeInfo GetWellKnownWebPartTypeInfo(Guid webPartTypeId)
		{
			Type type;
			if (!WebPartTypeInfo.TryGetWellKnownTypeId(webPartTypeId, out type))
			{
				throw SPUtility.GetStandardArgumentException("type");
			}
			return new WebPartTypeInfo(webPartTypeId, type.Assembly.FullName, type.FullName, Guid.Empty, null);
		}

		// Token: 0x0601DDB2 RID: 122290 RVA: 0x00A4FA78 File Offset: 0x00A4DC78
		internal static string GetListViewPartWebPartTpTypeId(Type type)
		{
			Guid webPartTypeID = SPWebPartReflectionHelper.GetWebPartTypeID(type);
			if (!WebPartTypeInfo.TryGetWellKnownTypeId(webPartTypeID, out type))
			{
				throw SPUtility.GetStandardArgumentException("type");
			}
			return webPartTypeID.ToString().ToUpper(CultureInfo.InvariantCulture);
		}

		// Token: 0x17009985 RID: 39301
		// (get) Token: 0x0601DDB3 RID: 122291 RVA: 0x00A4FAB8 File Offset: 0x00A4DCB8
		internal Guid WebPartTypeId
		{
			get
			{
				return this.m_webPartTypeId;
			}
		}

		// Token: 0x17009986 RID: 39302
		// (get) Token: 0x0601DDB4 RID: 122292 RVA: 0x00A4FAC0 File Offset: 0x00A4DCC0
		internal Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
		}

		// Token: 0x17009987 RID: 39303
		// (get) Token: 0x0601DDB5 RID: 122293 RVA: 0x00A4FAC8 File Offset: 0x00A4DCC8
		internal Guid? SolutionWebId
		{
			get
			{
				return this.m_solutionWebId;
			}
		}

		// Token: 0x17009988 RID: 39304
		// (get) Token: 0x0601DDB6 RID: 122294 RVA: 0x00A4FAD0 File Offset: 0x00A4DCD0
		internal string TpWebPartTypeId
		{
			get
			{
				this.EnsureValidatedTpFields();
				string text = null;
				if (!Guid.Empty.Equals(this.m_webPartTypeId))
				{
					text = this.m_webPartTypeId.ToString().ToUpper(CultureInfo.InvariantCulture);
				}
				return text;
			}
		}

		// Token: 0x17009989 RID: 39305
		// (get) Token: 0x0601DDB7 RID: 122295 RVA: 0x00A4FB18 File Offset: 0x00A4DD18
		internal string TpSolutionId
		{
			get
			{
				this.EnsureValidatedTpFields();
				string text = null;
				if (!Guid.Empty.Equals(this.SolutionId))
				{
					text = this.SolutionId.ToString().ToUpper(CultureInfo.InvariantCulture);
				}
				return text;
			}
		}

		// Token: 0x1700998A RID: 39306
		// (get) Token: 0x0601DDB8 RID: 122296 RVA: 0x00A4FB64 File Offset: 0x00A4DD64
		internal string TpSolutionWebId
		{
			get
			{
				this.EnsureValidatedTpFields();
				if (this.SolutionWebId == null)
				{
					return null;
				}
				return this.SolutionWebId.ToString().ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700998B RID: 39307
		// (get) Token: 0x0601DDB9 RID: 122297 RVA: 0x00A4FBA7 File Offset: 0x00A4DDA7
		internal string TpAssembly
		{
			get
			{
				this.EnsureValidatedTpFields();
				return this.m_tpAssembly;
			}
		}

		// Token: 0x1700998C RID: 39308
		// (get) Token: 0x0601DDBA RID: 122298 RVA: 0x00A4FBB5 File Offset: 0x00A4DDB5
		internal string TpClass
		{
			get
			{
				this.EnsureValidatedTpFields();
				return this.m_tpClass;
			}
		}

		// Token: 0x1700998D RID: 39309
		// (get) Token: 0x0601DDBB RID: 122299 RVA: 0x00A4FBC3 File Offset: 0x00A4DDC3
		internal string TypeFullName
		{
			get
			{
				return this.m_typeFullName;
			}
		}

		// Token: 0x0601DDBC RID: 122300 RVA: 0x00A4FBCC File Offset: 0x00A4DDCC
		private void EnsureValidatedTpFields()
		{
			if (!this.m_validatedTpField)
			{
				Type type;
				if (WebPartTypeInfo.TryGetWellKnownTypeId(this.m_webPartTypeId, out type))
				{
					if (type.Equals(typeof(SPUserCodeWebPart)))
					{
						throw SPUtility.GetStandardArgumentException("webPartTypeId");
					}
					this.m_tpAssembly = null;
					this.m_tpClass = null;
				}
				else
				{
					this.m_tpAssembly = this.m_assemblyFullName;
					this.m_tpClass = this.m_typeFullName;
				}
				this.m_validatedTpField = true;
			}
		}

		// Token: 0x0601DDBD RID: 122301 RVA: 0x00A4FC3C File Offset: 0x00A4DE3C
		internal static bool TryGetWellKnownTypeId(Guid webPartTypeId, out Type type)
		{
			type = null;
			Dictionary<Guid, Type> wellKnownTypeIdDictionary = WebPartTypeInfo.GetWellKnownTypeIdDictionary();
			return wellKnownTypeIdDictionary.TryGetValue(webPartTypeId, out type);
		}

		// Token: 0x0601DDBE RID: 122302 RVA: 0x00A4FC5C File Offset: 0x00A4DE5C
		private static Dictionary<Guid, Type> GetWellKnownTypeIdDictionary()
		{
			if (WebPartTypeInfo.s_wellKnownWebPartTypeIds == null)
			{
				Dictionary<Guid, Type> dictionary = new Dictionary<Guid, Type>(25);
				using (MD5HashProvider md5HashProvider = new MD5HashProvider())
				{
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(ImageWebPart), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(DataFormWebPart), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(DataViewWebPart), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(ListFormWebPart), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(ListViewWebPart), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(XsltListFormWebPart), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(XsltListViewWebPart), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(BlogAdminWebPart), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(BlogMonthQuickLaunch), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(ContentEditorWebPart), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(TitleBarWebPart), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(SilverlightWebPart), false);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(ErrorWebPart), true);
					WebPartTypeInfo.AddWellKnownWebPartEntry(md5HashProvider, dictionary, typeof(SPUserCodeWebPart), false);
				}
				WebPartTypeInfo.s_wellKnownWebPartTypeIds = dictionary;
			}
			return WebPartTypeInfo.s_wellKnownWebPartTypeIds;
		}

		// Token: 0x0601DDBF RID: 122303 RVA: 0x00A4FDA4 File Offset: 0x00A4DFA4
		private static void AddWellKnownWebPartEntry(MD5HashProvider md5Provider, Dictionary<Guid, Type> wellKnownWebPartTypedIds, Type type, bool addPreviousVersions = false)
		{
			Guid guid = SafeControls.GetTypeIdUnsafe(md5Provider, type.FullName, type.Assembly.FullName);
			wellKnownWebPartTypedIds.Add(guid, type);
			if (addPreviousVersions)
			{
				int num = 16;
				int num2 = 11;
				AssemblyName assemblyName = new AssemblyName(type.Assembly.FullName);
				if (num > num2)
				{
					for (int i = num - 1; i >= num2; i--)
					{
						ULS.SendTraceTag(2762764U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Adding typeId for Previous Version {0} for WebPart {1}", new object[] { i, type.FullName });
						assemblyName.Version = new Version(i, 0, 0, 0);
						guid = SafeControls.GetTypeIdUnsafe(md5Provider, type.FullName, assemblyName.ToString());
						wellKnownWebPartTypedIds.Add(guid, type);
					}
				}
			}
		}

		// Token: 0x04018FF7 RID: 102391
		private Guid m_webPartTypeId;

		// Token: 0x04018FF8 RID: 102392
		private string m_assemblyFullName;

		// Token: 0x04018FF9 RID: 102393
		private string m_typeFullName;

		// Token: 0x04018FFA RID: 102394
		private Guid m_solutionId;

		// Token: 0x04018FFB RID: 102395
		private Guid? m_solutionWebId;

		// Token: 0x04018FFC RID: 102396
		private bool m_validatedTpField;

		// Token: 0x04018FFD RID: 102397
		private string m_tpAssembly;

		// Token: 0x04018FFE RID: 102398
		private string m_tpClass;

		// Token: 0x04018FFF RID: 102399
		private static Dictionary<Guid, Type> s_wellKnownWebPartTypeIds;
	}
}
