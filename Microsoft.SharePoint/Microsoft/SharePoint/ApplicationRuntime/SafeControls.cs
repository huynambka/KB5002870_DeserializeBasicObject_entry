using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FAE RID: 4014
	internal sealed class SafeControls
	{
		// Token: 0x0600A332 RID: 41778 RVA: 0x0041E8C8 File Offset: 0x0041CAC8
		internal static Guid GetTypeId(Type type, string assemblyName)
		{
			Guid typeId;
			using (MD5HashProvider md5HashProvider = new MD5HashProvider())
			{
				typeId = SafeControls.GetTypeId(md5HashProvider, type, assemblyName);
			}
			return typeId;
		}

		// Token: 0x0600A333 RID: 41779 RVA: 0x0041E904 File Offset: 0x0041CB04
		internal static Guid GetTypeId(MD5HashProvider md5Provider, Type type, string assemblyName)
		{
			if (type.Equals(typeof(SPUserCodeWebPart)))
			{
				throw SPUtility.GetStandardArgumentException("type");
			}
			return SafeControls.GetTypeIdUnsafe(md5Provider, type.FullName, assemblyName);
		}

		// Token: 0x0600A334 RID: 41780 RVA: 0x0041E930 File Offset: 0x0041CB30
		internal static Guid GetTypeIdUnsafe(MD5HashProvider md5Provider, string typeFullName, string assemblyName)
		{
			UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
			byte[] bytes = unicodeEncoding.GetBytes(assemblyName + "|" + typeFullName);
			byte[] hash = md5Provider.GetHash(bytes);
			Guid guid = new Guid(hash);
			return guid;
		}

		// Token: 0x0600A335 RID: 41781 RVA: 0x0041E967 File Offset: 0x0041CB67
		private void RethrowExceptionIfNeeded()
		{
			if (this._configException != null)
			{
				throw this._configException;
			}
		}

		// Token: 0x170031B9 RID: 12729
		// (get) Token: 0x0600A336 RID: 41782 RVA: 0x0041E978 File Offset: 0x0041CB78
		internal bool InitializationSucceeded
		{
			get
			{
				return null == this._configException;
			}
		}

		// Token: 0x0600A337 RID: 41783 RVA: 0x0041E984 File Offset: 0x0041CB84
		internal SafeControls(SPWebApplication app, SPUrlZone zone)
		{
			try
			{
				this._safeControlsList = new SafeControlsList(app, zone);
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				while (ex2 != null && !(ex2 is WebPartPageUserException))
				{
					ex2 = ex2.InnerException;
				}
				if (ex2 == null)
				{
					ex2 = ex;
				}
				string @string = SPResource.GetString("SafeModeCriticalEventHeader", new object[] { ex2.ToString() });
				ULSEvent.eventULS6610.Send(@string);
				this._configException = new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize", new object[0]));
			}
		}

		// Token: 0x0600A338 RID: 41784 RVA: 0x0041EA18 File Offset: 0x0041CC18
		internal Type GetTypeFromGuid(bool isAppWeb, Guid guid, Guid solutionId, Guid? solutionWebId, string assemblyFullName, string typeFullName, bool throwIfNotSafe)
		{
			this.RethrowExceptionIfNeeded();
			GuidMapToTypeEntry guidMapToTypeEntry = null;
			if (!Guid.Empty.Equals(solutionId) && solutionWebId == null)
			{
				string text;
				if (this.IsSafeControl(isAppWeb, typeof(SPUserCodeWebPart), out text))
				{
					return typeof(SPUserCodeWebPart);
				}
				throw new SafeControls.UnsafeControlException(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(text));
			}
			else
			{
				if (!this._safeControlsList.GuidToSafeControlTable.TryGetValue(guid, out guidMapToTypeEntry))
				{
					guidMapToTypeEntry = null;
				}
				bool flag = false;
				Type type = null;
				if (guidMapToTypeEntry != null)
				{
					type = guidMapToTypeEntry.Type;
					if (isAppWeb && !guidMapToTypeEntry.SafeForAppWeb)
					{
						type = null;
						flag = true;
					}
				}
				if (null != type || !throwIfNotSafe)
				{
					return type;
				}
				string text2 = null;
				if (guidMapToTypeEntry == null && !this._safeControlsList.GuidToUnsafeControlTable.TryGetValue(guid, out guidMapToTypeEntry))
				{
					guidMapToTypeEntry = null;
				}
				if (guidMapToTypeEntry != null)
				{
					text2 = this.ControlCustomUnsafeErrorMessage(guidMapToTypeEntry.Type);
				}
				if (text2 == null)
				{
					if (string.IsNullOrEmpty(typeFullName))
					{
						Type type2;
						if (guidMapToTypeEntry != null)
						{
							type2 = guidMapToTypeEntry.Type;
						}
						else if (!WebPartTypeInfo.TryGetWellKnownTypeId(guid, out type2))
						{
							type2 = null;
						}
						if (null != type2)
						{
							typeFullName = type2.FullName;
							assemblyFullName = type2.Assembly.FullName;
						}
					}
					if (string.IsNullOrEmpty(typeFullName))
					{
						if (flag)
						{
							text2 = SPResource.GetString("UnsafeControlInAppWebReasonGeneric", new object[0]);
						}
						else
						{
							text2 = SPResource.GetString("UnsafeControlReasonGeneric", new object[0]);
						}
					}
					else
					{
						string text3 = typeFullName + ", " + assemblyFullName;
						if (flag)
						{
							text2 = SPResource.GetString("UnsafeControlInAppWebReasonGenericWithTypeInformation", new object[] { text3 });
						}
						else
						{
							text2 = SPResource.GetString("UnsafeControlReasonGenericWithTypeInformation", new object[] { text3 });
						}
					}
				}
				string text4 = SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(text2);
				ULS.SendTraceTag(2421344U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "UnsafeControlException: {0}", new object[] { text4 });
				throw new SafeControls.UnsafeControlException(text4);
			}
		}

		// Token: 0x0600A339 RID: 41785 RVA: 0x0041EBE6 File Offset: 0x0041CDE6
		internal bool IsSafeControl(bool isAppWeb, Type type, out string unsafeErrorMessage)
		{
			return this.IsSafeControl(isAppWeb, type, false, false, out unsafeErrorMessage);
		}

		// Token: 0x0600A33A RID: 41786 RVA: 0x0041EBF4 File Offset: 0x0041CDF4
		internal bool IsSafeControl(bool isAppWeb, Type type, bool blockPropertyTraversal, bool containsTraversalChars, out string unsafeErrorMessage)
		{
			bool flag = false;
			bool flag2 = false;
			unsafeErrorMessage = null;
			this.RethrowExceptionIfNeeded();
			SafeTypeData safeTypeData = this.FindTypeEntryInfo(type);
			if (safeTypeData != null)
			{
				flag = safeTypeData.IsSafe;
				if (isAppWeb && !safeTypeData.SafeForAppWeb)
				{
					flag = false;
					flag2 = true;
				}
			}
			if (!flag)
			{
				unsafeErrorMessage = this.ControlCustomUnsafeErrorMessage(type);
				if (unsafeErrorMessage == null)
				{
					if (flag2)
					{
						unsafeErrorMessage = SPResource.GetString("UnsafeControlInAppWebReasonGenericWithTypeInformation", new object[] { type.AssemblyQualifiedName });
					}
					else
					{
						unsafeErrorMessage = SPResource.GetString("UnsafeControlReasonGenericWithTypeInformation", new object[] { type.AssemblyQualifiedName });
					}
				}
			}
			else if (blockPropertyTraversal && containsTraversalChars)
			{
				flag = safeTypeData.AllowPropertiesTraversal;
				if (!flag)
				{
					unsafeErrorMessage = this.ControlCustomUnsafeErrorMessage(type);
					if (unsafeErrorMessage == null)
					{
						unsafeErrorMessage = SPResource.GetString("UnsafeControlHasPropertiesTraversalWithTypeInformation", new object[] { type.AssemblyQualifiedName });
					}
				}
			}
			return flag;
		}

		// Token: 0x0600A33B RID: 41787 RVA: 0x0041ECD0 File Offset: 0x0041CED0
		internal SafeAssemblyInfo GetSafeAssemblyInfo(string assemblyFullName)
		{
			SafeAssemblyInfo safeAssemblyInfo = null;
			if (this._safeControlsList != null && this._safeControlsList.SafeAssemblyInfoDictionary != null)
			{
				this._safeControlsList.SafeAssemblyInfoDictionary.TryGetValue(assemblyFullName, out safeAssemblyInfo);
			}
			return safeAssemblyInfo;
		}

		// Token: 0x0600A33C RID: 41788 RVA: 0x0041ED0C File Offset: 0x0041CF0C
		internal SafeTypeData GetTypeSafeData(SafeAssemblyInfo safeAssemblyInfo, string typeFullName)
		{
			SafeTypeData safeTypeData = null;
			string text = string.Empty;
			int num = typeFullName.LastIndexOf('.');
			if (num >= 0)
			{
				text = typeFullName.Substring(0, num);
			}
			if (safeAssemblyInfo != null)
			{
				safeTypeData = safeAssemblyInfo.FindTypeEntryInfo(typeFullName, text);
			}
			return safeTypeData;
		}

		// Token: 0x0600A33D RID: 41789 RVA: 0x0041ED44 File Offset: 0x0041CF44
		internal bool IsSafeControl(bool isAppWeb, string virtualPath)
		{
			this.RethrowExceptionIfNeeded();
			bool flag = false;
			if (this._safeControlsList != null && this._safeControlsList.SafeUserControlListRootNode != null)
			{
				flag = this._safeControlsList.SafeUserControlListRootNode.IsSafeControl(isAppWeb, virtualPath);
			}
			return flag;
		}

		// Token: 0x0600A33E RID: 41790 RVA: 0x0041ED84 File Offset: 0x0041CF84
		internal bool AllowRemoteDesigner(string virtualPath)
		{
			this.RethrowExceptionIfNeeded();
			bool flag = false;
			if (this._safeControlsList != null && this._safeControlsList.SafeUserControlListRootNode != null)
			{
				flag = this._safeControlsList.SafeUserControlListRootNode.AllowRemoteDesigner(virtualPath);
			}
			return flag;
		}

		// Token: 0x0600A33F RID: 41791 RVA: 0x0041EDC4 File Offset: 0x0041CFC4
		internal bool SafeAgainstScript(Type type, out string unsafeErrorMessage)
		{
			unsafeErrorMessage = null;
			this.RethrowExceptionIfNeeded();
			bool flag = false;
			SafeTypeData safeTypeData = this.FindTypeEntryInfo(type);
			if (safeTypeData != null)
			{
				flag = safeTypeData.SafeAgainstScript;
			}
			if (!flag)
			{
				unsafeErrorMessage = SPResource.GetString("UnsafeControlReasonRequiresACP", new object[0]);
			}
			return flag;
		}

		// Token: 0x170031BA RID: 12730
		// (get) Token: 0x0600A340 RID: 41792 RVA: 0x0041EE04 File Offset: 0x0041D004
		internal Dictionary<Guid, GuidMapToTypeEntry> GuidToSafeControlTable
		{
			get
			{
				this.RethrowExceptionIfNeeded();
				return this._safeControlsList.GuidToSafeControlTable;
			}
		}

		// Token: 0x170031BB RID: 12731
		// (get) Token: 0x0600A341 RID: 41793 RVA: 0x0041EE17 File Offset: 0x0041D017
		internal string SafeControlsHash
		{
			get
			{
				this.RethrowExceptionIfNeeded();
				return this._safeControlsList.SafeControlsHash;
			}
		}

		// Token: 0x0600A342 RID: 41794 RVA: 0x0041EE2C File Offset: 0x0041D02C
		internal bool ControlAllowRemoteDesigner(Type type)
		{
			this.RethrowExceptionIfNeeded();
			bool flag = false;
			SafeTypeData safeTypeData = this.FindTypeEntryInfo(type);
			if (safeTypeData != null)
			{
				flag = safeTypeData.AllowRemoteDesigner;
			}
			return flag;
		}

		// Token: 0x0600A343 RID: 41795 RVA: 0x0041EE54 File Offset: 0x0041D054
		internal bool ControlSafeAgainstScript(Type type)
		{
			this.RethrowExceptionIfNeeded();
			bool flag = true;
			SafeTypeData safeTypeData = this.FindTypeEntryInfo(type);
			if (safeTypeData != null)
			{
				flag = safeTypeData.SafeAgainstScript;
			}
			return flag;
		}

		// Token: 0x0600A344 RID: 41796 RVA: 0x0041EE7C File Offset: 0x0041D07C
		internal string GetCustomControlList()
		{
			this.RethrowExceptionIfNeeded();
			if (this._customControlListXml == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (this._customControlListXml == null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
						XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
						xmlTextWriter.WriteStartElement("ControlsList");
						try
						{
							new Dictionary<Type, string>();
							DataTable dataTable = new DataTable();
							dataTable.Locale = CultureInfo.InvariantCulture;
							dataTable.Columns.Add(new DataColumn("FullName", typeof(string)));
							dataTable.Columns.Add(new DataColumn("Name", typeof(string)));
							dataTable.Columns.Add(new DataColumn("AssemblyName", typeof(string)));
							dataTable.Columns.Add(new DataColumn("Namespace", typeof(string)));
							dataTable.Columns.Add(new DataColumn("TagPrefix", typeof(string)));
							dataTable.Columns.Add(new DataColumn("Template", typeof(string)));
							if (this._safeControlsList != null && this._safeControlsList.SafeAssemblyInfoDictionary != null)
							{
								foreach (SafeAssemblyInfo safeAssemblyInfo in this._safeControlsList.SafeAssemblyInfoDictionary.Values)
								{
									safeAssemblyInfo.InitializeCustomControlList(dataTable);
								}
							}
							bool flag = false;
							DataRow[] array = dataTable.Select(null, "Namespace ASC");
							string text = null;
							string text2 = null;
							foreach (DataRow dataRow in array)
							{
								string text3 = (string)dataRow["AssemblyName"];
								string text4 = (string)dataRow["Namespace"];
								string text5 = (string)dataRow["FullName"];
								string text6 = (string)dataRow["Name"];
								string text7 = (string)dataRow["TagPrefix"];
								string text8 = (string)dataRow["Template"];
								if (text != null && text2 != null && (text4 != text || text2 != text3))
								{
									xmlTextWriter.WriteEndElement();
								}
								if (text4 != text || text2 != text3)
								{
									flag = true;
									xmlTextWriter.WriteStartElement("Assembly");
									xmlTextWriter.WriteAttributeString("Name", text3);
									xmlTextWriter.WriteAttributeString("Namespace", text4);
									if (!string.IsNullOrEmpty(text7))
									{
										xmlTextWriter.WriteAttributeString("TagPrefix", text7);
									}
								}
								xmlTextWriter.WriteStartElement("Control");
								xmlTextWriter.WriteAttributeString("Name", text6);
								xmlTextWriter.WriteAttributeString("Title", text6);
								xmlTextWriter.WriteAttributeString("Description", text5);
								xmlTextWriter.WriteAttributeString("Template", text8);
								xmlTextWriter.WriteEndElement();
								text = text4;
								text2 = text3;
							}
							if (flag)
							{
								xmlTextWriter.WriteEndElement();
							}
						}
						catch (Exception ex)
						{
							Exception ex2;
							xmlTextWriter.WriteComment(SPUtility.GetErrorMessageFromException(ex, true, out ex2));
						}
						xmlTextWriter.WriteEndElement();
						this._customControlListXml = stringBuilder.ToString();
					}
				}
			}
			return this._customControlListXml;
		}

		// Token: 0x0600A345 RID: 41797 RVA: 0x0041F200 File Offset: 0x0041D400
		internal string GetSafeAssemblyInfo()
		{
			this.RethrowExceptionIfNeeded();
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.WriteStartElement("SafeAssemblyInfo");
			try
			{
				if (this._safeControlsList != null && this._safeControlsList.SafeAssemblyInfoDictionary != null)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					foreach (SafeAssemblyInfo safeAssemblyInfo in this._safeControlsList.SafeAssemblyInfoDictionary.Values)
					{
						if (null != safeAssemblyInfo.Assembly && safeAssemblyInfo.AssemblyHasSafeControl)
						{
							AssemblyName assemblyName = new AssemblyName(safeAssemblyInfo.Assembly.FullName);
							if (!dictionary.ContainsKey(assemblyName.FullName))
							{
								dictionary[assemblyName.FullName] = null;
								xmlTextWriter.WriteStartElement("Assembly");
								xmlTextWriter.WriteAttributeString("Name", assemblyName.Name);
								xmlTextWriter.WriteAttributeString("FullName", assemblyName.FullName);
								xmlTextWriter.WriteEndElement();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Exception ex2;
				xmlTextWriter.WriteComment(SPUtility.GetErrorMessageFromException(ex, true, out ex2));
			}
			xmlTextWriter.WriteEndElement();
			return stringBuilder.ToString();
		}

		// Token: 0x0600A346 RID: 41798 RVA: 0x0041F354 File Offset: 0x0041D554
		private SafeTypeData FindTypeEntryInfo(Type type)
		{
			SafeTypeData safeTypeData = null;
			SafeAssemblyInfo safeAssemblyInfo;
			if (this._safeControlsList != null && this._safeControlsList.SafeAssemblyInfoDictionary != null && this._safeControlsList.SafeAssemblyInfoDictionary.TryGetValue(type.Assembly.FullName, out safeAssemblyInfo))
			{
				safeTypeData = safeAssemblyInfo.FindTypeEntryInfo(type);
			}
			return safeTypeData;
		}

		// Token: 0x0600A347 RID: 41799 RVA: 0x0041F3A0 File Offset: 0x0041D5A0
		private string ControlCustomUnsafeErrorMessage(Type type)
		{
			this.RethrowExceptionIfNeeded();
			string text = null;
			SafeTypeData safeTypeData = this.FindTypeEntryInfo(type);
			if (safeTypeData != null && safeTypeData.UnsafeErrorMessage != null)
			{
				text = safeTypeData.UnsafeErrorMessage;
			}
			return text;
		}

		// Token: 0x0600A348 RID: 41800 RVA: 0x0041F3D0 File Offset: 0x0041D5D0
		internal Type GetTypeFromSafeAssembly(string typeName)
		{
			Type type = null;
			this.RethrowExceptionIfNeeded();
			if (this._safeControlsList != null && this._safeControlsList.SafeAssemblyInfoDictionary != null)
			{
				foreach (SafeAssemblyInfo safeAssemblyInfo in this._safeControlsList.SafeAssemblyInfoDictionary.Values)
				{
					if (null != safeAssemblyInfo.Assembly)
					{
						type = safeAssemblyInfo.Assembly.GetType(typeName, false, true);
						if (null != type)
						{
							break;
						}
					}
				}
			}
			return type;
		}

		// Token: 0x04005DB9 RID: 23993
		private WebPartPageUserException _configException;

		// Token: 0x04005DBA RID: 23994
		private SafeControlsList _safeControlsList;

		// Token: 0x04005DBB RID: 23995
		private string _customControlListXml;

		// Token: 0x02000FB0 RID: 4016
		internal class UnsafeControlException : WebPartPageUserException
		{
			// Token: 0x0600A34D RID: 41805 RVA: 0x0041F491 File Offset: 0x0041D691
			public UnsafeControlException()
				: base(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(SPResource.GetString("UnsafeControlReasonGeneric", new object[0])))
			{
			}

			// Token: 0x0600A34E RID: 41806 RVA: 0x0041F4AE File Offset: 0x0041D6AE
			public UnsafeControlException(string s)
				: base(s)
			{
			}

			// Token: 0x0600A34F RID: 41807 RVA: 0x0041F4B7 File Offset: 0x0041D6B7
			protected UnsafeControlException(SerializationInfo info, StreamingContext context)
				: base(info, context)
			{
			}

			// Token: 0x0600A350 RID: 41808 RVA: 0x0041F4C4 File Offset: 0x0041D6C4
			internal static string MakeGenericUnsafeExceptionMessage(string unsafeErrorMessage)
			{
				return SPResource.GetString("UnsafeControl", new object[] { unsafeErrorMessage });
			}
		}

		// Token: 0x02000FB1 RID: 4017
		internal class SafeControl
		{
			// Token: 0x0600A351 RID: 41809 RVA: 0x0041F4E8 File Offset: 0x0041D6E8
			internal static Control CreateControl(SPWeb web, Uri pageUri, Type type)
			{
				string text = null;
				if (web == null || web.SafeControls == null || !web.SafeControls.IsSafeControl(web.IsAppWeb, type, out text))
				{
					if (text == null)
					{
						text = SPResource.GetString("UnsafeControlReasonGeneric", new object[0]);
					}
					string text2 = SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(text);
					ULS.SendTraceTag(2421343U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "CreateControl called for unsafe control: {0}", new object[] { text2 });
					throw new SafeControls.UnsafeControlException(text2);
				}
				Control control = (Control)Activator.CreateInstance(type);
				if (control is SPControl)
				{
					((SPControl)control).PageUri = pageUri;
				}
				return control;
			}

			// Token: 0x0600A352 RID: 41810 RVA: 0x0041F580 File Offset: 0x0041D780
			internal static bool ApplyAttribute(Control control, string name, string val)
			{
				Type type = control.GetType();
				FieldInfo fieldInfo = null;
				object[] array = new object[1];
				PropertyInfo property = type.GetProperty(name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
				Type type2;
				if (property == null)
				{
					fieldInfo = type.GetField(name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
					if (fieldInfo == null || fieldInfo.IsInitOnly)
					{
						return false;
					}
					type2 = fieldInfo.FieldType;
				}
				else
				{
					type2 = property.PropertyType;
					if (!property.CanWrite)
					{
						return false;
					}
				}
				if (type2 == typeof(string))
				{
					array[0] = val;
				}
				else if (type2.IsEnum)
				{
					array[0] = Enum.Parse(type2, val, true);
				}
				else if (SafeControls.SafeControl.IsTypeConvertible(type2))
				{
					array[0] = Convert.ChangeType(val, type2);
				}
				else
				{
					array[0] = val;
					array[0] = Activator.CreateInstance(type2, array);
				}
				if (property == null)
				{
					fieldInfo.SetValue(control, array[0]);
				}
				else
				{
					property.SetValue(control, array[0], null);
				}
				return true;
			}

			// Token: 0x0600A353 RID: 41811 RVA: 0x0041F664 File Offset: 0x0041D864
			internal static void ApplyAttributes(Control control, IDictionary attributes)
			{
				foreach (object obj in attributes)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = (string)dictionaryEntry.Key;
					string text2 = (string)dictionaryEntry.Value;
					try
					{
						if (!SafeControls.SafeControl.ApplyAttribute(control, text, text2))
						{
							IAttributeAccessor attributeAccessor = control as IAttributeAccessor;
							if (attributeAccessor != null)
							{
								attributeAccessor.SetAttribute(text, text2);
							}
						}
					}
					catch (Exception)
					{
						throw new WebPartPageUserException(SPResource.GetString("InvalidAttribute", new object[]
						{
							text,
							control.GetType().FullName
						}));
					}
				}
			}

			// Token: 0x0600A354 RID: 41812 RVA: 0x0041F738 File Offset: 0x0041D938
			private static bool IsTypeConvertible(Type type)
			{
				bool flag = true;
				switch (Type.GetTypeCode(type))
				{
				case TypeCode.Empty:
				case TypeCode.Object:
				case TypeCode.DBNull:
					flag = false;
					break;
				}
				return flag;
			}
		}
	}
}
