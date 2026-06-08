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

namespace Microsoft.SharePoint.ApplicationRuntime;

internal sealed class SafeControls
{
	internal class UnsafeControlException : WebPartPageUserException
	{
		public UnsafeControlException()
			: base(MakeGenericUnsafeExceptionMessage(SPResource.GetString("UnsafeControlReasonGeneric")))
		{
		}

		public UnsafeControlException(string s)
			: base(s)
		{
		}

		protected UnsafeControlException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		internal static string MakeGenericUnsafeExceptionMessage(string unsafeErrorMessage)
		{
			return SPResource.GetString("UnsafeControl", unsafeErrorMessage);
		}
	}

	internal class SafeControl
	{
		internal static Control CreateControl(SPWeb web, Uri pageUri, Type type)
		{
			Control control = null;
			string unsafeErrorMessage = null;
			if (web == null || web.SafeControls == null || !web.SafeControls.IsSafeControl(web.IsAppWeb, type, out unsafeErrorMessage))
			{
				if (unsafeErrorMessage == null)
				{
					unsafeErrorMessage = SPResource.GetString("UnsafeControlReasonGeneric");
				}
				string text = UnsafeControlException.MakeGenericUnsafeExceptionMessage(unsafeErrorMessage);
				ULS.SendTraceTag(2421343u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "CreateControl called for unsafe control: {0}", text);
				throw new UnsafeControlException(text);
			}
			control = (Control)Activator.CreateInstance(type);
			if (control is SPControl)
			{
				((SPControl)control).PageUri = pageUri;
			}
			return control;
		}

		internal static bool ApplyAttribute(Control control, string name, string val)
		{
			Type type = control.GetType();
			PropertyInfo propertyInfo = null;
			FieldInfo fieldInfo = null;
			object[] array = new object[1];
			propertyInfo = type.GetProperty(name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
			Type type2;
			if (propertyInfo == null)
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
				type2 = propertyInfo.PropertyType;
				if (!propertyInfo.CanWrite)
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
				array[0] = Enum.Parse(type2, val, ignoreCase: true);
			}
			else if (IsTypeConvertible(type2))
			{
				array[0] = Convert.ChangeType(val, type2);
			}
			else
			{
				array[0] = val;
				array[0] = Activator.CreateInstance(type2, array);
			}
			if (propertyInfo == null)
			{
				fieldInfo.SetValue(control, array[0]);
			}
			else
			{
				propertyInfo.SetValue(control, array[0], null);
			}
			return true;
		}

		internal static void ApplyAttributes(Control control, IDictionary attributes)
		{
			foreach (DictionaryEntry attribute in attributes)
			{
				string text = (string)attribute.Key;
				string text2 = (string)attribute.Value;
				bool flag = false;
				try
				{
					if (!ApplyAttribute(control, text, text2) && control is IAttributeAccessor attributeAccessor)
					{
						attributeAccessor.SetAttribute(text, text2);
					}
				}
				catch (Exception)
				{
					throw new WebPartPageUserException(SPResource.GetString("InvalidAttribute", text, control.GetType().FullName));
				}
			}
		}

		private static bool IsTypeConvertible(Type type)
		{
			bool result = true;
			switch (Type.GetTypeCode(type))
			{
			case TypeCode.Empty:
			case TypeCode.Object:
			case TypeCode.DBNull:
				result = false;
				break;
			}
			return result;
		}
	}

	private WebPartPageUserException _configException;

	private SafeControlsList _safeControlsList;

	private string _customControlListXml;

	internal bool InitializationSucceeded => null == _configException;

	internal Dictionary<Guid, GuidMapToTypeEntry> GuidToSafeControlTable
	{
		get
		{
			RethrowExceptionIfNeeded();
			return _safeControlsList.GuidToSafeControlTable;
		}
	}

	internal string SafeControlsHash
	{
		get
		{
			RethrowExceptionIfNeeded();
			return _safeControlsList.SafeControlsHash;
		}
	}

	internal static Guid GetTypeId(Type type, string assemblyName)
	{
		using MD5HashProvider md5Provider = new MD5HashProvider();
		return GetTypeId(md5Provider, type, assemblyName);
	}

	internal static Guid GetTypeId(MD5HashProvider md5Provider, Type type, string assemblyName)
	{
		if (type.Equals(typeof(SPUserCodeWebPart)))
		{
			throw SPUtility.GetStandardArgumentException("type");
		}
		return GetTypeIdUnsafe(md5Provider, type.FullName, assemblyName);
	}

	internal static Guid GetTypeIdUnsafe(MD5HashProvider md5Provider, string typeFullName, string assemblyName)
	{
		UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
		byte[] bytes = unicodeEncoding.GetBytes(assemblyName + "|" + typeFullName);
		byte[] hash = md5Provider.GetHash(bytes);
		return new Guid(hash);
	}

	private void RethrowExceptionIfNeeded()
	{
		if (_configException != null)
		{
			throw _configException;
		}
	}

	internal SafeControls(SPWebApplication app, SPUrlZone zone)
	{
		try
		{
			_safeControlsList = new SafeControlsList(app, zone);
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
			string @string = SPResource.GetString("SafeModeCriticalEventHeader", ex2.ToString());
			ULSEvent.eventULS6610.Send(@string);
			_configException = new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize"));
		}
	}

	internal Type GetTypeFromGuid(bool isAppWeb, Guid guid, Guid solutionId, Guid? solutionWebId, string assemblyFullName, string typeFullName, bool throwIfNotSafe)
	{
		RethrowExceptionIfNeeded();
		GuidMapToTypeEntry value = null;
		if (!Guid.Empty.Equals(solutionId) && !solutionWebId.HasValue)
		{
			if (IsSafeControl(isAppWeb, typeof(SPUserCodeWebPart), out var unsafeErrorMessage))
			{
				return typeof(SPUserCodeWebPart);
			}
			throw new UnsafeControlException(UnsafeControlException.MakeGenericUnsafeExceptionMessage(unsafeErrorMessage));
		}
		if (!_safeControlsList.GuidToSafeControlTable.TryGetValue(guid, out value))
		{
			value = null;
		}
		bool flag = false;
		Type type = null;
		if (value != null)
		{
			type = value.Type;
			if (isAppWeb && !value.SafeForAppWeb)
			{
				type = null;
				flag = true;
			}
		}
		if (null != type || !throwIfNotSafe)
		{
			return type;
		}
		string text = null;
		if (value == null && !_safeControlsList.GuidToUnsafeControlTable.TryGetValue(guid, out value))
		{
			value = null;
		}
		if (value != null)
		{
			text = ControlCustomUnsafeErrorMessage(value.Type);
		}
		if (text == null)
		{
			if (string.IsNullOrEmpty(typeFullName))
			{
				Type type2;
				if (value != null)
				{
					type2 = value.Type;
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
				text = ((!flag) ? SPResource.GetString("UnsafeControlReasonGeneric") : SPResource.GetString("UnsafeControlInAppWebReasonGeneric"));
			}
			else
			{
				string text2 = typeFullName + ", " + assemblyFullName;
				text = ((!flag) ? SPResource.GetString("UnsafeControlReasonGenericWithTypeInformation", text2) : SPResource.GetString("UnsafeControlInAppWebReasonGenericWithTypeInformation", text2));
			}
		}
		string text3 = UnsafeControlException.MakeGenericUnsafeExceptionMessage(text);
		ULS.SendTraceTag(2421344u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "UnsafeControlException: {0}", text3);
		throw new UnsafeControlException(text3);
	}

	internal bool IsSafeControl(bool isAppWeb, Type type, out string unsafeErrorMessage)
	{
		return IsSafeControl(isAppWeb, type, blockPropertyTraversal: false, containsTraversalChars: false, out unsafeErrorMessage);
	}

	internal bool IsSafeControl(bool isAppWeb, Type type, bool blockPropertyTraversal, bool containsTraversalChars, out string unsafeErrorMessage)
	{
		bool flag = false;
		bool flag2 = false;
		unsafeErrorMessage = null;
		RethrowExceptionIfNeeded();
		SafeTypeData safeTypeData = FindTypeEntryInfo(type);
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
			unsafeErrorMessage = ControlCustomUnsafeErrorMessage(type);
			if (unsafeErrorMessage == null)
			{
				if (flag2)
				{
					unsafeErrorMessage = SPResource.GetString("UnsafeControlInAppWebReasonGenericWithTypeInformation", type.AssemblyQualifiedName);
				}
				else
				{
					unsafeErrorMessage = SPResource.GetString("UnsafeControlReasonGenericWithTypeInformation", type.AssemblyQualifiedName);
				}
			}
		}
		else if (blockPropertyTraversal && containsTraversalChars)
		{
			flag = safeTypeData.AllowPropertiesTraversal;
			if (!flag)
			{
				unsafeErrorMessage = ControlCustomUnsafeErrorMessage(type);
				if (unsafeErrorMessage == null)
				{
					unsafeErrorMessage = SPResource.GetString("UnsafeControlHasPropertiesTraversalWithTypeInformation", type.AssemblyQualifiedName);
				}
			}
		}
		return flag;
	}

	internal SafeAssemblyInfo GetSafeAssemblyInfo(string assemblyFullName)
	{
		SafeAssemblyInfo value = null;
		if (_safeControlsList != null && _safeControlsList.SafeAssemblyInfoDictionary != null)
		{
			_safeControlsList.SafeAssemblyInfoDictionary.TryGetValue(assemblyFullName, out value);
		}
		return value;
	}

	internal SafeTypeData GetTypeSafeData(SafeAssemblyInfo safeAssemblyInfo, string typeFullName)
	{
		SafeTypeData result = null;
		string typeNamespace = string.Empty;
		int num = typeFullName.LastIndexOf('.');
		if (num >= 0)
		{
			typeNamespace = typeFullName.Substring(0, num);
		}
		if (safeAssemblyInfo != null)
		{
			result = safeAssemblyInfo.FindTypeEntryInfo(typeFullName, typeNamespace);
		}
		return result;
	}

	internal bool IsSafeControl(bool isAppWeb, string virtualPath)
	{
		RethrowExceptionIfNeeded();
		bool result = false;
		if (_safeControlsList != null && _safeControlsList.SafeUserControlListRootNode != null)
		{
			result = _safeControlsList.SafeUserControlListRootNode.IsSafeControl(isAppWeb, virtualPath);
		}
		return result;
	}

	internal bool AllowRemoteDesigner(string virtualPath)
	{
		RethrowExceptionIfNeeded();
		bool result = false;
		if (_safeControlsList != null && _safeControlsList.SafeUserControlListRootNode != null)
		{
			result = _safeControlsList.SafeUserControlListRootNode.AllowRemoteDesigner(virtualPath);
		}
		return result;
	}

	internal bool SafeAgainstScript(Type type, out string unsafeErrorMessage)
	{
		unsafeErrorMessage = null;
		RethrowExceptionIfNeeded();
		bool flag = false;
		SafeTypeData safeTypeData = FindTypeEntryInfo(type);
		if (safeTypeData != null)
		{
			flag = safeTypeData.SafeAgainstScript;
		}
		if (!flag)
		{
			unsafeErrorMessage = SPResource.GetString("UnsafeControlReasonRequiresACP");
		}
		return flag;
	}

	internal bool ControlAllowRemoteDesigner(Type type)
	{
		RethrowExceptionIfNeeded();
		bool result = false;
		SafeTypeData safeTypeData = FindTypeEntryInfo(type);
		if (safeTypeData != null)
		{
			result = safeTypeData.AllowRemoteDesigner;
		}
		return result;
	}

	internal bool ControlSafeAgainstScript(Type type)
	{
		RethrowExceptionIfNeeded();
		bool result = true;
		SafeTypeData safeTypeData = FindTypeEntryInfo(type);
		if (safeTypeData != null)
		{
			result = safeTypeData.SafeAgainstScript;
		}
		return result;
	}

	internal string GetCustomControlList()
	{
		RethrowExceptionIfNeeded();
		if (_customControlListXml == null)
		{
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				if (_customControlListXml == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					StringWriter w = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
					XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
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
						if (_safeControlsList != null && _safeControlsList.SafeAssemblyInfoDictionary != null)
						{
							foreach (SafeAssemblyInfo value5 in _safeControlsList.SafeAssemblyInfoDictionary.Values)
							{
								value5.InitializeCustomControlList(dataTable);
							}
						}
						bool flag = false;
						DataRow[] array = dataTable.Select(null, "Namespace ASC");
						string text = null;
						string text2 = null;
						DataRow[] array2 = array;
						foreach (DataRow dataRow in array2)
						{
							string text3 = (string)dataRow["AssemblyName"];
							string text4 = (string)dataRow["Namespace"];
							string value = (string)dataRow["FullName"];
							string value2 = (string)dataRow["Name"];
							string value3 = (string)dataRow["TagPrefix"];
							string value4 = (string)dataRow["Template"];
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
								if (!string.IsNullOrEmpty(value3))
								{
									xmlTextWriter.WriteAttributeString("TagPrefix", value3);
								}
							}
							xmlTextWriter.WriteStartElement("Control");
							xmlTextWriter.WriteAttributeString("Name", value2);
							xmlTextWriter.WriteAttributeString("Title", value2);
							xmlTextWriter.WriteAttributeString("Description", value);
							xmlTextWriter.WriteAttributeString("Template", value4);
							xmlTextWriter.WriteEndElement();
							text = text4;
							text2 = text3;
						}
						if (flag)
						{
							xmlTextWriter.WriteEndElement();
						}
					}
					catch (Exception e)
					{
						xmlTextWriter.WriteComment(SPUtility.GetErrorMessageFromException(e, renderForEdit: true, out var _));
					}
					xmlTextWriter.WriteEndElement();
					_customControlListXml = stringBuilder.ToString();
				}
			}
		}
		return _customControlListXml;
	}

	internal string GetSafeAssemblyInfo()
	{
		RethrowExceptionIfNeeded();
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter w = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
		xmlTextWriter.WriteStartElement("SafeAssemblyInfo");
		try
		{
			if (_safeControlsList != null && _safeControlsList.SafeAssemblyInfoDictionary != null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (SafeAssemblyInfo value in _safeControlsList.SafeAssemblyInfoDictionary.Values)
				{
					if (null != value.Assembly && value.AssemblyHasSafeControl)
					{
						AssemblyName assemblyName = new AssemblyName(value.Assembly.FullName);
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
		catch (Exception e)
		{
			xmlTextWriter.WriteComment(SPUtility.GetErrorMessageFromException(e, renderForEdit: true, out var _));
		}
		xmlTextWriter.WriteEndElement();
		return stringBuilder.ToString();
	}

	private SafeTypeData FindTypeEntryInfo(Type type)
	{
		SafeTypeData result = null;
		if (_safeControlsList != null && _safeControlsList.SafeAssemblyInfoDictionary != null && _safeControlsList.SafeAssemblyInfoDictionary.TryGetValue(type.Assembly.FullName, out var value))
		{
			result = value.FindTypeEntryInfo(type);
		}
		return result;
	}

	private string ControlCustomUnsafeErrorMessage(Type type)
	{
		RethrowExceptionIfNeeded();
		string result = null;
		SafeTypeData safeTypeData = FindTypeEntryInfo(type);
		if (safeTypeData != null && safeTypeData.UnsafeErrorMessage != null)
		{
			result = safeTypeData.UnsafeErrorMessage;
		}
		return result;
	}

	internal Type GetTypeFromSafeAssembly(string typeName)
	{
		Type type = null;
		RethrowExceptionIfNeeded();
		if (_safeControlsList != null && _safeControlsList.SafeAssemblyInfoDictionary != null)
		{
			foreach (SafeAssemblyInfo value in _safeControlsList.SafeAssemblyInfoDictionary.Values)
			{
				if (null != value.Assembly)
				{
					type = value.Assembly.GetType(typeName, throwOnError: false, ignoreCase: true);
					if (null != type)
					{
						break;
					}
				}
			}
		}
		return type;
	}
}
