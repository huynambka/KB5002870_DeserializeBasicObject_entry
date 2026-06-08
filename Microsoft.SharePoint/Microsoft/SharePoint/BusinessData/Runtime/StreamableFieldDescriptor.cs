using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003725 RID: 14117
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class StreamableFieldDescriptor : IStreamableFieldDescriptor
	{
		// Token: 0x06020A93 RID: 133779 RVA: 0x00B57D44 File Offset: 0x00B55F44
		internal StreamableFieldDescriptor(IMethodInstance streamAccessor)
		{
			if (streamAccessor == null)
			{
				throw new ArgumentNullException("streamAccessor");
			}
			if (streamAccessor.MethodInstanceType != MethodInstanceType.StreamAccessor)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_StreamableField_WrongStereotype"), new object[] { streamAccessor.MethodInstanceType.ToString() }), "streamAccessor");
			}
			this.streamAccessor = streamAccessor;
		}

		// Token: 0x1700A65D RID: 42589
		// (get) Token: 0x06020A94 RID: 133780 RVA: 0x00B57DB5 File Offset: 0x00B55FB5
		public string StreamAccessorName
		{
			get
			{
				return this.streamAccessor.Name;
			}
		}

		// Token: 0x1700A65E RID: 42590
		// (get) Token: 0x06020A95 RID: 133781 RVA: 0x00B57DC4 File Offset: 0x00B55FC4
		public string MimeType
		{
			get
			{
				INamedPropertyDictionary properties = this.streamAccessor.GetProperties();
				if (properties.ContainsKey("MimeType"))
				{
					object obj = properties["MimeType"];
					string text = obj as string;
					if (text != null)
					{
						return text.Trim();
					}
				}
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_StreamableFieldDescriptor_BadMimeType"), new object[]
				{
					this.streamAccessor.Name,
					this.streamAccessor.GetMethod().GetDataClass().Name,
					this.streamAccessor.GetMethod().GetDataClass().Namespace,
					this.streamAccessor.MethodInstanceType.ToString(),
					"MimeType"
				}), this.streamAccessor.GetType(), ExceptionHelper.Instance);
			}
		}

		// Token: 0x1700A65F RID: 42591
		// (get) Token: 0x06020A96 RID: 133782 RVA: 0x00B57E9C File Offset: 0x00B5609C
		public bool HasMimeType
		{
			get
			{
				INamedPropertyDictionary properties = this.streamAccessor.GetProperties();
				string text = null;
				if (properties.ContainsKey("MimeType"))
				{
					object obj = properties["MimeType"];
					text = obj as string;
				}
				return !string.IsNullOrEmpty((text != null) ? text.Trim() : text);
			}
		}

		// Token: 0x0401AA0C RID: 109068
		private IMethodInstance streamAccessor;
	}
}
