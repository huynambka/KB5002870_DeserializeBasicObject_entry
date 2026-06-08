using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DownloadExternalData : LayoutsPageBase
{
	private const int InitialBufferLength = 32768;

	private const string EntityNamespace = "EntityNamespace";

	private const string EntityName = "EntityName";

	private const string LobSystemInstanceNamePropertyName = "LobSystemInstanceName";

	private const string StreamAccessorName = "StreamAccessorName";

	private const string ItemId = "ItemId";

	private const string EIR = "EIR";

	private const string FileNameField = "FileNameField";

	private const string FileName = "FileName";

	private const string MimeTypeField = "MimeTypeField";

	private const string MimeType = "MimeType";

	private const string InvisibleFrame = "InvisibleFrame";

	private const string IsXmlEncodedStreamName = "IsXmlEncodedStreamName";

	private bool wasPartialDataSentToClient;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected O, but got Unknown
		bool flag = true;
		bool flag2 = false;
		try
		{
			((LayoutsPageBase)this).OnLoad(e);
			if (SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "InvisibleFrame", bool.TrueString, StringComparison.OrdinalIgnoreCase))
			{
				flag2 = true;
			}
			string text = SPHttpUtility.UrlPathDecode(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "StreamAccessorName"), false);
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "StreamAccessorName" }));
			}
			if (SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "IsXmlEncodedStreamName", bool.TrueString, StringComparison.OrdinalIgnoreCase))
			{
				text = XmlConvert.DecodeName(text);
			}
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "EIR");
			string text2;
			string text3;
			string text4;
			Identity val3;
			if (!string.IsNullOrEmpty(value))
			{
				EntityInstanceReference val = EntityInstanceReference.Deserialize(value, BdcClientUtil.MetadataCatalog);
				IEntityInstance val2 = val.Materialize(false);
				text2 = ((IDataClass)val2.Entity).Namespace;
				text3 = ((IMetadataStruct)val2.Entity).Name;
				text4 = ((IMetadataStruct)val2.LobSystemInstance).Name;
				val3 = val.Identity;
			}
			else
			{
				text2 = SPHttpUtility.UrlPathDecode(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "EntityNamespace"), false);
				if (string.IsNullOrEmpty(text2))
				{
					throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "EntityNamespace" }));
				}
				text3 = SPHttpUtility.UrlPathDecode(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "EntityName"), false);
				if (string.IsNullOrEmpty(text3))
				{
					throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "EntityName" }));
				}
				text4 = SPHttpUtility.UrlPathDecode(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "LobSystemInstanceName"), false);
				if (string.IsNullOrEmpty(text4))
				{
					throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "LobSystemInstanceName" }));
				}
				string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ItemId");
				if (string.IsNullOrEmpty(value2))
				{
					throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "ItemId" }));
				}
				val3 = new Identity(EntityInstanceIdEncoder.DecodeEntityInstanceId(value2));
			}
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3) || string.IsNullOrEmpty(text4) || val3 == null)
			{
				return;
			}
			IEntity entity = BdcClientUtil.GetEntity(BdcClientUtil.MetadataCatalog, text2, text3);
			ILobSystemInstance val4 = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances())[text4];
			IEntityInstance val5 = entity.FindSpecific(val3, val4, true);
			((Page)this).Response.ContentType = GetMimeType(val5, text);
			string text5 = SPHttpUtility.HtmlEncode(GetFileDisplayName(val5, text));
			if (!string.IsNullOrEmpty(text5) && Utility.BrowserIsIE(((Page)this).Request.Browser))
			{
				text5 = SPHttpUtility.UrlPathEncode(text5, true);
			}
			((Page)this).Response.Headers.Add("Content-disposition", "attachment; filename=\"" + text5 + "\"");
			((Page)this).Response.ClearContent();
			IStreamableField streamableField = ((IInstance)val5).GetStreamableField(text);
			Stream stream = null;
			try
			{
				stream = streamableField.GetData();
				DumpStreamContents(stream);
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
					stream = null;
				}
				if (streamableField != null)
				{
					((IDisposable)streamableField).Dispose();
					streamableField = null;
				}
			}
		}
		catch (Exception ex)
		{
			flag = wasPartialDataSentToClient;
			((Page)this).Response.ClearContent();
			if (!wasPartialDataSentToClient)
			{
				((Page)this).Response.ContentType = "text/html";
				((Page)this).Response.Headers.Remove("Content-disposition");
				if (flag2)
				{
					SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "OnError", "window.alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("DownloadExternalDataFailedToRetrieveStream", new object[1] { ex.Message })) + "');");
				}
				else
				{
					SPUtility.TransferToErrorPage(SPResource.GetString("DownloadExternalDataFailedToRetrieveStream", new object[1] { ex.Message }));
				}
			}
		}
		finally
		{
			if (flag)
			{
				((Page)this).Response.End();
			}
		}
	}

	private string GetFileDisplayName(IEntityInstance entityInstance, string streamAccessorName)
	{
		string text = null;
		IMethodInstance methodInstance = ((IDataClass)entityInstance.Entity).GetMethodInstance(streamAccessorName, (MethodInstanceType)16);
		INamedPropertyDictionary properties = ((IMetadataObject)methodInstance).GetProperties();
		object obj = null;
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("FileNameField", ref obj) && obj != null && obj.GetType() == typeof(string))
		{
			string text2 = obj.ToString();
			if (!string.IsNullOrEmpty(text2))
			{
				text = ((IFieldValueDictionary)entityInstance)[text2] as string;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			object obj2 = null;
			if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("FileName", ref obj2) && obj2 != null && obj2.GetType() == typeof(string))
			{
				text = obj2.ToString();
			}
		}
		if (string.IsNullOrEmpty(text) && ((IMetadataObject)methodInstance).ContainsLocalizedDisplayName())
		{
			text = ((IMetadataObject)methodInstance).GetLocalizedDisplayName();
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ((IMetadataStruct)methodInstance).Name;
		}
		return text;
	}

	private string GetMimeType(IEntityInstance entityInstance, string streamAccessorName)
	{
		string text = null;
		IMethodInstance methodInstance = ((IDataClass)entityInstance.Entity).GetMethodInstance(streamAccessorName, (MethodInstanceType)16);
		INamedPropertyDictionary properties = ((IMetadataObject)methodInstance).GetProperties();
		object obj = null;
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("MimeTypeField", ref obj) && obj != null && obj.GetType() == typeof(string))
		{
			string text2 = obj.ToString();
			if (!string.IsNullOrEmpty(text2))
			{
				text = ((IFieldValueDictionary)entityInstance)[text2] as string;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			object obj2 = null;
			if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("FileNameField", ref obj2) && obj2 != null && obj2.GetType() == typeof(string))
			{
				string text3 = obj2.ToString();
				if (!string.IsNullOrEmpty(text3))
				{
					string text4 = ((IFieldValueDictionary)entityInstance)[text3] as string;
					if (!string.IsNullOrEmpty(text4))
					{
						text = SPUtility.GetMimeTypeFromExtension(Path.GetExtension(text4));
					}
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			IStreamableFieldDescriptor val = null;
			foreach (IStreamableFieldDescriptor item in (IEnumerable<IStreamableFieldDescriptor>)((IInstance)entityInstance).GetStreamableFields())
			{
				if (item.StreamAccessorName == streamAccessorName)
				{
					val = item;
					break;
				}
			}
			if (val != null && val.HasMimeType)
			{
				text = val.MimeType;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			object obj3 = null;
			if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("FileName", ref obj3) && obj3 != null && obj3.GetType() == typeof(string))
			{
				string text5 = obj3.ToString();
				if (!string.IsNullOrEmpty(text5))
				{
					text = SPUtility.GetMimeTypeFromExtension(Path.GetExtension(text5));
				}
			}
		}
		return text;
	}

	private void DumpStreamContents(Stream stream)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		byte[] array = null;
		long num = -1L;
		int num2 = 0;
		int num3 = 0;
		bool flag = true;
		int num4 = 0;
		try
		{
			num = stream.Length;
		}
		catch (NotSupportedException)
		{
			num = -1L;
		}
		if (num < 0 && stream.CanSeek)
		{
			try
			{
				num = stream.Seek(0L, SeekOrigin.End);
				stream.Seek(0L, SeekOrigin.Begin);
			}
			catch (NotSupportedException)
			{
				num = -1L;
			}
		}
		if (num >= 0)
		{
			((Page)this).Response.Headers.Add("Content-length", num.ToString(CultureInfo.InvariantCulture));
			num4 = (int)((num >= 32768) ? 32768 : num);
		}
		array = new byte[num4];
		while (flag && (num2 = stream.Read(array, 0, array.Length)) > 0)
		{
			num3 += num2;
			if (((Page)this).Response.IsClientConnected)
			{
				((Page)this).Response.OutputStream.Write(array, 0, num2);
				((Page)this).Response.Flush();
				wasPartialDataSentToClient = true;
				flag = num2 == array.Length;
			}
			else
			{
				flag = false;
			}
		}
		if (num3 <= 0)
		{
			throw new SPException(SPResource.GetString("DownloadExternalDataNoData", new object[0]));
		}
	}
}
