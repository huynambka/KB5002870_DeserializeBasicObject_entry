using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class StreamableFieldDescriptor : IStreamableFieldDescriptor
{
	private IMethodInstance streamAccessor;

	public string StreamAccessorName => ((IMetadataStruct)streamAccessor).Name;

	public string MimeType
	{
		get
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			INamedPropertyDictionary properties = ((IMetadataObject)streamAccessor).GetProperties();
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("MimeType"))
			{
				object obj = ((IReadOnlyDictionary<string, object>)(object)properties)["MimeType"];
				if (obj is string text)
				{
					return text.Trim();
				}
			}
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_StreamableFieldDescriptor_BadMimeType"), ((IMetadataStruct)streamAccessor).Name, ((IMetadataStruct)streamAccessor.GetMethod().GetDataClass()).Name, streamAccessor.GetMethod().GetDataClass().Namespace, ((object)streamAccessor.MethodInstanceType).ToString(), "MimeType"), ((object)streamAccessor).GetType(), ExceptionHelper.Instance);
		}
	}

	public bool HasMimeType
	{
		get
		{
			INamedPropertyDictionary properties = ((IMetadataObject)streamAccessor).GetProperties();
			string text = null;
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("MimeType"))
			{
				object obj = ((IReadOnlyDictionary<string, object>)(object)properties)["MimeType"];
				text = obj as string;
			}
			return !string.IsNullOrEmpty((text != null) ? text.Trim() : text);
		}
	}

	internal StreamableFieldDescriptor(IMethodInstance streamAccessor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (streamAccessor == null)
		{
			throw new ArgumentNullException("streamAccessor");
		}
		if ((int)streamAccessor.MethodInstanceType != 16)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_StreamableField_WrongStereotype"), new object[1] { ((object)streamAccessor.MethodInstanceType).ToString() }), "streamAccessor");
		}
		this.streamAccessor = streamAccessor;
	}
}
