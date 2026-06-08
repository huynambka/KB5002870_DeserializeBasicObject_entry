using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003603 RID: 13827
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	internal sealed class ExceptionHelper : IExceptionHelper, ISerializable
	{
		// Token: 0x0602029E RID: 131742 RVA: 0x00B25EA1 File Offset: 0x00B240A1
		private ExceptionHelper()
		{
		}

		// Token: 0x0602029F RID: 131743 RVA: 0x00B25EA9 File Offset: 0x00B240A9
		internal ExceptionHelper(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x1700A4D4 RID: 42196
		// (get) Token: 0x060202A0 RID: 131744 RVA: 0x00B25EB1 File Offset: 0x00B240B1
		public static IExceptionHelper Instance
		{
			get
			{
				return ExceptionHelper.instance;
			}
		}

		// Token: 0x060202A1 RID: 131745 RVA: 0x00B25EB8 File Offset: 0x00B240B8
		public string GetLocalizedMessage(StandardExceptionMessageTags tag)
		{
			switch (tag)
			{
			case StandardExceptionMessageTags.BdcException:
				return Resources.ResourceManager.GetString("ApplicationRegistry_BdcException_GenericError");
			case StandardExceptionMessageTags.GenericMetadataObjectException:
				return Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_DefaultMessage");
			case StandardExceptionMessageTags.InvalidMetadataObjectException:
				return Resources.ResourceManager.GetString("ApplicationRegistry_InvalidMetadataObjectException_DefaultMessage");
			case StandardExceptionMessageTags.DuplicateMetadataObjectException:
				return Resources.ResourceManager.GetString("ApplicationRegistry_DuplicateMetadataObjectException_DefaultMessage");
			case StandardExceptionMessageTags.ExceededMetadataObjectLimitException:
				return Resources.ResourceManager.GetString("ApplicationRegistry_ExceededMetadataObjectLimitException_DefaultMessage");
			case StandardExceptionMessageTags.InvalidMetadataObjectPropertyException:
				return Resources.ResourceManager.GetString("ApplicationRegistry_InvalidMetadataPropertyException_DefaultMessage");
			case StandardExceptionMessageTags.MetadataObjectNotFoundException:
				return Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectNotFoundException_DefaultMessage");
			case StandardExceptionMessageTags.AccessDeniedException:
				return Resources.ResourceManager.GetString("ApplicationRegistry_AccessDeniedException_Message");
			case StandardExceptionMessageTags.UnknownLiteral:
				return Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");
			case StandardExceptionMessageTags.MetadataObjectLiteral:
				return Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject");
			default:
				return null;
			}
		}

		// Token: 0x060202A2 RID: 131746 RVA: 0x00B25F9B File Offset: 0x00B2419B
		public void LogEvent(string message)
		{
		}

		// Token: 0x060202A3 RID: 131747 RVA: 0x00B25F9D File Offset: 0x00B2419D
		public void TraceMessage(string traceMessage)
		{
		}

		// Token: 0x060202A4 RID: 131748 RVA: 0x00B25F9F File Offset: 0x00B2419F
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0401A4C4 RID: 107716
		private static IExceptionHelper instance = new ExceptionHelper();
	}
}
